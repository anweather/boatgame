# #1509: a small tide on the world's clock

**The question:** would a small tide on the world's clock (the moon's pull twice a moon's day, the sun's twice a day,
springs and neaps every few days, its range set by the coast) give the reefs a low water when they show and the
crossings a time worth waiting for, where today the sea's level never moves?

**Verdict: take it.** The bar was the reef awash a few times in a two-hour session, mostly at springs, and the water
seen to move on a beach within about five minutes. At a 0.6 m spring range on the home island as it is played (the
grown home), the reef's crest shows at every spring low water (8 of 8 a month), about 1.2 km of it at a time and up to
1.5 km, against 0.2 km at a neap low: six times as much, so the moon's shape tells it. A two-hour session has about 10
low waters, 6 of them springs. A watcher on the beach sees the water move 10 cm in a median 0.9 minutes at springs and
2.0 at neaps, 4.0 and 7.8 minutes at the slowest (at the turn of a neap tide). A high water comes every 11.4 minutes, so it is never
slow enough to miss and never fast enough to read as a wave.

Two things the issue assumed do not hold, and a builder should know them:

- **The reef's nominal top (0.45 m under) is never awash at a 0.6 m range**: a spring low leaves 0.15 m over it. What
  shows is the shallower part of the crest, which the reef's own noise already makes: 10% of the grown home's crest is
  0.30 m or less under today. To have the nominal top awash takes a range of 0.8 m (6.5 minutes a month) or 1.0 m (18.5
  minutes a month, dry for 5.7).
- **The raft is never stopped by the reef's breaks.** They are 1.15 m deep and the raft floats 0.09 m deep. The
  crossings the tide changes are others: the raft over the crest itself (91% of the crest is deep enough for her today;
  10% at the lowest spring low, 62% at a neap low, all of it at a spring high), and **the ship through the home gap**.
  The gap is 2.2 m deep and the ship draws 2.2 m: today she has nothing under her keel there, and with the tide she
  would touch for half of every month (79 of 160 minutes) and never have half a metre under her at 0.6 m. That is a
  crossing worth waiting for, but the gap's depth is the curator's to set first (below).

## What was built

`core/Experiments/E1509/` (its own console project, only reading `World.csproj`; nothing in the game changed):

- `TideTrial.cs` is the trial tide, a plain sum of the world's clock that `Sky` already keeps. The moon's part, twice a
  moon's day (the 20-minute day and the 8-day month make a moon's day 22.9 minutes, so a high water every 11.4), takes
  its hour angle exactly as `Sky.NightSky` places the moon (the local hour, less 12, less the month's share of a day).
  The sun's part, twice a day (every 10 minutes), is 0.46 of the moon's. They beat into springs at the full and the new
  moon and neaps at the half moons, every 4 days (80 minutes). High water follows the local hour (`Warmth.LocalHour`),
  so it sweeps east to west as the sun does. The small moon is left out: at 2.6 days round it and its size, its pull
  would be far too small to see. The range is 0.6 m at springs at home; another island's is 0.6 m times 0.7 to 1.3 from
  `Seeded.Plan(island seed, 1509)`; `RangeAt` fades it to none 2 km past an island's reef. A sound or a funnelled bay
  having more is not modelled: the plan has no such shape yet.
- `RingScan.cs` reads an island's reef from its own ground (`IslandPlan.Shape`, tunnels left out) along 2,880 rays from
  its middle: where each ray's crest stands and how deep it is (the highest ground a drop crosses between the open sea
  and the lagoon), whether the ray reaches land first, and the lagoon's floor inside the crests. Runs of rays deeper
  than 0.9 m are the openings (the gap and the breaks).
- `Islands.cs` takes the grown home (as every game run plays it), today's home shape, and the five islands with a reef
  nearest home among the seed's plan islands (`IslandPlan.OfSquare`, seed 1; two high islands, an atoll and two
  cays; an island maker's island in the same square is not looked at).
- `Program.cs` runs a month (8 days, 160 minutes) every 5 s at each island's dock or middle. Run it with
  `dotnet run -c Release --project core/Experiments/E1509` (40 s). Every number is in [numbers.txt](numbers.txt).

The raft's depth is the game's own: `HullWater.Afloat` of `BoatDesign.Raft` puts her bottom 0.09 m under the water.
She is given 0.3 m to cross anything (her depth and some chop). The ship's is `ShipPlan.Draft`, 2.2 m, and
`OwnRaftPlan.ShipUnderKeel`, 0.5 m.

## What was measured

The grown home, its crest 4,808 m long under water and 334 m on land or joined to the shore, its lagoon 79 ha. Its
crest's depth today, by share of its length: 1% 0.21 m or less, 10% 0.30 m, half 0.44 m, 90% 0.59 m.

| spring range at home | 0.6 m | 0.8 m | 1.0 m |
|---|---|---|---|
| level, lowest to highest | -0.29 to 0.30 m | -0.39 to 0.40 m | -0.49 to 0.50 m |
| crest awash (under 0.1 m) at a spring low, mean and most | 1,217 m, 1,541 m | 2,694 m, 3,237 m | 3,941 m, 4,323 m |
| the same at a neap low | 192 m, 267 m | 515 m, 702 m | 1,048 m, 1,407 m |
| crest dry at the lowest low | 403 m | 1,511 m | 3,225 m |
| the nominal top (0.45 m) awash, minutes a month | 0 | 6.5 | 18.5 (dry 5.7) |
| the raft over the crest: share of it she can cross at the lowest low, at a neap low | 10%, 62% | 1%, 49% | 1%, 35% |
| beach: 10 cm, median (slowest) at springs, at neaps | 0.9 (4.0), 2.0 (7.8) min | 0.7 (3.5), 1.5 (6.5) min | 0.6 (3.1), 1.2 (5.6) min |
| the longest spell with the crest awash | 4.5 min | 4.8 min | 4.8 min |

Today, with no tide, 2 m of the home crest is awash.

At 0.6 m (each island its own range for the others):

| island | range | crest awash at a spring low | at a neap low | spring lows with 100 m or more awash | beach: 10 cm, median (slowest) at springs | at neaps |
|---|---|---|---|---|---|---|
| home, grown | 0.60 m | 1,217 m | 192 m | 8 of 8 (and 6 of 6 neaps) | 0.9 min (4.0) | 2.0 min (7.8) |
| home, today's shape | 0.60 m | 285 m | 39 m | 8 of 8 (0 of 6 neaps) | 0.9 min (4.0) | 2.0 min (7.8) |
| high island 5.9 km off | 0.72 m | 734 m | 162 m | 8 of 8 | 0.8 min (3.7) | 1.7 min (6.9) |
| atoll 6.9 km off | 0.50 m | 120 m | 34 m | 4 of 8 | 1.2 min (5.0) | 2.4 min (9.8) |
| cay 7.9 km off | 0.44 m | 115 m | 18 m | 4 of 8 | 1.3 min (5.5) | 2.8 min (20.8) |
| cay 9.1 km off | 0.44 m | 156 m | 18 m | 8 of 8 | 1.3 min (4.9) | 2.8 min (20.5) |
| high island 12.8 km off | 0.72 m | 437 m | 71 m | 8 of 8 | 0.8 min (3.9) | 1.7 min (6.8) |

Every island has 14 low waters a month, 10.5 in a two-hour session. The water moves at most 17 cm a minute at 0.6 m (29
at 1.0 m). The openings: every break is 1.15 to 1.66 m deep and never stops the raft; the home gap (2.2 m) and the
gaps of the high island 5.9 km off (2.22 m) and the one 12.8 km off (2.20 m) are each as deep as the ship draws, so she
touches in them half the month; the atoll's gap (3.06 m) always lets her through with half a metre under her.

[home-month.png](home-month.png): the sea at the home dock over the month, the springs shaded, with the level the
shallowest twentieth of the crest is awash at and the level the nominal top would be.

![The sea at the home dock over a month](home-month.png)

[home-today.png](home-today.png) and [home-spring-low.png](home-spring-low.png): the grown home's reef today and at a
spring low (orange awash, brown dry, the openings in red). At a spring low the crest shows as a broken orange line
round the outer edge; the lagoon's coral heads (0.9 m under) stay under.

![The grown home's reef at a spring low](home-spring-low.png)

## What it would cost

M. The tide itself is small: `TideTrial` is a page of plain C# on the clock the game already has, the same on every
machine, with nothing to send between players. The cost is everything that reads the sea's level as 0: the sea's
height and its shader, the boats' floating, the shore's foam and breakers and its wet sand, the swimmer, washing up,
the reef's look (awash, breaking over it at low water), the dock and the ship's berth (`OwnRaftPlan.LowestSea` already
keeps 0.5 m for a lower sea), the beach plants' wash-up line, and the glossary's "the game has no tide" in the great
city's run-up. The kept numbers, fingerprints and scripted runs that read the sea at 0 move with it.

## What a builder with Unity must still do

- Put the level into the sea where it is read and drawn (one number a place, `TideTrial.Level`, added to the sea's
  height), and look at it on the grown home at a spring low: does the crest's broken line of awash reef, and the swell
  breaking white over it, read as "the reef is showing", and does the beach's edge creeping up and down read as a tide
  and not as a bug.
- Decide the range: 0.6 m makes the crest's shallow parts show; 0.8 m makes its nominal top show too.
- **Decide the home gap's depth first.** At 2.2 m it is exactly the ship's draft: with any tide she touches there half
  the month. Either deepen the gap (the atolls' are 3 m) or keep it as a high-water passage on purpose.
- The whirlpools' strength runs on a 30-minute cycle of its own; the tide's is 11.4 minutes. Tying them (#1510 asks)
  would make a whirlpool's slack every 5.7 minutes.

## Found on the way

- The grown home's reef has two narrow deep openings where the grown reef meets today's kept reef east of the island
  (at about 67 and 96 degrees from its middle: 7 m wide and 3.0 m deep, and 5 m wide and 4.0 m deep), beside the gap and
  the break the plan lays. They may be seams of the kept ground rather than meant; they show in
  [home-today.png](home-today.png) as the two red marks north and south of the gap.
