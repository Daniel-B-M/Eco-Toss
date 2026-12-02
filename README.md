# Eco-Toss

Educational Unity game about sorting waste: the player throws everyday waste into the correct bin (white, green or black) while the neighborhood reacts to each choice. The goal is to raise **Civic Karma** to 100 before it drops to 0.

> **Status: final release (v3.0).** Functional prototype with win, lose and restart conditions, published on itch.io.

## Play
Play it in the browser on itch.io: https://daniel-b-m.itch.io/eco-toss

## How to play
- Read the waste shown on screen and throw it into the right bin before the 5-second timer runs out.
- Correct throws raise Civic Karma (streaks give a bonus); wrong bins and misses lower it.
- **Win:** Karma reaches 100. **Lose:** Karma reaches 0. Restart or go back to the main menu from the end screen or the pause menu.

## Controls
| Action | Mouse | Keyboard |
| --- | --- | --- |
| Aim | Move the mouse | W A S D / Arrow keys |
| Charge and throw | Hold and release left click | Hold and release Space |
| Pause | — | P / Esc |
| Menus | Click | Arrow keys + Space / Enter |

## Accessibility (WCAG 2.2 / UDL)
- **Timing adjustable (2.2.1):** the aiming timer can be turned off in *Pause → Settings*.
- **Redundant feedback:** high-contrast text banner shown together with sound and VFX for every result.
- **Keyboard only (2.1.1):** the whole game can be played without a mouse.
- **One-hand play:** Space works both to throw and to select in menus.
- **Auto pause** when the window or browser tab loses focus.
- Bins use pictograms and text labels, not only color.
- Separate volume sliders (master, music, SFX).

## Tech
- **Unity 6000.3.16f1**, Universal Render Pipeline (URP 17.3)
- Input System 1.19, uGUI + TextMesh Pro
- Build target: **WebGL** (Gzip compression with decompression fallback)
- Scenes: `MainMenu` (start scene), `Gameplay`
- Patterns: Singleton (`GameManager`, `AudioManager`), Observer (`GameEvents`), Object Pooling (`WastePool`), state machine (`GameState`)

## Project structure
```
Assets/EcoToss/
├── Scripts/
│   ├── Core/       GameManager, GameEvents, GameState, WasteData
│   ├── Gameplay/   SpawnManager, WasteThrower, AimTimer, KarmaSystem, WastePool
│   ├── Feedback/   NPC reactions, VFX, accessible banner
│   ├── Audio/      AudioManager
│   └── UI/         HUD, pause and settings, end screens, main menu
├── Art/            3D models and 2D sprites
├── Audio/          Music and SFX
└── Scenes/         MainMenu, Gameplay
```

## How to open the project
1. Clone the repository (`main` branch, tag `v3.0`).
2. Add the folder in Unity Hub and open it with Unity 6000.3.16f1.
3. Open `Assets/EcoToss/Scenes/MainMenu.unity` and press Play.

## Git workflow
Feature branches `prog/<module>` → `develop` → `main`. Releases are tagged on `main` (`v2.0`, `v3.0`).

## Team
Daniel Bonilla Martínez · Jason Kim Rincon · Andrés Valbuena Almeida
UNAD — Programación para Videojuegos (213027), Group 08
