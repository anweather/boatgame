# K40: the bone cities' inns have their evening; thin works filled by longer walks

The user's answers to K39's questions (2026-11-29, `docs/work/RULINGS.md`): the bone cities' inns are not empty at
night (most still gather at the great building, but regulars and travellers fill the inns); a work still short-handed
after the 350 m walk hires from up to about 600 m, nearest first. The yard's homes and the early risers are kept as
they are. The core and the tools only; .NET 8, no Unity.

Every table is from `dotnet run --project core/Islands -c Release -- crews <the 37>` and `-- inns` (the 36 cities of
K37 and seed 1's Rik), before on the base `origin/integrate/core-waiting-2026-11-29` (1dffa9b0; [before/crews.md](before/crews.md),
[before/inns.md](before/inns.md), the `inns` table taken with this branch's tool on the base's code, its regulars and
lodgers 0 there) and after on this branch ([crews.md](crews.md), [inns.md](inns.md)). Day 0 for the crews, day 3 for
the inns (as K39), a fair sky.

## What changed

- **Regulars** (`DayPlanner.Regular`, `EveningOf`): where a city's evening is at its great building (the bone city),
  a quarter of the households by the seed (`innRegularShare`) that live within the inn's evening walk (1.5 game hours)
  but beyond the great building's spend the evening at the inn, to `InnUntil` (23:00), part out of doors at its tables.
  They are the people who would otherwise sit at the fire in their street, so the inn takes nobody from the great
  building.
- **Lodgers** (`Townsfolk.LodgersAt`, `Person.lodger`): two to four travellers an inn by the seed, added after the
  town's own people, who sleep at the inn, have no work in the city and always spend the evening there.
- **The great building's evening walk** (`greatWalkMostHours`, 1.5, as the inn's; 0.75 before), and its evening-goers
  walk farther in a day (`GreatOfAnEvening` in `WalksFar`). Without it the great building held 0 to 7 people at 21:00
  and the inn's lodgers alone would outnumber it (question 1).
- **Hiring from farther** (`Townsfolk.Even` a second time at `hireWalkMetres`, 600): a big works still short after the
  350 m pass takes the nearest who fits from up to 600 m by the streets (the street graph's weighted metres), from a
  workplace of two or more, or from their door, or from another big works with a higher share.
- **The hired reach the works** (`DayPlanner.MostWalkHours`): a crew's day may walk twice its way to work and an hour
  (`crewWalkSpareHours`) when that is more than the six game hours a far walker had. Without it 554 of the crews worked
  at their own door on day 0 (117 before): their days walked too far, so they never came.

## The bone cities' inns and great buildings

| city | the inn 19:00, before → after | 21:00 | 22:30 | regulars | lodgers | the great building 19:00, before → after | 21:00 |
|---|---|---|---|---|---|---|---|
| 3 bone Perinen | 0 → 4 | 0 → 6 | 0 → 3 | 9 | 3 | 0 → 3 | 0 → 2 |
| 9 bone Woval | 0 → 2 | 0 → 2 | 0 → 2 | 2 | 2 | 1 → 1 | 1 → 1 |
| 13 bone Mawas | 0 → 5 | 0 → 5 | 0 → 4 | 3 | 4 | 7 → 12 | 7 → 11 |
| 15 bone Nelo | 0 → 2 | 0 → 4 | 0 → 2 | 8 | 2 | 2 → 3 | 2 → 2 |
| 1 bone Rik | 0 → 4 | 0 → 4 | 0 → 3 | 4 | 3 | 3 → 4 | 3 → 5 |
| the 32 other cities' inns | 56 → 53 | 126 → 118 | 79 → 77 | | | | |

At 21:00 the bone cities' inns hold 0 → 21 (Perinen 6, Woval 2, Mawas 5, Nelo 4, Rik 4), their great buildings
13 → 21. **The great building has the most in Mawas (11 against 5) and Rik (5 against 4), not in Perinen (2 against 6),
Woval (1 against 2) or Nelo (2 against 4)**: there the great building draws only one or two, since nearly everyone
within its walk is in a crew whose day walks too far for an evening out (Perinen: of 40 grown within its walk, 10 sit by
the fire in their street because their day had to be made more thriftily, 9 stay home by the seed, 3 come).

The other 32 cities' inns lose a few (126 → 118 at 21:00): inferred, not traced person by person, as people hired to
far crews now walk long days and drop their evening out.

## The works under their hands

Each big works by the water whose crew is under its full crew, and by how many hands, before → after; how many of the
crews work at their own door on day 0 (their day walks too far); how many of the crews arrive over a quarter hour
late; and the crews' longest walk from home (m by the streets).

| city | works short, before → after | shortfall, before → after | at their door on day 0, before → after | late of the crews, before → after | longest walk m, before → after |
|---|---|---|---|---|---|
| 1 giant Per | 0 → 0 | 0 → 0 | 8 → 0 | 0 → 0 | 337 → 656 |
| 2 giant Lori | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 | 346 → 346 |
| 3 giant Marith | 0 → 0 | 0 → 0 | 4 → 0 | 0 → 0 | 338 → 348 |
| 4 giant Sunosel | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 | 282 → 282 |
| 1 cone Niras | 3 → 0 | 12 → 0 | 7 → 0 | 0 → 0 | 349 → 418 |
| 2 cone Kekil | 0 → 0 | 0 → 0 | 7 → 1 | 0 → 0 | 315 → 516 |
| 3 cone Petath | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 | 335 → 335 |
| 4 cone Magoth | 10 → 10 | 74 → 74 | 5 → 1 | 0 → 0 | 334 → 580 |
| 6 chalk Tonos | 8 → 0 | 88 → 0 | 1 → 3 | 0 → 0 | 350 → 562 |
| 2 chalk Wolo | 2 → 0 | 14 → 0 | 0 → 0 | 0 → 0 | 350 → 385 |
| 4 chalk Ran | 10 → 11 | 71 → 62 | 0 → 0 | 0 → 0 | 348 → 589 |
| 5 chalk Sagorith | 10 → 10 | 91 → 56 | 0 → 2 | 0 → 0 | 349 → 595 |
| 1 hulks Magoth | 6 → 2 | 10 → 2 | 0 → 0 | 3 → 3 | 344 → 507 |
| 2 hulks Motar | 5 → 0 | 8 → 0 | 0 → 0 | 4 → 4 | 443 → 483 |
| 5 hulks Topath | 4 → 3 | 14 → 3 | 4 → 2 | 0 → 0 | 526 → 526 |
| 6 hulks Mahogo | 8 → 10 | 77 → 63 | 3 → 0 | 2 → 3 | 368 → 798 |
| 1 cliff Fan | 0 → 0 | 0 → 0 | 4 → 0 | 0 → 0 | 344 → 347 |
| 2 cliff Nelor | 10 → 10 | 52 → 22 | 0 → 0 | 0 → 0 | 349 → 589 |
| 4 cliff Nir | 10 → 10 | 59 → 46 | 0 → 0 | 0 → 0 | 350 → 598 |
| 8 cliff Sun | 2 → 0 | 10 → 0 | 13 → 0 | 0 → 0 | 337 → 596 |
| 3 grid Niri | 10 → 11 | 99 → 82 | 2 → 0 | 0 → 2 | 352 → 574 |
| 8 grid Magoth | 10 → 10 | 104 → 74 | 0 → 0 | 0 → 2 | 368 → 590 |
| 9 grid Nineduk | 5 → 0 | 18 → 0 | 2 → 0 | 0 → 0 | 350 → 403 |
| 10 grid Topath | 2 → 1 | 19 → 2 | 1 → 0 | 0 → 2 | 334 → 588 |
| 3 bone Perinen | 2 → 0 | 3 → 0 | 6 → 0 | 0 → 0 | 349 → 377 |
| 9 bone Woval | 10 → 1 | 15 → 1 | 2 → 0 | 0 → 0 | 349 → 568 |
| 13 bone Mawas | 5 → 2 | 27 → 3 | 4 → 0 | 0 → 0 | 350 → 597 |
| 15 bone Nelo | 9 → 9 | 55 → 39 | 12 → 0 | 0 → 0 | 343 → 592 |
| 3 caps Kath | 5 → 0 | 24 → 0 | 15 → 0 | 0 → 0 | 350 → 492 |
| 4 caps Vidukin | 6 → 0 | 15 → 0 | 0 → 0 | 0 → 0 | 348 → 450 |
| 6 caps Lolo | 0 → 0 | 0 → 0 | 6 → 0 | 0 → 0 | 347 → 455 |
| 7 caps Kath | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 | 348 → 348 |
| 5 stilt Kes | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 | 338 → 338 |
| 7 stilt Sagok | 0 → 0 | 0 → 0 | 0 → 0 | 0 → 0 | 350 → 350 |
| 26 stilt Taho | 7 → 9 | 19 → 18 | 2 → 0 | 0 → 0 | 347 → 574 |
| 46 stilt Niras | 0 → 0 | 0 → 0 | 2 → 0 | 0 → 0 | 279 → 347 |
| 1 bone Rik | 10 → 0 | 55 → 0 | 7 → 2 | 0 → 0 | 350 → 516 |
| all 37 | 169 → 109 | 1033 → 547 | 117 → 11 | 9 → 16 | |

Crews 3,608 → 4,094 of 4,641; big works full 95 → 155 of 264 (the `crews` table's sums). Still short by the most
hands: the white grid's Niri (82) and Magoth (74), the cone's Magoth (74), the hulks' Mahogo (63), chalk's Ran (62) and
Sagorith (56), the cliff's Nir (46), Nelo (39); inferred, not traced: too few people of a fitting job who could move
live within 600 m. Late crews 9 → 16: the hulks' Magoth 3, Motar 4 and Mahogo 2 → 3 as before, and the white grid's
Niri, Magoth and Topath 2 each, new (not traced; the grid's crews walk farther than before, 334 to 368 m → 395 to
397 m at the longest).
