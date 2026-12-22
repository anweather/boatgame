# #1116: slope-faded bumps on the made islands' hills

**Verdict: don't.** The trick works as the video says, but it answers the wrong question for our islands: what
makes them read as "a shape plus noise" is the missing valleys, not bumps on steep ground, and a real high island is
rougher on its steep faces, not smoother.

## The question

Would `IslandShape.Raised`'s hills read as weathered land if each finer layer of their noise faded out on steep
ground (Inigo Quilez's gradient trick: each layer weakened by `1 / (1 + k * |sum of slopes so far|^2)`, the
landform's own slope counted first), where now three layers lie alike on flank and flat?

## What was built

`core/Experiments/E1116/` (reads the core only):

- `RaisedTrial.cs`: `IslandShape`'s natural ground copied (landforms, beaches, cliffs, sea floor), checked against the
  game's `Natural` on every island: **0.0 m apart**. Its detail is the game's (three layers) or the trial's: five
  layers of value noise with their exact slopes (from the same `Seeded.Grain` lattice), each faded by the slope summed
  so far, the landform's slope first. One number, `k`.
- `Relief.cs`: shaded relief and slant pictures, roughness by slope, sheets; shared by the four experiments.
- `real.py`: a real high island's heights from the public terrain tiles (Mapzen's terrarium tiles on AWS): **Moorea**
  (18 m a pixel) and **Kauai** (35 m), drawn and measured by the same code.

Six islands, two each of Dome and Ridge, one Rolling, one Caldera, from high biomes, each fitted at the first try.
Run: `python3 core/Experiments/E1116/real.py <real>` then
`dotnet run --project core/Experiments/E1116 -c Release -- <folder> <real>`. The whole output is `run.txt`.

## What was measured

**The detail alone** (the ground less the same ground with no detail), its rms in metres by the slope under it:

| detail | slope 0-0.15 | 0.15-0.35 | 0.35-0.7 | over 0.7 | steep (0.35-0.7) over flat |
|---|---|---|---|---|---|
| the game's | 0.74 | 0.86 | 0.81 | 0.70 | 1.10 |
| five layers, no fade | 0.63 | 0.73 | 0.69 | 0.60 | 1.10 |
| k 4 | 0.59 | 0.57 | 0.44 | 0.16 | 0.74 |
| k 16 | 0.52 | 0.39 | 0.26 | 0.06 | 0.51 |
| k 64 | 0.38 | 0.19 | 0.12 | 0.02 | 0.30 |

So it does what it says: at k 16 the bumps on a 0.35-0.7 slope are a third of the game's, flat ground keeps 70%.

**Against real high islands**, the ground's roughness under a blur (rms, m) by slope:

| island | 0-0.15 | 0.15-0.35 | 0.35-0.7 | over 0.7 |
|---|---|---|---|---|
| Moorea (under 109 m) | 3.6 | 6.7 | 9.6 | 20.6 |
| Kauai (under 213 m) | 9.5 | 18.5 | 25.7 | 35.3 |

A real high island is **rougher on its steep faces, five times so on Moorea**: they are cut by gullies and knife
ridges. The tiles cannot see bumps of 2 to 40 m (the trick's scale), so this does not disprove the trick at that
scale, but nothing in the real relief asks for smoother flanks.

**The made islands' slopes:** on average 25% of the land under 0.15, 42% 0.15-0.35, 18% 0.35-0.7, 15% over (mostly
the coastal cliffs, which the detail never touches). Moorea's land is 29 / 28 / 31 / 13%. Most of our hills are too
gentle for the fade to bite at small `k`.

**Cost:** the time to make an island's ground (241 x 241 points, as `IslandDraft`) rose by 7% to 94% at k 16
(the processor time of the process, the best of three runs of 300 ms or more; earlier runs gave +1% to +83%; the
worst is always the Rolling island, whose landform's slope costs three more `Fbm`s). Over the
10% asked. An exact slope of each landform would bring it near +10%, but see below.

**Landings:** the same on every island at every `k` (`IslandCheck.Landings` on the trial's ground).

## The pictures

- `relief-1.png`, `relief-2.png`: the six islands, the game's above, k 16 below, the relief three times
  exaggerated. Hardly told apart at this size.
- `close.png`: the steep cloud jungle ridge (peak 122 m on 218 m), 300 m at 1 m a pixel: the game's left, k 16
  right. **This is the honest result:** with the bumps faded off the steep flanks, what is left is the landform's own
  smooth star of creases from the coast's noise; it reads as plastic, not weathered. The bumps were hiding it.
- `detail-1.png`, `detail-2.png`: the detail alone (orange up, blue down), rows: the game's, five layers, k 16, k 64.
  The fade empties the steep cone and caldera and keeps the gentle downs.
- `slant-1.png`, `slant-2.png`: from 35 degrees off the first beach, the game's and k 16.
- `moorea.png`, `kauai.png`: the real islands (the flat green round Moorea is its lagoon, given as land by the tiles).

## Why not

What separates our islands from Moorea and Kauai in these pictures is valleys and spurs, a drainage pattern, at the
scale of the whole island, and the steep faces made of them. Fading the small bumps does not make one; on our steep
islands it makes them smoother and more artificial. That is #1117's question. If a builder ever wants the fade it
is safe (exact, seeded, landings kept) at `k` 4 or under, but it buys nothing worth +10% or more of the ground's time.
