# Syntax Saga — 2D Game-Based Learning for Basic Coding

An educational pixel-art game built in Unity that teaches sequential C programming execution. Players pick up code blocks and place them in the right order to solve puzzles, guided by Gunther the penguin and Carl the mentor NPC.

![Syntax Saga gameplay](https://umiasanagi.github.io/hasif-portfolio/images/syntax-1.png)

> **Status:** in development. This is my final year project (PSM) at Universiti Malaysia Pahang Al-Sultan Abdullah.

## What I built

- **Code-block puzzles:** players carry command blocks and drop them into snap zones, with a live preview. The puzzle manager checks the order against the correct sequence.
- **Logic Meter:** a meter that fills as correct logic is added and changes colour by value.
- **Timer & hints:** each puzzle has a 2-minute timer. After it runs out a hint appears, which lowers the maximum score.
- **Grading:** a completion summary with star grades.
- **Dialogue system:** NPC conversations with branching choices, interaction prompts and signposts.
- **Progression:** a game manager (singleton) saves progress, so Level 2 unlocks only after Level 1.
- **Menus & audio:** main menu, level select, pause menu (Esc) and volume sliders.
- **Player & world:** 2D player controller, camera follow, doors, scene transitions and hazards that restart the level.

## Screenshots

| | |
|---|---|
| ![Puzzle](https://umiasanagi.github.io/hasif-portfolio/images/syntax-2.png) | ![Dialogue](https://umiasanagi.github.io/hasif-portfolio/images/syntax-3.png) |

## Code

The C# gameplay scripts are in [`Scripts/`](Scripts). Art, audio and fonts came from third-party asset packs, so they aren't included here because of their licences.

## Tech

- Unity 2022.3.61f1
- C#
- TextMeshPro
- Unity UI
- Animator
- Audio Mixer

## Author

**Muhammad Hasif Fikri**: [Portfolio](https://umiasanagi.github.io/hasif-portfolio/) · Solo developer
