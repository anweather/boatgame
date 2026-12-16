# E1128: the heaviest island

**Verdict: don't.** The bench already covers the worst. On every one of five seeds the three heaviest islands
within 30 km of home are the three the bench and the scripted run already watch: home, the nearest great city's
island and the forest island. The heaviest island it does not watch is about a third of the lightest of those
three (seed 2) and about a tenth on the game's own seed 1. No island takes anything like the sail in to make: the
worst takes 2.3% of it. No new bench view is needed. The outside half shows nothing that the Unity half
(`bench.mjs -bench-arrive`) would need to answer.

## The question

Issue #1128, after McKendrick (No Man's Sky, GDC 2017): the frame-rate bench and the scripted run watch a fixed
handful of places on seed 1 (home, the forest island, the valley isle, the castles, the nearest great city). Is the
heaviest island in the world (the longest to make, the most to raise and to draw) much heavier than those? Is its
making ever longer than the sail from where its making begins (3.2 km, `Reach.BuildWithin`) to its beach?

## What was built

`core/Experiments/E1128/`, its own console program. It reads the core and changes nothing:

- `MakingTrial.cs` copies the `Make` of every raising step the core can run, in their make order: the ground (its
  heights, the made island's looks, normals, the fine skin, the triangles, the layers), the forest island's cliffs
  and their rock meshes, the palms, the forest, the falls, the rocks, the plants (beach, shore, garden, zone and
  inland, the fallen palms) and the path stones. It times each step and counts what it would draw: the ground's,
  the rocks' and the cliffs' triangles, and the trees, palms, plants and rocks.
- `Program.cs` plans every island within 30 km of home on seeds 1 to 5. That is 97 islands, each seed's nearest
  great city among them (that city lies within 24 km, `WorldSites.HomeCityWithinKm`). The made islands are installed
  (`MadeIslands.Use`), the grown home is on, and the home village is laid (`HomeVillageLaid.Fill`), as in play. For
  each island the program times the island maker's whole island (`IslandPlan.Near` with only that island asked for)
  and then the raising steps.
- `Pictures.cs` draws the maps, the bars and each island from above.

Run it with `dotnet run --project core/Experiments/E1128 -- docs/research/experiments/1128-heaviest-island 5 30 3`
(the folder, the seeds, the km and the repeats). It takes about 15 minutes on 4 cores.

**The clock.** The times are processor seconds: the work of all the program's threads, read with
`Process.TotalProcessorTime` (`Work.cs`). The lint allows no stopwatch outside `core/Islands/` (the clock rule,
D17), so the kept program does not read wall time. The steps also run one after another here, so each step's
cost is its own. The game runs the palms and the cliffs beside the ground, and spreads the ground's rows across the
cores, so its wall time is shorter than these numbers. Read them as work, and as a worst case for a worker with one
core.

The first round of this work did read wall time with a stopwatch, before the lint flagged it. Within 20 km of home,
on this 4-core machine, it gave:

- seed 4's city island: 12.7 s;
- home: 4.0 to 6.3 s;
- the forest island: 4.0 to 5.7 s;
- every other island: 1.3 s at most.

The order was the same as with processor seconds.

## The rounds

1. **Every island once, cold** (`round1.md`, `round1.csv`: all 97 islands, with each step's seconds and the counts).
2. **Made again three times** (`round2.md`, `round2.csv`): the top ten, the five with the most triangles and the
   five with the most plants, the watched ones and the five heaviest unwatched. Each time a fresh island maker
   made them, and the least of the runs was kept.
3. **Where the time goes**, step by step (in `run.txt`, and drawn in `bars.png`).
4. **The making against the sail in**, at the ship's pace (`BoatPace.Ship`, 4.8 m/s). The sail runs from 3.2 km
   off the island's square to its farthest shore.

`run.txt` is the program's whole output.

## What was measured

Round 2, processor seconds (the least of three runs; the watched islands first, then the five heaviest unwatched):

| rank | seed | island | km from home | island maker s | steps s | make s | triangles | trees | palms | plants | rocks |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 4 | nearest city (downs, Medium Rolling) | 6.4 | 10.23 | 8.10 | **18.33** | 1,721,716 | 0 | 0 | 10,735 | 700 |
| 2 | 5 | nearest city (downs, Medium Rolling) | 23.3 | 8.49 | 8.10 | 16.59 | 1,797,034 | 0 | 0 | 10,388 | 700 |
| 3 | 4 | home | 0 | 2.43 | 13.55 | 15.98 | 1,504,670 | 15,852 | 3,601 | 15,469 | 3,429 |
| 6 | 1 | home | 0 | 0.26 | 14.71 | 14.97 | 1,507,446 | 15,852 | 3,791 | 16,211 | 3,490 |
| 7 | 3 | nearest city (thorn, Medium Mesa) | 20.9 | 6.46 | 7.60 | 14.06 | 2,013,842 | 0 | 0 | 7,847 | 700 |
| 10 | 1 | nearest city (downs, Large Rolling) | 21.5 | 7.11 | 6.27 | 13.38 | 1,456,660 | 0 | 0 | 7,889 | 700 |
| 11 | 1 | forest island | 6.2 | 0.00 | 10.73 | 10.73 | 486,028 | 10,195 | 0 | 498 | 1,342 |
| 15 | 4 | forest island (the lightest watched) | 6.1 | 0.00 | 9.20 | 9.20 | 480,784 | 10,680 | 0 | 498 | 1,343 |
| **16** | **2** | **rolling (downs, Large Rolling 622 m)** | 13.9 | 0.98 | 4.63 | **5.61** | 1,471,360 | 0 | 0 | 7,517 | 700 |
| 17 | 2 | ridge (downs, Large Ridge 469 m) | 17.7 | 0.44 | 3.19 | 3.63 | 572,174 | 0 | 0 | 10,982 | 700 |
| 18 | 3 | ridge (downs, Medium Ridge) | 28.1 | 0.38 | 1.68 | 2.06 | 369,694 | 0 | 0 | 7,529 | 700 |
| 19 | 2 | twins (palms) | 26.1 | 1.38 | 0.68 | 2.06 | 173,288 | 0 | 240 | 1,643 | 130 |
| 20 | 2 | ridge (jungle) | 16.5 | 0.68 | 1.30 | 1.98 | 357,522 | 0 | 0 | 5,396 | 700 |

The triangles are the ground's at the full grid, plus the rocks' and the cliffs' meshes. A plant, tree or palm is
counted once, as one thing: its own mesh is made in Unity, so its triangles are not in these numbers.

- **The top 15 of 97 islands are the 15 watched ones** (home, the nearest city and the forest island on each of the
  five seeds), in both rounds.
- **The 82 islands the bench does not watch**: median 1.0 s, most 5.6 s. The 5.6 s island is seed 2's large rolling
  downs island at (-5543, -12801), 13.9 km from home. That is 0.6 times the lightest watched island on its seed (the
  forest island, 9.6 s) and 0.37 times its nearest city (15.3 s). It has as many ground triangles as home
  (1.47 M against 1.5 M), but half home's plants and no trees or palms.
- **On seed 1, the game's seed**, the heaviest unwatched island is a rolling downs island 25.5 km out (17026, 18448):
  1.76 s, 0.32 M triangles and 3,655 plants. The watched islands take 11.6 to 16.9 s (round 1).
- **By biome** (round 1, `run.txt`), the heaviest made islands are downs and thorn. These are the biomes the great
  cities stand on. Every other biome's heaviest island takes about 2 s or less.

![each seed's islands round home](maps.png)

`maps.png`: one panel for each seed, 60 km across, centred on home, with rings at 5, 10, 15 and 20 km. A dot's area
is the island's making time. Red marks the top ten and grey the rest. A blue ring marks a watched island (home at the
middle, the forest island just south and east of it, the nearest city).

![the making by step](bars.png)

`bars.png`: round 2's islands, heaviest first. Each row shows its rank and seed, with a blue tick if watched. The
grid lines are a second apart. The colours are the steps:

| colour | step |
|---|---|
| 0 grey | the island maker |
| 1 tan | ground |
| 2 brown | cliffs |
| 3 yellow | palms |
| 4 dark green | forest |
| 5 blue | falls |
| 6 pale | rocks |
| 7 green | plants |
| 8 pink | path stones |

Where the time goes:

- **A great city's island** is mostly the island maker: settling its shape and planning its city takes 7 to 10 s.
  Next come its plants (4 to 5 s).
- **Home** is its ground (about 4.3 s, with the village's fine skin), its 3,700 palms (about 4 s) and its plants
  (about 5 s).
- **The forest island** is almost all its cliffs: 10.5 s of 10.7, the rock's mid meshes (`ForestRock.Mesh`, from
  `CliffRockStep`).
- **A plain made island** is mostly its plants.

Seen from above (each picture is labelled with the square's width in metres):

| seed 4's city island, the heaviest | seed 2's rolling downs, the heaviest unwatched | the forest island, seed 1 |
|---|---|---|
| ![](island-seed4-city-536936464.png) | ![](island-seed2-rolling-536805344.png) | ![](island-seed1-forest-0.png) |

The folder also holds `island-seed1-home-0.png`, `island-seed4-home-0.png`, `island-seed5-city-536936384.png` and
`island-seed2-ridge-536936400.png`.

## The side number: the making against the sail in

At the ship's 4.8 m/s, the sail from 3.2 km off an island's square to its farthest shore takes 11.6 to 13.8 minutes.

- The worst making is 18.3 processor seconds (seed 4's city island) against its 793 s sail: 2.3%.
- No island of the 97 takes longer to make than its sail in.
- At 12 m/s, faster than any boat (a jump), the worst is 5.8%.
- The island maker's part starts even sooner: the whole island is made from 5 km off (`MadeIslands.WholeWithin`), and
  a great city's island from 12 km (`MakeWithin`). So the raising's making has more time than this.

## What this does not measure (and why it does not change the answer)

- **Unity's half.** This does not measure the raise on the main thread (meshes and textures handed to the GPU),
  the grass, the colliders' baking, the flax, the surf's field, the trees' and plants' own triangles, or a great
  city's houses and people (`CitiesInWorld`). These scale with what is counted here: the ground's points, the
  plants and the trees. On every count the watched islands lead or tie: home leads the plants, trees, palms and
  rocks, and the cities lead the ground triangles. The one unwatched island that matches a watched one on ground
  triangles (seed 2's rolling downs) has half home's plants and none of its trees. A city's houses only add to the
  watched city.
- **The valley isle and the castles.** Neither is an island of the seed's sweep. The valley isle is made from its own
  file (`ValleyIsleDress`), and the castles view stands on the wreck's beach. Both are already watched.
- **The island maker's disk cache** (`IslandsKept`) is off here. In play a city island settled before is read back,
  which makes it lighter, not heavier.
- **The cloud machine.** It has 4 cores and is not the PC. The ranking is what matters, and it held across both rounds
  and both clocks.

## For the curator

Nothing to take. Islands might later grow heavier: denser plants on made islands, or a made island with cliffs like
the forest island's. If so, run this program again. A new heavy island would show as an unwatched row above the
forest island. It would then be added as a kept view with
`bench.mjs -bench-arrive at:<x>,<z>` (`BenchViews.Arriving`) at the coordinates the table gives.
