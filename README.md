# unity-othello

A repository for building an Othello (Reversi) game with the same specification in both **Unity** and **TypeScript** to compare and learn language characteristics, design approaches, and development workflows.

> **日本語版はこちら:** [README.jp.md](./README.jp.md)

## Motivation & Purpose

To design new board games smoothly in the future, I felt it was essential to understand the characteristics, architecture, and build workflows of both **Unity** and **TypeScript**.

By implementing the same Othello rules in both environments, this project aims to compare and explore:

- **Spatial & Rendering Approaches:** Managing state and user interaction in Unity (3D scene, `Raycast`, and `GameObject` rotation) versus TypeScript (browser-based 2D array and DOM/UI).
- **Game Logic Design:** Organizing 8x8 board state, 8-directional sandwich detection, and disc flipping cleanly across environments.
- **Development Experience & Sharing:** Iterating inside the Unity editor versus quick verification and browser accessibility in a web environment.

## Current Implementation

- **8x8 Board & Initial Setup:** Board generation with standard center placement (White at `(3,3)` and `(4,4)`, Black at `(3,4)` and `(4,3)`).
- **Camera View Adjustment:** Top-down camera positioning for easier testing (around Position `(3, 8, 3)` and Rotation `(90, 0, 0)`).
- **Click Placement & Turn Switching:** Raycast-based cell selection and turn alternation.
- **8-Directional Flip Logic:** Scanning all 8 directions from the clicked cell and flipping opponent discs only when a valid sandwich is formed.

## Development Environment

- **Unity:** `6000.6.12f1` (Unity 6)
- **Language:** C#
- **Version Control:** Git / GitHub (`Tsuttchiii-1208/unity-othello`)

## How to Run

1. Clone or download this repository to your local machine.
2. Open the project folder via **Unity Hub** using Unity `6000.6.12f1`.
3. Open `Assets/Scenes/SampleScene.unity` and click **Play** (▶) to click cells on the board.

## Planned Next Steps

- Automatic pass handling when a player has no valid moves, plus game-over and winner evaluation.
- UI for displaying current turn, disc counts, and match results.
- Notes comparing this implementation with the TypeScript version (`typescript-othello`).
