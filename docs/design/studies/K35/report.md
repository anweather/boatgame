Report: done.

What the player would see: a small city on a few houses (the cone's Magoth, the hulks' Mahogo, three white grids) is a
city again, about 180 people where there were 20 to 90, living several households to a house (a taller terrace house,
a tiered hull, a court of many doors; how they look is proposed, not drawn). In the bigger cities the landings by the
houses have crews of 15 to 20 at work; fewer people work before their own doors (Mawas 150 to 81 of its 409 working),
and those who do sit at a home craft: a net mended, a basket woven, cord twisted, treenails whittled, a band loom, a
quern, a carving. The home village is quieter in count (11 people in its six huts, not 43 to 45) but trades, asks and
pays exactly as before; the first hours play the same until the crew first reaches the great city, which is a third
of its old size and pays its asks from a smaller chest.

Done when:
- The 36 cities' households, people and homes holding more than one household, by kind:
  docs/design/studies/K35/README.md (the table), households.md (after), households-before.md (K34's).
  6,675 households, 10,042 people (9,415 before); 181 homes hold more than one (the cone's Magoth 28 at 4 or 5, the
  hulks' Mahogo 13 at 9 or 10, the grid's Niri 59 at 2, Magoth 29 at 4 or 5, Topath 52 at 2 or 3); the fewest 175
  (Magoth, 37 before; Mahogo 20 to 178).
- Mawas and Rik at noon, before and after, with the day strips: README "Mawas and Rik"; crowd-bone-seed13.md,
  crowd-chalk-seed1.md, *-noon.png, *-day.png; before crowd-*-before.md, *-before.png. Mawas: at the big works 24 to
  50 (the most at one 7 to 14), at other workplaces 195 to 215 (the most 8), at a home craft 146 to 103, at home 37% to
  20%. Rik: 11 to 16, 109 to 117 (the most 7), 0 at noon (home for its noon break), at home 13% to 12%.
- Villages: README "Villages", villages.md (`villages 1`): home 43 to 11 in 6 huts (7.2 to 1.8 a hut), small villages
  19 to 10 in 8 or 9 houses, farmsteads as before. What moved in the first days: nothing at home (the economy counts the
  village as before; the first 24 lines of TheFirstHoursOfTheCrewsLog identical); the longhouse brings 3 people (12
  counted).
- The economy's kept numbers, each named in EconomyTests: CrewShareFloor 9 (the share at 100 days 9%, 18% before),
  SecondShipDay 94 (104 before), ShortPaidBeforeK27 22,408 (11,141 before); PlayedCrewTests' targets "under 9%".
- Tests: the picked set, 18 of 18 projects, 1,012 tests, passed; long: the goals' 3 (ThePaceAgainstTheReference holds
  every seed at 150 hours), the people's and talk's 34 (PeopleCityTests, PeopleTests, TalkTests, TalkCityTests), the
  crowd's and the new crews test 10, the plan's 28 (CityPlanTests, CityOpenTests); new: HouseholdsTests (2, quick),
  PeopleCityTests.TheBigWorksTakeCrewsTheRestEightAndAFifthAtMostWorkAtHome (long).
- `node tools/check/picked.mjs origin/task/K34-fewer-people --run`: 18 of 18 passed, the tools' tests 269 passed, 20
  skipped, none failed; `node tools/work/lint.mjs`: no errors.

What the Unity half must do: draw a home's storeys (`CityPlot.storeys`) and its several doors or one shared door (each
household a `TalkHome` at the building's door, `flat` 1, 2 ...), once the owner rules on each kind's many-household
house and a kit recipe is made; show `CrowdPose.Crafting` with the figure's `thing` (net, basket, band loom, treenails,
cord, quern, carving) sat at the door; nothing else changes in what it calls.

What I found:
- A crew is only as large as the homes within a walk: a day walks at most about three game hours, so nobody works
  farther than about 150 m by the streets, and most slips, try-works and fish landings stand at the water's edge with few
  homes that near (Mawas's slip 1 of 18 with 2 people of working age within 150 m; its try-works 7 with 6). The
  landings by the houses fill to 15 to 20.
- Shrinking the villages' people and keeping their economy per person broke the long pace test (seed 1's crew 8% at 150
  hours, a poor chest on seed 2); counting a village as before (its people a quarter of that count) keeps the economy
  exactly as with the cities alone shrunk, which holds every seed.
- At most a fifth at home is met in 35 of 36 cities; the stilt city of seed 46 (Niras, 13 workplaces) keeps 24%.

Questions for the owner:
1. Crews at the slips and works by the water are short where few live near: lay homes by them, let a crew lodge at its
   works, or keep it so?
2. The many-household houses (the cone's stacked terrace house, the hulks' tiered hull, the grid's court of many doors)
   are proposed in their guides: right?
3. The floor of 120 households (about 180 people): keep it?
4. The economy's towns (150 to 400) are not shrunk; their plans hold 45 to 120 people. Shrink them too?
5. Niras (stilt, seed 46) keeps 24% at home: more workplaces there?
