# The cities as the user answered (C37)

The user's answers of 2026-11-26 (`docs/work/RULINGS.md`, the curator's rulings on the streets, talk and buildings
jobs), built in the core: name signs on main and side streets only; more workplaces (a long quay of quay landings and
workshop rows among the houses) so fewer work at their own door; a new ship ordered only in the seven shipbuilding
cities, the white grid mending and refitting, the hulks mending, buying old boats and selling salvaged parts; the
giant's floating pontoon a building type its plan lays on its floating quay. The three burial grounds stay as built.

## The nine cities, before and after

Made by `dotnet run --project core/Islands -c Release -- workplaces` on the integration of 2026-11-29 before C37 (its
part 1 merged) and after. Corner signs are the street-corner name signs; workplaces the distinct places the town's
people work at (`Person.work`); at their own door the working grown whose fair day (day 3) is made with the work at
their door to keep under three game hours' walk (`DayPlanner.DoorWork`); the middle walk is
`CityNetwork.Middle(DoorRatios())`, the walk between two doors over the straight line (bound 1.40).

| city | corner signs | workplaces | quay landings | workshops | at their own door | hours walked a person a day, mean (most) | the middle walk |
|---|---|---|---|---|---|---|---|
| Per, the giant's (seed 1) | 86 → 62 | 23 → 47 | 0 → 0 | 0 → 36 | 201 of 1312 (15%) → 60 of 1312 (5%) | 1.44 (3.00) → 1.49 (3.00) | 1.219 → 1.204 |
| Niras, the cone (seed 1) | 162 → 52 | 33 → 50 | 0 → 0 | 0 → 23 | 250 of 908 (28%) → 6 of 908 (1%) | 1.15 (3.00) → 1.38 (3.00) | 1.313 → 1.308 |
| Rik, the chalk city (seed 1) | 344 → 54 | 45 → 71 | 0 → 6 | 0 → 27 | 249 of 1005 (25%) → 5 of 1005 (0%) | 1.26 (3.00) → 1.43 (3.00) | 1.287 → 1.232 |
| Magoth, the hulks (seed 1) | 148 → 36 | 28 → 42 | 0 → 8 | 0 → 9 | 173 of 825 (21%) → 2 of 825 (0%) | 1.30 (3.00) → 1.46 (3.00) | 1.279 → 1.266 |
| Fan, the cliff city (seed 1) | 118 → 60 | 26 → 45 | 0 → 2 | 0 → 24 | 38 of 996 (4%) → 4 of 996 (0%) | 1.51 (2.98) → 1.31 (3.00) | 1.352 → 1.349 |
| Nineduk, the white grid (seed 9) | 126 → 90 | 23 → 33 | 0 → 1 | 0 → 20 | 73 of 751 (10%) → 0 of 751 (0%) | 1.56 (2.99) → 1.59 (3.00) | 1.230 → 1.223 |
| Mawas, the bone city (seed 13) | 346 → 122 | 28 → 43 | 0 → 3 | 0 → 17 | 370 of 1331 (28%) → 15 of 1331 (1%) | 1.25 (3.07) → 1.54 (3.00) | 1.404 → 1.323 |
| Kes, the stilt city (seed 5) | 242 → 48 | 33 → 46 | 0 → 2 | 0 → 25 | 30 of 924 (3%) → 2 of 924 (0%) | 1.60 (2.99) → 1.52 (2.99) | 1.185 → 1.181 |
| Vidukin, the caps (seed 4) | 306 → 98 | 25 → 39 | 0 → 5 | 0 → 14 | 62 of 748 (8%) → 0 of 748 (0%) | 1.35 (3.00) → 1.25 (2.98) | 1.192 → 1.188 |

- **Signs:** only a major or minor street carries its name at its ends (`CityLayouts.Signed`); a lane keeps its name,
  said in directions, with none: 1,878 corner signs in the nine before, 622 after.
- **Workplaces:** the quay and its quay landings (every street point by the water within 420 m of the quay, 70 m apart,
  at most eight, two bollards each; people call one "the landing") and the workshops, laid in rows of two on free
  frontage among the houses where the nearest workplace is farthest, one for every eight houses wanted. Laid on free
  ground, not taken from houses, so every house and every home stays where it was. The cone and the giant's have no
  street by the water but at the quay, so no quay landing: their workshops carry them (1% and 5% at their door). The
  hulks' pack and the caps' rings round their stems leave room for single workshops only; every other city has rows.
- **The middle walk:** the cross lanes are laid 35 m apart or more (`RungApart`, 45 before): every city's falls, the
  bone city's from 1.404 to 1.323, under the bound again. The plans' houses and poor houses are as wanted in all nine.
- **Hours walked:** the bone city's longest day walked 3.07 game hours before (a rib-hall night watcher walking 1.51 h each
  way); a watcher whose day still walks too far with the work at their door now lodges at the post. No one in the nine
  walks over three. The mean rises where those who worked at their door now walk to work (the cone 1.15 to 1.38 hours), and falls in three.

## What each yard offers

`YardOffers` and `Shipyard` (the goals module), tested by `core/Tests.Goals/YardOffersTests.cs`. Prices in coins (a gold 100
bronze, a silver 10); a shipwright's hour is 3 bronze (`Shipyard.AnHour`); goods the crew lacks are bought from the
port's stock at its price.

| city | order a new ship | mend | refit | buy the crew's old boat | salvaged parts |
|---|---|---|---|---|---|
| the chalk city, the cone, the bone city, the giant's (at its floating pontoon), the stilt city, the caps, the cliff city | yes: D34's one price, 6 gold, 10 timber, 6 resin and 3 woven sails (or their sailcloth), standing 5 | yes | yes | no | no |
| the white grid | no ("this yard builds no ships") | yes | yes | no | no |
| the hulks | no | yes | no | yes | yes |

- **Mend** (every yard, as before, `Shipyard.Mends`): a hole 1 timber and 2 resin and 4 hours a size; a parted line 3
  flax and 1 hour; a burnt sail 1 sailcloth and 2 hours; a broken mast 2 timber, 1 resin and 6 hours (the ship is size 3:
  a hole in her is 3 timber, 6 resin and 12 hours, 36 bronze and the goods).
- **Refit** (the seven and the grid): her sails and running lines renewed whole and her wear cleared: 2 sailcloth, 3 flax
  and 4 hours a size (the ship: 6 sailcloth, 9 flax, 12 hours: 36 bronze and the goods; with none of her own, 6 silver 9
  bronze at the test's port).
- **Buy** (the hulks): a quarter of her building coins, less a tenth of that for each harm she carries, never under an
  eighth: the ship sound 1 gold 5 silver, with one harm 1 gold 3 silver 5, with two 1 gold 2 silver, at most 75 bronze
  off; the canoe 7 bronze. The city's chest pays, so a chest that cannot pay buys nothing. Her parts go to the yard's
  salvage: the ship 6 timber, 4 sailcloth, 6 flax and an old anchor; the canoe 1 timber and 2 flax.
- **Salvage** (the hulks): a part at half its worth (timber 6 bronze, sailcloth 8, flax 1, an old anchor 12), no more than
  the yard has broken; the pack starts with the wrecks warped in: 8 timber, 6 sailcloth, 12 flax and 2 old anchors.
- The plan and the rules agree: every theme that builds ships says so (`CityTheme.buildsShips`), the grid and the hulks
  do not, and a town of theirs says its city's yard mends but builds none.

## The giant's pontoon, seed 1

`CityPlanTests.TheGiantsPontoonIsLaidByThePlanOnItsFloatingQuay`: Per's yard is the floating pontoon (the kit's recipe
since C36, now a building type of the giant's theme, `CityThemes.Pontoon`, `BuildingType.floating`), 16 x 40 m, laid on
the floating quay's line (52 m long) with its head to the giant's flank 2 m out from the landing and its far end over 3.7
m of water; nothing is cut into the giant and its ground is unchanged (`TheGiantsGroundIsUnchanged`). The plan no longer
says the giant has no yard.
