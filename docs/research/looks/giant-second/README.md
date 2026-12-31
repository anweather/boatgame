# The giant's city as good as the others (brief 560, #1794, #1807)

**In the second play build (`stack/play-full-speed-2`) the face and the tail are left out:** the lid, mouth, nostril, ear, folds, the knobs of the back and the standing fluke, and their dark lines in the ground's colour. From the sea they were a drawing on the hill; brief 570 makes them of the land itself. The rest of this is in.

The weakest of the nine cities had a bare brown hump for a first sight, four dark blocks for an old tree, and nothing between its huts. All of it is new now, and the bird cliff's roads with it. Everything is still off: `-land-first -life-first -gravel-streams -island-plants`.

**No Unity was here.** All pictures are the ashore bench's, with the game's own shaders. No frame was measured and nobody has walked here in the game. Picture titles do not say what the ground is.

| Look at | today on the left, now on the right, from the same eyes |
|---|---|
| `from-the-sea.jpg` | five views from the water; the first is what a crew sees coming in |
| `ashore.jpg` | the quay, the market, the walk to the great house, the old thicket, the square, between the houses, a lane |
| `beside-chalk-and-volcano.jpg` | chalk, volcano, giant: first sight and quay, from the eyes each city's recipe gives |
| `bird-cliff.jpg` | the road over the brow and the bent thorn |
| `after-dusk.jpg`, `volcano.jpg` | the market and the gate with lamps lit; the ohia wood from the sea |

By my eye none of the giant's 12 pairs is worse than today.

## 1. The ground and what grows on it

| The guide says | Now |
|---|---|
| grey hide, not brown | the ground is grey and creased; the yellow sand at the waterline is dark crust |
| thickets 1 to 4 m high | leafy bushes, and nine old thickets 8 to 10 m high, with twisted stems |
| a back of weed | locks of weed hang down the steep neck and the far side, where bright green blots were |
| all is hung or lashed | 458 things between the houses: washing, weed and fish on lines, scales drying, hammocks, nets over bundles, coils, goats, swings |
| great ropes from flank to flank | seven, 2.1 km in all, with a pearl lamp every 19 m, so the lights lie in long bands by night |

People tie knotted cords, lamps and cloths to the old thickets. No line or rack stands on a street, in a wall or before a door.

## 2. The first sight

The face lay toward the quay all along, but nothing showed it. It has a closed eye now, 68 m long with lashes, a mouth, a nostril, an ear, folds at the neck, and a tail that stands up at the far end. A test holds that the eye is in sight from 150, 300 and 600 m off the quay.

At the quay one walks under a gate of two leaning poles with a great knot, cords and two lamps. Stalls and drying fish stand round the square.

## 3. The bird cliff

The steep road to the thorn was a sign of something worse. In all nine islands tried, the road over the brow was cut 10 to 54 m deep into the hill, because it was only allowed a cart's slope.

- **The road** follows the land now, with steps where a cart cannot go. On eight of the nine; island 5 keeps its cart road and its cut of 10 m.
- **Island 1:** the thorn road climbs 20 in 100 (45 before), 194 homes (181 before). **Island 2:** 20 in 100 (81 before), all doors reached (15 were not).
- **The thorn's square** was a black stone ring hanging 3 m up in the air. The planner knows fine heights only within 300 m of the city and guessed beyond. It asks the land now, and the thorn stands on open turf.

## 4. The rest

- **Triangles.** The mushroom and bone cities were never over. The count added furniture twice. Counted once, the dearest view has 839 and 809 thousand of 900. No plant of theirs was thinned. The meter is mended, with a test.
- **The giant** went from 684 to about 845 thousand. My first try had about 1,280, so what hangs there is drawn with fewer faces. The face itself keeps its full form at any distance.
- **The ohia** far off is green now: fewer of its far leaves carry flowers.

## What is not right, worst first

1. Nothing was seen or timed in Unity. The giant's city takes 0.2 to 0.8 s longer to lay, in plain sums.
2. The great ropes are solid and a metre thick. Every street passes through a gap, but off the streets one has to walk round.
3. The lines, racks and goats are not solid: one walks through them.
4. On cliff island 4, 17 doors cannot be reached now, though all could before. The game turns such an island down. The islands it hands out were chosen again and are the same.
5. The waterline still has teeth when seen close, though grey on grey now.
6. The huts themselves are as they were, and the quay's square is still a plain patch of earth.
7. The goats stand still, the spout at dawn is not there, and the eye never opens.
8. No gannets sit on the bird cliff's ledges.

## For the PC

`-land-first -life-first -gravel-streams -island-plants`, world 1:

1. **Giant:** come in by boat from the south. When do you see what it is? Then the gate, the market, and up to the great house. Take the frame in the market.
2. **By night:** do the lamps lie in bands over the back from the sea?
3. **Bird cliff:** climb Fowlers' Way over the brow to the thorn.

## Next

- The goats alive, the spout at dawn, the eye that opens once a day. The hand-made landing has the rules for the last two (`GiantBreath`).
- The hand-made landing's houses in place of the plain huts.

## Checked

- **Switches off:** 20 home islands, 20 near isles and 20 great cities are what they were, to the bit (`RaisedTheSameTests`, long ones too). It caught two new fields in the city's plan on the way; they are gone.
- **Whole projects green:** `Tests.Freshcity`, `Landplan`, `Look`, `Leaves`, `Kit`, `Citykind`, `Hulkcity`, `Materials`.
- **`Tests.Islandmaker`:** 2,286 green, two red. The same two are red on `stack/life-and-gravel` without this work, run here to see: `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` and `TheRowStandsUnderAWallBesideTheWayWithOnePegFree(90210)`.
- **`Tests.Integration.Islands`:** not run whole. Eleven classes that touch cities, plants and floors are green.
- `Landplan`, `Look`, `Leaves`, `Kit`, `Citykind`, `Hulkcity`, `Islandmaker` and `Materials` ran before the last small changes to the giant's parts, which none of their tests ask about. The rest ran on the final code, but for five of the eleven classes and the two-worlds test.
- New: `SleeperShownTests` (6), the cliff's road on three islands, and the weight of a city.
- The lint ends "no errors"; `unity-compile.mjs` compiles all 79 assemblies.

## Again

```sh
BENCH_GAME_WIND=1 BENCH_GAME_STREAMS=1 node tools/ashore-bench/bench.mjs draw 9 fresh <folder> --recipe unity/Assets/Resources/CityRecipes/giant.json --city lived --houses --plants --trodden --underfoot \
  --land-first --life-first --gravel-streams --hour 11 --size 1600x900 --eyes "f1,f2,f3,-300:-330:2.5>-285:-40:25,520:-330:3>380:-150:14"
```

Files: `City/Look/SleeperShown` (where it all lies), `IslandMaker/City/SleeperKit` (the parts), `Look/IslandPlantShapesHide` (the plants), `FreshCity/LifeOnAHide` and `LandPlan/PlantRulesLivingKinds` (where they grow), `FreshCity/MainWays` and `Levelled` (the roads).
