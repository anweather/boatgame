# The far view (`Boat.Far`)

The far field (R19): the world's shape and bend (`IWorldShape`), the far islands' shapes (`FarShapes`), how far is seen
(`Reach`), and the air written each frame (`IAirMaker`). It is not the near islands (the land) or the sky's clouds.

- **Faces:** `FarFaces`: the islands' seed and which islands are shown near (filled by the game, `Play/SeaFacesFilled.cs`), the
  water over the eye (handed in by the sea). The ice wall and the drifting ice, with what they need of the sea, are the
  ice's own module above the sea since R38 (`../Ice/`). `IslandsSeen` (R40): the islands as the far view, the sky and the sea
  read them, each an `IslandSeen` (its centre, size, kind, tall land, grown home, extent as `IslandBounds`, height and shape,
  trees and palms), filled by the game with its islands' plan (`Play/PlanFacesFilled.cs`); the far view, the sky and the sea
  name nothing of the islands' plan (`core/Tests.Integration.Free` builds them on the world and the air alone).
- **Faces' rules (R31):** **Lifecycle (R31):** each play session begins with the faces reset (`Reset`, `SubsystemRegistration`) and the game fills them once its assemblies load (`Fill`, `AfterAssembliesLoaded`), before any scene or `BeforeSceneLoad` code; the Editor fills them as it loads (`InitializeOnLoadMethod`); `Filled` says whether they are. A test that fills them with its own resets them after and fills the game's again (`SeaFacesFilled.Fill()`, `LandFacesFilled.Fill()`); `Play/Tests/FacesLifecycleTests` holds it. **Unfilled:** the islands (and `IslandsSeen`) throw, naming the filler (far shapes made for the wrong
  seed would be wrong, not empty); the water over the eye is null while no eye is under water, its real empty answer,
  set and cleared by the sea's `Underwater` and cleared by the reset.
- **An island's own shape from afar (#1672):** past 12 km the shape is the island's own (`IslandSeen.AsSeenFromAfar`,
  `FarDetail` 1), the stand-in until the worker has it. One shape taking another's place grows into it while it may be
  looked at (`FarGrown`: the old height, slope and colour ride the new mesh, `_StillWas` in `FarIsland.shader`), at once
  where nobody can see it. `FarSkyline` is an outline in pixels and how far one has moved from another
  (`core/Tests.Integration.Islands/OwnShapeFromAfarTests`).
- **Its woods from the start (637):** an ordinary island's own shape from afar and its coarse one, made before anybody has settled it, stand in the crowns and
  the ground's colours the whole island's shape has (`IslandPlan.woodsAfar`, filled by `IslandPlantsHanded.FillFromAfar`; `WoodsFromAfarTests`); the trees that
  fields, houses and paths take out later are still in it. A wooded shape taking another wooded one's place keeps its crowns standing (`FarGrown.From`).
  **Its true shape first, its woods after:** `FarShapes.Begin` takes every island's own shape before any woods, nearest first (`Reach.TurnOf`). Past `Reach.TreesTo` (12 km off its
  edge, where a jungle tree of 18.8 m is two dots high at 60 degrees on 1440 lines and one and a half on 1080, `Reach.Dots`) an island has no trees, and its ground wears their colour
  (`PlantedCrowns.FromFarOff`, measured from the wooded shape as the sea sees it); they go again at `TreesSlack` of it. Home's woods and a town's houses are as they were.
  A far crown is as wide and as deep as its tree's leaves (`PlantedCrowns.Spread`, held to the plants by `IslandPlantShapesLeafedTests`), round but for pine, birch and alder.
  **A far tree is its near one (643):** its leaves in two or three heaps where the plant's own are (`LandPlan/PlantedHeaps.cs`, written by the ashore bench: `ashorelaid.dll far-heaps
  <file>`, held by `IslandPlantShapesLeafedTests`), light coming through them, its own bark; none where the broken rock has no ground for it, on a site or a way. An island about to be
  raised (within 5 km) has its broken cliffs' own heights and stone in its far shape (`Land/RockAfar`, asked once an island by `RockAsked`) and its great boulders (`LandPlan/BouldersAfar`). Prove it by `far-near.mjs --as-played`, `ashorelaid.dll far-woods` and `core/Tests.Integration.Islands/FarWoodsMatchTests`.
  **A lone rock is broad from afar (657):** where the broken rock falls steeply between two points of the far shape's lattice both move to its rim (`IRockAfar.Aside`), and once the island is finished `RockAfar`
  is told what it spares of its rock (`RockAsked.Tell`). A far crown's corners stand where they give the outline of its tree's drawn leaves (`far-heaps`). Across the hand-over the far ground goes first (the first 0.3 of the band),
  then each tree at its own moment (`FarWoods` `goesAt`, `lets.y`, `FarIsland.shader` `Left`). Prove it by `ashorelaid.dll far-rocks` and the eyes `mid<metres>~play`.
  Where the island itself comes inside its hand-over, its far shape goes out over it in 1.5 s (`FarGrown.Lingers`), at once where nobody looks.
- **The forest island is met as a wood (#1762):** its far shape is its bare ground in the ground's own colours (`GroundFar.Forest`) with every standing tree on it (`LandPlan/ForestHeaps`, the heaps written by `ashorelaid.dll far-heaps-forest <file>`), crowns shut from
  below. A far shape is hollow, so nobody flies into one: `Play/Flight.OverUnraised` carries a flier up the slope of an island not raised yet. Prove it by `ForestFarTests`, `FlightTests`, `ashorelaid.dll flies-past` (what is drawn of each island at full pace) and `flown-eyes`.
- **Sights (#1672, `-far-sights`, off):** the smoke of a village, a city or a smoking cone, where and as tall as the island
  maker's `LandSigns` says (handed over as `FarSmoke`), and the birds over a bird mountain: `FarSights`' specks (on
  `ForestFar.Shape.smoke` and `.birds`), drawn by `FarSightsDrawn` and `FarSpecks.shader`. `FarFaces.HourAt` (null:
  noon) tells day from night, `StormAt` what a storm hides. The far shaders are in a build only by the chain of `Fallback`s from the forest's trees.
- **May reference:** `Boat.World`, `Boat.Faces`, `Boat.Frame`, `Boat.Fire`, `Boat.Air`.
- **Shaders:** `Shaders/FarIsland.shader` (an island seen from afar), `Shaders/FarSpecks.shader`, `Shaders/FarCap.shader` and `Shaders/FarRain.shader`
  (the forest island's cap and rain, laid by the sky's `ForestBeacon`). **Tests:** `core/Tests.Far/` (`HorizonDipTests`, `GrownHomeReachTests`, and
  `ForestFarTests`, `IslandFarTests`, `ReachTests`, `WorldShapeTests`, the Editor's too until #1548); none in Unity.
- **Prove a change:** `picked.mjs --run`, the lint (the world's bend written once), the golden views and the horizon set's
  guards; the far films (`tools/views/far/`) for anything that moves.
- **Gotchas:** what every look asks of every island must be cheap: an island moved to stand near the eye is a new plan with nothing
  kept, so home's whole village was laid at each look only to say how high its smoke stands (3.9 s; `SmokeTop`, #1818); the horizon's dip and the world's drop are `Air.hlsl`'s alone, never copied into a shader (the lint); a far
  island's pixels over the horizon are `Reach.PixelsOver`'s; the far view may not name the sky or the sea, only its faces.
- **Doc:** `../../../../docs/sky-and-light.md`.
- **The rock without columns from afar** (656, `FarRockFiner`): cells of the far net with broken rock are parted `IRockAfar.Finer` times where the net is wide (`Land/RockAfar`, about 6 m), lit and coloured mass by mass (`SplitRock.MassOf`, `ColourAfar`: the numbers of `RockMasses.hlsl`). Its corners lie after the net's own and before the trees' (`Shape.finerCorners`): whoever counts from `n * n` adds them. Hold it with `far-near.mjs --as-played --no-columns`.
- **A far shape has coarser ones in the same mesh** (683, `FarCoarse`): a submesh each, shown where its cubes are no wider than a dot of the picture; whole while it hands over or grows. Count what the eight views are handed with `ashorelaid.dll eight far --sizes <switches>`.
- **A rock that weathers round from afar** (679, `FarRockEvened`, granite): its far walls take the mean facing and colour of the wall within `IRockAfar.Evened` metres, or each thin strip has a mass's own light and the stack looks fluted.
