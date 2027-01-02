# The islands' plan

## As a module (R25)

- **Is:** `Boat.LandPlan` (R18), below.
- **Faces:** `IIslandSource` (`IslandSource`: the island maker's islands handed in), `HomeLane`, `GroundHere` (`IGroundHere`: the world's seed, the land's height, the island there, whether the land near is raised; answered by whoever raises the islands, the land's `Islands`; none: the first world, no ground). **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `Boat.Leaves`, `Boat.Climate`, `Boat.Paths` (C172: the worn paths' lines; its `.asmdef`, held to `tools/work/modules.txt` by the lint).
- **Shaders:** none (the ground's layers are drawn by the look's `GroundLayers.hlsl`). **Tests:** `core/Tests.Landplan/` (`GroundLayersTests`, `MadeLooksTests`, `HomeLanePlaceTests` and `ForestLandingWayTests` hold plain rules on made-up ground; `MadeIslandsOutlineSeenTests`, `MadeLookTests`, `ForestIslandTests`, `InlandPlantTests` and `StrewnTests` in `core/Tests.Integration.Islands/`, T141), with `SeededIslands` (a seed's islands, `core/Tests/SeededIslands.cs`, T141); `BeachPlantTests`, `FallsShapeTests`, `ForestIslandTests`, `ForestTreeTests`, `InlandPlantTests`, `IslandTests`, `MadeIslandsBackgroundTests`, `OldShrineTests`, `PathEverySeedTests` and `StrewnTests` were the Editor's too until #1548; none in Unity. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; the quick scripted run's hash when an island moves. The rest of this file is its detail and its gotchas.

`Boat.LandPlan` (R18): where the islands, their paths, rocks, trees and plants are, as plain sums of the seed, with no
Unity object and nothing of the game above it; what the sea, the sky, the far field, the shapes and the land may know of
the land. It references only `Boat.World` and `Boat.Paths` (and `Boat.Analyzers`); the core compiles it as the `landplan` module.

- `IsleFileGround` (I21): the valley isle's ground read from its file (`unity/Assets/StreamingAssets/ValleyIsle/`), an
  `IMadeGround` (`../../../../docs/islands-and-land.md`, "The valley isle's file"); placed by I22 (D55): `IslandPlan.MakeValley`,
  `ValleyCentre` (12,250 m at 315 degrees from home's middle), `IslandWorld.ValleyGround`, `Valley(seed)`, `HandMade(seed)`
  (the hand-made islands and the valley's place, the one avoid list for `IslandLayout.All`), `CrowdsValley`; `ValleyIsleTests`.
- The Evening Door's place (#1625, D64): `EveningDoorPlace` (`../World/`), `MakeEveningDoor`, `CrowdsEveningDoor`,
  `IslandWorld.EveningDoorGround` and `EveningDoor(seed)`, kept clear in `HandMade` with its fairway; `../../../../docs/islands-and-land.md`.
- **The three cities' places** (D67, proposed; `ThreeCities/`, behind `-three-cities near` or `far`, off): `ThreeSites` finds the peak, the hollow and the deep
  a place in the world it is handed (`ThreeWorld`: islands as circles, cities, kept places, lanes) and changes none of it; `ThreeSeen` answers whether the
  peak, the smoke or the lamps are seen from here now; every distance is in `ThreeNumbers`. The game's side is `../City/Game/ThreeCities`. All four run in
  the browser. **Nothing is raised yet:** whoever raises the peak takes away the island `ThreeSite.insteadOf` names, if any.
  `dotnet run --project core/Islands -c Release -- three-sites rule 200`; `docs/design/studies/three-cities-have-a-place/README.md`.
- What is laid on an island and handed in with its ground (`ILaidLand`, `IslandPlan.laid`): trodden ground, bare places, and palms where
  they were planted (`Palms` null: its wild ones grow as ever); with `IWorkedLand` the fine skin's areas over its pads (`GroundStep`).
- The near isle's place (#1571, D61): `IslandPlan.NearIsleCentre` (7,400 m at 335 degrees from home's middle), `MakeNearIsle`,
  `CrowdsNearIsle`, `IslandWorld.NearIsleGround`, `NearIsle(seed)`, its place in `HandMade` with the valley's; `NearIslePlaceTests`
  (seeds 1 to 20, 1 to 60 long).
- **The deep** (briefs 316 and 361, behind `-the-deep`, off; laid and drawn by `../City/Game/Deep`): `Deep/`, the first quarter of the city under the sea: `DeepRock` (the reef's edge as a solid), `DeepCurrents`, `DeepHome`, `DeepHull`,
  `DeepTown` (the plan, with what lies beyond it, `away`, and the hung bells of air), `DeepField` (all of it asked fast), `DeepWalk`, `DeepLight`, `DeepWater` (the water's numbers, for the
  shaders and the page both: `node tools/deep-page/numbers.mjs` after a change); `DeepMade`, the one maker, for the game's kept file and the page; `DeepSight` (what sees what), `DeepSolid`, `DeepSwim`,
  `DeepBreath`, `DeepRescue` (a body there; the page runs these very files: `node tools/deep-page/rules.mjs`), `DeepSpot` (open water off the map's isles), `DeepRide` (the bell's way down and up), `DeepSunReach` (how deep the sun reaches);
  `docs/design/studies/city-from-ground/quarters/deep/`, `tools/deep-page/`.
- **Rock that breaks** (#1661, tried and not yet in play: nothing in the game calls it): `RockKind` (a rock by its numbers), `RockTree`
  (beds and cracks as a tree of cuts, each leaf a convex block), `WornRock`, `RockFalls`, `RockBreaking`, `RockSettling`, `RockSkin`
  (the drawn skin, scars flat, over any `IRockBody`; where its faces meet is `SkinCorner`, `BrokenSkin`'s too), `RockColumns` (#1660: standing, fanned or rayed basalt columns in drums), `ConvexRock`, `RockClearance`, `RockNoise`; `docs/research/experiments/1661-cliffs-that-break/`.
- **Broken cliffs** (#1660, behind `-broken-cliffs`, off; raised and drawn by `../Land/Raising/BrokenCliffsStep`): `BrokenCliffs` (from an island's drawn
  grid, a set of walls and the kept rounds: the grid's `hole`, rock or air at any place, `Top`), `BrokenSkin` (with `BrokenSkinRim`, how it fills the squares left out to their very edge: `GroundWholeTests`, and `islands ground-whole` over any seeds, 451; the skin a chunk at a
  time at any grid, `FlatFaces` merging it), `CliffStones`, `WallPiece` and `WallSets` (`StreamingAssets/Cliffs/<rock>.walls`),
  `WallMaking` (makes a wall by the falling), `BrokenCliffsSwitch`. The height map never moves. **Gotchas:** the sums that decide rock or
  air use only + - x / and square roots, so every machine agrees; keep sines out of them. A change to them changes `KeptDigest` in
  `core/Tests.Landplan/BrokenCliffsTests`. What is spared: `../MadeIslands/CliffsKept`. Costs:
  `dotnet run --project core/Islands -c Release -- broken-cliffs <walls> <seed:key>`; pictures and the rest:
  `docs/research/experiments/1660-cliffs-of-the-islands/`, and `1660-cliffs-rock-two/` for the second round. `CliffFoot` pours the
  heap and `HeapStone` makes it stones; `CliffTrees.Now` says where a tree on the rim is now (some have fallen: draw them from it);
  `CliffTide` gives the wet band and the weed. `WallSets.Of(folder, "columns")` is the basalt set cut into columns, `granite` peels in
  shells (`WallCut`). A `Seen` made with `broad` (grids of 2 m and more) leaves columns out.
- **The ground at a cliff's foot** (597, `-cliff-feet`, off; `CliffFeetSwitch`, `IslandWorld.CliffFeet`, `BrokenCliffs.feet`): the shards were `HeapStone`'s flat tipped plates, and low turf bared a triangle at a time (`RimTurf`). With the switch
  the heap is one soft slope (`BrokenCliffs.Soft`, its cones joined round in `CliffFoot`), each corner's `way.a` how far up the heap it lies, painted by the dot in `../Land/Shaders/CliffFeet.hlsl`; `CliffStones.Block` lays the blocks,
  `CliffBlocks` draws them worn or rounded (a foot meets the plain shape), `LedgePlants` sets ferns and bushes. **Gotchas:** beside a worn gorge it stays off, for the gorge's paint reads `way.a` for its own; a stone asked for on far
  chunks makes the finest `Hold` under it, seconds before the island stands, so `FeetFrom` keeps all but the greatest out. `docs/research/looks/cliff-feet/README.md`; eyes and counts: `tools/ashore-bench/README.md`, "`foot`".
- **Broken cliffs in play** (#1660): `CliffKey` (a chunk: 32 cells of 4, 2, 1 or 0.5 m, eight in one of the next coarser), `CliffStream` (which is
  drawn and solid from where the eye is, one piece of work a frame), `CliffPiece` (a chunk as drawn: skin made light by `LightSkin`, looks,
  curtain, stones, and `Core`, the dark inside), `CliffOpen` (how open a place lies), `CliffSolid` and `CliffFeet` (what is met; whoever is left
  in rock lifted out), `CliffPacked`, `FarGround` (the far grid round the hole), `CliffLook` (colours), `CliffsHanded` (asks the island's rock and
  what to spare; `../MadeIslands/CliffsAnswered` answers). `IslandPlan.Standing(xz)` is the top as broken, `Height` the height map's.
  Asked through `IBrokenRock` (`IslandCliffs`, `DoorCliffs`) and `RockChunks` (`CliffChunks`, `DoorChunks`), so both rocks stream alike; `RockFade`
  is the half second of dots a change of fineness takes. `CliffHold` leaves out what has no hold.
  The 2 m rock comes in the nearest first and the finer beside it (#1827), but never before `CliffsLater.Settled`: until the second look for hollows is over the rock still changes. What is solid is made once before that look too (`TakeFirst`), or one falls through the ground for the minutes it takes in a great city; each block's own piece takes its place in one step, and whoever it buries is set on top (`CliffFeet.Buried`). What an island's making costs by step: `islands island-sums`; `docs/research/speed/islands-made-faster/README.md`.
- **The rock quickly** (#1708): what `BrokenCliffs` does before the island stands is counted, so keep it so. How deep a place lies is worked out a
  block of 32 m at a time (`MakeBlock`, `FathomBrick`: bricks of 3 by 3 by 3 points, each asking only the faces that can be nearest; a block is made
  once whoever asks, `Kept`), all of them first and side by side (`FathomAll`); a `Seen` keeps the column last asked (`Column`), so ask down a column,
  not across. Only the 4 m rock is made with the island; the 2 m rock and all solids come after it stands (`../Land/Raising/CliffsLater`).
- **Long sums kept in files** (#1708): `WorkKept` (what a file is of: the game's code, the switches that shape a world, the world's options, what the
  sum was given) over `RockKept` (reading and writing them, 512 MB at most, the one longest not visited out first): the broken rock, the grown home's ground, palms and shares
  (`HomePlanted`), an island's planting (`IslandPlanting.Kept`); since brief 655 what the sun meets first of the village (`SunStretchesKept`), home's hill path (`HillPathKept`), home's rock from
  near (`Land/Raising/CliffsLaterKept`), the picture of the sand (`Look/LandingSandPacked`) and the people's moves for the crowd (`City/Game/CrowdBakesKept`). In play in `IslandCache/rock` beside the game (the Editor's in `Builds/island-cache/rock`),
  written once the island stands; `-no-island-cache` leaves them out; none in the tests. **Gotcha:** a sum kept so must be given everything it reads
  that is not code: add it to its print. **With a build:** the first start of a new version makes them all, so ship them: start the build itself once with
  the switches its players get, wait half a minute after the islands stand, and put what is then in `IslandCache/rock` into the build's own
  `StreamingAssets/IslandCache` (`RockKept.Shipped`); each platform's build its own, for the code's print differs. **Mono is what the game runs on:** time with it too
  (`dotnet publish core/Islands -c Release -r linux-x64 --self-contained -p:UseMonoRuntime=true -o core/Islands/bin/mono`), it is two to four times slower. Numbers and proof: `dotnet run --project core/Islands -c Release -- start-cost home kept <folder>`,
  `core/Tests.Integration.Islands/StartsQuicklyTests` (every stone where it was; memory, blocks and time within a tenth).
- **No stone in the air** (#1660): `RockHold` (which cubes of a box are held: rock all the way down, or the heart of the mass; what juts out is
  followed from its tip and breaks where the section can no longer carry it), `CliffHold` (that asked of an island a tile at a time, one a fineness,
  2 m first, then 1 m, then 0.5 m; `BrokenCliffs.Hold(cell)`), `StoneRest` (a loose stone tipped to rest on three places, for the Door's file),
  `CliffStones` (an island's stones sunk till their middle stands between the corners that touch), `SkinBed` (the first top under a place).
  **Gotchas:** `BrokenCliffs.At` is the rock before anything fell: ask `Top`, `Hold(cell).Stands` or the skin. A way or site over a hollow is
  propped (`KeptRound.propped`); a tree over one lets go, and `CliffTrees.Now` says it stands lower or is `Gone`. One fineness asks the next, so
  nothing in `CliffHold` may hold a thread's scratch array while it asks for rock. `NoHeap` is a mark, not a height: never blend it (`LaidBetween`).
  Proof: `core/Tests.Landplan/NoStoneInTheAirTests` (two headlands
  and seed 1 plain, 2 to 20 long), `RockHoldTests`; numbers and pictures `core/Experiments/E1660Stands`.
- **What waits is held packed** (649): the second look at the rock (`BrokenCliffsWedged`) waits as `HollowsChoked.Packed`, a tenth of the walk it came from. **Gotcha:** a function handed on holds every local that any function
  written beside it uses, so make it in a small static method of its own (`BrokenCliffs.Waiting`, `BrokenCliffsStep.BareAt`), or it keeps whole tables alive. Work on the rock outside an island's making (`CliffsLater`)
  counts itself as making, or `CliffHold`'s scratch, 10 MB a thread, stays. `core/Tests.Integration.Islands/LetGoOnceItStandsTests`; who holds what: `docs/research/speed/what-is-held/`.
- **Cliffs in layers** (#1660, `-cliffs-in-layers` beside `-broken-cliffs`, both on for everybody, D66; `CliffLayersSwitch.On`): `StoneLayers` (which layer a place lies in, which column, block or plate, how far its
  front stands back) by a `LayerPage`, one a kind of rock; `BrokenCliffs` asks it in place of the walls made beforehand when handed a page (`Laid`, `Front`, `LayerSlope`; only ever cuts
  back, never past the old ground). Which island has which page: `../MadeIslands/CliffsKept.PageOf`; no page keeps the blocks. **Gotchas:** `../Land/Shaders/RockLayers.hlsl`
  counts by the same sums: change both. `LayerBreak.Buttresses` (sandstone) has its joints through every layer (`ButtressAt`, clefts and geos only across the face, `BrokenCliffs.IntoTheFace`; soft beds and narrow clefts left out of the broad rock and painted there): what is thinner than `ThinnestFin` beside a cleft goes with it, or it hangs. What decides whether a whole block stands must not change within the block, or its overhang breaks into a comb. A page with a `growth` (the geode) grows that on one ledge in five, not the island's own ground, and keeps its brow bare (`BrokenCliffs.OnTheBrow`, `RimTurf`). Proof `core/Tests.Landplan/StoneLayersTests`;
  tool `core/Experiments/E1660Flows`; pages and pictures `docs/research/experiments/1660-every-cliff-in-flows/`.
- **No columns** (618, `-no-columns`, off; `NoColumnsSwitch`): each `LayerPage` gives way to the same rock in leaning masses (`WithoutColumns`, `RockMasses`, `SplitRock`): the place nearest a strewn seed in a slanting frame is a mass, some are split again,
  each stands back, turns and tips by its own; `bedded` (sandstone) lets the lesser ones lie in the page's own beds. `../Land/Shaders/RockMasses.hlsl` (`_ROCK_MASSES`) counts the same: change both. **Gotchas:** the nose and the gully are asked once a mass, or its face is curved and will not be made light (`slack`); a triangle count under today's is a test (`RockMassesTests`). `node tools/ashore-bench/plumb.mjs` measures every kind. `docs/research/looks/no-columns/README.md`. Since 636: ask `Rocky` when only rock or air is wanted (the same answer as `At`, without its record); stone laid after the rock fell is spared by `CliffHold.NotLaidSince`; `RockCosts` times the pieces and prints them, so a quickening is held to the bit. `docs/research/looks/no-columns-second/README.md`. Since 656: `RockyUp` answers a stretch of a column (`AStretchOfAColumnIsRockWhereItsPlacesAre` holds it to `Rocky`); under a way the rock is held by the ground there, not by the way's height (`HoldsShallow`), and does not fall (`UnderAWay`); the second look walks whole chunks as they are stood on, on whole metres, and looks again wherever it laid a stone (`WedgeInMasses`). `docs/research/looks/no-columns-joined/README.md`.
- **The way in to the city in the cave** (brief 314; in the game behind `-hollow-ways`, below): `Hollow/`, a cave as a net of passages worn into rock (`PassageNet`, `PassageRock`, `HollowWayIn`), a simple body in it (`PassageBody`); its page runs the same files.
  Keep them turnable (`docs/work/one-set-of-rules.md`). `../../../../../docs/design/studies/hollow-way-in/README.md`.
- **The black river** (brief 333; in the game behind `-hollow-ways`, below): `Hollow/BlackRiver` lays a river into the way in's rock; `RiverRun` is its current, `RiverRaft` the raft on it, `RiverCrew` the hands, `RiverPilot` a crew that knows the way. **Gotchas:** a passage with `flow` is
  a river, its points' `deep` the water over their floor; a hall with `skyFrom` is open above and to the west. `../../../../../docs/design/studies/black-river/README.md`.
- **The two ways in the game** (brief 372, `-hollow-ways`, off): `Hollow/HollowWays` joins their rock to the city's and turns the ways' metres into the hall's; `ICaveRock` is what a body asks of rock, answered by the sums (`PassageRock`) or by the triangles the game collides with (`PassageShape`);
  `WaysHere` is their water and air for the sea and the wind (`Faces/CavesHere`), `RiverHands` a bare hand and the mast against rock, `DarkWalk` where the sailor goes by the cave's rules (`Play/SailorCave.cs`). What the river wears (`WornPassage.flow`, `CaveHall.river`) and what the way in wears are different sums in one `PassageRock`: change one and the other's page stays as it is.
  Laid by `City/Game/Hollow/Ways*.cs`. `unity/docs/dark-places.md`, "The two ways in"; `docs/design/studies/hollow-ways-in-the-game/README.md`.
- **The worn gorge** (#203, behind `-worn-gorges`, off): `Gorge/`, a rock worked out as it is asked for and streamed as the cliffs are (`GorgeRock`, `IBrokenRock`); the bridge's rule
  `RopeBridge`. `GorgeWornTests` walks it from the sea to the bridge. **Gotchas:** only + - x / and roots in `GorgeSolid`; the deep pool lies under the bridge (`LowerHalf`), or who falls lands on
  stones; `Drawn` is the old cut's ground. `../../../../../docs/design/studies/worn-gorge/README.md`.
- **Worn rock is light** (#1770, `shut` only): `CliffPieceWorn` holds how far each fineness may stray and what is taken before the last thinning (what one stands on, the dark inside); `SkinSeams` leaves the same points out on both sides of a seam. After changing either run `WornGorgeWholeTests`, its long ones too: a seam that parts is bare ground.
- **Nobody is held by the rock** (brief 601): once worked out, `BrokenCliffs` walks its own metre cubes, every floor one over another (`BrokenCliffsChoked`, `HollowsChoked`), and
  heaps fallen stone against the lowest lip of whatever one could drop into and not leave (`ChokedPockets`, kept with the rock; the Valley Island's are first told by hand, `ChokedClefts`). A cleft under a metre wide is finer than it
  sees. After a change to the rock's rules: `dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/home`, and the slow set `core/Tests.Integration.Holds`.
- **The second look for hollows** (brief 619): `BrokenCliffs.LookAgain` (`BrokenCliffsWedged`) walks the near skin with the player's own measures (`WalkedColumns`, the check's too) wherever
  `HollowsChoked.Doubts` leaves one, and lays `WedgedStones`. It takes seconds, so `CliffsLater` asks it once the island stands, never the making (`StartsQuicklyTests` holds time and memory); whoever
  works a rock out by hand (`WornValleyTried.KeepRock`) calls it before `Worked()`. An `IBrokenRock` that wraps another hands it on (`ILooksAgain`), or its hollows stay.
  In the rock without columns it walks each doubt on four settings of its columns (679); what the three extra ones find is mended only if it holds on columns twice as fine too. The look sees the rock's loose stones too, for a boulder can shut the way out (728): it lays them in a copy of its own (`AmongItsStones`), afresh after each stone it wedges, and lets that go, so what the game lays later lies on the rock as it ended and is the same for a player whose rock came from a file. Whether a spot holds hangs on where the columns fall. `noplaceholds why <world>/<key> <x:z>` says what makes a spot hold, `second <world>/<key>` what the look costs.
- **The same for every player** (728): each player's machine makes the island for itself, so no number may hang on how many threads did it. A loop's pieces write only their own row; what is gathered in any order is sorted before it is used. `core/Tests.Integration.Holds/SameForEveryPlayerTests` makes whole islands by one, two and all threads;
  `noplaceholds print <threads> <world>/<key>` says each part's print, `DOTNET_PROCESSOR_COUNT` the machine. **Gotcha:** a class in a struct that tests compare needs its own `Equals` (`CragTold`), or two equal rocks count as different.
- **Water beside a fall** (728): a stream's level reaches 3 m past its banks (`RiverLand.Run`); where the pool under a fall has cut that ground lower (`CutDown`) it ends, or metres of water stand there with nothing to hold them. `WaterByAFallTests`.
- **The second look in a great city** (719): the rock is laid lower under streets (`Land/Raising/StreetsOverRock`), so there are hollows beside and under them, and a wall or a street may shut what is a way out in the bare rock. With worn streets the look is handed what the city
  stands there with (`StandsOnRock`: the streets' skin, and `../City/Game/CityStands`, laid as the city lays itself, through `IslandPlan.town` and `MadeIslands.TownStands`), walks it as solid, and calls nothing surely out that lies under a street or at a wall's foot (`StandsOnRock.Bars`). **Gotcha:** a new solid of a city
  that can shut a way goes into `CityStands` too; whoever raises a city by hand fills `MadeIslands.TownStands`, or its pits stay. It costs about as much again (world 4's cone, the greatest, 31 to 109 s of work, after the island stands). There it lays no stone in a hollow that is cut off by its widest square (it would be guessing, and made traps of its own), and takes slits and hollows that only just seem shut for real ones (`Asked.slitsToo`, `comesAnywhere`). Never lower the rock otherwise to mend one pit: every other city's rock moves with it.
- **The way out of a crater** (brief 708, rock without columns): `BrokenCliffsCrater` finds where the ground closes round a basin over 6 m deep with no gentle slope out (`Basins`, the height map's own watershed), and before the second look goes over the rest lays one
  ledge from its broadest low place, the lake, over the rim (`CraterWay`, half a metre a step at most; `WedgedStones`, slabs about 3 m thick; `WaysOut`). The second look may lay no stone higher than the ledge on it (`shelved`), or it shuts it. **Gotchas:** fallen stone over the old ground is drawn as
  a heap (`WedgedOver`), before 708 it was lost; stone lies only in the rock's hole. What the metre cubes call surely out is not sure under a roof of rock (`HollowsChoked.Doubts`, `roofsDoubted`). Tests: `CraterWayTests`, `VolcanoesHoldNobodyTests` (twenty, long). `noplaceholds sweep all <answers> --part 1/4 --most 3` asks every island, a line each, and goes on where it stopped; `wayall` shows a crater's ledges.
  A ledge is walked by itself as soon as it lies (`LedgeWalk`, 716); one that cannot be walked is taken away again and a wider one tried, and the first that can is the only one. **Gotcha:** stone can rise into a block no rock was in. `IslandCliffs.LookAgain` lists such blocks (`BlocksSinceStonesFell`, `RockChunks.Add`) and
  `CliffsLater` makes them last; a block not listed is neither drawn nor stood on, though the second look itself, which works out its own blocks, walks on it. `noplaceholds ledges <world>/<key>` shows each ledge, blocks not listed and every spot over nothing.
- **The cliff city's own rock** (662, `-city-rock`, off; needs `-broken-cliffs -cliffs-in-layers`): the face of the birds' mountain (`IslandMaker/SeaFace`) is `LayerPage.PaleBeds`, in pale stone (its hue
  `RockMasses.red` and `blue`, its ledges `LayerPage.floor`). `heldEdges`: the rock is held up to the ground along the whole edge of its hole (`Rims`), and leaves out every square of a street's finer ground (`StreetsOverRock.Covered`), which
  is always drawn. The steep ground that stays wears the same paint by the same function (`../Land/Shaders/RockFaced.hlsl`, `LAND_FACED`, only on that island's copy of the material, `../Land/Raising/FaceShown`). Test: `CityRockTests`.
  **Its great faces** (670, `RockMasses.Faced`, `hollow` over 0): layers go in pairs, an even one a hollow, the odd one over it a plain face (`StoneLayers.Edge`, `LayerEdge` in `RockLayers.hlsl`: change both; the hollow's least share must stay over half of `uneven`, or a layer turns inside out). `planed` and `evened`: the rock is laid
  behind a planed copy of the heights, so ribs thinner than twice `planed` are gone; `heights` itself never moves. Heaps slump (`CliffFoot.Slumped`, `Slump`) or they stand as slabs where the rock before them was planed. Streaks, ivy and the heap's paint are the `faced` branches of `RockMasses.hlsl`; what grows is `FaceGrowth`. Points of its skin that stand out alone are drawn back (`BrokenSkinBlunt`), never at an open edge or one falls through. `docs/research/looks/cliff-city-rock-second/README.md`, `cliff-city-rock-third/`.
- **Real heaps** (692, 712, `-real-heaps`, on for a player, `-not real-heaps` without; where it is on `-cliff-feet` is not laid; a block as drawn is `HeapShapes`, what its corner tells the paint `CliffPiece.OfBlock`, the paint `HeapBlock.hlsl`; `HeapsSwitch`, asked once as `BrokenCliffs.stoned`): under every broken cliff the heap is grit and soil (`CliffPiece.Grit`, painted by `../Land/Shaders/HeapGrit.hlsl`, `_HEAP_GRIT`) with blocks on it: great ones by `CliffStones`, middling by `HeapBlocks`
  (solid as part of the skin), small by `CliffStones.Gravel`; where the wall broke last (`Tumbled`) the old jumble under them. `BrokenCliffsRested` fills the steps between a heap's parts. `SkinShards` flattens lone facets in roofs. **Gotchas:** let a heap spill forward, never sink (it drains caves into the sea); whatever lowers `under` must leave ground
  that is not cut alone, or turf is taken for rock; the valley then reads `rock-heaps.bin` (E1770 `worn-rock <folder> -real-heaps` after a change to the rules). Proof `HeapBlocksTests`, `CityRockTests`; tool `core/Experiments/E692`. `docs/research/looks/the-heap-at-the-foot/README.md`.
- **The hole's edge shut** (#1770, on worn land): `BrokenCliffs` given `shut` opens squares as far as the rock is truly cut, fallen or let go (`BrokenCliffsOpened`), but at a cliff's foot holds the rock up to the ground instead (`Rims`; opened there it is a trench in the lawn), paints what lies flush with the old ground as ground (`RimTurf.LieOnTheOldGround`), takes only real cliffs, and is drawn coarser from nearer (`CliffChunks.WornWithin`). **Gotcha:** a look straight down cannot see a bank left undrawn under the turf's edge:
  ask `core/Islands/EdgesWhole` (`WornGorgeWholeTests`). Today's land has such banks still.
- **Old scars and fresh ones** (#1661): `FreshScars` (which stretches of an island's cliffs are fresh, one in `OneIn` at most, found from the plan before the heap is
  poured; `BrokenCliffs.scars`, `DoorRock.scars`, `IBrokenRock.Scars`), `FreshScar` (one: its stepped hollow `Bite` in whole numbers, its bare heap `Heaped`, its
  strewn blocks), `ScarFalls` (what comes down and when, by the world's clock alone; where a stone is at any moment), `LedgePlants` (bushes on the old steps).
  Every other scar is old: `CliffPiece.LookOf` hands the painter 255 for fresh and nearly nothing for old. **Gotcha:** the clock is cut in slots
  so that any step gives the same falls; a new kind of fall must keep that (`FreshScarTests.TheSameHoweverTheClockIsStepped`). Played by `../Meteor/ScarsInPlay`.
  A change to `FreshScars` moves the Door's too: make `rock.bin` again.
- **The Evening Door's rock** (#1660, behind `-evening-door-rock`, off): `DoorRock` (its file, `StreamingAssets/EveningDoor/rock.bin`, made by
  `core/Experiments/E1660Door`), `DoorCliffs` (the hole, the ground tucked under, tops, ledges, feet), `LooseStones`, `DoorRockHanded`, `DoorRockSwitch`. All its rock is one basalt in lava flows, `LavaFlows` (which flow a
  place lies in, how far up it, how far it has weathered back), their columns `RockColumns` (the arch's legs, each flow's bays, the mass's sheaves),
  painted by the same sums in `Land/Shaders/RockColumns.hlsl`: change both, and make `rock.bin` again. `LedgePlants.On(DoorRock)`: what grows on its steps.
  What moves before it (`CliffBirds`, `BlownFalls`, drawn by `../Land/Raising/CliffAirStep`) and the bed the surf reads at its foot (`RockShoals`) are made from `rock.bin` as it is.
  **Gotcha:** `StandsAt` under the arch is the sea's bed; `TopAt` there without a height to ask from is the arch's top.
  **Gotcha:** an undercut wall lies far below its own column's ground, so a chunk's list looks at the lowest ground within the cut's reach.
- **The plank walk** (brief 700; in the game by 703, `-plank-walks`, off): `PlankWalk/`, a way of boards on beams along any sheer sea cliff, laid in metres along, up and out from a `PlankLine` on whatever rock it is handed (`IPlankRock`: `PlankHeightRock` the height map,
  `PlankAskedRock` the broken cliffs); `PlankSolid` is what a body meets, `PlankSites` which cliffs can hold one. **Gotchas:** boards lie in bays that end on one beam, or the gaps pinch shut round a bend; lay it on the broken rock (`PlankSites.Onto`), not on the heights. The page runs these files:
  `node tools/plank-walk-page/make.mjs`, `play.mjs` walks it; `dotnet run --project core/Islands -c Release -- plank-rock 1:537067584`; `docs/design/places/plank-walk/README.md`.
  In the game: `PlankPlaces` which islands (found by `islands plank-places <world>`), `PlankHewn` the walk fitted to the island's rock as that is worked out, `PlankStair` the stair up from the sea, `PlankEdge` the edge and `PlankBell` the bell; raised, drawn and heard by `../Land/Raising/PlankWalkStep`, the hand on the chain is `../Play/SailorOnPlanks`.
  **Gotchas:** anything laid here changes the rock cut for it: run `PlankOnIslandsTests`, find the failing places anew, and raise `PlankPlaces.Made` so that no kept island is read. The places stand only on the land of `-old-land` and the rock of `-no-columns`.
- **Shapes cut out of the broken rock** (703): `RockCuts`. Hand an `IRockHewn` to `BrokenCliffs`; it gets the worked-out rock and gives back shapes (`IRockShape`: a box and how deep a place lies in it), and those are air in the skin, underfoot and in what holds. Ask the rock as it was before by a `Seen { Unhewn = true }`.
  **Gotcha:** a room under 2 m wide closes up in the 1 m rock one stands on.
- **Falling water** (#1707): `FallingWater`, `FallPlace`, `FallingHanded`; `../../../../docs/islands-and-land.md`, "Falling water in strands".
- `IslandPlan`, `IslandSource` (the island maker's islands handed in, `IIslandSource`), `HillPath`, `IslandRocks`,
  `ForestTrees`, `BeachPlants`, `InlandPlants`: the islands and what grows and lies on them
  (`../../../../docs/islands-and-land.md`).
- What each of those is made of: `HillPathFound` and `HillPathSearch` (the path found), `RockLump`, `RockWeathering`, `RockGround` (a rock, its wear, the ground that
  holds it), `ForestLaying` (the forest's trees laid), `InlandRoom` and `PlantBuckets` (where a plant may stand), `ShrinePictures`; and beside `CliffFace`: `CliffJoints`,
  `CliffCollapse`, `CliffPlatform`, `CliffDistance`.
- `IslandWorld` (R30, the glossary's islands' world): the context that owns what `IslandPlan` kept in statics before
  it: the source and `SourceAlone`, the focus and `FocusSeed`, the counts (`Changes`, `Making`), the generation options
  (`IslandOptions`: rocks, beach plants and inland plants hidden; `-no-rocks` sets the current world's), the inland
  plants' stands (`Keep`, `Drop`, `DenseAt`), and the kept home, wreck, forest and valley islands, a seed at a time, at most
  `SeedsKept` (16) seeds, the oldest let go first, all by `Forget()`. `IslandPlan`'s statics (`Source`, `Focus`, `Home`,
  `For`, `Near` ...), `InlandPlants.Keep`/`Drop`/`DenseAt` and the builds without options (`BeachPlants.Build`,
  `InlandPlants.Build`, `IslandRocks.Build`) read `IslandWorld.Current`; `IslandWorld.Use(world)` puts another in its
  place and hands back the one before. A world's kept islands are its own, shared by all who ask it: change none;
  `IslandPlan.MakeKeptHome`, `MakeWreck(seed, home)`, `MakeForest(seed, home)` and `OfSquare` hand a caller a fresh one to
  change. `MadeIslands.Use(world)` installs the made islands in a world (the current by default) and reads its focus and
  counts; `MadeIslands.Stop(world)`. Two worlds side by side give the same islands apart (`core/Tests.Landplan/IslandWorldTests`),
  and `IslandSeedsTests` holds seeds 1 to 20 to a kept fingerprint each (the plan's islands, home's and the wreck cay's
  ground, rocks and plants, the island maker's layout, the made islands near home), seed 1 in the plain set, all 20 long and in every batch's regression test (T149; about 2 min on 4 cores).
- **R30's numbers** (a 4-core cloud machine, 2026-12-03): the state the module held in statics went from 16 (`IslandPlan`'s
  source, alone, focus, focus seed, two counters, three caches and their lock; `InlandPlants`' stands; three hidden
  switches; `HomeLane`'s two) to 3 (`IslandWorld`'s current, `HomeLane`'s two). Seeds 1 to 20 gave the fingerprints taken
  on the old code. Island making's cost, two runs each before and after: home's ground 190, 197 and 190, 193 ms; the
  forest island's 34, 44 and 34, 35; the slowest beach plants 84, 87 and 84, 86; inland 37, 35 and 35, 36; seed 1's trees
  113, 118 and 114, 119 (2.92 and 2.95, 2.83 times the reference loop); `IslandPlan.Near` 3 km round home 1.39 to 1.46 us
  a call and 1.34.
- **Asked only of what lies near** (chore/faster-raising): four plain helpers leave out work without changing an answer.
  `LineRuns` (a stream's line in runs of 12 segments with their boxes: `GrownHome.Nearest`, `Valley`), `WithinReach`
  (stems, wrack, crowns and washing-up places by the 8 m cells their reach touches), `HeightBlocks` and
  `Laying.CellsBetween` (a plant's search passes by blocks of ground with no height it could stand at) and `LandLook`'s
  bounds (`NeverGreenUnder`, `AlwaysGreenOver`, `NeverBareFrom`, `HighWaterLowest`, `HighWaterHighest`: change them with
  the sums they bound). Each skips only what surely fails, with a slack over a float's error, and never changes the order
  what is left is tried in. `GrownHome.HoldTheTops` keeps the peaks' places: call it again if the axes turn.
  `core/Tests.Integration.Islands/RaisedTheSameTests` holds the home island, a made island and a great city of seeds 1 to
  20, raised whole, to a digest each (seed 1's island plain, the rest long).
  Seed 1 on a 4-core cloud machine in .NET, before and after (medians of three): the home island raised 7.8 and 5.1 s,
  three made islands 4.6 and 2.7 s, the bone city 21.2 and 14.2 s, the giant's 12.1 and 5.1 s. Mono not measured.
- **Still static:** `HomeLane`'s found lanes and finder (registered as the game loads), and the read-only tables
  (`HillPathFound.Grades` and the like, `IslandPlan.LogAngles`).
- `GrownHome` (C151): the home island grown, one island with the village on its east point and today's hills the
  ridge's foothills, a ridge of about 300 m with two tops, a saddle and buttresses toward the dock, a hanging valley and its
  falls, three winding valleys, their streams and deltas, the reef, the lagoon and the island flora study's zones by
  height, wetness and slope (`GrownZone`, `Zone`, `Wetness`); today's ground kept bit for bit only on the kept pieces
  (`kept`, `KeptPiece`, `KeptWeight`: the village's ground and beach, the dock, the reef's gap and its sides, the first
  crossing, the wreck cay and the lanes and places the game's own runs use). It is the
  only home there is (#1023): `IslandWorld.Home` hands `IslandPlan.MakeHome`, whose `Grown`
  answers `Shape`, whose `centre` and `half` are the grown island's and whose `GridStep` (3 m) keeps the drawn grid on
  the kept ground's points. `IslandPlan.MakeKeptHome` makes the small island it was grown from, only for that kept ground (`Grown.old`: its shape,
  path and palms) and for lifting saves made before C174 (`HomeLift`). **One shape for every seed** (C154): the ridge's numbers, its heading (`Eastward`),
  the face it turns to the dock (`FacedFrom`), its noise, its weather side and its streams are seed 1's (`Shaped`; the
  streams laid once on seed 1 and handed to every other seed, each bed sunk under that seed's own ground), so a seed
  moves only its kept ground and the reef's breaks; a kept lane that runs into today's island on a seed is not kept
  there (`Sailable`), so no lane cuts a channel through the ridge. **Its extent** (C154, `IslandPlan.Extent`,
  `IslandExtent`): what reads "this island" (the swell's lee, the breeze, the whirlpools, the colony, the far reach,
  the chart, the plant zones, the sea cliffs, `UnderTheReef`) reads the extent, today's fields on every island but the
  grown home, whose extent is its true middle, ellipse, reef reach and peak (`ExtentAt`, `Highest`, `HighestAt`); its
  `radius`, `peak` and `reefAt` stay today's for the kept ground. Tests `GrownExtentTests` and a `GrownHome*Tests` in
  each reader's project; `GrownHomeEverySeedTests` and `GrownExtentEverySeedTests` (long) take seeds 1 to 20. Tests `core/Tests.Landplan/GrownHomeTests.cs`; pictures `home-island <folder> [seed]`
  (`core/Islands/HomeIslandTool.cs`, the panoramas `HomePanorama.cs`), `docs/design/studies/island-sizes/home/`, with what
  the PC must do to swap it in (`swap.md`).
- `HomePlaces` (#1555, the glossary's home's places): the grown home's five minor sites, each found once on the shape every
  seed has (`GrownHome.OnTheShapedSeed`, about 1 s the first time) and kept in the island's own frame (`HomePlace.local`), so
  a moved island carries them; `sights` (the islands the cairn points to) and `starEye` are the seed's own. **Off by
  default:** `IslandOptions.homePlaces` (`WithHomePlaces`) with the grown home gives `IslandPlan.Places`, else null and
  nothing changes. What grows and lies there is taken out **after** it is laid (`OffThePlaces`, in `GrownForest.Place`,
  `IslandRocks.Build`, the palms' and plants' steps), never refused as it is laid: a refusal would let a neighbour in and
  shift the tables elsewhere. The trees before the pole star go too (`InTheStarsWay`). The trodden ground (`TroddenAt`) is
  **not** in `IslandPlan.WornPaths`: one near map over places 1.3 km apart would coarsen the hill path's cell from 0.33 m to
  over 1 m, so each place wants a near map of its own. Built by `../Land/HomePlaceRecipes`; tests
  `core/Tests.Landplan/HomePlacesTests`, `core/Tests.Integration.Islands/HomePlacesBuiltTests`,
  `core/Tests.Measure/HomePlacesWalkTests`; pictures `home-places <folder>`, `docs/design/studies/home-places/`.
- `HomeLift` (C160): a save made on the other home shape, lifted onto the ground it loads on. `HomeLift.For(seed,
  madeGrown, world)` is null on the shape the save was made on (nothing moves); else `Onto(at)` lifts a place to
  `Clear` (0.5 m) above the ground now where that ground rose more than `Rose` (5 cm) above the ground it was made on
  and the place is under it, and never moves a place on the kept ground (`OnKeptGround`, `GrownHome.KeptBy`). Read by
  the menu's load (`../Play/CLAUDE.md`, save version 25); tests `core/Tests.Integration.Save/OldSavesOnTheGrownHomeTests.cs`.
- `Laying` (C155, the glossary's dressing's anchor): every grid and ray that lays what stands on an island (`PalmGroves`,
  `IslandRocks` with its headland boulders and the stones by the path, `BeachPlants` and its wash-up spots,
  `InlandPlants`, the look's `ShoreFlora`, `GardenFlora` and `FallenPalms`, the life's reef patches, the land's
  `Strewn.Edge` and `Places`, and the noise of `GroundLayers`) is counted from `IslandPlan.Anchor` and `AnchorHalf`, and
  reads the ground in that frame to the bit (`Laying.Ground`, `Normal`, `Layers`), its rays inward from `RaysFrom`
  4 m a step (`Laying.Inward`, `RaysBeyond` more for the grown home). Every plan's anchor is its centre but the grown
  home's, which is today's middle and half: its cells are today's (the kept ground's first, then the rest of today's
  square, then the cells beyond it, numbered on), each cap is `Laying.Most` (the cap times `GrownHome.LandShare`, its
  land over today's), and what a table hands back is in the plan's own frame as before. The kept ground's palms,
  plants, rocks, patches and wash-up places are today's (`core/Tests.Integration.Islands/GrownDressingTests.cs`, long).
- `FineGround` (C149, the review's point 3): a fine skin of the ground where worked ground is sharper than the grid
  draws (a levelled pad, a building's platform). The grid's cells within `Margin` (3 m) of each `FineArea`
  (`IslandPlan.FineAreasOf`, filled by the village, `HomeVillageLaid`) are left out of the ground's mesh and collider
  (`GroundTiles.Grid`/`Cut`'s hole) and drawn again every `Step` (0.5 m): the grid's own surface to the bit at the
  hole's outline, the true worked ground `Blend` (1.5 m) in (`IslandPlan.DrawnFine`, which asks the village's
  `VillageWorksDrawnFine`: behind a retaining wall the slope's own ground, under the wall's stones). Steeper than
  `EarthFrom` it is bare earth (the colour's worn channel) and grows no grass; an area's own floor grows none
  (`grassless`), but a ragged lip of grass hangs over a cut face's top (`Lip`, `LipShare` of its top row). `Bank` sets a
  cut face with the path kit's stones (`PathStones.Bedded`, sized and sunk as a path's) and hangs roots from under its
  lip (`PathStones.Root`), laid with the paths' stones (`PathStonesStep`), which stand on the skin where it holds
  (`HeightAt`), not the grid. The land draws it (`GroundStep`, "Ground, fine", its own collider) and the grass grows on it
  (`GrassPlan.Builder`). Tests `core/Tests.Landplan/FineGroundTests`, `core/Tests.Integration.Islands/HomeFineGroundTests`.
  Where broken rock is cut over a metre under it, a square of it with no street in it or by it is left to the rock (`Land/Raising/SkinOffTheRock`):
  it hung in the air, up to 10 m clear of the cliff. So is a square of a river's bank (`Land/Raising/RiversOffTheRock`, 716), but for one the water lies in or within half a metre of: there it may still hang (one square by 6 m the worst seen over the sea). Count: `noplaceholds riverbanks <world> <part> <of>`. **Gotcha:** the grid is not there under the skin; whoever asks what feet stand on asks the skin (`HeldIsland.Skin`).
- `GroundLayers`, `PalmPlan`, `LandLook`: the ground's layers, a palm, and where the ground is sand, grass or bare, as
  numbers the land's and the plants' drawing read.
- `WeatherSteering`: the way the world's weather drifts (`WeatherCells.Steering` calls it), so an island's weather side
  is the sky's.
- **Where a stone meets the ground** (676): `StoneFeet` is the line round every loose rock's foot, cut once from the rock as drawn (`IslandRocks.Made.feet`); `FootMap` lays what the ground near the eye knows of stones and trunks, a square of
  96 m of 19 cm dots (soil banked above, bare hollow below, leaves caught, how close), again every 6 m walked. Handed over by `Land/Raising/UnderfootStepFeet` and `Look/FeetShown`, read by `Look/Shaders/StoneFeet.hlsl` in the land's near ground and in the grass's own map.
  `RockCrag` breaks what stood as basalt columns into leaning blocks. **Great outcrops** (4.7 m and wider, 684) are `CragBlocks`: squat blocks in tilted beds, plainer the fewer triangles they get. `RockEdges` tells each triangle of a rock its four nearest edges, how sharply the stone turns there and how wide each may wear (697), for `WornEdge.hlsl`. `GreatRocks` lays them after all other rocks and shares out what those left of the island's triangles before 667, so nothing laid later may add to them (`CragBlocksTests`);
  `CragFeet` asks whether somebody is kept on one, and such a mass is piled anew. Their stone's tone goes in `looks`, which an island without its own stone now has for them alone. `docs/research/looks/great-outcrops/README.md`. **Gotcha:** a column is drawn no higher than 1.75 times its width, though `Rock.size` keeps the old height.
  Rocks are made after the ground, so `GroundStep.StonesStand` sorts home's cells again: bare sand has a near look only beside a stone. `docs/research/looks/stone-meets-ground/README.md`.
- `HomeLane`: the calmer lane from home to the nearest great city (K17). The city is found by an `INearestCity` (the
  world's face, `Faces/LaneFaces.cs`, R35) handed to `HomeLane.FoundBy` as the game and the Editor load
  (`MadeIslands/HomeLaneFilled.cs`, which hands `NearestCity`); with none handed there is no lane. Nothing here names the
  island maker: a core test project that weighs storms hands it in (`core/Tests.Sky/HomeLaneTests.cs`' `HomeLaneHanded`). `MadeIslands/Tests/HomeLaneFoundTests.cs` holds that seed 1 has it.
- `ForestCliffs` (C184): the forest island's sea cliffs and the rock behind its fall cut once by the sea, falling rock,
  rain and frost, a signed distance beside the height map (`CliffBeds`, `IslandFlow`, `CliffFrame`, `CliffFace`), meshed by
  surface nets a chunk at a time (`CliffMesh`, C185), drawn and touched in play through `ForestRock` (the grid's hole, the
  chunks at three distances, the paint, `GroundBelow`; C185);
  `../../../../docs/islands-and-land.md`, "The forest island's cliffs", and `docs/design/studies/cliffs.md`. Tests
  `core/Tests.Landplan/ForestCliffsTests.cs`, `CliffMeshTests.cs`, `ForestRockTests.cs`.
- `HomeCave` (#211): the home island's cave, in the island's own frame (from its middle) and not yet in the game (#210 opens
  the ground). `HomeCave.Of(plan)` finds its **door** on the ground as drawn beside the pool (`FallsShape.GrownPoolAt`), dry,
  the ground before it climbable, and lays `CavePlan` behind it; one cave for every world seed. A cave anywhere else is
  `CavePlan.Lay(CaveNumbers, seed, CaveDoor, ground)`: each try with less than `RockOver` (2 m) over any hollow further than
  `DoorFree` (3 m) from the door, or a way no body fits, is laid again bent the other way, then deeper (`Deeper` a time), then
  refused (null). `CavePlan` holds the chambers, passages, blocks, the shelf and the things left in it (`things`: hands, hearth,
  pots; a place, a way it faces, a size).
  `CaveField.Distance` is the cliffs' sign (positive in the hollow) and never more than the true distance (`Bound` divides it: a
  new bump in it needs its steepness covered, `CaveTests.TheFieldIsNeverMoreThanTheTrueDistance`); its way in runs `DoorOut`
  (2.5 m) out past the door, so the hill less the hollow is `Mathf.Max(hill, Distance)`. `CaveMesh.Of(plan, cell)` is the rock
  from inside, closed but for a loop across the door, painted as `ForestRock.Paint` is (red open and daylit, green wet, blue
  green growth, alpha the part) with `inward` the metres in from the door; `CaveWalk` walks a body through any field. Tests
  `core/Tests.Landplan/CaveTests.cs`; pictures `cave <folder> [seed]` (`core/Islands/CaveTool.cs`),
  `docs/design/studies/home-cave/`.
- **Home planted** (#202, `-home-planted`, `IslandOptions.homePlanted`): `HomeWalk` (the hill path's bends, the seat, the sights, the way
  on to the stream), `HomeGardens` (the taro, the tall breadfruit), `HomePlanted` (how much of each of the six places a spot is, what
  nothing is laid on, which palms stay, the far crowns), `PlantRulesHome`; worked out from the plan alone (`Ready`), so any thread or
  order gives the same. Tests `core/Tests.Landplan/HomeWalkTests`, `core/Tests.Integration.Islands/HomePlantedTests`.
- **A big island held round the eye** (#1727; 400 m in radius or more, `PlantedIsland.bySquares`): `PlantSquares` (its plants a square by itself),
  `NearSquares` (which squares are held, from where the eye is: made on workers, nearest first, given back past a farther line),
  `PiecesBySquare` (its trunks by square), `MadeAhead` (the ground's squares made just before the frame takes them), `RareGrid` (a grid
  nearly all one number, the broken cliffs'). Nothing per point or per plant may be kept for the whole of such an island without
  counting it: 2 million points, 1.3 million plants. No lock where every point or plant asks (Unity's Mono: `MadeGround`'s was three
  quarters of the plants' time). Measure under Mono: `core/Islands big-islands cost <key|broad|vastest> [seed] [held]`.
  Tests `PlantSquaresTests`, `NearSquaresTests`, `MadeAheadTests`, `core/Tests.Integration.Islands/BigIslandTests`.
- **An ordinary island planted** (#202): `PlantRules` (a list of `PlantRule` a kind, trees first), `IslandPlanting` (lays them),
  `PlantBeaches` (what lies on every kind's beaches, thick to the weather) and `PlantBanks` (what holds past 1.3, to 2.3),
  `IslandRests` (the great thing and the seat at the view, the hearth in the lee), `PathMarks` (cairns, step logs, laid branches), `WoodVoices` (how it sounds), told of the island by `PlantedIsland`;
  `../../../../docs/islands-and-land.md`, "Ordinary islands planted". Tests `core/Tests.Landplan/PathMarksTests`.
- **Erosion** (#1770, `Erosion/`; the long ages on the ordinary islands by `../IslandMaker/OldLand`, behind `-old-land`; storms joined to nothing yet): `LongAges` wears an island's grid once, `StreamBeds` lays its streams' beds, `StormGround` cuts them in a storm a
  minute a step (`StormHours` from `RunOff`), `BankKept` holds a town's bank. **Gotcha:** every height and sum is a whole number, in `double` under 2^53; a plain `float` there
  breaks the promise that all machines agree. After a change: `node tools/erosion-page/make.mjs`, `docs/research/looks/erosion/README.md`.
  With `-dirt-stays` (#1819, off) what is cut lies down again as boulders, gravel, mud and sand (`LongAgesDirt`, `SeaFilled`, `SeaSorted`, `DirtShore`); `IslandShape.Left.At` (`WaterLeft`) says what lies at a place, null when off; a storm given it moves the same three (`StormGroundDirt`) and lets boulders go (`StormStones`): `docs/research/looks/dirt-stays/README.md`.
  `MudRunnels` traces the runnels in the open mud (a tree from the water up, so none closes; read by `Land/Shaders/WaterLeft.hlsl`), `SeaFloorLies` is
  what lies on the sea's floor for the sea to take its colour; `docs/research/looks/dirt-and-life/README.md`. `LeftFine` is what lies open and where a stream's water
  is, by the metre, for the near ground's edges. **Gotcha:** a change of these sums is a change of the islands handed out with the game: `dotnet run --project core/Experiments/E1794 -c Release -- choices 1 12 26`,
  or the game plans whole cities at its start only to choose them (`docs/research/looks/dirt-after-the-game/README.md`).
- **The valley isle's worn mountains** (#1770, `-worn-valley`, off): `Worn/`. `WornValley` smooths the file's mountains, wears them twice by `LongAges`
  and raises them back as a whole, sets each summit back to its height, steps the steepest and lays scree; `share` says how much of a place may be worn
  (nought at the shore, the river, water, the five places, flat ground). Its rock is the broken cliffs', asked by `../MadeIslands/WornValleyCliffs`;
  without `-broken-cliffs`, `Scarps` splits its steep squares along the slope. `docs/research/looks/valley-mountains/README.md`.
  **Gotcha:** the game reads the result from `StreamingAssets/ValleyIsle/worn.bin` (`WornKept`): after a change to `WornValley`, the isle's file or the
  five places make it again, `dotnet run --project core/Experiments/E1770 -c Release -- worn-file unity/Assets/StreamingAssets/ValleyIsle`; `WornValleyTests` holds the two together.
- **The valley as one place** (#1770, `-worn-valley` with `-river-to-follow`): `Worn/ValleyFloor` raises the floor in terraces, old river arms and aprons (it never
  lowers: the river's fill is the least), `Worn/IsleFileSand` where the sand ends, `Worn/OneGround` the ground cell for cell for the fire. What grows is
  `../MadeIslands/ValleyLife`, by `LivingRule` (the sums `LivingLand` asks too: change them and a city's island changes), planted by `PlantRulesValley` (`PlantedIsland.rules`);
  `WallGrowth` (`PlantedIsland.walls`) grows on the broken rock's ledges; `LakeSheet`, `LakeGrowth` (`PlantedIsland.lakes`) are the lake's face, lilies and reeds.
  See it in seconds: `ashorelaid.dll valley-map <file.ppm>`. `docs/research/looks/valley-whole/README.md`.
  Its rock comes from `rock.bin` (`Worn/WornRockKept`, only with `-cliffs-in-layers`): after a change to the valley's ground, its river or the cliffs' rules
  `dotnet run --project core/Experiments/E1770 -c Release -- worn-rock unity/Assets/StreamingAssets/ValleyIsle`.
  the spring's crag is the cliffs' own (`RiverWall.inTheCliffs`). `docs/research/looks/valley-last-tenth/README.md`.
  **Its rock is broken aslant, not in columns** (brief 604; the user: "too much vertical symmetry"): the crag's own ground is `Rivers/BrokenCrag` (a height field sheared by its height, so it leans), its great cracks lean by `RockAslant` (a cell's `slant` in `BrokenCliffs`), and the walls by the river are `Rivers/RiverRock`: one mass split by cracks aslant into blocks of very unlike size (`RockBlock`), a slab the great fall strikes (`RiverStrike`, which throws `RiverWater.Falling` out), masses in the turf; made by `../Land/RiverRockShape`. `_ROCK_CALM` mends the older rock's dots and green close by. After a change to any: `worn-chokes`, then `worn-rock` (`core/Experiments/E1770`). Two older ways by a word (`Worn/ValleyRockSwitch`), to go when the user has chosen.
  `-valley-rock-plain` is the older rock alone, `-valley-rock-flows` is `LayerPage.UnlikeFlows` (brief 585): `LayerFlows` tells eight flows by their own metres, each edge wandering so that thin ones pinch out; columns, chunks and (from afar, `Seen.broad`) piers break off in whole lengths (`StoneLayers.Lifts`), the steeper the longer.
  `../Land/Shaders/RockFlows.hlsl` counts the same under `_ROCK_FLOWS`: change both. Where one would get stuck the cleft is filled with fallen rock (`ChokedClefts`, `../MadeIslands/ValleyChokes`, written by a program): after a change to this rock run `worn-chokes unity/Assets` (`flows` after it for that rock)
  and then `worn-rock`, in that order. `-cliff-feet`'s ground is not on this rock. `docs/research/looks/valley-rock-broken/README.md`.
- **Brooks** (#1819, `-gravel-streams`, off): `Brooks/`. `BrookFlow` runs the rain over the drawn ground, `BrookLines` takes its lowest line near the maker's stream, `Brook` gives it width, level, falls and pools, `BrookLand` the notch, `BrookGround` lays that over an island's ground
  (asked by `MadeIslands/IslandBrooks`), `BrookWater`, `BrookThings`, `BrookGrowth`, `BrookHeard` what is in and by it. `../../../../../docs/research/looks/brooks/README.md`. **Gotchas:** the maker digs its bed to nought across a beach, so the sea is only what lies under `BrookFlow.Sea` and joins the edge of the grid; sand is told by `UnderAt`'s number, not by the look; on bare sand (`BrookLand.OnBareSand`) no bed is drawn, the water lies on the ground itself; an island has 5 km of running water at most (`IslandBrooks.RunningWater`), the shortest brooks left out.
  **Where a brook meets cut rock** (brief 694): the plan's brooks stay as planned; once the rock is known `Land/Raising/BrooksOnTheRock` lays them anew for this raising (`BrookRaisingStep.Made.land`, which everything drawn asks). Each square of the grid beside a brook is the ground's or the rock's, never both (`BrookSquares`): the ground's where the rock stands within a metre of the old turf and its edges toward the rock's squares are whole (`IGivesBack`), else the rock's, with none of the fine skin over it (`FineGround`'s `leaves`; the skin beside it ends on the rock, `sill`).
  In a square of the rock's with its turf still on, the brook's bed is cut into the rock's own mesh (`BrokenCliffs.CutBed`, only in forms of a metre a cell and finer, so all that is kept of 2 and 4 m is untouched); where the rock is cut away `BrookOverRock` leads the water down onto it. **Gotcha:** `Drawn` is the old grid's height, `Ground` has the bed in it. Count what hangs: `noplaceholds.dll hangs <world> <part> <of parts> [key ...]` (`core/Experiments/NoPlaceHolds`), about ten minutes a world alone. `../../../../../docs/research/looks/brooks-over-cut-rock/README.md`.
- **Ledges** (699; in the game since 704 with `-ledges-pass`, off): `Ledges/`. `LedgesRock` is broken beds as sums (blocks of one set of tilted beds and leaning joints, each standing or gone), `LedgesSkin` its skin on a grid of any fineness, `LedgesPass`
  the one place made of it, in its own frame, `LedgesSpot` where an island can hold it and how the two grounds meet, `LedgesWalk` who would be held in it. Making one takes some 16 s, nearly all of it `Filled`: keep it, don't make it twice.
  `LedgesPassTests`; `docs/design/places/ledges-pass/README.md`. In the game: `LedgesKept` (the shape in `StreamingAssets/Ledges/pass.bin`, `node tools/ledges-page/keep.mjs` after a change of the pass), `LedgesGround` (the island's ground led into it, under rivers and brooks), `MadeIslands/LedgesSites` (which two islands), `Land/Raising/LedgesStep`; the broken cliffs are laid by the hill as it was (`StreetsOverRock`). `LedgesKeptTests`, `LedgesWalkTests`.
- **Rivers** (#1756, `-river-to-follow`, off): `Rivers/`. `RiverRules` makes a `RiverCourse` of any line of water, `RiverLand` the ground round it (bed, bars, cut banks, fill,
  still water), `RiverGround` lays that over an island's own ground, `RiverWater`, `RiverThings` and `RiverGrowth` what is in and by it; `ValleyRiver` is the valley isle's. Raised by
  `../Land/Raising/RiverStep`. `RiverBanks` is the face of a cut bank (its ground steps back `Behind` it), `RiverCrags` the rock a fall breaks out of (it faces the old banks behind it too, `BareBanks`; new rock keeps `LipClear` off a lip, or the way down is blocked),
  `RiverHeard` how loud each of its four waters is, `RiverLife`/`RiverLifeLaid` the fish, birds and frogs (the page turns the same file). **The one river water** is `RiverWater` with `RiverWater.shader`: past the edge the sheet lies on the ground as wet sand; another stream takes it by a `RiverLand`.
  `TornFall` (597, 612, `-torn-falls`, off, a switch of its own; `IslandWorld.TornFalls`) is a fall as one sheet of curtains unlike each other, and its mist, drawn by `TornFall.hlsl` from one small picture, `TornPicture` (620; made once, handed over in `RiverStep.Torn`); never lay a second sheet over it, that is what it costs (`--count rivertorn`). Tune it on the page, seconds a round: `node tools/falling-water/make.mjs --with-now` (`--page` for the shader alone), `shot.mjs`, `measure.py`. How brown it is comes from the island's kind (`TornFall.Peat`). Its ropes are sums of the place and the moment the water left the lip (`TornStrand`, `TornFall.hlsl`), asked by the fall, its splash and the pool alike: change them in that one place, or a boil lies beside its rope. `TornFall.Great` (631) says by its size whether a fall is ropes (nought: `TornRopes`) or breaks up in curtains (one: `TornCurtain`), and each corner carries it; the shader works out both only between. The pool under it is `TornPool.hlsl` (629, `_RIVER_POOL`), told by `TornFall.PoolUnder` where the water strikes; the walls beside it are soaked by `RiverStoneShape.Soaked` (`_RIVER_SPRAYED`). A coarse square of the sheet beside fine ones the boil lifts leaves a slit: `Block` keeps them apart (`TornFallTests`).
  The sheet's squares are split as the ground's (the more level corners joined), or dry sand comes through it in chips; a step in `Base` does the same (`RiverMouthTests`, 650).
  **Gotchas:** a course's `plain` keeps the fill steep, without it the wide fill lifts the sea bed: ask for finer banks by `finely`; steep ground near a river is brown earth unless `RiverLand.Rocky` says rock (`FineGround`); a bed below 0.05 lets the sea's surface show through it; a course whose level drops fast must be `plain` or its fill stands as a wall.
  `RiverLand.Reached` says at once where no river is: ask it before anything dear. `RiverJudge` says where a course would heap a bank, leak or cut a ridge, and `IslandRivers` begins it below that; `RiverStrange` is what grows and lives at the strange islands' water. From afar and above every stream is `StreamsFromAfar`'s line, by the share of a grid square it covers.
  `FineArea.alongBanks` splits the fine ground's squares along a bank, not all one way. `docs/research/looks/a-river-to-follow/README.md`.
  `GreatFall` (634, `-great-fall`, off; needs `-river-to-follow` and `-torn-falls`) is the one fall a path goes behind: `GreatFallRim` the bent lip and the gorge's two walls as one line seen from above, `GreatFallRock` the rock swept along it
  (drawn and stood on by `Land/GreatFallShape`), `GreatFall` the ground with the gorge cut in it and the path. Which island: `MadeIslands/GreatFallSite`, by the world's seed. The ground grid is cut under the rock (`Cut`): move the rock and the ground must
  stay beneath it, or a corner of it pokes through the wall. The gorge bends, so ask how far down the gorge a place is (`Point(along).y`), never only how far aside. `core/Tests.Integration.Islands/GreatFallTests`; `docs/research/looks/great-fall/`.
  Since 646 a corner of that skin lies on each side of every parting and crack (`Parted`, `Beside`), so a bed's edge is an edge; `GreatFallUnder` has the nook, the ledge's brink and the water that runs in under the bed
  (`Beneath`, a second sheet, for the ground from above does not know it), `GreatFallGrowth` the moor's plants on the rock's own top, `OldFire` where the old fire's things lie (drawn by `Land/OldFireShape`, lit by
  `Land/OldFireBurns`). Move the ledge or the nook and ask `OldFireTests`; `docs/research/looks/great-fall-second/`.
  Since 688 the ground it is cut into is `GreatFallHills` (even, for a steep cut of the island's own grid shows as ribs), `GreatFallClimb` has the walls' turns, the ledge and the way out up broken ledges, and `CloseBy` says how near the cliffs' own rock comes (dear: count after a change).
  The pool's bed stays over the sea. The fire is one for the world (`Land/OldFireKept`): its keeper works it out, a save holds it. After any change to the gorge walk it: `GreatFallWalkTests` (long). `docs/research/looks/great-fall-in-game/`.
- **An island's land in one file** (brief 572): `LandKept`, a file of `RockKept`'s with parts packed and summed each by itself: `Read(part, ...)`, and where there is none make it and `Keep(part, ...)`.
  `RaisedIsland.Kept` hands it to a step, `MadeIslands.Make` to the worker's stages; whoever has read lets the bytes go (`LetGo`). Keep what a step ends with, not what it goes on to change (plants already set on
  the rock), and copy a list before it is kept: it is written later. Numbers go through `NumbersPacked`. After a change: `LandKeptTests`, and `ashorelaid.dll stand-print` with and without `--kept` must say the same lines.
- **A village's ground map ends in nothing on all four sides (637):** the land's shader reads past a side what lies on it, so what touches one is drawn on in a
  straight band as far as the island goes: the near isle's salt pans made a lane over the beach and the lagoon to the reef. A map is laid as wide as all it
  draws (`HomeVillageGround.Drawn`, `NearIsleLaid.Works`); `core/Tests.Integration.Islands/GroundMapsEndTests` asks it of the near isle, the islands' homes and home in 40 worlds.
