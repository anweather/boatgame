# K35: people by the owner's answers

The owner's answers to K34's questions: (1) a city short of ground: "More people per home, but larger houses like
apartments"; (2) where people work: "Mix of home crafts and bigger crews"; (3) villages: "Fewer people, same huts";
(4) the economy's model cities: "Shrink, accept the drift".

## What changed

- **Homes of several households** (`CityPlans.Households`, `HouseholdsAHome`, `StoreysOf`): where a city lays fewer
  homes than `CityPlans.LeastHouseholds` (120), each home holds several households, as many as make 120, the bigger
  buildings first; each household one to three people by the seed as in K34 (`CityPlot.households`, their sizes;
  `dwellers` their sum); `CityPlot.storeys` a storey for every two households (`HouseholdsAStorey`), at least the
  type's floors. The talk makes a `TalkHome` for each household at the building's one door (`TalkHome.flat`). What
  such a home looks like is proposed in the cone's, the hulks' and the white grid's guides (`../../cities/cone/`,
  `hulks/`, `salt/` `architecture.md`, "The many-household house"); no kit recipe.
- **Crews at the big works by the water** (`Townsfolk.BigWorks`, `CrewOf`): the quay and its landings, the yard (the
  slip) and the works in the waterfront zone (the fish landing, the try-works, the salting house, the kelp racks ...)
  take a crew of 15 to 20 by the seed (`PeopleSettings.crewFrom`, `crewTo`); every other workplace eight at most as in
  K34. Each big works draws the nearest whose job may work there within 150 m by the streets (or their own walk).
- **Seated by a chain** (`Townsfolk.Spread`'s `Seat`): one left at home takes a place with room within their reach, or
  one whose sitter can move on to another within theirs, and so on.
- **At most a fifth at home** (`PeopleSettings.homeShareMost`): past it, the nearest are sent to any place with room.
- **Home crafts** (`PeopleSettings.homeCrafts`, `HomeCraft`): by job, a thing and the crowd's pose `CrowdPose.Crafting`:
  a fisher mends a net, a grower weaves a basket, a weaver works a band loom, a boatwright whittles treenails, a
  gatherer twists cord, a cook grinds at a quern, an elder carves.
- **Villages one or two a hut** (`Settlement.PeopleOf`): the home village 9 to 12 in its six huts (36 to 48 before), a
  small village 7 to 12 (14 to 24), a farmstead 4 to 8 as before. The economy keeps counting a village as before
  (`Settlement.CountOf`, `Counted`, the same seeded draw): its people are a quarter of that count (a small village's a
  half), and it trades, stocks, eats and works as its old count did.
- **The economy's cities 180 to 450** (`Settlement`'s City), as the plan's.

## The 36 cities

`dotnet run --project core/Islands -c Release -- households` (`households.md`; before, the K34 tip's: `households-before.md`).
The big works' "the most at one" is a landing in most cities: the slips, quays and works by the water have few homes
within a walk (below). Before is K34's code; the home crafts there are K35's names for K34's work at the door.

| city | people before | after | households after | homes holding more than one household (the most in one, its storeys) | at the big works before (the most at one) | after | the most at another workplace before | after | at home before (of the working) | after |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 giant Per | 425 | 425 | 291 | 0 | 2 (1, the quay) | 2 (1, the quay) | 8 | 8 | 96 (25%) | 65 (17%) |
| 2 giant Lori | 416 | 416 | 280 | 0 | 2 (1, the quay) | 2 (1, the quay) | 8 | 8 | 69 (18%) | 45 (12%) |
| 3 giant Marith | 459 | 459 | 298 | 0 | 12 (8, the landing) | 32 (18, the landing) | 8 | 8 | 104 (25%) | 82 (20%) |
| 4 giant Sunosel | 275 | 275 | 179 | 0 | 2 (1, the quay) | 2 (1, the quay) | 8 | 8 | 20 (8%) | 0 (0%) |
| 1 cone Niras | 306 | 306 | 202 | 0 | 3 (1, the quay) | 3 (1, the quay) | 8 | 8 | 54 (20%) | 44 (16%) |
| 2 cone Kekil | 303 | 303 | 199 | 0 | 5 (2, the landing) | 7 (3, the landing) | 8 | 8 | 38 (14%) | 29 (11%) |
| 3 cone Petath | 238 | 238 | 154 | 0 | 3 (1, the quay) | 7 (4, the quay) | 8 | 8 | 22 (10%) | 16 (7%) |
| 4 cone Magoth | 37 | 175 | 120 | 28 (5, 3 storeys) | 14 (3, the landing) | 116 (20, the landing) | 2 | 6 | 0 (0%) | 0 (0%) |
| 1 chalk Rik | 339 | 339 | 224 | 0 | 26 (8, the landing) | 31 (8, the landing) | 8 | 8 | 41 (13%) | 36 (12%) |
| 2 chalk Wolo | 194 | 194 | 131 | 0 | 6 (4, shipyard slip) | 7 (5, shipyard slip) | 8 | 8 | 20 (11%) | 16 (9%) |
| 4 chalk Ran | 198 | 198 | 126 | 0 | 38 (8, the landing) | 56 (13, the landing) | 8 | 8 | 22 (12%) | 10 (6%) |
| 5 chalk Sagorith | 209 | 209 | 136 | 0 | 34 (7, the landing) | 37 (7, the landing) | 8 | 8 | 7 (4%) | 7 (4%) |
| 1 hulks Magoth | 270 | 270 | 183 | 0 | 52 (8, the landing) | 88 (18, the landing) | 8 | 8 | 58 (24%) | 23 (9%) |
| 2 hulks Motar | 298 | 298 | 194 | 0 | 68 (8, the landing) | 113 (17, the landing) | 8 | 8 | 47 (17%) | 8 (3%) |
| 5 hulks Topath | 266 | 266 | 178 | 0 | 52 (8, the landing) | 86 (18, the landing) | 8 | 8 | 61 (25%) | 26 (11%) |
| 6 hulks Mahogo | 20 | 178 | 120 | 13 (10, 5 storeys) | 10 (1, the quay) | 52 (19, the landing) | 1 | 8 | 0 (0%) | 32 (20%) |
| 1 cliff Fan | 325 | 325 | 221 | 0 | 6 (2, the landing) | 12 (7, the landing) | 8 | 8 | 45 (15%) | 23 (8%) |
| 2 cliff Nelor | 222 | 222 | 143 | 0 | 19 (8, cave slip) | 28 (9, cave slip) | 8 | 8 | 24 (12%) | 8 (4%) |
| 4 cliff Nir | 195 | 195 | 138 | 0 | 34 (8, the landing) | 61 (15, the landing) | 8 | 8 | 7 (4%) | 0 (0%) |
| 8 cliff Sun | 243 | 243 | 150 | 0 | 11 (5, the landing) | 22 (12, the landing) | 8 | 8 | 67 (30%) | 44 (20%) |
| 3 grid Niri | 91 | 179 | 120 | 59 (2, 1 storeys) | 15 (4, the landing) | 35 (7, the landing) | 8 | 8 | 0 (0%) | 14 (9%) |
| 8 grid Magoth | 46 | 183 | 120 | 29 (5, 3 storeys) | 11 (1, the quay) | 31 (12, the landing) | 3 | 8 | 0 (0%) | 10 (6%) |
| 9 grid Nineduk | 233 | 233 | 166 | 0 | 5 (1, the quay) | 11 (4, mending slip) | 8 | 8 | 20 (10%) | 13 (6%) |
| 10 grid Topath | 78 | 184 | 120 | 52 (3, 2 storeys) | 4 (1, the quay) | 13 (7, the fish landing) | 7 | 8 | 0 (0%) | 17 (10%) |
| 3 bone Perinen | 421 | 421 | 291 | 0 | 46 (8, the landing) | 99 (20, the landing) | 8 | 8 | 145 (38%) | 75 (20%) |
| 9 bone Woval | 280 | 280 | 192 | 0 | 42 (8, the landing) | 60 (15, the landing) | 8 | 8 | 45 (18%) | 30 (12%) |
| 13 bone Mawas | 454 | 454 | 296 | 0 | 27 (8, the landing) | 60 (19, the landing) | 8 | 8 | 150 (37%) | 81 (20%) |
| 15 bone Nelo | 215 | 215 | 139 | 0 | 28 (8, the landing) | 36 (10, the landing) | 8 | 8 | 30 (15%) | 27 (14%) |
| 3 caps Kath | 218 | 218 | 150 | 0 | 13 (8, the landing) | 16 (11, the landing) | 8 | 8 | 22 (11%) | 21 (11%) |
| 4 caps Vidukin | 246 | 246 | 166 | 0 | 41 (8, the landing) | 81 (20, the landing) | 8 | 8 | 65 (29%) | 26 (12%) |
| 6 caps Lolo | 340 | 340 | 219 | 0 | 25 (8, the landing) | 31 (15, the landing) | 8 | 8 | 29 (9%) | 13 (4%) |
| 7 caps Kath | 349 | 349 | 232 | 0 | 9 (6, the landing) | 20 (11, the landing) | 8 | 8 | 24 (8%) | 8 (3%) |
| 5 stilt Kes | 308 | 308 | 205 | 0 | 16 (8, the landing) | 41 (19, the landing) | 8 | 8 | 55 (20%) | 20 (7%) |
| 7 stilt Sagok | 291 | 291 | 194 | 0 | 41 (8, the landing) | 79 (19, the landing) | 8 | 8 | 82 (31%) | 44 (17%) |
| 26 stilt Taho | 207 | 207 | 133 | 0 | 29 (8, the landing) | 58 (17, the landing) | 8 | 8 | 14 (7%) | 1 (1%) |
| 46 stilt Niras | 400 | 400 | 265 | 0 | 13 (8, the fish landing) | 48 (17, canoe yards) | 8 | 8 | 157 (43%) | 88 (24%) |
| all 36 | 9415 | 10042 | 6675 | 181 | 764 | 1483 | | | 1640 of 8487 (19%) | 1002 of 9054 (11%) |

No city under 175 people (the cone's Magoth: 120 households of 1.46 in its 28 homes; 37 before). Homes holding more than
one household: the cone's Magoth 28 (4 or 5 households, 3 storeys), the hulks' Mahogo 13 (9 or 10, 5 storeys), the
grid's Niri 59 of 61 (2, one storey), Magoth 29 (4 or 5, 3 storeys) and Topath 52 (2 or 3, 2 storeys). Mahogo's three
workplaces with nobody (the flagship, the breaking yard, the drowned bell) are worked.

## Mawas (seed 13) and Rik (seed 1) at noon

`dotnet run --project core/Islands -c Release -- crowd --out docs/design/studies/K35` (`crowd-bone-seed13.md`,
`crowd-chalk-seed1.md`, their noon pictures and day strips `*-noon.png`, `*-day.png`, a home craft a green dot); before:
`crowd-*-before.md`, `*-before.png`.

| at noon | Mawas before | after | Rik before | after |
|---|---|---|---|---|
| people | 454 | 454 | 339 | 339 |
| out of doors | 422 | 421 | 193 | 203 |
| at the big works by the water | 24 (the most 7, a landing) | 50 (the most 14, a landing) | 11 (the most 4) | 16 (the most 4) |
| at other workplaces | 195 (the most 8) | 215 (the most 8) | 109 (the most 7) | 117 (the most 7) |
| at a home craft before their door | 146 | 103 | 0 (home for the noon break) | 0 |
| work at home, of the working | 150 of 409 (37%) | 81 of 409 (20%) | 41 of 305 (13%) | 36 of 305 (12%) |
| the most within 60 m of one point on a street | 45 | 55 | 19 | 21 |

Mawas's home crafts at noon after: 39 cord, 34 basket, 23 net, 5 quern, 2 band loom (some work at their door by their
day's thrift too, as in K31: 103 at noon against 81 who work at home by their place). Its big works' crews, of the most
each takes, and how many of working age live within 150 m of it by the streets: the quay 11 of 16 (17), a landing 15
of 20 (26), a landing 5 of 16 (23), a landing 19 of 19 (19), the spine slip 1 of 18 (2), the fish landing 1 of 18
(12), the try-works 7 of 18 (6), the kelp racks 1 of 18 (0). Rik's: the quay 1 of 19 (1), its five landings 6, 8, 4,
5, 5 of 18 to 20 (9, 8, 4, 4, 5), the slip 1 of 18, the fish landing 1 of 19.

**What comes of it:** the crews are as large as the homes within a walk give. A day walks at most about three game
hours (K31, 320 m at a stroll), so nobody lives farther than about 150 m from their work by the streets; most cities'
slips, try-works and fish landings stand at the water's edge with few homes that near. The landings by the houses fill
to 15 to 20; the slips mostly do not (a question for the owner, below).

By pose at noon (walking, carrying, standing, at work, sitting, playing, buying, keeping, at a home craft): Mawas 2, 13,
0, 219, 0, 34, 2, 6, 146 before; 2, 11, 0, 265, 0, 34, 2, 4, 103 after. Rik 10, 53, 0, 120, 10, 0, 0, 0, 0 before; 10,
49, 0, 133, 11, 0, 0, 0, 0 after. The rest of the day in the files.

## Villages

`dotnet run --project core/Islands -c Release -- villages 1` (`villages.md`): the home village and the first ten
villages and farmsteads of seed 1's squares.

| village | the economy's kind | huts | people before | a hut before | people after | a hut after | the economy counts a person for | the economy counts |
|---|---|---|---|---|---|---|---|---|
| home (0, 0) | Village | 6 | 43 | 7.2 | 11 | 1.8 | 4 | 43 |
| a farmstead and its fields on (-2, 1) | Farmstead | 5 | 6 | 1.2 | 6 | 1.2 | 1 | 6 |
| a small village on (-2, 1) | SmallVillage | 9 | 19 | 2.1 | 10 | 1.1 | 2 | 19 |
| a farmstead and its fields on (-1, -3) | Farmstead | 4 | 4 | 1.0 | 4 | 1.0 | 1 | 4 |
| a small village on (-3, 0) | SmallVillage | 9 | 19 | 2.1 | 10 | 1.1 | 2 | 19 |
| a farmstead and its fields on (1, 3) | Farmstead | 4 | 5 | 1.3 | 5 | 1.3 | 1 | 5 |
| a farmstead and its fields on (1, -4) | Farmstead | 3 | 8 | 2.7 | 8 | 2.7 | 1 | 8 |
| a farmstead and its fields on (3, -4) | Farmstead | 5 | 7 | 1.4 | 7 | 1.4 | 1 | 7 |
| a farmstead and its fields on (-4, -3) | Farmstead | 4 | 5 | 1.3 | 5 | 1.3 | 1 | 5 |
| a small village on (4, 3) | SmallVillage | 8 | 19 | 2.4 | 10 | 1.3 | 2 | 19 |
| a farmstead and its fields on (0, 4) | Farmstead | 3 | 5 | 1.7 | 5 | 1.7 | 1 | 5 |

The farmsteads are as they were (4 to 8 in 3 to 6 buildings, one to two and a half a building). Of the small villages
seed 1 gives, every one draws 19 (the economy's seeded draw, unchanged), so 10 in 8 or 9 houses.

**What moved in the first days' asks and stock:** nothing at home. The economy counts the home village as before (in
the economy's tests on seed 1, 11 people counted for 45: 900 coins, two of each good a counted person or a week's need,
fishers 11, growers 9, gatherers 5, weavers 5; the board's asks paid within its spare as before; the cove 11 people
counted for 22), so the crew's first hours on seed 1 are the same voyage for voyage, ask for ask and coin for coin
(`PlayedCrewTests.TheFirstHoursOfTheCrewsLog`: its first 24 lines identical) until the canoe first calls at the city,
the downs (it sails there at 188 minutes): the city's chest is a third of before, so its asks pay 36 to 42 coins where they
paid 26 and goods, and the crew has 1,126 coins at 263 minutes, not 1,497. The canoe still comes at 2.9 hours; the ship
is ordered at 6.3 hours, not 7.1 (`FortyHoursOfTheCrewThatDoesEverything`). The only village number that moved: the
longhouse brings 3 people, not 12 (12 counted, as before). A village's printed people are its people, with the count
beside them ("home (village), 11 people, counted for 45").

## The economy's kept numbers (no retune)

The economy's cities are 180 to 450 (600 to 1,500 before); the drift accepted. `EconomyTests`:

- `CrewShareFloor` 9 (K28's 10): the crew's share of the world's coins at 100 days 9% (18% before), at 300 days 10%
  (19%); `TheEconomyHoldsSteady` and `EachRuleOfK28AndWhatTheWorldIsWithoutIt` hold the share 9 to 33%.
- `SecondShipDay` 94: the second ship launched on day 94 (104 before), in the 100 and the 300 days
  (`TheEconomyHoldsSteady`).
- `ShortPaidBeforeK27` 22,408: the K22 crew's asks paid short over 100 days (11,141 before;
  `TheCrewSpendsAndTheWorldKeepsItsCoins`).
- `PlayedCrewTests`' targets say "under 9%" (they said "under a tenth"); `ThePaceAgainstTheReference` holds every seed
  at 150 hours on K29's rules.

The first days are the same (the canoe day 11, the ship ordered day 29, launched day 34, the smokehouse 41, the loom
house 46, the signal fire 51); then the longhouse comes on day 71 (61 before), the shed 76 (66), the quay 81 (71).

## Questions for the owner

1. The big works by the water take 15 to 20, but a crew is only as many as live within a walk (about 150 m by the
   streets): Mawas's slip has 1 of 18 (two people of working age live that near), its try-works 7. Lay more homes by
   the slips and works by the water, let a crew lodge at its works (as a night watch sleeps at its post), or keep it so?
2. The many-household homes in the cone's, hulks' and grid's guides are proposed (a stacked terrace house, a tiered
   hull, a court of many doors): right, before a kit recipe draws them?
3. A city's floor is 120 households (`CityPlans.LeastHouseholds`, about 180 people; the cone's Magoth 175): keep it?
4. A town (the economy's great site, 150 to 400 people) is not changed: its plan lays 30 to 80 houses and so holds 45 to
   120 people at K34's households. Shrink the economy's towns too?
5. The stilt city of seed 46 (Niras) still has 24% at home: its 13 workplaces are all full; more workplaces there?
