# K37: people walk farther, and Tonos's wall is carried down to the water

The owner's answers to K35's and K36's questions (`docs/work/RULINGS.md`, 2026-11-28):

- Short crews at the works by the water (Mawas's slip 1 of 18, its try-works 7): "Let them walk farther".
- The inn's evening company (few homes within its 80 m walk): "People come from farther".
- Children and the play greens (8 of Mawas's 45 within a green's walk): "Children walk farther".
- The wall end above low terraces to a beach (Tonos): "Carry it down to the water".

Nothing is moved: no inn, green, home or works; the economy's towns are left as they are.

## What changed

**The walk to work at the big works by the water** (`Townsfolk.Spread`, `PeopleSettings.crewWalkMetres`): a big works
draws its crew from homes within **350 m by the streets** (150 m before; the street graph's weighted metres, majors 1
a metre, minors 1.3, lanes 1.8, so about 200 to 350 m walked). Why 350: tried on Mawas, Rik and Taho while building
(earlier forms of the draw, the day held to six game hours), 250 m filled about 240 of their 448 full crews, 350 m
about 330 and 500 m about 370. But at 500 m a crew's walk is over three game hours each way, and 63 of them still
worked at their door. 350 m is about the farthest a crew's six-hour day holds (7 at their door in the three now). Two
smaller changes go with it:

- The big works with the **fewest people of working age within the walk draw first** (the slips and the works by the
  water before the landings among the houses), each taking the nearest whose job fits its zone from any place of two
  or more, but never from another big works not over its crew (K35's rule). Before, the works were drawn in the plan's
  order, and a landing near the houses took the few people a slip could have had. (Letting a works take from big works
  not yet drawn filled 155 works, not 141, but emptied 19 landings near the houses where this empties 11; kept out.)
- **A day's walk:** a crew at a big works by the water may walk twice the day's three game hours (`farWalkShare` 2,
  `DayPlanner.MostWalkHours`, `WalksFar`). Without it, the new crews' days were made thriftily and they worked at
  their own doors (74 of 227 in three cities at 250 m).

**The evening walk to an inn** (`PeopleSettings.innWalkMostHours`): **1.5 game hours** (160 m by the streets), K36's own
figure; it was the dusk walk of 0.75 (80 m), which the great building keeps. One whose evening is at the inn may walk
six game hours in the day. The company **stays to the evening's end**, or until they must leave to be home within
`innLateHours` (1.25 game hours, the owner's "linger up to an hour and a quarter past bedtime") of bedtime. They do
not go at all if that leaves them less than a quarter hour at the inn (`DayPlanner.Schedule`). Before, a far comer
left as soon as they arrived, so as to be home by bedtime. Two in five of the company sit or stand out of doors as in
K36. The inn's tables hold what they hold: three tables, two benches each, three to a bench, eighteen seats. Seven in
ten of those out of doors sit while a seat is free; the rest stand with a cup by the light or are inside.
A linger after it ends by bedtime and `lingerMostHours`.

**A child's walk to a play green** (`greenWalkMostHours` **1.25 game hours**, 133 m by the streets; `greenMetres`
**200 m** straight): 0.75 and 150 m before. A child still goes to the green whose walk is shortest while it has room
(`Folk.PlayPlace`, unchanged), and a child on a green may walk six game hours in the day. A green holds one child
each 20 m² as in K36: Mawas's six 10, 20, 17, 13, 15, 14; Rik's five 35, 20, 39, 24, 27; Taho's three 9, 16, 11.

**Tonos's wall** (`CityWalls.ToTheShore`, `Down(..., terraces)`; below).

## The crews: the 36 cities

`dotnet run --project core/Islands -c Release -- crews` ([crews.md](crews.md); before, the base `276c89ae` with the same
tool: [before/crews.md](before/crews.md)). Each big works: its crew before → after, of its full crew (15 to 20 by the
seed). "At their door": a crew member whose fair first day was made thriftily, so they work at home. "Arriving late":
one who reaches work more than a quarter hour after the city's work begins (below).

| city | each big works: its crew before → after, of its full crew | crews before | after | full crews | big works full, before → after | at their door on a fair day, before → after | arriving late, before → after |
|---|---|---|---|---|---|---|---|
| 1 giant Per | the quay 1 → 17 of 17; floating pontoon 1 → 15 of 15 | 2 | 32 | 32 | 0 of 2 → 2 of 2 | 2 → 4 | 0 → 28 |
| 2 giant Lori | the quay 1 → 20 of 20; floating pontoon 1 → 17 of 17 | 2 | 37 | 37 | 0 of 2 → 2 of 2 | 2 → 0 | 0 → 37 |
| 3 giant Marith | the quay 6 → 17 of 17; the landing 18 → 18 of 18; the landing 7 → 20 of 20; floating pontoon 1 → 18 of 18 | 32 | 73 | 73 | 1 of 4 → 4 of 4 | 1 → 2 | 21 → 65 |
| 4 giant Sunosel | the quay 1 → 16 of 16; floating pontoon 1 → 18 of 18 | 2 | 34 | 34 | 0 of 2 → 2 of 2 | 0 → 1 | 2 → 33 |
| 1 cone Niras | the quay 1 → 11 of 17; black-sand slip 1 → 17 of 17; the fish landing 1 → 1 of 15 | 3 | 29 | 49 | 0 of 3 → 1 of 3 | 2 → 4 | 0 → 10 |
| 2 cone Kekil | the quay 1 → 19 of 19; the landing 3 → 18 of 19; black-sand slip 1 → 19 of 19; the fish landing 2 → 20 of 20 | 7 | 76 | 77 | 0 of 4 → 3 of 4 | 0 → 3 | 2 → 10 |
| 3 cone Petath | the quay 4 → 17 of 17; black-sand slip 2 → 18 of 18; the fish landing 1 → 15 of 15 | 7 | 50 | 50 | 0 of 3 → 3 of 3 | 3 → 4 | 1 → 17 |
| 4 cone Magoth | the quay 11 → 16 of 16; the landing 12 → 12 of 19; the landing 19 → 1 of 19; the landing 10 → 7 of 16; the landing 7 → 7 of 18; the landing 12 → 12 of 19; the landing 8 → 20 of 20; the landing 15 → 16 of 16; the landing 20 → 20 of 20; black-sand slip 1 → 1 of 20; the fish landing 1 → 15 of 20 | 116 | 127 | 203 | 2 of 11 → 4 of 11 | 2 → 0 | 6 → 10 |
| 1 chalk Rik | the quay 1 → 1 of 19; the landing 6 → 20 of 20; the landing 8 → 19 of 19; the landing 4 → 19 of 19; the landing 5 → 15 of 18; the landing 5 → 13 of 20; shipyard slip 1 → 3 of 18; the fish landing 1 → 1 of 19 | 31 | 91 | 152 | 0 of 8 → 3 of 8 | 1 → 0 | 1 → 55 |
| 2 chalk Wolo | the quay 1 → 19 of 19; shipyard slip 5 → 15 of 15; the fish landing 1 → 7 of 17 | 7 | 41 | 51 | 0 of 3 → 2 of 3 | 2 → 0 | 2 → 39 |
| 4 chalk Ran | the quay 1 → 6 of 16; the landing 1 → 1 of 20; the landing 3 → 13 of 18; the landing 4 → 14 of 18; the landing 5 → 5 of 20; the landing 13 → 15 of 17; the landing 11 → 18 of 18; the landing 5 → 16 of 16; the landing 11 → 20 of 20; shipyard slip 1 → 11 of 19; the fish landing 1 → 1 of 20 | 56 | 120 | 202 | 0 of 11 → 3 of 11 | 2 → 0 | 1 → 70 |
| 5 chalk Sagorith | the quay 2 → 3 of 18; the landing 3 → 3 of 19; the landing 6 → 6 of 16; the landing 6 → 13 of 17; the landing 7 → 17 of 20; the landing 3 → 7 of 20; the landing 3 → 12 of 17; the landing 3 → 6 of 16; shipyard slip 1 → 15 of 15; the fish landing 3 → 1 of 17 | 37 | 83 | 175 | 0 of 10 → 1 of 10 | 0 → 0 | 0 → 43 |
| 1 hulks Magoth | the quay 1 → 8 of 17; the landing 13 → 19 of 19; the landing 4 → 16 of 17; the landing 18 → 18 of 18; the landing 16 → 16 of 16; the landing 15 → 15 of 15; the landing 15 → 15 of 15; the landing 1 → 15 of 15; the landing 2 → 16 of 16; breaking yard 2 → 18 of 18; the fish landing 1 → 2 of 19 | 88 | 158 | 185 | 4 of 11 → 8 of 11 | 4 → 0 | 15 → 86 |
| 2 hulks Motar | the quay 1 → 5 of 19; the landing 3 → 12 of 20; the landing 11 → 15 of 15; the landing 15 → 15 of 15; the landing 14 → 20 of 20; the landing 17 → 18 of 18; the landing 17 → 17 of 17; the landing 8 → 19 of 20; the landing 15 → 16 of 16; breaking yard 6 → 19 of 19; the fish landing 6 → 15 of 15 | 113 | 171 | 194 | 2 of 11 → 8 of 11 | 2 → 0 | 4 → 65 |
| 5 hulks Topath | the quay 1 → 13 of 20; the landing 1 → 7 of 16; the landing 17 → 17 of 17; the landing 14 → 17 of 17; the landing 18 → 18 of 18; the landing 3 → 5 of 17; the landing 15 → 15 of 15; the landing 10 → 17 of 17; the landing 1 → 15 of 15; breaking yard 5 → 15 of 15; the fish landing 1 → 15 of 15 | 86 | 154 | 182 | 3 of 11 → 8 of 11 | 6 → 1 | 6 → 73 |
| 6 hulks Mahogo | the quay 1 → 1 of 20; the landing 1 → 20 of 20; the landing 1 → 15 of 15; the landing 1 → 1 of 20; the landing 16 → 16 of 16; the landing 19 → 19 of 19; the landing 1 → 1 of 17; the landing 1 → 1 of 16; the landing 1 → 1 of 18; breaking yard 5 → 19 of 19; the fish landing 5 → 17 of 17 | 52 | 111 | 197 | 2 of 11 → 6 of 11 | 9 → 2 | 2 → 68 |
| 1 cliff Fan | the quay 1 → 17 of 17; the landing 7 → 18 of 18; the landing 2 → 15 of 15; cave slip 1 → 17 of 17; the fish landing 1 → 15 of 15 | 12 | 82 | 82 | 0 of 5 → 5 of 5 | 3 → 6 | 6 → 74 |
| 2 cliff Nelor | the quay 1 → 19 of 19; the landing 2 → 17 of 20; the landing 1 → 2 of 16; the landing 3 → 4 of 19; the landing 5 → 17 of 17; the landing 2 → 9 of 20; the landing 1 → 15 of 16; the landing 3 → 8 of 15; cave slip 9 → 15 of 18; the fish landing 1 → 15 of 15 | 28 | 121 | 175 | 0 of 10 → 3 of 10 | 6 → 0 | 12 → 112 |
| 4 cliff Nir | the quay 7 → 1 of 20; the landing 1 → 8 of 20; the landing 5 → 3 of 18; the landing 6 → 18 of 18; the landing 15 → 15 of 18; the landing 13 → 15 of 15; the landing 1 → 16 of 16; the landing 11 → 15 of 17; the landing 1 → 17 of 17; the fish landing 1 → 2 of 17 | 61 | 110 | 176 | 0 of 10 → 4 of 10 | 1 → 0 | 20 → 71 |
| 8 cliff Sun | the quay 3 → 16 of 16; the landing 12 → 11 of 17; the landing 5 → 14 of 19; cave slip 1 → 17 of 17; the fish landing 1 → 20 of 20 | 22 | 78 | 89 | 0 of 5 → 3 of 5 | 2 → 15 | 12 → 56 |
| 3 grid Niri | the quay 1 → 8 of 18; the landing 6 → 2 of 17; the landing 2 → 7 of 15; the landing 3 → 13 of 20; the landing 1 → 1 of 15; the landing 7 → 17 of 17; the landing 1 → 1 of 16; the landing 1 → 17 of 18; the landing 3 → 15 of 15; mending slip 1 → 10 of 20; the salting house 7 → 10 of 19; the fish landing 2 → 4 of 18 | 35 | 105 | 208 | 0 of 12 → 2 of 12 | 6 → 3 | 14 → 86 |
| 8 grid Magoth | the quay 1 → 15 of 18; the landing 12 → 9 of 17; the landing 1 → 6 of 20; the landing 1 → 4 of 15; the landing 1 → 18 of 19; the landing 1 → 1 of 18; the landing 1 → 11 of 17; the landing 10 → 15 of 18; mending slip 1 → 6 of 16; the fish landing 1 → 3 of 20; the salting house 1 → 1 of 20 | 31 | 89 | 198 | 0 of 11 → 0 of 11 | 4 → 1 | 12 → 69 |
| 9 grid Nineduk | the quay 1 → 17 of 19; the landing 3 → 15 of 16; mending slip 4 → 19 of 19; the fish landing 1 → 17 of 17; the salting house 2 → 1 of 19 | 11 | 69 | 90 | 0 of 5 → 2 of 5 | 3 → 4 | 7 → 57 |
| 10 grid Topath | the quay 1 → 4 of 16; the landing 1 → 11 of 19; mending slip 4 → 15 of 19; the fish landing 7 → 20 of 20 | 13 | 50 | 74 | 0 of 4 → 1 of 4 | 3 → 6 | 6 → 40 |
| 3 bone Perinen | the quay 1 → 15 of 15; the landing 16 → 16 of 16; the landing 1 → 17 of 17; the landing 15 → 15 of 15; the landing 20 → 20 of 20; the landing 15 → 15 of 15; spine slip 1 → 17 of 17; the try-works 15 → 15 of 15; the kelp drying racks 9 → 15 of 20; the fish landing 1 → 18 of 18 | 94 | 163 | 168 | 5 of 10 → 9 of 10 | 23 → 4 | 6 → 101 |
| 9 bone Woval | the quay 2 → 16 of 16; the landing 4 → 17 of 17; the landing 9 → 16 of 16; the landing 4 → 16 of 16; the landing 15 → 17 of 17; the landing 7 → 13 of 20; the landing 7 → 19 of 19; spine slip 6 → 15 of 15; the try-works 2 → 17 of 17; the kelp drying racks 3 → 6 of 15; the fish landing 1 → 8 of 18 | 60 | 160 | 186 | 0 of 11 → 8 of 11 | 0 → 2 | 1 → 98 |
| 13 bone Mawas | the quay 11 → 10 of 16; the landing 15 → 20 of 20; the landing 5 → 16 of 16; the landing 19 → 19 of 19; spine slip 1 → 3 of 18; the fish landing 1 → 13 of 18; the try-works 7 → 16 of 18; the kelp drying racks 1 → 6 of 18 | 60 | 103 | 143 | 1 of 8 → 3 of 8 | 5 → 5 | 8 → 70 |
| 15 bone Nelo | the quay 1 → 7 of 15; the landing 5 → 15 of 15; the landing 7 → 20 of 20; the landing 1 → 16 of 19; the landing 10 → 19 of 19; the landing 3 → 16 of 20; spine slip 6 → 15 of 15; the try-works 1 → 1 of 18; the kelp drying racks 1 → 11 of 17; the fish landing 1 → 1 of 16 | 36 | 121 | 174 | 0 of 10 → 4 of 10 | 2 → 6 | 1 → 78 |
| 3 caps Kath | the quay 1 → 4 of 16; the landing 1 → 15 of 15; the landing 11 → 17 of 17; the landing 1 → 14 of 17; root slip 1 → 11 of 20; the fish landing 1 → 8 of 20 | 16 | 69 | 105 | 0 of 6 → 2 of 6 | 2 → 7 | 1 → 45 |
| 4 caps Vidukin | the quay 4 → 4 of 15; the landing 7 → 20 of 20; the landing 20 → 20 of 20; the landing 13 → 20 of 20; the landing 18 → 18 of 18; the landing 15 → 15 of 15; root slip 1 → 5 of 17; the fish landing 3 → 4 of 18 | 81 | 106 | 143 | 3 of 8 → 5 of 8 | 0 → 0 | 3 → 34 |
| 6 caps Lolo | the quay 6 → 15 of 15; the landing 15 → 17 of 17; root slip 7 → 20 of 20; the fish landing 3 → 15 of 15 | 31 | 67 | 67 | 0 of 4 → 4 of 4 | 4 → 9 | 1 → 29 |
| 7 caps Kath | the quay 5 → 15 of 15; the landing 11 → 20 of 20; root slip 3 → 19 of 19; the fish landing 1 → 20 of 20 | 20 | 74 | 74 | 0 of 4 → 4 of 4 | 2 → 0 | 2 → 54 |
| 5 stilt Kes | the quay 14 → 15 of 15; the landing 19 → 19 of 19; the landing 6 → 18 of 18; canoe yards 1 → 19 of 19; the fish landing 1 → 19 of 19 | 41 | 90 | 90 | 1 of 5 → 5 of 5 | 3 → 0 | 0 → 5 |
| 7 stilt Sagok | the quay 2 → 18 of 18; the landing 16 → 16 of 16; the landing 17 → 17 of 17; the landing 17 → 17 of 17; the landing 19 → 19 of 19; canoe yards 7 → 17 of 17; the fish landing 1 → 17 of 17 | 79 | 121 | 121 | 4 of 7 → 7 of 7 | 1 → 1 | 0 → 8 |
| 26 stilt Taho | the quay 10 → 9 of 15; the landing 4 → 20 of 20; the landing 15 → 16 of 16; the landing 3 → 16 of 16; the landing 17 → 18 of 18; the landing 1 → 2 of 18; the landing 2 → 17 of 17; canoe yards 5 → 17 of 17; the fish landing 1 → 16 of 16 | 58 | 131 | 153 | 0 of 9 → 7 of 9 | 5 → 2 | 0 → 21 |
| 46 stilt Niras | the quay 16 → 16 of 16; canoe yards 17 → 17 of 17; the fish landing 15 → 15 of 15 | 48 | 48 | 48 | 3 of 3 → 3 of 3 | 19 → 0 | 0 → 1 |
| all 36 | | 1478 | 3344 | 4457 | 31 of 254 → 141 of 254 | 132 → 92 | 175 → 1818 |

**The crews:** 1,478 of 4,457 to 3,344 (33% to 75%); big works full 31 of 254 to 141. Mawas's (seed 13): 60 to 103 of
143 (the fish landing 1 to 13, the try-works 7 to 16, the kelp drying racks 1 to 6); its spine slip only 1 to 3 of 18:
19 people of working age live within 350 m of it, and most of them work at the landings beside them. Rik's 31 to 91 of
152 (its quay, slip and fish landing stay at 1, 3 and 1: one, four and one live within 150 m, 12, 14 and 10 within 350
m). Taho's 58 to 131 of 153.

**What moved besides:** where the people come from. Working at home, the 36 cities: 1,002 of 9,054 to 506 (11% to 6%;
`households` before and after: [before/households.md](before/households.md), [households.md](households.md)); Mawas 81
to 54. Every workplace still has someone, and no other workplace holds more than eight. Eleven big works hold fewer than
before: they lose people when the chain that seats those left at home moves a sitter on to a works within the longer
walk. Most are a few people; the cone's Magoth (seed 4) loses most: two landings 19 and 10 to 1 and 7, while its fish
landing goes 1 to 15.

**The streets, morning and evening.** Work is reached by the stroll (107 m a game hour); a crew member may now live up
to about 3 game hours' walk from the water. Nobody leaves before their city's waking, so the walk eats into the morning:
1,818 of the 3,344 crew arrive more than a quarter hour after work begins (175 of 1,478 before). In the morning the
streets toward the water are full of walkers, carrying their trade's thing. At 06:00, Rik's (wake 05:30, work 06:30)
carrying go from 140 to 172 and Taho's (wake 05:00, work 07:30) from 8 to 66. At 09:00, Mawas's (wake 08:00, work
09:00) go from 167 to 204, and those at work from 111 to 102 (`crowd-*.md`, by pose at each hour). At noon more stand at
the water (Mawas 49 to 81 at the big works, Rik 22 to 74, Taho 41 to 104). **At the day's end** the crews leave work at
its end and walk home longer, so the lanes empty more slowly still: K36's spread holds. The most going in within one game
minute stays 12.5% in all three (5 of 38 in Mawas at 23:08, 5 of 22 in Rik at 21:00, 5 of 15 in Taho at 21:37: under
15%, `CrowdTests`, long, passes). The largest fall in ten minutes is Mawas 99 → 106 (of 406), Rik 36 → 35, Taho 34 → 21.
Out of doors every ten minutes from 16:00 to 22:00 is in `evening-*.md` (before: `before/evening-*.md`).

## The inn's company, and the children on the greens

`dotnet run --project core/Islands -c Release -- evening --out docs/design/studies/K37` (`evening-*.md`, the evening
strips `*-evening.png`) and `... -- crowd 13:bone 1:chalk 26:stilt --out docs/design/studies/K37` (`crowd-*.md`, the day
strips `*-day.png` and noon pictures `*-noon.png`, as K33 to K36); before: `before/`, the same tools on the base.

### At the inn

| | 19:00 company | indoors | out of doors | at a table | standing with a cup | 20:00 company | 21:00 company |
|---|---|---|---|---|---|---|---|
| Mawas before | 0 | 0 | 0 | 0 | 0 | - | 0 |
| Mawas after | 0 | 0 | 0 | 0 | 0 | 0 | 0 |
| Rik before | 1 | 0 | 1 | 0 | 1 | - | 0 |
| Rik after | 1 | 0 | 1 | 0 | 1 | 1 | 1 |
| Taho before | 5 | 2 | 3 | 2 | 1 | - | 0 |
| Taho after | 8 | 4 | 4 | 2 | 2 | 10 (5 in, 5 out: 3 at a table, 2 with a cup) | 0 |

(Before, the tool counted 19:00 and 21:00 only. Taho's evening ends at 20:30 and Rik's at 21:00, so at 21:00 Taho's
company has gone home and Rik's last is leaving.)

- **Mawas:** the bone city's evening is at its great building (five there at 19:00 and 21:00, before and after,
  tested); nobody's evening is at its inn.
- **Taho:** 51 grown live within the inn's 1.5-hour walk. 16 of them go out of an evening by the stilt city's share
  (one in five); 10 come, and 6 have a day already too long (crews at the water). Its company was 5 at 19:00 and gone
  by 20:00; now 8 at 19:00 and 10 at 20:00, and they stay to the evening's end.
- **Rik:** 11 grown live within the walk; 3 of them go out of an evening by the chalk city's share (0.35); 1 comes. Of
  the other 2, Raloth (a gatherer, 1.03 game hours from the inn by `DayPlanner.WalkHours`) finds the inn's own spot
  4.9 hours away when the day plans the walk. The inn's stay is a point a few metres from its door, and the street
  graph joins that point to a far node (about 1 in 100 walks to a place in these three cities is so stretched). So the
  inn cannot be reached and home again within bedtime and an hour and a quarter. Rik's evening is also short (18:30 to
  21:00, bed at 21:00). Rik's inn will
  only have company if it stands among the houses, its people go out more, or the routing quirk is mended (question 2).

### Children on the greens at noon and 15:30

| | green 1 | 2 | 3 | 4 | 5 | 6 | on open plots | by the house |
|---|---|---|---|---|---|---|---|---|
| Mawas noon before | 1 | 2 | 2 | 1 | 0 | 1 | 17 | 10 |
| Mawas noon after | 2 | 4 | 3 | 1 | 2 | 3 | 7 | 4 |
| Mawas 15:30 before | 1 | 2 | 2 | 1 | 0 | 1 | 17 | 10 |
| Mawas 15:30 after | 3 | 8 | 3 | 1 | 4 | 4 | 7 | 4 |
| Rik 15:30 before | 0 | 0 | 0 | 1 | 1 | | 6 | 15 |
| Rik 15:30 after | 2 | 0 | 0 | 2 | 1 | | 6 | 12 |

Rik's children are home for the noon break at 12:00. Taho's sleep through the stilt city's noon rest (12:00 to 15:00)
and play from 16:00, so none are at play at noon or 15:30, before or after. Taho's children given a green: 2 before
(green 1), 8 after (5, 1, 2); 3 of green 1's play by the house, their day too long.

How many each green holds, one child each 20 m² as before: Mawas's six 10, 20, 17, 13, 15, 14; Rik's five 35, 20, 39,
24, 27; Taho's three 9, 16, 11. None is full. Mawas, children within a green's walk (1.25 game hours, 133 m): 5, 12, 5,
5, 5, 6 (2, 2, 3, 2, 0, 1 before). Of those who play, 23 are given a green (8 before). Green 5, which had nobody, now has 4. Its 45 children: 23 on greens at
15:30, 7 on open plots, 4 by the house (7, 17, 10 before).

## Tonos's wall (chalk, seed 6)

`dotnet run --project core/Islands -c Release -- walls [--png <folder> <tag>]` (the 24 cities of C52's study; the
table after: [walls.md](walls.md), before: [before/walls.md](before/walls.md)).

`CityWalls.ToTheShore`: when C55's straight ways to the water all stop and the end has no outlying plot near (C58's
case) and no run to join, the same bearings are tried again **down the terraces** (`Down(..., terraces)`). A cliff
whose foot is land may be crossed when its foot is lower than the ground before it and the cliff is 8 m (`RockMost`) or
less. The last stretch to the water is C55's, and so are the stops: the built ground, the waterfront and its 15 m, a
stream, a lake, another run. The tower stands at the water as C55's (`CityWallTower.terraces`, the cliffs stepped
down). A rising cliff (Perinen's, Zehor's, Ken's, Rik's ends below their cliff tops) is not a terrace.

Tonos's north-east end, 10.5 m up, now runs **27 m south-east down 2 terraces** to a coastal tower 0.5 m from the
water on low ground, clear of the waterfront that runs along that beach from just south-west. Its pier there goes (a
tower in its place).

| column | before | after |
|---|---|---|
| wall m | 1460 | 1487 |
| runs, gates (on the land side), gates' widths | 1, 4 (4), as before | the same |
| homes outside (plots, greens) | 13 (15, 1) | the same |
| piers | 9 | 8 |
| towers | 1 | 2 |
| each tower: m from the water, carried m, its ground | 0.5, 53, low | 0.5, 27, low, down 2 terraces; 0.5, 53, low |
| towers on a cliff top, turrets, carried past outlying houses, taken back in | -, 0, 0, 0 | the same |
| ends inland, why | 1: a cliff | 0 |
| along the waterfront, the landward part within 10 m of the water, plots crossed, within its room, crossings not at a gate, plots outside not outlying | 0, (0, 0), 0, 0, 0, 0 | the same |

**The other 23 cities' walls are unchanged, column by column** (the two tables compared by a script: every cell but the
plan's milliseconds the same). Now 19 of the 20 walled cities have a tower at both flanks; Wolo keeps one (its west end
at the waterfront, the owner: "leave it at the waterfront").

Pictures, from above as C58's and C60's (a coastal tower a black dot in a double magenta ring, an end with no tower at
the water a cyan ring): [before](chalk-seed6-before.png), [after](chalk-seed6-after.png). In the north-east the cyan ring
at the wall's end becomes a bank and ditch carried down to the beach and a tower.

## The checks

- `CityWallTests` (islandmaker, 21 with the long ones, 11.6 minutes): new
  `AnEndAboveLowTerracesToABeachStepsDownThemToACoastalTowerAtTheWater` (Tonos: no end inland, two towers, one down
  terraces under 3 m from the water and dry, the carried way off the waterfront and the water, each cliff on it going
  down and 8 m or less, at least one) replaces C60's `AnEndBelowACliffWhoseTopFallsToALowShoreHasNoCliffTopTower`;
  new `OnlyAnEndWithNoOtherWayStepsDownTerraces` (no other studied city's tower is down terraces).
- `PeopleCityTests` (long, seed 1's five cities; with `CrowdTests`, `TalkCityTests`, `PeopleTests` and `TalkTests`, 53 of 53
  with the long ones): new
  `TheBigWorksByTheWaterDrawTheirCrewsFromFartherAndTheCrewsDaysFitTheWalk` (crews 136 → 392 of 500 in seed 1's five;
  each crew member walks farther by `WalksFar`, within six game hours; 293 live beyond 150 m and work there on a fair
  day, 14 at their door; at their door at most a tenth). `NobodyWalksMoreThanAboutThreeHoursADay` now holds each to
  `DayPlanner.MostWalkHours` (three, or six for those who walk farther), and its share at their door (0 to 5%) still
  under a tenth; `EveryWorkplaceFitsItsTradesZone` caught a weaver drawn to the cone city's fish landing by the
  "works" in its trade, so a crew's job must fit the works' zone.
- `CrowdTests` (quick): new `TheInnDrawsItsEveningFromFartherAndItsCompanyStaysToTheEveningsEnd` (the hand-laid town
  with its inn moved to its west end: 1 at 19:30 with the old walk, 5 with 1.5 hours, 6 living beyond the old walk;
  each stays to the evening's end or until they must leave to be home within an hour and a quarter of bed) and
  `AChildWalksFartherToAGreenAndStillTakesTheNearerOne` (two greens west of the houses: none on a green with the old
  walk, 2 with 1.25; each within the walk, none walking past a nearer green with room, a green never over its
  share). `PeopleTests.TheyStrollAtTwoThirdsOfThePlayersPace` holds each day to `MostWalkHours`.
- K36's own: `TheDaysEndSpreadsOverAnHourAndFewGoInWithinOneMinute`,
  `InTheBoneAndChalkCitiesTheDayEndsSpreadWorkmatesGoApartAndChildrenPlayOnTheGreens` (long: no minute over 15% going
  in), the inn's tables, the bone city's great building, workmates apart; and the crowd's own: nobody in the sea, a wall
  or a building, nobody stepping past their pace (Mawas, Rik and Taho all 0, `crowd-*.md`).

## What the Unity half must draw

1. **Nothing new for people:** crews, inn-goers and children walk farther along the streets as the crowd already gives
   them (`CityCrowd`); no new pose or thing.
2. **Tonos's carried wall:** the chalk bank and ditch along its run's carried `line` (`Shoreward()`, `foot` the ground's
   height at each point) down two low cliffs, each under 8 m, to the beach. The bank must follow the steps: a bank
   stepping down a terrace's face, or ramped across it, as the chalk guide likes. Its coastal tower at the water is
   drawn as any (`plan.wall.towers`, the chalk tower of C55); `terraces` says it came down terraces.
3. **Pictures for the owner:** Tonos's north-east flank from the beach (the bank stepping down, the tower at the
   water); Mawas's lanes toward the water at 09:00; Taho's inn at 20:00 (`evening-film.mjs --city stilt:26 --at inn`).

## Questions for the owner

1. **Late to the works by the water:** nobody leaves home before their city's waking hour, so most of the new crews
   (1,818 of 3,344) arrive after work begins, some by two game hours. Mawas's crews walk to the water from 08:00 into
   its working morning. Let a crew rise early by its walk (up before the city, leaving in the dark), or keep it (late
   crews, a busy walk to work)?
2. **Rik's inn still has one guest of an evening:** its people go out little (the chalk city's 35%), its evening is
   short (bed at 21:00), few live near, and one of them finds the inn's point far off by the streets. Mend the inn's
   stay point to its own street (a small fix to how a place's spot meets the street, affecting about 1 walk in 100), lay
   chalk inns among the houses, or keep it?
3. **Slips stay short:** Mawas's spine slip 3 of 18 and Rik's shipyard slip 3 of 18, the quays of Rik and the cone
   city's Niras: hardly anyone lives within 350 m who is not already at a works. Lay houses by the slips, smaller slip
   crews, or keep it?
4. **A works by the houses can lose its crew** when the seating chain moves people to a works within the longer walk
   (the cone's Magoth: two landings 19 and 10 to 1 and 7, its fish landing 1 to 15). Right, or should a works that
   was full stay full?

## Run on this branch (cloud, .NET 8, no Unity)

`CityWallTests` 21 of 21 with the long ones (11.6 minutes); `PeopleCityTests`, `CrowdTests`, `TalkCityTests`,
`PeopleTests`, `TalkTests` 53 of 53 with the long ones; the island maker's other tests with the long ones (the plan's
`CityPlanTests`, `CityOpenTests`, `CityShoreTests`, `CityMajorsTests`, `CityYardTests`, `CityThemesTests`,
`CityHouseFormsTests`, `CityBuildingsTests` and the rest) 176 of 176 (61 minutes); the goals module's long ones (the
economy's kept numbers) 3 of 3, its quick 63 of 63. The goals module is not changed (the talk uses it, not it the talk),
so no kept number moved. `node tools/check/picked.mjs 276c89ae --run`: 18 projects of 21, 1,031 tests, and the tools'
tests 269 pass, 0 fail, 20 skipped; `node tools/work/lint.mjs`: no errors.
