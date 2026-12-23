# #1475: how much of a made island a walker reaches from its beach, and does walking uphill lead to the top?

**Verdict:**
- **Cliffs gate nothing.** On 49 of 50 made islands a walker reaches all of the land, the top included. The 50th is
  a pair of islets: its second islet, with the top on it, is across water. No piece of land on any of the 50 is
  walled off by a cliff. The steep faces are short and broken, so the walk goes round them (`seed36.png`).
- **Walking uphill mostly does not lead to the top.** Of 15,000 walks straight uphill, 33% end at the summit, 60% on
  a lower top (49% on a real knoll standing 2 m or more) and 7% at a cliff's rim. Only 15 of the 50 islands bring
  more than half their walks to the top. Rolling downs are worst (8% reach the top); Domes and Ridges do best, at
  about half. This is B88's home-island finding (16 of 50 seeds stuck on a lower hill) again, and worse.
- **So a made island's top doesn't read from its slope, and nothing gates the way to it.** Giving an island a top
  you reach by going up would need the land shaped for it, or a path to it like `HillPath`'s on the home island.
  Gates would have to be added, for instance #1476's cliff band.

## The question

On a made island, how much of the land can a walker reach from its beaches, is the top among it, and does always
walking uphill lead to the top or strand you on a lower knoll? (A Short Hike: "going up any incline" gets you to
the top; the cliffs are its gates.)

## What was built

Core only. No Unity scene, no switch, nothing in play changes.

- `unity/Assets/Boat/Scripts/Measure/WalkerReach.cs` (core-compiled, the measure module) works on a height function
  read onto a 1 m grid:
  - **The flood.** From every beach, it floods over each step the sailor can take. The rule is the game's own:
    `SailorDeeds.Stepped`, a rise under a grade of 1.5, or a scramble of `Scramble` (0.45 m, `Sailor.scramble`; a test
    checks the two match). On a 1 m grid the scramble adds nothing, because 1.5 m a metre is already more. Going
    down is always a step, as it is in play.
  - **What is left.** The share of the land reached, and whether the highest cell is among it. Each piece left
    unreached is listed by its size and top. What walls it is either the sea, when it touches no reached ground, or
    a wall, given by its lowest rise above the reached ground beside it.
  - **Uphill walks.** From 300 seeded points on the reached ground, each walk steps to the steepest higher neighbour
    until none is higher or that step can't be walked. It ends at the summit (within 1 m of the top), at a lower top
    (a knoll when it stands 2 m over the lowest ground 15 m round it), or at a cliff's rim.
- `core/Tests.Measure/WalkerReachTests.cs`:
  - five quick tests: a gentle cone is reached to its top; a cliff ring leaves the top unreached and stops the
    walks at its rim; a knoll beside a hill stops some walks; an islet across water is walled by the sea; the
    scramble is the sailor's;
  - one long test (`[Category("Long")]`, 8 s) that prints the table for seeds 1 to 50: the island of square (1, 0),
    settled (`IslandMaker.For`, `Settle(SiteGrant.Own)`), `IslandShape.Height`, from `IslandCheck.Landings`. With
    `WALKER_REACH_MAPS=<folder>` set, it also writes each seed's grid for `map.py`.
- `map.py` (PIL) draws a seed's map from that file.

Run: `dotnet test core/Tests.Measure -c Release --filter "FullyQualifiedName~WalkerReachTests" --logger "console;verbosity=detailed"`.

## What was measured

The whole table is in `numbers.md`. Summary:

- **Land reached:** a mean of 98.9%; 49 islands at 100%. Seed 24 (palms Twins, 30 m) reaches 43.8%: the unreached
  863 m2 is the other islet, top 17 m, cut off by the sea. A swimmer would get there.
- **The top:** reached on 49 of 50 islands.
- **Uphill walks, by landform:**

  | form | islands | summit | lower top | of which a knoll | cliff rim |
  |---|---|---|---|---|---|
  | Rolling | 15 | 8% | 92% | 78% | 1% |
  | Ridge | 15 | 49% | 44% | 31% | 7% |
  | Dome | 9 | 52% | 40% | 38% | 7% |
  | Mesa | 4 | 23% | 60% | 40% | 16% |
  | Twins | 3 | 22% | 69% | 67% | 10% |
  | Crescent | 2 | 34% | 42% | 33% | 24% |
  | Spires | 1 | 0% | 80% | 39% | 20% |
  | Shelf | 1 | 90% | 10% | 4% | 0% |
  | all | 50 | 33% | 60% | 49% | 7% |

- The lower tops are not small. Their median height per island is mostly 40 to 90% of the summit's (`numbers.md`).
  The 0 m ones (seeds 2, 11, 14, 18, 23) are bumps on the beach.
- **Compared with `HillPath` (B88).** On the home island, the uphill walker got stuck short of the top on 16 of 50
  seeds. On the made islands, every one of the 50 has some walks stuck on a lower top, and 35 have most of them
  stuck.

## The maps

Green is reached, red is not, black is a face too steep to walk up (a rise over 1.5 per metre), and the yellow dot
is the summit.

| `seed24.png`: a Twins, its top on the islet across water | `seed36.png`: a steep jungle Ridge (peak 64 m) | `seed5.png`: a birdmount Dome, cliffs 0.82 |
|---|---|---|
| ![](seed24.png) | ![](seed36.png) | ![](seed5.png) |

- **Seed 36:** the faces ring the top and run across the slopes in short pieces. 251 of 300 walks stop at a rim,
  but the flood goes round every face, so all of the island is reached.
- **Seed 5:** the cliffs are a band near the shore with gaps, and they wall nothing off. 265 of 300 walks stop on a
  lower top across its broad dome.

## How to see it

There is no views file. This is a measure on the plan, so it needs no pictures from Unity. To redraw a map:

    WALKER_REACH_MAPS=<folder> dotnet test core/Tests.Measure -c Release --filter "FullyQualifiedName~TheMadeIslandsOfFiftySeeds"
    python3 docs/research/experiments/1475-walker-reach/map.py <folder>/seed36.bin seed36.png
