# The charms' casts and the frame rate (B378, 2026-12-06)

The four charms' spells cast in the built game on the Mac (Apple M2 Pro, Metal, 1920x1080, no Editor open), each in a
game of its own, from the `fair-sea` view's eye (4 m over the open sea off home, the raft and the ship at the village)
at a point 80 m ahead on the sea: `node tools/measure/bench.mjs 1920 1080 <out.csv> -bench-views fair-sea,cast-<kind>`
(`Measure/BenchCast.cs`). Each frame is timed 5 s before the cast, through the cast (the meteor and the bolt 8 s, the
berg 12 s, the rogue wave 45 s: it peaks 39 s after the cast) and 30 s after it; `<out>.casts.txt` has each stretch and
our dearest costs (`Cost`), `<out>.cast-frames.csv` every frame. One cast each (X27's double cast is not built yet).

## The table

The bar is 16.6 ms (T75). "Frame" is the whole frame; "main" the main thread's own time (`FrameTiming`), which is what
a cast adds to. Both over the cast and the 30 s after it.

| Cast | Frame p95 / worst, before | after the fix | Main p95 / worst, before | after the fix | The cast's own frame, before / after |
|---|---|---|---|---|---|
| Open sea, no cast (`fair-sea`) | 36.3 / 36.8 | 36.4 / 37.0 | 11.0 / 16.5 | 11.1 / 16.3 | |
| Meteor | 35.8 / 37.3 | 35.9 / 37.7 | 12.1 / 17.9 | 12.0 / 17.6 | 1.8 / 1.9 ms |
| Big wave (rogue) | 36.1 / 39.0 | 36.2 / 38.4 | **20.7 / 25.8** | 12.9 / 19.5 | 1.8 / 1.7 ms |
| Lightning | 35.8 / 37.2 | 35.8 / 37.4 | 11.0 / 18.5 | 11.1 / 18.5 | 4.4 / 4.3 ms |
| Iceberg | 35.1 / 36.8 | 35.2 / 36.8 | **22.1 / 34.5** | 13.8 / 20.6 | **26.5** / 9.4 ms |

(The open sea's main thread is its `before` stretches; its frame its own bench row's p99 and worst.)

- **This Mac is held by its graphics card, not by the casts:** the open sea alone takes 31 ms a frame at 1920x1080,
  every frame over the bar, and no cast moves that. What a cast adds is main-thread time, which the graphics card hides
  here and a faster card (the PC) shows.
- **The meteor is not the dearest here:** it adds 0.4 to 0.8 ms a frame (its ring under the hulls) and its own frame
  costs 1.9 ms. The big wave and the iceberg were the dear ones.

## The top costs, before

- **Meteor:** the hulls' sea samples with its ring in them (`SeaHeightSources.Sampled`, 1.1 ms a frame); the meteors'
  first making (rules read and parsed, 6 to 8 ms in one frame, when the first charm is aimed); the cast itself, 1.8 ms.
- **Big wave:** the hulls' samples with the wave in them, 6.0 ms a frame (13.4 in one), most of it the island's shape
  read twice a sample for the shallows (`RingInSea.Shallows`, 2.4 ms); `Hull.FixedUpdate` round it, 9.7 ms; the
  meteors' first making.
- **Lightning:** the cast's own frame, 4.4 ms (the cloud's specks and its hum made then); the meteors' first making;
  nothing after it.
- **Iceberg:** its cast's frame, 26.5 ms, 18 of them the groan's sound made from numbers on the main thread (a 4 s
  gong, `Noise.Once`), 3.2 the berg's meshes and hulls; then its ring under the hulls, 5.5 ms a frame (13 in one), as
  the wave's.

## What was fixed

- **The rings under the hulls** (`SeaHeightSources.AddTo`, `RingInSea.AddAt`): a hull's samples take every source's
  height and flow at once, so what lies under a place is read once a sample, not twice a source; and the ground is read
  once a quarter-metre cell and kept while the same islands stand (`RingInSea.GroundAt`). The sums of the waves are
  the same; the shallows' ground is read at the middle of the cell the place is in, at most 18 cm off. 6.0 to 1.7 ms a
  frame with the wave, 5.5 to 1.3 with the berg's ring.
- **The iceberg's groan** is made on a worker when the iceberg charm comes into a hand (`Icebergs.Ready`,
  `Sounds.Ready`, `Noise.Ahead`): the same samples, made ahead. Its cast's frame 26.5 to 9.4 ms.

## Proposed follow-ups

- The Mac's open sea is over the bar on its own (31 ms a frame at 1920x1080): the graphics card's time, not the casts'.
- The meteors' first making (6 to 8 ms in one frame, at the first charm aimed): read and parse the rules off the main
  thread, or when the game starts.
- The iceberg's cast frame, 9.4 ms: its meshes and convex hulls (3.1 ms) and its glow, splashes and log.
- The lightning's cast frame, 4.3 ms: its hum and cloud made at the cast; make the hum ahead as the groan is.
- The rings' sums under the hulls, still 1 to 1.7 ms a frame while a ring is under them: a source could skip a hull
  whose bounds its ring does not reach this step.
- The same casts measured on the PC, where the main thread shows.
