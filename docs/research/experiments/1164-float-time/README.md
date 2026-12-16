# #1164: shaders on Unity's float time over a long session

**Verdict: take it.** Several of the 21 terms start to step before a 12-hour session ends, and a few go wrong within
the first hours. The fire goes first. Its finest noise is past the line at 0.4 to 2 hours, the firelight's flicker on the
ground, grass and trees at 4 hours, and the flipbook at 6 to 8 hours (not 8 to 24 as the issue guessed: the game plays
it 1.6 to 4.3 times faster than the shader's 16 a second). The heat shimmer goes at about 4 hours, the valley's burning
ground at 6, and the smoke at 8 to 9. After a day every frame's step on the fire is uneven by about 100% or more, and the
flame and smoke noise also come back to the same few slices in time.
A clock the game sets, wrapped in double before it becomes a float (as the small waves already have), keeps all of them
smooth. The wrap has to be seamless, and that is most of the task's work.

The one thing only Unity can tell is the exact hour a *finest octave* first shows: it carries 15 to 20% of its
noise. Past 8 hours the errors are a whole cell or more and the drawings skip, so the verdict does not wait on it.

## The question

17 shader files read Unity's `_Time.y`, a float of seconds since the scene loaded, which grows for as long as a host
stays in the game. After 8 hours a float second holds only to about 2 ms. At which hour does each term start to step or
stutter, and do they need a wrapped clock as the small waves have (`SmallWaves.Loop`, 120 s)? From xen-42's "What's up
with Video Game Solar Systems?" (the video notes' `world-2026-12-16-xen42-solar-system-precision.md`, on `chore/T162-video-research`).

## What was built

`core/Experiments/E1164/`, a console program that changes nothing the game runs:

- **`TimeTerms.cs`** lists every `_Time` use in `unity/Assets/Boat/**/*.shader|hlsl|compute`, 21 terms in all. Each
  one is written as its shader works it out, operation by operation in `float`, and again in `double`. Each uses its
  fastest rate (the finest noise octave, the fastest sine, the flipbook's real `_FireFps`) and its large offsets: the
  fire's `seed * 64`, the coals' `c.z * 40`, and places up to 1 km out (the valley, the smoke) or 2 to 20 km out (the ice).
- **The measure.** At 1, 4, 8, 24 and 72 hours, 10 s at 60 fps, it records the worst of 16 instances. Their seeds,
  heights and places come from `Seeded.Unit(1164, j)`. For each term it records:
  - the largest error in one frame's jump against the double's jump;
  - how uneven the steps are (longest minus shortest, against the mean);
  - for the flipbooks, how many float steps one display frame moves through.
- **What counts as visible**, the issue's rule:
  - a jump error of 0.05 rad, where a noise cell counts as one cycle (2π);
  - or a flipbook moving in fewer than 8 steps a display frame.

  The first hour a term goes visible is found by a scan every 3 minutes up to 96 h.
- **A wrapped clock** was tried at wraps of 60 s to 4 h, measuring the worst term just before each wrap. The program
  also measured what each term does at the seam, and what the noise hashes keep as their lattice coordinate grows.

`dotnet run -c Release --project core/Experiments/E1164 -- docs/research/experiments/1164-float-time` writes `numbers.md` and
both pictures in about 25 s.

## Rounds

1. **The issue's list at 16 a second.** The flipbook went visible at 9.2 h (8.5 steps a frame at 8 h, 2.1 at 24 h), as
   the issue guessed.
2. **The rates the game really uses.** `FireOption` sets `_FireFps` to 64 frames over the sheet's loop × 1.6: 25.6 for
   the bonfire and the ship, 51.2 for the torch, and 69.12 for the torch's licks. Fire B has been the game's fire since
   X38. The steps a frame hardly change with the rate, since both the step and the float's last digit scale with it. The
   error in the drawing does change: at 24 h the licks are 0.85 of a drawing off. The fastest terms are the fire's
   finest noise octaves, not the flipbook. `TornByDay` (the torch by day) moves 23 cells a second, the tongues' fine octave
   18.6.
3. **Wrap periods and seams** (below).
4. **The noise hashes.** `FlameHash` and `SmokeHash` begin with `frac(c × 0.318 + 0.1)`. Where the flame's time
   coordinate has got to after 24 h, 256 consecutive cells give only 16 to 32 distinct values (8 at 72 h). Along time,
   the noise comes back to the same few slices. This is a second fault, beside the stepping, and the same wrap fixes it.

## What it showed

### The clock itself

| hour | float's last digit | a 60 fps frame's step | uneven |
|---|---|---|---|
| 1 h | 0.24 ms | 16.60 to 16.85 ms | 1% |
| 8 h | 1.95 ms | 15.63 to 17.58 ms | 12% |
| 24 h | 7.8 ms | 15.63 to 23.44 ms | 47% |
| 72 h | 15.6 ms | 15.63 to 31.25 ms | 94% |

### Term by term (worst jump error a frame, radians; a noise cell = 2π; **x** visible)

| term | fastest | 1 h | 8 h | 24 h | first visible |
|---|---|---|---|---|---|
| flame torn by day, finest (`FireOptions.hlsl`) | 23.5 cells/s | 0.097 **x** | 0.69 **x** | 2.3 **x** | **0.4 h** |
| flame tongue, finest octave (`Flame.shader`) | 18.6 cells/s | 0.079 **x** | 0.41 **x** | 2.0 **x** | **0.7 h** |
| fire volume, finest (option C) | 10.7 cells/s | 0.037 | 0.26 **x** | 0.85 **x** | 1.2 h |
| ice surge's spray puffs | 10.8 cells/s | 0.052 **x** | 0.35 **x** | 0.83 **x** | 1.2 h |
| fire cards' sheets (options D, E) | 9.0 cells/s | 0.024 | 0.16 **x** | 1.0 **x** | 2.1 h |
| heat shimmer (`Flame.shader`) | 5 cells/s | 0.016 | 0.13 **x** | 0.13 **x** | 3.7 h |
| fire light's flicker (grass, trees, ground, coals, smoke) | 37 rad/s | 0.008 | 0.13 **x** | 0.13 **x** | 3.9 h |
| flipbook, torch and bonfire (steps a frame) | 51.2, 25.6 frames/s | 55 | 6.8 **x** | 1.7 **x** | 5.7 h |
| valley ground's flicker (`ValleyCells.hlsl`) | 2.9 cells/s | 0.009 | 0.11 **x** | 0.19 **x** | 6.3 h |
| smoke puff, finest | 1.6 cells/s | 0.005 | 0.051 **x** | 0.12 **x** | 7.6 h |
| flipbook, torch's licks (steps a frame) | 69.1 frames/s | 74 | 9.2 | 2.3 **x** | 8.4 h |
| smoke sheet's billows | 0.92 cells/s | 0.008 | 0.039 | 0.10 **x** | 9.2 h |
| ice reflection's ripple | 0.6 cells/s | 0.005 | 0.014 | 0.035 | 36 h |
| reef's sway | 2.3 rad/s | 0.0007 | 0.009 | 0.024 | 36 h |
| underwater light shafts | 0.3 cells/s | 0.0008 | 0.007 | 0.018 | 61 h |
| meteor's ice spray | 0.5 cells/s | 0.0006 | 0.003 | 0.021 | 73 h |
| coals' breath, ice wall and drift's bob, ice surge's swell | 0.7 to 1.7 rad/s | under 0.001 | under 0.005 | under 0.015 | not by 96 h |
| small waves (control, wrapped at 120 s) | 65.5 rad/s | 0.00007 | 0.00007 | 0.00007 | never |

Every column, the 4 h and 72 h ones and the unevenness: `numbers.md`.

![The worst jump error against hours, four terms](jump-by-hour.svg)

The flipbook's blend over 10 display frames: at 1 h the float follows the double; at 24 h the bonfire's blend lands only
on quarters and the torch's licks on halves, skipping drawings:

![The fire flipbook's blend over 10 frames at 1 h and 24 h](flipbook-blend.svg)

### A wrapped clock

| wrap | worst jump error just before it | smooth? |
|---|---|---|
| 120 s | 0.005 rad | yes |
| 600 s | 0.017 rad (flame torn by day) | yes |
| 1200 s | 0.038 rad | yes |
| 1800 s | 0.051 rad | no |
| 3600 s | 0.097 rad | no |

Any wrap up to 20 minutes keeps every term smooth for ever. **The seam is the work:**

- **Sines and the flipbook** meet themselves at the seam if each rate is a whole number of cycles over the wrap (or a
  whole number of its 64-frame loops), as the small waves round each `omega` to `_Omega0`. At 120 s that moves a rate by
  at most 1.4% (the coals' 1.7 rad/s to 1.676), and at 600 s by under 0.8% (half a cycle over the wrap, against the slowest, 0.7 rad/s). Rates that differ by instance (the coals'
  `0.7 + c.z`, the ice's `2π / (6 + 0.6 √size)`) must be rounded in the shader, from a global for the wrap's
  `2π / P`.
- **A noise does not repeat in time.** At the seam it jumps to an unrelated field. For the fire's finest octave that is
  only 2.6 frames of its own motion at once, but the smoke would pop by 37 to 65 frames' worth and the underwater shafts by
  200, every wrap. So each noise's hash has to tile along time over the wrap: `fmod` of the lattice cell by
  `rate × P` cells, rounded to whole cells. That is 36 to 2,800 cells at 120 s, and 180 to 14,000 at 600 s. Where time
  shares an axis with a place (`y × 4 - t × 5`), the pattern then also repeats in space every that many cells, far
  enough not to be seen. The other way is to blend from the old field to the new over a second before each seam, which
  costs two noise reads during that second.

## Verdict and the real task

**Take it.** The task, small to medium:

1. **The clock.** One global, set once a frame from `GameClock` and wrapped in double before the cast:
   `Shader.SetGlobalFloat(..., (float)(GameClock.Now % P))`, with `P` = 600 s (a multiple of the small waves' 120) and
   its `2π / P` beside it.
2. **The 17 shaders.** Each reads the global in place of `_Time.y`. Sine rates and `_FireFps` are rounded to whole
   cycles or loops over `P`, in the shader where they differ by instance. Each time noise's hash tiles over its whole
   cells (`FlameNoise`, `SmokeNoise`, `UnderNoise`, `ValleyCellsNoise`, `IceNoise2`, `SprayNoise`, the fire options'
   `FireFbm`).
3. **The proof.** A C# test of the wrap (the global's float step stays under a few µs at any hour), and a Unity film of
   the bonfire, the torch and the smoke across a seam with the clock set to 24 h, before and after.

The lint already forbids Unity's `Time` in scripts. A lint rule for `_Time` in our shaders would keep the fault from
coming back.

### Side notes for the curator

- `_Time` does not follow `GameClock`: not its pause, not its hurry while resting, and not the host's clock that two
  players share. A clock from `GameClock` makes two players' fires flicker together. It also makes them race while
  resting hurries the clock, which may not be wanted for flames. The task should choose: `GameClock.Now`, or its own
  unhurried count.
- `_Time.y` is the time since the *scene* loaded, so going into a great city (its own scene) resets it. A session that
  stays at sea, or a host who parks the game overnight, is the long case.
- The model stops at the sine's argument. GPUs reduce a large argument to a sine more coarsely than .NET does, so the
  sine terms' hours are if anything late.
- The numbers' threshold for a noise (0.05 rad = 0.008 of a cell) is strict for an octave that weighs 15 to 20%. A look
  in Unity would put the fire's first visible hour later than 0.4 h, but not past 8 h, where errors are a whole cell.
