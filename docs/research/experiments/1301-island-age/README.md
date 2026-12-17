# #1301: an island's age and its weather side

**Verdict: take it, and check the look in Unity.** Today every made island looks young all round: its weather side
is cut no more than its lee (1.0 to 1.2 times, the same as Mauna Loa's 1.0). Old islands worn by the trial are cut
1.5 to 2.2 times more on the weather side than on the lee (the domes), between Kauai's 1.6 and the Ko'olau's 2.0, though still short of
Kohala's 3.0. Their lee stays today's smooth shield, their weather shore stands as cliffs between open valley mouths,
young islands (the cone) are left as they are, every island keeps its landings, and it costs about 8% more to
make an island's heights. Seen from the sea, the weather side of an old island reads as worn and its lee as a shield. What waits
for Unity: the ground's colours (dark young rock, red old soil), the forest on the valley walls, and whether it reads
from a boat at 1 km.

## The question

Would a made island's ground read as real if its age and its weather side shaped it? A young island would be an
unbroken dark shield with no streams. An old one would be cut on its wet weather side into deep valleys running to the
sea, with cliffs between their mouths, while its dry lee stays a smooth shield slope. Today `IslandShape.Raised` gives
every island the same high ground on every side and at any age.

## What was built

In the game, behind a switch, off by default:

- `IslandRecipe`: `worn`, `age` (0 to 1) and the weather side (`weatherX`, `weatherY`). `Worn(weatherFrom)` takes the
  island's age from its biome's range (`Biome.age`) by the seed (`AgeOf`). The ranges: the cone 0.02 to 0.25, the ash
  garden 0.1 to 0.4, glass and geode 0.15 to 0.5, the palm isle and bamboo 0.5 to 0.95, the jungle 0.6 to 0.98, every
  other biome 0.2 to 0.9. `WornAt(weatherFrom, age)` sets any age. `IslandMaker.Fitted` carries the wear to a recipe it
  rolls again.
- `IslandShape`: on a Dome, Ridge, Caldera, Twins or Crescent older than 0.3, `Raised` multiplies the ground by one
  less a valley cut. `ValleyAt` lays the valleys: 8 to 24 channels round the middle (about one every half radius of
  shore), or square across a ridge's line, or round each lobe's middle for twins. Each one meanders and has its own
  seeded depth, a flat floor and steep walls that widen with age. How far up a valley runs and how deep it cuts grow with
  the age times how much its slope faces the weather (`WetSide`: the lee gets a twentieth). An old valley runs from
  the sea to 0.85 of the way to the top; a lee valley stays short and shallow. Since the cut multiplies the height, no
  valley floor goes below the sea. On an old weather shore the land between the valley mouths stands as cliffs
  (`WornCliffAt`). The sea floor keeps the unworn cliff's slope, as a first try drew dark rays on the shallows.
- `IslandWear`: `-island-age` (a row in `CommandLine.cs`, read by `MadeIslandsInPlay` with `-made-islands`) wears every
  placed island's recipe in `IslandLayout` with the world's weather side (`WorldSites.WeatherFrom`, the sky's own).
- Tests: `core/Tests.Islandmaker/IslandWearTests.cs`. Off, young, or a landform that does not wear (a mesa): the ground
  is today's to the bit. Old: the weather side is cut more than three times the lee on a dome, its shore has cliffs and
  valley mouths, it is still fit, and it keeps at least as many landings. A middle age cuts less than an old one. The
  cone is always young and the jungle always old.

The experiment, `core/Experiments/E1301/`: eight islands, one of each of eight biomes, the first seed with a landform
that wears (jungle dome, palm twins, cone dome, pine dome, moor dome, downs ridge, bamboo twins, thorn ridge), each made
as today and worn at ages 0.1, 0.5 and 0.9, with world 1's weather (from bearing 113). `real.py` fetches the real
heights (Mapzen's terrain tiles, about 36 m a pixel). Run:
`python3 core/Experiments/E1301/real.py <real>` then
`dotnet run --project core/Experiments/E1301 -c Release -- <folder> <real>`. The whole output is `run.txt`.

**How cut a side is:** the ground's height minus the ground smoothed over 0.12 of the island's radius, root mean
square, over the peak, on the land higher than a tenth of the peak that slopes toward the weather (facing it by 0.4 or
more) or away from it. The same measure was taken on the real islands, with the trade wind from bearing 60 and the
radius taken as 12 km (Kohala, the Ko'olau), 16 km (Kauai) and 30 km (Mauna Loa).

## What was measured

How much more the weather side is cut than the lee:

| | today | 0.1 | 0.5 | 0.9 |
|---|---|---|---|---|
| jungle dome | 1.08 | 1.08 | 1.25 | **2.01** |
| cone dome | 0.97 | 0.97 | 1.22 | **2.16** |
| pine dome | 1.17 | 1.17 | 1.31 | **1.95** |
| moor dome | 1.20 | 1.20 | 1.25 | **1.50** |
| palm twins | 1.12 | 1.12 | 1.15 | 1.44 |
| bamboo twins | 1.11 | 1.11 | 1.14 | 1.54 |
| thorn ridge | 1.02 | 1.02 | 1.07 | 1.61 |
| downs ridge (19 m high; its ridge already lies across the weather) | 4.98 | 4.98 | 5.06 | 5.84 |

| real ground | weather side over lee |
|---|---|
| Mauna Loa, young | **1.01** |
| Kauai, the oldest | 1.63 |
| the Ko'olau | 2.04 |
| Kohala, old, cut on its north-east | **3.01** |

- **Today all the made islands look young** (0.97 to 1.20, with Mauna Loa at 1.01). At age 0.1 nothing changes (it
  is today's to the bit). At 0.5 the lower weather slopes get gullies (1.14 to 1.31). At 0.9 the weather side reads as
  the worn side (1.44 to 2.16), at about Kauai's and the Ko'olau's ratio, not Kohala's. The lee moves by under 5% on
  the domes and twins, and by 18% on the thorn ridge, whose lee by slope still takes a few of its weather valleys' heads.
- **The cut itself:** on an old dome the weather side departs from its smoothed self by about 0.09 to 0.12 of the peak,
  against 0.04 to 0.06 today.
- **Streams:** a drained-area network (#1118's `Streams`, 0.02 km² a stream) finds 0 to 3 stream heads on these
  islands at any age: they are too small to tell much. On the old ones the heads move to the weather side (jungle 1
  weather side to 1 lee today, 3 to 1 at 0.9). A rule that a stream may start only where the age and the weather side
  wear the ground 0.3 or more (`IslandShape.WornAt`) keeps none at 0.5 or younger and 2 to 4 heads on an old island.
  The game has no streams yet (#1118 said not on today's ground), so the rule is the one to give them when they come.
- **Landings and fit:** every island at every age is fit. The old ones have as many landings or more (the cone 5 to 6,
  the thorn ridge 4 to 5, the bamboo 3 to 6): the cliffs between the valley mouths split one long landing into several.
- **Land:** the same to the tenth of a hectare (the cut never takes land under the sea).
- **Cost:** the heights of a 161 x 161 grid, 17.6 to 26.7 ms today, 18.2 to 29.1 ms worn at 0.9 (3 to 17% more, 8% on
  the mean). `ValleyAt` is one more noise call a point.

## The pictures

- `sheet.png`: one row an island (in the order above), columns today, 0.1, 0.5, 0.9, from above, north up, the blue dot
  on the side the weather comes from. At 0.9 the weather half of each dome is cut by meandering valleys from the shore
  most of the way to the top, with cliffs between their mouths; the lee half is today's.
- `slant.png`: the four largest islands (the jungle, the cone, the pines and the downs) at 0.9 from the sea, low,
  columns: the weather side, the lee, and today from the weather side. The sun is behind the lee view, so the weather
  side is also the darker one. Judge the shapes, not the light.
- `real.png`: Kohala, Mauna Loa, the Ko'olau and Kauai, north up, the blue dot toward the trade wind. Kohala's
  north-east valleys (Pololu to Waipio) against its smooth lee, Mauna Loa smooth all round.

## What it is not yet

- **The look:** the young island's dark rock and the old one's red soil and green are Unity's (`GroundLayers`, the
  biome's looks); nothing here changes a colour.
- **Kohala's depth:** the trial's old domes are cut about two-thirds as hard as Kohala, relative to the lee. Deeper cuts
  started to read as a starburst from above on these small islands; the valleys could be fewer and deeper with #1117's
  branching ridges, if that is built.
- **Two players:** the switch is not sent from the host to a joining machine; both must start with `-island-age`.
- **The far view and the coarse step** take the worn ground as the made island does; not looked at.

## The real task

Turn the switch on by default after a look from the boat in Unity: `-made-islands -island-age`, two old islands
(the jungle and a pine dome) at 1 km from the weather side and from the lee, beside today's. Then give the ground its
colours by age (dark rock under 0.3, red soil on old valley floors) and, when streams come (#1118), start them only
where `WornAt` is 0.3 or more. A Unity builder compiles `IslandMaker/IslandWear.cs` (new), `IslandShape.cs`,
`IslandRecipe.cs`, `IslandMaker.cs`, `IslandLayout.cs`, `Biome.cs`, `Biomes.cs`, `MadeIslands/MadeIslandsInPlay.cs` and
`World/CommandLine.cs`.
