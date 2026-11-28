# K36: the inn's evening out of doors, children on the greens, the day's end spread, workmates apart

The owner's answer: "Yes, tables outside" (the inn's evening spills out of doors: benches and tables by its door, a fire
or lamp, a few standing). And three faults the PC's pictures of Mawas (bone, seed 13, 454 people) showed: no child on any
of its six play greens at noon or 15:30; at about 18:00 the lanes empty at once; the people of one workplace all leave in
the same moment.

## What changed

- **The inn's tables** (the plan, `CityLayouts.InnYard`): before each inn's door three tables, each with a bench either
  side, clear of every street, doorway and building (`CityClear`), and its light beside the door: an `inn fire` in the
  chalk city (its cresset), the stilt city (its mud box) and the cliff city, an `inn lamp` in the rest. Every one of the
  nine cities `CityPlanTests` lays has its three tables and its light.
- **The inn's evening out of doors:** two in five of the inn's evening company (`innOutShare`) are out of doors by its
  door; seven in ten of those sit at its tables while a seat is free (three to a bench), the rest stand with a cup round
  its lamp or fire. Under rain or a storm's sign they go in. The inn also draws, straight from work, those who work
  within half a game hour of it and live within an hour and a half.
- **The greens first:** a child goes to the play green whose walk is shortest, if it is within 0.75 game hours (80 m)
  by the streets and has room, else the nearest open plot within its half hour as before, else the street by the house.
  A green holds one child for each 20 m2 (Mawas's six: 10, 20, 17, 13, 15, 14).
- **The day's end spread:** a walk home from out of doors ends in **lingering** (glossary): at their own door, on a bench
  near home, or at their work by the water before they leave it; up to an hour and a quarter in the evening (a quarter
  hour at noon), spread evenly by the seed; half an hour at home between two outings is spent at the door. Never in rain
  or a storm's sign, never a child after dusk. **No game minute sees more than 15% of those out of doors go in** (counted
  against at least 40; `PeopleSettings.goInMostShare`, tested).
- **Workmates apart:** each workplace's people are put in an order by the seed each day and arrive and leave evenly
  spread over 6 game minutes either side of the hour (5 s of play); leaving work for home is at the work's end, where
  home can still be reached (before, everyone left early so as to be home on the hour exactly).
- **The bone city's evening at its great building is unchanged:** 5 there at 19:00 and 21:00, before and after (tested).

## Done when, by the numbers

`dotnet run --project core/Islands -c Release -- evening --out docs/design/studies/K36` (`evening-*.md`, the evening
strips `*-evening.png` at 16:00, 17:00, 18:00, 18:30, 19:00, 20:00, 21:00, 22:00) and `... -- crowd --out
docs/design/studies/K36` (`crowd-*.md`, the day strips `*-day.png` and noon pictures `*-noon.png`, as K33 to K35). Before
(the K35 tip with the same tools): `before/`. Seed 26's stilt city, Taho, is added for the inn: it has the largest inn
company of the 36 cities (below).

### Out of doors every ten minutes, 16:00 to 22:00

| | 16:00 to 17:50 | 18:00 | 18:10 | 18:20 | 18:30 | 18:40 | 18:50 | 19:00 | 19:30 | 20:00 | 20:30 | 21:00 | 21:30 | 22:00 |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Mawas before | 425 | 153 | 31 | 67 | 231 | 231 | 231 | 231 | 231 | 232 | 233 | 233 | 233 | 115 |
| Mawas after | 425 | 406 | 310 | 308 | 368 | 360 | 345 | 328 | 283 | 250 | 234 | 233 | 233 | 230 |
| Rik before | 304 | 114 | 18 | 29 | 99 | 99 | 99 | 99 | 99 | 98 | 98 | 51 | 0 | 0 |
| Rik after | 304 | 294 | 258 | 256 | 257 | 243 | 223 | 198 | 133 | 107 | 98 | 95 | 59 | 16 |
| Taho before | 192 | 103 | 26 | 34 | 49 | 45 | 44 | 37 | 32 | 35 | 24 | 0 | 0 | 0 |
| Taho after | 192 | 203 | 189 | 181 | 182 | 177 | 169 | 156 | 95 | 46 | 36 | 21 | 10 | 0 |

Every ten minutes in the files.

| | the largest fall in any ten minutes | the most going in within one game minute (of those out of doors, against at least 40) |
|---|---|---|
| Mawas before | 391, 425 at 17:59 to 34 | 292 of 425 (68.7%) at 18:01 |
| Mawas after | 99, 419 at 17:59 to 320 | 5 of 36 (12.5%) at 23:08 |
| Rik before | 281, 304 at 17:59 to 23 | 202 of 304 (66.4%) at 18:01 |
| Rik after | 38, 299 at 17:58 to 261 | 5 of 21 (12.5%) at 21:00 |
| Taho before | 179, 206 at 17:59 to 27 | 115 of 206 (55.8%) at 18:01 |
| Taho after | 34, 133 at 19:17 to 99 | 4 of 8 (10.0%) at 21:37 |

### At the inn at 19:00 and 21:00

| | its evening company | indoors | out of doors | at a table | standing with a cup |
|---|---|---|---|---|---|
| Mawas, 19:00 and 21:00, before and after | 0 | 0 | 0 | 0 | 0 |
| Rik 19:00 before | 1 | 1 | 0 | 0 | 0 |
| Rik 19:00 after | 1 | 0 | 1 | 0 | 1 |
| Rik 21:00 (its dusk ends at 21:00) | 0 | 0 | 0 | 0 | 0 |
| Taho 19:00 before | 6 | 6 | 0 | 0 | 0 |
| Taho 19:00 after | 5 | 2 | 3 | 2 | 1 |
| Taho 21:00 (its dusk ends at 20:30) | 0 | 0 | 0 | 0 | 0 |

Mawas spends its evening at its great building or by the fire in its street (the bone city's custom), so nobody goes
to its inn, before or after. **What we found:** every city's inn draws almost nobody. Its company is those whose home
lies within its evening walk (0.75 game hours, 80 m by the streets at K32's stroll); the plan lays the inn within 160 m
of the quay, and few homes lie that near. Over the 36 cities, the grown living within that walk of the inn: 0 to 22
(Rik 8 of 305, Mawas 3 of 409, Taho 15 of 187); its evening company, counted partway through this task, 0 to 7. The tables are laid and used; the
company is the question (below).

### Children on Mawas's six play greens (and Rik's five)

| | green 1 | 2 | 3 | 4 | 5 | 6 | on open plots | by the house |
|---|---|---|---|---|---|---|---|---|
| Mawas noon before | 0 | 0 | 1 | 0 | 0 | 0 | 19 | 14 |
| Mawas noon after | 1 | 2 | 2 | 1 | 0 | 1 | 17 | 10 |
| Mawas 15:30 before | 0 | 0 | 1 | 0 | 0 | 0 | 19 | 14 |
| Mawas 15:30 after | 1 | 2 | 2 | 1 | 0 | 1 | 17 | 10 |
| Rik 15:30 before | 0 | 0 | 0 | 0 | 0 | | 6 | 17 |
| Rik 15:30 after | 0 | 0 | 0 | 1 | 1 | | 6 | 15 |

(Rik's children are home for the noon break at 12:00.) Mawas's green 5 has no child: none lives within its walk. Mawas
has 45 children in 454 people; 8 who play live within 80 m of a green by the streets: 7 play on it, and the eighth's
day walks too far, so they play by the house (`evening-bone-seed13.md`, a line a green). A walk of 0.8 or 0.9 game hours puts nobody more on green 5, and
at 0.9 more children's days walk past the three game hours and they play by the house instead.

### Workmates leaving and arriving (workplaces of two or more)

| | leaving: all within one game minute | the most of one within a minute | the same moment as another | arriving: all within one game minute | the most within a minute | the same moment as another |
|---|---|---|---|---|---|---|
| Mawas before | 0 of 39 | 3 | 0 of 225 | 21 of 40 | 11 | 186 of 237 |
| Mawas after | 0 of 39 | 3 | 0 of 204 | 0 of 40 | 3 | 0 of 236 |
| Rik before | 0 of 47 | 3 | 0 of 182 | 38 of 49 | 8 | 186 of 203 |
| Rik after | 0 of 47 | 2 | 0 of 173 | 0 of 49 | 2 | 0 of 203 |

Before, they left at different moments (each left early by their own walk) but all reached home, and all reached work,
on the hour exactly. After: between one and the next of a workplace, leaving, the median 4.0 game minutes in Mawas (3.3 s
of play), 3.0 in Rik; arriving 1.5 and 2.0. (The long test counts workplaces of three or more: in Mawas 1 of 274 arrive
in the same moment as another, both late because their walk is longer than the time from waking to work.)

## The checks

- Quick, `CrowdTests`: `TheInnsEveningSpillsOutOfDoorsToItsTablesAndLampAndGoesInUnderRain`,
  `AChildPlaysOnAGreenWithinTheirWalkFirstAndAGreenHoldsItsShare`, `TheDaysEndSpreadsOverAnHourAndFewGoInWithinOneMinute`,
  `WorkmatesLeaveAndArriveALittleApart`; long, on Mawas and Rik:
  `InTheBoneAndChalkCitiesTheDayEndsSpreadWorkmatesGoApartAndChildrenPlayOnTheGreens` (no minute over 15% going in, no
  ten minutes losing over half of those out of doors, no workplace all within a minute, at most 4 of one within a minute,
  a green never over its share, children on Mawas's greens, its great building's evening 5 as before, the inn's tables
  and light). `CityPlanTests.StreetFurnitureStandsClear...`: the inn's tables, benches and light, clear.
- The crowd's own (K33): still nobody in the sea, a wall or a building, and nobody steps further than their pace, in
  Mawas and Rik (`crowd-*.md`).

## What the Unity half must draw

1. The plan's new furniture by kind: `inn table`, `inn bench` (two to a table, facing it), `inn lamp` or `inn fire`, each
   as its city's own piece (`CityFurniture.PieceOf`; the kits have none yet: the chalk city's would be oak trestles and
   its cresset, the bone city's a jawbone bench and its oil lamp).
2. The inn's light lit from dusk (a glow, or a fire's flicker).
3. A figure `Sitting` at an inn table's bench, facing the table; a figure `Standing` with `thing == "cup"` holding a cup.
4. Nothing new for lingering: a lingerer is `Standing` at their door or on the quay, `Sitting` on a bench (the old at
   their door).

## Questions for the owner

1. The inn draws almost nobody in every city: few homes lie within its 80 m evening walk. Let its company come from
   farther (an hour and a half's walk, about 160 m, gives Rik 11 and Taho 51), lay the inn among the houses rather than
   by the quay, or keep it so?
2. The greens: Mawas has 45 children, and a green within 80 m of only 8 of them. Lay the greens where the children live,
   let them walk farther (their day's walk limit then sends some to the street), or keep it?
3. "A little apart, seconds to a few minutes": taken as 6 game minutes either side of the hour (5 s of play), workmates a
   few game minutes apart. Right, or wider?
4. Lingering may run past bedtime by up to an hour and a quarter (Rik's people, who go to bed at 21:00, are in by about
   22:15). Right?
