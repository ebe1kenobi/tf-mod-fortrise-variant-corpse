# Corpse

A variant that leaves **player corpses** lying on the ground after death instead
of removing them. Can apply to everyone or to the purple archer only.

A mod for **FortRise 5** (>= 5.3.3). The FortRise 4 version (`tf-mod-fortrise-variant-corpse`) is no longer maintained: fixes and new features only land in this repository.

## Installation

1. Install FortRise 5 and start the game through `FortRise.exe`.
2. Copy `release/corpse` (or the shipped folder) into `<TowerFall>/FortRise/Mods/`.

Settings are under **Options > Mods > Corpse**.
Data and log files live in `<TowerFall>/FortRise/Saves/Corpse/` and `<TowerFall>/FortRise/Logs/`.

## Usage

Tick the **Corpse** variant on the versus variants screen, or turn on the
"Variant activated even when variant is not selected" setting.

> All my mods declare the same `Header` (`EBE1 MODS`), so their variants are
> grouped into a **single column** of the variants screen instead of one column
> per mod.

## Settings

| Setting | Purpose |
|---------|---------|
| Variant activated even when variant is not selected | apply the effect even when the variant is unticked |
| Activated For | `All` (every player) or `Purple` (the purple archer only) |

## Build / deployment

| Script | Purpose |
|--------|---------|
| `script/release.bat` | build, then assemble into `release/` |
| `script/deploy.bat` | copy `release/` into the TowerFall `Mods` folder |
| `script/release_deploy.bat` | both, one after the other |

Paths (game folder, module name) are set in `script/config.bat`.
