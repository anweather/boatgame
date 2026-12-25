# The charms' casts on the main thread (B385, 2026-12-06)

B378's bench again (`charm-casts-frame-rate-2026-12-06.md`), on the same Mac (Apple M2 Pro, Metal, 1920x1080, no
Editor open), one game a cast: `node tools/measure/bench.mjs 1920 1080 <out.csv> -bench-views fair-sea,cast-<kind>`.
"Before" is develop's build at the branch's start, "after" the branch's, run back to back in a quiet window (load 4).
Andrew's bar: a cast adds at most 4 ms of main-thread time on its worst frame. The whole frame (31 ms, the graphics
card's) is not this task's.

## The table

"Own, worst frame" is the cast's own main-thread time on its dearest frame: its call, or a later frame's
`BenchCast.Own` scopes (the meteors', icebergs' and lightnings' updates and the sea's samples with a ring in them),
whichever is more. The bench now writes it (`cast_ms` in `<out>.cast-frames.csv`, the summary line in `.casts.txt`).

| Cast | First aim's frame | The cast's call | Own, worst frame (bar 4) | Main p95 / worst, during | Ring under the hulls, a frame |
|---|---|---|---|---|---|
| Meteor | 6.97 → **0.73** | 2.66 → 2.27 | 4.5 → **3.53** | 12.3 / 18.5 → 11.5 / 17.3 | 1.02 → **0.13** |
| Big wave (rogue) | 5.89 → **0.70** | 2.56 → 1.31 | 3.1 → **2.76** | 12.8 / 19.5 → 11.8 / 74.5 * | 1.80 → 1.40 |
| Lightning | 5.69 → **0.70** | 5.71 → 2.42 | 5.71 → **3.07** | 11.5 / 22.1 → 12.3 / 27.2 * | none |
| Iceberg | 6.02 → **0.71** | 12.75 → 3.34 | 12.75 → **3.90** | 13.3 / 26.6 → 12.8 / 17.9 | 1.39 → **0.11** |

\* Not the cast: on those frames its own time is 0.16 and 0.00 ms (`WorldSound.Update` and a collection).

Every cast is within 4 ms. The berg is the nearest (3.90, its outline's splashes the frame after it rises); the
lightning's call is 2.4 (the cloud's specks, 0.9). The big wave's ring cannot be skipped while the hulls are inside
it, so it stays 1.4 ms a frame there.

## What was fixed

- **The first aim** (6 to 7 ms, `Meteors.Awake`): the rules are read and the casts' sums run once on a worker when
  the scene loads, and the casts' assemblies compiled there (`RuntimeHelpers.PrepareMethod`, 3012 methods, none
  left); the aim takes the result.
- **The lightning's hum** is made on a worker when the lightning charm comes into a hand (`Lightnings.Ready`), the
  same samples as before.
- **The iceberg's cast**: its pieces' meshes and convex hulls are made one a frame from two frames after the cast
  (`IcebergBody.MakeNext`; it is under the sea until it rises, 8 s later); its glow and groan come once its first
  piece is made, its rising splashes the frame after the rise, and its materials when the charm comes into a hand.
- **The meteor's landing**: its targets are gathered only when a flight lands, and only the boats near it; its
  splashes and steam drawn the frame after (its blows, ring and burning the same tick as before).
- **Rings skip the hulls they don't reach** (`WaveGroup.Misses`, `ISeaHeightSource.Misses`): a source that cannot add
  anything to a hull's samples' box this step is not summed; the sums of the others are the same, in the same order
  (`RogueWaveTests.AGroupMissesAHullOnlyWhereItAddsNothingThere`). The ring's flow reuses its height.

## Left

- The Mac's whole frame (31 ms, the graphics card) and the PC bench (T151), as the brief says.
- The big wave's 1.4 ms a frame while the hulls are inside it.
