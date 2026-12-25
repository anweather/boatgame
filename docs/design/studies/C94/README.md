# C94: narrow streets, 8, 6 and 3 m, the plan's rules mended at those widths

The user, 2026-11-30: "Narrow to 8/6/3", and keep Rik's slip; 2026-12-01, of the eleven long tests the narrower streets
broke: "Fix the 11 at 8/6/3". The widths stay; each failure is mended in the plan at them, or, where the test held a
number of the old plan, restated. No street was widened.

"Before" is `integrate/core-waiting-2026-11-29` (C95's grown islands, C97's places, streets 12, 8 and 4 m); "after" is
this branch. The pictures are `dotnet run --project core/Islands -c Release -- above 1:bone 13:bone --png
docs/design/studies/C94 <before|after>` (C84's tool: the whole plan at a cell a pixel, and 120 m round the middle of the
built ground, the market and the wall's first gate at four pixels a cell; major roads palest, the places blue).

| Picture | Before | After |
|---|---|---|
| Rik whole | [before](bone-seed1-before.png) | [after](bone-seed1-after.png) |
| Rik's market | [before](bone-seed1-before-market.png) | [after](bone-seed1-after-market.png) |
| Rik's middle | [before](bone-seed1-before-middle.png) | [after](bone-seed1-after-middle.png) |
| Rik's gate | [before](bone-seed1-before-gate.png) | [after](bone-seed1-after-gate.png) |
| Mawas whole | [before](bone-seed13-before.png) | [after](bone-seed13-after.png) |
| Mawas's market | [before](bone-seed13-before-market.png) | [after](bone-seed13-after-market.png) |
| Mawas's middle | [before](bone-seed13-before-middle.png) | [after](bone-seed13-after-middle.png) |
| Mawas's gate | [before](bone-seed13-before-gate.png) | [after](bone-seed13-after-gate.png) |

## The great cities, before and after

From `city <seed> <which>` and `above` (widths laid; seen across the middle, before 12.0 / 7.8 / 3.8, after 7.8 to
8.0 / 5.8 / 2.8). Homes are rib houses and kelp huts (the poor houses) laid; the slip is the spine slip.

| City | | widths by rank (m) | homes wanted (poor) | homes laid (kelp huts) | rib hall | spine slip | major / minor / lane (m) | works absent |
|---|---|---|---|---|---|---|---|---|
| Rik | before | 12 / 8 / 4 | 223 (56) | 223 (56) | yes | yes | 1818 / 7527 / 8265 | none |
| Rik | after | 8 / 6 / 3 | 223 (56) | 224 (56) | yes | yes | 1583 / 7892 / 6438 | none |
| Mawas | before | 12 / 8 / 4 | 295 (74) | 295 (74) | yes | yes | 1642 / 3484 / 7160 | none |
| Mawas | after | 8 / 6 / 3 | 295 (74) | 295 (74) | yes | yes | 1497 / 2953 / 8099 | none |
| Perinen | before | 12 / 8 / 4 | 292 (73) | 263 (73) | yes | yes | 1002 / 7935 / 8054 | bone garden |
| Perinen | after | 8 / 6 / 3 | 292 (73) | 292 (73) | yes | yes | 994 / 8397 / 9536 | bone garden |
| Woval | before | 12 / 8 / 4 | 191 (48) | 191 (47) | yes | yes | 1681 / 6762 / 4563 | none |
| Woval | after | 8 / 6 / 3 | 191 (48) | 191 (48) | yes | yes | 1675 / 7237 / 4911 | none |
| Nelo | before | 12 / 8 / 4 | 139 (35) | 139 (34) | yes | yes | 1072 / 4326 / 4524 | none |
| Nelo | after | 8 / 6 / 3 | 139 (35) | 139 (34) | yes | yes | 1142 / 4550 / 4073 | none |

## The eleven, and how each was mended

1. **Rik: a quay landing on no street** (`EveryCityHasALongQuay...`). The plan broke it: the street beds (C88) cut a rib
   back to its terrace's edge and the landing on its end was left at the stair's foot. Mended: a landing on the part cut
   away, on no other street, moves to the stair's head (its bollards stay at the water; `StreetBeds.Undo` puts it back).
2. **Mawas: the rib hall fronts no street** (`EveryPlotFronts...`) and 3. **is off the main roads** (`TheMajorRoads...`).
   The plan: `CityJoins.Mend` cut San Street, the main road to the rib hall, 10 m back to mitre with Ril Street. Mended:
   the end of a main road that reaches the great building is not moved by the mend (`ReachesTheGreat`).
4. **Mawas: a lane dead end 120.15 m long** (`NoDeadEnd...`, limit 120 m, a rule in metres). The plan: the mend
   stretched Toki Lane's joined end. Mended: after the mend a dead end over `DeadEndMost` is cut back at its free end.
5. **Rik: the wall runs along the shore 9.3 m off the water** (`EachEndTowardTheShore...`) and 6. **a tower down
   terraces** (`OnlyAnEndWithNoOtherWay...`). The plan: the narrower city's outline ended the south-west run where the
   only way found ran 62 m down four terraces along the shore. Mended: a way whose last stretch runs along the water is
   not taken (the test's own measure, `CityWalls.AlongTheShore`); that end now has a cliff-top tower, as at 12 m.
7. **Mawas: a play green on the wrong side of the wall** (`TheOpenPlotsAndPlayGreens...`). The plan: the wall left the
   west row of homes outside and not outlying, C97's `OffTheWall` laid those homes again inside, and their green stayed
   out there alone. Mended: such a green is taken off with its homes (Mawas 5 greens after, 6 before).
8. **Mawas: a way round everything** (`InTheBoneAndChalkCitiesNobodyIsInTheSea...`, 4 walks stuck). The crowd: Kath
   Street now ends 4.5 m inside the wall; a field hand's place, spread 5 m round that end, fell outside it, and the way
   round through a far gate was beyond the search. Mended: a place across the wall from its spot is taken at the spot,
   and no stand is claimed across the wall from where it is wanted (`CityCrowd.AcrossTheWall`).
9. **Mawas: the 300 nearest at noon** (`ACallForTheThreeHundredNearest...`). The test held an old plan's number: 338
   people shown within 400 m of the market at noon before, 289 after (425 and 426 in all). Restated: the call's reach
   400 m to 450 m (341 within it), the cap of 300 and the cost limit unchanged.
10. **Mawas: the rib hall's evening at 21:00** (`...TheDayEndsSpread...`). The test held an old plan's number: 15 at
    21:00 (11 sitting, 4 walking) before, 11 (10 sitting, 1 walking) after; 8 at 19:00 both. Restated 15 to 11, the
    test's own history line carried on.
11. **Woval: Vita and Zen Ribs not level across** (`EveryStreetLiesLevelAcross...`, 17 and 53 points up to 0.77 m).
    The plan: each rib's very last piece fell 6 and 11 m in about 2 m onto the street below, off a terrace's face.
    Mended: C88's rule (a rib ends at its terrace's edge with a stair) applies where a street's last piece drops so, not
    only on the waterfront. Woval's ground above a street 116 points to 46, all on held waterfront streets.

A twelfth, in the plain set: `CityMajorsTests.TheMeasureFindsARoadLaidInsideAnother...` laid its made road 8 m off
another; the measure counts one within the two half widths, 12 m at 12 m roads and 8 m now. Restated to
`CityLayouts.MajorHalf` (4 m) off, so it follows the width.
