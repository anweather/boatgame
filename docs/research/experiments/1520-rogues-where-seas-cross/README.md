# #1520: rogues where seas cross

**The question:** if a great storm's rogue waves came where seas cross, could a crew learn where in a storm a rogue is
likelier, and leave it? Today a rogue may come in any 2 km square of a great storm.

**Dropped (2026-12-22): its code is not in the game.** It stays on the branch `experiment/1520-rogues-where-seas-cross`
(58b46bc33), pushed for the record: the crossing measure `SeaCrossing`, the weighted `StormRogues`, `-rogues-crossed`,
its tests and the long test that writes the CSVs `map.py` draws. Take it up again only if the sea comes to cross over
a fifth of a great storm.

**Verdict: not with today's sea. There is too little crossing in a great storm for it to teach anything.**

1. Only 3 to 5% of a great storm's sea is crossed (a second sea holding a quarter of the long waves' energy, more than
   30 degrees off the main one). 88% of it is one clean sea.
2. The rogues still in half of all squares and slots, as now, they can fall at most about 2.2 times as often per km2
   where seas cross as where the sea is clean. That misses the 3 times the issue asks for. Getting to 3 times costs
   about a third of all rogues (the rate table below). And a crew keeping to clean water would meet only 10% fewer
   rogues than today.
3. To teach, the sea itself must cross more inside a great storm, a fifth of it or more. That could come from a
   lingering old sea that outlasts the turning wind, or a storm's swell as tall as its wind sea. Then rerun this test.
   Until then the switch stays off and the M half (pictures and a play) is not worth doing.

## What was built

It is behind `-rogues-crossed`, off by default. Off, nothing changes. `StormRogues.In` is the same sum (`Comes(...)
< Share`), `Near` is untouched, and `StormRoguesComing` takes the same path as before.

- `unity/Assets/Boat/Scripts/Sea/SeaCrossing.cs` (core, the sea module) measures how crossed the sea is at a place:
  - **`Of(sea, place)`:** over the drawn waves' energy (each wave's a² times its share at the place, so a swell in an
    island's lee counts less), only the long waves count, those at least half the sea's mean length.
    - The main sea is the way with the most energy within 15 degrees of it.
    - The crossed share is the long energy more than 30 degrees off that way.
    - The other sea is found the same way among the waves that are off.
    - `Bisector` is the way halfway between the two.
  - **`At(seed, place, world, pace, ahead)`:** builds the sea at a place the view may be far from, then measures it:
    - the wind sea and its memory of the last minutes (`SeaOfWeatherAhead.Sea`);
    - the far swell;
    - the storms' swell (`StormSwell.Find`, without the islands' lee).
- `unity/Assets/Boat/Scripts/Strike/StormRogues.cs` (core): `Comes` is the seed's own number for each square and
  slot, the same squares, slots, places and times as before.
  - `ShareWhere(crossed)` is the chance a square and slot holds a rogue: 0.45 where the crossed share is 0.1 or less,
    rising to 1.0 at 0.25 and above. Today it is 0.5 everywhere.
  - `NearCrossed` is `Near` with the crossing asked only of the few rogues already in reach and in time.
- `unity/Assets/Boat/Scripts/Meteor/StormRoguesComing.cs` (Unity, not compiled here): with the switch on:
  - it lists the rogues with `NearCrossed`, the crossing taken from `SeaCrossing.At` at each rogue's place and time;
  - each rogue runs along the bisector of the two seas, not the wind's way.
  - The freak wave aimed at a crewed boat (`Freaks`) is unchanged.
- `unity/Assets/Boat/Scripts/World/CommandLine.cs`: the switch's row.

## What was measured, outside Unity

`core/Tests.Sea/RoguesCrossedTests.cs`, 6 tests, all passing:

- **5 quick tests:**
  - one storm sea reads 0.000 crossed;
  - two equal seas at right angles read 0.49, their bisector within 10 degrees of halfway;
  - a weaker second sea crosses less;
  - the share rises with the crossing;
  - `NearCrossed` keeps exactly the seed's squares and slots that pass, and `In` is unchanged.
- **One long test, `TheGreatStormsCrossedSeaAndItsRogues`** (`[Category("Long")]`, about 55 s). It surveys seed 1's
  stormy seas (16 by 16 km round their middle, every 500 m, every half hour, for 12 hours after the quiet start). Run it
  with
  `dotnet test core/Tests.Sea --filter "FullyQualifiedName~TheGreatStorms" --logger "console;verbosity=detailed"`.

| a great storm's sea (7952 samples) | share of its area |
|---|---|
| clean, crossed share 0.1 or less | 87.8% |
| between | 9.6% |
| crossed, 0.25 and up | 2.6% (5.1% by the seed's rogue squares and slots, which fall at any time) |

The crossed share's spread, in tenths: 6985, 600, 249, 100, 18, then none above 0.5.

**The rate table** (the crossed sea's share 1.0):

| clean share | rogues an hour of great storm, against today | crossed per km2, against clean |
|---|---|---|
| 0.50 | 106% | 2.0 |
| 0.46 | 99% | 2.2 |
| **0.45 (the switch's)** | **97%** | **2.2** |
| 0.40 | 88% | 2.5 |
| 0.35 | 78% | 2.9 |
| 0.30 | 69% | 3.3 |
| 0.25 | 60% | 4.0 |

**The seed's own rogues in those 12 hours:** 665 today, 670 with the switch (101%). Of those, 505 fall in clean sea, 94
between and 71 where seas cross: **2.3 times as often per km2 where crossed as where clean.**

There is a ceiling. With today's 0.5 chance in every square and slot, and a crossed area share p, the most a held rate
allows is (1 - p) / (0.5 - p): 2.1 at p = 5%. Reaching 3 times with the rate held needs p of a quarter or more.

**The map,** `map.png` (written by `map.py` from the numbers the long test writes when `ROGUES_MAP_OUT` names a folder):

- **What it shows:** seed 1's great storm at its widest moment (world 26400 s). The shade is the crossed share at
  200 m, from pale (clean) to dark orange (0.35 and up). Black dots are the rogues raised within 15 minutes of that
  moment; rings are the squares' draws that raised none.
- **The crossed sea:** it lies along the storm's north rim and in a faint band across it. The rest is clean. Why there
  was not looked into; likely where the wind has turned in the last minutes and the older sea lingers.
- **The rogues:** they are spread almost evenly, because clean water still holds 0.45 of them. Nothing on the map would
  tell a crew where to go.
- **A seam:** there is a straight edge in the top left. It was not looked into; it is likely an edge in the weather's
  cells.

## How to see it

No views file this round: the S half is the numbers and the map. The verdict above says the M half is not worth taking
yet.

**If the sea is made to cross more and the numbers pass, the M half would be:**

- **Pictures from the deck:** a views file in `tools/views/sea/` showing a crossed sea next to a clean one at the same
  height (Hs about 8 m), sun and grey, near (deck) and far (40 m up). Can someone tell which is which without being
  told?
- **A short play:** a player told only "crossing seas breed rogues" picks where to ride out a great storm, with
  `-rogues-crossed`.
- **Commands:** `node tools/views/views.mjs <file> <folder>/off`, then
  `node tools/views/views.mjs <file> <folder>/on --game -rogues-crossed`.
