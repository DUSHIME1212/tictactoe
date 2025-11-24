# TicTacToe Unity Game

## Description
This is a TicTacToe game built using Unity. It supports two main game modes:
- Human vs Human
- Human vs AI (with various difficulty levels)

The game features an intuitive UI with turn indication, strikethrough effects for winning lines, and options to reload the game or return to the main menu.

## Features
- Play against another human or an AI opponent.
- AI difficulty settings (Easy, Medium, Hard).
- Visual indicators for game state and winning lines.
- Responsive UI buttons for restarting the game or returning to the main menu.

## How to Play
- Players take turns to place their marks (X or O) on a 3x3 grid.
- The first player to align three marks in a row, column, or diagonal wins.
- If all cells are filled without a winner, the game results in a draw.
- In Human vs AI mode, the AI will automatically make its move after the human player.

## Setup / Installation
1. Open the project using Unity Editor (recommended version: Unity 2020 or later).
2. Open the main scene (usually located in `Assets/Scenes` or as specified).
3. Press Play to test the game within the Unity Editor.
4. To create builds, use the Unity Build Settings for your target platform.

## Controls
- **Reload Button:** Resets the current game board to start a new match.
- **Main Menu Button:** Returns to the main menu scene where game mode and difficulty settings can be changed.

## Project Structure Overview
- `Assets/scripts/UI/` - Contains UI-related scripts, including the core GameController.
- `Assets/scripts/GameLogic/` - Contains game logic and rules implementation.
- `Assets/scripts/AI/` - AI strategies and difficulty settings.
- `ProjectSettings/` - Unity project configuration files.
- Other folders include standard Unity folders for assets, libraries, and build outputs.


