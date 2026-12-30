# Life and gravel on one ground (brief 550, #1807, #1819)

What grew on an island before its city, and clear streams over gravel, now stand together on every city made land first. Both are still off: `-land-first -life-first -gravel-streams -island-plants`.

**No Unity was here.** All pictures are the ashore bench's, made with the game's own shaders. No frame was measured and nobody has walked here in the game.

| Look at | today on the left, now on the right, from the same eyes |
|---|---|
| `cone.jpg` | the volcano: the square under the ohia, a stream over black stones, plots, the road |
| `cliff.jpg` | the bird cliff: its road and fields over the brow |
| `chalk.jpg` | Whitepit's oak, a stream, plots |
| `stilt.jpg`, `bone.jpg`, `salt.jpg`, `caps.jpg`, `giant.jpg` | the other five |

By my eye none of the 26 pairs is worse than today. The giant gains least.

## What is right

- **Streams.** Five of the eight cities have one inland: volcano, bones, bird cliff, mushrooms and chalk. Each has its ground's own stones: black on the volcano, pale by the bones, grey limestone at the cliff, brown by the mushrooms. The stilt, salt and giant cities have none, so nothing changes there.
- **Beds stay bare.** With life first, nothing takes root in the water or on the gravel close beside it.
- **The volcano's trees.** The ohia was a 3 m bush drawn three times too large, so it changed to its coarse far form while one stood near it. It is a tree of its own now, with drawn leaves and small red flowers. Near the eye it has 1,484 triangles, far off 44; an oak has about the same.
- **The fern by the road** had flat plates for fronds. They are feathered now, near the eye. The salt and stilt cities' square palms gain by the same change. **This one shows without any switch.**
- **Fields are whole plots** with straight sides, one crop to a plot, a footpath inside the edge, and no boulders laid in them.
- **The two weak towns** have two places each that lie where they do because of what grew:

| Town | Places |
|---|---|
| Crabwater | a square round a mangrove left for its bees; Hive Walk goes to the thickest mangroves, by the monkeys' crossing |
| Whitepit | a square under the one oak spared when the wood was cut; Wedge Lane, new, goes to the oak wood |

- **The bird cliff.** Its fields lay at the foot of the face, though its road is said to climb to the turf. They lie over the brow now. Fowlers' Way follows the puffins' lane, and a second road goes on to the bent thorn. Six places answer the life, where four did. It has 191 homes (188 before this round, 198 with no life).

## The merge

The life's three commits were put on the gravel branch. The settled dirt is out: its switch, tests, tools and pictures. One thing of it is kept, a stream's bed as a ground where nothing grows, for the mangroves' creeks need it. The commits of the dirt are in the branch's history, but not its code.

`Land.shader`: **no line was changed**, by the merge or after it. No other shader either.

## What is not right, worst first

1. Nothing was seen or timed in Unity.
2. On cliff islands 1 and 2 the road to the thorn climbs too steeply for a cart (45 and 81 in 100), and on island 2 fifteen doors cannot be reached. The game turns such an island down; the ones it hands out were chosen again.
3. A plot's colour still fades into the next over 4 m, for the ground is coloured every 4 m. The path and hedge on the edge hide most of it.
4. The giant's old thicket is still dark blocks, and no gannets sit in the cliff's gaps.
5. The mushroom and bone cities drew more triangles in their dearest view than the sheets allow. That was so before and was not worked on.
6. Far off, an ohia in flower turns orange brown.
7. What the gravel's own report names still holds: creases where a bed drops, and the change past 300 m was not looked at while moving.

## For the PC

```
-land-first -life-first -gravel-streams -island-plants
```

1. **Volcano:** walk from the market up to the square under the ohia, then along the stream. Is the tree whole at 25 m, where it changes form? Take the frame here, with and without the last three words.
2. **Bird cliff:** climb Fowlers' Way over the brow to the fields and the thorn.
3. **Chalk:** look over the plots from the hill, then walk to Whitepit.

## Checked

All 54 core test projects were run. Two tests are red, and both are red without this work too (seen on the gravel branch alone): `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` and `TheRowStandsUnderAWallBesideTheWayWithOnePegFree(90210)`.

- The run found four faults of this round, all mended and their tests run again: the ohia was missing from a table of leaves; its leaf sheet from a test's list; the feathered fronds cost too much in two pieces; and a new empty field changed the fingerprint of islands with every switch off.
- `Tests.Integration.Islands` does not fit in this machine's memory as one run. It was run again a class at a time, its long tests with it: all 112 classes are green. The one thing not finished is the long test of `TheWholeVoyageTests` (a crew alone and a slow one, worlds 1 to 4), which did not end in 25 minutes; its other nine tests pass.
- After those last small mends only the tests they touch were run again, not all 54 projects.
- With every switch off, 20 great cities and 20 near isles are what they were, to the bit (`RaisedTheSameTests`).
- `LifeAndGravelTests` is new (16 tests): two places a town, the bird cliff, whole plots, each ground's stones, bare beds.
- The lint ends "no errors"; `unity-compile.mjs` compiles all 79 assemblies.
- The wait for the volcano city in plain sums, second run: 10.4 s without life, 11.1 s with.

## Again

```sh
BENCH_GAME_WIND=1 BENCH_GAME_STREAMS=1 node tools/ashore-bench/bench.mjs draw 15 fresh <folder> --recipe unity/Assets/Resources/CityRecipes/cone.json --city lived --houses --plants --trodden --underfoot \
  --land-first --life-first --gravel-streams --hour 11 --size 1600x900 --eyes "-640.9:-107.1:1.7>-646.6:-84.6:1.8,run0:60:4:1.7:12"
dotnet run --project core/Experiments/E1792 -c Release -- life-kind <folder> <city>
dotnet run --project core/Experiments/E1794 -c Release -- choices 1 12 26
```

`BENCH_TOWNS=quarry` or `channel` lays the town too. Without the two switches it is today's city.
