# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build & Run

```bash
# Build
dotnet build

# Run
dotnet run

# Build Release configuration
dotnet build -c Release
```

Build both configurations before handing over a change: editor code is only in Debug.

To use the editor and debug windows, run `cargo run` in `..\mg-interface` and open
`ChuzzleClone.csproj` there.

See `AGENTS.md` for how to propose changes before editing.

## Architecture

This is a **MonoGame DesktopGL** game targeting `.NET 10.0`. It's a clone of the puzzle game Chuzzle: a grid of balls with match, drag and explosion animations.

### Solution structure

- **`ChuzzleClone.csproj`** — the game executable project, references:
  - `MonoGame.Framework.DesktopGL` (3.8.5) for rendering, input, and audio
  - `mgcore` (`..\mgcore\mgcore.csproj`) — the shared game-engine library, a sibling project outside this repo

| Path | Role |
|---|---|
| `Program.cs` | Runs `Game1` through `mgcore.GameHost.Run` |
| `Game1.cs` | Window setup, the `SceneManager` and the first scene |
| `GameScripts/Scenes` | One class per scene; the scene editor writes new ones here |
| `GameScripts` | Game logic: `Grid`, `Ball` and their textures |
| `DebugWindows` | Windows shown in mg-interface (Debug only) |
| `Content` | Assets, built by the MonoGame Content Pipeline from `Content.mgcb` |

`Game1` holds no gameplay. Each scene loads its content in `Load()` and runs in `Update(GameTime)`; mgcore draws the entities added to its `Render`.

### mgcore dependency

`mgcore` provides entities, scenes, the camera, saving and the editor; see `..\mgcore\README.md`. When implementing core game systems, consider whether they belong in `mgcore` (reusable) or `ChuzzleClone` (game-specific).

### Editor-only code

Files ending in `.editor.cs` are compiled only in Debug. Elsewhere, wrap uses of their types in `#if DEBUG`.

### IDE / Editor

The `.idea\` directory contains Rider project settings. The solution file is `ChuzzleClone.sln`.
