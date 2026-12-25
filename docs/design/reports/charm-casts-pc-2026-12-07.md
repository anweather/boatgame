# The charms' casts benched on the PC (T151, 2026-12-07)

B378's bench (`charm-casts-frame-rate-2026-12-06.md`) on the PC: NVIDIA GeForce RTX 4080 SUPER, AMD Ryzen 7 7700X,
Direct3D 11, 1920x1080 in a window, no Editor open, develop's build at c0f5dd1f with T153's branch on it (B385's fixes and T153's in; merged as e1771065). One
game a cast, as on the Mac: `node tools/measure/bench.mjs 1920 1080 unity/Builds/T151/cast-<kind>.csv -bench-views
fair-sea,cast-<kind>` (`meteor`, `wave`, `bolt`, `berg`). "During and after" is the cast, its own stretch (8 s, the
wave 45 s, the berg 12 s) and the 30 s after it; "before" the 5 s before it. The p95 and worst are worked from each
frame in `<out>.cast-frames.csv`. The GPU's time is the engine's own timing of a frame (`FrameTiming.gpuFrameTime`,
which leaves out some frames: about 84% have one).

## The table

The bar is 16.6 ms. Milliseconds, p95 / worst.

| Cast | PC frame, before | PC frame, during and after | PC main thread, during and after | PC GPU, during and after | Mac frame (B378, after its fix) | Mac main thread (B385, after) |
|---|---|---|---|---|---|---|
| Open sea, no cast (`fair-sea`, its bench row: mean, p99 / worst) | | 2.57 mean, 4.07 / 7.08 | 2.33 mean | 1.67 mean | 36.4 / 37.0 | 11.1 / 16.3 |
| Meteor | 3.72 / 7.22 | 3.79 / 9.30 | 3.78 / 9.30 | 2.96 / 8.43 | 35.9 / 37.7 | 11.5 / 17.3 |
| Big wave (rogue) | 3.56 / 5.98 | 3.67 / 8.38 | 3.66 / 8.40 | 2.85 / 7.92 | 36.2 / 38.4 | 11.8 / 74.5 * |
| Lightning | 3.51 / 6.25 | 3.58 / **19.25** | 3.57 / 19.26 | 2.97 / 7.69 | 35.8 / 37.4 | 12.3 / 27.2 * |
| Iceberg | 3.56 / 7.10 | 4.61 / 8.75 | 4.61 / 8.75 | 3.50 / 7.85 | 35.2 / 36.8 | 12.8 / 17.9 |

\* B385: not the cast (`WorldSound.Update` and a collection).

- **Every cast is far under the bar on the PC:** the whole frame's p95 is 3.6 to 4.6 ms over the cast and the 30 s
  after it, against 16.6; no cast is over 16.6 at p95, so **no task is filed** for that. The PC's frame is held by its
  main thread (the GPU's 1.7 to 3.5 ms is under it), where the Mac's 31 ms is its graphics card's.
- **The cast's own main-thread time on its worst frame** (B385's measure, `.casts.txt`): meteor 4.03 ms (its landing's
  frame, 1.8 s in), wave 1.29, lightning 2.63, iceberg 3.44 (8 s in, as it rises). The meteor's is just over B385's 4 ms
  bar on the PC, where the Mac had 3.53.
- **One frame over 16.6: the lightning's strike**, 19.25 ms, 3.3 s after the cast (its gather's 3 s), `Lightning.Update`
  16.3 ms (`Sky/Lightning.cs`): the sky's bolt when it strikes (its path, strokes and flash; the 3.3 s from the bench's 8.3 s into the view less its 5 s before, inferred). Its own call and the
  charm's are not in it (2.6 ms). One frame in 14,646; the Mac's bench has its worst at 27.2 from other causes.
- The berg's ice adds about 1 ms a frame to the main thread at p95 (3.56 to 4.61) while it stands.
- The first seconds of a game (its `fair-sea` row in the meteor's game) have frames to 59 ms as the world wakes (the
  birds, the sky, the hulls): the game's start, before the cast's bench begins.

## Found on the way

- The lightning's strike frame, 16.3 ms in `Lightning.Update` (the sky's bolt made the first time it strikes): the one
  frame a cast puts over the bar on the PC; a bolt made ahead when its charm comes into a hand, as its hum is, would
  take it off.
