# A.D.S — Aim Down Sight

A MelonLoader mod for **Schedule I** that adds an Aim Down Sight (ADS) system to all weapons in the game.

## Requirements

| Requirement | Version |
|---|---|
| Schedule I | latest |
| MelonLoader | 0.7.1+ |
| S1API | latest |

## Installation

1. Install [MelonLoader](https://melonwiki.xyz/) for Schedule I
2. Install [S1API](https://www.nexusmods.com/schedule1/mods/) (required dependency)
3. Download the latest `Kowyx_ADS.dll` from [Releases](../../releases)
4. Place it in your `Schedule I/Mods/` folder

## Features

- ADS mechanic for all weapons
- Per-weapon FOV profiles
- Smooth camera transitions
- Multiplayer compatible

## Building from Source

```bash
# 1. Update GameDir in Directory.Build.props
cd ADSMod
dotnet build --configuration Release
# Output: Schedule I/Mods/Kowyx_ADS.dll
```

## License

All rights reserved — Kowyx
