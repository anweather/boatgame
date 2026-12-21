# #1301: an island worn by its age and its weather side

**Verdict: take it, as a weight on the valleys rather than as valleys of its own (medium).** An age from the seed, and
a weight of how squarely each slope faces the weather, read as asked:
- A young island is an unbroken dark shield.
- An old one's weather side is cut into valleys running to the sea, with red soil on their walls.
- Its lee keeps its smooth slope.

From above, the wet side is plainly the worn side and an old island looks older (`ages-1.png`, `ages-2.png`). Measured,
an old island's weather side is 1.6 to 3.9 times as cut up as its lee, as Oahu's Ko'olau (1.5 times) and Kohala (5
times) are, and the lee does not change.

Two things keep it from being taken as built here:
- **The valleys are straight radial spokes** of one shape, which read as made, not worn. The real task should weight
  #1117's ridge network (or #1118's streams) by age and facing, not lay valleys of its own.
- **The young island is not smooth enough to read young.** The game's own bumps and cliffs leave it two to eight times
  as rough as Mauna Loa's young flank, so "young" needs the bumps toned down too.

How dark rock, red soil and green read from the sea at 1 km is Unity's to judge.

## The question

Would a made island's ground read as real if its age and its weather side shaped it? A young island would be an
unbroken dark shield with no streams. An older one would be cut on its wet, windward side into deep valleys running
to the sea, with streams, red soil and cliffs between the valley mouths, while its dry lee stays a smooth shield slope.
Today a made island's high ground is the same on every side and at any age.

## What was built

`core/Experiments/E1301/` reads the core (with #1116's `Relief.cs` and `RaisedTrial.cs`, #1118's `Flood.cs`, #1300's
`Land2.cs`):

- `Worn.cs`:
  - **The age** from the seed, leaning by biome: the cone 0.03 to 0.3, the jungle and palms 0.5 to 0.95, the rest
    0.25 to 0.8 (D2: fixed by the seed).
  - **The valleys:** 14 to 21 bearings from the seed, each wandering a little with distance. Each valley's **wear** is
    the age's part over 0.3 times how squarely its bearing faces `GroundLayers.WeatherFrom` (full within about 45
    degrees of the weather, none past about 110).
  - Each valley is cut into the raised ground (`RaisedTrial.lift`, before the game's bumps) by up to 60% of the height
    there. It reaches from 35% of the way to the summit (shallow wear) to the summit itself (full wear), and is 5 m
    plus 11% of the island's radius wide, widening toward the sea.
  - Under age 0.3 nothing is cut.
  - **The paint:** dark rock when young; when older, green on the weather side, dry tan on the lee, red soil on the
    worn valleys' steep walls.
- **Measured** on 8 high islands of the cone, jungle, palms and pines (world seed 1's weather, from bearing 113), at
  ages 0.1, 0.5 and 0.9 and at each island's own age:
  - **dissection** on each half: the mean height off a blur of 8% of the radius, over the peak, on land over a tenth of
    the peak;
  - the channel length the flood finds (catchment over 3,000 m2);
  - the landings.
- **The same dissection** on real islands from the terrain tiles (`../1300-slid-flank/`'s `real.py`), with the trade
  wind from 60 degrees: Kohala, Oahu's Ko'olau, Kauai, Mauna Loa.

Run: `dotnet run --project core/Experiments/E1301 -c Release -- <folder> <real>`. The output is in `run.txt`.

## What was measured

Dissection, weather side / lee:

| island | own age | age 0.1 | age 0.5 | age 0.9 | landings at 0.1 / 0.9 |
|---|---|---|---|---|---|
| pines Dome r 255 m peak 77 m | 0.59 | 0.036 / 0.027 | 0.037 / 0.027 | 0.047 / 0.027 | 5 / 5 |
| cone Caldera r 66 m peak 75 m | 0.14 | 0.049 / 0.058 | 0.048 / 0.058 | 0.044 / 0.058 | 1 / 1 |
| jungle Ridge r 189 m peak 84 m | 0.80 | 0.009 / 0.008 | 0.010 / 0.008 | 0.031 / 0.008 | 4 / 4 |
| pines Dome r 148 m peak 69 m | 0.41 | 0.019 / 0.020 | 0.019 / 0.020 | 0.031 / 0.020 | 6 / 5 |
| cone Caldera r 563 m peak 264 m | 0.18 | 0.039 / 0.040 | 0.042 / 0.040 | 0.064 / 0.041 | 4 / 4 |
| jungle Mesa r 137 m peak 101 m | 0.53 | 0.034 / 0.033 | 0.035 / 0.033 | 0.040 / 0.033 | 8 / 8 |
| cone Caldera r 472 m peak 180 m | 0.14 | 0.042 / 0.038 | 0.044 / 0.038 | 0.063 / 0.039 | 1 / 1 |
| jungle Ridge r 271 m peak 131 m | 0.80 | 0.015 / 0.020 | 0.016 / 0.020 | 0.034 / 0.020 | 4 / 4 |

| real island | trade-wind side / lee |
|---|---|
| Kohala (old, cut on its north-east) | 0.036 / 0.007 |
| Oahu's Ko'olau | 0.088 / 0.059 |
| Kauai (old, cut all round) | 0.055 / 0.058 |
| Mauna Loa (young) | 0.007 / 0.004 |

- **The weather side wears and the lee does not.** At age 0.9 the weather side's dissection rises by 30 to 240% over
  age 0.1, and the lee stays within 0.001. At age 0.5 it rises only a little (the wear is the age's part over 0.3).
- **Against the real islands:** an old made island's weather side (0.031 to 0.064) is as cut up as Kohala's (0.036).
  Its lee keeps the game's own roughness (0.008 to 0.058), which is two to eight times Mauna Loa's young flank
  (0.004 to 0.007): the game's bumps (a tenth of the peak, everywhere) and its shore cliffs. The mesa's and the
  calderas' own steps leave little for the valleys to add.
- **Streams:** the flood finds channels on every island at every age, and the weather side's channels lengthen as it
  wears (jungle Ridge 141 m to 482 m, the lee 28 m to 20 m). So "no streams on a young island" has to be a rule (no
  river under age 0.3, its source on the weather side), not something the ground gives.
- **Landings** hold (one island 6 to 5 at age 0.9).

## The pictures

- `ages-1.png`, `ages-2.png`: each island at ages 0.1, 0.5 and 0.9 (left to right), painted as `Worn.Paint`. The red
  line points to the weather. Young is dark and whole; old is green and cut on the weather side, its lee tan and
  smooth. The valleys are spokes.
- `from-the-sea.png`: one island from 1 km off, young (top) and age 0.9 (bottom), from the weather side (left) and the
  lee (right). The worn side shows notches on its upper slope; the lee is the same as before.
- `real.png`: Kohala (the north-east cut, the south-west smooth), Kauai (cut all round, deepest on the north and
  east) and Mauna Loa's young south-west flank (smooth, its lava flows the only marks).

## The real task

1. **The age:** `age` in `IslandRecipe` from the seed, leaning by biome as here, behind a recipe flag.
2. **The valleys:** weight #1117's ridge network or #1118's stream network, whichever is built, by `age` and by
   facing `WeatherFrom`. Don't cut spokes. Then:
   - no river under age 0.3;
   - the river's source on the weather side (the highest ground facing the weather, not the highest ground);
   - the game's bumps (`0.1 * peak * Fbm`) toned down on a young island so it reads as a smooth shield.
3. **The colour:** pass the age and the facing to the ground's colour layers (`GroundLayers`): dark rock when young,
   red soil on worn steep ground, green on the weather side.
4. **Tests:** `IslandCheck.Landings` passing; `IslandSeedsTests` kept with the flag off.

A Unity builder would then look at two islands from the sea at 1 km, the weather side and the lee, and from 5 km. The
question is whether the dark young shield and the green, cut old weather side read as two ages.
