<div align="center">

<img src="docs/assets/banner.svg" alt="Door Quiz banner showing three arched doors, with the central door highlighted in gold" width="100%">

# DOOR QUIZ

### **Three Doors. One Answer. Your Knowledge Is the Key.**

**A first-person 3D quiz experience where every question becomes a physical choice.**

![Unity 6](https://img.shields.io/badge/Unity-6%20(6000.6.11f1)-141B2D?style=for-the-badge&logo=unity&logoColor=F4F1E8)
![C Sharp](https://img.shields.io/badge/C%23-Scripting-232C49?style=for-the-badge&logo=csharp&logoColor=FFD98A)
![Platform](https://img.shields.io/badge/Platform-Windows%20%7C%20PC-55638F?style=for-the-badge&logo=windows&logoColor=F4F1E8)
![Status](https://img.shields.io/badge/Status-UI%20Ready%20%C2%B7%20Gameplay%20In%20Integration-F2B84B?style=for-the-badge&labelColor=141B2D)

[The Concept](#-the-concept) · [Features & Status](#-features--status) · [Screenshots](#-screenshots) · [Tech Stack](#-tech-stack) · [Project Structure](#-project-structure) · [Getting Started](#-getting-started) · [Team](#-the-team)

</div>

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 🗝️ The Concept

**Door Quiz** is a 3D first-person quiz game built with **Unity 6 and C#** as a collaborative university project.

You enter a mysterious architectural hall. A question appears before you, and **three arched doors** stand ahead — each door represents a possible answer. Instead of clicking a traditional multiple-choice box, you walk through the space and open the door you trust.

> **Think before you open. Your knowledge is the key.**

<div align="center">

| Genre | Perspective | Mode | Target Platform |
| :---: | :---: | :---: | :---: |
| 3D Quiz / Puzzle | First Person | Single Player | PC / Windows |

| 🟡 Correct Door | 🔵 Wrong Door |
| :---: | :---: |
| **Advance to the next stage** | **Receive a penalty** |

</div>

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## ✨ Features & Status

This table reflects the **actual implementation state** in the repository:

| Area | Status | Notes |
| :--- | :---: | :--- |
| **Main Menu UI** | ✅ Completed | 4-button layout (`PLAY`, `CONTINUE`, `OPTIONS`, `QUIT`), hover/press animations, Inspector `UnityEvent` hooks |
| **Options Menu UI** | ✅ Completed | Audio (`Master`, `Music`, `SFX`), Gameplay (`Mouse Sensitivity`, `Invert Y`), Display (`Fullscreen`, `Resolution`, `EN \| FR` language switcher), `PlayerPrefs` persistence |
| **Pause Menu UI** | ✅ Completed | Prefab with Escape / Start input, blurred captured backdrop, `REPRENDRE` / `RECOMMENCER` / `OPTIONS` / `QUITTER` + confirmation modals |
| **3D World & Quiz Loop** | 🔧 In Integration | Handled by the gameplay team; ready to connect via [`ForYasser.md`](ForYasser.md) |
| **Save & Progression System** | 🔧 In Integration | `MainMenuController.SetContinueInteractable(bool)` and `OnContinueClicked` exposed for team wiring |

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 🎨 Visual Identity & Screenshots

The UI is built around a restrained, atmospheric palette:
`#141B2D` Dark Navy · `#232C49` Secondary Navy · `#55638F` Blue Border · `#F2B84B` Primary Gold · `#FFD98A` Light Gold · `#F4F1E8` Off-White.

<table>
  <tr>
    <td align="center" width="50%" bgcolor="#141B2D">
      <img src="docs/screenshots/main_menu.png" alt="Door Quiz Main Menu in Unity Game View" width="100%"><br>
      <sub><b>Main Menu</b> — Left-aligned navigation beside the three arched doors (<code>Assets/MainMenu.unity</code>)</sub>
    </td>
    <td align="center" width="50%" bgcolor="#141B2D">
      <img src="docs/screenshots/options_menu.png" alt="Door Quiz Options Menu in Unity Game View" width="100%"><br>
      <sub><b>Options Menu</b> — Audio, Gameplay & Display arched panels with animated toggles & sliders</sub>
    </td>
  </tr>
  <tr>
    <td align="center" width="50%" bgcolor="#141B2D">
      <img src="docs/screenshots/pause_menu.png" alt="Door Quiz Pause Menu over blurred 3D test scene" width="100%"><br>
      <sub><b>Pause Menu</b> — Arched overlay over blurred in-game capture (<code>Assets/UI/PauseMenu/PauseMenu.prefab</code>)</sub>
    </td>
    <td align="center" width="50%" bgcolor="#232C49">
      <br><br>
      <h3>🚪 Gameplay Previews Coming Soon</h3>
      <p><i>In-world 3D quiz rooms, door interactions, and scoring screens will be added once gameplay integration lands.</i></p>
      <br><br>
    </td>
  </tr>
</table>

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 🧰 Tech Stack

Verified directly from `Packages/manifest.json` and `ProjectSettings/ProjectVersion.txt`:

| Technology | Version / Role |
| :--- | :--- |
| **Unity Editor** | `6000.6.11f1` (Unity 6) |
| **Language** | C# |
| **Render Pipeline** | Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.6.0`) |
| **Input** | Unity Input System (`com.unity.inputsystem` `1.20.1`) |
| **UI & Typography** | Unity UI (`com.unity.ugui` `2.6.0`) + TextMeshPro (`Lilita One` & `Quicksand`) |
| **Level & Navigation** | ProBuilder (`6.1.4`), AI Navigation (`2.0.16`) & `NavMeshComponents` |

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 📁 Project Structure

```text
Quiz-Game/
├── Assets/
│   ├── MainMenu.unity                    # Standalone Main Menu & Options scene
│   ├── NavMeshComponents/                # Navigation mesh components for level geometry
│   ├── Rendering/                        # URP pipeline & post-processing assets
│   ├── Scripts/
│   │   ├── MainMenu/                     # MainMenuController, OptionsMenuController, animations & Editor builder
│   │   └── PauseMenu/                    # PauseMenuController & Editor builder
│   ├── TextMesh Pro/                     # TMP shaders & resources
│   └── UI/
│       ├── Fonts/                        # LilitaOne-Regular & Quicksand-Regular SDF font assets
│       ├── PauseMenu/                    # PauseMenu.prefab & Test/PauseMenuTest.unity
│       ├── References/                   # Visual design references & HTML specs
│       └── Sprites/                      # Anti-aliased 9-sliced UI sprites
├── Packages/                             # Unity package manifest & lockfile
├── ProjectSettings/                      # Unity 6 project settings
├── docs/
│   ├── assets/                           # Banner, SVG dividers & concept previews
│   └── screenshots/                      # Verified Unity Game View screenshots
├── ForYasser.md                          # French integration checklist for the team lead
└── README.md
```

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 🚀 Getting Started

### Requirements
- **Unity Hub**
- **Unity `6000.6.11f1`** (exact version recorded in `ProjectSettings/ProjectVersion.txt`)
- **Git**

### Open & Run
1. Clone the repository:
   ```bash
   git clone https://github.com/Moh4-213/Quiz-Game.git
   ```
2. Open **Unity Hub** → **Add → Add project from disk** and select the project folder.
3. Launch with **Unity `6000.6.11f1`** and wait for asset import to finish.
4. Open **`Assets/MainMenu.unity`** (or **`Assets/UI/PauseMenu/Test/PauseMenuTest.unity`** to test the pause overlay) and press **Play**.

> **Team Lead Integration Guide:** See [`ForYasser.md`](ForYasser.md) for exact scene build settings, `UnityEvent` hooks, `OptionsMenuController` properties, and `PauseMenuController` usage.

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 🗺️ Roadmap

| Milestone | Status |
| :--- | :---: |
| Project concept & visual direction | ✅ Done |
| Main Menu & Options UI (`Assets/MainMenu.unity`) | ✅ Done |
| Pause Menu prefab & test scene (`PauseMenu.prefab`) | ✅ Done |
| 3D rooms, questions & door answer validation | 🔧 In Progress |
| Save/progression wiring (`Continue` & `Play` hooks) | 🗺️ Next |
| End-to-end playtesting & Windows build | 🗺️ Planned |

<img src="docs/assets/door-divider.svg" alt="" width="100%">

## 👥 The Team

| Member | Role |
| :--- | :--- |
| **Yasser** | Team Lead — coordination & 3D world assembly |
| **Amir** | Pause menu interface |
| **Amine** | Questions & answers research |
| **Aksel** | Script programming |
| **Abderahim** | Resource research & asset search |
| **Mohamed** | Main menu & options interface |

## 🤝 Contributing

1. Create a feature branch: `git switch -c feature/your-change`
2. Test your changes inside Unity `6000.6.11f1` and keep `.meta` files alongside every asset.
3. Commit cleanly and open a Pull Request targeting `main`.

---

<div align="center">

### **Three doors. One answer. Will you choose wisely?**

*Built with curiosity, creativity, and a passion for interactive experiences.*

</div>
