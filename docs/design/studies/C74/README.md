# C74: no street keeps over a third of one house form after the cliff houses come off

`CityHouseFormsTests.NoTwoOfOneFormAndHandSideBySideAndNoFormMoreThanAThirdOfAStreet` failed on the base
(`origin/task/K39-people-on-time`): Perinen (bone, seed 3), Kenos Lane, 3 of 6 houses low end-on.

## Why

Not a house built again: C67's `CityLayouts.OffCliffs` took a double house (7.6 m) off Kenos Lane because a
later street had banked its ground into a cliff, so the lane went from 7 houses (3 of one form allowed) to 6
(2 allowed). Running `HouseForms.Balance` after `OffCliffs` would not mend it: five of the six plots are 5 m wide and
only two forms (low end-on, loft) are 5 m wide, so at most four of them can keep the rule; one plot has to change its
width. Giving the house to the open plots would lose a home: Perinen is short of its wanted houses (289 of 292), so
its only open plots are the shallow-form ones `CityOpenTests` forbids building on.

## What was done

After `OffCliffs` takes its houses, each street it took one from is checked (`CityLayouts.FormsAgain`): while one
form is over a third of it, one of that form's houses (the farthest from the market first, never a yard home) is laid
**wider** for another form that keeps the rule (`Widen`): grown into the room on either side, either hand, standing as
any plot (`CityWork.Fits`), off a cliff, its door step out of the sea's reach, no furniture in it or its doorway, off
the wall, and no two of one form and hand side by side. Only where no wider form fits is the house given to the open
plots (`CityOpen.Open`), and the city then builds as many again on open plots by the form rule. Also found: Nelo
(bone, seed 15) had the same fault, unseen because the test stops at the first city that fails.

## The 37 cities before and after

`households`, `citytable` and `plots` over the 36 of `FurnishingTool.Chosen` and seed 1's bone city (Rik), before
(`origin/task/K39-people-on-time`) and after, compared line by line: 35 the same in every column.

| city | homes | people | plots by width before | after |
|---|---|---|---|---|
| Perinen (bone, 3) | 289, unchanged | 419, unchanged | 144 at 5.0, 59 at 7.6, 86 at 9.0 | 143 at 5.0, 59 at 7.6, 87 at 9.0 (a low end-on laid side-on) |
| Nelo (bone, 15) | 139, unchanged | 215, unchanged | 80 at 5.0, 25 at 7.6, 34 at 9.0 | 79 at 5.0, 26 at 7.6, 34 at 9.0 (a low end-on laid double) |

Nelo's `households` row moves one worker from the big works by the water to the other workplaces (117 and 58 to 116
and 59): the widened house's door stands about a metre along the street from before, which changes a walk.

## Merged over K39 and C67 (the PC, 2026-11-29)

On the integrate branch C67's sweep runs inside the house rounds (before `HouseForms.Balance`), then K39's yard rows,
then the end sweep. `FormsAgain` runs in the end sweep, on the streets it took a house from. There the end sweep takes
no house from any of the four bone cities (Perinen, Woval, Mawas, Nelo: 0 streets each), so nothing is laid wider:
the house-forms long test passes with or without `FormsAgain`, and `households` prints the same table before and
after the merge. `FormsAgain` stays as the guard for a city whose last sweep does take a house.
