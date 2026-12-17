using UnityEngine;
using UnityEngine.UI;

namespace DoorQuiz.UI
{
    /// <summary>
    /// iOS-style toggle switch animation. Lerps the knob position and
    /// background color when the Toggle value changes.
    /// </summary>
    [RequireComponent(typeof(Toggle))]
    public sealed class UIToggleSwitch : MonoBehaviour
    {
        [SerializeField] private RectTransform knob;
        [SerializeField] private Image background;

        [SerializeField] private float onX  = 61f;
        [SerializeField] private float offX = 19f;
        [SerializeField] private float speed = 12f;

        private static readonly Color OnColor  = new Color(0.949f, 0.722f, 0.294f, 1f); // Gold #F2B84B
        private static readonly Color OffColor = new Color(0.227f, 0.271f, 0.439f, 1f); // MutedBlue #3A4570

        private Toggle toggle;
        private float targetX;

        private void Awake()
        {
            toggle = GetComponent<Toggle>();
            toggle.onValueChanged.AddListener(OnValueChanged);
            // Snap to current state immediately
            targetX = toggle.isOn ? onX : offX;
            if (knob != null)
                knob.anchoredPosition = new Vector2(targetX, knob.anchoredPosition.y);
            if (background != null)
                background.color = toggle.isOn ? OnColor : OffColor;
        }

        private void Start()
        {
            if (toggle == null) return;
            targetX = toggle.isOn ? onX : offX;
            if (knob != null)
                knob.anchoredPosition = new Vector2(targetX, knob.anchoredPosition.y);
            if (background != null)
                background.color = toggle.isOn ? OnColor : OffColor;
        }

        private void OnValueChanged(bool isOn)
        {
            targetX = isOn ? onX : offX;
        }

        private void Update()
        {
            if (knob == null || toggle == null) return;
            targetX = toggle.isOn ? onX : offX;
            Vector2 pos = knob.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, targetX, Time.unscaledDeltaTime * speed);
            knob.anchoredPosition = pos;

            if (background != null)
            {
                float t = Mathf.InverseLerp(offX, onX, pos.x);
                background.color = Color.Lerp(OffColor, OnColor, t);
            }
        }

        private void OnDestroy()
        {
            if (toggle != null) toggle.onValueChanged.RemoveListener(OnValueChanged);
        }
    }
}
