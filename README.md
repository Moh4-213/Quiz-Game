<div align="center">

<img src="docs/assets/banner.svg" alt="Door Quiz banner showing three mysterious doors, with the central door highlighted in amber" width="100%">

# DOOR QUIZ

### **Three Doors. One Answer. Your Knowledge Is the Key.**

**A first-person 3D quiz experience where every question becomes a choice.**

![Unity 6](https://img.shields.io/badge/Unity-6-202A45?style=for-the-badge&logo=unity&logoColor=F0F0F3)
![C Sharp](https://img.shields.io/badge/C%23-Game%20Development-525F9B?style=for-the-badge&logo=csharp&logoColor=F0F0F3)
![Platform](https://img.shields.io/badge/Platform-PC%20%7C%20Windows-202A45?style=for-the-badge&logo=windows&logoColor=F0F0F3)
![Status](https://img.shields.io/badge/Status-In%20Development-F8B735?style=for-the-badge&labelColor=11182D)

[The Game](#-the-game) · [How to Play](#-how-to-play) · [Interface](#-interface-preview) · [Technology](#-technology) · [Getting Started](#-getting-started) · [Team](#-the-team)

</div>

---

## 🗝️ The Game

**Door Quiz** is a 3D first-person quiz game developed with **Unity 6 and C#** as a university team project.

Enter a mysterious environment. A question appears before you. Three doors stand between you and the next step — each one represents a possible answer.

There is no ordinary quiz interface where you simply click an option. You make your decision by moving through the world and choosing a door. A correct answer lets you advance; a wrong choice comes with a penalty.

> **Think before you open. Your knowledge is the key.**

<div align="center">

|      Genre       | Perspective  |   Game mode   | Target platform |
| :--------------: | :----------: | :-----------: | :-------------: |
| 3D Quiz / Puzzle | First person | Single player |  PC / Windows   |

</div>

## 🚪 How to Play

The core idea is easy to understand:

1. **Explore** the environment and approach the question area.
2. **Read** the question displayed in the game world.
3. **Decide** which answer you believe is correct.
4. **Choose a door** and discover the consequence.

<div align="center">

| 🟡 Correct answer |    🔵 Wrong answer    |
| :---------------: | :-------------------: |
| **Move forward**  | **Receive a penalty** |

</div>

The three-door mechanic turns each question into a physical decision and gives the quiz its own visual identity.

## ✨ Key Features

The following points describe the project's concept and intended experience. They should not all be interpreted as completed or fully integrated features yet.

- **First-person exploration** — experience the environment from the player's perspective.
- **Three-door answer mechanic** — choose a physical doorway instead of selecting an answer from a conventional list.
- **In-world questions** — questions are presented as part of the environment.
- **Choice-based outcomes** — correct and incorrect answers have different consequences.
- **Mystery-inspired atmosphere** — a dark visual direction built around dramatic spaces, architectural shapes, and lighting.
- **Dedicated menu interface** — a main menu and an options screen designed around the game's visual identity.

## 🎨 Interface Preview

The interface uses a dark navy foundation, amber highlights, muted blue panels, and bold typography. The door motif connects the menu design to the central gameplay mechanic.

### Main Menu

<div align="center">
  <img src="docs/assets/main-menu-preview.png" alt="Door Quiz main menu preview: title, three doors, and Jouer, Options and Quitter buttons" width="100%">
  <sub>Main menu interface concept · 1920 × 1080</sub>
</div>

The main menu presents the game's identity immediately: the title and navigation sit beside three doors, with the central amber door acting as the visual focal point.

### Options Menu

<div align="center">
  <img src="docs/assets/options-menu-preview.png" alt="Door Quiz options menu preview with Audio, Jeu and Affichage settings panels" width="100%">
  <sub>Options interface concept · 2048 × 1152</sub>
</div>

The options interface groups settings into three clear sections:

| Section       | Settings represented in the design |
| ------------- | ---------------------------------- |
| **Audio**     | Main volume, music, sound effects  |
| **Jeu**       | Mouse sensitivity, invert Y axis   |
| **Affichage** | Fullscreen mode, resolution        |

_These images are interface previews. They illustrate the visual direction and layout; they should not be mistaken for proof that every displayed control is already connected to a working game system._

## 🧭 Visual Identity

The project's visual language is built around contrast: a deep, atmospheric background, readable off-white text, and amber accents that guide attention.

| Role                 | Colour       | Hex       |
| -------------------- | ------------ | --------- |
| Primary background   | Dark Navy    | `#11182D` |
| Secondary background | Deep Navy    | `#202A45` |
| Main accent          | Golden Amber | `#F8B735` |
| Secondary accent     | Muted Blue   | `#525F9B` |
| Text / contrast      | Off-white    | `#F0F0F3` |

## 🧰 Technology

| Technology  | Role                                 |
| ----------- | ------------------------------------ |
| **Unity 6** | Game engine and editor               |
| **C#**      | Game and interface scripting         |
| **Git**     | Version control                      |
| **GitHub**  | Repository hosting and collaboration |

## 📁 Project Structure

The repository uses the standard Unity project layout. The documentation visuals are kept separately from the game assets.

```text
Quiz-Game/
├── Assets/                  # Unity scenes, scripts, prefabs and game assets
├── Packages/                # Unity packages and dependencies
├── ProjectSettings/         # Unity project configuration
├── docs/
│   └── assets/
│       ├── banner.svg
│       ├── door-quiz-logo.svg
│       ├── main-menu-preview.png
│       └── options-menu-preview.png
├── README.md
└── .gitignore
```

Unity-generated folders such as `Library/`, `Temp/`, `Obj/` and `Logs/` are local working data and should not be committed.

## 🚀 Getting Started

### Requirements

- **Unity Hub**
- **Unity 6** — use the exact editor version recorded in `ProjectSettings/ProjectVersion.txt`.
- **Git** — needed to clone the repository.

### Open the project

1. Clone the repository:

   ```bash
   git clone https://github.com/Moh4-213/Quiz-Game.git
   ```

2. Open **Unity Hub**.
3. Select **Add → Add project from disk**.
4. Select the cloned `Quiz-Game` folder.
5. Open it with the Unity editor version specified in `ProjectSettings/ProjectVersion.txt`.
6. Wait for Unity to import the project, then open the appropriate scene and press **Play**.

> The exact startup scene and control mapping should be documented once confirmed in the Unity project.

## 🗺️ Development Roadmap

This roadmap distinguishes project planning from implementation. It is intentionally cautious: planned systems are not presented as finished features.

| Area                                   | Status                              |
| -------------------------------------- | ----------------------------------- |
| Game concept and project specification | ✅ Defined                          |
| PBS, WBS and OBS planning              | ✅ Prepared                         |
| Main menu interface design             | ✅ Design preview available         |
| Options interface design               | ✅ Design preview available         |
| 3D environment and level assembly      | 🔧 Team development                 |
| Questions and answers content          | 🔧 Team development                 |
| Answer validation and gameplay flow    | 🗺️ Planned / integration to confirm |
| Score and end-game flow                | 🗺️ Planned / integration to confirm |
| Final integration and testing          | 🗺️ Planned                          |

## 👥 The Team

Door Quiz is a collaborative university project. The responsibilities below follow the team's project planning.

| Team member                  | Responsibility                     |
| ---------------------------- | ---------------------------------- |
| **Tahir Yasser** — Team Lead | Coordination and 3D world assembly |
| **Rahim Tounsi**             | Resource research and asset search |
| **Amine Talbine**            | Questions and answers research     |
| **Zeboudj Axel**             | Script programming                 |
| **Yata Mohamed Amine**       | Main menu interface                |
| **Amir Yaya**                | Pause menu interface               |

## 🤝 Contributing

The repository uses a branch-based workflow to keep changes organised.

1. Create a focused branch:

   ```bash
   git switch -c feature/your-change
   ```

2. Make and test your changes in Unity.
3. Stage and commit:

   ```bash
   git add .
   git commit -m "feat: describe your change"
   ```

4. Push your branch:

   ```bash
   git push -u origin feature/your-change
   ```

5. Open a Pull Request targeting `main`, and describe what changed.

### Unity collaboration notes

- Keep each asset's `.meta` file alongside the asset.
- Do not commit generated folders such as `Library/`, `Temp/`, `Obj/` or `Logs/`.
- Avoid editing the same scene or prefab simultaneously when possible.
- Pull the latest changes before starting work.
- Test your changes in Unity before proposing a merge.

---

<div align="center">

### **Three doors. One answer. Will you choose wisely?**

_Built with curiosity, teamwork, and a passion for interactive experiences._

**DOOR QUIZ · University Project · In Development**

</div>
