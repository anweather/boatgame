# The building kit (`Boat.Kit`, `Boat.KitDrawn`)

What every new building stands on (C164, step 4 of `docs/design/studies/settlements-in-the-world/`, D56): a building's
recipe of parts in looks, as plain data, and the mesh data drawn from it. Below the island maker, the great cities and
the settlements: they all build with it, and it names none of them (C173: each city look carries its own bone form and
worn and fine tints, `CityLook.Bone`, `WornTint`, `FineTint`, filled by its city's entries in `CityLooks`).

## As a module (R25)

- **Is:** `Boat.Kit` (this folder, plain, built in the core): `KitRecipe` (a recipe: its parts, rooms, openings, doors,
  rests and the ship's room), `KitParts` (the parts as plan shapes: posts, beams, gables, roofs, arches), `KitSolid` (one
  shape in one look, `SolidShape`, and its triangles, `KitCost`), `KitGrown` (`Grown`: soft bodies laid as smooth sheets, tubes and leaves or as flat facets (`Facet`), a `GrownSkin` a look, drawn whole, plain or always, which `KitMesh` lays; `KitThin` (any recipe made light for a distance: `KitRows`, `KitHidden`, `KitCollapse`, `KitShapes`; `KitHome` its rooms and when they are drawn), `KitCanopy`: a broad cap's reach over what it shades), `KitStorey` (in `KitRecipe`, `storeys`: one floor of a building from within: the box, doors, hearth, lamp, windows and small lights it is lit by, its wall's inner line, its clear floor and where one must be able to stand; the kit bench lights a room by it, `KitMesh.LitFor` marks its indoor faces, and nothing in Unity lights by it yet), `KitShell` (a recipe's walled rooms), `RigShapes` (a ship's gear as grown skins: spars, ropes, shrouds, furled sails, awnings, lanterns, nets, coils, casks; the hulk quarter and the made ship rig with it), `KitLeaf` (a
  door's leaf on its hinge), `KitMesh` (a recipe as mesh data: a skin a look, whole, plain and block, mirrored, the
  thatch's own), `GabledThatch` (a gabled roof's straw), `CityLooks` (every look's id, paint and swatch layer),
  `KitThin` (any recipe made light for a distance: `KitRows`, `KitHidden`, `KitCollapse`, `KitShapes`; `KitHome` its rooms and when they are drawn; the doc's "Thinned"),
  `KitPaintings` (the painted looks and `KitLaying`; `KitSheet` a town's on one picture; `HullPaint`, `StreetPaint`, `TidePaint`, `TimberPaint`, `GrownPaint`, `RockPaint` draw them; the doc's "Painted"),
  `PaintedMeans` (each painting's colour on the whole, written down: averaging one held a frame for up to half a second; its test prints the line to put in when a painting changes),
  `KitGrain` (a plain look's stuff laid with its painting after thinning, for no triangle; `GrainPaint` the stuffs),
  `KitNoise` (its hash and smooth noise; the test grounds' `TestGround.Hash` and `Noise` ask it). The built parts (R41,
  moved down from the boats so the land draws its own things): `BuiltParts` (a part's kind, look, shape, place, size and
  turn, a shape's triangle cost, a rope's turns round a log or a beam), `PartsMesh` (built parts as triangles a look at a
  time; was the boats' `ShipMesh`, which now hands it the ship's strake keys and waterline), `WreckParts` (the castaway's
  wreck: a hewn log, a broken plank, a cross lashing, a spar with its sail rolled) and `CarriedParts` (a flax bundle, a
  lump of resin, a rolled sail, a strip of sailcloth). `Boat.KitDrawn` (`Drawn/`, Unity's half): `KitDrawn` (a `KitMesh`
  as GameObjects: skins, the paletted far mesh, the materials by look through `MaterialFaces`), `KitLevels` (the levels by
  distance, as the view's field of view moves them), `PartsDrawn` (built parts as a mesh a look under a transform, in
  the look's material from `MaterialFaces`).
  A recipe may give its own plain shapes (`Plain`, `Fine` to `FineTo`): `../../../../docs/building-kit.md`, "A northern timber
  town's kinds".
- **In the rain** (#1110, off): `RainyTowns` (the switch), `KitWetLooks` (each look's stuff; a city's own look says it with `Wets`), `WetGround` (puddles and runnels from the heights).
- **Is not:** a city's recipes (`../IslandMaker/City/`, `KitBuildings` and each city's kit), the settlements' plans
  (`../IslandMaker/City/Grounds/`, `Villages/`), where a look comes from in its biome (`CityLookSources`, the island
  maker's), the ship's berth (`ShipBerth`), the land's older kit (`../Land/BuildingKit`).
- **Faces:** `KitRecipe` handed in; `KitMesh` and its skins handed out; `KitDrawn.Draw`, `Skin`, `Paletted` and
  `KitLevels.Set` for Unity. **May reference:** `Boat.World`, `Boat.Leaves`, `Boat.Materials` (the paints and swatches),
  `Boat.CityKindFaces` (`BuildingRole`); the drawer also `Boat.Kit`. Referenced by `Boat.IslandMaker`, the city's
  assemblies (`Boat.CityLook`, `Boat.CityScene`, `Boat.City`), `Boat.Land` and `Boat.Boats` (R41), `Boat.Measure`, `Boat.NetRuns`.
- **Shaders:** none of its own; `Kit.shader` is the material library's (`../Materials/Shaders/`). **Tests:**
  `core/Tests.Kit/KitShapesTests.cs` (the shapes, a part's cost, plain and bone forms, a shingle roof's facets) and
  `KitLookFormsTests.cs` (each look's bone form and tints, C173), `WreckPartsTests.cs` and `CarriedPartsTests.cs` (R41, from the boats') and `KitRulesTests.cs` (the plain rules: the hash and noise, the variants, a
  part settled, a piece placed, a recipe restyled, a look's indoor, sheltered and worn shades, the shared looks, a thatch's courses), `BuiltPartsDrawnTests.cs` (every built shape drawn whole, facing out, at its size), `DoorLeafTests.cs` and
  `WalledRoomTests.cs` (a door on its hinge, a room's walls and doorways, on plain made-up plots): `dotnet test core/Tests.Kit`; every city's recipes drawn by it in `core/Tests.Islandmaker/KitMeshTests.cs` and
  `CityBuildingsTests.cs`. **Scene:** `Scenes/Modules/KitWorkbench.unity` (the material library, the building kit, the
  workbench's lit pad, figure and camera, `Editor/WorkbenchPart`); the city's own workbench lays the same part.
- **Prove a change:** `dotnet test core/Tests.Kit` and `core/Tests.Islandmaker`, `node tools/check/picked.mjs <base>
  --run`, the lint, `node tools/make/compile.mjs`; the test grounds' village views (`tools/measure/city/ground.mjs`
  with each `ground-views-<biome>-village.txt`) and the golden views, before and after, compared (C164 held all 141 to
  the bit).
- **Gotchas:** the built parts' drawing must stay the boats' to the bit: `ShipMesh.Build` hands `PartsMesh.Build` the ship's
  strake, wale, ceiling and castle keys and her waterline, while the kit's own `Build` keys only boards and the rest and
  leaves nothing wet, which is the same for every part the wreck and the carried things have (R41 hashed every mesh before
  and after). The kit draws a look by its id; a new look goes into `CityLooks` with its paint and layer. Nothing here
  may name a city, an island or a settlement (the lint's module map and its city-id rule).
- **Before drawing a barrel, a basket or a net:** `SmallThings` has it; hand it the town's stuff.
- **From afar (#1766, #477):** `AfarShape`, `KitAfar`, `AfarFitted`, `AfarSketch`, `CityAfar`: the doc's "Houses from afar". `KitDoorDark` is a doorway's dark, for the near city and the far.
- **Doc:** `../../../../docs/building-kit.md`, "The great cities' buildings and furniture as recipes".
- **Living leaves (#1122):** `KitLeaves` says which looks are leaves or petals and how much light they let through; `KitDrawn.Material` puts it in the material's `_ClearCoatMask`, which our kit never uses for a clear coat,
  so the kit's materials keep one layout and stay batched.
- **Grain (#1709):** a look with no painting takes its substance's small drawing from `KitGrain` (`KitDrawn.Skin` lays it, by the metre); a new look needs a line there only if it glows, or its paint's grain is wrong for it.
  `Grown.Leaf` keeps a sheet's two faces 4 mm apart: two faces in one place show by chance.
- **A skin with no places (#480):** `KitEven` says which, `Drawn/EvenDrawn` draws it in its look's own colour with no picture: a great city's walls. Drawn with a picture and no places, a look shows the picture's first dot.
- **A town's walls (#1785):** `TownWallPaint` draws knapped flint, dressed blocks, boulders, combed straw, a ridge and leaded panes; `GrainWay.Fitted` fits whole blocks to a face, `runsOn` keeps a wall's stones running over its pieces.
- **A mesh stays when its object goes:** `Destroy` takes the object and leaves the mesh in memory. `PartsDrawn` hangs `OwnMeshes` on what it draws, so it goes with the thing whoever takes it away;
  a thing drawn by other means wears its own (`OwnMeshes.Wear`), and things alike may share one set, which goes with the last. `Keep` is for a root with nothing under it but meshes made for it: never where Unity's own cube or ball hangs.
- **What glows by itself** (a coal, a lamp's glass) is given its glow by `Drawn/KitGlows.Give`, never by `_EmissionColor`: that word is off in every material of the kit and in no build. Its halo: `Land/SmallGlow` near by, `RaftLamp.Afar` for one seen over the sea.
- **A thing that changes in play never holds a picture (638):** hand its making to `KitComing` (plain; `Drawn/KitComes` in Unity): a worker makes the recipe, the corners, the grain and what is drawn together, one mesh a picture is raised out of sight, and the old stands till the new is whole. Things that share one `Pictures` take turns. `core/Tests.Integration.Islands/TradeReadyTests`.
- **The coals of a fire (#647)** are the look `CityLooks.Ember` and nothing else, never a board's red: they glow by their colour's alpha (`KitEmbers.In`), in a material told so (`KitGlows.Own`, `KitGlows.Embers`), for no draw more. Whoever
  makes a palette or a material out of looks puts both in; `EmbersGlowTests` finds who does not. How far a fire has burnt down is told to `Light/EmberBook` by whoever knows; `Land/EmbersShown` hands it to the shader by `EmberLight`.
