# K34: fewer people in a city, one or two a home

The owner, told the bone city of seed 13 (Mawas) had 1,478 people in 296 homes and 1,200 of them out of doors at work
all day: "That seems like a lot?"; offered two or three a home: "Seems like too many still"; and chose one or two a
home (Mawas about 450), people out of doors at their work as now.

## What changed

- **The houses stay; the people follow them.** A plan's houses came from its people (600 to 1,500 by the seed, five a
  house). Now the houses come from the same number as a size (`CityPlans.HousesOf`: the same houses, the same streets,
  the same plots) and each house gets its household from the seed (`CityPlans.HouseholdOf`: one, two or three, 60, 30
  and 10 in a hundred, `CityPlans.HouseholdShares`, about 1.5 a home; one setting). The plan's people are the sum.
- **The households.** Each home holds its own size; a grown one first in every home, so no child lives without one.
- **The workplaces.** Every workplace (quay and landings, great building, yard, inn, sacred ground, shops, works,
  stores) has someone; at most eight work at any one place but the market (`PeopleSettings.mostAtAWorkplace`); the
  rest move to the nearest place with room their job may work at (within 150 m, or no farther than their own), else
  work at their own door. Keepers never move.
- **Villages are left as they are** (below).

## The 36 cities: people, homes and people a home

`dotnet run --project core/Islands -c Release -- households` (`households.md` after, `households-before.md` before,
with every column). Homes are the same in every city (6,258). Mawas: 1,478 to 454.

| city | people before | after | homes before | after | people a home before | after | homes of 1, 2, 3 after | workplaces nobody works at, before; after | the most at one place of work after (not the market) | working at their own door after |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 giant Per | 1456 | 425 | 291 | 291 | 5.00 | 1.46 | 172, 104, 15 | 14; none | 8 | 96 |
| 2 giant Lori | 1404 | 416 | 280 | 280 | 5.01 | 1.49 | 173, 78, 29 | 14; none | 8 | 69 |
| 3 giant Marith | 1491 | 459 | 298 | 298 | 5.00 | 1.54 | 169, 97, 32 | 9; none | 8 | 104 |
| 4 giant Sunosel | 891 | 275 | 179 | 179 | 4.98 | 1.54 | 99, 64, 16 | 5; none | 8 | 20 |
| 1 cone Niras | 1007 | 306 | 202 | 202 | 4.99 | 1.51 | 121, 58, 23 | 14; none | 8 | 54 |
| 2 cone Kekil | 997 | 303 | 199 | 199 | 5.01 | 1.52 | 114, 66, 19 | 13; none | 8 | 38 |
| 3 cone Petath | 770 | 238 | 154 | 154 | 5.00 | 1.55 | 87, 50, 17 | 9; none | 8 | 22 |
| 4 cone Magoth | 1116 | 37 | 28 | 28 | 39.86 | 1.32 | 20, 7, 1 | 8; none | 3 | 0 |
| 1 chalk Rik | 1117 | 339 | 224 | 224 | 4.99 | 1.51 | 134, 65, 25 | 2; none | 8 | 41 |
| 2 chalk Wolo | 658 | 194 | 131 | 131 | 5.02 | 1.48 | 82, 35, 14 | 6; none | 8 | 20 |
| 4 chalk Ran | 1249 | 198 | 126 | 126 | 9.91 | 1.57 | 70, 40, 16 | 5; none | 8 | 22 |
| 5 chalk Sagorith | 1406 | 209 | 136 | 136 | 10.34 | 1.54 | 80, 39, 17 | 5; none | 8 | 7 |
| 1 hulks Magoth | 917 | 270 | 183 | 183 | 5.01 | 1.48 | 112, 55, 16 | 5; none | 8 | 58 |
| 2 hulks Motar | 1337 | 298 | 194 | 194 | 6.89 | 1.54 | 117, 50, 27 | 2; none | 8 | 47 |
| 5 hulks Topath | 1064 | 266 | 178 | 178 | 5.98 | 1.49 | 108, 52, 18 | 7; none | 8 | 61 |
| 6 hulks Mahogo | 1210 | 20 | 13 | 13 | 93.08 | 1.54 | 7, 5, 1 | 10; 1 flagship, 1 breaking yard, 1 the drowned bell | 1 | 0 |
| 1 cliff Fan | 1107 | 325 | 221 | 221 | 5.01 | 1.47 | 138, 62, 21 | 10; none | 8 | 45 |
| 2 cliff Nelor | 713 | 222 | 143 | 143 | 4.99 | 1.55 | 77, 53, 13 | 11; none | 8 | 24 |
| 4 cliff Nir | 1185 | 195 | 138 | 138 | 8.59 | 1.41 | 91, 37, 10 | 10; none | 8 | 7 |
| 8 cliff Sun | 753 | 243 | 150 | 150 | 5.02 | 1.62 | 77, 53, 20 | 7; none | 8 | 67 |
| 3 grid Niri | 949 | 91 | 61 | 61 | 15.56 | 1.49 | 37, 18, 6 | 9; none | 8 | 0 |
| 8 grid Magoth | 1218 | 46 | 29 | 29 | 42.00 | 1.59 | 16, 9, 4 | 16; none | 3 | 0 |
| 9 grid Nineduk | 833 | 233 | 166 | 166 | 5.02 | 1.40 | 109, 47, 10 | 11; none | 8 | 20 |
| 10 grid Topath | 843 | 78 | 52 | 52 | 16.21 | 1.50 | 31, 16, 5 | 9; none | 7 | 0 |
| 3 bone Perinen | 1460 | 421 | 291 | 291 | 5.02 | 1.45 | 188, 76, 27 | 5; none | 8 | 145 |
| 9 bone Woval | 958 | 280 | 192 | 192 | 4.99 | 1.46 | 122, 52, 18 | 8; none | 8 | 45 |
| 13 bone Mawas | 1478 | 454 | 296 | 296 | 4.99 | 1.53 | 173, 88, 35 | 7; none | 8 | 150 |
| 15 bone Nelo | 697 | 215 | 139 | 139 | 5.01 | 1.55 | 78, 46, 15 | 10; none | 8 | 30 |
| 3 caps Kath | 751 | 218 | 150 | 150 | 5.01 | 1.45 | 93, 46, 11 | 9; none | 8 | 22 |
| 4 caps Vidukin | 830 | 246 | 166 | 166 | 5.00 | 1.48 | 104, 44, 18 | 3; none | 8 | 65 |
| 6 caps Lolo | 1092 | 340 | 219 | 219 | 4.99 | 1.55 | 123, 71, 25 | 4; none | 8 | 29 |
| 7 caps Kath | 1159 | 349 | 232 | 232 | 5.00 | 1.50 | 138, 71, 23 | 9; none | 8 | 24 |
| 5 stilt Kes | 1027 | 308 | 205 | 205 | 5.01 | 1.50 | 122, 63, 20 | 7; none | 8 | 55 |
| 7 stilt Sagok | 1335 | 291 | 194 | 194 | 6.88 | 1.50 | 116, 59, 19 | 1; none | 8 | 82 |
| 26 stilt Taho | 668 | 207 | 133 | 133 | 5.02 | 1.56 | 79, 34, 20 | 12; none | 8 | 14 |
| 46 stilt Niras | 1480 | 400 | 265 | 265 | 5.58 | 1.51 | 153, 89, 23 | 1; none | 8 | 157 |
| all 36 | 38626 | 9415 | 6258 | 6258 | 6.17 | 1.50 | | | | |

Two cities whose ground holds few houses (C32 already laid as many as it held and put the rest of their people in them)
now have very few people: the cone's Magoth (seed 4) 1,116 to 37 in 28 homes, and the hulks' Mahogo (seed 6) 1,210 to
20 in 13 homes, too few for its 19 workplaces (3 have nobody: the flagship, the breaking yard, the drowned bell). Grid
cities of seeds 3, 8 and 10 drop to 91, 46 and 78 the same way.

## Mawas and Rik, moment by moment

`dotnet run --project core/Islands -c Release -- crowd --out docs/design/studies/K34`: `crowd-bone-seed13.md`,
`crowd-chalk-seed1.md` and their pictures (`*-noon.png`, `*-day.png`, the day strip); before:
`crowd-*-before.md` here, and the pictures in `../K33/`.

| at noon | Mawas before | after | Rik before | after |
|---|---|---|---|---|
| people | 1,478 | 454 | 1,117 | 339 |
| out of doors | 1,378 (93%) | 422 (93%) | 702 (63%) | 193 (57%) |
| at work, by pose | 1,199 | 365 | 372 | 120 |
| the most on one street | 100, Moth Street (110 m) | 30, Hata Road (484 m) | 35, Math Street | 7, Mas Street |
| the most before one workplace | 112, a workshop row | 8 | 30, a workshop row | 7 |
| workplaces with more than 8 | 31 | 0 | 18 | 0 |
| the most within 60 m of one point on a street | 210 | 45 | 81 | 19 |
| workplaces with nobody | 7 of 39 | 0 | 2 of 34 | 0 |
| shops kept by their keeper | 5 of 5 | 5 of 5 | 6 of 6 | 6 of 6 |
| working at their own door (workplace full) | 0 | 150 (142 at it at noon) | 0 | 41 (home for the noon break) |

By pose at each of the eight hours (Mawas; walking, carrying, standing, at work, sitting, playing, buying, keeping):
noon 6, 30, 0, 1,199, 2, 113, 1, 27 before, 2, 13, 0, 365, 0, 34, 2, 6 after; the rest in the two files. Over the whole
day: nobody in the sea, the wall or a building, no two standing in one place, no step longer than the walker's pace
(the largest 3.80 m to 2.43 m in Mawas, 2.62 to 2.97 in Rik).

## The economy's numbers that moved

The town's own stock (`dotnet run --project core/Islands -c Release -- people 1`, seed 1's chalk city, Rik, after four
days alone; its `Settlement` has the town's people): every stock and week's need to about 30% (timber 65 of 157 to 20
of 48, grain 1,792 of 1,955 to 544 of 594, mackerel 2,409 to 732), the chest 22,340 coins to 6,780 (20 a person). The
prices hold but salt, 18 to 20 (its stock a little lower against the need). The asks from people's needs: 3 a day
before and after (`PeopleSettings.asksADay`). The board's asks (`AskBoard`) do not count people.

The economy's own world (`EconomyTests`, `PlayedCrewTests`: its cities sized by `Settlement.PeopleOf`, 600 to 1,500)
is **not changed**: made 180 to 450 to match, the crew's share of the world's coins at 100 days falls from 18% to 9%
(K28's floor is 10%; it buys its second ship on day 94, not 104) and `TheEconomyHoldsSteady`,
`EachRuleOfK28AndWhatTheWorldIsWithoutIt` and `TheCrewSpendsAndTheWorldKeepsItsCoins` (asks paid short 11,141 to
22,408) fail. That is a question for the owner (the report's).

## The tests' printed numbers that moved

`PeopleCityTests.NobodyWalksMoreThanAboutThreeHoursADay` (seed 1's five cities): the mean game hours walked a day 1.34
to 1.48 before; 1.05 to 1.13 after; the most 3.00 (3.00); working at their door by a thrifty day 5%, 1%, 0%, 0%, 0%
before, 2%, 4%, 4%, 2%, 1% after (at most a tenth). With the first spreading (up to 300 m) the giant's and the cone's
were 13% and 15% and the test failed; held to 150 m or their own workplace's distance, it passes. No test's kept number
was changed.

## Villages

A village's people are the economy's (`Settlement.PeopleOf`: a small village 14 to 24, a village 36 to 48, a farmstead
4 to 8) and are not tied to any homes: the home village has 6 huts (`HutPlan.Huts`), so 6 to 8 a hut; the island
maker's "small village" site 5 to 10 houses, about 4 to 10 a house. Over two, but nothing in the code counts them by
home, and they are the economy's balance (K28, K29). Left as they are: a question for the owner. A village's talk town
(no household sizes) is split evenly as before, and the workplace rule is for cities only.

## What the player would see

A city about a third as busy: a few people before each workshop, shop and works, none of the crowds of a hundred; the
streets thin at noon (in Mawas at most 30 on one long road); every workplace with someone at it; a third of Mawas's
working people at work before their own doors in the residential streets (mending nets, gathering's work) because its
39 workplaces hold eight each.
