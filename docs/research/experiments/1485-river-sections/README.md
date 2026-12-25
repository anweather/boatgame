# #1485: a river whose cross-section changes down its length

**Verdict: don't, for now.** The rule as asked never fires on our islands. A made island's river falls 27 to 85 in a
hundred on average, and on five of eight rivers no stretch falls under 3%, so no flat floor is ever laid. Where one
does (three rivers, 8 to 33% of their length), it lies on a mesa's top or a ridge's shoulder, not toward the sea.

Laying the floor by length instead (over the lower 45% of the river) does give a flat strip 60 to 110 m wide at the
mouth. But our rivers run straight down a dome's flank with no valley round them, so the strip is a 4 m terrace cut
sideways into the hillside, not a valley floor.

The head's notch is the one part that works: 1.2 to 1.7 m deep today, 1.9 to 2.3 m and narrower in the trial. But it is
too small to see from more than a few metres.

The cross-section is worth making only once the river has a valley to lie in (#1117's ridges, #1118's network). Then try
it again by the catchment's size, not by the fall.

## The question

Would a made island's river read as real if its cross-section changed down its length, a narrow steep notch near its
head and a broad, nearly flat valley floor with low curved banks toward the sea? Today it is the same straight-sided
trench from source to mouth.

## What was built

`core/Experiments/E1485/` reads the core (with #1116's `Relief.cs`, #1118's `Flood.cs` and #1300's `Land2.cs`):

- `RiverWorkTrial.cs`: `RiverWork` copied. With the rule `Today` it gives the game's heights to within 0.1 mm (checked
  at 4,000 points on each island). The trial changes three things:
  - **The head** (first quarter of the river's length): half width 1.5 m and walls of 1.2 (50 degrees). The bed is cut
    up to 1.8 m deeper at the very head, tapering to nothing, within the 4 m cap, and never rising downstream.
  - **The floor**, set by one of two rules:
    - `ByFall`, the issue's rule: where the ground's fall over 40 m is under 3% (fully under 1%), a floor 15 to 30 m
      either side of the water, growing down the river.
    - `ByLength`, a second try: the same floor over the river's lower part, from 55% of its length, fully from 70%.
  - **The cut:** the floor is pulled down to 0.5 m over the bed. Beyond it a bank of `(d / 25 m)^2` rises to the
    untouched ground. The cut is still capped at 4 m.
- The islands: the first eight wet high islands from `Land2.High` whose river the game lays without a gorge. Each is
  settled as the game settles it (`IslandMaker.Settle`), and the game's river is swapped for the copy or the trial.
- Real streams: on Tahiti and Kauai, the largest stream to the sea, traced by a flood over the 36 m terrain tiles
  (`../1300-slid-flank/`'s `real.py`), and cut across at 15%, 50% and 85% of its length.

Run: `dotnet run --project core/Experiments/E1485 -c Release -- <folder> <real>`. The output is in `run.txt`.

## What was measured

| island | river m | mean fall | share of length under 3% / 6% | cut at the head, today -> trial (width m x depth m) | cut near the mouth: today, by fall, by length | landings today / by fall / by length | new flat land m2, by fall / by length | sites, ways the trial's ground touches (by length) |
|---|---|---|---|---|---|---|---|---|
| pines Twins, peak 57 m | 52 | 85% | 0 / 0% | 26x4.0 -> 14x4.0 | 21x4.0, 21x4.0, 28x4.0 | 1 / 1 / 1 | 16 / 48 | 1 of 6, 2 of 5 |
| jungle Ridge, peak 98 m | 162 | 58% | 0 / 0% | 10x1.7 -> 6x2.3 | 9x1.7, 9x1.7, 77x4.0 | 5 / 5 / 6 | 0 / 128 | 1 of 10, 1 of 5 |
| pines Ridge, peak 97 m | 175 | 52% | 33 / 42% | 61x4.0 -> 61x4.0 | 54x4.0, 54x4.0, 111x4.0 | 2 / 2 / 2 | 460 / 624 | 2 of 7, 1 of 7 |
| moor Dome, peak 64 m | 243 | 27% | 0 / 0% | 8x1.2 -> 6x1.8 | 9x1.5, 9x1.5, 77x4.0 | 5 / 5 / 5 | 0 / 912 | 1 of 10, 1 of 8 |
| jungle Dome, peak 85 m | 153 | 55% | 0 / 16% | 10x1.6 -> 6x2.1 | 8x1.2, 8x1.2, 110x4.0 | 3 / 3 / 3 | 0 / 1,312 | 1 of 8, 1 of 4 |
| pines Twins, peak 71 m | 133 | 54% | 0 / 0% | 18x1.9 -> 18x4.0 | 24x2.2, 24x2.2, 75x4.0 | 5 / 5 / 4 | 0 / 244 | 1 of 7, 1 of 5 |
| moor Mesa, peak 92 m | 284 | 38% | 31 / 38% | 42x4.0 -> 20x4.0 | 45x4.0, 90x4.0, 90x4.0 | 5 / 5 / 5 | 1,780 / 1,124 | 1 of 11, 0 of 13 |
| jungle Dome, peak 189 m | 690 | 28% | 8 / 16% | 8x1.3 -> 6x1.9 | 9x1.6, 12x1.6, 59x4.0 | 4 / 4 / 4 | 584 / 1,524 | 2 of 13, 2 of 9 |

The table's exact rows are in `run.txt`. A cut's width is all ground lowered over 0.3 m along a 120 m line across the
river, so it takes in other bends of the river the line crosses. Where today's cut is already 4 m deep and wide, the
river runs across a slope steeper than its bank and the bank is held by the cap: a ditch cut into a hillside.

- **The rule by fall never fires where it should.** Our islands are 100 to 600 m across and up to 190 m high, so their
  rivers are steep the whole way. Real streams of these islands fall about 5% on their lower half.
  - On five of eight rivers no stretch falls under 3%.
  - The flat stretches of the other three are a mesa's top (moor Mesa: the floor at the head and middle), a ridge's
    shoulder and the low end of the biggest dome.
- **The rule by length** gives a floor 59 to 111 m wide at 85% of the way down on every island, and 128 to 1,524 m2 of
  new flat ground (none on the smallest). But the ground round the river is a dome's or ridge's flank, not a valley.
  So the floor is a bench cut into the hill, with a 4 m scarp on its uphill side (`lower-1.png`, `lower-2.png`).
- **The head notch** is narrower and deeper (6 m by 1.9 to 2.3 m against 8 to 10 m by 1.2 to 1.7 m), as asked. It is
  a change of half a metre to a metre.
- **The landings** hold: one island gains one at the floor's flat mouth, one loses one.
- **Sites and ways:** the floor touches one or two sites and up to two ways an island.
- **Cost:** the trial's carving costs what today's does (1 to 52 ms an island over a 2 m grid, today and trial within
  2 ms), well under the 10 ms allowed.
- **Real streams** at 36 m a pixel (coarse, so their floors read wide):
  - Tahiti's largest valley: a floor within 10 m of the bed 73 m wide at 15% and 50% of its length, 182 m at 85%.
  - Kauai's: 53, 89 and 71 m.
  - Both lie in valleys whose sides rise 0.23 to 0.49 over 300 m. That valley is what our islands lack, and the floor
    is only its bottom.

## The pictures

- `sections.png`: four islands cut across the river at its head, middle and near its mouth (left to right): the
  ground without a river (pale), today (grey), by fall (green), by length (blue); 120 m across, 25 m high. Today's ditch
  and the trial's terrace are both small marks on a sloping hillside.
- `plan.png`: four islands today and by length, the river's points blue, its floor orange.
- `lower-1.png`, `lower-2.png`: the river's lower part close up (220 m), today and by length, from above and slanted.
  The floor is a flat bench with a scarp on the uphill side.
- `real-sections.png`: Tahiti's (top) and Kauai's (bottom) largest streams at 15%, 50% and 85% of their length, 3 km
  across, 400 m high: a V high up, a valley with a floor lower down.

## What a Unity builder must still do

Nothing yet. Come back to this when the islands have valleys (#1117's ridge network, #1118's stream network, #1301's
worn weather side). Then:
- lay the floor's width by the catchment, as #1118 has it, and pull the floor down where the fall eases;
- check the floor as flat land the site planner may take;
- look in Unity, from a boat at the mouth and from a hilltop.

The head's notch alone (half width 1.5 m, walls 1.2, a little deeper) could go into `Gorge.River` as a small change if a
builder wants it, but nobody will see it from the sea.
