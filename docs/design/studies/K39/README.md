# K39: people on time, the works filled evenly, shipwrights by the slips, the inn's company late

The owner's four answers after K37 (`docs/work/RULINGS.md` on `u1-sailing-test`, 2026-11-28): "Far walkers rise
earlier"; "Fill every works evenly"; "Shipwrights' houses by the slips"; the inn: "Fix it, and later bedtimes for
inn-goers". Built on `integrate/core-waiting-2026-11-29` with `task/K37-walk-farther` and
`task/C67-bone-city-near-the-start` merged in (C67 made seed 1's Rik a bone city, so Rik's evening is at its great
building now, not its inn; chalk's worked example is seed 6's Tonos). The core and the tools only; .NET 8, no Unity.

Every table is from `dotnet run --project core/Islands -c Release -- crews <the 37>` and `-- inns` (the 36 cities of
K37 and Rik), before on the merged base `573442d9` ([before/crews.md](before/crews.md), [before/inns.md](before/inns.md))
and after on this branch ([crews.md](crews.md), [inns.md](inns.md)). Day 0 for the crews (as K37), day 3 for the inns
(CrowdTool's day); a fair sky.

## In short

- **Late to work** (arriving more than a quarter hour after the city's work begins): of all who work away from home
  **2,740 → 17** in the 37 cities; of the crews at the big works by the water **1,884 of 3,237 → 9 of 3,414**. The 17
  are all people whose day has the market in it (the household's shopping, or a good their trade lacks, at the start
  of work).
- **Each works' share of its crew:** the middle city's lowest share **25% → 71%**; cities whose emptiest big works
  holds under a quarter of its crew **17 → 5**. Crews **3,429 → 3,607** of 4,641. Big works full **144 → 95** of 264:
  the crews are spread, so fewer are full and fewer are near empty. The cone's Magoth (K37's 19 to 1): its lowest
  share 5% → 44%.
- **The yards' crews: 511 → 598** of their full crews; **Mawas's spine slip 3 → 16 of 18** (16 of them living by it),
  Rik's 1 → 13 of 18 (7), Tonos's 1 → 13 of 20 (13).
- **The inn's company** in the 33 cities whose evening is at the inn: at 19:00 **36 → 63**, at 21:00 **21 → 126**, at
  22:30 **21 → 80**. The bone cities (Mawas, Rik and the other three) keep their evening at the great building, as
  their custom says: nobody goes to their inns, before or after (question 1).

## 1. Far walkers rise earlier

`DayPlanner.RiseForWork` (after the day's customs are laid): before each stay at work, or at the market or the well
on the way, that follows sleep or home, the hours of sleep from when its walk must leave (the walk by the streets as
the day will walk it, less `apartHours`) become hours at home. So the morning streets fill by degrees: the farthest
leave first, some three hours before work (624 of 1,288 in seed 1's five cities rise before their city wakes).

What it keeps:
- **Sleep.** The night keeps `leastSleepHours` (5): from the evening's bedtime and its `lateBedHours`
  (`innLateHours` for one at the inn), counting a noon sleep where the city sleeps at noon. One who cannot rise so
  early goes to bed early enough the night before (`EarlyToBed`, over their evening out; the caps' and the white
  grid's far walkers, whose cities sleep late and work early), and nobody lingers into the sleep they need
  (`SleepToSpare`; the white grid's lingering after the fire ate it).
- **What the city has them do before work** in that time is left out: the cone's climb to the fire at dawn, for those
  who live too far to climb and work.

Late arrivals by city, before → after (all who work away from home, then the crews), with the shares and walks
of section 2 and the yards of section 3:

| city | late of all away, before → after | late of the crews, before → after | lowest share | middle share | big works full | longest walk m | middle walk m | the yard's crew | of it living by the yard |
|---|---|---|---|---|---|---|---|---|---|
| 1 giant Per | 125 of 318 → 4 of 300 | 28 of 28 → 0 of 24 | 100% → 100% | 100% → 100% | 2 of 2 → 2 of 2 | 327 → 337 | 288 → 288 | 15 of 15 → 15 of 15 | 0 → 12 |
| 2 giant Lori | 160 of 353 → 0 of 342 | 37 of 37 → 0 of 37 | 100% → 100% | 100% → 100% | 2 of 2 → 2 of 2 | 349 → 346 | 303 → 256 | 17 of 17 → 17 of 17 | 0 → 17 |
| 3 giant Marith | 164 of 365 → 0 of 355 | 65 of 71 → 0 of 69 | 100% → 100% | 100% → 100% | 4 of 4 → 4 of 4 | 339 → 338 | 249 → 193 | 18 of 18 → 18 of 18 | 0 → 15 |
| 4 giant Sunosel | 100 of 246 → 1 of 240 | 33 of 33 → 0 of 34 | 100% → 100% | 100% → 100% | 2 of 2 → 2 of 2 | 317 → 282 | 218 → 218 | 18 of 18 → 18 of 18 | 0 → 13 |
| 1 cone Niras | 18 of 217 → 0 of 224 | 10 of 25 → 0 of 30 | 7% → 71% | 65% → 73% | 1 of 3 → 0 of 3 | 349 → 349 | 301 → 285 | 17 of 17 → 12 of 17 | 0 → 12 |
| 2 cone Kekil | 20 of 243 → 0 of 237 | 10 of 73 → 0 of 70 | 95% → 100% | 100% → 100% | 3 of 4 → 4 of 4 | 308 → 315 | 246 → 227 | 19 of 19 → 19 of 19 | 0 → 14 |
| 3 cone Petath | 23 of 202 → 0 of 200 | 17 of 46 → 0 of 50 | 100% → 100% | 100% → 100% | 3 of 3 → 3 of 3 | 319 → 335 | 234 → 247 | 18 of 18 → 18 of 18 | 0 → 12 |
| 4 cone Magoth | 11 of 155 → 0 of 149 | 10 of 127 → 0 of 124 | 5% → 44% | 63% → 56% | 4 of 11 → 1 of 11 | 324 → 334 | 121 → 139 | 1 of 20 → 20 of 20 | 0 → 20 |
| 6 chalk Tonos | 52 of 193 → 0 of 190 | 37 of 52 → 0 of 60 | 5% → 24% | 22% → 35% | 0 of 8 → 0 of 8 | 350 → 350 | 316 → 308 | 1 of 20 → 13 of 20 | 0 → 13 |
| 2 chalk Wolo | 43 of 163 → 0 of 164 | 39 of 41 → 0 of 37 | 41% → 59% | 100% → 63% | 2 of 3 → 1 of 3 | 350 → 350 | 294 → 286 | 15 of 15 → 15 of 15 | 0 → 15 |
| 4 chalk Ran | 74 of 175 → 0 of 176 | 70 of 120 → 0 of 131 | 5% → 40% | 72% → 50% | 3 of 11 → 1 of 11 | 348 → 348 | 222 → 254 | 11 of 19 → 16 of 19 | 0 → 16 |
| 5 chalk Sagorith | 46 of 183 → 0 of 183 | 43 of 83 → 0 of 84 | 6% → 33% | 38% → 44% | 1 of 10 → 0 of 10 | 349 → 349 | 233 → 223 | 15 of 15 → 14 of 15 | 0 → 14 |
| 1 hulks Magoth | 90 of 231 → 3 of 229 | 86 of 154 → 3 of 166 | 11% → 88% | 100% → 94% | 8 of 11 → 5 of 11 | 342 → 344 | 186 → 224 | 18 of 18 → 18 of 18 | 0 → 14 |
| 2 hulks Motar | 69 of 256 → 4 of 256 | 65 of 162 → 4 of 177 | 26% → 89% | 100% → 100% | 8 of 11 → 6 of 11 | 349 → 443 | 139 → 178 | 19 of 19 → 19 of 19 | 0 → 13 |
| 5 hulks Topath | 78 of 221 → 0 of 225 | 73 of 143 → 0 of 156 | 29% → 38% | 100% → 100% | 8 of 11 → 7 of 11 | 343 → 526 | 157 → 208 | 15 of 15 → 15 of 15 | 0 → 12 |
| 6 hulks Mahogo | 70 of 150 → 2 of 149 | 68 of 104 → 2 of 111 | 5% → 5% | 100% → 88% | 6 of 11 → 3 of 11 | 428 → 368 | 331 → 331 | 19 of 19 → 19 of 19 | 0 → 19 |
| 1 cliff Fan | 99 of 274 → 0 of 265 | 74 of 76 → 0 of 78 | 100% → 100% | 100% → 100% | 5 of 5 → 5 of 5 | 345 → 344 | 281 → 259 | 17 of 17 → 17 of 17 | 0 → 8 |
| 2 cliff Nelor | 126 of 199 → 0 of 199 | 112 of 121 → 0 of 123 | 13% → 63% | 83% → 69% | 3 of 10 → 0 of 10 | 350 → 349 | 307 → 296 | 15 of 18 → 14 of 18 | 0 → 7 |
| 4 cliff Nir | 90 of 176 → 0 of 176 | 71 of 110 → 0 of 117 | 5% → 61% | 83% → 65% | 4 of 10 → 0 of 10 | 347 → 350 | 206 → 172 | - → - | - → - |
| 8 cliff Sun | 91 of 174 → 0 of 176 | 56 of 63 → 0 of 66 | 65% → 71% | 100% → 100% | 3 of 5 → 3 of 5 | 337 → 337 | 290 → 290 | 17 of 17 → 17 of 17 | 0 → 5 |
| 3 grid Niri | 117 of 151 → 1 of 151 | 86 of 95 → 0 of 100 | 6% → 19% | 47% → 50% | 2 of 12 → 2 of 12 | 348 → 352 | 275 → 291 | 10 of 20 → 20 of 20 | 0 → 20 |
| 8 grid Magoth | 83 of 146 → 0 of 148 | 69 of 82 → 0 of 89 | 5% → 10% | 38% → 53% | 0 of 11 → 1 of 11 | 343 → 368 | 278 → 239 | 6 of 16 → 16 of 16 | 0 → 16 |
| 9 grid Nineduk | 122 of 190 → 1 of 193 | 57 of 57 → 0 of 61 | 5% → 71% | 94% → 75% | 2 of 5 → 0 of 5 | 343 → 350 | 296 → 292 | 19 of 19 → 18 of 19 | 0 → 13 |
| 10 grid Topath | 100 of 149 → 1 of 156 | 40 of 40 → 0 of 53 | 25% → 6% | 58% → 79% | 1 of 4 → 2 of 4 | 341 → 334 | 232 → 232 | 15 of 19 → 19 of 19 | 0 → 19 |
| 3 bone Perinen | 103 of 300 → 0 of 303 | 96 of 149 → 0 of 154 | 60% → 90% | 100% → 100% | 9 of 10 → 8 of 10 | 350 → 349 | 253 → 258 | 17 of 17 → 17 of 17 | 0 → 8 |
| 9 bone Woval | 100 of 239 → 0 of 237 | 98 of 150 → 0 of 160 | 40% → 85% | 100% → 93% | 8 of 11 → 1 of 11 | 349 → 349 | 229 → 240 | 15 of 15 → 14 of 15 | 0 → 14 |
| 13 bone Mawas | 82 of 319 → 0 of 324 | 70 of 94 → 0 of 111 | 17% → 28% | 72% → 81% | 3 of 8 → 3 of 8 | 347 → 350 | 253 → 264 | 3 of 18 → 16 of 18 | 0 → 16 |
| 15 bone Nelo | 75 of 164 → 0 of 162 | 71 of 105 → 0 of 108 | 6% → 55% | 65% → 65% | 5 of 10 → 1 of 10 | 348 → 349 | 235 → 240 | 15 of 15 → 15 of 15 | 0 → 15 |
| 1 bone Rik | 97 of 266 → 0 of 259 | 96 of 115 → 0 of 116 | 6% → 68% | 74% → 70% | 5 of 10 → 0 of 10 | 350 → 349 | 306 → 274 | 1 of 18 → 13 of 18 | 0 → 7 |
| 3 caps Kath | 48 of 184 → 0 of 176 | 45 of 62 → 0 of 66 | 25% → 69% | 55% → 70% | 2 of 6 → 1 of 6 | 349 → 350 | 299 → 299 | 11 of 20 → 14 of 20 | 0 → 11 |
| 4 caps Vidukin | 37 of 208 → 0 of 212 | 34 of 106 → 0 of 128 | 22% → 80% | 100% → 90% | 5 of 8 → 2 of 8 | 348 → 348 | 102 → 208 | 5 of 17 → 14 of 17 | 0 → 10 |
| 6 caps Lolo | 35 of 290 → 0 of 294 | 29 of 58 → 0 of 61 | 100% → 100% | 100% → 100% | 4 of 4 → 4 of 4 | 347 → 347 | 167 → 167 | 20 of 20 → 20 of 20 | 0 → 10 |
| 7 caps Kath | 60 of 305 → 0 of 303 | 54 of 74 → 0 of 74 | 100% → 100% | 100% → 100% | 4 of 4 → 4 of 4 | 348 → 348 | 233 → 233 | 19 of 19 → 19 of 19 | 0 → 9 |
| 5 stilt Kes | 34 of 274 → 0 of 276 | 5 of 90 → 0 of 90 | 100% → 100% | 100% → 100% | 5 of 5 → 5 of 5 | 305 → 338 | 247 → 214 | 19 of 19 → 19 of 19 | 0 → 15 |
| 7 stilt Sagok | 14 of 253 → 0 of 250 | 8 of 120 → 0 of 121 | 100% → 100% | 100% → 100% | 7 of 7 → 7 of 7 | 347 → 350 | 136 → 165 | 17 of 17 → 17 of 17 | 0 → 12 |
| 26 stilt Taho | 27 of 180 → 0 of 184 | 21 of 124 → 0 of 132 | 11% → 28% | 100% → 94% | 7 of 9 → 2 of 9 | 347 → 347 | 207 → 250 | 17 of 17 → 16 of 17 | 0 → 13 |
| 46 stilt Niras | 57 of 242 → 0 of 241 | 1 of 47 → 0 of 46 | 100% → 100% | 100% → 100% | 3 of 3 → 3 of 3 | 314 → 279 | 207 → 183 | 17 of 17 → 17 of 17 | 0 → 12 |
| all 37 | 2740 → 17 | 1884 of 3237 → 9 of 3414 | | | 144 → 95 of 264 | | | 511 → 598 | |

The 17 still late all have the market in their day (the household's shopping or a good their trade lacks, set at the
start of work: they go to it first, or wait at home for it where the market is too far to reach and then go to work). The long test holds seed 1's five cities to none late but for the market
in their day.

## 2. Every works filled evenly

`Townsfolk.Even`, last in `Spread`: while some big works by the water has a lower share of its full crew than another
could spare one to and still have a higher share, the one with the lowest share takes the nearest who fits its zone
within the walk (350 m by the streets, or their walk now if longer), from a workplace of two or more, from another big
works, or from their door. It never takes a shipwright from the yard (section 3).

The walks this costs (the crews' walk from home by the streets, the street graph's weighted metres, as the walk's
limit is reckoned): the longest is the limit, 350 m (3.3 game hours each way), in most cities, as in K37; five cities
now have a longer one, since `Even` lets one who already walked farther than 350 m to their old works walk as far to the
emptiest one: the hulks' Topath 526 m (4.9 game hours), Motar 443, Mahogo 368 (428 before), the white grid's Magoth
368 and Niri 352. The middle walk moved little: the middle of the 37 cities' middles
246 m → 240 m (Taho 207 → 250, Rik 306 → 274, Mawas 253 → 264).

Evenness stops at the walk: Mahogo's (hulks) emptiest landing keeps 5% and the white grid's Magoth 10%, since nobody
whose job fits lives within its walk. Raising the walk past 350 m makes the day too long (question 2).

## 3. Shipwrights live by the slips

The plan (`CityLayouts.YardRow`, after the house rounds in `Houses`): up to 12 house plots (`YardHomes`) along the
streets within 60 m of the yard, 50 m either way of the point nearest it; then within 100 m; where that lays none, a
lane across the yard's head on dry ground, kept only if homes front it; and while short, the nearest houses within
150 m of the yard's head are kept for it (`NearestToTheYard`). These are marked `CityPlot.byYard`; no green, open plot or
cross lane takes them (the inn and the shops may, as from any house: kept from them, Vidukin's inn moved to where its
tables did not fit). The plan still holds as many houses as before: the spare plots it leaves open are
others. The people: the households of those homes are the boatwrights first (`Townsfolk.Jobs`), and the yard first
takes the working people of its homes (`TalkHome.byYard`), and they stay.

How each city's plan moved:

| city | new homes laid by the yard | homes near it kept for it | lane across its head, m | open plots built on again |
|---|---|---|---|---|
| 1:giant | 0 | 8 | - | 0 |
| 2:giant | 2 | 10 | - | 0 |
| 3:giant | 2 | 10 | - | 0 |
| 4:giant | 0 | 12 | - | 0 |
| 1:cone | 6 | 6 | - | 0 |
| 2:cone | 4 | 8 | - | 0 |
| 3:cone | 0 | 12 | - | 0 |
| 4:cone | 1 | 7 | - | 0 |
| 6:chalk | 0 | 12 | - | 0 |
| 2:chalk | 0 | 12 | - | 0 |
| 4:chalk | 0 | 12 | - | 0 |
| 5:chalk | 0 | 12 | - | 0 |
| 1:hulks | 0 | 12 | - | 0 |
| 2:hulks | 0 | 12 | - | 0 |
| 5:hulks | 0 | 12 | - | 0 |
| 6:hulks | 0 | 12 | - | 0 |
| 1:cliff | 0 | 12 | - | 0 |
| 2:cliff | 12 | 0 | - | 0 |
| 4:cliff | 0 | 0 | - | 0 |
| 8:cliff | 0 | 12 | - | 0 |
| 3:grid | 0 | 9 | - | 0 |
| 8:grid | 2 | 4 | - | 0 |
| 9:grid | 1 | 11 | - | 0 |
| 10:grid | 2 | 5 | - | 0 |
| 3:bone | 0 | 12 | - | 0 |
| 9:bone | 1 | 11 | - | 0 |
| 13:bone | 3 | 9 | 24 | 0 |
| 15:bone | 5 | 7 | - | 3 |
| 1:bone | 0 | 12 | - | 2 |
| 3:caps | 1 | 11 | - | 0 |
| 4:caps | 0 | 12 | - | 0 |
| 6:caps | 4 | 8 | - | 0 |
| 7:caps | 3 | 9 | - | 0 |
| 5:stilt | 3 | 9 | - | 0 |
| 7:stilt | 0 | 12 | - | 0 |
| 26:stilt | 9 | 3 | - | 0 |
| 46:stilt | 0 | 12 | - | 0 |
| all 37 | 61 | 349 | 1 | 5 |

Most yards already had houses within 150 m once the city's rows were laid, so the plan mostly **keeps** them for the
yard (349 homes) and lays new ones (61) only where a street near the yard has room. Laying the yard's row first, before
the city's other rows, laid more new homes (Rik's twelve, Tonos's none still) but moved the rest of the plan: Rik's
homes by its great building went elsewhere and nobody came to its evening there (`CrowdTests`, long, failed), so the
row is laid after. Five open plots in Nelo (3) and Rik (2) are built on again because C67's last step took cliff-side
houses away after the count was made, leaving the city a house short (`OffCliffs`; Rik's `CityPlanTests` check failed).

Plan pictures, the 260 m round each yard (`yards ... --by-yard <folder> yard`; its homes kept for the yard yellow, the
slip lilac, a 60 m ring):

| | before | after |
|---|---|---|
| Mawas (bone, seed 13) | ![](before/bone-seed13-yard.png) | ![](bone-seed13-yard.png) |
| Rik (bone, seed 1) | ![](before/bone-seed1-yard.png) | ![](bone-seed1-yard.png) |
| Tonos (chalk, seed 6) | ![](before/chalk-seed6-yard.png) | ![](chalk-seed6-yard.png) |
| Magoth (cone, seed 4) | ![](before/cone-seed4-yard.png) | ![](cone-seed4-yard.png) |

Mawas's slip stands on a sand spit with an island path to it: three new homes beside the slip on the path's lane
(24 m), and nine homes down the spit kept for it. Rik's slip has rib houses all round: twelve of them kept for it (seven of its crew of thirteen live in them).

## 4. The inn: the way mended, company to about 23:00

- **The way.** K37 found Raloth's walk to Rik's inn 4.9 game hours where his home was 1 hour away: the inn's stay is a
  spot a few metres from its door, and the walk joined the streets at the node nearest that spot. Now a walk to or from
  a place joins the streets where the place itself does (`TownRoutes.Walk` with the places' own points, from
  `DayPlanner.Schedule` and `RiseForWork`). (Rik is now a bone city; its inn has no evening company by its custom.)
- **Later.** One whose evening is at the inn stays until `InnUntil`: 23:00 (`innUntilHour`) where the city's dusk ends
  sooner, but no later than leaves five hours of sleep and the hour and a quarter home before the city wakes: the
  cone's and the cliff's 22:15, the hulks' and the stilt city's 22:45; the white grid keeps its own 22:30 and the
  caps their midnight.

Every city's inn, at 19:00, 21:00 and 22:30, before → after:

| city | evening at | the inn's company stays to (before: the city's bedtime) | 19:00 | 21:00 | 22:30 | come in the evening |
|---|---|---|---|---|---|---|
| 1 giant Per | inn | 20:30 → 23:00 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 2 giant Lori | inn | 20:30 → 23:00 | 9 → 8 | 0 → 16 | 0 → 7 | 17 → 16 |
| 3 giant Marith | inn | 20:30 → 23:00 | 6 → 9 | 0 → 17 | 0 → 11 | 14 → 17 |
| 4 giant Sunosel | inn | 20:30 → 23:00 | 1 → 3 | 0 → 9 | 0 → 6 | 8 → 9 |
| 1 cone Niras | inn | 20:30 → 22:15 | 0 → 0 | 0 → 1 | 0 → 0 | 1 → 1 |
| 2 cone Kekil | inn | 20:30 → 22:15 | 0 → 0 | 0 → 3 | 0 → 0 | 1 → 3 |
| 3 cone Petath | inn | 20:30 → 22:15 | 0 → 0 | 0 → 5 | 0 → 0 | 4 → 5 |
| 4 cone Magoth | inn | 20:30 → 22:15 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 6 chalk Tonos | inn | 21:00 → 23:00 | 1 → 1 | 2 → 2 | 0 → 2 | 3 → 2 |
| 2 chalk Wolo | inn | 21:00 → 23:00 | 1 → 0 | 0 → 1 | 0 → 0 | 1 → 1 |
| 4 chalk Ran | inn | 21:00 → 23:00 | 1 → 3 | 1 → 5 | 0 → 3 | 5 → 5 |
| 5 chalk Sagorith | inn | 21:00 → 23:00 | 1 → 1 | 3 → 4 | 0 → 2 | 3 → 4 |
| 1 hulks Magoth | inn | 20:00 → 22:45 | 1 → 4 | 0 → 4 | 0 → 2 | 3 → 4 |
| 2 hulks Motar | inn | 20:00 → 22:45 | 0 → 4 | 0 → 4 | 0 → 1 | 4 → 4 |
| 5 hulks Topath | inn | 20:00 → 22:45 | 0 → 4 | 0 → 3 | 0 → 3 | 3 → 4 |
| 6 hulks Mahogo | inn | 20:00 → 22:45 | 0 → 8 | 0 → 8 | 0 → 4 | 12 → 8 |
| 1 cliff Fan | inn | 20:00 → 22:15 | 2 → 3 | 0 → 4 | 0 → 0 | 2 → 4 |
| 2 cliff Nelor | inn | 20:00 → 22:15 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 4 cliff Nir | inn | 20:00 → 22:15 | 1 → 1 | 0 → 2 | 0 → 0 | 4 → 4 |
| 8 cliff Sun | inn | 20:00 → 22:15 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 3 grid Niri | inn | 23:00 → 22:30 | 0 → 0 | 1 → 2 | 0 → 0 | 2 → 2 |
| 8 grid Magoth | inn | 23:00 → 22:30 | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 9 grid Nineduk | inn | 23:00 → 22:30 | 0 → 0 | 4 → 3 | 0 → 0 | 4 → 3 |
| 10 grid Topath | inn | 23:00 → 22:30 | 0 → 0 | 4 → 1 | 0 → 0 | 4 → 1 |
| 3 bone Perinen | great | - → - | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 9 bone Woval | great | - → - | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 13 bone Mawas | great | - → - | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 15 bone Nelo | great | - → - | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| 3 caps Kath | inn | 0:30 → 0:00 | 0 → 0 | 1 → 1 | 2 → 2 | 2 → 2 |
| 4 caps Vidukin | inn | 0:30 → 0:00 | 0 → 0 | 2 → 1 | 9 → 6 | 9 → 6 |
| 6 caps Lolo | inn | 0:30 → 0:00 | 0 → 0 | 1 → 1 | 6 → 7 | 6 → 7 |
| 7 caps Kath | inn | 0:30 → 0:00 | 0 → 0 | 2 → 3 | 4 → 6 | 4 → 7 |
| 5 stilt Kes | inn | 20:30 → 22:45 | 2 → 7 | 0 → 9 | 0 → 6 | 5 → 9 |
| 7 stilt Sagok | inn | 20:30 → 22:45 | 0 → 0 | 0 → 3 | 0 → 3 | 1 → 3 |
| 26 stilt Taho | inn | 20:30 → 22:45 | 8 → 4 | 0 → 8 | 0 → 4 | 10 → 8 |
| 46 stilt Niras | inn | 20:30 → 22:45 | 2 → 3 | 0 → 6 | 0 → 5 | 5 → 7 |
| 1 bone Rik | great | - → - | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 |
| all 37 | | | 36 → 63 | 21 → 126 | 21 → 80 | |

Where fewer come (Taho 10 → 8, the caps' Vidukin at 22:30 9 → 6), inferred, not traced person by person: far walkers who now rise early for
work go to bed early instead of to the inn, and people moved to fill the works evenly now live farther from it.

## The checks

- `dotnet test core` (the plain set, 21 projects): 1,097 pass, 0 fail; the same through `node tools/check/picked.mjs
  origin/integrate/core-waiting-2026-11-29 --run` (21 of 21 projects picked) with the tools' tests 269 pass, 0 fail, 20
  skipped; `node tools/work/lint.mjs`: no errors.
- Long, `Tests.Islandmaker` (the city plan and the people, 1 h 7 min): 112 of 113; the one failing fails the same on the
  merged base (below). Long, `Tests.Goals` (the economy's kept numbers): 3 of 3. New
  `PeopleCityTests.FarWalkersRiseForWorkTheBigWorksShareTheirCrewsAndTheShipwrightsLiveByTheYard` (seed 1's five: 0
  of 1,288 late but for the market in their day, every day's sleep five hours or more, no one at a big works could even
  out the one with the lowest share within their walk, every yard with homes by it and none of their fitting working
  people elsewhere while the yard is short); `CrowdTests.TheInnDrawsItsEveningFromFartherAndItsCompanyStaysToTheEveningsEnd`
  now holds the company to `InnUntil` and someone at the inn at 22:30.
- **A kept number moved:** `CrowdTests`' Mawas evening at the great building, 5 at 19:00 and 21:00 since K36, is now
  **7** (`GreatEvening`). Not the evening's rule: the households in the homes kept by the slip now take the boatwright's
  trade first (`Townsfolk.Jobs`), which hands Mawas's trades to other households, so other people work where and as
  they do and seven, not five, of those living within the great building's walk go to it (Pewal, Riri, Pegowa, Mopar
  and Sanoth of the Fane Wrack's growers, Salodus, Zeseruth). The plans' own kept numbers (`CityPlanTests`'
  counts) did not move; no golden picture is touched (core only).
- Found on the way: the merged base fails `CityHouseFormsTests.NoTwoOfOneFormAndHandSideBySideAndNoFormMoreThanAThirdOfAStreet`
  (Perinen's Kenos Lane, 3 of 6 one form, after C67's `OffCliffs` took one of its seven houses); it fails the same on
  this branch. And the C67 merge had left conflict markers in two test files (`CityWallTests`, `PeopleCityTests`),
  mended here.

## What the Unity half must draw

Nothing new: the crowd walks the days as `CityCrowd` already gives them (earlier morning walkers, a later inn); the
homes by the yard are houses as any (`CityPlot.byYard` is for the people, not the look). A picture for the owner: the
lanes toward Mawas's water at 07:00 and 08:30, and an inn's tables at 22:30.

## Questions for the owner

1. **The bone cities' inns stay empty** in the evening: their evening is at the great building by custom (Mawas, Rik
   and the three others). Send some of the bone city to its inn late too, or keep the great building?
2. **Evenness stops at the walk** (350 m, three game hours each way): the emptiest works in Mahogo and the white grid's
   Magoth keep 5% and 10%. Let crews walk farther still, give such works smaller crews, or keep it?
3. **Homes by the yard are mostly the nearest homes kept** (349) rather than a new row (61), so the rest of the plan
   barely moves. Lay a new row first (more new homes, but the city's other rows and greens move), or keep it?
4. **Far walkers rise up to three game hours before their city** (Mawas's crews from 05:00 for 09:00) and the caps' and
   white grid's far walkers go to bed early, missing their evening out. Right, or should such a walk be shorter
   (question 2)?
