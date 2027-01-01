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
| U (hold) / L | Jetpack / launch |
| P / O / I | Spawn ramp / box wall / run timer |
| 1-4 (Shift saves) | Spot book |

Ability keys only work once that mod is switched on (F8/F9 always work).

## Features
- **Menu effects:** cinematic opening (click or Enter skips it) and closing sequence, storm clouds and lightning, ripple rings, crystal shards, orbit streaks, pointer beam, aurora, shooting stars, black hole, warp streaks, pulses, mouse sparkles (FX button: max, low, off)
- **Ring menu:** ice-neon hub with clock, FPS and speed, glowing mod buttons, lightning and shockwaves, 5 themes
- **Trails:** rainbow, fire, sparkles, ice shards, twin orbs, lightning, shockwave, fireworks, snow
- **World:** low gravity, time warp, FOV, fog, midnight, starfield, disco (flashing)
- **HUD:** speedometer, top speed and air time, speed lines

Physics mods lock while other players are in your room.

## Extra mods 
- **Ride:** jetpack (U), launch (L), feather fall, sticky tyres, no wobble, bouncy bike, auto pedal, turbo wind, heavy bike, spot book (1-4, Shift saves)
- **World:** drunk cam, camera shake, dutch angle, upside down, speed zoom, lights out, mute, exploding props, earthquake, ramp spawner (P), box wall (O), random gravity, chaos mode
- **More:** ghost rider, rainbow rider, rider size, headlight, disco torch, run timer (I), crosshair, compass, altitude, G-meter, stunt score

- **Even more:** backflip (F), barrel roll (M), tornado, parachute (Space), blink (Y), auto checkpoint (Backspace), bubbles, galaxy, toxic cloud, halo, meteors, confetti, code rain, key display, trip meter, speed graph, session clock

- **Fifty more (129 total):** 15 trails, 8 weather types, 10 screen filters, 10 physics tricks (nitro on Left Ctrl, air steer A/D, air dive S), 7 readouts

- **One hundred more (229 total):** 20 trails, 15 auras, 12 weather types, 10 skies, 10 cameras, 15 screen effects, 10 tricks, 8 readouts
- **Tabs:** Ride, Tricks, Trails, Auras, Weather, World, Camera, Screen, Rider, HUD

## Sandbox-style set (268 switches in total)
- Riding: acceleration, quick brake, auto balance, center of mass, hop/wheelie/lean/rotation/air control, pump, fly, instant respawn (R), ice grip
- World: time of day, sky colour, hide foliage, storm, music off
- Fun: big head, cartoon squash, trail painter, airhorn (Home)
- Modes: boulder dodge, avalanche, lava rising, police chase, survival, trick attack, ghost record and play
- Graphics: shadows, anti-aliasing, vsync, textures, detail, hide game HUD
- Menu: Faves tab (F4), custom key per mod (F5), menu size

Not included because they need the game's own code: career and unlocks, outfits and presets, bike switching and setup, map changing, object placer, chat and player finder, post-processing.

## Credits
Original code. [DescendersSandboxModKit](https://github.com/NateHyden/DescendersSandboxModKit) by NateHyden
was consulted for basic facts (Unity and MelonLoader versions, rider object name). None of its code is
included: its license does not allow publishing derived versions.
