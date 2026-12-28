# The last city kinds (#1794, brief 510)

**[All of it on one sheet](all-of-it.jpg)**: two cities and six towns, each its grey plan and three views at eye height. **[What of the old planner still has a reader](old-planner.md)**, file by file.

All pictures are the bench's. Nobody has seen any of this in Unity.

## The cliff city as a cliff (part A)

**[From a boat, 300 m and 100 m out, by day and at dusk](cliff-from-the-sea.jpg)**, [its sheet](cliff-sheet.jpg), [beside today's](cliff-pairs.jpg), [down over the rail of the highest gallery](cliff-over-the-rail.jpg).

| | before | now |
|---|---|---|
| the face | 0.92 up for 1 along, green | 1.75 up for 1 along, bare white rock, 74 to 94 m high |
| homes higher than 15 m | not measured | 97 in 100 |
| the homes span | 31 m of height | 77 m |
| galleries one over another before the landing | not measured | 5 |
| face between the lowest and highest gallery left as bare rock | not measured | 66 in 100 |
| homes | 197 of 198 | 190 of 198 |
| islands of 40 the game can use | 3 | 31 |

- **The ground first.** Behind a foot of some 24 m the rock goes up steeper than anything grows on. It is white with the birds and darker where water runs down. No turf is painted on it, neither on the ledges nor in the gullies.
- **Galleries lie by height, not by distance:** one every 13.5 m, each kept level round the face. No home stands lower than 13 m. On the foot are the landing, the market and the works.
- **Stairs** are cut slantwise from ledge to ledge, as long as their climb asks for. The old rule laid a lane straight up between two rows, which here would be a ladder.
- **What stopped the other islands:** nearly all had no shore broad enough for the yard's slip. The face steps back in a cove every 180 m now, with a beach before it. After that it was stairs too steep, and stairs that began in the middle of a street and left a step of a metre at its edge.
- **The islands still refused:** on most of them the yard finds a cove but no lane to it; on the others a deep valley cuts some galleries off, or leaves too few homes.

- **The cuts from a boat** were one flat grey beside the warm slopes. From 150 m on a cut in living rock is drawn as its beds now, each 2.6 m high and leaning back a little so that it takes the light as the slopes do, the lowest dark and damp all along a ledge; and the rock's own tone is warmer, near and far. No more is painted farther out: it is one to five plain boxes where there was one. Built walls of the other kinds are as they were.

**The sharp pale wedges beside the pier** ([chalk and cliff, mended](no-more-wedges.jpg), below left the cliff city before) had three causes, all in the ground and not in the pier: ground of the landing's height left standing in front of its own wall; ground levelled for houses out over the beach before the landing, with no wall under it; and no wall at all where the ground before it lay near the water's height. All three are mended for every kind, and a test holds it for chalk, cliff and cone.

**Not right yet:**
- Palms stand on the foot and a few on the top in these pictures; that was the bench's fault and not the game's (see part C).

## The towns round every city (part B)

**[Six towns at eye height](towns-at-eye-height.jpg)**, [their grey plans](towns-grey-plans.jpg), [the same six in the game's worlds, from above](towns-in-the-world.jpg).

A town is a small recipe laid over its city's own: `Resources/TownRecipes/<city>-<word>.json` says only what differs. It has two or three districts and 42 to 46 homes, narrower streets than its city, and a reason. The planner looks for that reason on the city's own island, no nearer than 90 m to a house of the city, lays a road from the city to it and on past it, and then does what it does for a city.

| Town | Of | Its reason | From the city's market, in its world | Homes |
|---|---|---|---|---|
| Withyford | chalk, world 1 | the road crosses a stream | 295 m | 44 asked |
| Whitepit | chalk, world 1 | a face of stone, cut into a white pit | 432 m | 44 asked |
| Blacksand | cone, world 1 | a second shore that takes boats | 530 m | 46 asked |
| Glassface | cone, world 1 | the same as Whitepit, in black glass, its market a flight of steps | 338 m | 42 asked |
| Crabwater | stilt, world 26 | a channel through the flats, its market round a pool | 269 m | 44 asked |
| Rootend | stilt, world 26 | the boards end and firm ground begins | 352 m | 42 asked |

- **Behind `-land-first`** they are there with their cities. Without the switch nothing is read or laid.
- **What one takes to make:** the planner lays one in half a second to a second; its sheet of twelve pictures takes 50 to 95 s. The six recipes were written together; 14 minutes later the first was a sheet worth showing, and all six were after 24, new rules for the quarry and the firm ground included.
- **The table of checks** is the cities' own, with the reason in place of the view from the sea: `node tools/cities/make-city.mjs chalk --town ford`. On the bench's islands all is ok but one line: in Crabwater 4 of 269 people stand inside a house. They cut a corner between two streets. It was not mended.
- **Two things the world showed and the bench did not:** the land grown behind a city buried Crabwater's channel and stood like a crater's rim round Glassface; it begins behind the farthest town now. And the chalk city's bank and ditch ran round its towns too; it is the city's alone again.
- **`TownPlans`, the old planner of towns, is asked by no part of the game,** only by the text tool `core/Islands city`. The villages one meets on a city's island today are laid by `HinterlandVillages`, and they stay.

**Not right yet:**
- **Withyford** finds room for 34 of its 44 homes on the bench's island.
- **Time:** the island of the chalk city takes 10.5 s the first time on this machine, the cone's 10.3 s. Two towns are in that, but how much of it is theirs was not measured.
- **Stilt, from far off:** land is drawn where sea will be, or the other way round, on 12 hectares; it was 5 before the land behind was moved.
- Only the chalk, cone and stilt cities have towns. The others need their recipes, two each.

## The giant's city (part C)

**[Its sheet](giant-sheet.jpg)**, [eight pairs beside today's](giant-pairs.jpg). What the place is, a player should find out alone, so this page says only how it is built.

| | today's | now |
|---|---|---|
| the ground | terraced, with cuts and grey walls up to a house high | not touched: the ground given to the game is the land as it lies, to the millimetre (a test holds it) |
| streets | broad earth roads, stairs of stone slabs | one walk along the ridge, and from it a rope street every 22 m down both sides, a great rope along each edge, poles to step on where it climbs |
| houses | on levelled plots | on lashed posts, each with a pad under it, over the highest of the ground beneath |
| the market | on a flat place inland | round the well, for that is where the water comes up |
| ships | a jetty | the kit's floating pontoon, which is its yard too |
| homes | not counted | 232 of 238 asked |

- **The land** is a shape the game already had, on its test ground. It is a class of its own now (`SleepingBody`), the test ground takes it from there and has not changed, and a recipe asks for it with `land.body`. Every seed turns it another way and some mirror it.
- **The place first:** the market at the well, the great house at the highest end, the better houses where the ground is warm underfoot, racks and pens low on the wet side, the landing on the deep shore nearest the well.
- **A new way to level ground: not at all** (`ground.by: ropes`). The planner measures its rows as it does for every city, and when every house has its place it gives the ground back.
- **The clock:** from the empty recipe to a first sheet, the new rules included, 5 minutes; to the sheet above, 30. A sheet takes 40 s.
- **The table of checks is all ok.** Of 16 islands tried under the game's wind the game can use all 16.
- **In the game's world** (`-land-first`) worlds 1 and 26 have it. No land is grown behind it, as is done for other cities, and no mine is dug there.
- **One test was changed, not only added:** no two kinds may have a market of the same shape, and this one is round, as the bone city's is. It has a building in its middle and the other has none; the test now counts that as part of the shape.

**Not right yet:**
- The benches at street corners are the common stone ones; the kit has a hung board to sit on that would suit.
- The ropes have no collider: one walks through them. In Unity they want a step's height.
- Pictures taken on the bench until today showed palms and boulders that the game does not put on a made island (the bench had left a default in). It is mended; the cliff's and the towns' pictures above still show them.
- The cracks in the ground, which its test ground draws finely, are not in the game's ground shader.

## What was run, and what is red

Every test project of the core was run on this branch, but one in part: of `Tests.Integration.Islands`, which takes more memory than this machine has, the fifteen classes on islands, cities, plants and paths (its other classes, on homes, songs and weather, were not). `unity-compile` says all 79 assemblies compile; the lint says no errors. **What these three parts changed is green.**

**No island moved without the switch:** the prints of the islands of seeds 1 to 20 are the kept ones, and the sixty prints of `RaisedTheSameTests` (homes, isles, great cities) equal, one by one, those the branch gave before this work.

Red here, and red already on `feature/more-city-kinds` (4dc73a14a), where each was run again; none was touched:

| Test | What it says |
|---|---|
| `RaisedTheSameTests` | 51 of its 60 kept prints are old |
| `CityBuildingsTests`, two | the salt city's market has no inside; its raker's hut reaches out of its plot |
| `EveryWallAndRoofShowsItsStuff` | salt and stilt |
| `ALooksColourIsItsPaintingsMean`, `APlaceIsOneLineInOneFile`, `NoMakerOfAVillageOrAQuarterNamesAGroundsType` | a painting's mean colour; the peak's place in the list |
| `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` | one spot |
| `FewStreetsSeeNoLandmark...`, cliff | today's planner: 18 in 100, 15 allowed |
| `TonosMarketTerracesLanes...` | today's planner: 78 in 100 fronted, 80 wanted |
| `EveryOtherPlaceIsReadAgain...`, `cap-landing` | the kept town is 64 MB, 60 allowed |
| `TheRowStandsUnderAWall...`, seed 90210 | a wall 1.0 m high behind the row, 1.2 asked |
| `ABuildHoldsFortyFormsOfTheSeasPixels` | 80 forms |
| the tools' own, three | the kite page's rules, shaders compiled twice, a page with no door in `see.mjs` |

The checks that a named path is there (`doc-paths`, `tool-paths`) are red alone for paths other branches named; none of them is in a file of this work.

Red since the ships' branch was merged in: `EveryVillagesDrawnMeshIsTheOneKept`, all seven villages. That branch draws long thin poles with fewer sides, on purpose, and the prints were not taken again. Somebody should look at one village before they are.

## What is left

The curator's answer (`510-answer.md`, 1ef12fd95) asks for five things. The grey cuts are mended and the old planner's readers are listed. These three were not begun, for the eight hours were over:

1. **One branch of it all for the PC, `batch/land-first`.** Tried without writing anything: `develop` (e5db268bb) and `batch/cities-joined` (7933234a6) go together clean; this branch meets each in one file, `tools/work/inside-known.txt`; and `feature/ships-in-the-world` (6f4d1562b) meets this branch in six: `E1794/Program.cs`, the bench's `Laid/Program.cs`, `HulksFirstInPlay.cs`, `CityPlot.cs` (a field each on one line), `FirstIslands.cs` and `chosen.txt` (write it again with `E1794 -- choices 1 26`). The long part is after it: the kept prints that the table above calls old, each taken again with its reason, and the seven villages' looked at first.
2. **The pink lanterns in the ships' city** at night; the kit means red-gold.
3. **The page for the PC,** `docs/work/land-first-in-the-world.md`, all kinds in one table.
