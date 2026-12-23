# #1181: gusts placed by the clouds overhead

**The question:** would gusts placed by the heaped clouds overhead (the wind rising under and just ahead of each
fair-weather cloud, easing in the clear gaps) let a crew read the next gust a minute or more before it comes by the cloud
moving up from windward, as small-boat sailors do?

**Verdict: don't, as written.** The wind can be made to follow the clouds, but a crew couldn't read it the way the issue
hopes, because in our world the clouds don't come from windward.

- **It does tie the wind to the cloud.** Over ten minutes' sailing the wind felt follows the cloud overhead with a
  correlation of 0.53 to 0.59 under fair heaps, against 0.00 today.
- **But the clouds come from the wrong way.** They drift one steady way; the wind felt follows the wind belts. In a fair
  sky the two are a median 48 degrees apart, within 30 degrees only 28% of the time, and 30% of the time the clouds
  come up from *leeward*. A crew that watches to windward would be taught something false.
- **The shadow doesn't come with the gust.** The shadow falls 983 m from under its cloud at 10 h, two minutes' drift
  away, so gust and shadow have almost nothing to do with each other (correlation 0.08, and 0.37 at noon).
- **There is seldom a sky to read.** Heaps with gaps between them stand over a place 27% of the time.

## What was built

`core/Experiments/E1181/` (run: `dotnet run -c Release --project core/Experiments/E1181 --
docs/research/experiments/1181-cloud-gusts`, about 30 s). It only reads the core.

- **`CloudGustTrial.cs`:** today's seeded gusts times 0.85 in the clear to 1.2 under a thick heap, taking the cloud
  overhead or 300 m up the clouds' way, held under the gusts' cap of 1.4. The cloud is the sky shader's own footprint
  (`CloudTrial.cs`, a copy of #1141's), drifting as the sky does, with no state.
- **240 sails of ten minutes** for the raft (2.5 m/s) and the ship (4.7 m/s), at four damps.
- **The seed's own weather** (3 seeds, 16 places, 10 hours each) for the wind's way against the clouds'.

## What was measured (`numbers.md`)

| damp | sky covered | correlation today | with the trial | mean wind against today | gusts under a heap in ten minutes |
|---|---|---|---|---|---|
| 0.35 | 11% | 0.01 | 0.53 | 0.91 | 1.8 |
| 0.5 | 32% | 0.00 | 0.59 | 1.00 | 3.0 |
| 0.65 | 68% | 0.00 | 0.44 | 1.13 | 3.5 |
| 0.8 | 96% | 0.01 | 0.08 | 1.19 | 1.2 |

(The raft; the ship is within 0.04.) The trial also changes the wind itself: 9% less on a fair day, 19% more under a full
sky. It would have to be evened out by the cover, or every boat's speed moves.

**How long before:** the heap that brings the next gust in one minute stands 480 m off, 72 degrees up, nearly overhead.
Two minutes ahead it is 57 degrees up, three minutes 46. So a minute or more is there, for a crew that knows to look the
clouds' way and high up. With a 600 m base (#1141) the same heap stands at 51, 32 and 23 degrees, much easier to watch.

**`ten-minutes.png`:** the raft's wind over ten minutes, today above and the trial below, grey where a cloud is overhead.

![ten minutes](ten-minutes.png)

## What it would cost

M or more. The shader's gust would read the cloud's noise tables for each pixel of sea (about four more texture reads for
each look, two looks), and the grass and trees with it, or they stop agreeing. The boats would have to read the same tables
in C#, for each sail at each physics step. The core's sails and every kept number move.

## What would change the answer

- The clouds drifting the way the wind blows. They drift one steady way on purpose, so a turn of the wind doesn't shift
  the whole sky, so that is a larger question than this one.
- Or a smaller idea: tie the gust to the cloud's **shadow on the water**, which the game already draws and a crew can
  watch crossing the sea. It needs no belief about windward. This was not tried here.

Nothing waits for a builder with Unity unless one of those is taken up.
