# Corpse

<img width="640" height="480" alt="headhunters_231144_round_00" src="https://github.com/user-attachments/assets/d5b426c8-a1ce-4f69-bfb8-935f775332e0" />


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

<img width="681" height="232" alt="image" src="https://github.com/user-attachments/assets/cb0a6adb-5ce8-4b7e-b80f-fe38fac4b313" />

<img width="614" height="214" alt="image" src="https://github.com/user-attachments/assets/383f8ba6-1ea0-4967-b8eb-f1c68cb8a4d7" />

<img width="743" height="415" alt="image" src="https://github.com/user-attachments/assets/380f7aff-ccf8-47cc-9120-464357629e19" />

## Settings

| Setting | Purpose |
|---------|---------|
| Variant activated even when variant is not selected | apply the effect even when the variant is unticked |
| Activated For | `All` (every player) or `Purple` (the purple archer only) |

## Settings from the variant screen

Every setting below is also reachable **without leaving the versus screen**: highlight
this mod's variant box and press the **left upper shoulder** (`Alt2`). A small window
opens on the settings that matter, and the button is announced in the guide at the
bottom.

Changes are written to disk immediately. FortRise only saves settings when leaving its
own Options menu, so a value changed here - or right before quitting - used to be lost.

> The window recognises its own box by the label the game *displays*, ignoring case and
> spaces. Comparing it letter for letter with the registered name never matched: the game
> shows variant titles in **capitals** (`BLACKHOLE` for `BlackHole`), and the failure was
> completely silent - no sound, no message, nothing.
>
> It is also re-anchored on the camera every frame. Menu entities live on a layer that
> **scrolls**, so a window placed at a fixed position stayed where the list was when it
> opened - drawn, but above the visible area as soon as you had scrolled down.

## Build / deployment

| Script | Purpose |
|--------|---------|
| `script/release.bat` | build, then assemble into `release/` |
| `script/deploy.bat` | copy `release/` into the TowerFall `Mods` folder |
| `script/release_deploy.bat` | both, one after the other |

Paths (game folder, module name) are set in `script/config.bat`.
