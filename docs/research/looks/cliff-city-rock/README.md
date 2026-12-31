# The cliff city's own rock (662)

Behind `-city-rock`, **off** by default; it needs `-broken-cliffs -cliffs-in-layers`, which everybody has. 2026-12-31. Branch `look/cliff-city-rock`, from 644 with 636 merged in.
**Drawn by the ashore bench with the game's own shaders. Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these

![](full-gallery-now.jpg)
![](1-noon.jpg)
![](2-low-sun.jpg)

Full size, today and now from one spot each: `full-gallery`, `full-over-the-edge` (644's `02b`, where the spikes stood), `full-face`, `full-wall-60-m`, `full-headland`.

## In short

- **The wall wears the islands' thin beds (636) in its own pale stone.** No third recipe: one more page of numbers for the same rock. The great fall's rock was not tried: 636 was enough, and 654's branch clashes with this one in 13 files.
- **The smears and the level grey bands were one function** in the ground's paint (`CliffGrain`). The city's face was the one great cliff the rock maker passed over, so that paint was all it had. Under the galleries and stairs, where the ground must stay as it is, the steep ground now wears the rock's own paint, so the beds run on.
- **Six strangers of six took the new rock at all eight views.** In round one "slightly" at 300 m, in round two "clearly" everywhere.
- **The city keeps its plan.** The walk of 644's forty cities gives the same numbers. In worlds 1, 4 and 8 no rock stands on a way or in a house.
- **The price:** the first time a crew comes to the island, it takes about 8 seconds longer until it stands (four cores, .NET). After that it is read from a file.

## What was asked

| | asked | now |
|---|---|---|
| 1 | photographs first | three of limestone cliffs with houses and caves under them; below |
| 2 | one of the two rocks, in pale stone | 636's thin beds |
| 3 | the walk of 40 cities the same or better | the same: 130 steps, 1 over a metre, 12 gaps, 26 humps, 5,112 doors |
| 3 | nothing of the wall through a house | none in 582 houses, none at 3,590 places on ways, no loose stone in the way (`CityRockTests`) |
| 4 | the two thin spikes gone | gone: they were corners of the wall's 4 m grid |
| 5 | 3, 15, 60, 300 m, noon and low sun, a photograph beside | the two sheets |
| 5 | three strangers | three, then three more after a second round |
| 5 | sums not above the islands' rock | level with it; below |

## What makes the photographs look like rock, and what we have of it

| In the photographs | Here |
|---|---|
| Long level beds of unlike thickness, hard ones standing out | yes |
| Hollows and roofs eaten in under a hard bed, dark inside | yes |
| Blocks fallen from the edge, lying below | yes, but they look glued together |
| Broad plain faces between the ledges | few: it is too evenly striped |
| **Dark streaks of water down the face** | faint |
| **Bushes on the ledges, trees on top** | a few plants |

## What the strangers said

Agents who knew nothing, not people. Each had eight unmarked pairs in shuffled order, with two of the photographs.

| | round one | round two |
|---|---|---|
| 3 m, 15 m, 60 m, noon | new, 9 of 9, clearly | new, 9 of 9, clearly |
| 300 m, noon and low sun | new, 6 of 6, **five of them "slightly"** | new, 6 of 6, clearly |
| the gallery, the whole face, 60 m at low sun | new, 9 of 9, one "slightly" | new, 9 of 9, clearly |

Round one said "scooped, even-sized blocks, like stacked pots" from the sea. A number that stood each mass of rock upright did that in the coarser shapes drawn from afar. It is down from 0.85 to 0.2, and the masses are broader. **636's own sandstone has the same number; I did not try it there.**

## What it costs

Sums for each dot of the whole pass, lighting included, counted and not timed. "The islands' rock" is 636's sandstone, counted the same way from like distances.

| | today's ground here | now, the rock | now, the ground that stays | the islands' rock |
|---|---|---|---|---|
| 3 m | 6,050 | 10,820 | - | 9,510 |
| 15 to 20 m | 5,340 | 9,580 | - | 9,280 |
| 60 m | 4,310 | 8,810 | 5,470 | 8,650 |
| 300 m | 2,760 to 3,020 | 7,290 | 2,800 to 5,820 | 7,510 |
| a gallery | 4,960 | 9,170 | 9,550 | - |

At 3 m it is 14% above, from another eye and a fuller picture; the shader is the same one, with the same sums.

| | today | now |
|---|---|---|
| Cliffs' triangles, in thousands / draws, from seven spots | none (it was ground) | 218 to 447 / 422 to 723 |
| 636's sandstone and lava, for scale | | 135 to 386 / 205 to 520 |
| Until the island stands, first time | 11.6 s | 21.8 s |
| the same, on the game's own cores | 1.2 s | 8.8 s |

**More draws than any other island's rock**, for this face is by far the longest: 46,000 squares of it. 636's sandstone island takes 3.0 s in the same count.

## How it holds to the city

- A street's own finer ground is always drawn, so the rock takes none of those squares and stands whole against them. Of some 20,000 edges in three cities none is open.
- The tests ask this in worlds 1, 4 and 8. The height map never moves, so nothing people walk on is changed.
- With the switch off no island is asked, no paint is compiled in, and the face is as it was.

## What is not right, worst first

1. **8 seconds longer the first time**, and up to 723 draws near the wall. No frame rate, never seen in Unity.
2. Fallen stones look like one crumpled skin with sharp points, not boulders. That is the islands' recipe too.
3. Small saw teeth along ledges, and long straight ridges where the wall's 4 m grid shows through (3 m). 654 names a likely cause of the teeth (`Bares` in `BrokenSkin`); not tried here.
4. The buttresses at the upper right of the 60 m picture hang in folds like cloth: the ground's own shape.
5. Rock meets the smooth pale slopes in patches, with a few dark holes in them (the whole face from the sea).
6. Hardly any plants on the ledges, no trees on the brow, streaks of water too faint.
7. It is not asked whether a player can be held in the new rock. 636 found 10 small places on 74 islands.
8. Where gravel streams are on (`-gravel-streams`), I did not look at a stream in this ground.
9. **A build takes longer:** the ground's shader has 240 forms where it had 120, and by Unity's own older compiler the new ones are the slowest (8 to 10 minutes each with four at once, here under Wine; the dearest without the new word 5 to 7).

## For the curator

- **Red, and 636's own:** `BrokenCliffsRaisedTests.WhatGrowsAndLiesOnBrokenGroundIsOnItsTop("537591792")`: a plant 15 m under the rock's top on a jungle island, **with 636's switch off**. Green on 644 alone, red on 636 alone, so it comes with that branch. Not mended here.
- 636 (and 619 in it) is merged, with one clash in `BrokenCliffs.Take`: two ways of the same mend, 644's kept.
- `Land.shader` has one word more (`LAND_FACED`). Only this island's copy of the material asks for it, made as the game runs, like the streams' copy; it is a `multi_compile` word, so a build keeps it. Not seen in a build. To halve the price, let it share a line with `GRAVEL_STREAMS`; then a stream's own piece of the face would have the old paint.
- One tools test, `doc-paths`, is red for a path named in `core/Tests.Integration.Holds/PlayedStart.cs`, which came in with 636.

## What comes next

1. In Unity: `-land-first -city-rock`, world 1's cliff city from Fowler Gallery: the frame rate, and the wait.
2. The wait: the rock of the far side of the island could be made after the city's.
3. Streaks of water, bushes on the ledges and a few broad plain beds.

## Checks

- Passed: the new tests 4; the cliff city's ground 14; the rock's masses, layers and broken cliffs 181; world 123; look 241. Lint: no errors. All 87 assemblies compile as Unity would, the land's and the cliffs' shaders for Windows and the Mac by the newer compiler, and the land's by Unity's older one too (92 forms). The cliffs' shader was asked of the older one in this rock's form alone, and passes.
- Not run: the tests that raise every kind of island, the walk of a body over the rock.

## The photographs

All from Wikimedia Commons, at 1280 dots wide, cut and made smaller for the sheets. The sheets that hold them are therefore under CC BY-SA 4.0 too.

| | by | licence |
|---|---|---|
| [Eyzies de Tayac rochers 1](https://commons.wikimedia.org/wiki/File:Eyzies_de_Tayac_rochers_1.jpg) | Abxbay | CC BY-SA 3.0 |
| [Les Eyzies-de-Tayac falaise bourg (1)](https://commons.wikimedia.org/wiki/File:Les_Eyzies-de-Tayac_falaise_bourg_(1).jpg) | Père Igor | CC BY-SA 4.0 |
| [Les Eyzies - Falaises du Peuch (1)](https://commons.wikimedia.org/wiki/File:Les_Eyzies_-_Falaises_du_Peuch_(1).jpg) | Père Igor | CC BY-SA 4.0 |

I found no usable one of chalk: Commons answered "too many requests" for Møn and Bempton, and I left it there.

## To do it again

    node tools/ashore-bench/bench.mjs draw 1 538771536 <folder> --city lived --houses --plants --trodden --underfoot --land-first --life-first --cliffs --layers --played --city-rock --size 1920x1080 --hour 11 --eyes "286:373.3:1.65>262:366:1,745:300:3>560:230:50"

The four distances: `236:452:1.65>233:457:2`, `226:434:1.65>210:431:8`, `268:440:1.65>210:431:22`, `420:640:3>210:431:34`; `02b`: `267:366.4:1.65>250:372:-0.6`. Low sun: `--hour 17.6`. Sums: `--count cliffmasses` or `landfacedfoot`.
The wait: `ashorelaid.dll stand-steps 1 538771536 -all-new -land-first -life-first -city-rock`. The walk: `e1794 walk 1 2 3 4 5 6 7 8`.
