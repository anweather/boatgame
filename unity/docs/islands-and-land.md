# The islands and the village

Islands: D13, `docs/design/adr/0013-islands-come-from-the-seed-far-apart.md`. The
village: D6, `docs/design/adr/0006-the-village-works-while-you-sail.md`.

## The islands (`Scripts/LandPlan/`, `Scripts/Land/`)

- **The island maker's islands** (I07): with `-made-islands` or the Debug page's Advanced "Generated islands" row (from the next
  start) `IslandPlan.Near` gives the island maker's islands instead of the plan's squares, all but home, the wreck and
  the forest island; every step below raises them as it raises any island (`Scripts/IslandMaker/CLAUDE.md`). What grows on
  them and their trail to a view are planned (I09, `IslandGrowth`, plain, in the core) but not yet raised: that file's
  "What grows and what is laid" and "Not yet".
- **A made island's landings** (`IslandCheck.Landings`): rays every 3 degrees in from the open sea, a run of landable ones a
  landing; a shore landable all round but for lone rocky rays is one landing round the island (B486; before, none).
- **A made island's beaches in its bays** (I40, off by default): the recipe's `beachesInBays` reads the island's shore
  (`IslandShore`) and puts its beaches in the bays its outline already has, the biggest first, its cliffs on its
  points at the island's own share of cliff, and the sea floor off the shore by the shore nearest it rather than by
  bearing; nothing in play turns it on yet. The detail: `../Assets/Boat/Scripts/IslandMaker/CLAUDE.md`, "Beaches in
  the bays"; pictures `docs/backlog/pictures/I40/`.
- **A great city in the sailing world** (C68): with the island maker's islands on, a great city is laid round its island
  once the island is raised and let go when it is dropped (`City/Game/CitiesInWorld`, the sailing test's "Cities in the
  world"; `../Assets/Boat/Scripts/City/CLAUDE.md`, "In the sailing world"). Off, nothing is laid.
- **The wind keeps what grows on a rim low** (#1745, `-true-size`): one number a place, how blown it is (`WindPruned.Blown`: the prevailing wind, the height
  over the sea, the rim, what ground or wood stands to windward), gives a tree's height, lean and crown, and a bush's cushion. `WindGrown` lays it over one island
  after everything has its place, so no place moves; called by the forest island's, the made islands' and the planted islands' laying, and carried in
  the tree's own matrix (`WindPruned.Placed`), so near, far and the benches show the same tree. The wind is `PrevailingWind`, **not** `WeatherSteering`: that is how
  the storms drift, and points anywhere against the wind that blows. The lying logs are never touched.
- **A wood in the wind closes into one roof** (#1745, `-true-size`; `WindCushion`, `IslandPlantingRoofed`): where trees are kept low their crowns grow broad and thick and
  what is under the crown is sunk in the ground (`PlantedPiece.sunk`, `ForestTrees.Tree.sunk`), not moved: `at` and `foot` stay the tree's own place. A sunk tree is drawn by a
  shape of its own without the trunk (`IsRoof`: oak, hawthorn, birch, red pine, buttress tree), so nothing hangs out of a cliff or a cave's roof. `WindRoof` is a 2 m grid of
  what the crowns cover: a tree more than half under others is not laid. Nothing closes within 5 m of a way or on a cliff's edge.
- **Home keeps its wood** (#1745): its `IslandPlan.wind` is zero, so nothing there is shaped by the wind but the 32 trees `WindSign.Row` picks at the edge of its windward cape, by `HomePlanted.rimWind`, bent in place after all is laid.
- `IslandPlan`: one island as numbers, its kind, place and shape from the
  seed, 6 km apart. It builds without Unity (`../../tools/CLAUDE.md`). Named
  places on it: `IslandPlan.Home` (the home island's village, below),
  `IslandPlan.Wreck` (the starting island), `IslandPlan.Forest` (the forest island, below), `IslandPlan.Tunnels` (the tunnels
  under the reef), `IslandPlan.BreezeStrength` (the starting wind,
  `../Assets/Boat/Scripts/Land/CLAUDE.md`).
  - **Its numbers:** lengths in metres; `turn` (the way the island's length lies) and `ridge` (the way its hills'
    ridge runs) in radians; `stretch` how much longer than wide; `radius` 0 for no land in the middle, `reefAt` 0 for
    no reef, `reefTop` how far under the surface the reef's top is; `lagoon` the lagoon's depth (or the shelf's, round
    a shore with no reef), `deep` the open sea's; `gapBearing` the deep way in, in degrees from -z toward +x, not a
    compass bearing (the home island's 131 is its north-east; `Compass`, `BearingOf` and `WreckBearing` count from +z,
    north), and `breaks` the shallow breaks besides it; `palms` 1 for the home island's groves; `villageRound` 0 for
    no village; the dock runs `dockLength` from `dockFrom` along `villageWay`, and `DockHead` is where a boat comes
    alongside. `Shape` hands back the ground's height (world y, below 0 under the sea), how much it is reef or coral
    there (0 to 1), how much rock, and how far inside a shore the point is (negative out in the water). `Noise` is
    smooth value noise of about -0.5 to 0.5, fixed by position.
  - **The home village's place** (`Settle`): on the shore within 60 degrees of the gap, 40 m in from the water, on the
    most level ground there, and its dock straight out from it to water 1.8 m deep. Finding it takes some looking, so
    a seed's home plan is made once and kept (`IslandWorld`).
  - **The starting island's beach** (`MakeWreck`): you come to on the beach that faces the village, on ground a metre
    up (`village`), and the raft is built in water a metre deep (`dockFrom`): built in less, it sat on the sand and
    would not leave it.
- **The world wraps** (W02, `World`): 40 squares (240 km) around east to west. `IslandPlan.For` gives a square
  past the seam as the square 40 along, `Moved` by `World.Around` (the same island, its ground read from the
  original; `MovedBy`, `Original`), and `Near` finds islands over the seam where they are seen from this side.
  The seam is a squares' edge (`World.East` 117 km, `World.West` -123 km); `World.North` and `World.South`
  are named for W03 and W04. `WorldWrapTests` (core). The Unity part (moving a raft over the seam):
  W02's issue, https://github.com/anweather/boatgame/issues/89.
- `Islands`: builds the ones near the view on other threads, coarser far off,
  and drops them when the view has gone. In a scripted run an island's ground
  and collider are made in the frame they are asked for (D17), so the ground is
  there at the same step every run. It raises the flax stands with the ground
  (`../Assets/Boat/Scripts/Land/CLAUDE.md`). The forest's and the plants' shapes are worked out with the ground on
  the other thread (`ForestStand.Prepare`, `PlantStand.Prepare`), and the forest's trunks and the palms are made
  after the island is raised, `ForestStep.TrunksAFrame` and `PalmsStep.PalmsAFrame` a frame (`Islands.Later`, T34; at once out of
  Play mode and in a scripted run); `Islands.Ready` waits for them. The forest's trees are laid into their squares
  on the other thread too (`ForestStand.Lay`, T36), so the frame it lands in only hands them over. Since T86 the
  island's colliders are made a raising step a frame once their meshes are baked (`Islands.CollideNext`,
  `RaisedIsland.collided`; at once out of Play mode), the trees' and plants' places are uploaded only when the
  squares seen change or one is fading (`ForestStand`, `PlantStand`: each square's seen and its shares whole, low and shrub;
  `ForestStand.DrawnBytes` and `UploadedBytes` count what is drawn and what is sent), the grass patch is built again on a worker into kept lists
  (`GrassPlan.Builder`, `GrassShells`: only its upload on the main thread; `GrassBuilderTests`), and the footprints
  fade in their shader by each print's times (`Footprint.shader`'s second uv), their mesh built only when a print is
  laid, taken or forgotten (`Footprints.Rebuilt`). Arriving is
  measured in a build: `node tools/measure/bench.mjs 2560 1440 "" -bench-views arrive-home,arrive-wreck,arrive-forest`
  (`BenchViews.Arriving`: the view starts 5.2 km off the island, beyond where it is dropped, and comes in at 60 m/s
  to 1.4 km, the worst frame, the share of frames over 16.6 ms and the hitches over 16.6 ms in the table (T75: each hitch with the dearest part of ours in its frame, `[name:ms]`); left out of the plain bench).
- **A far tree is a picture of the near one** (#1766, `Land/TreePictures.cs`, `Look/Shaders/TreePicture.shader`): the near shape drawn once by the card from
  12 sides at 4 heights of the eye, the first time one is far off, one kind a frame; the old far shape stands until then. A card a tree, lit by the
  same sum as a leaf near by (`CutLight.hlsl`), so change the light there and both follow. It takes whatever the near tree is: mend a crown, never its picture.
  - Its card is the tree's outline and not a rectangle (602, `LandPlan/TreeOutline`: six levels for each span of the eye's height), and past the reach of the shade in corners (`TreeSlopesTo`) its slopes are left out. `node tools/ashore-bench/tree-cards.mjs` draws and counts it against another checkout's.
  - The line is each tree's own (`TreeLevels.OwnFar`, `OwnLine`; `StandInBand` in `StandIn.hlsl`): 12.5 m off for a metre of height, 105 m at least,
    spread by 22%; the picture is there before the near tree goes. Used by `IslandPlantStand`, `ForestStandPictures.cs` (240 m at most) and `PalmStand` (its last level).
  - Past 80 m a tree throws no real shadow: `FarTreeShade` sets the soft shade within a crown and on the ground (`StandInShade.hlsl`, 80 to 115 m).
  - Memory: `Sheeted` reads each sheet back and packs it on a worker (`BlocksPacked`), about 1.4 MB a shape, a quarter of that for one under 6.5 m.
  - Prove a change: `-tree-measure <folder>` with `-views` at an open sea, then `python tools/look/trees-alike.py <folder> <sheet.jpg>`: how alike each kind's
    levels are at the same place, light and distance. For a whole wood, the same views with `-trees-held near` (every tree near) and `-trees-held none`; `-no-tree-pictures` is before.
- **A far tree under 90 dots high is worked out more plainly** (614, `TreeFarther` in the same shader, no new form): where a dot lies in the sheets, the haze, the clouds' shade and whether a fire reaches the tree at the card's corners; between 90 and 70 dots its dots go over one by one. Prove a change by `tools/ashore-bench/tree-cards.mjs ... --whole <path> --sun x,y,z --off <metres> --aside <metres>`: every kind in one picture, before and now.
- **The trees' and plants' stand-ins** (F49, D53, `Look/TreeLevels`, plain C# in the core;
  `../../docs/design/lod-standins.md` S4): nothing about trees, palms or plants changes level in one frame. A forest
  square crossing 240 m (`TreeLevels.ForestWholeTo`) cross-fades its trees from whole to plain, its bushes at 24 m,
  and its low growth thins away at 110 m; an island's small plants thin away at 90 m and its
  fallen palms at 220 m, its bushes, thickets and screwpines take a plain form at 45 m (a thicket its own most seen faces, `PlantAfar.Seen`, fewer again from 110 m) and thin away at 500 m; each by a dither band each place carries in its bottom row
  (`TreeLevels.Banded`, `Scripts/Look/Shaders/StandIn.hlsl`, read by `Boat/Forest Tree`), a square out of the view taking its
  level at once. **A square's plants do not change together (450):** they go over in four lots, each plant's lot by its place (`LotOf`), strung out over a tenth
  of the line's distance either side of it (`Goal`, `Within`, `Beyond`), a lot in 0.4 s; between two lots every plant is wholly one form, so nothing is left half drawn (and
  nothing asks for the shader that leaves dots out) while the eye rests. **The forms for farther off are made from the plants themselves (450):** `Look/PlantAfar` gathers a plant's own leaves
  in heaps, one grown leaf (or, for a crown of solid clumps, one clump) for each, on its own trunk; how many, how grown and their colour is a line a form in `Look/PlantAfarKept`, found and written by
  `node tools/ashore-bench/afar.mjs`, which draws each beside the whole plant at the size it is first seen at. A plant whose shape changes much wants its line found again (`--only "own Bamboo"`); a
  form with no line is the one its kind's own code draws. Pictures: `docs/research/looks/plants-from-afar/`. The palms are no longer a thing and an `LODGroup` each: `PalmStand` draws an island's palms many at a
  time with `Boat/Palm Stand` (Boat/Palm's Lit look; each shape of a level its own mesh, one draw for the trunks and one
  for the fronds a shape: B409, before it a level's five shapes shared one draw pulling every triangle's corners from
  buffers, each palm as many as the largest shape's), whole within 180 m of each palm's middle (280 m before the user's ruling of 2026-12-12, C174)
  (`PalmWholeTo`; the old 140 m line as the PC quality's LoD bias of 2 stretched it, Andrew's choice) and plain past it, cross-faded the same way,
  and past 600 m (`PalmPlainTo`, C158) distant (`PalmShape.Detail.Distant`: a short rib and three broad leaflets a side,
  about a fifth of the plain palm's corners; the grown home's 3,791 palms are mostly that far off), the three bands
  meeting with no gap (`TreeLevels.Plain(shown, whole, distant)`, `Distant`). Only the palms within 80 m of the eye (`ShadowReach`) cast a shadow (B401): one draw is one batch of every palm in it, drawn again into each of the near shadows' four cascades, so before it the whole island's palms within 280 m went into all four, 2.5 to 3 million triangles a frame in the village views; past 80 m no palm's shadow reaches the 50 m the shadows are drawn to. Up to 60 calls a frame (each of the three levels, five shapes and two parts, shading or not); a square of palms all at their levels and wholly on one side of each line is passed over each frame (B409). The forest's whole trees cast shadows only within the same 80 m (`ForestStand.ShadowReach`, B409; they were drawn into the four cascades to 240 m). Home's palms from 959 draws to 4 calls a frame and
  their shadows (in the Editor, within the frame's noise). `TreeLevels.Off` (`-no-tree-standins`) draws them as before (the palms as things, read when an island is
  raised). `TreeLevelsTests` (core); `node tools/measure/land/tree-standins.mjs <folder> [--film]` pictures and films
  home and the forest island before and after and counts the pops.
- **Raising steps (R05, D22):** `Islands` names no land feature but the materials the scene's builder hands it. Each feature is a `RaisingStep` in its own file
  in `Scripts/Land/Raising/` (the ground, the surf's bed, the palms, the forest, the flax, the rocks, the plants, the
  the ground's look (with the hill path's earth), the grass, the far shapes), found by reflection, each saying what it adds and when:
  `MakeOrder` for its work on the other thread (into `RaisedIsland`: the ground's points, its layers and shade, and
  `standing`, what the rocks keep clear of), `RaiseOrder` for its part of the raising on the main thread, its
  `Later` (a few a frame), the meshes it makes solid (`Solid`, `Collide`), its drawing each frame (`DrawRound`) and
  its `Drop`. A step keeps its own numbers on the island (`island.Of<T>()`) and what it keeps for every island on
  `Islands` (`Kept<T>()`); what other modules ask of a feature (`IsRock`, `BedAt`, `RocksOf`) is a `partial class
  Islands` in that step's file. A new feature is a new file. The orders are those of the code before R05, so the
  islands are raised the same to the bit (the scripted runs' hashes).
- **A frame for each step (T75, the slowest frame held to 16.6 ms):** in play each island's raising steps run one a frame
  (`Islands.RaiseSteps`, one island at a time; out of Play mode and in a scripted run all at once, as before), the
  ground's far mesh in its own step (`GroundFarStep`), and the meshes are laid without the index check
  (`RaisedIsland.MakeMesh`: `SetIndexBufferData` with `DontValidateIndices`); the island is `Ready` and its collider
  baked only when its last step is done. The far view raises one finished far shape a frame (`FarShapes.RaisedAFrame`),
  and the reef grows a patch `Reef.RowsAFrame` (6; on the grown home 1, `GrownRowsAFrame`) rows a frame in a scripted run, the same patch to the bit; in play
  its points are grown on a worker (B487, `../Assets/Boat/Scripts/Life/CLAUDE.md`, "The reef"; before, on the main thread
  within 2 ms a frame). Each step's cost is named
  `<Step>.Raise`, `.Later` and `.Collide` (`Cost`), so the bench's long frames name it. Before, the generated city's
  hand-over (its whole ground and its surf's maps in one frame, and a collection) was 48 to 54 ms. Since #1647 the ground,
  its far mesh, the surf's bed and the ground's maps go over in parts too (`InParts`: slices of a megabyte, `HandedOver`, while the
  frame's turn, `FrameTurn`, 1 ms, lasts), and the ground's colliders; `IslandHandedOverTests` holds each step under 2 ms by its bytes.
- **The making split across the cores (C158):** `GridRows.Each(rows, row)` works out an island's grid a row at a
  time on every core (the ground's heights and normals, the beach plants' grid, the land's share of the grown home),
  and a placer's places tried the same way (the groves and the palms' tries, the beach, shore, inland plants, ferns and
  rocks): each candidate is written only to its own slot, then the spacing checks run on one thread in the order they
  always did, so what is placed is the same to the bit (`SplitAcrossTheCoresTests` holds it to `GridRows.Serially`).
  Under 64 rows it runs on the one thread. The spacing checks look only at their own cells (palms, ferns, rocks).
  The grown home's making on the Mac's Mono build went from 76.6 s to 15.2 s; today's home is about 1.3 s.
- **The home begun ahead (C158):** `HomeAhead`, before the scene loads, makes the home's plan and begins its making on a
  worker for `Islands.FirstSeed`, the seed every game opens on, so both run while Unity loads the scene; `Islands`
  takes it (`HomeAhead.Take`) at its first look when it is the same plan on the same seed made with the same
  `IslandOptions`, and otherwise drops it and makes the home as before (a save on another seed, `-no-rocks`). The
  making must not make a Unity object off the main thread (`RaisedIsland.Shading` is made at first use). On the Mac
  the grown home is solid 20.3 s from the start, not 28.6 s; today's home is unchanged (10.9 s), its making already
  shorter than the scene's load. `HomeAheadTests` holds the rules.
- **The grown home's making, more of it across the cores (C174):** the ground's layers (`GroundLayers.Make`: its
  pixels, its wet grid and its blur's rows and columns) and the grown forest's tries (`GrownForest.Place`: every cell
  tried on its own slot, then `KeepTheFirst` takes them in cell order up to the caps, so the same trees) run on
  `GridRows.Each`; the village's laying (`IslandPlan.FineAreasOf`) runs on a worker while the ground's heights are worked
  out; and a step that reads only the plan (`RaisingStep.MadeFromThePlanAlone`: the palms) is begun on a worker as the
  making starts and taken in its turn, so the steps after it see what they saw. The same islands to the bit (the quick
  run's hash unchanged). PC build: the grown home made in 17.3 s (33.8 s before), solid 21.7 s from the start (38.2).
- **The near ground drawn in tiles (C174):** an island whose ground needs collider tiles (`GroundTiles.Across(n) > 1`:
  the grown home, 805 by 805 points) draws its near ground as tiles of at most `DrawnGround.Quads` (64; 128 before #1647) quads a side,
  cut off the main thread (`GroundStep.Squares`, packed by `Drawn`), each its own renderer in the island's near
  level of detail, so a tile out of the view or past a shadow's reach is not drawn: the grown home's triangles a frame
  at the village at night 16.2 M to 9.1 M (today's island 7.6 M), looking down off the start 9.4 M to 2.2 M (1.2 M),
  6 to 9% more frames a second. `island.ground` is the first tile (the collider's holder; the sand reads only its
  place). Coarse far tiles (every 4th point, skirted) were tried and dropped: the GPU's time looking down off the start
  rose 2.3 to 3.1 ms. What is still dearer than today's island is mostly not the ground (the counts: hurricane 10.1 M
  triangles against 1.7 M): the palms and plants of the bigger island, left for a task of its own.
- **The land at half the cost (#1647; `../../docs/design/studies/land-at-half/`):** `LandShownStep` keeps, for each island, what its own hills
  hide from the eye (`HillsSeen`, `BehindHills`, made on a worker as the eye moves; `-no-hills-hide`) and shows each square of ground, rocks and path
  stones in the shape its distance asks for (`LandLevels`; the ground's by `ThinGround`, its sides keeping every point so no crack opens). What is
  hidden is left to throw its shadow (`LandShownStep.Hide`). The palms', forest's, plants' and cliffs' drawers ask the same hills, each by its
  own `HiddenBoxes`: its boxes are answered on the hills' worker, so a drawer reads an answer and never asks `HillsSeen.Hides` box by box. **Gotchas:** the hills
  answer for the main camera only, so another camera sees what is hidden from it as missing; squares in a hole (fine ground, broken rock) hide nothing.
  The village's shadows are `VillageShade`'s (`ShadeCells`), the palms' `PalmStand.Shaded`'s. A draw takes the dots' word only while something in it
  fades (`StandInFades`): a new user of `StandInClip` must set it. Counts: `ashorelaid.dll where <seed> [-all-new]`.
- **What the bigger island's views cost, won back (B409):** a flat tile (the sea's floor round the island,
  `DrawnGround.Flat`) casts no shadow; the rocks, one mesh for the whole island before (214k triangles on the grown
  home, drawn into every shadow cascade from anywhere near it), are drawn in squares (`RocksStep.Square`, 128 m, cut
  on the worker; the collider keeps the one mesh); together looking down off the start 2.39 M to 1.11 M triangles. The
  ground's shader works out a path's trodden colour only where the ground is worn (`worn > 0`, the cracks' `fwidth`
  taken before the branch) and the wet sand's warp only near the wet square (`WetSandNear`); the path kit's verge
  (`PathVerge`) stops after its first three noises where it is wholly grass or wholly earth; the grass's blades
  (`Grass.shader`) skip a root that cannot reach the shell before reading its verge, and a fragment where no grass grows
  at once. Each gives the same picture: only work whose result was thrown away is skipped.
- **The grass asks the cheap questions first (brief 561):** standing in grass its eight layers are the dearest thing on an island (the moor's beach, 72 frames), so `Grass.shader`'s `Frag` goes from the tuft's height to the
  kept ground, the tufts' shares and the floor (`FloorLetsGrass`), and only then looks for blades, each left out by its place before its path is read. A new term goes after what can throw the dot away without it. A dot leaves early
  (`NothingRound`) only by the very value `clip` was just given, and a share of exactly nothing passes `clip`: ask `> 0.0` (`GrassLeavesEarlyTests`; else black patches). Prove it with `--count grassfoot` and pictures before and after.
- **The near ground packed off the main thread (T79):** `GroundStep.Make` (on the island maker's worker) packs the near
  ground's vertices as the mesh holds them (position, normal, colour and the made island's look, one interleaved
  buffer, `GroundStep.Packed`, `PackedLooks`) and its bounds, so `GroundStep.Raise` on the main thread is one copy into
  the mesh (`SetVertexBufferData`, no bounds worked out there); the mesh is the same as before, vertex for vertex.
- **The ground's collider in tiles (I31):** a ground grid whose mesh is over the physics' fast midphase limit (Unity
  counts it in indices, 2,097,152: the valley isle's 649 x 649 points, 839,808 triangles, tripped it, as did a large made
  island's 949 x 949) is collided as square tiles of whole quads (`GroundTiles`, `Scripts/LandPlan/GroundTiles.cs`; cut
  on the worker in `GroundStep.Make`), neighbours sharing their edge row of points, the drawn mesh still one; the tiles'
  `MeshCollider`s sit on a child `Ground, solid` with no `MeshFilter` (a `MeshCollider` added beside one takes and cooks
  its mesh first) and are all in `RaisedIsland.colliders` (`Islands.IsGround`). The valley isle: 4 tiles of 209,952
  triangles; baking them 182 ms against 211 for the whole, making them 4 ms on the main thread. A smaller island stays
  one collider on its ground, as before. `core/Tests.Landplan/GroundTilesTests`.
- **What is solid is drawn dearest last.** The ground (`Land.shader`) is the dearest dot of an island and lies under everything, so its queue is `AlphaTest+20`: after the rocks, the grass, the leaves and the tree pictures, and a dot of ground that they hide is not worked out. What lies on the ground and blends with it comes after it (footprints `+30`, ground marks `+31`), and so does the hull's mask (`+35`), which asks what is before it. The grass draws its shells from the top one down (`GrassShells.Draw`) and its triangles nearest first (`GrassPlan`), for the same reason.
- `Land.shader`: the ground coloured by height and slope: sand, grass, rock,
  reef. Its patterns and noise are read at the place on the island from its middle (`local`), not the world's, so
  they keep their precision far out at sea. It has a depth pass because the sea reads the camera's depth to see the
  bed through the water: the ground must be in it.
- `Islands.Look(atOnce)`: `atOnce` waits for the building's work, for use out of Play mode, where nothing ticks to
  pick it up later. `Islands.HeightAt` gives the deep sea's floor off every island.
- **The valley isle's file (I20; GLOSSARY: valley isle).** The 5e game's valley isle comes in as its island file,
  `unity/Assets/StreamingAssets/ValleyIsle/` (`island.json`, the header; `island.bin`, 1728 x 1728 int16 heights in
  0.125 m then a `MadeLook` byte a cell, rows from the north-west corner; the format is the 5e game's, "The island
  file" in https://github.com/anweather/5e-compatible-game/blob/chem-core-0.1.1/docs/design/engine-in-boat-game.md), with `island-file.json`, the 5e manifest it was checked
  against and where it came from (the tag and its commit). `node tools/make/valley-isle.mjs sync <the 5e clone> <tag>`
  makes the file with the 5e game's own tool at that tag (`dotnet run --project core/Island.File`, in a copy of the
  tag's tree: about 20 s) and copies it in only when each file's bytes and SHA-256 are the tag's manifest's; else it
  refuses and copies nothing. `check` (the lint runs it) fails a copy that is not those bytes. Kept raw, not deflated
  or in LFS: git stores it deflated anyway (0.9 MB in the pack for the 8.9 MB file, the same as a deflated copy), the
  game reads it with no zlib and the hashes are the 5e manifest's own; in StreamingAssets Unity imports nothing of it
  and the build ships it as it is. The boat builds from its own copy: nothing reads the 5e repository at build time.
  **Its ground (I21):** `IsleFileGround` (`Scripts/LandPlan/IsleFileGround.cs`, an `IMadeGround`, `IslandSource.cs`):
  `IsleFileGround.Read(folder)` (or `Of(header, rows)`) checks the header against the rows (the cells, the looks' names in
  `MadeLook`'s order, the highest and lowest) and answers the plan's questions: `Shape` the height between the cells'
  middles, `rock` 1 on a cliff cell, `ashore` metres in from the sea joined to the file's edge (negative out at sea, a
  chamfer distance worked out once), no coral; `GroundAt` and `UnderAt` the look of the cell a point is in (sand between
  the cells' middles toward a beach cell), `Peak` the highest cell (165.375 m at chem-core 0.1.1, 251 m east and 247 m
  north of the middle), no ways, the looks a plain palette (`IsleFileGround.Plain`) until the island maker dresses it.
  `IslandCheck.Landings(height, ground, from)` and `Landable` take any ground, so the landing check runs over the file:
  its landings at chem-core 0.1.1 are 81 degrees (over 51), 165 (over 102, from 114 to 216: the valley's south-east beach
  lands at 135, 385 m east and south of the middle), 237, 273 and 0.
  `core/Tests.Landplan/IsleFileGroundTests`.
  **Its beaches (455):** the file's land begins a metre over the sea, a bank it marks as a line of `Cliff` one cell wide with the
  sand behind. `Eased` (`IsleFileBeaches.cs`), taken as the isle is handed in and as its chemistry reads it, makes that line
  sand and lets the sand out at about one in fifteen above the water and below, in an eighth of the file's height unit; the file
  itself is never changed. `IsleFileBeachesTests`.
  **Its coast (#1720, `-valley-coast`, off):** the file's isle is nearly a square with three straight sides. `Shored`
  (`IsleFileCoast.cs`), taken before `Eased`, gives it bays, capes and rounded corners by moving where a cell is read from; the
  valley, the five circles its places stand in, its two streams and the landing are the file's own, cell for cell. `dotnet run
  --project core/Islands -c Release -- valley <png> 960 -valley-coast` draws it. `IsleFileCoastTests`.
  **Its place (I22, D55):** fixed from home, the same in every world: `IslandPlan.ValleyCentre`, 12,250 m at 315 degrees
  from the home island's middle (`World.HomeCentre`, not the dock head, so no seed moves it), (-8,662, 8,962). The plan
  is `IslandPlan.MakeValley(seed, ground)`: a `High` plan whose `made` is the file's ground and `half` the file's square
  (1,296 m). `IslandWorld.ValleyGround` hands the ground in; with it, `IslandWorld.Valley(seed)` keeps the plan with the
  seed's other kept islands and `Near` hands it out; without it there is no isle (play hands it in since I24).
  Its place is kept either way, so the other islands are the same whether it is there or not: the plan's squares drop an
  island within `ValleyClear` (250 m) of its reach (`ValleyReach` 1,840 m, the square's corner; `CrowdsValley`), and the
  island maker lays its islands clear of it (`IslandWorld.HandMade(seed)`: the home island, the wreck cay, the forest
  island and the valley isle's place, the one list the game, `NearestCity` and the core's tools hand `IslandLayout.All`).
  No island of seeds 1 to 60 is dropped or moved but in seeds 40 and 47 (an island maker's island within `Apart`).
  Its landing is the valley's beach, by bearing for this isle only: the ray in at `ValleyLanding` (135 degrees) first meets
  land on the spit at the inlet's mouth, (385, -385) m from its middle; the landing is the inlet's inner beach past it (I29,
  the user's ruling of 2026-12-05), (219, -219) m, world (-8,443, 8,743), facing home. `core/Tests.Landplan/ValleyIsleTests` (five seeds:
  the same place, clear of every other island by 317 m or more with the cities' grown land, the other islands the same
  with it and without).
  **Its dress (I23):** `ValleyIsleDress.Of(ground)` (`Scripts/MadeIslands/ValleyIsleDress.cs`): the biome by the maker's
  climate at the isle's place (green downs), its nature (`IslandNature.For`), its looks on the beaches and the green
  ground outside the valley (`Dressed`; `IsleFileGround.Dressed(outside, keptHalf)`: another palette outside a kept
  middle square, the valley's 864 m keeping the file's, blended into the dress over `ValleyIsleDress.Blend` (60 m) outside
  it with a smoothstep, so no straight seam of green shows at the valley's edge, I30; `tools/views/near/valley-seam-views.txt`), and in each of the user's five circles (`ValleyIsleDress.Circles`,
  `docs/design/studies/valley-isle/`) one site or sight its ground suits (`places`). `Ground` is the dressed ground to
  hand in as `IslandWorld.ValleyGround`. Nothing changes a height. The plan's picture: `dotnet run --project core/Islands
  -c Release -- valley <png> [pixels]`. `core/Tests.Landplan/ValleyIsleDressTests`.
  **Its five places built (#1557, not in play yet, #1570):** `ValleyIslePlaces.Of(dress)`; the drawn ground is a 4 m grid,
  so nothing is dug but the mine's cut, one cell wide and roofed with turf at the hill's height, and the keep's strongroom
  is under a hall raised a floor. Pictures: `dotnet run --project core/Islands -c Release -- valley-places <folder>
  [pixels]`; `docs/design/studies/valley-isle/places.png`; `core/Tests.Landplan/ValleyIslePlacesTests`.
  **In play (I24):** `ValleyIsleInPlay` (`Scripts/MadeIslands/`, before the scene loads, in every world, the island
  maker's islands on or off) reads the file from StreamingAssets, dresses it and hands it in
  (`ValleyIsleDress.HandIn(IslandWorld.Current, folder)`), logging `VALLEY ISLE handed in ... in <s> s`. Its landing in
  play is `IslandPlan.ValleyShore(valley)`: the ray in at `ValleyLanding` marched 1 m at a time, the land met after its
  last stretch of the file's open sea (`MadeLook.Sea`; a lake does not count): the inlet's inner beach, not the spit
  (I29). The spit stands across that bearing, so a boat comes in on `IslandPlan.ValleyApproach`: the bearing nearest
  135 whose way from the beach out to `ValleyOff` (300 m) is all at least `ValleyApproachDepth` (1.6 m) deep past the
  last 40 m (114 degrees). The testing jump `Castaway.SkipToValley` (the Debug page's "Go to the valley isle", shown only
  when the isle is handed in) puts the crossing's boat `ValleyOff` off that shore on that bearing, heading in, with a
  fair wind toward the beach. The plan's picture marks the landing magenta, the boat's way in cyan and the spit an
  orange ring. The maker's islands keep their arc's middle. The views take `valley:<east>,<north>,<up>` (metres from its middle,
  over the ground; `tools/views/near/valley-isle-views.txt`), and the bench `-bench-isles` (the valley isle and the
  forest island each 1 km off its landing, on its beach and 400 m inland). The sites the dress lays are in its plan
  only: like a made island's minor and major sites, nothing draws them in play yet.
- **The fjord island (C168, the core only; GLOSSARY: fjord island, site ground).** `FjordIsland.For(seed)`
  (`Scripts/IslandMaker/`, plain sums, not in the game): fixed from home as the valley isle is (D55's way), its middle
  `FjordIsland.Centre`, `Away` 50.5 km at `Bearing` 10 degrees from `World.HomeCentre`, in the cold band; the place clearest
  of the maker's islands, the plan's own and the sea lanes over seeds 1 to 20 (`fjord-island place 20`: 907 m past the
  layout's apart and a lane's kilometre at worst, `FjordIslandTests.ItsPlaceIsClearOfEveryOtherIslandAndTheSeaLanes`, long).
  Its ground is a `SiteGround` (`Scripts/IslandMaker/SiteGround.cs`: a ground's heights in its own frame, its kept bounds,
  its blend, its place and turn; `Blended(p, own)` is the site's own height inside the kept bounds, the island's own past
  the blend, a smooth step between) holding `FjordGround` exact over x 240 to 700, z 300 to 910 of the test ground's frame
  (the fjord village and the fjord town), turned so the inlet's mouth faces home; round it `OwnSite`: the test ground's
  trough carried on to the coast (`Main`, the valley's head lifted north of the kept ground; `Trough`, worked only within
  `MainFar` 650 m of its line, unworn past the blend; ending at its sill, `MainSillAt`, 19 m deep at the coast), a second
  inlet winding to a round head with its delta (`Second`, `secondLine`, resampled by its true length, `secondApex`; its
  width breathing with a narrows on its two sides apart, `SecondHalf`; its bed a sill at the shore, `secondShore`, a basin,
  a threshold at the narrows and a second basin, `SecondBottom`; skerries off its mouth clear of its boat's way,
  `MouthRocks`, `SecondLaneClear`), the coast as a squared ellipse 2.0 by 2.6 km wobbled by the seed with plain noise and
  coves over the ground (`Inland`, `Ragged`, `Cove`, a cove only near the coast; held out either side of the main mouth,
  `GateNear`), the strandflat 0 to 330 m wide, narrowed toward the weather (`WorldSites.WeatherFrom`) and gone at the
  mouth (`StrandWidth`), cut into low islands by tidal channels and sounds (`Sounds`), the fells (`Plateau`: `summits`
  of their own heights over cols at `ColBase`, horns and aretes on the high ground, knobs scoured along the rock's
  `grain`; `Land`: the rise from the strandflat, a cliff where it is gone, steeper at the gate, spurs down the flanks;
  `Grained`: the kept walls' ribs and ledges on steep ground, a summit's steep flanks too), the east massif cut from sea
  to sea by a through valley (`through`, `Pass`: a U with its col at 130 m), side valleys (`valleys`, `FjordValley`: a U
  from a cirque whose head wall stands over its sides, its floor knobbed, closed by a lip with an outlet's notch and
  stepped down to the valley, a stream's channel down it, a tarn in about one in three, hanging over an inlet with a
  gully, opening on the strandflat or flooding into a bay), skerries where the grain's relief rises over a level that
  climbs offshore (`Relief`, `Sea`, `Skerries(step)` counts them), none within 120 m of the main lane or 60 m of the
  second's (`LaneRoom`), an outer reef about 420 m out off the wide strandflat, broken, awash and breaking (`Reef`,
  `Breaking`), and the shelf falling steeply off the cliffs (`Shelf`). `CoverOf` gives the covers outside the kept ground
  (tarns, streams, the delta's stream; the shore by `Shore`: sand or mud only where `Shelter` is high (an inlet, the
  through valley's bays, a flooded valley, a cove in the lee) and on the delta, bare rock on the weather's shore by
  `Exposure`). `Skyline` and `Peaks` read the skyline from the sea. `LaneLeast`, `LandsAtTheSlip` (the lane up the inlet
  and the river to the fjord village's slip, `IslandCheck.Landable` at its end), `Grid(step)` (893 x 893 at 4 m in about
  1.1 s on 4 threads). Pictures: `dotnet run --project core/Islands -c Release -- fjord-island <folder> [seed]`, kept in
  `docs/design/studies/settlements-in-the-world/fjord-island/`. Tests `FjordIslandTests`, `SiteGroundTests`. Not in
  `IslandWorld`, not raised: the steps into play are in that folder's README.
- **The Evening Door (#1625, D64; GLOSSARY: Evening Door; the core only, raised by nothing yet).** Its place and what is
  kept clear are `World/EveningDoorPlace` (42,000 m due east; `Kept`, the circles in `IslandWorld.HandMade`; `Quiet`, read by
  `WorldSites` for cities, great sites and lanes, and by `WorldSites.NobodyLivesOn`, which `MadeIslands` asks), in every world,
  the Door handed in or not. Its files
  are `StreamingAssets/EveningDoor/` (`island.json`, `island.bin`: 640 cells of 2 m; `arch.json`, `arch.bin`), written by
  `core/Experiments/E1625`'s `e1625 isle door <folder>`: change the shape there and write them again.
  `EveningDoorHanded.Read(folder)` gives the `EveningDoorIsle` (`IslandMaker/EveningDoor/`): its `shape` (an `IslandShape` whose
  site is the whole file, with its own `inland` and `wet`), the marks, `Home(seed)`, `LaidVillage(seed)`, `Clear(eye, way,
  radius)` (is a line of sight open, arch and all). `DoorArch.Shell(Drawn | Solid | Far)` is the mesh, the collider's and the
  far shape's, each closed and facing outward with `thick` a vertex; `DoorWind` the wind in the gap and the ring and its
  sign. `HandIn(world, isle)` hands its ground to the plan; do not call it before the arch is drawn, or the way in is a gap.
  Tests: `EveningDoorTests`, `EveningDoorPlaceTests`, `EveningDoorSeenTests` (the ship, the sun, the wind); tool `evening-door
  place|chart`; study `docs/design/studies/evening-door/`.
  **The new home on it** (#1631, `-new-home`, off): `City/Game/CLAUDE.md`, "The new home rising"; its trees keep off what stands or will by `KeptLand.clear`, its
  trodden ground is coloured as the island is raised (`NewHomeLaid.Worn`), so ways worn since show when one comes back.
  **Its broken rock** (#1660, `-evening-door-rock`, off; `MadeIslands/EveningDoorInPlay` hands the island and rock in as the game loads): `DoorRock` (`LandPlan/`) reads `rock.bin`, made by
  `core/Experiments/E1660Door` in about 35 minutes and kept in git (`StreamingAssets/EveningDoor/`): 48 m cubes of skin at four finenesses, the whole ring once for the far view, the
  feet's skin, the stones, and the ground's heights where the rock changes them (`Ground(p, out height, out rocky)`; where all four
  corners are rocky the ground is not drawn). `LevelAt(cube, eye)` says which fineness, `Shell(skin)` gives the mesh with its `curtain`
  (draw it where a neighbour shows another fineness), `Shows(stone, eye)`, `Ledges()` for plants. Painted by `Land/Shaders/BrokenRock.hlsl`,
  all its stone but the heaps by `RockColumns.hlsl` (keyword `_ROCK_COLUMNS`, set on the Door's material alone).
  **In lava flows** (#1660, `LavaFlows`): a dozen flows in sight, one dip; `DoorBig.InFlows` cuts the great shape into steps, a flow at a time, each standing back from the one below by a ledge of its own
  width and by gullies that run down through several; `DoorBody` gives each flow its red soil eaten back, columns, crooked mass and rubble. The shader paints from the same table, and the wet dark
  runs of its three threads (`FlowWetted`); the water itself is `BlownFalls`.
  **How high it looks** (#1660): `CliffAirStep` draws two meshes, a draw each, moved wholly by their shaders: `CliffBirds` (white birds at true size, out from `OutFrom` to `OutTo` and not in a storm;
  `-no-cliff-birds`) and `BlownFalls` (the threads as ribbons from lip to lip, traced on `rock.bin`, carried and torn by the wind at the island; `-no-falls`). Their C# and HLSL hold the same numbers
  (`CliffAirTests`). The rock's paint lays haze low on it (`ColumnUnsprayed`) and its far grain is never coarser than a column or two and a half dots. Trees over 40 m are `WindClipped`. The great blocks
  (`DoorBlocks`) are loose stones like the rest; `RockShoals` lays them and the wall's shelf into the bed the **surf** alone reads, so white water costs nothing new. A cell of the ground's
  grid that would hang down the wall as a flap (`DoorCliffs.Flap`) is a hole where rock stands under it. `docs/research/experiments/1660-how-high-the-door-is/`.
   `e1660door holes <folder>` counts from each eye where the inside of the rock shows. `docs/research/experiments/1660-the-door-in-flows/`.
  It takes `arch.bin`'s place. `docs/design/studies/evening-door/rock/`.
- **The near isle (#1571, D61; GLOSSARY: near isle; raised in play behind `-near-isle`, off).** Its place is
  `IslandPlan.NearIsleCentre`, 7,400 m at 335 degrees from `World.HomeCentre`, (-3,127, 7,007), kept clear whether its ground
  is handed in or not (`IslandWorld.HandMade`, `IslandPlan.CrowdsNearIsle`; `NearIsleReach` 330 m, `NearIsleClear` 250 m).
  `NearIsleHanded.HandIn(world)` (`Scripts/MadeIslands/`) hands in its ground, a `MadeGround` on the plan's own grid; then
  `IslandWorld.NearIsle(seed)` is its plan and `Near` hands it out, as the valley isle's (I22). Its shape is
  `NearIsle.Isle.shape` (`Scripts/IslandMaker/NearIsle.cs`): an `IslandShape` from a fixed recipe, whose `site` is the
  village's ground. **`IslandShape.site`** is any island's site ground: `Height` gives the site's own height inside its
  kept bounds and blends over its blend, and the ground's look follows the height there; null, an island is as it was.
  **`IslandRecipe.reefFlat`** is the share of a reef's width that is a level top (0, a ridge, for every rolled island: a
  boat's landing check can step over one between its samples, so such a reef closes nothing); the near isle's is 0.6,
  so its one landing is the gap (42 m wide at a raft's draft). The village: `NearIsle.Isle.Village(seed)`, in the site's
  frame (the fire at the origin, the sea up the page); `NearIsle.Isle.site.ToIsland` takes a place to the isle's frame, and
  the plan's `centre` more to the world's. Tests `NearIsleTests`, `NearVillageTests`, `NearIslePlaceTests`,
  `NearVillageTradeTests`; tools `near-isle <folder> [seed]` (its pictures and the sheet) and `near-isle-place [seeds] [reach]`
  (the search for its place); pictures and the steps into play: `docs/design/studies/settlements-in-the-world/near-isle/`.
- **The near isle in play (`-near-isle`, off; written and compiled against Unity's assemblies, not yet seen).** `NearIsleInWorld`
  (`City/Game/`) hands in `NearIsleLaid` (`MadeIslands/`) before the scene loads: the isle's shape, and nothing else until one
  is near. `NearIsleLaid` is the plan's ground and its **laid land** (`ILaidLand`, `IslandPlan.laid`): the village's trodden
  ground, its worn ways, its palms (`NearIslePalms`, none with nuts) and where nothing wild grows, so the raising steps dress
  it with no step of its own. The village is laid on the grid's own heights, in the isle's frame. Within 12 km `NearIsleMade`
  is made on a worker (the light step's levels, the far block, lamps, solids); the block and lamps stand beside the far shape
  (`FarShapes.Beside`, now with a night of its own, `litBy`); once the isle is raised `NearVillageShown` draws `TownSeen`'s
  levels, lays `NearSolids`, hangs the lamps, lights the fire and makes the landing's two posts. Its people are `NearPeople` (a
  `VillagePeople`) living `NearVillageAlive`: `NearCast`, `NearDays`, the gleaners' raft, Maru's coming down (`Meet`). The
  stall's rules are `Asks/NearStall`, called by nothing yet, as home's. Tests `NearIsleLaidTests` (a body walks to every door),
  `NearIsleMadeTests`, `NearIsleInTheSeaTests`, `NearVillageAliveTests`, `NearStallTests`, `NearIsleMarksTests` (the core's raft
  in by the leading marks); pictures `tools/views/near/1571-near-isle-views.txt`.
- **The ordinary islands' homes in play (`-island-homes`, off; needs the made islands; compiled against Unity's assemblies, not yet seen).**
  One way for any **small place** on an island. *Laid:* as an island is made whole (within 5 km, on the maker's low worker) `HomesLand` lays its
  farmstead, hamlet or small village (`HomesMaker`) on the very grid the game draws, works the pads into the ground, and is the plan's `made`,
  `laid` and `bare`: trodden yards (`VillageGroundMap`), worn ways, nothing wild in them, and a fine skin over every pad and bed
  (`IWorkedLand.Fine`, the made ground's looks carried on it). A place with a fault is left out and named. *Drawn:* within 4.4 km `HomesInWorld` makes
  each place's plain half on a low worker (`SmallPlace`: `TownLight`'s levels, one far block, solids, lamps, hearths); then its homes smoke
  (`SmallPlaceSmokes`, one draw) and its block and its landing's one lamp stand beside the far shape (`FarShapes.Beside`). While the island is raised
  `SmallPlaceShown` draws the levels, 2.5 ms a frame at most, lays the solids, 40 a frame, and hangs the lamps: the landing's always, the
  doors' within 300 m, the rooms' within 45 m. *Lived in:* within 650 m `HomesPeople` (a `VillagePeople`; the bodies' files read once for all) lives
  `HomesAlive`: `HomesFolk`'s places by the hour, `HomesWalks` between; a boat within 300 m of the landing brings the children running and a
  grown one behind; 40 s after she lands they go back. *Asked:* `HomesTalk.Said` is raised once a visit with what the place knows; the
  stall's rules are `Asks/HomesStall`, called by nothing yet, as home's. **The near isle can stand on it:** give `SmallPlace` its settlement
  plan and ground and hand that to `SmallPlaceShown`; its `ILaidLand`, its people and its raft stay its own. `HomesLandTests`,
  `HomesAliveTests`, `HomesStallTests`; counts `islands homes-counted`; pictures `tools/views/near/island-homes-views.txt`.
- **A village in all weathers (`-village-weather`, off; compiled, not yet seen).** Home, the near isle and the ordinary islands' homes by the same lines:
  nobody walks through anybody, a shower is lived hour by hour, somebody watches in fog. Home alone has the hour before a storm, its sounds and its
  taken-in mats drawn; the near isle has the lid on its fire, its hung flax in and its white pans under covers (`NearVillageShown.InTheRain`; the covers are on every night too); both and the ordinary homes have wet ground. `City/Game/CLAUDE.md` says what is where.
- **The forest island (B147; GLOSSARY: forest island).** `IslandPlan.Forest(seed)`, one plan a seed, kept (as
  `Wreck`): kind `IslandKind.Tall`, its ground made by `TallLand` (the same file), which `Shape` hands it to; no flax
  (`Flax.Grows` wants `High`), no palms, no reef, no land or sea breeze yet (`LandAndSeaBreeze.Share` gives a new kind
  0). **Its place, fixed by rule:** its middle `ForestAway` (6 km) from the village's dock head on `ForestBearing` (160,
  south-south-east, since W17: 25 before, north-north-east, past the wreck island 650 m out, placed for the early wind
  before the wind belts; home lies in a return belt, the user's ruling of 2026-11-29), the same for every seed. The bearing is the
  rule's answer for seed 1 (as `WreckBearing` was): of the bearings 5 degrees apart whose first kilometre from the dock
  stays off the home island's land, those whose swell (`SeaWaves.FarSwell`) never comes within 30 degrees of dead ahead
  or astern over the world's first 12 hours, the one with the most of the dock's wind (by strength, `WeatherAhead`)
  45 to 135 degrees off: a reach both ways, 0.96 of those hours in the belts' wind (0.91 at 155, the bearing W16 found
  before the island stood there: the squares' islands are kept 2 km clear of it, so its new place changes which of them stand
  near, and their breezes turn the dock's wind), the swell never nearer than 62 degrees.
  **Its shape:** in its own frame, `along` its length and `weather` (toward `-WeatherCells.Steering`, as
  `GroundLayers.WeatherFrom`) across it, an oval 900 by 500 m (`TallLand.Long`, `Wide`, a shore ragged by noise); a
  ridge `RidgeOff` toward the weather with a peak `Peak` (150 m) on it, gullied; on the weather side the shore is a
  cliff `WeatherCliff` (about 55 m) that falls in `CliffFall` (2.5 m) to `WeatherFoot` (30 m) and on to `Deep` (60 m);
  the lee shore lower cliffs (`LeeCliff` 10 m) into 6 m of water; on the lee one cove (`CoveRound` 70 m round, biting
  `CoveBite` 90 m in) with the island's only beach, `BeachRise` (0.07) up from the water for `BeachRun` (22 m) on a
  shelving sandy floor (5 m deep 50 m out). A valley runs from the cove's head (the stream's mouth) to under the peak
  (the spring, `SpringShare` of the way, `SpringBelow` 12 m under the ground there), its floor rising `ValleyRise`
  (0.16), its sides `ValleySides` times the distance squared; at `FallsShare` of it (90 to 140 m up from the mouth)
  the floor steps up `StepHigh` (18 m) sheer for `FallsWide` (12 m) each side of the stream, eased into a walkable
  ramp beyond (`FallsRamp`): the waterfall's step (B151). Beside the falls, `LedgeAside` (30 m) on the seed's side,
  the shrine's ledge levelled at `LedgeShare` of the step (B154); on the cove's other side the logs' slope (B152), a
  straight chute from the beach up whichever of `LogAngles` climbs `LogRise` (30 m) soonest. `rock` is the cliffs and
  the shore but the cove, and the falls' face. **Named places** (world x, z; `tall.Moved` with the plan over the seam):
  `top`, `cove`, `landing` (dry sand 1 m up) and `landingWater` (1 m deep, a boat's place), `streamMouth`, `spring`,
  `stream` (spring to mouth, 4 m apart), `waterfallFoot`, `waterfallTop`, `shrineLedge` (`shrineLevel`), `logFoot`,
  `logTop`. **The way in** (B155): `Mouth`, 250 m out from `landingWater` along the cove, and `Approach(from)`, the
  marks from a far place to `landingWater`: round the island on an ellipse 1.2 times its size and 200 m wider
  (`RoundClear`), a mark every 30 degrees of it from where the line from `from` touches it, then the mouth and the
  landing's water. The straight line from the village crosses the island on seeds 1 to 5; the way keeps 60 m of
  water under it until the mouth (`ForestIslandTests`). **Kept clear:** `IslandPlan.For` gives no island to a square whose island's ground would come within
  `ForestClear` (2 km) of its ground (`ForestHalf`); seed 3's flax island (square 0, 1) was one, so its flax island
  is now the next nearest. `Near` finds it as it finds the wreck island (over the seam too), so `Islands` builds it
  within `Reach.BuildWithin` (3.2 km) of the view like any other: its grid 301 points a side at 4 m. In the core (seed 1)
  its ground, layers and palms take about 80 ms against the home island's 400 (its palms). `ForestIslandTests`
  (core): place and bearing for seeds 1 to 5, the bearing's rule, size and peak, the weather cliffs and the water 20 m
  out, the one beach, the named places on land and reached on foot from the landing (`HillPath.WalkableDrawn` on the
  drawn grid), the stream running down over the step, 2 km clear, found by `Near`, the curve of the world over the
  crossing, the cost. **By the curve of the world** (the Earth's radius, as the shaders draw the horizon) both islands
  stand over a raft's horizon from the whole crossing: the peak sinks only 48.6 km off, the home hill 20.9 km.
- **The tall forest (B150; its drawing at "Drawn" below; GLOSSARY: timber tree, resin tree, windfall).**
  `ForestTrees.Place(plan)` (plain C#, in the core) gives the forest island's trees from its plan (`plan.tall`) and
  its seed, nothing for any other island; cheap enough for the island's worker thread (seed 1: about 170 ms in the
  core for 2,890 trees), so `Islands` can call it beside the palms. Each `Tree`: its `kind` (`Timber`, `Resin`,
  `Windfall`), `foot` and `tip` (the island's own frame, as the palms: x, z from `plan.centre`, y world height; a
  standing tree's foot `Sink` 0.3 m under the ground as drawn, `IslandPlan.DrawnAt` on its grid, its tip up its
  trunk; a windfall's two ends lying on the drawn ground, its radius up, end to end for B152's loose logs), `turn`
  (degrees about up, for the drawing's variety; a log's way along), `height` (a log's length), `girth` (round the
  trunk, m; `Across` its thickness) and `lean` (degrees off upright, toward `leanTurn`, mostly downhill; 90 for a
  log). **Timber:** on a jittered `Cell` (7 m) grid, 25 to 35 m (taller where sheltered, lower down), girth 0.085
  to 0.12 of the height, lean under about 3 degrees; trunks at least `Apart` (5.5 m) apart, `ValleyApart` (4 m)
  within `ValleyReach` (40 m) of the stream, where nearly every cell has one; fewer on the weather side and the
  high ground (from 0.6 of the peak's height, down to half). **Resin:** placed first, `ResinApart` (9 m) from any
  tree: 4 to 14 m either side of the stream (`StreamShare` of every 8 m) and at the forest's edge on the lee
  (`ShoreClear` to `EdgeTo`, 6 to 24 m inside the shore, a share `EdgeShare` of a 14 m grid); 14 to 22 m, girth
  3.5 to 6 m, lean 3 to 10 degrees. **Where none stand** (`CanStand`, `InTheWay`): under `Dry` (4 m) or within 6 m
  of the shore (so none in the water nor on the beach), on rock (`MostRock` 0.3: the cliffs and the falls' face) or
  ground steeper than `Steepest` (1.2), within `LandingClear` (18 m) of the landing, `WayClear` (3.5 m) of the way
  (`Way`: the landing, the stream's mouth, up beside the stream to the waterfall's foot and on to the shrine's
  ledge; the forest island has no drawn path yet), `StreamClear` (3 m) of the stream, `FallsClear` (10 m) of the
  falls, `LedgeClear` of the shrine's ledge, or `ChuteClear` (12 m) of the logs' chute (left open for B152's
  logs to come down). **Windfalls:** `FewestLogs` to `MostLogs` (3 to 5) from the seed, 12 to 22 m long, lying
  within `LogAcross` (10 degrees) of straight down the logs' slope and `LogAside` (3.5 m) of its line, none through
  another; more after a great storm is not built. `ForestTreeTests` (core): the table by kind
  (`ForestTreeTests.Table(1)`), timber closer in the valley than elsewhere and on the slopes, the resin trees only
  by the stream and at the edge, none in the water, on the cliffs, the beach, the way, the landing, the stream, the
  chute or the ledge (seeds 1 to 5), the windfalls on the slope, lying on the ground and reached on foot from the
  landing, the same every run, the cost. Seed 1: 2,852 timber, 36 resin, 5 windfalls on 34.6 ha of land (84
  standing a hectare); timber heights 25.1 / 31.1 / 35.0 m, 121 a hectare in the valley against 99 elsewhere.
  **Tops that vary (L18):** each tall tree's height (its kind's, as below) is then times `ForestTrees.Tops`: up to 18%
  taller in a hollow and as much lower on a ridge (the ground 16 m round against its foot, full at 4 m), 0.86 on the
  weather side, 0.78 to 1.14 by its stand (`Stands`, a seeded noise over 45 m), and 2% of timber and pines emergent at 1.3
  to 1.45 times; none stand in a gap where one fell (`InAGap`, 30% of 55 m squares hold one, 6 to 11 m across). The far
  shape takes the same tops, so the skyline does not change as one sails in. Seed 1: timber 28.4, 31.2, 34.0 m (the lowest
  tenth, the middle, the tallest tenth) before, 23.0, 28.1, 33.8 after; 30 m squares' mean timber heights 30.4 to 32.2 m
  before, 24.6 to 33.2 after; in hollows 31.5 against ridges 30.6 before, 30.9 against 24.8 after; 5 emergent trees of 2,845
  before, 60 of 2,788 after (`ForestTreeTests.TheTopsVaryAsAWoodsDo`). Pictures: `node tools/views/views.mjs
  tools/views/near/l18-views.txt <folder>` (`unity/Builds/pictures/L18/`).
  **Its own kinds (B213):** each tall tree of the timber pass is made, by where it stands (`ForestTrees.Habitat`, its
  place in the list kept, so B152's resin trees keep their numbers), a **pine** (on the high dry ground over 0.55 of
  the peak and the weather cliffs' tops within 60 m of the shore, 65%: 22 to 30 m, a bare reddish trunk, a high flat
  crown of dark needles), a **spruce** (in the valley within 40 m of the stream, 60%: 14 to 24 m, close tiers of
  blue-green branches to the ground) or an **aspen** (in stands where a slow noise says, off the ridges, 80%: 11 to
  18 m, a slender pale trunk with dark marks, a light green crown), else timber. After them the growth under the
  trees (`AddUndergrowth`, a 4 m grid): bushes, ferns (more in the valley) and young spruces, likelier where the
  canopy within 7 m is open and thin (15%) within 4.5 m of a spruce, none at a trunk. Seed 1: 1,888 timber, 483
  pines (256 on the high ground), 56 spruces (all by the stream), 418 aspens, 36 resin, 5 windfalls; 3,073 bushes,
  2,952 ferns, 1,335 young spruces; placed in 345 ms on the worker thread. `ForestStand` draws every kind
  (`ForestShapes.Of`), the low ones only within 110 m (`LowDrawn`) and casting no shadow (the young spruces do);
  `ForestFar` lays only the tall ones' crowns, so the island far off is the same dark peak. Trunks are solid as
  before (the young spruces too; bushes and ferns are walked through). `ForestKindsTests` (core) prints the counts by
  kind, wetness and height.
  **Drawn (B150):** `ForestShapes` (plain C#, in the core, `Scripts/Look/`) makes the shapes from numbers, colours in
  the vertices (alpha: how glossy): a timber tree (a 30 m reference: a straight grey trunk whose foot flares into six
  root ridges running 1.6 to 2.5 m out and into the ground, `ForestShapes.RootFlare`, a crown of eighteen rough leaf clumps
  over nine limbs from 0.6 of its height, `Leafy`, 1,248 triangles; plain, 140; L12, the user: the five flat buttress fins
  read as "a tripod" and the eight smooth heaps as "blobs"; the near crown's widest reach and mean held to the plain
  one's, 9.6 m, so the hand-over does not pop), a resin tree (18 m: a thick gnarled trunk with two bands of glossy amber
  resin weeping down its lower 8 m, a wide low crown of sixteen clumps; 802 and 150), an aspen (twelve small clumps; 536
  and 98), the undergrowth's bush (six rough clumps and sixteen leaf sprays, 244 triangles; since L13 the home and
  wreck islands' bushes are their own, `PlantShapes.Bush`: six woody stems bending out from the foot, five twigs on
  each hung with eight small leaves turned every way, lighter at the outside, round a small dark core, about 1,350
  triangles, so close up it reads as a leafy shrub and not a faceted lump with spikes); since L14 the forest island's bushes are that shrub too within `ForestStand.ShrubWhole` (24 m) of the eye, by their 64 m square, and its old lump past it (`ForestShapes.Bush`; the home island's thicket keeps the old lump, `ForestShapes.Lump`), a windfall (a trunk mossy on top with its root plate; 48 and 30); `ForestShapes.Stand` turns
  each of `ForestTrees`' trees into a place, a turn (up its trunk, about it by its `turn`) and a size (its height over
  the reference; a log its length and girth). `ForestStand` (made by `Islands` with the forest island, its trees
  placed on the island's worker thread with its ground) keeps them in 64 m squares and each frame draws the squares in
  view (and any within 120 m, for their shadows) with `Scripts/Look/Shaders/ForestTree.shader` from a buffer of their places
  (`Graphics.RenderMeshPrimitives`, `_Trees`; no instancing variants, which a build strips when no material asks
  for them): whole within 240 m (casting the canopy's shadows, so it is dim under it with the sun's patches through
  the gaps), plain past it; drawn only while the island itself is shown (within 1.2 km, `Reach.TallNear`), past
  that the island's far shape (`Far/FarShapes`) carries the canopy. The shader: lit by the sun through the shadows and the clouds'
  shadows and by the sky (less low on the trunk: on the forest's own material, `Islands.forestTrunks`, 0.75 of it at the
  foot since L13, `_FootLight`, where 0.35 made a trunk's foot as dark as the floor round it, so under the canopy at
  noon the trees' feet could not be seen; the thatch and the home and wreck islands' plants, drawn with the same
  shader on `Islands.forestTree`, keep 0.35), each tree a little lighter or darker from its place, the amber
  glinting, hazed by the far air. The material is made at run time from the shader by name (`Islands.ForestTreeShader`;
  `Land.shader`'s fallback chain carries it into a build). The ground under the forest is shaded by the trees
  (`ForestStand.Shade`: the palms' shade map, `PalmPlan.Map`, from each trunk's foot and crown). Trunks and logs
  have a capsule each, up to the crown (`ForestStand.Trunks`), but the walker never met them: its ground is a ray down from 3 m over the feet, which starts inside a trunk taller than that. **Since L15 every tree's trunk stops a body** (`Sea/SolidTrunks`, plain, in the core): each island as it is raised lays its palms' trunks (two rounds up their lean to 2.4 m, `PalmsStep`), its screwpines' (`PlantsStep`) and the forest's standing trees, young spruces too (`ForestStand.Trunks`), as short upright rounds 0.8 m tall on a 4 m grid, dropped with the island; the walker, a jumper and a flyer (`SailorFeet.Afoot`, `SailorFlying`) are pushed out of any round their body's height (0.1 to 1.9 m over the feet) meets, `SolidTrunks.Room` (0.3 m) clear of it, looking only at the cell they stand in and its eight neighbours. Bushes, ferns and grass stay passable; windfalls and fallen palms keep their capsules. `SolidTrunksTests` (core); `node tools/measure/land/trunks.mjs [--each 10] [--before]` walks at each kind's trunks in play. `ForestShapeTests` (core). Pictures:
  `node tools/views/sky.mjs <folder> tools/views/near/forest-trees-views.txt`; bench views `forest-under` and `forest-sea`.
- **The forest island from far off (B148; GLOSSARY: forest island, cloud cap).** The one island tall enough to be a
  beacon across the crossing (D04), so it is drawn from wherever it stands over the horizon, not only within the 4.2 km
  the other islands are drawn to. `ForestFar.Make(plan, trees)` (plain C#, in the core) makes its far shape on a
  worker thread: an 8 m grid of its ground with each tree's crown laid over it as high as its top (`ForestTrees`), so
  the forest is one dark mass (`Forest`, `ForestLit`, mottled), the cliffs and the falls' face grey wet rock (`Rock`,
  `RockPale`, paler the steeper), the cove's sand black; nothing under the sea (seed 1: 22,801 points, 11,418
  triangles, highest 184 m). `FarShapes` (B168, below) draws it with `Scripts/Far/Shaders/FarIsland.shader` past `Reach.TallNear`
  (1.2 km) from the island's middle; nearer, `Islands` shows the island itself (the forest island's far LOD is never
  culled, its renderers are turned off past the hand-over). `ForestBeacon` (added to the Islands object when it starts,
  not in the scene; it makes its materials from the shaders by name, which reach a build as `Land.shader`'s fallbacks:
  Land, Far Island, Far Cap, Far Rain) draws its cloud cap and rain. **The far air** (`Scripts/Air/Shaders/Air.hlsl`,
  `_Air`, from `Air`, written by `AirInPlay` each frame through `AirShown`, `sky-and-light.md` "The air"): the forest island's shapes are thinned by `exp(-d / reach)`, the reach
  `Air.ClearReach` (60 km) in dry air down to `Air.DampReach` (18 km) in damp air (the humidity where the camera is), times the
  weather's own thicker haze over the clear air's (`Air.Extra`: rain, a fog bank), instead of
  the scene's fog, which hides anything past about 2 km; every island's own ground takes the same (`Land.shader`), so
  the hand-over does not change its haze. Each point is sunk by the
  curve of the world (`d^2 / 2R`) and, past `Reach.DrawnAt` (7 km), drawn nearer and smaller toward the eye (from when the
  camera saw 8 km; now `Reach.CameraFar`, 525 km); it is drawn to `Reach.TallSeenTo` (60 km) at most. **The cloud cap** (`ForestCap`, plain C#, in the core):
  from the weather over the peak (`Sky.WeatherAt`, forced or held too; `Sky.Cap`, worked out with the region's bake,
  `SkyForestCap.cs`), `amount` = how damp (`DampFrom` 0.4 to `DampFull` 0.8 of humidity) x how much the wind lifts the
  air over the ridge (`StillLift` 0.35 in no wind to 1 at `LiftWind` 7 m/s) x none under a storm's own cloud
  (`StormFrom` 0.3 to `StormGone` 0.6); it streams downwind `StreamShortest` (500 m) + `StreamPerWind` (160 m) a m/s of
  wind; `rain` from `RainFrom` (0.7) to `RainFull` (0.95) of the amount. Drawn by `ForestBeacon` as one thin cloud
  marched in its own box (`PeakCap.shader`, `ForestCap.Soft`; `Sky/CLAUDE.md`), or with the sky's looks off as `capHeaps` (10)
  lumpy heaps (`Scripts/Far/Shaders/FarCap.shader`: soft, ragged at the rims, white lit on the sunward side, grey beneath) lying on
  the summit and streaming off downwind along the cap's length, thinner downstream; not in the sky's cloud layer, whose
  base stands at 1.5 km. The rain hangs on the weather side (`Scripts/Far/Shaders/FarRain.shader`): a streaked grey curtain round
  the peak's upwind flank from the sea to the cap. Seed 1 over the world's first 8 days (`ForestCapTests.Table`): a cap
  15.9 hours of 24 (none on the two dry days, 2 and 3), rain on its weather side 5.4 hours of 24 (most of the first
  two, damp, days). **Its seabirds** (`Colony`): the forest island (`IslandKind.Tall`) keeps terns, boobies and
  frigatebirds, no hawk; its boobies roost on its weather cliffs (rock over 0.5, `CliffLow` 15 to `CliffHigh` 70 m up)
  in a colony `CliffColony` (3) times the usual (seed 1: 45 at 2937, 45, 5735), and fly home there at dusk as every
  colony does. `ForestCapTests`, `ForestFarTests` (core). Pictures: `node tools/views/sky.mjs <folder>
  tools/views/far/forest-far-views.txt` (from the dock, the crossing's middle, 1.4 km off, 20 km off, its weather side and its
  cliffs; by day and dusk, damp and dry air).
- **The home island and the wreck island from far off (B164).** Drawn as the forest island is, past
  `Reach.LowNear` (2 km) of each one's middle, so they no longer vanish in the scene's fog at 2 km.
  `IslandFar.Make(plan, palms)` (plain C#, in the core) makes each far shape on `ForestFar.Lay`'s grid (shared with
  the forest island; 4 m here): the ground with each palm's crown (`PalmGroves`) by itself over it (#1709, `FarWoods`; the grown home not planted keeps them laid over its ground),
  coloured pale sand at the shore, green to dry gold-green inland, grey rock, the palms dark green; only dry land is
  drawn (`DryFrom`, 0.1 m), so a shallow flat does not show as a sand streak. Seed 1: home 5,990 triangles (240 palms),
  the wreck island 726 (10 palms). The palms, the huts and the dock take the same air (F08, `AiredLit.hlsl`).
  `IslandFarTests` (core). Pictures: `node tools/views/sky.mjs <folder> tools/views/far/far-islands-views.txt` (from the raft's eye, 2
  m up: the crossing's middle and further out, looking home and at the forest island, dry, damp and rain; narrow crops
  at the waterline; either side of the hand-over; a small cay from 1.5 to 6 km; either side of the forest island's).
- **Home from afar is home from near (457, 460, `Land/HomeFar`, handed to the far view by `FarStep` as `IslandFar.Own`).** On the far shape of the grown
  home every tree stands by itself (`FarWoods`, #1709), on ground of the near ground's own colour, by `Land.shader`'s own sums said again in `GroundFar`
  (`HomeFarTests` holds the lines they were taken from). `HomeFar` adds to each point how much of the light behind it comes through (`Shape.lets`, the mesh's third
  coordinate): the grass by its slope, the crowns, no trunk, no roof; `FarIsland.shader` lays a low sun through them as near by (`LeafLight.hlsl`), at the points, or a
  slope with the sun behind it stands nearly black. A made island's turf is marked too (`HomeFar.Made`). The fall is white points where `HomeFall` is off (low detail);
  else its own sheet is seen from the sea. Before the woods are known the shape is the bare green hill, untouched. All of it is kept in the file with the shape (`PlanFacesFilled`).
  After a change to the ground's colours, the trees or the light: `node tools/ashore-bench/far-near.mjs <folder>` (a minute and a half) sets the two
  against each other from 2.2 km off home's middle, in three lights from two sides, and fails when they part.
- **How far things are drawn (B168; GLOSSARY: far shape, hand-over).** One place for the world's distances, `Reach`
  (plain C#, in the core): the earth's radius, the sea's least reach (`SeaReach`, 6 km; its mesh goes on past the horizon, `SeaRings.ReachFor`), where far shapes are
  drawn nearer (`DrawnAt`, 7 km; their bounds from `BoundsShrunkFrom`, 6.5 km), each island's hand-over from itself to
  its far shape (`NearWithin`: `TallNear` 1.2 km from the forest island's middle, `LowNear` 2 km from every other's, or `PastTheShore` 300 m off its own edge where that is farther, as on a vast island,
  measured in three dimensions from the eye, `Away`, so straight above an island hands over too, #20),
  building and dropping (`BuildWithin` 3.2 km, `DropBeyond` 4.6 km), and the near ground and palms' detail
  (`GroundNear` 1.6 km, or the island's own edge, `SmallLevels.GroundNearTo`, `SmallLevels.RocksNearTo`, the metres the game draws it at with the LoD bias taken out, F51; and with the trees' stand-ins off `PalmNear` 140 m and the coarse palms to `PalmsSimpleTo`
  2.52 km, the coarse ground to `NearDrawnTo` 4.2 km) as shares of the screen worked out for the camera's own field of view (`Share`; `Islands`
  sets them again when the view widens or narrows by a degree, so a wider view no longer brings the coarse ground
  nearer). The quality level's LOD bias (2 on the PC's) still stretches those last ones. The near and far ground and
  rocks cross-fade over 0.5 s at `GroundNear` (F51: `SmallLevels.RocksNearTo`, `Land.shader`'s LoD dither, the
  island's `LODGroup` sized `SmallLevels.GroundGroupSize` 2 m so its share stays under one in a view narrowed to a few
  degrees; with the bias of 2 the line is 1.6 km from the island's middle, where it always was at the game's view;
  `-no-small-standins` swaps them in one frame as before). **Every island has a far
  shape** (`IslandFar.For`: the forest island's by `ForestFar`, every other's by `IslandFar`), drawn by one drawer,
  `FarShapes` (added to the Islands object when it starts): which islands want one is `Reach.Wanted`, every island
  whose top (`Tallest`: its peak and its palms) could stand over the curve of the world from 25 m above the eye
  (`LooksTo`; seed 1, from the dock: 97), nearest first, worked out on a worker after the first look (T80: on the main thread a look that met new islands, whose outlines it makes, took 16 to 22 ms in one frame arriving at the gorge island; now 2.7 to 2.9 ms at most), the shapes drawn as they were until it is done; each is made on a worker (two at once in play, all at once
  out of it) and packed to the points its triangles use (`ForestFar.Shape.Packed`, about a twentieth of the grid);
  it is drawn where `Islands` does not show the island itself (`Islands.ShowsNear`: within its hand-over and built;
  and the island itself stays shown past its hand-over until its far shape is made, `FarShapes.Has`), and **across
  the hand-over's band** (F40) over it: the island itself is shown from `Reach.ShownFrom` (the hand-over and
  `HandOverBand`, a quarter, more: 2.5 km, the forest island's 1.5 km) under its far shape, which is drawn after the sea
  with `FarShapes`' handing-over material (blended, pulled toward the eye by `HandOverPull`, 2% of its distance, so
  it lies over the island's own ground, its part under the sea left out) and fades out to the hand-over
  (`Reach.FarLeft`), so the shore, surf and roads come in by degrees, not in a frame (Rik from 2.1 km: 38 frames of
  its far shape and then a pop before, none after); a great city on the island is drawn only once it is laid and only
  while the island itself is shown (F44, `CitiesInWorld.DrawnAsItsIsland`: before, it was drawn from far off over the
  far shape the moment it was laid, its houses all at once, and F40 kept the far shape clear of it), so it comes in
  under the far shape with the rest of the island; `Islands.Ready` also waits until each island is shown or hidden as
  its distance says, and until a shown island's great city is laid (`Islands.Unlaid`, set by `CitiesInWorld`). Beyond the band a great city is drawn as its **skyline** beside its island's far shape (F46, D53: `CitySkyline`, made by `CitiesInWorld` from its plan on a worker and handed to `FarShapes.Beside`): every building a roof on its block's height with crossed walls, its great building as its recipe's blocks, its lamps and fires as points at night (`FarLights.shader`), with the far shape's shader, air and pull, shown from 12 km and by degrees over its first 2 km (`CitySkyline.Shown`), and faded out over the island across the band as the far shape is; three draws and about 1,650 triangles for Rik. Its plan is there from 12 km because the island maker plans a great city's island with its coarse shape (`MadeIslands.CityPlanOf`), not only once it is made whole (5 km). Out to
  `Reach.SeenTo`: the nearest of its top going under the curve of the world (`OverHorizon`), the air leaving less than
  1/255 of it (`AirSeenTo`, against `Air.Seen`) and `LowSeenTo` (40 km; the forest island's 60). A shape is dropped
  past 1.2 times how far it is looked for. The near-only fade at 2.25 to 2.5 km (B167) is gone. `FarShapes.Ready`:
  no look under way and every wanted shape made (`tools/views/sky.mjs` waits for it). `ReachTests`, `IslandFarTests` (core).
- **The world's radius (B175; one dial).** The world's shape as the drawing sees it is one port, `IWorldShape`
  (plain C#, in the core): how far a point is drawn below where a flat world would put it (`Drop`), the horizon from a
  height (`Horizon`), the map's wrap (`World`), and the value the shaders get (`ForShaders`). `SphereWorld` is a ball
  of any radius (d^2 / 2R, sqrt(2 R h)), `FlatWorld` none (no drop, no horizon but the air's). The horizon's dip, as a
  slope, sqrt(2 h / R), is worked out once (F03): `IWorldShape.HorizonDip` and `Air.hlsl`'s `HorizonDip` (with
  `HorizonAway`, sqrt(2 h R), and `EyeOver`), from an eye no lower than `WorldShapes.LowestEye` (0.5 m, the shaders'
  `LowestEye`, held equal by `HorizonDipTests`); the sea's haze, the sky's fill and the far islands' clip ask it, and
  lint fails a second copy (`lib/dips.mjs`). `WorldShapes.Now` is
  the one the pace's dial asks for, `worldRadiusKm` (`WorldRadius.Km`, the sky's, among the storms' settings beside `swellStrength`; the pace hands it to `WorldShapes.Km` whenever its settings change, so the far view never reads the sky, R15): 2,000 km for a new game since F01 (the user:
  the horizon 1.5 km off "feels a little close"; from the deck, eye 2 m, it is 2.8 km off and a 10 m palm top shows from
  about 9 km, `WorldShapeTests`; a save keeps the radius it was made with, `SaveGameTests`); before it 600 km for
  a new game (B181, `WorldShapes.NewGameKm`: a 10 m island seen from the raft to about 5 km, so low islands are
  found by sailing; the earth's is 6,371 km); 0 is flat; 0.5 to 20,000 km, stepped 0.5, 1, 2, 5, 10,
  20, 38 (the map's own sphere, 240 km round), 60, 100, 200, 300, 600, 1,000, 2,000, 4,000, 6,371, 20,000. Set in
  `pace.json`, by `-world-radius-km <km>`, live on the debug panel's storms row (`world 600 km`, `world flat`), and
  kept in a save. A `pace.json` without the dial reads a new game's 2,000 km; a save without it (from before B181, its storms
  given) keeps the earth's 6,371 km (`PaceSettings.Of`, R16: the save keeps the pace as a plain `PaceRecord` and its dials by name, and the sky makes its pace from them); a save from before there was a pace at all takes the
  world's own, as its storms do. `Reach.Horizon` and so every reach that follows
  from it (`OverHorizon`, `SeenTo`, `LooksTo`, `Wanted`: the far shapes' reach, B168) read it; `AirInPlay` writes
  `_WorldShape` (1/R, the clouds' shell, set) each frame and `Air.hlsl` (`WorldBend`, `WorldShell`, `EarthBent`,
  `SeaMetBy`), `Sea.shader`'s horizon haze and `SkyCommon.hlsl`'s clouds read it in place of their own constant
  (the earth's, while nothing has written it). The boats, the waves and the physics stay flat: the bend is in the
  drawing only. The sky's own air (`Atmosphere`) stays the earth's. A far shape whose line from the eye meets the bent sea
  before it is hidden (`FarIsland.shader`'s `ClipBehindTheSea`, B181: past the sea mesh's edge nothing else hid
  it, and at 600 km the cay from the home hill showed as a box standing on the horizon). Pictures:
  `node tools/views/sky.mjs <folder> tools/views/far/world-radius-views.txt` (the weather field `world=<km>` or `world=flat`);
  600 km beside 6,371 from the starting island's beach, the raft, the dock and the home hill:
  `tools/views/far/world-600-views.txt`.
  `WorldShapeTests` (core) prints the reach of a 3, 10, 30 and 100 m island from the raft and the home hill in clear,
  damp and foggy air at 6,371, 600 and 38 km and flat.
- **The ground's colours (B149; GLOSSARY: ground's colours).** `LandPlan/GroundPalette` (plain C#, in the core) gives an
  island's colours by its kind: `Home` is the land material's own (every island but the forest island draws as before),
  `Forest` (`IslandKind.Tall`) black sand, moss (`_Grass`, `_Lush`), fern-green (`_Dry`), dark humus (`_Earth`), dark
  basalt (`_Rock`), how wet (`_Wet` 1), the shell grass's height and cover (`_GrassLook` 0.35, 0.35) and basalt
  joints (`_Columns` 1), and since L14 a leaf litter (`_Litter`, `GroundPalette.ForestLitter`, a dry brown; `_LitterShare` 1, 0
  on every other island): the forest island's turf (not its fern-green dry layer) is litter and only a fifth as damp,
  where it was dark wet moss sending back about 4% of the light (at noon under the trees the floor 26 of 255 level and
  25 looking down, now 48 and 44; `tools/views/near/l14-views.txt`). Its open slopes take the litter too: the canopy's
  shade map (`_PalmShade`'s g) is near nothing on most of the floor, so it could not pick out the ground under the trees.
  `Islands` sets them in the ground's and the grass's property blocks. `Land.shader` with
  `_Wet`: the ground under grass, rock and the trees' shade 0.72 as bright and glossy (rock most), puddles where the
  layer map's hollow is deep on flat ground (dark, mirroring the sky); with `_Columns` steep rock is cut into 1.8 m
  cells along the ground's plan, each its own tone with dark joints, so a cliff shows columns. **Steep faces lit by their own face (B219):** where
  a grid triangle stands steeper than about 55 degrees (`abs(faceN.y)` under 0.35 to 0.6) `Land.shader` lights and
  colours it by the triangle's own face (`ddx`/`ddy` of the point), not the normal smoothed from the cliff's lip: the
  lip's points face up, so the tall triangles hanging from them were lit as level ground, pale tan wedges down the
  forest island's cliffs. A forest tree whose drawn ground is more than `ForestTrees.OffGround` (0.6 m) from the
  plan's ground is not planted (it stood on the cliff's lip with its foot drawn down the face). `Grass.shader`'s
  `_GrassLook` (1, 1 by default: unchanged elsewhere). **Its rocks** (`IslandRocks`, `Kind.Column`, `Kind.Block`): on
  the forest island no round boulders or outcrops: at the waterline under a cliff (`WaterlineFrom` -4 to
  `WaterlineTo` 4 m, the top at least `AboveTheSea` out of the water) and at the foot of steep ground, hexagonal
  columns (1 to 2 m across, 2 to 4.5 times as tall, in clumps of two to four) and tumbled blocks; blocks on the
  steep slopes and the high ground; pebbles on the beach as elsewhere (seed 1: 1,016 rocks, 450 columns, 534 blocks,
  25 at the waterline, `MostTall` 1,600). **More rocks (B214):** dark basalt outcrops (`Kind.Outcrop`) on ground
  steeper than `OutcropSteep` (1.2, too steep for trees) and on the high ground; at the cliffs' foot, scree and
  fallen boulders among the columns and blocks (a share each by the roll); rounded boulders along the cove's black
  sand (`OnTheCove`: within the cove's round plus `CoveOut` 25 m, up to 1.5 m over the beach's top, `LandingClear`
  14 m off the landing and its water, `MouthClear` 8 m off the stream's mouth); stones in the stream's bed every
  `StreamEvery` (1.5 m) along it, up to `StreamBed` (0.6 m) aside (`InTheStream`; none within `PoolClear` 16 m of
  the waterfall's foot, its pool is B151's). On the home island a few boulders of its own pale rock on its
  headlands (`OnTheHeadlands`: ground 0.5 to 6 m up with sea 30 m off in 7 of 12 ways, at most `MostHeadland` 40,
  never in the village by `Clear`). `MostTall` is 2,600 (seed 1: 1,152 rocks, 306 blocks, 276 columns, 80 outcrops,
  229 scree, 214 boulders, 47 stones; the home island 173). Pictures: `node tools/views/sky.mjs <folder>
  tools/views/near/rock-views.txt` (the weather cliffs, the ridge, the cove, the stream, the home island's west headland).
  `GroundPaletteTests` (core), `RockTests.TheForestIslandHas...`, `RockTests.TheHomeIslandHasAFewRocksOnItsHeadlands`. Pictures:
  `node tools/views/sky.mjs <folder> tools/views/near/forest-ground-views.txt` (the forest island's cove, floor and cliff's foot
  beside the home island's beach, slope and shore). Not built: mist in the valley (B149's item 2), ferns as plants.
- **The ground's layers (B93; GLOSSARY: ground's layers).** `LandPlan/GroundLayers` (plain C#, in the core) makes each
  island's layer map with its ground on its thread, a texel a point of the ground's grid (RGBA8): r lush (where the
  ground lies below its surroundings, blurred over `HollowReach`, 24 m: full at `HollowDeep`, 2.5 m), g dry (ridges
  standing up to `RidgeHigh` above their surroundings, slopes facing the side the weather comes from,
  `GroundLayers.WeatherFrom`: against `WeatherCells.Steering`, and the top share of the island's height), b large soft
  patches from the island's seed (110 m and 38 m), a bare worn spots on dry ground. `Islands` hands it to the ground,
  its rocks and the hill path (`_GroundLayers`, `_GroundLayersRect`, the same property block as the palm shade).
  `Scripts/Look/Shaders/GroundLayers.hlsl` turns it into the grass's weights (`GroundLayersAt`: lush, dry, earth, patch, tone;
  the palms' crown shade adds lush, noise of 12 m, 5 m and 2 m breaks the patches up, earth where the ground is
  steeper than about 0.6, `n.y` 0.86 to 0.68) and colour (`GroundTurf`: `_Grass`, `_Lush`, `_Dry`, `_Earth`, set
  by the builder); the shell grass (B98) includes the same file. Where the grass, sand and rock
  begin is as before (`LandLook` unchanged). `GroundLayersTests` (core). Pictures: `node tools/views/sky.mjs <folder>
  tools/views/near/ground-views.txt` (the home island from 300 m, 1 km and from the west, a slope ashore, a slope from above,
  the hilltop two ways).
- **The grass in the wind (B98; GLOSSARY: grass in the wind).** All in shaders, nothing per blade on the CPU.
  `Scripts/Look/Shaders/GrassWind.hlsl` (included by `Land.shader` and `Grass.shader`): how far the blades are laid over at a place
  (`GrassWindAt(...).bend`, 0 to 1) from the sea's wind (`_SeaWind`: the wind the sail feels, with its gusts
  `_SeaGust`/`_SeaGusts` as `Sea.Gust` has them, and the first trip's gust band `_SeaSquall` as `Sea.shader`'s
  `Squall`), times bands of value noise 9 m along the wind and 45 m across it that run downwind. The bands' phases
  are `_GrassBands`, four layers moving at 1.5, 3, 6 and 12 m/s (`GrassPlan.BandSpeeds`), worked out from
  `GameClock.Now` in double precision and wrapped every 256 cells (the noise wraps with them, so nothing jumps);
  the shader blends the two layers either side of the wind's speed. `GrassBent` lightens and pales the grass's
  colour by it. The land's shader works it out per vertex of the ground (`bend`), so it costs next to nothing
  per pixel; it shows from the sea as the moving lighter and darker green.
  **Shell grass:** `Look/GrassShells` (made by `Islands` with each island, drawn from `Islands.Update` with
  `Graphics.RenderMesh`) takes the cells of the ground's grid within `GrassPlan.Reach` + `MovedBy` (30 m) of the
  view (`GrassPlan.Near`, plain C#, rebuilt when the view has moved `MovedBy`, 6 m; where grass may stand is set on
  the grid's points and blended between them; the hill path is cut not there but blade by blade, F63, below) and draws them
  `GrassPlan.Shells` (8) times with `Grass.shader` (the `Grass` material, made by the builder), each shell
  `_GrassShell` of the grass's height up the ground's normal, the higher ones leaning down the wind and swaying
  (`_GrassSway`: a flutter phase from the clock, the height, and the fade from `FadeFrom` 12 m to `Reach` 24 m).
  **How tall (B130):** about knee height: `Tall` (0.45 m) in the lush hollows, two thirds of it (0.30 m) on the dry
  ground, down to a third by paths and bare earth (the same cover that thins it), and a soft clumping noise (at
  about 4 and 9 m) makes stands taller and shorter; taller grass is laid over further by the wind. **No gaps
  between the shells:** each shell is drawn as a slab `Slab` (an eighth) of the height deep: the blade is tested
  along the view's ray from the shell down to the one below (`_GrassSlab`, at most 9 cm of ground), so from a
  low angle the shells join into solid blades. **Not in a grid:** the blades come from three lattices of unrelated
  size and turn (17, 13.3 and 21.7 cells a metre, turned 0, 35 and 105 degrees), each blade jittered in its cell,
  with its own height, turn and lean from the cell's hash (nothing random), in tufts and thin patches from a noise
  at about 0.7 m. The test for green ground is made at the vertices (cheaper; the grass's edge on the sand is
  as soft as the ground's grid). Each blade tapers, coloured by the ground's layers (`GroundTurf`) and the wind,
  darker at the foot. None where the land's shader has
  no grass (`GroundGreen`, `GroundBare`, the layers' bare earth, the reef), and none where `GrassPlan.Clear` says
  (the patch's vertex colour a): the village (1.25 times its round), the way to the dock and round the
  shrine, under 0.9 m. **The hill path (F63):** made by the path kit (C172, `Scripts/Paths/`, its `CLAUDE.md`): `HillPath.AsWorn` hands
  it the path's line at `HillPath.Worn`, and `PathNear` bakes each place's distance to it into a map of 0.33 m cells
  (`_PathNear`, `_PathNearRect`), set by `GroundLookStep` on the land's and the grass's blocks; `PathVerge` (`PathKit.hlsl`)
  reads it into the edge (the path's half-width breathing along it, ragged at a metre and a hand), the cover (grass
  to a fringe of tufts reaching over the earth, a few strays only against the edge) and how tall,
  the same in both shaders, so the land draws the earth (pale and dusty in the trodden line, darker and gritty at
  its sides, a dark line under the grass's edge, a rut, dry cracks in patches of its middle) exactly where the grass
  stops. Its stones are meshes (`PathStones`, plain C#, scattered from the seed, more at the sides, a hand across at
  most; `PathStonesStep`), drawn as rock and casting their shadows. The grass beside the
  path stands a little taller; a cut bank beside it grows grass. **The village's ways (C149, C172):** each way and the trodden ground at every door and seat go to the path kit as worn paths with the hill path (`HomeVillageGround.Paths`, carried by `VillageGroundMap`, `IslandPlan.WornPaths`), so they are edged as the hill path is; the plants and rocks keep off all the trodden ground (`bare`). There is no lifted strip of path mesh any more. Hard shadows only, no shadow of its own; its sky light, as the ground's, takes the screen's shade, a soft pool under logs, stones and wrecks (X46, `Light/GroundShade`; `-no-ground-shade` leaves it off). `-no-grass` leaves the shells out (to bench
  without them). At the settings menu's Detail low (`GrassPlan.FewAt`, F64, the user 2026-12-11) the grass is four
  shells each twice as deep (`GrassShells.Few`), ending at 16 m for 24 (`GrassPlan.Seen`, #1647): about 12% more frames on the grown home's ridge, the near grass a
  little flatter; medium and high draw today's eight (`GrassFewTests`, core; `tools/views/near/f64-grass-settings-views.txt`). `GrassPlanTests` (core). Pictures: `node tools/views/sky.mjs <folder> tools/views/near/grass-views.txt`.
- **Wet sand and footprints (B94; GLOSSARY: wet sand, footprints).**
  `Sea/WetSand` (on the sea, `WetSand.compute`) keeps a square of 512 texels
  of 0.3 m round the view (154 m) that remembers how long ago the drawn sea
  last stood over each place: each frame the sea's height there as its
  vertex stage works it out (`SeaWaves.hlsl`'s `SeaSurface`) against the
  island's bed (`_SeaBed`, the ground's grid), only on the band from 0.6 m
  under the still water to 2 m over it; -1 where no island's bed is known.
  Each frame it hands the kernel the sea's textures itself (`_SeaBed`,
  `_SeaShoreWay`, `_SeaStorms`, `WetSand.BindSeaTextures`), a black one for
  any not there: an island's bed is dropped when the island goes out of
  reach (a skip to the flax island) and is not made yet at the start, and
  a kernel run without it says "Property (_SeaBed) ... is not set" (B113,
  `WetSandBindingTests`).
  `Land.shader` reads it (`_WetSandTex`, `_WetSandRect`, `_WetSandLook`):
  read smoothly (a cubic B-spline of four filtered reads, `WetSandSmooth`, B179: read as stored, its edge was a
  staircase of 0.3 m texels along the beach) and raggedly (`sea-and-waves.md`, "The wash up the sand"),
  the sand darker the sooner the sea left it, dry after `dries` (75 s), and
  shiny for the first few seconds (`shineLasts`, 5 s: the sun's glint and the
  sky in the water's film); dry sand higher up a little warmer and paler.
  Beyond the square, or with `WetSand.drawn` off, the sand is as before B94
  (darker under 0.7 m by height alone). For looks only, on each machine.
  `Land/Footprints` (its numbers in `Land/FootprintBook`): every player
  walking on sand leaves a print a stride along its way (0.7 m walking, to 1.25 m running),
  left and right in turn 0.1 m either side; only on an island's ground where
  the land's shader draws sand (`LandLook.SandAt`, its numbers ported), not on
  rocks, grass, the dock or a deck. Five times a second every print is held
  against the sea's height (`Sea.SampleMany`): one the water reaches is
  smoothed away over 1.2 s; one it never reaches fades after five minutes
  (`life`, `fades`); 600 at most, the oldest first. All drawn as one mesh
  multiplied into the ground (`Footprint.shader`: the hollow darker, its rim
  lighter). Each machine lays its own player's prints and sends each to the
  others (`NetSailor.SharePrint`), who lay it on their own ground at the same
  place; one who joins later does not see those made before. Not saved. `FootprintTests`; `node tools/measure/land/beach.mjs`
  (Play mode, begun wrecked: the wet sand against the sea's own height up a
  line of the beach, the band drying after a calm, prints kept above the
  waves and taken in the wash; `--pictures <folder>`); two players:
  `make/net.mjs <folder> 80 local prints`.
- **Wash lines, the berm, ripple marks and grain (B207; GLOSSARY: wash lines and berm).** In `Land.shader`'s sand,
  in the shading only (the normal tilted, no geometry), from the height over the still sea (`SandShapeAt`, only from
  1.9 m under it to 1.9 m over): ridges along the shore at a spacing that widens up the beach (`14 * sqrt(h + 0.6)`
  of them a metre of height, sharp low down, wide up the dry sand), each broken and wandering by fixed noise and its
  line a little darker on pale sand and a little lighter on the forest island's black (shell and pumice); the berm, a
  soft step just under the weed line; short-crested ripple marks below 0.32 m (`0.009` m of height a ripple, about
  9 cm on a 1 in 10 beach). Each fades out where it would be finer than a pixel. Grain: 4 mm specks of light and
  dark sand, a few white and a few dark grains, gone by about 6 m away (`SandGrain`). Pictures:
  `node tools/views/sky.mjs <folder> tools/views/near/sand-views.txt` (the home beach and the forest cove, at 11:00 and the low sun
  of 7:20).
- **The beach's own look (`-beach`, on since D66).** `Land/Shaders/BeachSand.hlsl`, called once by `Land.shader`'s Frag inside
  `_BeachLook.x > 0` (its strength, `Sea/BeachLook`, set by `Sea`), up to 6 m over the still sea and on the bed. Its shapes are read from one picture of six squares (`_LandingSand`, `Look/LandingSand`, drawn once on workers and
  handed over by `LandingSandShown` from `GroundLookStep.EveryFrame`, 635), most of them twice, at unlike scales or turned the way the water runs (`BeachWaysAt`, `BeachRun`), never by sums of waves: those made even stripes.
  The grain (`SandGrained` in `SandGrain.hlsl`, 642) is the shingle square read some 24 and 10 times smaller, so its grains are stones of unlike size and no memory is added; `LandingSandTests` holds its two means, or the colour would shift where the grain fades. Ripples lie only on sand that leans 1.5 to 17 in 100: on a level crown the way down turns about, and two fans of them met there.
  Dry sand dented, with no ripples; the sand under the last high water firm, darker toward the sea, crossed by thin broken lines each wave
  left (`BeachMarks`, in place of the wash lines); a broken scatter of weed, sticks, shells and husks (each piece its own, how soon it shows in the picture's fourth channel; farther off the same read larger) at `LandLook`'s high water and an older one 0.42 m
  above (`BeachStrand`; the plants' own weed pieces are then left out, `PlantsStep`); crab holes with their pellets and a gull's prints; ripples in patches where the beach is gentle, small
  gullies where it is steeper; shingle in place of it all where the sand's colour has no alpha (`Biome.stonyBeach`, `BeachShingle`); the wet film mirroring the horizon's haze by bearing (`BeachMirror`). Under the water:
  ripples, sea grass, coral heads with their shadow, the reef's colour broken into heads and sand (`BeachUnder`), and the sun's nets of light (one tile over and over, so with the eye over 6 to 18 m they give way to soft uneven light of the same mean, 457)
  (`BeachNets`, on the effects' clock). Prints: hollows in the soft sand darker, `Footprint.shader`'s lit on their far wall. The sand's colour is
  the island's rock's (`Look/BeachSands`: coral, one low island in five pink, gold, lava; a generated island's leans to its cliffs), set
  by `GroundLookStep` only with the look on. The sea's half: `sea-and-waves.md`, "The shallows and the wash's lace". Pictures without Unity:
  `node tools/sea-bench/beach-views.mjs <folder>`; the rounds: `docs/research/looks/look-beach/`.
- **The ground works out only what lies there (#1647).** `Land.shader`'s Frag first asks what covers the place (`onlySand`: no green, rock, reef, path, trodden or village ground); where the beach's look covers it whole (`allBeach`)
  nothing of the plain sand is worked out, and a turf, a path's edge, a face's joints or a wet are only where there is one. In `BeachSand.hlsl` and `BeachBed.hlsl` a stick, a lump or a wave's line answers at once when its cell holds none.
  What lies near the eye (`Underfoot.hlsl`) is asked the same way: not worked out on sand where nothing of it could show (`bareSandHere`; mud and shells are asked by height, `floorStrewn`: none lie on the bed or the wet sand), and where mud, shells or grass do lie on the sand the plain sand is kept under them.
  The bed and the low sand do not wear the near material at all, for its form costs a dot even where it draws nothing: `UnderfootBare` calls a triangle bare where `bareSandHere` holds over the whole of it (flat, no grass by the
  ground's own noise, under the shells and the mud, off the ways and the village's ground), and `UnderfootCells.Sort` lays those last, outside the cells; above 1.2 m rain darkens such sand, so there it has cells of its own that wear the near material only while the ground is wet (`TroddenLook.Wet`). Change `bareSandHere`, `GroundGreen` or `GroundBare` and change it too: `UnderfootBareTests` reads the shader's numbers.
  A made island (`IslandPlan.made`) has none yet: its sand is laid by its own map, not by height.
  A new layer goes behind such a question, with its `fwidth` taken outside it. What a dot costs: `node tools/ashore-bench/bench.mjs ... --count land` (`tools/ashore-bench/README.md`).
  The meshes cut into near and far runs are cut again as the eye moves, so they keep their main-memory copy (`UnderfootStep.Ground` marks them `MeshCopies.Rewritten`): setting the parts of a mesh whose copy was let go reads memory that is gone, and the player dies. They are cut only once the island is solid, for the fine ground is baked for the feet on a worker until then.
- `Look/PalmShape` (the palms, built with the island) and `Land/Flax.Shape`
  (a flax stand): made from numbers, drawn with back faces culled
  (`Palm trunk` in `Boat/Palm`, `Palm leaf` in the kit's `Boat/Kit`). A trunk's faces wind outward and
  its normals point out from its spine; every leaflet and flax blade is built
  twice, a face each side with its own normal, so each side is lit as itself
  (B85: the trunks were wound inside out, so one saw the inside of the far
  side, and the leaves' undersides were lit as their tops). Checked by
  `PlantShapeTests`; a new generated shape can be checked the same way.
- **The trees in the wind (B165; GLOSSARY: trees in the wind).** The palms (their trunk and frond materials on
  `Scripts/Look/Shaders/Palm.shader`, URP's Lit passes with each vertex moved first, no lightmaps) and the forest's trees
  (`ForestTree.shader`) move on the graphics card by `Scripts/Look/Shaders/Sway.hlsl`: each vertex carries its share in uv3
  (`SwayPlan.Vertex`, set by `PalmShape` and `ForestShapes`: x how far the trunk's bend reaches it, the top's height
  times its height's share squared, the forest's stiffer by `ForestStiff`; y how far out along its frond, z its
  frond's phase, w the frond's length; a forest crown's leaves flutter as a 0.35 m frond). `Islands` sets
  `_SwayBend`, `_SwayFlap` and `_SwayPhase` each frame from `SwayPlan.At(the game clock, the sea's wind speed)`,
  a ladder by the wind's level (B177; `SeaWeather.Speeds`, calm 1 m/s to hurricane 37, eased between): the
  trunk's lean downwind (`TrunkLean`, a share of the height at the top: 0, 0.003, 0.012, 0.03, 0.065, 0.1, 0.13)
  and its swing about it (`TrunkSwing`), how far round to leeward each frond is swept (`FrondSweep`: 0, 0.04, 0.15,
  0.42, 0.78, 0.9, 0.95 of the way: in a gale every frond streams on the lee side of its crown, flattened toward
  level, `Swept`), and the flutter on top (`FrondFlutter`, a slow and a fast flap, the fast taking over as the wind
  rises). A frond's vertex carries its crown in uv4 (`SwayPlan.Crown`; the trunk and the forest's leaves none), the
  point it is swept round. Still in a calm. A 10 m palm's top leans 0.03 m in a light breeze, 0.12 m in a fresh
  one, 0.65 m in a gale and 1 m in a storm, swinging 0.03, 0.08, 0.3 and 0.45 m either side; the forest's crowns
  take the same ladder. Each
  tree takes its own phase from where it stands and the gust there (`SeaGust.hlsl`, the grass's). Shadows sway
  with them. `SwayPlanTests` (core). Film: `views/film-weather.mjs` from `--at -10,7,345 --yaw 148` (the home island's
  hilltop grove) and `--at 2623,1.7,5968 --yaw 116` (the forest's edge from the cove).
- Where the palms stand and each one's numbers (B97, `LandPlan/PalmGroves`, plain C# in the core; `Islands` calls
  `PalmGroves.Place` on the island's thread). Groves from a 30 m grid (`GroveCell`), each 6 to 15 m across, more
  and fuller low behind the beach, with lone palms and pairs between and gaps elsewhere; at most `Most` (240) an
  island, whole groves in the seed's order. In a grove the old stand tall in the middle and the young round its
  edge: heights `Shortest` 2.2 to `Tallest` 13 m, trunks `Apart` (1.6 m plus a quarter of their mean height).
  Within `CoastTo` (34 m) of the shore they lean to the sea (`Seaward`, within 35 degrees) and further (about a
  fifth of their height; inland a tenth, any way). Each has its crown's reach (`crown`, m) and 0 to 4 clusters of
  coconuts (none under `BearsFrom`, 5 m). `CanStand`: dry (1.25 m up), 4 m behind the shore, not on rock or ground
  steeper than 0.55, not in the village, its way to the dock, on the hill path or by the shrine
  (`InTheWay`), and 2 m from where a swimmer washes up (`ByALanding`, `WashUp`'s way of finding it). Until the
  palm's mesh takes these numbers, each is drawn by the nearest of `PalmPlan`'s five shapes, scaled to its
  height and turned to lean its way (`shape`, `size`, `turn`); its shade (`PalmGroves.Shade`) follows its own
  numbers. No colliders on palms. `PalmGroveTests` (core); `PalmGroveTests.Table(1)` prints the table by island
  kind (heights, grove sizes, nearest neighbours and Clark and Evans' ratio before and after).
- Palms sit in the ground (B92, `LandPlan/PalmPlan`, plain C# in the core): not real shadows, only weight. The
  trunk's bark (`PalmPaint.Bark`, `Palm bark.png`, a tenth of its height a metre, clamped up the trunk) darkens to
  `FootDark` (0.42) at the foot over `FootRise` (1.6 m). The fronds (`Palm frond`, its own material, white, so the flax
  and its bundles keep `Palm leaf`): **palm leaves with structure (B143, `Look/FrondPlan`, plain C# in the core)**:
  each palm 9 to 12 fronds from its seed, the young standing and the old hanging, a few dead brown ones hanging
  lowest, each its own length, droop, age (fresh green, ripe, yellowing, dead) and how torn; each frond a midrib
  bending under its weight with two rows of narrow folded leaflets (26 a side whole, 7 plain), longest toward its
  middle, drooping to their tips, some torn short or torn away in runs. `Frond.png` (`PalmPaint.Frond` =
  `FrondPlan.Painted`) holds the colours: u the face (top half, underside half `Underside` as bright and greyer) and
  the age, v from the midrib to a leaflet's tip (darker by the midrib, a yellower tip). `FrondPlanTests` (core).
  Pictures: `node tools/views/sky.mjs <folder> tools/views/near/palm-views.txt`. Each island's palms lay a shade map (`PalmPlan.Map`, made with the
  ground on its thread; texels of 0.5 m over the palms, at most 1024 a side; RG8): r darkens the earth round
  each foot (`FootDeep` 0.5 at the trunk, gone by `FootReach` 2.1 m times the palm's size), g keeps the sky's
  light off the ground under each crown (`CrownDeep` 0.28, over the crown's reach, centred where the trunk
  leans to); palms together add up to 1.25 times one. `Land.shader` reads it (`_PalmShade`,
  `_PalmShadeRect`, given to the island's ground, rocks and path by a property block; without it, nothing).
  `PalmPlanTests` (core), `PlantShapeTests` (the crown over the trunk's top, each leaflet a top and an
  underside).
- `IslandRocks` (B82): the rocks on the land, built with the ground on the
  same thread. Outcrops on the high ground, boulders on steep slopes (and a
  few lone ones on the grass), scree at the foot of steep ground, stones on
  the beaches; none on a cay, few on an atoll's islets, many on an islet's
  crag; none in the village, on its way to the dock, by a palm or a flax
  stand, nor on the line where a swimmer washes up (`IslandPlan.WashedUpAbove`, which `WashUp.AboveSea` reads). Each
  is a faceted lump made from numbers (the 5e game's `RockSpire`, reworked),
  its foot set just under the drawn ground (`IslandRocks.GroundAt`, the
  ground mesh's own triangles): its lowest point within 0.28 m of it. All
  of an island's rocks are one mesh drawn with the land's material (its
  colour's g says rock, a little less on tops so grass or sand shows), with
  one mesh collider baked beside the ground's; far off only those 2 m across
  or more (`FarFrom`). The counts by island kind:
  `unity command eval "return RockTests.Table(1);" --result-only`;
  `RockTests` checks each one sits on the ground. It is plain C# built in the core (R21): `IslandRocksTests` keeps seed 1's
  home, wreck and forest islands' rocks as a table. `-no-rocks` leaves them out (to
  compare a bench or a run without them). **Lichen on them (F62):** each rock's place gives it an amount
  (`IslandRocks.LichenOfPlace`: full on the top 25% of the island's height and on the weather shore, where the sea lies
  within 40 m upwind of `GroundLayers.WeatherFrom`; a fifth elsewhere; less where higher ground stands upwind, the lee;
  none in the wash below 1.2 m) and a share of the orange kind (`BrightOfPlace`, most by the sea); each face carries it
  by how far it looks up and into the weather (`LichenOnFace`). The amounts ride in the rock mesh's fourth uv
  (`Made.lichens`, kept beside the rocks in `Made.lichen` and `Made.bright` so the rocks' table and hashes stay); the
  land shader's `Lichened` (after `StoneWorn`, the stone's own grain, and before `StoneFoot`, the grass up its foot: the fourth uv's z says a loose stone, w its height over the ground, #1700) draws grey-green rosettes and blots and orange clumps over it in the library's lichen colours
  (`FloraKind.Lichen`, set by `GroundLookStep`), the pattern on the plane each face looks along.
  `RockLichenTests` checks the places and faces.
- `BeachPlants` (B95; drawn since B212): the plants of the beach, as numbers from the island's
  ground as drawn (its heights grid, `BeachPlants.Heights` or the one `Islands` makes) and its seed, cheap
  enough for the island's worker thread (about 0.1 to 0.2 s for a big island in the core). On a 1.5 m grid:
  creeping vines rooted where the land's shader begins its grass (`LandLook.GreenAt` 0.3 to 0.85) and reaching
  1.5 to 5 m down the slope onto the sand (`SandAt` 0.5 or more at the tip); tufts of sea grass on the dry upper
  beach (green 0.2 at most, sand 0.6 or more, 0.4 m over the high-water line); the wrack line, driftwood, weed
  and shells lying along the shore within 0.08 m of the drawn line of weed and shell (`LandLook.HighWaterAt`,
  `Land.shader`'s line at 0.75 to 1 m). Each `Piece`: its kind, place (on the drawn ground, the island's own
  frame), turn (degrees about up: a vine's way down, the wrack's along the shore), size (across, high, along)
  and a shape number 0 to 3. None where the ground is 0.3 m or less, in the village or on its way to the dock,
  on the hill path or by its top, within 1.5 m of a stem it is given (`clearOf`: the palms and flax stands),
  across the line where a swimmer washes up (as `IslandRocks`), nor within 0.6 m of where `WashUp` brings one
  to on each of 360 bearings (`WashUpSpots`, the same search). `BeachPlantTests` (in the core too): the same
  every run, none in the water, on the path or village, each on its own ground;
  `BeachPlantTests.Table(1)` prints the counts by island kind.
- `InlandPlants` (B96; drawn since B212): the plants behind the beach and inland, as numbers from the
  island's ground as drawn, its ground's layers (`GroundLayers.Map`, lush hollows and dry ridges), the palms standing
  (`PalmPlan.Standing`, optional), its beach plants and its seed; on a 2.5 m grid, cheap enough for the worker thread
  (under 0.1 s for a big island in the core). Behind the beach (up to 3 m over the high-water line, on the shader's
  grass, `GreenAt` 0.45 or more, or on an atoll's or cay's crest 0.7 m over it): low bushes, some flowering (by a
  noise patch), and screwpines on nine short arched stilt roots under three tufts of drooping leaves (L12; up to 2.2 m over it). Inland (on full grass, 0.85): ferns in the
  hollows (`lush` 0.3 or more) and under a palm's crown, thickets in the deepest (`lush` 0.6, `dry` 0.3 at most).
  Open grass, none: the dry ridges (`dry` over 0.55), the worn spots (`worn` over 0.25) and a high island's top (over
  0.78 of its peak). Each `Piece`: kind, place (the island's own frame), turn, size (across, high, along), a shape
  number 0 to 3 and `dense` (bush 0.45, screwpine 0.2, fern 0.3, thicket 0.85). None where the ground is 0.3 m or
  less, in the village or its way to the dock, within 0.8 m of the hill path or by its top (the shrine), within 0.4 m
  of a beach plant, of a `Round` it is given (rocks, flax: place and reach) or of a palm's foot, across the wash-up
  line or by where a swimmer comes to (`BeachPlants.WashUpSpots`). `InlandPlants.Stand` keeps an island's pieces
  for asking how dense they stand at a place; `InlandPlants.Keep(stand)` and `Drop(plan)` (for `Islands`, when it
  builds and drops an island) make `Footing.Underfoot` slow by it (`Footing.PlantsAt`, if set, still takes its
  place). `InlandPlantTests` (in the core too); `InlandPlantTests.Table(1)` prints the counts by island kind.
- **The island flora's new kinds (F60, `docs/design/studies/island-flora/`):** `ShoreFlora` (the beach's naupaka
  hedge along the top of every beach, lower and wider on the weather side; a few tree heliotropes on the beach top and
  bare points; tropical almonds and beach mahoganies, the mahogany leaning out over the sand) and `GardenFlora` (the
  village's gardens: breadfruit, ti in rows beside the path, croton hedges, red hibiscus, frangipani, bananas in the
  lush spots) give `FloraPiece`s (kind, place, size, turn, shape, trunk) from the plan, the ground, its layers and the
  seed. The gardens stand only in a ring outside the village's own round (from its round plus 1 m to 1.7 times it),
  so the village can be rebuilt without them in its footprints; the shore's keep 1.6 times the round and the dock's
  way clear. `ShoreShapes` and `GardenShapes` draw each kind whole (near) and plain (far, under a fifth of the
  triangles), a unit across and high, coloured from `FloraPalette`; `FloraStand` draws them many at a time (shrubs
  whole to 40 m and plain to 220 m with no shadow, trees whole to 140 m and plain to 1500 m with shadows), and the
  trees' trunks are solid (`SolidTrunks`, part 3). The inland plants keep clear of them. The beach vine is drawn as
  the beach morning glory (`ShoreShapes`, its magenta trumpets always open: no clock yet). Colour (all the home
  island's plants): each kind a hue range of its own (`FloraPalette.ShaderTint`, `_Tint`), leaf undersides (`uv2`,
  `_Undersides`) seen from behind or flicked over in a wind of level 3 or more (`_LeafFlash`), new and dead leaves;
  shrubs cast no shadow. Tests: `PlantColourTests`, `ShoreFloraTests`, `GardenFloraTests`. Views:
  `tools/views/near/f60-flora-views.txt` (the place `flora-<kind>:<away>,<up>[,<aside>[,<nth>]]`).
- **The plants drawn (B212):** on every island but the forest island `Islands` places (on the worker thread) the
  groves' floor first (`FallenPalms`: a grown palm now and then has a fallen fellow lying whole beside it, a share of
  them rotting, and `FallenPalms.Ferns`: low ferns under every palm's crown, more under the taller), then
  `BeachPlants` and `InlandPlants` clear of them, the ferns added to the island's `InlandPlants.Stand` (so they slow
  walking as the others do). `PlantStand` draws them all many at a time with `Boat/Forest Tree` (as `ForestStand`
  the forest), in 48 m squares: vines, sea grass, weed, shells and ferns within 90 m of the eye (no shadows), bushes,
  screwpines, thickets and fallen palms within 220 m. Their shapes, a unit each scaled by the piece's size, are
  `PlantShapes` (core), the leaves' share of the wind in uv3 as the trees' (B177). A fallen palm is solid to walk
  into (a capsule), not carried. Seed 1's home island: 115 vines, 183 tufts of sea grass, 15 driftwood, 63 weed, 16
  shells, 120 bushes and 54 flowering, 4 screwpines, 76 ferns in the hollows and 718 under the palms, 32 thickets,
  20 fallen palms (5 rotting). `GroveFloorTests` (core).
- `HillPath` (B81; GLOSSARY: hill path): the home island's path from the village to its top, in its plan
  (`IslandPlan.path`, found once when the plan is made, `IslandPlan.MakeKeptHome`). It leaves the clearing between
  two huts and walks toward the top at a slant (`Swing`, 50 degrees off the straight line), turning back each
  leg (20 to 38 m, longer on steep ground, `LegsApart`) and never climbing the natural ground faster than its
  grade (0.15, else 0.12, 0.18, 0.1, 0.21: the first that winds at least 1.5 times the straight line and is
  nowhere steeper than `Walkable`, 0.6, on the graded ground, nor `WalkableDrawn`, 0.75, on the ground as drawn,
  `SteepestDrawn`: the plan's heights on the island's own grid, `IslandPlan.GridPoints`, `DrawnAt`); its bends
  at most `Bend` (18 degrees a metre).
  Its last `Pad` x 2 m go straight to the top. Its level is the ground smoothed along it, held to its grade
  plus 0.04 (`Approach`, 0.35, near the top). `IslandPlan.Shape` cuts and fills the ground to it: flat for
  `Flat` (3 m) each side, eased over `Eased` (3.5 m), where two legs come near their levels blended; the top is
  levelled for `Pad` (5.5 m) round the shrine. The path kit draws its worn earth (C172, `HillPath.AsWorn`,
  in `Land.shader`'s `_Worn`; `../Assets/Boat/Scripts/Paths/CLAUDE.md`); no palms within 4.5 m of it nor
  near the top; `IslandRocks` keeps rocks off it (`PathClear`) and the top (`TopClear`) and lays some beside
  it (`BesideEvery`, about 9 m). Seed 1: 217 m for 121 m of straight line, 7 hairpins, steepest 0.53 on the
  ground as drawn. `PathTests` (it winds, steepest 0.75 at most, rocks beside it and none on it);
  `unity command eval "return PathTests.Table(1);" --result-only`.
- When that walker finds no way (B88: 16 of the first 50 seeds; it gets stuck on a lower hill short of a saddle,
  the clearing is cut into a slope too steep to climb straight out of, or what it finds winds too much, too
  little, or is too steep as drawn), `HillPath.Searched` looks for one on a 2 m grid of the ground (`Ground`,
  A* over 16 headings): never climbing nor falling faster than the grade (`Approach` near the top), never
  below 2 m (the shore), keeping out of the clearing and its bank but for the way out between the huts, each
  change of heading costing (`Turning`), so it lays long legs and hairpins. It eases its limits a step at a
  time and takes the first that holds: the grade (`Easier`: 0.15, 0.12, 0.18, 0.1, 0.21, 0.24, 0.27, 0.08,
  0.3), then the bank round the clearing opened to it, then up to 4.5 times the straight line, then any
  length, and last legs more than 40 m apart along it allowed nearer than 9 m (`Apart`). Every seed's path
  the walker found and that is walkable as drawn is as it was (seed 1 among them). `PathEverySeedTests`
  (in the core too): seeds 1 to 50 each have a path and the shrine, at least 1.5 times the straight line,
  steepest 0.75 on the ground as drawn, and seed 1's path unchanged;
  `PathEverySeedTests.Table(1, 50)` prints each. Finding it by search takes up to about a second (seed 40,
  once, when the home plan is made).
- What grows on the sea bed (`Reef`), and the birds and fish round an island:
  `../Assets/Boat/Scripts/Life/CLAUDE.md`. The surf on the shores: `sea-and-waves.md`.

## The home island grown (C151; in every game since C174)

The starting island grown west into a ridge of about 300 m, 1.71 by 1.11 km on seed 1 (the island sizes study, section
3; the 2026-12-10 ruling), as plain sums in `LandPlan/GrownHome.cs`; it is the only home there is, in play, in the Editor and in the
core's tests (#1023; `IslandPlan.MakeKeptHome` is the small island it was grown from, for its kept ground and old saves). With
no switch, `IslandWorld.Home` hands `IslandPlan.MakeHome(seed)`: today's plan (its village, dock,
hill path, radius and reef numbers unchanged) whose `Shape` is the grown island's, whose `centre` and `half` cover it and
whose grid stays at 3 m on today's points (805² on seed 1, about 44 MB of mesh, four collider tiles).

- **The kept ground** (`kept`, `KeptPiece`, `KeptWeight`, round 3): today's ground bit for bit on the village's ground
  (55 m round its middle), the landing beach, the dock and the water off it, the line out from the dock (1.5 km), the
  lanes to the reef's gap and out through it, the reef 120 m either side of the gap, the first crossing (80 m each side),
  the wreck cay, the sail out to the forest island (from the dock head and from the crossing's start), the start at sea
  at the world's middle (the Editor's raft and the bench's views there) and the bench's arrival lane; eased into the new
  ground over 60 m. New land and the new reef keep out of the water pieces and their blend (`WaterClear`), and the turn
  of the ridge is searched for the room (`LaneClearance`).
- **One island:** today's island is no longer kept whole: its hills stand as the ridge's foothills (the new ground takes
  the higher of the two), and the shore runs from the village's point out over a broad shoulder (`PointAshore`, at least
  268 m across on seed 1 from 120 m behind the village), narrow on the side of the world's middle so the start stays open
  sea (`EastNarrow`, `EastBroad`), one beach line and one reef (today's ring kept by the gap, the new one beyond).
- **The ridge:** the crest (`CrestHeight`, `CrestAside`) runs out to the summit (about 310 m) off to one side and across to
  a west peak (about 270 m) on the other, a saddle between, so both tops stand on the skyline from the dock; near the summit
  the flanks are sharper (`PeakSharp`); buttress spurs fan from the summit toward the dock with gullies between
  (`Buttress`); spurs and gullies run down every flank (`Relief`). The west peak is a summit of its own (round 4): a dome
  about 520 m round (`Dome`, `WestRound`), its top rounded and broken by a lower shoulder (`WestTopAt`, `WestShoulderAt`),
  spurs and winding gullies down every side (`WestSpurs`), joined to the ridge's crest (`RidgeRaw`) where they meet.
- **The streams:** three, each walked down the fall line with a sway, in a valley whose walls follow a smooth axis and
  whose floor widens into a floodplain near the sea, where it meanders and leaves a small delta; the bed falls at least
  0.2% a step and never cuts below 0.4 of the ground's height, so no valley floods inland. The first rises in a hanging
  valley on the summit's dock face and leaves it over a falls of about 60 m (`falls`, `fallsLip`, `FallsAt`), its lower
  valley opened toward the dock so the falls is seen from it.
- **Zones** (`Zone`, `Wetness`): the island flora study's zones by height, wetness (the weather side, the rain shadow, the
  streams and hollows) and slope, their edges broken by noise, the gardens on the gentle ground near the village.
- **The hill path found again** (C170, `HillPath.FoundAgain`): the grown plan's `path` runs from today's foot to today's
  top (the shrine where it stands, its pad levelled on the grown ground, on seed 1 0.75 m higher), found by the path's
  own walker and search (its grades, bench and top pad) on the grown ground. Its points while today's path is within
  `AgainFrom` (10 m) of the kept ground are today's to the bit, and the rest keep `AgainOff` (7 m) off it, so the kept
  ground's bench is today's; no stretch is steeper than today's steepest (`Walkable` for it is today's steepest). Where
  neither finds one that gentle, today's line is levelled again on the grown ground (`Relevelled`, seed 4), and failing
  that today's path is kept as it is (seeds 11 and 20; and seeds 8 and 17, whose tops are on or by the kept ground).
  The grown ground away from the kept pieces is graded by this path, not today's (`GrownHome.Shape` reads today's ground
  without its path, `oldBare`, there). The rocks, palms and plants keep off it as they read `IslandPlan.path`; the
  inland plants keep today's hilltop open, read on today's ground (`GrownHome.OnTodaysHilltop`, `TodaysPeak`), apart from
  the ridge's top; the plant zones' hilltop is the ridge's alone (C154), and the hunter bird roosts on the ridge (C154).
  The storm shrine and the calm stone stand `HillPath.ShrineAside` (3.6 m) east and west of the top (`StormShrine`,
  `CalmStone`). Tests `core/Tests.Landplan/GrownHillPathTests.cs` (seeds 1 and 13, and 1 to 20 long).

**Its five places** (#1555, off until #1565 raises them): a lookout cairn on the summit, a notched stone on the west peak, a
spring at the head of the hanging valley, a great old tree by the falls' stream and an old camp above the far western beach
(`LandPlan/HomePlaces.cs`, `Land/HomePlaceRecipes.cs`, `Look/GreatTreeShape.cs`; `docs/design/studies/home-places/`).

Pictures and what the swap needs: `docs/design/studies/island-sizes/home/README.md` and `swap.md`; tests
`core/Tests.Landplan/GrownHomeTests.cs`.

## Falling water in strands (#1707, the Evening Door's fall)

- **Where:** only an island handed in with a fall has it (`FallingHanded`, by `EveningDoorHanded.HandIn` with the Door's rock, so behind
  `-evening-door-rock`). `DoorFall` (`IslandMaker/EveningDoor/`) says the place: the lip, the edge, the pool, the hollow behind the water, the way in
  and out. The rock is carved to it by `core/Experiments/E1660Door/DoorFallCarved.cs`: **change `DoorFall` and `rock.bin` must be made again**, and
  the edge's place is written a second time in `RockColumns.hlsl` (`FallEdge`, `FallOut`: the wet and the moss), held by `FallingWaterTests`.
- **The water** (`FallingWater`, `LandPlan`, plain sums, any thread): a strand is let go at the lip and followed over the rock it is given, sliding, thrown
  off, struck on a ledge. Each corner keeps the seconds a drop takes to it, so the shader moves the pattern with the drops: nothing is scrolled.
  `FallPlace` is a fall in a few numbers (lip, way, width, flow, level; a `line` where it bends); strands, mist and triangles follow the flow.
- **Drawn** (`FallingWaterStep`, `Boat/Falling Water`, the material `Resources/Falling water`, so no scene to lay): strands, `_MIST` with the bow, `_POOL`
  with the stream. `_FallsWind` is the wind and the clock, `_FallsFacing` the wall's way and how high the ring's shadow stands on the water
  (`ShadedTo`, a table of 48 ways by 14 slopes made with the fall). `-no-falls` hides it. `WetAt` puts a torch out under it.
- **Gotchas:** never multiply the clock by something that varies over a strand or a pixel (static, like a bad television); run a pool's flow in two
  phases for the same reason. The noises fade by how wide a pixel is both down the strand and across it.
- **Another fall:** give `FallingWater.Of` a `FallPlace` and its rock; `FallsOfTheWorldTests` does so for the forest's, home's, the gorges' and the fjord's.
- **Views:** `tools/views/near/e1707-fall-views.txt`; without Unity `node core/Experiments/E1625/pictures.mjs <folder> --rock <folder of rock.bin> --only coming:fallbeach@17.5`.

## The forest island's waterfall and stream (B151)

- **The ground** (`TallLand`, `Scripts/LandPlan/IslandPlan.cs`): a pool carved at the foot of the valley's step
  (`Pool`, 7 m below the step, 6.5 m round, 2.2 m deep at its middle, `poolLevel` the level of its lip down the valley)
  and the stream's bed cut 0.6 m into the valley floor from 22 m up from the beach to the spring (`StreamCut`, faded
  in over 15 m). `streamLevel` is the water's height at each of the stream's points: the pool's level in the pool,
  0.3 m over the bed elsewhere. `FallsDrop` is the fall from the lip to the pool (about 20 m).
- **The shapes** (`FallsShape`, `Scripts/LandPlan/FallsShape.cs`, plain C#, `FallsShapeTests` in the core): the sheet
  leaving the lip at 2.4 m/s and falling on a thrown thing's arc, 3.2 m wide at the lip and 5 m at the pool, striking
  3 m from the pool's middle about 2 s later; the pool's level disc; the stream's ribbon over the ground as drawn, white
  where it runs steep; 70 puffs of spray and mist over the strike.
- **Drawn** (`WaterfallStep`, a raising step, `Boat/Falls Water` with `_Kind` 0 sheet, 1 pool, 2 stream, and
  `Boat/Falls Mist`): within 4 km of the eye, on the world's clock (`_FallsClock`), so a still shows the water and mist
  as a film would. The mist's puffs between 40 and 42.5 degrees from the point straight away from the sun take a
  rainbow's colours, red outside, strongest in a low bright sun at the eye's back. `-no-falls` hides it all (for a
  frame-rate comparison on one build).
- **Heard** (`WorldSound.Falls`): the fall's roar placed at the pool (full within 30 m, falling as 0.8 of the
  distance's power, gone by 1.4 km), the stream's babble at its nearest point (within 90 m). Measured by
  `tools/measure/sound/falls.mjs`: at the pool -18 dB, 50 m down -23 dB, 300 m off the cove -35.5 dB, 800 m at sea
  -42 dB, always from its true way.
- **Views:** `falls:<down>,<up>[,<aside>]` and `fallsbow:<away>,<up>[,<side>]` (the eye placed where the mist stands
  41 degrees from the sun's opposite, for the rainbow), `tools/views/near/b151-falls-views.txt`; bench views
  `falls-pool` and `falls-sea`.
- **Look round** (C187 round one): the sheet is thin ropes and gaps (`FallsWater.shader` kind 0: rope noise long down the
  fall, gaps widening lower down, a veil between, lit through with the sun behind it, an even 0.7 from far off), the
  mist in three groups (`FallsShape.SprayPuffs` at the strike, `DriftPuffs` downstream, the rest a faint veil drifting
  back into the hollow behind the fall), each puff clumped and faded within 6 m of the eye; the pool dark, churned
  white at the strike, foam lace carried outward (two phases, so no big coordinates), rippled and mirroring the sky.
  The rock by the fall (`CliffRock.shader`, the fall's face) is darker when wet, its floors wet gravel with puddles and
  no ledge moss, its moss in patches only where light reaches (`ForestRock.FallsMossOpen`). Views
  `tools/views/near/c187-cliff-look-views.txt` (C186's eight and the fall from its pool and from the sea).

## Broken cliffs on every other island (#1660, behind `-broken-cliffs`)

- **The step** (`Land/Raising/BrokenCliffsStep`): `GroundStep` asks it for the hole, so near ground, far ground (`FarGround`: small squares round
  the hole, stitched to the big ones) and collider leave it out; nothing answers for the forest island (its own cliffs) or the valley isle. On the
  worker with the island: the 4 m skin and its dark core, the 2 m skin and its solid. Raised a slice a frame (`SliceMs`), solids too (`CollideInParts`).
- **Streaming** (`CliffStream`): drawn at 2 m within 420 m, 1 m within 130, 0.5 m within 34 (columns 24); solid at 1 m within 40 m, 2 m beyond, each with a
  let-go line farther out. One piece of work a frame: a copy to the card (at most about 220 KB), a solid laid, a baked solid taken up, a change
  over, a chunk given back. A chunk gives way only once all it holds stand, so every place is drawn once and solid once in every frame.
- **No change at a stroke** (`RockFade`): for 0.5 s old skin and new share the screen's dots (`_RockBand`, `Look/Shaders/StandIn.hlsl`). About 30% of a
  chunk's dots change with its fineness at any distance (`e1660 pops`, `e1660door pops`), so farther lines do not help; the fade makes it 1% a frame.
- **Old scars and fresh ones** (#1661): nearly every scar is painted old (`BrokenRock.hlsl`: lichen on what is dry and open, moss where it is damp and turned from the sun,
  soil and green over the heap, bushes by `LedgePlants`); one stretch in thirty has a fresh one, pale and sharp over a bare heap, and stones come down from it
  (`LandPlan/ScarFalls`, `Meteor/ScarsInPlay`). Home's three are the same in every world. Views `tools/views/near/1661-scars-views.txt`; pictures and
  numbers on its branch, `look/1661-old-scars`, till that joins.
- **The Evening Door** goes through the same step: ring cubes in blocks of eight at the two coarser skins, 0.3 m within 300 m (columns 570), 5 cm
  within 90 (away from the arch 68); feet's own skin with the big stones solid from the start; loose stones by `Graphics.RenderMeshInstanced`, each growing in; its far shape
  (`Land/DoorFar`, `IslandFar.Own`) has the arch open. Views `tools/views/near/e1660-door-rock-views.txt`. Tests `DoorCliffsTests`, `RockFadeTests`, `DoorRaisedTests`.
- **Seams:** a curtain slants past each chunk's edge into the stone, and behind the finer skins lies the core, so a pinhole shows dark rock.
- **Feet:** `Islands.HeightAt` and `GroundBelow` read the broken top; when a new solid takes over under the player, `CliffFeet.Freed` lifts them out of
  it. Plants on broken ground are set on its top or left out, the old rocks there left out, grass kept off it, birds seated on ledges (`Colony.Ledge`).
- **No stone in the air** (`RockHold`, `CliffHold`): rock with rock under it all the way down stands, and the heart of the mass. What juts out is weighed
  from its tip inward: weight beyond a section times how far out it lies, against the faces there and how tall they are. A shelf stands out about 1.5 times
  the square root of its thickness, in metres. Where a section fails, all beyond it is gone, at every fineness. A way, camp or site over a hollow is propped with rock;
  a tree over one stands on the ledge below or is gone. Loose stones sink till three corners or more touch round their middle.
  Mended for all worlds (2026-12-24, `docs/research/experiments/1660-stones-in-the-air-again/`): a tile is asked with the 26 round it, three times, and told which columns
  stand on the ground (`Footed`); laid stone ends at the last laid place (`LaidBetween`); a prop goes down to the ground; no skin cuts through a neck thinner than three cubes (`BrokenSkin.Bares`);
  nothing is planted on a fin of rock narrower than 0.9 m (`BrokenCliffs.Slender`, part of `Changed`).
- **Look:** `Boat/Broken Cliff` (`BrokenRock.hlsl`, the Door's) in `CliffLook`'s colours; ground left on the tops is the island's own material.
- **The middle size** (`RockMiddle.hlsl`, #1661): courses, steps, joints and bitten corners from 10 cm to 1 m, height, normal and shade from one set of sums, off where a pixel is 0.45 m wide; edges
  bitten in shape at the 1 and 0.5 m skins (`BrokenSkin.Bitten`). Pictures and costs `docs/research/experiments/1661-the-middle-size/`; `NoWayIntoTheRockTests` sends rays at it.
  Low detail compiles it out (`_ROCK_PLAIN`, set by `SettingsApplied`).
- **In layers** (`-cliffs-in-layers`, one of the parts everybody has, D66; `-not cliffs-in-layers` gives the blocks back): the same step, streaming, solids, scars and heaps, but the wall is `LandPlan/StoneLayers` by the rock's page: basalt flows (jungle, cone, moor, bamboo, ash garden, lantern moss, palm isles),
  chalk with flint lines (downs), sandstone ledges (thorn, bird mountain, lodestone), jointed granite (pines), organ pipes (organ), geode crust (geode: `StoneLayers.Hollow`, hollows broken open in the face with crystals grown inward, `LayerHollow` paints their rings); every other island, home among them, keeps its blocks. Painted by `RockLayers.hlsl`, compiled only with `_ROCK_LAYERS`.
  Beside a worn gorge the layers are painted by `_ROCK_GORGE_LAYERS`, the gorge in its own colours (`_GorgeOld`, `_GorgeDark`). An island's kept file says its page and whether it is wet (`BrokenCliffsStep.Keep`).
  A page with `steps` (granite, geode) gives each block level joints of its own and lets some be twice as wide or high; one with `turfToTheRim` (all six) ends the turf at the cliff's edge (`RimTurf`); one with `smoothScars` (chalk) breaks in a smooth hollow (`FreshScar.Shell`), and the sea before it is milky
  (`MilkyFall` says where, `ScarsInPlay` hands it to `SeaMilk`, `SeaChalkMilk.hlsl` paints it: by the sea's one word for what is met, `SEA_MET` (`LooksCompiled.Milk`), compiled in only while such a scar is within 1.5 km).
- **Far off** the island's far shape is still the height map's: within 0.1 pixel on average of as near to the new skin as to today's cliffs, 2 to 12 km.
- Tests: `CliffStreamTests`, `CliffPieceTests`, `CliffFeetTests`, `RockHoldTests`, `NoStoneInTheAirTests` (two small headlands in seconds, seeds 2 to 20 long) (`core/Tests.Landplan`), `BrokenCliffsRaisedTests` (`core/Tests.Integration.Islands`).

## The forest island's cliffs (C184, the model; drawn in C185)

- **What:** the forest island's weather shore and the rock behind its fall, cut once as the island is made by the sea,
  falling rock, the rain and frost (`docs/design/studies/cliffs.md`), kept as a signed distance beside the height map
  so it holds notches, overhangs, caves, arches and the hollow behind the fall. Plain C# in `Scripts/LandPlan/`:
  `CliffBeds` (the lava beds from the seed, pinned at the fall), `IslandFlow` (each ground cell's drained area),
  `CliffFrame` (along the foot, out to sea, up), `CliffFace` (the rows, the top and floor grids, the fallen blocks, each
  process a method), `ForestCliffs` (`Of(plan)`: the sea's zone and the fall's, their run, `Distance`, `BedAt`).
- **Columns** (C185): each columned bed's joints from the seed (`CliffFace.Columns`): colonnade 0.5 to 3 m wide,
  entablature 0.3 to 1 m, sheeted slabs wider; leaning and curving slowly along the face and twisting in the
  entablature (`Shift`), each column broken at its own heights with pieces set back (`Break`), and their edges
  rounded in the field (`FaceAt`). The collapse falls the same columns.
- **The mesh** (C185, `CliffMesh`): surface nets over `ForestCliffs.Distance` a chunk at a time, each grid edge owned
  by one chunk so chunks join with no gap, blocks the bounded field shows empty never sampled, each vertex projected
  onto the surface, its bed kept for the paint. Tests `core/Tests.Landplan/CliffMeshTests.cs`.
- **In play** (C185, `ForestRock`, plain C#): the ground grid's quads where the cut rock's top leaves the drawn grid by
  more than `Tolerance` (0.12 m) or the grid is steeper than `Steep`, and a ring of one quad round them, are the hole
  (`Holds`, joined to the fine skin's hole in `GroundStep`); seed 1's hole is 6,827 quads of 4 m, nearly all of it the
  face, the platform and the talus. In the hole the field is the cliffs' own (`Field`); within `Blend` (2 m) of its outline
  it blends to the grid's drawn ground sunk `Sink` (0.1 m and 0.1 a cell) under the grid, and past the outline the
  chunks run on under the grid by a quad, so there is no gap and nothing pokes through. Under the grid by more than
  `Below` (1 m) inside the zone the field is the cliffs' (the caves under the plateau). The rock is meshed in chunks of the
  island's frame (`Key`, `Chunks(level)`, `Mesh(key)`, each overlapping its neighbours by a cell, `Rim`, so chunks of two
  sizes meet with no crack): `Mid` 2 m cells in 32 m chunks for the whole zone (543 listed, 363 with rock, 263,000
  triangles, about 0.55 s on all cores as the island is made), `Near` 1 m within 150 m, `Fine` 0.5 m in 16 m chunks within
  40 m. Each vertex is painted (`Paint`): its part (face, top, floor, fallen block, `CliffFace.PartAt`), how open it is to
  the sky (the field sampled out along its normal and up), how wet (below a permeable bed's top under the seeps, by the
  fall's spray) and how green. `GroundBelow(from)` is the rock's first surface down from a point in the hole (NaN
  elsewhere); `Islands.GroundBelow` asks it and the plan's height elsewhere, and a hull's bed (`Boat.bedAt`) is it from a
  metre over the still sea, so a boat under an overhang floats over the notch's floor.
- **The steps** (`Land/Raising/`): `CliffsStep` makes the model from the plan alone on a worker before the ground
  (`MakeOrder` -1; `-no-cliffs` leaves the island as it was) and the hole with the ground's heights; `CliffRockStep` meshes
  the mid chunks with the island, raises them in its near LoD (so far off the height map's far ground stands in, its
  silhouette the same), each solid, and near the eye (`EveryFrame`) makes the finer chunks on workers three at a time, a
  mesh and a collider baked off the main thread, raised within `SliceMs` (2 ms) a frame, a mid chunk given to its finer
  ones only once all of them stand and taken back past the let-go lines; `Busy` holds `Islands.Ready` until they stand.
  The rock's beds, the columns' joints (`_CliffJoints`, a row a bed a face: where each column starts and how wide) and the
  island's middle go to the shader as globals.
- **The paint** (`Land/Shaders/CliffRock.shader`): colour by bed (dark colonnade, browner entablature, grey sheeted lava,
  rusty scoria, red bole, brown tuff), the colonnade's joints where the model's columns stand and their cross breaks,
  darker where closed to the sky, the waterline's black band with weed under it and lichen over it, wet streaks and moss
  under the seeps, grass on ledges, the platform's boulders, the blocks paler; the island's own greens from its block.
- **Touched** (`node tools/measure/land/cliffs.mjs`, Play mode): a walker behind the fall and under an overhang of the sea
  cliff, and the raft rowed at the face; each on the drawn fine chunk (`ok` lines and "cliffs touched: as meant").
- **Pictures:** `tools/views/near/c185-cliff-views.txt` (places `seacliff:<along>,<out>,<up>[,<look along>,<look up>]`,
  `seacliffunder:<near along>,<up>[,<aside>]`, the spot found by `ForestCliffs.UnderOverhang`, and
  `fallsbehind:<along>,<up>[,<look along>]`), the film `c185-cliff-film-views.txt`. `forest-rock [seed]` in `core/Islands`
  prints the hole, the chunks, their triangles and cost.
- **Cost:** about 1.4 to 1.7 s for seed 1 on the PC (timed by `forest-cliffs`; its test counts the rows stepped), made on a worker before the forest island's ground. The talus lies in round cones (`CliffFace.TalusAt`, `ConeShare`) and a fallen block lies on its flattest side, as low as its lowest corner's floor (`Settle`).
- **Tests** `core/Tests.Landplan/ForestCliffsTests.cs`; pictures `dotnet run --project core/Islands -c Release --
  forest-cliffs <folder> [seed]` (slices, plan, views).
- **Look rounds** (C186): the talus cones' size varies along the face (`CliffFace.Spread`, two seeded waves, `ConeLeast`
  0.1 to `ConeMost` 1.8 of the talus), chipped rubble heaped on them (`Rubble`, about 1,900 blocks of 0.3 to 2.2 m on
  seed 1), every fallen block cut by two seeded planes (`Chip`); the hollow behind the fall rounded in plan
  (`RecessRound`); the spot under an overhang (`ForestCliffs.UnderOverhang`) has rock overhead whose lip is seen within
  `UnderLipMost`, the sea clear ahead and a side open, and looks out along its own part of the face. The paint: colours
  1.4 times lighter (`RockLift`), sunlight wrapped round rough faces (`Wrap`), light thrown up off the sea onto faces
  that look down (`Bounce`), a dark band along every joint (`JointDark`), column ends on the roofs (`EndSize`), a finer
  roughness (`FineBump`) and speckle, softer talus stones without rings. Judged by `python3 tools/views/near/cliff-score.py
  <views.json> <folder> <round> <scores.json>` (tone chart, colour, detail, clipping, upright grain against reference
  photos) over `tools/views/near/c186-cliff-look-views.txt` taken full size (`--game -views-saved --game 2560x1440`).
- **Relief in the faces** (C187 round two): above `CliffFace.ReliefFrom` (12.5 m, over `ReliefOver`; below it the
  notch's band keeps C185's small set-backs) each column stands out or sits back by up to `ProudColonnade` (0.55 m;
  entablature 0.2, sheeted 0.35) and a broken piece sits back `SetBackLeast` to `SetBackLeast + SetBackMost` (0.25 to
  1.35 m) in `SetBackShare` of pieces (`Break`); each column's face is two flat facets meeting at a seeded ridge
  (`Facet`, slope up to `FacetSlope` 0.58, added to the field's slope bound), so columns meet in a V. The fine 0.5 m
  mesh is drawn to `CliffRockStep.FineReach` 64 m (let go at 80). The paint shades column faces with the triangles'
  own flat normals (`FlatFaces`), one turn a facet instead of a rounded one, more grain kept at a distance (`Seen`),
  darker joints, lighter rock in sun and darker shade.
- **Roofs, waterline, talus** (C187 round three, `CliffRock.shader`): every face that looks down (all beds) shows column
  ends from below (`Stones`, cells of 0.7 to 1.4 m, 1.6 times wider in the soft beds, each a dome with a dark joint
  round it and some sunk), wet drips at their joints; walls closed to the sky run with wet streaks; the splash band at
  the waterline is near black and shining on the face and blocks; the talus' stones are domes of 0.35 to 1.8 m with
  dark crevices between, its fine grain and bumps damped. The view `cliff-roof` (the overhang's spot, looking 55
  degrees up) shows the roof; round two's relief moved the overhang spot, so `cliff-under` now sees mostly sky.

## The forest island's old shrine (B154)

- **The plan** (`OldShrine`, `Scripts/LandPlan/OldShrine.cs`, plain C#, `OldShrineTests` in the core): on the ledge's
  flat beside the waterfall (`TallLand.shrineLedge`, `shrineLevel`), facing `TallLand.shrineOutward`: of the ways within
  70 degrees of down the valley from which the sea is seen over the land, the one nearest the home island
  (`OldShrine.OutwardFrom`). Five carved panels on a low plinth, read left to right by one standing before them (the
  song's first verse, D8: the village, the great storm's tower over it, canoes leaving with birds over them, the star
  they follow, the island beyond); a capstone still on the first two and another fallen, a pillar standing, one cut
  short and one lying, a plinth stone slipped, loose stones; moss on the tops and roots from behind over the panels
  and down the gaps between them. The carving is `OldShrine.Relief(picture, u, v)`, cut 3 cm into the stone; each
  panel's face is a grid of 60 by 80 cells, so the pictures are real relief a torch rakes across.
- **Drawn** (`OldShrineStep`): the forest's stone darkened and weathered (streaks, lichen, green), the carving's grooves
  dark with dirt in its painting, moss and roots in their own materials; solid (a box a stone); in the island's near
  set. `-no-shrine` hides it, for a frame-rate comparison on one build.
- **Kept clear:** rocks keep 9 m from the ledge's middle (`IslandRocks.LedgeClear`), standing trees out of a lane 110 m
  long out from the ledge along its facing (`ForestTrees.ViewLong`, `ViewWide`), so the view over the crossing is open.
- **Views:** `shrine:<away>,<up>[,<aside>]` (before the panels, `aside` along them, 1.02 m a panel) and
  `shrineout:<away>,<up>` (out over the crossing), `tools/views/near/b154-shrine-views.txt`; a view's `with` of `torch`
  stands a burning torch beside the eye. Bench view `shrine`.

## The village (`Scripts/Land/`, D6)

**Laid again fresh (C149):** the starting village's new plan, in plain C# in the island maker
(`IslandMaker/City/HomeVillage/`), keeps every piece below at its place and replaces the six round huts with nine homes,
their households, pads, ways, shore and things; play lays it (`City/Game/HomeVillageLaid`, `HomeVillageDrawn`, filled
into the land's face `VillageHomes`): its round huts are the huts walked into below, the long houses, the canoe shed and
the rest drawn round them (`../Assets/Boat/Scripts/Land/CLAUDE.md`, "Resting places"). Each hut's firewood is stacked in
the lee of its belt's steady wind (#1607, `HomeVillageSite.windBlows`, filled in `HomeVillageLaid.Site` from `WindBelts`;
`HomeWoodpileTests`), not away from the sea. Left unfilled, `Village` lays the
six old huts (`HutPlan.Of`). Its pictures and moves: `docs/design/studies/home-village-new/README.md`.

`Village` builds the home village as it looks:

- huts round a clearing, a shelter, a fire, and a dock into the lagoon, solid
  below its boards for a hull to lie against, with four dock posts a boat's
  mooring rope is tied to (`Bollard`, B03);
- sited by `IslandPlan.Home`, which levels its ground (`village`, `dockFrom`,
  `dockLength`);
- the fire and the dock's torches are lit from dusk to dawn by the shared
  hour (the torches are loose things a hand takes, with four spares on a rack
  by the fire: B83, `Assets/Boat/Scripts/Land/CLAUDE.md`); the fire's smoke rises a few metres day and night (prewarmed, so it is there from the first moment)
  and streams with the wind, thinning as it goes: about 20 m of height in a calm (B128, `Village.Carry`,
  `Smoke.shader`); the fire's glow by night is as big to the eye from two
  kilometres as from two hundred metres, and its flicker the same on every machine; the fires show on the
  water (`Sea.shader`'s `_FireAt`);
- the huts walked into (B234, `HutPlan`, core, `HutTests`): six, 6.5 to 8 m across, the wall 2.45 to 2.6 m, the
  thatch resting on it with eaves over 2.1 m and the peak 5 to 6 m up, each hut's inner edge where the smaller huts'
  was (their middles 12.5 to 13.5 m from the fire); a doorway 1 m wide and 1.85 m high over a plank threshold to a
  floor of trodden earth 0.1 m up; solid at the wall (0.6 m through, so a long step never passes it) and the posts
  only. Inside, all from the kit: the rafters under the thatch (lashed at the knee), a hearth ring (unlit), three
  sleeping mats, a net and a bundle of flax hung from the rafters. `Village.Indoors(p)`: the wind and the rain are
  12 dB quieter and dulled inside (`SeaSound.Sheltered`, `Muffle`'s gain and cutoff). `node tools/measure/land/hut.mjs [--hour h]
  [--film <folder>]` walks in, looks round, sits, lies, walks at the back wall and out;
- solid to walk on and into; nobody lives there yet. Its people are counted only by the economy (`Settlement`'s
  Village, `../Assets/Boat/Scripts/Goals/CLAUDE.md`): 9 to 12 in its six huts since K35 (the owner's answer: "fewer
  people, same huts"; one or two a hut, 36 to 48 before), the economy still counting it as its 36 to 48 (its trade, stock
  and jobs as before, so the first days play as before); a small village 7 to 12 (14 to 24 before) in its 5 to 10 houses
  (`Sites.cs`), a farmstead 4 to 8 as before.
  The table: `dotnet run --project core/Islands -c Release -- villages 1`, `docs/design/studies/K35/villages.md`;
- the world's own switches (B254, `WorldSwitch`, built by `Village.Switches` from the kit), each worked with an empty
  hand as the dock's bell is (look at it, close a hand; the ring shows on it): a wooden gong hung between two lashed
  posts 5.5 m to the side of the fire (`Village.GongOut`) moves the day on to the next of dawn, noon, dusk and night
  (`SwitchPlan`, core, `SwitchTests`); on the hill, 3.6 m either side of the shrine (`ShrineAside`), an offering bowl
  on a post in a ring of stones calls the seed's next storm here in ten minutes, its signs as any storm's
  (`WeatherAhead.StormIn`; the home waters have no storm of their own, so the bowl opens them, `homeShare` 1), and a
  great calm stone sends it on (the home waters closed again, the next calm here in a minute). What they do is
  `WorldDeeds`, which the menu's Debug page's time and storm rows call too. The host does it; a crew member's
  stroke goes to the host (`NetWorld.SwitchRpc`, `DeedRpc`) and every machine hears it (`SwitchSoundRpc`; a gong, a
  knock in the bowl, a click on the stone). `node tools/measure/land/switches.mjs [--film <folder>]`: the gong struck four times,
  the storm called and watched for 10.5 min of the world's clock, sent on, and the Debug page's rows;
- also by `Village`: the shrine at the top of the hill path (`Shrine`, B81; not under the village, its own
  object): a dry-stone platform 3.4 by 2.4 m and 0.55 m high with a standing stone, two carved posts and a
  beam before it, shells, small carved figures and smooth stones at its foot, facing east; solid (the
  platform, the stone, the posts), drawn to about 700 m. `node tools/measure/land/shrine.mjs` (Play mode) walks the path
  by script from the village to it: the time by the game clock, the length against the straight line, the
  steepest stretch underfoot, how far the feet strayed. Pictures: `node tools/views/sky.mjs <folder>
  tools/views/near/shrine-views.txt` (the path from below, a bend, the shrine, the view from the top by day, at sunrise
  and with towers of cloud and a storm out to sea);
- also by `Village`: the flax rack by the dock's foot and the loom under the
  shelter (`../Assets/Boat/Scripts/Land/CLAUDE.md`), and the new mast by the dock's landward end
  (`Land/VillageMast`, `../Assets/Boat/Scripts/Land/CLAUDE.md`).
- drawn by distance from its fire (F50, D53, `VillageStandIns`, `VillageLevels` in the core with `VillageLevelsTests`):
  once laid, its kit parts (about 800, each its own renderer before) are merged by look, a mesh a material, into one
  `LODGroup`: whole to 300 m (Andrew, 2026-12-01; 9 draws, about 92k triangles), plain to 600 m (the parts 0.5 m long and 6 cm thick and
  up, a round one a prism; 6 draws, about 8k), the block to 2.5 km (each hut's wall a prism, the shelter's posts, the
  dock's boards and piles, the clearing, laid by the same calls as the whole; 4 draws, about 500), each handed over by
  a dither cross-fade over 0.5 s. The thatch, drawn many at a time by the kit, is frayed to 600 m and a plain cone in
  the same straw past it (`ThatchShape.Plain`), cross-faded by a dither band in each roof's place as the trees' levels
  are (F49). The shrine's bowl and calm stone on the hill are merged apart and drawn at every distance as before; the
  glow, the smoke, the flames and the game post's ribbons stay their own. The parts keep their objects and solids,
  their renderers off. `-no-village-standins` (`VillageLevels.Off`) draws it as before (each part its own, one
  `LODGroup` culled under 0.01 of the screen, the thatch to 600 m and then none). Measured by
  `node tools/measure/land/village-standins.mjs <folder> [--film] [--sharp]`.

How a game begins (the start, the starting wind, the gust, the skip points,
washing up): `../Assets/Boat/Scripts/Land/CLAUDE.md`.

## Hills shaped by thousands of years of water (#1770, `-old-land`, off)

- An island's hills, great ones too, are worn once by the long ages (`LandPlan/Erosion`), its shore cut into bays and headlands first, before anything is laid on them; what is laid, the near shape and the far one all follow. How, and the numbers to turn: `Assets/Boat/Scripts/IslandMaker/CLAUDE.md`, "Old land".
- Two players must both have it or neither (`SameWorld`); an old save's islands are other islands under it.
- Pictures of ten kinds, the counts and what is weak: `docs/research/looks/old-land/README.md`; joined with its rivers (give `-river-to-follow` too), `third/README.md` beside it.

## Trails that lead to a view (D35, D36, `-trails-to-views`, on since D66)

The near isle's hill path goes on past the tern to a seat that faces Maru's raft on the far reef (`NearIsleTrail`, pieces of its village like any other). About one ordinary island in three
(with `-island-plants`) has a seat at the end of its footpath (`ViewTrails`, given as the island is made; `TrailsInWorld` draws it with `SmallPlaceShown`). What a seat gives away is hidden from the landing and the way in, and is
drawn on the crew's chart by `PlacesTold.Chart` once somebody has kept by it three seconds. The rule, the counts and the pictures: `docs/design/studies/trails-to-views/README.md`.

- **A hill shows no more far islands than a deck does** on this world's curve; only what the island hides is new from its height. Do not look for goals by height.
- **A goal must be drawn:** homes are given away by the lamp at their landing, seen to 14 km (`LitHomes`, `HomesFarLamps`: every far lamp in one mesh, one draw, none by day; within 4.4 km `HomesInWorld` has it) and by their smoke (`FarSightsShown.Smoke`). The other island's
  own ground and the curve of the world decide from where a lamp is seen: `dotnet run --project core/Islands -c Release -- night <folder> <world>:<island>`.
- **What one finds there** (`Finds`, the one table; `TrailFinds` deals it): a thing on the raft or in the canoe, one by the landing of every island another could point at, one by each homes' landing, and Maru's sail in the raft's hut
  (`NearIsleTrail.SailLies`). It is a loose thing like any other. Taken once: its number is on the flax's list of pulls (`FoundThings.Stand`, 40000 on; what was given to somebody, 60000 on), which the host shares and every save keeps, and
  which `Flax.Prune` leaves alone. A new find: a row in `Finds`, a `LooseKind` and a size in `FoundThings`, a shape in `FindPieces`; `WhatOneFindsTests` fails until all have it. One that tells something marks the chart as it is taken (`FindsKnown`);
  one for somebody is carried up to them (`NearPeople.Brought`). Study: `docs/design/studies/what-one-finds/README.md`.
- **The bench draws near detail by a piece's corner:** give each piece its own (`NearIsleTrail.Piece`), or it is drawn as from afar.

## Ordinary islands planted (#202, `-island-plants`, on since D66)

All twenty-two kinds of the island maker's islands get plants, ground, a footpath and a sound of their own in place of home's
shore plants on painted ground: ten ordinary ones (green downs, thorn scrub, bird mountain, pine fells, palm isle, cloud jungle,
mangrove maze, organ pipes, smoking cone, high moor) and twelve strange ones (salt, ice, glass, ash garden, lodestone red,
whalefall, sleeping giant, risen reef, mushroom wood, lantern moss, bamboo, geode). Every great city's island and home are left
as they were. Every copy of the game in a crew must start alike: the trunks are solid.

- **The plan** (`Scripts/LandPlan/`): `IslandPlanting.Lay` reads what each place is like (`PlantPlace`: slope, shore, hollow, wet,
  lee or weather side, shade, and three fields of drifts, 60, 22 and 7 m wide, `Leaves/PlantFields`), then lays a kind's rules
  (`PlantRules*.cs`) in order. A rule is a grid, a share, a size, the room it keeps, a clump, and `where`, how well a place suits it.
  Tries run across the cores, each in its own slot, and are taken in order, so every machine has the same island. A new kind is a
  list there, its shapes in `Look/IslandPlantShapes*.cs`, its ground in `IslandMaker/IslandGroundCovers`, which reads the same fields, so
  the bracken stands on bracken's ground.
- **A big island** (400 m in radius or more, `PlantSquares.From`, #1727) is planted a square of 128 m at a time, each by itself: of two
  places tried that want the same room the one whose rule comes first has it, then the one whose turn from the seed is lower,
  asked back from neighbour to neighbour only as far as they touch. So a square is the same to the bit whatever was made before
  it and on every machine. What has a trunk or a crown, or is seen from over 520 m, is laid whole as the island is made: shade,
  solid trunks, animals, bats' trees and trails ask that and nothing else. The low plants come within 560 m of the eye and go past
  760. A new rule that is seen from farther than 520 m and has neither trunk nor crown goes in `PlantSquares.SeenFar` (a test
  holds it). A smaller island is planted whole, in the rules' order, as before.
- **Where nothing stands:** ways, landings, sites, rocks, water (but mangroves), rock steeper than 1.3 (`GreenBank`). A bank
  between 0.9 and 1.3 is drawn green, and takes the kinds whose rule says `steepest` that far.
- **The strange kinds** (`PlantRulesWhite`, `Heat`, `Alive`, `Shade`): each strange thing obeys a rule by where or how it is laid
  (`LandPlan/`'s file heads say each; `IslandPlantsTests.EachStrangeThingKeepsItsRule` holds most of them). They are only looks:
  no crust gives way, no cap poisons, no vent burns yet. What glows glows as paint: nothing gives light at night.
- **Every beach** (`PlantBeaches`): two strewings, one big thing and the dune grass's circles, by the island's kind; thick where the
  shore faces the weather (`PlantPlace.weather`), about a fifth as thick in the lee. Wide flats lie only 0.3 m up, so a beach is
  planted from `LowBeach`, 4 m in from the water. **Where it meets `-beach`** (`feature/beach-look`): that switch draws the sand,
  the wet and the line of weed painted at the water's reach; these are solid things lying on it, from about 1 m in, and
  `PlantsStep`'s own driftwood, weed and shells still lie on the line. The circles' tone is a guess at the kind's sand
  (`StrangePalette.Scratched`): if `-beach` gives a kind another sand, change it there.
- **The steep banks** (`PlantBanks`): from a slope of 0.72 to 2.3, ledges, hanging roots, moss and a streak of water (icicles on
  the ice; ledges and roots alone on the dry kinds), lying on the bank's own slope. Past 2.3 a face stays bare.
- **Rests** (`IslandRests`): the strange kinds' great thing and every kind's seat at the view; a hearth, a seat and a wind wall in the
  lee within 260 m of the first landing. A steep little island may have no ground flat enough for a hearth, and has none.
- **The footpath** runs from the landing to the island's best view (`PlantedIsland.trodden`, drawn by the path kit) with its marks
  (`PathMarks`).
- **Cost** (triangles of plants, the dearest of twelve ways looked at five eyes, the island today in brackets; home today 58k near,
  1,544k middle, 2,230k far):

| Kind | Standing | Near | Middle | Far |
|---|---|---|---|---|
| green downs | 71,906 (2,434) | 30k (57k) | 260k (46k) | 50k (2k) |
| thorn scrub | 62,858 (5,272) | 27k (64k) | 145k (158k) | 45k (1k) |
| bird mountain | 19,742 (5,234) | 35k (93k) | 390k (603k) | 21k (1k) |
| pine fells | 14,365 (712) | 22k (17k) | 263k (192k) | 1k (0k) |
| palm isle | 17,812 (5,164) | 43k (67k) | 326k (219k) | 149k (96k) |
| cloud jungle | 12,479 (1,449) | 31k (28k) | 259k (97k) | 0k (0k) |
| mangrove maze | 10,263 (4,701) | 23k (171k) | 205k (243k) | 16k (0k) |
| organ pipes | 43,936 (5,918) | 33k (83k) | 326k (514k) | 40k (1k) |
| smoking cone | 22,047 (2,649) | 22k (26k) | 241k (197k) | 95k (1k) |
| high moor | 30,698 (626) | 23k (14k) | 346k (116k) | 2k (0k) |
| salt pans | 66,853 (10,002) | 30k (87k) | 187k (319k) | 174k (1k) |
| ice-bound skerry | 71,984 (9,787) | 12k (72k) | 212k (394k) | 168k (3k) |
| glass dunes | 21,118 (4,734) | 21k (154k) | 200k (151k) | 21k (0k) |
| ash garden | 84,194 (4,681) | 22k (84k) | 385k (133k) | 26k (1k) |
| lodestone red | 73,836 (3,044) | 21k (126k) | 292k (228k) | 143k (3k) |
| whalefall | 71,537 (5,486) | 36k (123k) | 278k (229k) | 330k (3k) |
| sleeping giant | 60,925 (4,317) | 46k (58k) | 323k (98k) | 225k (0k) |
| risen reef | 37,711 (2,067) | 37k (38k) | 495k (81k) | 329k (1k) |
| mushroom wood | 30,710 (5,007) | 24k (46k) | 384k (153k) | 187k (2k) |
| lantern moss | 30,685 (4,425) | 17k (55k) | 259k (127k) | 80k (1k) |
| singing bamboo | 14,764 (2,481) | 37k (31k) | 329k (213k) | 130k (1k) |
| geode isle | 43,950 (3,500) | 23k (57k) | 270k (164k) | 144k (1k) |

  `core/Tests.Integration.Islands/IslandPlantsTests` holds the island's own plants under home's in every way looked all along the
  footpath. Inside a palm isle's thickest grove the game's own palms, as they are today, take it to 122k near.
- **Pictures without Unity:** `tools/ashore-bench/`; kept in `docs/design/studies/ashore/`.
- **What moves on them:** `../Assets/Boat/Scripts/Life/CLAUDE.md`, "The animals ashore" (`-animals-ashore`, off); on the island of dinosaurs, `../Assets/Boat/Scripts/Legend/CLAUDE.md` (`-dinosaurs`, off).
- **What moves on them:** `../Assets/Boat/Scripts/Life/CLAUDE.md`, "The animals ashore" (`-animals-ashore`, off).
- **What the farms keep:** `../Assets/Boat/Scripts/City/Game/CLAUDE.md`, "The village's animals" (`-village-animals`, off).
- **Still painted ground:** faces steeper than 2.3, the clearing kept round a landing, the ground kept for a settlement that is not yet built, and the cities'
  islands.

## The starting cay made (`-cay-made`, on since D66)

- `CayPlan` (`LandPlan/`) is its shape, palms and places in the cay's own frame, `side` and `ahead`, ahead being the way the
  starting wind blows, to the smoke. `IslandPlan.MakeWreck(seed, home, made)` gives the plan its `cay`; `IslandOptions.cayMade`
  and `IslandWorld.MakeTheCay` choose it, `IslandsAsked.Begin` reads the switch (`CaySwitch`). Off, `cay` is null and nothing changes.
  Everybody in a crew starts with the same switch: its ground and trunks are solid.
- `PalmGroves.Place` lays `CayPlan.Trees`; `PlantsStep` keeps plants off its places and the line of sight to the smoke (`CayPlan.Kept`);
  `GroundPalette.Cay` is its paler, drier grass.
- `Land/CayWreck`, `CayCamp`, `CayShore` and `CayTerns` are its things, laid through `CayLaid` as building kit recipes; `CayStep` makes them on
  the worker and raises them. The wreck and her rag are drawn as far as the cay; the rest near.
- `Castaway` puts the raft's logs, mast and the mould by `CayPlan` (`Dry` moves one up the beach where the wash would reach it) and wakes
  the player lying down (`ILandCrew.WakeLying`): any step gets up, as from any rest.
- Tests: `core/Tests.Integration.Islands/CayMadeTests.cs`. Pictures: `tools/sea-bench/cay-views.mjs`; the study: `docs/design/studies/the-cay/`.

## Home planted (#202, `-home-planted`, on since D66)

The grown home's forest, inland plants and most of the palms on its hills are replaced by six places planted by the ordinary islands'
code (`IslandPlanting`, `IslandPlantStand`). Every copy of the game in a crew must start alike: the trunks are solid.

- **The plan** (`LandPlan/HomeWalk`, `HomeGardens`, `HomePlanted`, `PlantRulesHome`): found on each seed's own ground, from the plan alone.
  `HomeShares` says how much of each place a spot is, on an 8 m grid. What is small is laid only where people walk (`nearPeople`).
- **What stays:** the village and its palms within 46 m, its gardens' flora, the shore's flora, the hill path and shrine, the streams, the pool
  by the cave's door, the birds' roosting trees (45 m), the home's places, a shore clear of trunks for a swimmer. Nothing on home is gathered
  by hand: flax, timber and resin grow on other islands, and no code takes a nut from a palm.
- **Sights:** nothing tall is laid in a line from the top to the village, the dock, the gap, the wreck cay or the next island, or from a bend to
  what it shows; nor is a palm kept there past the village.
- **The ground:** `HomePlanted.Coloured` changes the layers' map (lush, dry, worn) by place; `GroundPalette.HomePlanted` lays leaf litter only
  under a crown (`_LitterUnder` in `Land.shader`, 0 everywhere else).
- **From far off (#1709):** the island one knows, not a blanket: its ground on an 8 m grid in the near ground's own colours (`LandPlan/GroundFar`: the shader's sums on
  the same layers and palette, what is finer taken at its mean), each tree and palm a small crown on a trunk (`Far/FarWoods`, colours `HomePlanted.Leaf`), the village's roofs and its red tree
  (`IslandPlan.VillageRoofsOf`), a village's smoke (`-far-sights`). 161,000 triangles where one blanket at 4 m was 170,000. Until its woods are known (`WoodsKnown`) it is the bare hill in the
  woods' mean green. The far shape takes the low sun as the ground does (`LowSunGrazing`), and is drawn before the falls and smoke while it hands over. How alike near and far are:
  `tools/ashore-bench/alike.py`; pictures `docs/design/studies/home-from-afar/`.
- **Cost:** 962,000 triangles of plants at the dearest of six places, where today's are 2,928,000 (`tools/ashore-bench`, `home 1 [--plants]`).
- **Pictures:** `docs/design/studies/home-planted/`.
