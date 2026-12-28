# A great city from scratch, land first (#1792, brief 505)

**Look first:** the page on the branch `pages/fresh-city` (`index.html`; it needs a web server, nothing is online): press "Watch it grow", then walk from "The landing". Or [today's way beside this one, by day](pairs-noon.jpg) and [at dusk](pairs-evening.jpg), [corners and street ends](corners.jpg), [from above](above.jpg).

The user has said yes to this way (#1794), so this page is short: the numbers, what of today's planner can go, what I would do otherwise. All pictures are the test bench's. Nobody has seen the city in Unity, and only the chalk city is made.

## The two ways on the same worn island and harbour (seed 18)

| | today | land first |
|---|---|---|
| **worse:** retaining wall | 1,523 m | **2,392 m** |
| **worse:** triangles in a picture, mean of eight, ground left out | 454,000 | **488,000** |
| homes | 120 | 135 |
| homes over 1 m from their street's or square's edge (today aims at 2 m) | 118 | 2 |
| earth dug, raised | 901,000 and 53,000 m³ | 25,000 and 20,000 m³ |
| street steeper than 1 in 5; steeper than 1 in 2.2 | 556 m; 360 m | 177 m; 0 |
| street ends with nothing there | 3 of 7 | 0 of 6 |
| corners with nothing there | 40 of 95 | 0 of 42 |
| the core's street sides with houses on them, lanes and squares left out | 39% | 57% |
| all streets with houses on both sides; on one at least | 8%; 27% | 16%; 53% |
| from a door to water, the worst | 190 m, 2.4 min | 95 m, 1.2 min |
| from a door to the market, the worst (the middle one) | 427 m, 5.5 min (112 m) | 295 m, 3.8 min (95 m) |
| seconds to lay | 11 | 3.4 |
| code | 43 files, 8,944 lines, for nine kinds | 14 files, 2,500 lines, for one |

Almost all of today's digging is its first step, which levels the whole hill. How each was counted, how full each street is, and the town checklist: [measured.md](measured.md).

## The five points after round 1

1. **The table** is above, what is worse first.
2. **The core is full where the hill lets it be.** Hall Street has houses along 94% of one side and 78% of the other, Quay Street 76% and 48% (its seaward side is steep and wet). 92 of the 135 homes stand in the core and round its squares. Rows further out are looser. Not yet shoulder to shoulder: Chalk Row and the lower side of Lark Row are nearly empty.
3. **The faults in the pairs** are gone: nobody stands in a wall, the store has a closed base, the torn hole and the patch of grass no longer show in view 8, and where the ground drops less than a metre there is a bank of turf in place of slabs.
4. **Side streets are 3.4 m wide**, half of the 6.8 m of Quay Street and Hall Street. Stones, weeds, logs, pots and baskets lie along them. I kept chalk's flagstones: the streets of trodden earth are for the other kinds.
5. **Corners and ends** are [in one picture](corners.jpg): a well, a shrine, four street ends.

## Parts that could not be used as they are

1. **The island's shape** took no worn ground: one small opening (`IslandShape.given`, `givenWet`), off for everybody else.
2. **The street edges** were laid on earth only: the plan can now ask for them on flags (`CityPlan.wornEdges`), and chalk now says what its pots and stones are made of.
3. **The squares' shelves and today's street beds** want the finished plan first. I level the squares myself and hand over beds and walls ready made.
4. **The cut faces** came out spiked where a terrace is cut. I hold every cut with a wall.
5. The plan record (`CityPlan`), which paving, squares, houses and people read, worked without a change of meaning.

Two changes reach today's cities too: people keep out of retaining walls everywhere, and every chalk store has a closed base.

## Let go, or keep

**Could go** once every kind is made this way: those 43 files. **Keep:** the plan record, the wall, paving, squares, houses, people. Cities in saves would lie elsewhere; somebody must decide that.

## What I would do otherwise

- Decide how many homes each part of the city holds before drawing a street. I did it last, and it cured both the thin core and the empty rows.
- Look from above in every round. The bare steps between rows were plain from there and hard to see from a street.
- Count what is drawn, not what is laid: 109 pots were in the plan and none in the picture.

## Not right yet

- **The city's wall** is in the plan, but I see it in no picture. I did not find out why.
- **Nobody has been indoors**, and no body was walked through the doors. On the page, feet get along every street.
- Children's greens are bare brown earth on the bench. Some benches stand in a dip beside a lane. Palms on a chalk island, as today.
- Ragged ground at the foot of the lane walls (view 4). A few lanes and the far rows of the new town have no houses.
- The tallest terrace wall is over 5 m; nobody has judged whether that is too much.
- Only seed 18 is compared. Seed 23 is drawn as a plan, seed 7 only tested.
- Two tests fail that failed before this work, on the joined branches: `OnlyTheChalkCityIsPavedSoFar`, and `EveryStreetLiesLevelAcrossAndNoGroundStandsAboveOne` for the chalk city.

It took under three hours, the page included. The other kinds are brief 506's.

**Make it again:** `node tools/fresh-city-page/make.mjs <folder>`; pictures: `node tools/ashore-bench/bench.mjs draw 18 fresh <folder> --city lived --houses --plants --eyes f1,f2,f3,f4,f5,f6,f7,f8` (`freshtoday` for today's way; `fw`, `fs`, `fa` to `fe` for corners and ends).
