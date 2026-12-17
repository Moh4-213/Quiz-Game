using System.IO;
using UnityEditor;
using UnityEngine;

namespace DoorQuiz.Editor
{
    /// <summary>
    /// Generates crisp, anti-aliased PNG sprites in Assets/UI/Sprites/ for the Door Quiz UI.
    /// Once generated, they are standard Unity Sprite assets with 9-slice borders.
    /// </summary>
    public static class DoorQuizSpriteGenerator
    {
        public const string SpritesDir = "Assets/UI/Sprites";

        public static void GenerateAll()
        {
            if (!Directory.Exists(SpritesDir))
                Directory.CreateDirectory(SpritesDir);

            // Arch Door Fill & Outline (256x384, arch top R=128)
            SaveArch("ArchDoorFill.png", 256, 384, false, 0f, new Vector4(16, 16, 16, 140));
            SaveArch("ArchDoorOutline.png", 256, 384, true, 3f, new Vector4(16, 16, 16, 140));

            // Arch Panel Fill & Outline for Options (256x384, arch top R=128, rounded bottom R=18)
            SaveArchPanel("ArchPanelFill.png", 256, 384, 18f, false, 0f, new Vector4(24, 24, 24, 140));
            SaveArchPanel("ArchPanelOutline.png", 256, 384, 18f, true, 2.5f, new Vector4(24, 24, 24, 140));

            // Button Fill & Outline (256x128, top radius 44, bottom radius 10)
            SaveAsymmetricRoundedRect("MenuButtonFill.png", 256, 128, 44f, 10f, false, 0f, new Vector4(48, 16, 48, 48));
            SaveAsymmetricRoundedRect("MenuButtonOutline.png", 256, 128, 44f, 10f, true, 2.5f, new Vector4(48, 16, 48, 48));

            // Rounded Rect Fill & Outline (128x128, radius 24)
            SaveAsymmetricRoundedRect("RoundedRectFill.png", 128, 128, 24f, 24f, false, 0f, new Vector4(28, 28, 28, 28));
            SaveAsymmetricRoundedRect("RoundedRectOutline.png", 128, 128, 24f, 24f, true, 2.5f, new Vector4(28, 28, 28, 28));

            // Pill (64x64, radius 31)
            SaveAsymmetricRoundedRect("Pill.png", 64, 64, 31f, 31f, false, 0f, new Vector4(31, 31, 31, 31));

            // Circle (64x64)
            SaveCircle("Circle.png", 64);

            // Radial Glow (256x256)
            SaveRadialGlow("RadialGlow.png", 256);

            // Floor Beam Trapezoid (256x256)
            SaveFloorBeam("FloorBeam.png", 256);

            AssetDatabase.Refresh();
        }

        public static Sprite Load(string fileName)
        {
            return AssetDatabase.LoadAssetAtPath<Sprite>($"{SpritesDir}/{fileName}");
        }

        private static void SaveArch(string name, int w, int h, bool outlineOnly, float thickness, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float r = w * 0.5f - 2f;
            float cx = w * 0.5f;
            float archCenterY = h - 2f - r;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float sdf;
                    if (py >= archCenterY)
                    {
                        sdf = Vector2.Distance(new Vector2(px, py), new Vector2(cx, archCenterY)) - r;
                    }
                    else
                    {
                        float dx = Mathf.Abs(px - cx) - r;
                        float dy = 2f - py;
                        sdf = Mathf.Max(dx, dy);
                    }

                    float alpha = outlineOnly
                        ? Mathf.Clamp01(1.0f - Mathf.Abs(sdf + thickness * 0.5f) + thickness * 0.5f)
                        : Mathf.Clamp01(0.5f - sdf);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            WritePngAndImport(tex, name, border);
        }

        private static void SaveArchPanel(string name, int w, int h, float rBot, bool outlineOnly, float thickness, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float rTop = w * 0.5f - 2f;
            float cx = w * 0.5f;
            float archCenterY = h - 2f - rTop;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = x + 0.5f;
                    float py = y + 0.5f;
                    float sdf;
                    if (py >= archCenterY)
                    {
                        sdf = Vector2.Distance(new Vector2(px, py), new Vector2(cx, archCenterY)) - rTop;
                    }
                    else
                    {
                        sdf = SdfRoundedBox(px - cx, py - (h * 0.5f), rTop, h * 0.5f - 2f, 0f, rBot);
                    }

                    float alpha = outlineOnly
                        ? Mathf.Clamp01(1.0f - Mathf.Abs(sdf + thickness * 0.5f) + thickness * 0.5f)
                        : Mathf.Clamp01(0.5f - sdf);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            WritePngAndImport(tex, name, border);
        }

        private static void SaveAsymmetricRoundedRect(string name, int w, int h, float rTop, float rBot, bool outlineOnly, float thickness, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            float cx = w * 0.5f;
            float cy = h * 0.5f;
            float halfW = w * 0.5f - 2f;
            float halfH = h * 0.5f - 2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float sdf = SdfRoundedBox((x + 0.5f) - cx, (y + 0.5f) - cy, halfW, halfH, rTop, rBot);
                    float alpha = outlineOnly
                        ? Mathf.Clamp01(1.0f - Mathf.Abs(sdf + thickness * 0.5f) + thickness * 0.5f)
                        : Mathf.Clamp01(0.5f - sdf);

                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }
            WritePngAndImport(tex, name, border);
        }

        private static void SaveCircle(string name, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = size * 0.5f;
            float r = size * 0.5f - 2f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(c, c)) - r;
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(0.5f - d)));
                }
            }
            WritePngAndImport(tex, name, Vector4.zero);
        }

        private static void SaveRadialGlow(string name, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float c = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(c, c)) / (c * 0.92f);
                    float a = Mathf.Pow(Mathf.Clamp01(1f - dist), 2.8f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            }
            WritePngAndImport(tex, name, Vector4.zero);
        }

        private static void SaveFloorBeam(string name, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                float v = (float)y / (size - 1); // 0 at bottom, 1 at top
                float halfWidth = Mathf.Lerp(half * 0.96f, half * 0.58f, v);
                float vertFade = Mathf.Pow(v, 1.35f);
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f) - half) - halfWidth;
                    float edge = Mathf.Clamp01(0.5f - dx * 0.35f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, edge * vertFade));
                }
            }
            WritePngAndImport(tex, name, Vector4.zero);
        }

        private static float SdfRoundedBox(float px, float py, float bx, float by, float rTop, float rBot)
        {
            float r = py >= 0f ? rTop : rBot;
            float qx = Mathf.Abs(px) - bx + r;
            float qy = Mathf.Abs(py) - by + r;
            return Mathf.Min(Mathf.Max(qx, qy), 0f) + Vector2.Distance(Vector2.zero, new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f))) - r;
        }

        private static void WritePngAndImport(Texture2D tex, string name, Vector4 border)
        {
            tex.Apply();
            string path = $"{SpritesDir}/{name}";
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spriteBorder = border;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }
    }
}
