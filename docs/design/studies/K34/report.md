# K34: the report

Done.

What the player would see: a city about a third as busy. Mawas (the bone city of seed 13) has 454 people in its 296
homes, not 1,478; its streets, houses and plots are as they were. At noon a few people stand before each workshop,
shop and works (eight at most, none of the crowds of a hundred), every workplace has someone at it, every shop its
keeper, and a third of Mawas's working people (150) work before their own doors in the house rows, because its 39
workplaces hold eight each.

Done when:
- The 36 cities' people, homes and people a home, before and after: docs/design/studies/K34/README.md (the table;
  households.md and households-before.md, `dotnet run --project core/Islands -c Release -- households`). Homes 6,258
  before and after; people 38,626 to 9,415; 6.17 to 1.50 a home; Mawas 1,478 to 454, Rik 1,117 to 339.
- Mawas's and Rik's day strips and counts by pose, before and after: docs/design/studies/K34/crowd-bone-seed13.md,
  crowd-chalk-seed1.md and their pictures; before: crowd-*-before.md and ../K33/*.png. At noon, Mawas: out of doors
  1,378 to 422; the most on one street 100 to 30; the most before one workplace 112 to 8; the most within 60 m of one
  point on a street 210 to 45. Rik: 702 to 193; 35 to 7; 30 to 7; 81 to 19.
- The economy's kept numbers that moved (README, "The economy's numbers"): the town's stock and week's need to about
  30% (Rik's grain 1,792 of 1,955 to 544 of 594), its chest 22,340 to 6,780 coins; prices the same but salt 18 to 20;
  asks from needs 3 a day before and after. The economy's own world (EconomyTests, PlayedCrewTests) is not changed.
- Tests: the picked set (18 projects, 1,010 tests) passes; the long people's, talk's and crowd's tests (43) pass and
  the long plan tests (CityPlanTests, CityOpenTests) pass; no kept number in a test changed. Printed numbers that
  moved: PeopleCityTests' mean walk 1.34-1.48 to 1.05-1.13 game hours, working at their door on a thrifty day 5, 1, 0,
  0, 0% to 2, 4, 4, 2, 1%.
- `node tools/check/picked.mjs origin/task/K33-the-citys-people-moment-by-moment --run`: 18 of 18 projects passed, the
  tools' tests 269 passed, 20 skipped, none failed; `node tools/work/lint.mjs`: no errors.

What I found:
- The plan's houses followed its people (houses wanted = people / 5). Now the houses come from the same seeded size
  (CityPlans.HousesOf, so no city's streets or houses change) and the people from each home's household
  (CityPlans.HouseholdOf: 1, 2 or 3 at 60, 30, 10 in a hundred, the one setting HouseholdShares).
- Four cities' ground already held far fewer houses than their people (C32 laid what it could and filled them): the
  cone's Magoth 1,116 to 37, the hulks' Mahogo 1,210 to 20 (3 of its 19 workplaces have nobody), the grid's Niri,
  Magoth and Topath 91, 46, 78.
- Before, 1 to 12 workplaces in most cities had nobody (Mawas 7 of 39); now none but Mahogo's three.
- Spreading people to workplaces up to 300 m away made the giant's and the cone's days too long (13% and 15% at their
  door, the limit 10%); held to 150 m or their own workplace's distance it passes.
- Making the economy's own city size follow (180 to 450) leaves the crew richer against a smaller world: its second ship
  comes on day 94 not 104 and its share at 100 days is 9% (K28's floor 10%), so three EconomyTests fail. I left it.

Questions for the owner:
1. The economy's model cities still count 600 to 1,500 people (the crew's world, not the plan's). Shrink them to 180
   to 450 too, and accept or retune the crew's share (9% at 100 days against a floor of 10%)?
2. Mawas has 150 of 454 working at their own door, the stilt city Niras 157 of 400 (13 workplaces). Is that right, or
   should a city lay more workplaces (or take more than eight at one)?
3. Villages: the home village has 6 huts for 36 to 48 people (6 to 8 a hut), and nothing counts a village's people by
   home. Leave them, or shrink them (it changes the economy's balance and the pacing)?
4. Magoth (cone, seed 4) and Mahogo (hulks, seed 6) are now villages in size (37 and 20). Should a city whose ground
   holds few houses get more homes or another rule?
