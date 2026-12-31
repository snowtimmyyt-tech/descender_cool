# Descender Cool

An animated MelonLoader mod menu for Descenders (Steam), for offline and Bike Park riding.

**Status:** compiles, but has not been run in the game yet.

## Install
1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) **0.7.5** into Descenders.
2. Either copy `dist/DescenderCool.dll` into `Descenders/Mods/`, or (more reliable) download this repo
   and run `build.bat`, which compiles against your own game files and installs the DLL.

`dist/DescenderCool.dll` was built against the real MelonLoader 0.7.5 library, but against hand-written
stubs (`stubs/`) for Unity, not the real game files.

## Controls
| Key | Action |
|---|---|
| Insert / F7 | Open or close the menu |
| Q / E, arrows, Enter | Switch tabs, move, adjust, toggle (mouse works too) |
| B (hold) | Rocket Boost |
| J | Super Jump |
| K (hold) | Hover |
| N (hold) | Air Brake |
| F8 / F9 | Save spot / teleport back |

Ride and ability keys only work once enabled in the menu (F8/F9 always work).

## Features
- **Menu:** elastic slide-in, comet border, floating embers, click bursts, wavy title, 5 themes
- **Trails:** rainbow, fire, sparkles, landing explosion, fireworks, snow
- **World:** gravity, game speed, FOV, fog
- **HUD:** speedometer, speed lines, disco mode (flashing colours)

Physics mods lock while other players are in your room.

## Credits
Original code. [DescendersSandboxModKit](https://github.com/NateHyden/DescendersSandboxModKit) by NateHyden
was consulted for basic facts (Unity and MelonLoader versions, rider object name). None of its code is
included: its license does not allow publishing derived versions.
