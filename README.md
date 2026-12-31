# Descender Cool

An animated MelonLoader mod menu for Descenders (Steam), for offline and Bike Park riding.

**Status:** compiles, but has not been run in the game yet.

## Install
1. Install [MelonLoader](https://github.com/LavaGang/MelonLoader/releases) **0.5.7** (0.7.5 also supported) into Descenders.
2. Either copy `dist/DescenderCool.dll` into `Descenders/Mods/`, or (more reliable) download this repo
   and run `build.bat`, which compiles against your own game files and installs the DLL.

`dist/DescenderCool.dll` was built against the real MelonLoader 0.5.7 library, but against hand-written
stubs (`stubs/`) for Unity, not the real game files.

## Controls
| Key | Action |
|---|---|
| Insert / F7 | Open or close the ring menu |
| Hold V | Quick wheel: point with the mouse, let go to toggle |
| Q / E, Up / Down, Tab, Left / Right, Enter | Tabs, pick a mod, adjust, toggle (mouse works too) |
| B (hold) / J / H | Rocket boost / super jump / ice dash |
| G (hold) | Grapple to what you are looking at |
| K / N / T (hold) | Hover / air brake / rewind |
| Z / X | Air spin |
| F8 / F9 | Save spot / teleport back |

Ability keys only work once that mod is switched on (F8/F9 always work).

## Features
- **Ring menu:** ice-neon hub with clock, FPS and speed, glowing mod buttons, lightning and shockwaves, 5 themes
- **Trails:** rainbow, fire, sparkles, ice shards, twin orbs, lightning, shockwave, fireworks, snow
- **World:** low gravity, time warp, FOV, fog, midnight, starfield, disco (flashing)
- **HUD:** speedometer, top speed and air time, speed lines

Physics mods lock while other players are in your room.

## Credits
Original code. [DescendersSandboxModKit](https://github.com/NateHyden/DescendersSandboxModKit) by NateHyden
was consulted for basic facts (Unity and MelonLoader versions, rider object name). None of its code is
included: its license does not allow publishing derived versions.
