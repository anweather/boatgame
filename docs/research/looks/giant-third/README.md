# The giant's headland: found, not told (brief 570, #1794)

From the ship the headland is layered stone now, at every distance and in every light tried. Ashore there is one place, a plain seat on the south spit, from which its folds lie together. Everything is still off: `-land-first -life-first -gravel-streams -island-plants`, and `-city-clothes` for the people.

**No Unity was here.** All pictures are the ashore bench's, with the game's own shaders. No frame was measured and nobody has walked here in the game. Titles do not say what the ground is.

| Look at | today, second round, third round, from the same eyes |
|---|---|
| `from-the-sea-noon.jpg`, `from-the-sea-low-sun.jpg` | 150, 290, 600 and 1,200 m off, late morning and with a low sun |
| `the-seat.jpg` | from the seat in the evening: second round and third, close and as wide as the eye sees |
| `round-the-bay.jpg` | the far point, the water's edge, the pontoon's end, stepping ashore, the square |
| `on-the-seats-bearing.jpg` | the one bearing that matters, by boat: outside the spit and inside the bay |
| `the-landing.jpg` | the square at half past seven, and the seat |

## Would a stranger name it at first sight?

My own eye; nobody else has been asked.

| From | |
|---|---|
| the ship, 150 to 1,200 m, noon and low sun | no: ledges and a hollow |
| the end of the pontoon | no: a stepped cliff |
| a boat outside, on the seat's own bearing | no: the spit hides the lower half |
| a boat inside the bay, 200 m off | perhaps, to a keen eye: the second place |
| the seat, looking closely | yes: brow, shut lid, cheek and a long muzzle |
| the seat, as wide as the eye sees | after a while: the head is 340 m off and small. Best in the evening |

## 1. The face is land

- **How.** I drew the features as seen from the seat and laid them from there over the ground. From the seat one looks along the slope, so a ledge 60 m long shrinks to a lid. From the sea the same ledge is seen at its full length and runs on past both ends.
- **On the head and neck the folds are 3 to 6 m deep and 9 to 12 m wide**, in the height alone. The strips, the lashes, the ear and the painted dark lines are gone, and the two great ropes over the head with them.
- **Weed and damp** lie in the folds as in any fold, and weed hangs in the gullies of the neck.
- **A fault found on the way:** the planner trimmed every slope to what loose earth can hold, even on this ground, and had dug up to 19 m out of the headland. The head is left as shaped now.

## 2. The far point

Two leaning rock stacks and a stump, of dark ledged stone, 21 m and 13 m high.

## 3. The landing square

- **What it is for:** heaps by the way up from the ships, fish on lines and a gutting board, a great beam that weighs bundles against stones, four stalls, two mats of goods, scales, coils and a boat being mended.
- **The people** have a place each at that work, so nobody stands in rows. At 11 o'clock 47 are there: 29 work, 10 buy, 5 keep a stall or the beam, 3 stand and talk.
- `-city-clothes` is merged and is on in the third round's pictures.

## 4. The teeth at the water's edge

They came from `IslandShape.Under`: a bare point of the 4 m grid said "no sand" without saying how high it lay, so the edge jumped from point to point. It says its height now and the edge is level. This holds for every city made with `-life-first`. Without that switch the shores are as they were, so that nothing changes for anybody today.

## What is not right, worst first

1. Nothing was seen or timed in Unity.
2. From the seat the head is small at the eye's normal width. A stranger may sit there and see only a hill.
3. The lid's lower edge is a little jagged: the ground's grid is 4 m and cannot draw it finer.
4. From a boat deep in the bay the folds come close to lying together too. It is off the way to the pontoon, but one may find it before landing.
5. Eight or ten of those at the landing still crouch on bare earth with nothing before them.
6. The new things on the square are not solid: one walks through the beam and the stalls.
7. The teeth's mend was looked at on this city only; the rule is the same for the others.
8. One giant island of 40 (number 6) turns its city down for a street too steep. Before, two did (20 and 38).

## For the PC

`-land-first -life-first -gravel-streams -island-plants -city-clothes`, world 1:

1. Come in from the south, by day and at evening. Does anybody say anything before landing?
2. The landing: what is it for, at first sight? Take the frame there.
3. Send somebody who does not know to the seat on the south spit, about half past five in the evening.

## Next

- Bodies for the beam, the stalls and the boards.
- A reason to walk to the seat: a path, or somebody who sits there at evening.
- The same look at the water's edge of the other eight cities.

## Checked

- **Switches off:** 20 home islands, 20 near isles and 20 great cities are what they were, to the bit (`RaisedTheSameTests`). It caught a new field in the island's recipe on the way; it is gone.
- **All 40 giant islands** laid before and after: 39 take their city, 38 did.
- **Green:** `Tests.Freshcity` (314), `Landplan` (771), `People` (186), and `WornCity`, `OneFloor` and `SleeperShown` of the islands' long tests. The rest of `Tests.Integration.Islands` was not run.
- **`Tests.Islandmaker`:** 2,555 green, five red. The same five are red on the second round's branch, run here to see: `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea`, `TheRowStandsUnderAWallBesideTheWayWithOnePegFree(90210)`, `FewStreetsSeeNoLandmarkAndTheOnesLaidStandClear(1, "cliff")`, `TonosMarketTerracesLanesAreMeasured...` and `EveryOtherPlaceIsReadAgain...("cap-landing")`.
- **New in `SleeperShownTests`:** the folds are deep and wide ground with nothing on them, the lid is in full sight from the seat, a body without folds is the ground it was, the shore's edge ends at one height, and every worker at the landing has a place of their own.
- The lint ends "no errors"; `unity-compile.mjs` compiles all 82 assemblies. No shader was touched.
- By the bench's count the dearest street view is 731 thousand triangles (747 before).

## Again

```sh
BENCH_GAME_WIND=1 BENCH_GAME_STREAMS=1 node tools/ashore-bench/bench.mjs draw 9 fresh <folder> --recipe unity/Assets/Resources/CityRecipes/giant.json --city lived --houses --plants --trodden --underfoot --clothes \
  --land-first --life-first --gravel-streams --hour 17.2 --size 1200x675 --eyes "51:-160:1.7>-255:-57:16,-314:-384:2.4>-285:-50:12"
```

`--fov 18` looks closely. Files: `IslandMaker/SleepingFolds` (the folds, the seat's place, the stains), `IslandMaker/City/SleeperKit` (stacks, seat), `IslandMaker/City/LandingUse` and `LandingKit` (the square), `City/Game/LandingWorkTold` (its people), `IslandMaker/IslandShape.Under` (the water's edge).
