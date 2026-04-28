<div align="center">

# 💎 GemCrush

**A Candy Crush-inspired match-3 puzzle game built with Unity 2D**

[![Unity](https://img.shields.io/badge/Unity-2022.3.62f1%20LTS-black?logo=unity)](https://unity.com/)
[![Platform](https://img.shields.io/badge/Platform-PC%20%7C%20Mac%20%7C%20WebGL%20%7C%20Mobile-blue)](#building-the-game)
[![License](https://img.shields.io/badge/License-Educational-green)](#license)
[![GitHub](https://img.shields.io/badge/GitHub-NguyenDongHaiPen-181717?logo=github)](https://github.com/NguyenDongHaiPen/GemCrush-main)

Swap colorful gems, trigger chain reactions, and crush your score goals across multiple handcrafted levels!

</div>

---

## 🎮 Features

| Feature | Description |
|---|---|
| ♟️ **Classic Match-3** | Swap adjacent gems to form rows or columns of 3+ |
| 💣 **Row / Column Bomb** | Clears an entire row or column — triggered by matching 5 in a line |
| 💥 **Adjacent Bomb** | Destroys surrounding gems — triggered by an L or T-shape match |
| 🌈 **Color Bomb** | Eliminates all gems of a chosen color — triggered by matching 5 in a line |
| 🧱 **Breakable Tiles** | Tiles that take damage from adjacent matches |
| 🔲 **Blank / Gap Tiles** | Supports non-rectangular board layouts |
| 🏆 **Score Goals** | Per-level objectives with a 3-star win system |
| 💡 **Hint System** | Highlights a valid move when the player is stuck |
| 🔀 **Deadlock Detection** | Auto-shuffles the board when no moves remain |
| 🔥 **Streak Multiplier** | Bonus score for cascading chain reactions |
| 💾 **Persistent Progress** | Level progress saved via Unity `PlayerPrefs` |
| 🔊 **Sound Effects** | Randomised destroy sounds for satisfying audio feedback |

---

## 🛠️ Prerequisites

| Requirement | Version |
|---|---|
| [Unity Hub](https://unity.com/download) | Latest |
| Unity Editor | **2022.3.62f1 (LTS)** |

> ⚠️ **Important:** Using a different Unity version may cause compatibility warnings or missing package errors. Please use the exact version listed above.

---

## 🚀 Getting Started

### 1. Clone the Repository

```bash
git clone https://github.com/NguyenDongHaiPen/GemCrush-main.git
```

Or download the ZIP from GitHub and extract it.

### 2. Open in Unity Hub

1. Launch **Unity Hub**
2. Click **Open → Add project from disk**
3. Select the `GemCrush-main` folder
4. If prompted, install **Unity 2022.3.62f1** via **Unity Hub → Installs → Install Editor**

### 3. Let Unity Import

On first open, Unity will automatically import all assets and resolve packages. This may take a few minutes — grab a coffee ☕

---

## ▶️ Running the Game

1. In the **Project** panel, go to `Assets/Scenes/`
2. Open **`GemLevel`** for the full level-select experience, or **`GemScene`** to jump straight into gameplay
3. Press the **▶ Play** button at the top of the Editor

> 💡 **Tip:** Always start from `GemLevel` for the full intended experience.

---

## 🗂️ Project Structure

```
GemCrush-main/
├── Assets/
│   ├── Animation/              # Animator controllers and clips
│   ├── Art/                    # Sprite art and textures
│   ├── Materials/              # Unity materials
│   ├── Prefabs/                # Reusable prefabs (gems, tiles, effects)
│   ├── Scenes/
│   │   ├── GemLevel.unity      # Level selection screen
│   │   └── GemScene.unity      # Main gameplay scene
│   ├── Scriptable Objects/     # Level and World data instances
│   ├── Scripts/
│   │   ├── Base Game Script/
│   │   │   ├── Board.cs            # Core board logic: setup, refill, shuffle
│   │   │   ├── Dot.cs              # Gem behaviour and bomb types
│   │   │   ├── FindMatches.cs      # Match-detection algorithm
│   │   │   ├── GoalManager.cs      # Level goal tracking
│   │   │   ├── ScoreManager.cs     # Score and streak multiplier
│   │   │   ├── HintManager.cs      # Hint system
│   │   │   ├── SoundManager.cs     # Audio playback
│   │   │   └── EndGameManager.cs   # Win / lose handling
│   │   ├── Game Data Scripts/
│   │   │   └── GameData.cs         # PlayerPrefs persistence layer
│   │   ├── Scriptable Object Blueprints/
│   │   │   ├── Level.cs            # Level schema (grid, dots, goals)
│   │   │   └── World.cs            # World schema (ordered levels)
│   │   └── UI/
│   │       ├── LevelButton.cs      # Level-select button logic
│   │       ├── ConfirmPanel.cs     # Level confirmation popup
│   │       └── BackToGemLevel.cs   # Navigation back to level select
│   ├── Sounds/                 # Audio clips
│   └── TextMesh Pro/           # TMP fonts and shader assets
├── Packages/
│   └── manifest.json           # Unity package dependencies
├── ProjectSettings/            # Unity project configuration
└── README.md
```

---

## ⚙️ Configuring Levels

Levels are data-driven using **ScriptableObjects** — no code changes needed to design levels.

1. In the **Project** panel, navigate to `Assets/Scriptable Objects/`
2. Select a **Level** asset to configure:
   - **Width / Height** — board grid dimensions
   - **Dots** — gem prefab types available in this level
   - **Score Goals** — thresholds for 1, 2, and 3 stars
   - **Board Layout** — mark blank or breakable tiles at specific grid positions
3. Select the **World** asset to set the ordered list of levels

---

## 🏗️ Building the Game

1. Go to **File → Build Settings**
2. Select your target platform (PC, Mac, Android, iOS, WebGL, etc.)
3. Click **"Add Open Scenes"** to include both game scenes
4. Click **"Build"** and choose an output directory

---

## 📦 Key Packages

| Package | Version |
|---|---|
| Unity 2D Feature Set | 2.0.1 |
| TextMesh Pro | 3.0.7 |
| Timeline | 1.7.7 |
| Visual Scripting | 1.9.4 |
| Unity Test Framework | 1.1.33 |

---

## 🐛 Troubleshooting

| Problem | Solution |
|---|---|
| Missing scripts on GameObjects | Open the project with exactly **Unity 2022.3.62f1** |
| Packages not resolving | **Window → Package Manager → Refresh** |
| Blank board on Play | Assign a **World** ScriptableObject to the `Board` component in the scene |
| No sound | Confirm the `SoundManager` prefab is present in the scene |
| Level does not load | Clear PlayerPrefs via **Edit → Clear All PlayerPrefs** and try again |

---

## 📄 License

This project is for **educational and portfolio purposes only**.

---

<div align="center">

*Made with ❤️ using Unity 2022.3 LTS*

</div>
