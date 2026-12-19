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

## Architecture

This is a **MonoGame DesktopGL** game targeting `.NET 10.0`. It's a clone of the puzzle game Chuzzle, currently at the blank 2D template stage.

### Solution structure

- **`ChuzzleClone.csproj`** — the game executable project, references:
  - `MonoGame.Framework.DesktopGL` (3.8.5) for rendering, input, and audio
  - `mgcore` (`..\mgcore\mgcore.csproj`) — a shared game-engine/utility library (not yet created; lives outside this repo as a sibling project)

### Entry point

`Program.cs` creates a `Game1` instance and calls `game.Run()`. All MonoGame lifecycle methods are in `Game1.cs`:

| Method | Role |
|---|---|
| `Initialize()` | One-time setup (graphics, services) |
| `LoadContent()` | Load assets via `Content.Load<T>()` |
| `Update(GameTime)` | Per-frame game logic |
| `Draw(GameTime)` | Per-frame rendering via `SpriteBatch` |

`Content.RootDirectory` is set to `"Content"` — game assets (textures, fonts, audio) go there and are managed by the MonoGame Content Pipeline.

### mgcore dependency

The `mgcore` project is a sibling directory (`..\mgcore\`) that does not yet exist. It's intended as a reusable game framework layer. When implementing core game systems (board logic, animation helpers, scene management), consider whether they belong in `mgcore` (reusable) or `ChuzzleClone` (game-specific).

### IDE / Editor

The `.idea\` directory contains Rider project settings. The solution file is `ChuzzleClone.sln`.
