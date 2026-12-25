# #1164's numbers

Each term in float32 against double, 60 frames a second, 10 s at each hour, the worst of 16 instances (seeds, heights, places) from Seeded.Unit(1164, j). A visible step: a jump error of 0.05 rad or more (a noise cell counted as one cycle, 2 pi rad), or a flipbook moving in fewer than 8 steps a display frame.

## The clock itself: _Time.y as a float, frame to frame

| hour | its last digit (ulp) | a frame's step, shortest to longest | uneven |
|---|---|---|---|
| 1 h | 0.244 ms | 16.60 to 16.85 ms | 1% |
| 4 h | 0.977 ms | 16.60 to 17.58 ms | 6% |
| 8 h | 1.953 ms | 15.63 to 17.58 ms | 12% |
| 24 h | 7.813 ms | 15.63 to 23.44 ms | 47% |
| 72 h | 15.625 ms | 15.63 to 31.25 ms | 94% |

## Term by term: the worst jump error a frame (radians; flipbooks: steps a display frame), and the hour it first steps visibly

| term | file | fastest | 1 h | 4 h | 8 h | 24 h | 72 h | first visible | worst unevenness at 24 h |
|---|---|---|---|---|---|---|---|---|---|
| flipbook, torch's licks | FireOptions.hlsl Baked | 69.12 frames/s (_FireFps 69.12 (64/2 s x 1.6 x 1.35), + seed x 64) | 73.7 steps, 2.0e-2 of a drawing | 18.4 steps, 9.8e-2 of a drawing | 9.2 steps, 0.15 of a drawing | 2.3 steps, 0.85 of a drawing **x** | 0.6 steps, 2.85 of a drawing **x** | 8.4 h | 87% |
| flipbook, torch | FireOptions.hlsl Baked | 51.2 frames/s (_FireFps 51.2, + seed x 64) | 54.6 steps, 2.2e-2 of a drawing | 13.7 steps, 8.4e-2 of a drawing | 6.8 steps, 0.15 of a drawing **x** | 1.7 steps, 0.65 of a drawing **x** | 0.9 steps, 1.15 of a drawing **x** | 5.7 h | 117% |
| flipbook, bonfire and ship | FireOptions.hlsl Baked | 25.6 frames/s (_FireFps 25.6, + seed x 64) | 54.6 steps, 1.1e-2 of a drawing | 13.7 steps, 4.2e-2 of a drawing | 6.8 steps, 7.3e-2 of a drawing **x** | 1.7 steps, 0.32 of a drawing **x** | 0.9 steps, 0.57 of a drawing **x** | 5.7 h | 117% |
| flipbook at the issue's 16 a second | FireOptions.hlsl Baked | 16 frames/s (_FireFps 16 (the shader's default), + seed x 64) | 68.3 steps, 2.9e-3 of a drawing | 17.1 steps, 1.5e-2 of a drawing | 8.5 steps, 1.7e-2 of a drawing | 2.1 steps, 0.11 of a drawing **x** | 1.1 steps, 0.23 of a drawing **x** | 9.2 h | 47% |
| flame torn by day, finest | FireOptions.hlsl TornByDay | 23.45 cells/s ((uv.y x 2 - t x 2.6) x 2.2 x 4.1 + 23.1) | 9.7e-2 **x** | 0.49 **x** | 0.69 **x** | 2.26 **x** | 10.11 **x** | 0.4 h | 128% |
| flame tongue, finest octave | Flame.shader | 18.56 cells/s ((p.y x 1.26 - t x 3.38) x 4.3 - t x 4.03) | 7.9e-2 **x** | 0.41 **x** | 0.41 **x** | 1.98 **x** | 4.34 **x** | 0.7 h | 162% |
| fire volume, finest | FireOptions.hlsl FireVolume | 10.66 cells/s ((q.y x 1.5 - t x 2.6 + seed x 37) x 4.1 + 23.1) | 3.7e-2 | 0.16 **x** | 0.26 **x** | 0.85 **x** | 3.60 **x** | 1.2 h | 106% |
| ice surge's spray puffs, finest | IceSurge.shader | 10.81 cells/s ((x x 0.6 + (h x 11 - t x 5) x 0.8) / 0.37, x up to 2 km along) | 5.2e-2 **x** | 0.24 **x** | 0.35 **x** | 0.83 **x** | 3.58 **x** | 1.2 h | 139% |
| fire cards' sheets, finest | FireOptions.hlsl Sheets | 9.02 cells/s ((s.y x 0.5 - t x 0.55) x 4 x 4.1 + 23.1) | 2.4e-2 | 8.6e-2 **x** | 0.16 **x** | 1.02 **x** | 3.77 **x** | 2.1 h | 125% |
| heat shimmer | Flame.shader | 5 cells/s (world.y x 4 - t x 5, up to 20 m up) | 1.6e-2 | 6.5e-2 **x** | 0.13 **x** | 0.13 **x** | 1.05 **x** | 3.7 h | 38% |
| valley ground's flicker | ValleyCells.hlsl (Land.shader) | 2.9 cells/s (xz x 2.3 - t x 2.9, the valley up to 1 km out) | 9.2e-3 | 1.5e-2 | 0.11 **x** | 0.19 **x** | 0.48 **x** | 6.3 h | 97% |
| smoke puff, finest | Smoke.shader | 1.62 cells/s ((world.y x 0.08 - t x 0.3) x 5.4 - 1.7, up to 60 m up) | 5.2e-3 | 1.4e-2 | 5.1e-2 **x** | 0.12 **x** | 0.42 **x** | 7.6 h | 116% |
| smoke sheet's billows, finest | Smoke.shader | 0.92 cells/s ((t x 0.18 + centre.z x 0.9) x 5.1 - 2.7, up to 1 km out) | 8.2e-3 | 1.4e-2 | 3.9e-2 | 0.10 **x** | 0.20 **x** | 9.2 h | 153% |
| ice reflection's ripple | IceReflect.shader | 0.6 cells/s (hit.z x 1.6 - t x 0.6, up to 10 km out) | 4.7e-3 | 4.7e-3 | 1.4e-2 | 3.5e-2 | 0.13 **x** | 36.5 h | 78% |
| meteor's ice spray streaks | IceSpray.shader | 0.5 cells/s (world.y x 0.12 + t x 0.5 + 3) | 5.6e-4 | 2.9e-3 | 3.3e-3 | 2.1e-2 | 4.6e-2 | 72.8 h | 47% |
| underwater light shafts | Underwater.hlsl (Sea, Land, CliffRock, Reef) | 0.3 cells/s (out x 2.5 - t x 0.3) | 8.0e-4 | 2.3e-3 | 6.9e-3 | 1.8e-2 | 6.7e-2 **x** | 60.7 h | 78% |
| fire light's flicker | FireLight.hlsl (Grass, ForestTree, Land, Coals, Smoke) | 37 rad/s (sin(t x 37 + slot), slot 0 to 7) | 8.3e-3 | 5.4e-2 **x** | 0.13 **x** | 0.13 **x** | 0.62 **x** | 3.9 h | 41% |
| reef's sway | Reef.shader | 2.3 rad/s (sin(t x 2.3 + uv.y x 1.7)) | 7.3e-4 | 4.6e-3 | 8.5e-3 | 2.4e-2 | 8.7e-2 **x** | 36.5 h | 82% |
| coals' breath | Coals.shader | 1.7 rad/s (sin(t x (0.7 + c.z) + c.z x 40)) | 7.1e-4 | 3.1e-3 | 5.4e-3 | 2.1e-2 | 4.5e-2 | not by 96 h | 123% |
| ice wall and ice drift's bob | IceWall.shader, IceDrift.shader | 1.05 rad/s (t x 2pi / period + phase - (z x 0.012 + x x 0.004), up to 20 km out) | 6.1e-4 | 2.1e-3 | 4.0e-3 | 1.4e-2 | 4.5e-2 | not by 96 h | 134% |
| ice surge's swell | IceSurge.shader | 0.74 rad/s (sin(t x 2pi / 8.5 - x x 0.031 + ...), x up to 2 km) | 6.0e-4 | 1.4e-3 | 3.3e-3 | 1.1e-2 | 1.9e-2 | not by 96 h | 159% |
| small waves (control: wrapped at 120 s) | SmallWaves.compute | 65.5 rad/s (cos(omega x (GameClock.Now mod 120)), omega up to 65.5) | 6.9e-5 | 6.9e-5 | 6.9e-5 | 6.9e-5 | 6.9e-5 | not by 96 h | 0% |

## A wrapped clock: the worst term just before the wrap, for each wrap period

| wrap | worst jump error (rad), the term | the slowest flipbook's steps a frame | all smooth? |
|---|---|---|---|
| 60 s | 4.7e-3, ice reflection's ripple | 2359.3 | yes |
| 120 s | 4.7e-3, ice reflection's ripple | 1179.6 | yes |
| 300 s | 1.1e-2, flame torn by day, finest | 546.1 | yes |
| 600 s | 1.7e-2, flame torn by day, finest | 273.1 | yes |
| 1200 s | 3.8e-2, flame torn by day, finest | 136.5 | yes |
| 1800 s | 5.1e-2, flame torn by day, finest | 109.2 | **no** |
| 3600 s | 9.7e-2, flame torn by day, finest | 54.6 | **no** |
| 7200 s | 0.22, flame tongue, finest octave | 27.3 | **no** |
| 14400 s | 0.49, flame torn by day, finest | 13.7 | **no** |

## The seam at a wrap of 120 s and of 3600 s

A sine whose rate is a whole number of cycles over the wrap, and a flipbook whose frames are a whole number of its 64-frame loops, meet themselves at the seam; the rate moves by at most half a cycle over the wrap. A noise does not repeat in time: at the seam it jumps to an unrelated field, as much change at once as its own motion makes over the frames given, unless its hash is tiled in time over the cells given.

| term | at 120 s | at 3600 s |
|---|---|---|
| flipbook, torch's licks | none at 69.3333 (was 69.12, +0.31%) | none at 69.12 (was 69.12, 0.00%) |
| flipbook, torch | none at 51.2 (was 51.2, 0.00%) | none at 51.2 (was 51.2, 0.00%) |
| flipbook, bonfire and ship | none at 25.6 (was 25.6, 0.00%) | none at 25.6 (was 25.6, 0.00%) |
| flipbook at the issue's 16 a second | none at 16 (was 16, 0.00%) | none at 16 (was 16, 0.00%) |
| flame torn by day, finest | a pop worth 2.6 frames of its motion; tile over 2814 cells | a pop worth 2.6 frames of its motion; tile over 84427 cells |
| flame tongue, finest octave | a pop worth 3.2 frames of its motion; tile over 2228 cells | a pop worth 3.2 frames of its motion; tile over 66830 cells |
| fire volume, finest | a pop worth 5.6 frames of its motion; tile over 1279 cells | a pop worth 5.6 frames of its motion; tile over 38376 cells |
| ice surge's spray puffs, finest | a pop worth 5.6 frames of its motion; tile over 1297 cells | a pop worth 5.6 frames of its motion; tile over 38919 cells |
| fire cards' sheets, finest | a pop worth 6.7 frames of its motion; tile over 1082 cells | a pop worth 6.7 frames of its motion; tile over 32472 cells |
| heat shimmer | a pop worth 12 frames of its motion; tile over 600 cells | a pop worth 12 frames of its motion; tile over 18000 cells |
| valley ground's flicker | a pop worth 20.7 frames of its motion; tile over 348 cells | a pop worth 20.7 frames of its motion; tile over 10440 cells |
| smoke puff, finest | a pop worth 37 frames of its motion; tile over 194 cells | a pop worth 37 frames of its motion; tile over 5832 cells |
| smoke sheet's billows, finest | a pop worth 65.4 frames of its motion; tile over 110 cells | a pop worth 65.4 frames of its motion; tile over 3305 cells |
| ice reflection's ripple | a pop worth 100 frames of its motion; tile over 72 cells | a pop worth 100 frames of its motion; tile over 2160 cells |
| meteor's ice spray streaks | a pop worth 120 frames of its motion; tile over 60 cells | a pop worth 120 frames of its motion; tile over 1800 cells |
| underwater light shafts | a pop worth 200 frames of its motion; tile over 36 cells | a pop worth 200 frames of its motion; tile over 1080 cells |
| fire light's flicker | none at 37.0184 (was 37, +0.05%) | none at 36.9992 (was 37, 0.00%) |
| reef's sway | none at 2.3038 (was 2.3, +0.17%) | none at 2.3003 (was 2.3, +0.01%) |
| coals' breath | none at 1.6755 (was 1.7, -1.44%) | none at 1.7 (was 1.7, 0.00%) |
| ice wall and ice drift's bob | none at 1.0472 (was 1.0472, 0.00%) | none at 1.0472 (was 1.0472, 0.00%) |
| ice surge's swell | none at 0.733 (was 0.7392, -0.83%) | none at 0.74 (was 0.7392, +0.11%) |

## The noise hashes along time: distinct values among 256 consecutive lattice cells where each noise term has got to

FlameHash and SmokeHash begin with frac(c x 0.3183099 + 0.1), the 0.1031 hashes (UnderHash, ValleyCellsHash) with frac(c x 0.1031); as c grows, that frac keeps fewer values, and the noise along time comes back to the same few slices. 256 is whole.

| term | hash | 1 h | 4 h | 8 h | 24 h | 72 h |
|---|---|---|---|---|---|---|
| flame torn by day, finest | flame | 256 | 106 | 63 | 16 | 8 |
| flame tongue, finest octave | flame | 256 | 106 | 63 | 32 | 8 |
| fire volume, finest | flame | 256 | 191 | 107 | 32 | 16 |
| fire cards' sheets, finest | flame | 256 | 190 | 106 | 62 | 16 |
| heat shimmer | flame | 256 | 256 | 190 | 63 | 32 |
| valley ground's flicker | 0.1031 | 256 | 256 | 211 | 154 | 113 |
| smoke puff, finest | flame | 256 | 256 | 256 | 191 | 63 |
| smoke sheet's billows, finest | flame | 256 | 256 | 256 | 256 | 106 |
| underwater light shafts | 0.1031 | 256 | 256 | 256 | 256 | 256 |

## On the game's effects clock (X49): wrapped every 600 s (EffectClock.Loop), at 24 h and 72 h

| term | 24 h | 72 h | smooth |
|---|---|---|---|
| flipbook, torch's licks | 17988.6 steps a frame | 17988.6 steps a frame | yes |
| flipbook, torch | 26649.9 steps a frame | 26649.9 steps a frame | yes |
| flipbook, bonfire and ship | 26649.9 steps a frame | 26649.9 steps a frame | yes |
| flipbook at the issue's 16 a second | 16656.2 steps a frame | 16656.2 steps a frame | yes |
| flame torn by day, finest | 1.7e-2 rad | 1.7e-2 rad | yes |
| flame tongue, finest octave | 1.3e-2 rad | 1.3e-2 rad | yes |
| fire volume, finest | 6.6e-3 rad | 6.6e-3 rad | yes |
| ice surge's spray puffs, finest | 6.2e-3 rad | 6.2e-3 rad | yes |
| fire cards' sheets, finest | 6.5e-3 rad | 6.5e-3 rad | yes |
| heat shimmer | 2.0e-3 rad | 2.0e-3 rad | yes |
| valley ground's flicker | 1.6e-3 rad | 1.6e-3 rad | yes |
| smoke puff, finest | 1.0e-3 rad | 1.0e-3 rad | yes |
| smoke sheet's billows, finest | 3.3e-3 rad | 3.3e-3 rad | yes |
| ice reflection's ripple | 4.7e-3 rad | 4.7e-3 rad | yes |
| meteor's ice spray streaks | 1.8e-4 rad | 1.8e-4 rad | yes |
| underwater light shafts | 1.3e-4 rad | 1.3e-4 rad | yes |
| fire light's flicker | 1.4e-3 rad | 1.4e-3 rad | yes |
| reef's sway | 2.4e-4 rad | 2.4e-4 rad | yes |
| coals' breath | 2.2e-4 rad | 2.2e-4 rad | yes |
| ice wall and ice drift's bob | 7.2e-5 rad | 7.2e-5 rad | yes |
| ice surge's swell | 7.0e-5 rad | 7.0e-5 rad | yes |
| small waves (control: wrapped at 120 s) | 2.1e-3 rad | 2.1e-3 rad | yes |

22 of 22 terms smooth on the effects clock, measured over the 10 s before a wrap, where its float is coarsest.

