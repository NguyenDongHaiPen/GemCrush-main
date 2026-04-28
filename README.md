# 💎 GemCrush

A **Candy Crush-inspired match-3 puzzle game** built with Unity 2D. Swap colorful gems to make matches, trigger chain reactions, and crush your score goals across multiple levels!

---

## 🎮 Features

- Classic match-3 gameplay — swap adjacent gems to form rows or columns of 3+
- **Special bombs** created from large matches:
  - **Row/Column Bomb** — clears an entire row or column (match 5 in a line)
  - **Adjacent Bomb** — destroys surrounding gems (match 5 in an L/T shape)
  - **Color Bomb** — eliminates all gems of a specific color (match 5 in a row/column)
- **Breakable tiles** that take damage when adjacent matches are destroyed
- **Blank/gap tiles** for non-rectangular board layouts
- **Score goals** per level with a win/lose system
- **Hint system** to help players find valid moves
- **Deadlock detection** — the board auto-shuffles when no moves remain
- **Streak multiplier** for cascading chain reactions
- **Persistent progress** saved via Unity `PlayerPrefs`
- **Sound effects** with randomised destroy noises
- **Goal tracking UI** with per-level objectives

---

## 🛠️ Prerequisites

| Requirement | Version |
|---|---|
| [Unity Hub](https://unity.com/download) | Latest |
| Unity Editor | **2022.3.62f3** (LTS) |
> **Note:** Using a different Unity version may cause compatibility warnings or missing package errors. It is strongly recommended to use the exact version listed above.

---

## 🚀 Getting Started

### 1. Get the Project Files

Obtain the `GemCrush-main` folder (e.g. from a shared ZIP archive or direct folder copy) and place it somewhere convenient on your machine.

If you received a ZIP file, extract it first:
- **macOS/Linux:** Double-click the ZIP, or run `unzip GemCrush-main.zip`
- **Windows:** Right-click the ZIP → **Extract All…**

### 2. Open in Unity Hub

1. Launch **Unity Hub**.
2. Click **"Open"** → **"Add project from disk"**.
3. Navigate to the `GemCrush-main` folder and select it.
4. If prompted, install **Unity 2022.3.62f3** via Unity Hub → **Installs** → **Install Editor**.

### 3. Let Unity Import the Project

On first open, Unity will import all assets and resolve packages automatically. This may take a few minutes.

---

## ▶️ Running the Game in the Editor

1. In the **Project** panel, navigate to `Assets/Scenes/`.
2. Double-click **`GemLevel`** to open the level-select scene, or **`GemScene`** to open the main gameplay scene directly.
3. Press the **▶ Play** button at the top of the Editor.

> **Tip:** Start from the `GemLevel` scene for the full experience including level selection.

---

## 🗂️ Project Structure

```
GemCrush-main/
├── Assets/
│   ├── Animation/          # Animator controllers and clips
│   ├── Art/                # Sprite art and textures
│   ├── Materials/          # Unity materials
│   ├── Prefabs/            # Reusable game object prefabs (gems, tiles, effects)
│   ├── Scenes/
│   │   ├── GemLevel.unity  # Level selection screen
│   │   └── GemScene.unity  # Main gameplay scene
│   ├── Scriptable Objects/ # Level data instances (World, Level assets)
│   ├── Scripts/
│   │   ├── Base Game Script/
│   │   │   ├── Board.cs          # Core board logic, setup, refill, shuffle
│   │   │   ├── Dot.cs            # Individual gem behaviour & bomb types
│   │   │   ├── FindMatches.cs    # Match detection algorithm
│   │   │   ├── GoalManager.cs    # Level goal tracking
│   │   │   ├── ScoreManager.cs   # Score tracking & streak multiplier
│   │   │   ├── HintManager.cs    # Hint system
│   │   │   ├── SoundManager.cs   # Audio playback
│   │   │   ├── EndGameManager.cs # Win/lose handling
│   │   │   └── ...
│   │   ├── Game Data Scripts/
│   │   │   └── GameData.cs       # PlayerPrefs persistence layer
│   │   ├── Scriptable Object Blueprints/
│   │   │   ├── Level.cs          # Level data schema (grid size, dots, goals)
│   │   │   └── World.cs          # World data schema (array of levels)
│   │   └── UI/
│   │       ├── LevelButton.cs    # Level select button logic
│   │       ├── ConfirmPanel.cs   # Level confirmation popup
│   │       └── BackToGemLevel.cs # Navigation back to level select
│   ├── Sounds/             # Audio clips
│   └── TextMesh Pro/       # TMP font and shader assets
├── Packages/
│   └── manifest.json       # Unity package dependencies
├── ProjectSettings/        # Unity project configuration
└── README.md
```

---

## ⚙️ Configuring Levels

Levels are defined using **ScriptableObjects**:

1. In the **Project** panel, navigate to `Assets/Scriptable Objects/`.
2. Select a **Level** asset to configure:
   - **Width / Height** — board grid dimensions
   - **Dots** — gem prefab types available in this level
   - **Score Goals** — score thresholds for 1, 2, and 3 stars
   - **Board Layout** — define blank or breakable tiles at specific coordinates
3. Select the **World** asset to set the ordered list of levels.

---

## 🏗️ Building the Game

1. Go to **File → Build Settings**.
2. Select your target platform (PC, Mac, Android, iOS, WebGL, etc.).
3. Click **"Add Open Scenes"** to include the game scenes.
4. Click **"Build"** and choose an output folder.

---

## 📦 Key Packages Used

| Package | Version |
|---|---|
| Unity 2D Feature Set | 2.0.1 |
| TextMesh Pro | 3.0.7 |
| Timeline | 1.7.7 |
| Visual Scripting | 1.9.4 |
| Unity Test Framework | 1.1.33 |

---

## 🐛 Troubleshooting

| Issue | Solution |
|---|---|
| Missing scripts on GameObjects | Ensure you opened the project with Unity **2022.3.62f3** |
| Packages not resolving | Go to **Window → Package Manager** and click **"Refresh"** |
| Blank board on Play | Make sure a **World** ScriptableObject is assigned to the `Board` component in the scene |
| No sound | Check that the `SoundManager` prefab is present in the scene |
| Level does not load | Verify `PlayerPrefs` key `"Current Level"` is set to a valid index, or clear PlayerPrefs via **Edit → Clear All PlayerPrefs** |

---

## 📄 License

This project is intended for educational and portfolio purposes.

---

*Made with ❤️ using Unity 2022.3 LTS*
