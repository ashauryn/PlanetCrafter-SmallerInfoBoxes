# Smaller Info Boxes

A configurable mod for **The Planet Crafter** that shrinks the item info box — the
description / recipe panel that pops up when you hover an item in inventories,
crafting stations, blueprints, and the space trading screen.

By default the vanilla info box is large enough to cover the rest of the item
grid, hiding other items while you read one. This mod scales it down so you can
see the grid behind it, and optionally makes the grey background translucent.

## Features

- **Scale** the info box smaller (or larger) — affects every screen that uses it.
- **Translucent background** option: fade only the grey panel, while text and
  item icons stay fully opaque and readable. Ingredient availability greying
  (dim = you don't have it) is preserved.
- **Automatic position correction** so the shrunk box stays anchored next to the
  hovered item instead of drifting away.
- Everything is configurable; sensible defaults out of the box.

## Configuration

Settings live in `BepInEx/config/ashauryn.theplanetcrafter.infoboxscaler.cfg`,
generated on first launch. Edit and relaunch to apply.

| Section | Key | Default | What it does |
|---|---|---|---|
| Size | `Scale` | `0.5` | Box scale. 1.0 = vanilla; lower shrinks it. |
| Appearance | `BackgroundOpacity` | `0.9` | Grey background opacity. 1.0 = vanilla; lower = more see-through. Text/icons stay opaque. |
| Position | `CorrectPosition` | `true` | Keep the box anchored to the hovered item when scaled. |
| Position | `EnableExtraOffset` | `false` | Enable a manual position nudge for fine-tuning. |
| Position | `ExtraOffsetX` / `ExtraOffsetY` | `0` | The manual nudge amounts (only used if EnableExtraOffset is true). |

## Requirements

- The Planet Crafter
- BepInEx 5 (the Planet Crafter BepInExPack)

## Installation (manual)

1. Install BepInEx for The Planet Crafter if you haven't already.
2. Drop `InfoBoxScaler.dll` into `BepInEx/plugins/` (a subfolder is fine).
3. Launch the game once to generate the config, then edit to taste.

## Compatibility

Single-player and multiplayer safe — this is a purely client-side visual change
and does not affect game logic, saves, or other players.

## Building from source

1. Install the .NET SDK and the BepInEx plugin template:
   `dotnet new install BepInEx.Templates --nuget-source https://nuget.bepinex.dev/v3/index.json`
2. Clone this repo.
3. Copy `solution_private.targets.example` to `solution_private.targets` and edit
   `<GameDir>` to point at your Planet Crafter install. (This file is gitignored
   because the install path is machine-specific.)
4. Build: `dotnet build InfoBoxScaler -c Release`
   The compiled `InfoBoxScaler.dll` auto-copies into your game's
   `BepInEx/plugins/AshAuryn - (UI) Smaller Info Boxes/` folder.

## License

Released under **Creative Commons Attribution (CC BY 4.0)**. You are free to
share and adapt, including for your own mods, as long as you give appropriate
credit. See the LICENSE file.

## Credits

Made by AshAuryn.
