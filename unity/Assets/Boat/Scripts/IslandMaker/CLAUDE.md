# The island maker: islands from recipes and biomes (D26)

Plain C# built in the core (`core/World/World.csproj` takes every file here), tested in
`core/Tests/IslandMakerTests.cs`, drawn by `core/Islands`. It uses only the `world` module (`Seeded`, `World`);
the game uses it only behind the switch (I07, below); otherwise the islands in play are `IslandPlan`'s four kinds.

## Its face

- **`Biome`** and **`Biomes.All`**: 20 biomes. A new biome is a new entry: warmth, wetness, strangeness (0 to 1),
  the reef's and cliffs' shares, peak and radius ranges, the landforms it takes, a `GroundLook` (name and colour)
  for beach, low, mid, high, cliff and lake (only beach and low are needed), and lists of growth, roams, hunts, fish,
  goods, wrecks and signs, and its oddity in a line. `Biome.Fit(warm, wet, strange)` is how well it suits a place.
- **`IslandRecipe`**: `Roll(seed, i, j)` for a square (warm round home: `HomeWarmth`; to 0 at `World.North`, to 1 at
  `World.South`; wetness from a 30 km pattern; strangeness from `HomeCalm`, growing to about 0.8 at `StrangeFarKm`
  from home), `Of(biome, seed)` for one of a biome; `Key(i, j)` a square as one int (`Seeded.Unit(seed, i, j, k)`
  gives (i, j) and (-i, -j) the same number; don't use it for squares). `Reach` is how far its ground goes.
- **`IslandShape`**: `Height(p)` (metres; below 0 under the sea), `GroundAt(p)` (`IslandGround`), `BeachAt`,
  `CliffAt`, `ReefAt`, `beachBearings`, all round the island's middle at (0, 0). `Edge(a, b, x)` is a smooth step
  between edges: Unity's `Mathf.SmoothStep(from, to, t)` is not one (it interpolates from and to by t).
- **`IslandDraft`**: a grid of heights and grounds; land area, highest, land at the edge.
- **`IslandCheck`**: `Landings(shape)` (a ray every 3 degrees from the open sea: nothing shoaler than `Draft` until
  the last `LastStretch` metres, the ground `InlandLook` in under `HighestBeach`, beach at the shore), `Faults`,
  `Fit`.
- **`IslandMaker`**: `For(seed, i, j)`, `Fitted(recipe)` (shape, check, next seed up to `Tries`, then cliffs and reef
  taken away and four beaches), `Sheet(seed, n)` (one of each biome in turn).
- **Sites** (D28): `SiteTypes.All` (`SiteType`: tier, kind, the ground it needs as `SiteNeed`, footprint radius,
  rooms and levels with the word for them, parts always and maybe, biomes, strangeness range, smallest island size,
  weight, `lure`: whether it can be an island's reason to go); `SiteTypes.Points(tier)` (1, 4, 12).
  `SitePlanner.Plan(shape)` gives `IslandSites`: size, profile, the sites (`IslandSite`: type, where, rooms, levels,
  parts) and the draw. `SiteRules`: the size bands, majors and minors allowed by size and profile, and
  `Faults(sites)`. A new site is an entry in `SiteTypes.All`; a biome-only one names its biome ids.

- **The world's great sites** (D29): `WorldSites.Make(seed, holdsIsland)` (the caller says which squares hold an
  island; the maker doesn't know the islands' plan) gives `grants` (`SiteGrant`: `City`, `Great`, `None`; `Own` is an
  island deciding alone, for sheets), the five `cities`, the `lanes` (`SeaLane`) and `TraderAt(lane, n, time)`.
  `IslandMaker.Settle(shape, grant)` plans the sites and shapes the ground for them (`Shape`). The nearest city to home
  lies within `HomeCityWithinKm` (24, the canoe's reach) of it (K29): when none does, the one nearest home moves to the
  island within reach nearest where it stood, one `HomeCityBeyondKm` (12) or more from home first; `Make(seed, placed,
  float.PositiveInfinity)` is the world before (`WorldSitesTests.TheNearestCityLiesWithinTheCanoesReachOfHome`).
- **`Earthwork`** (`Level` with terraces, `Crag`, `Harbour`): `IslandShape.works`, applied in `Height` after
  `Natural` (the island's own ground). A site kind's `work` (`SiteWork`) says which it makes.
- **`CaveMouth.Cut(height, origin, step, at, into, width, depth)`**: on the ground mesh's own grid (its origin and
  step), the `cut` cells, the `collarCorners` loop and the `collar` and `throat` rings. The ground mesh leaves out
  the cut cells; the cave mesh joins `collar[k]` to `throat[k]`. A site's planned mouths are `IslandSite.mouths`
  (`MouthPlace`); the cut is made at raising, on the grid the ground is drawn on.

- **Ways and farmland** (D30): `WayFinder.Find(height, from, to, kind)` gives a `Way` (`WayKind`: `MainStreet`,
  `Street`, `Ramp`, `Path`; its graded `points`, `steps`, `Apply`, `On`); `IslandShape.ways` are applied after the
  earthworks. `FieldPatch` (`Holds`, `Plot`: crop and hedge); `IslandShape.fields`, `FieldAt`. `IslandMaker.Shape`
  lays earthworks, then farmland (`Farmland`: a farmed biome is one with its own `fields` crops), then the way
  network (`Ways`), dropping harbours or ways that would take the island's last landing.
- **Sizes:** `IslandScale` and `IslandRecipe.Radii(scale)`; `IslandRecipe.Of(biome, seed, scale)` makes one of a
  size; `EstimatedLand` is what the world pass and the site rules size an island by.

- **The biome draw** (D31): `BiomeChoice.Draw(seed, warm, wet, strange, roll)`; `Balance(seed)` is computed once a
  world from every square's `IslandRecipe.ClimateOf`, so each biome holds about its `Biome.share`.

- **Where islands go** (D33): `IslandLayout.All(seed, avoid)` gives `PlacedIsland`s (key, square, index in the
  square, centre, `Seascape`, recipe); `SeaOf(seed, i, j)`; `IslandRecipe.Roll(seed, i, j, k, scale, biomeRoll)`
  for the k-th island of a square. `WorldSites.Make(seed, placed)` grants great sites by distance.

- **The ship** (D34): `ShipAccess.All(shape)` and `Best(shape)` (`Anchorage`: where she lies, the landing, the
  depth, the row, `close` for a deep landing, `quay` for a city's); `Deep` (4.5 m), `Swing` (58 m). A city's
  harbour and its channel are `IslandMaker.Port`'s.

- **Into the game** (K02): `MadeIslands.Use()` installs the made islands as `IslandPlan.Source`
  (`Scripts/Sea/IslandSource.cs`, the landplan module's two hooks: `IIslandSource` for a square's islands and
  `IMadeGround` for an island's ground); `IslandPlan.Near` then finds made islands (and home, the wreck and the
  forest island, the plan's own), each an `IslandPlan` whose `made` is a `MadeGround` over its `IslandShape`, so
  every system that asks the plan (raising, reef, fish, birds, sky, swell, the far view) gets the made island.
  A `MadeGround` is worked out once on the ground mesh's own grid (`IslandPlan.GridPoints`), in tiles of 32 x 32
  points as they are first asked for, and read between them by the mesh's own triangles; `Exactly` reads the shape.
  `SitesOf(seed, key)` is its sites. **Its look (K16):** `IMadeGround.Look(MadeLook)` is the biome's colour of each
  of its grounds (beach, low, mid, high, cliff, road, lake, river, field), `LookAt(local)` the biome's colour of the
  ground at a point (`IslandShape.GroundAt`, exact and slow: a worker's), `Peak` its recipe's peak; the landplan's
  enum `MadeLook` stands for the maker's `IslandGround` (`MadeLookTests`). `GroundAt(local)` is the ground at the nearest point of
  the mesh's grid, kept in the tiles beside the heights (`IslandShape.LandAt` with the tile's own heights for the
  slope: the maker's own `GroundAt` at every grid point, `TheGroundOnTheMeshsGridIsTheMakersGround`), `MadeLook.Sea`
  under the sea; `MadeLooks.Drawn` and `Far` are what the raising and the far view draw (below, I08). `MadeIslands.Stop()` gives the plan's own squares back.
- **Its look in play (I08):** a generated island's ground mesh carries its biome's look at each point (`GroundStep`:
  the mesh's second coordinates, linear colour, a = on land; a river or lake point has the vertex colour's a at 0) and
  `GroundLookStep` sets `_MadeLook` on its ground's two renderers and the biome's palette (`GroundPalette.Of`, for the
  grass) on the island; `Boat/Land` draws the look over its own sand and turf, keeping its grain, wet sand, worn ways and
  coral, and draws rivers and lakes as still water (flat, glossy). The far shape takes the same looks
  (`IslandFar`, `MadeLooks.Far`: 0.9 of the chart's colour in linear light, mottled; before I16 the chart's sRGB colour was
  taken as linear and the far shape stood a third brighter than the raised ground where one hands over to the other, 2 km
  from the island's middle: `views/views.mjs tools/views/far/made-island-handover.txt <folder> --game -made-islands`, then
  `python tools/views/handover.py <folder>` sets the land's colour either side against each other). Pictures: `views.mjs tools/views/far/made-island-looks.txt
  <folder> --game -made-islands`; https://github.com/anweather/boatgame/tree/56cbb66d/docs/backlog/pictures/I08/.
- **In play, behind a switch** (I07): `MadeIslandsSwitch.On(args, kept)` (plain, `MadeIslandsSwitchTests`): on with
  `-made-islands` on the command line, or with the menu's Debug page's Advanced row "Generated islands" (`Settings.MadeIslandsKept`,
  from the next start); a run a tool drives (`-tour`, `-bench`, `-views`) ignores the kept choice. `InPlay/MadeIslandsInPlay`
  installs it before the scene loads (`ISLANDS made by the island maker` in the log); off, nothing changes. Both players
  must start with the same switch: the host does not send it. Arrivals: `bench.mjs ... -made-islands -bench-arrive
  "<name>@<x>,<z>;..."` (from 5.2 km to 1.4 km off the island's reach); pictures: `views.mjs tools/views/far/made-island-views.txt
  <folder> --game -made-islands`.

- **Made off the main thread in play** (I12): `MadeIslands.Use(true)` (what `MadeIslandsInPlay` installs) never makes an
  island on the asker's thread: an island asked for and not yet made is given at once as its recipe's **outline**
  (`MadeIslands.Outline`: an `IslandPlan` with the recipe's radius, stretch, peak and reef and `outline` set, its ground
  the plan's own sums, on `OutlineHills` hills along its turn so it stands about as high as the made island will: before I15
  it had none and stood 2.5 m high, under the horizon from 5 km; `MadeIslandsOutlineSeenTests`; since I16 its peak is
  `OutlinePeak`, the highest of its recipe's own shape on a 32 x 32 grid, about 1 ms, so it stands no more than a tenth over
  its made island and never shrinks as it comes in; under `OutlineLowest` (5 m) it is a dune, and it draws no palm crowns), and queued; `Workers` (1) makes the queued islands whose reach is within `MakeWithin` (9 km)
  of `IslandPlan.Focus` (the eye, set by `Islands` each frame), nearest first, each with its ground's tiles worked
  out before it is handed over (`MadeGround.Warm`), and say so by `IslandPlan.Changes`. Who asks and what each needs:
  the far view (`Reach.Wanted`) the outline and height, until made (`FarShapes` remakes a shape when its island is
  made and swaps it in when ready); the clouds over land, whirlpools, the swell's bend and the birds the place and
  outline; the raising (`Islands`) only made islands: an outline within reach is not raised and `Islands.Ready` is
  false until it is made. A made or outline island's far shape is laid on at most `IslandFar.MadeMostPoints` (160)
  points a side. `MadeIslands.Use()` (no argument, the core's tests and tools) makes on the asker's thread as before.
  `MadeIslandsBackgroundTests` (long). A made island whose reach is over `LetGoPast` (15 km) from the focus is let go
  again at the worker's next turn (`LetGoFarFrom`; `Held`, `LetGo`), and given as its outline and made again if asked
  for (I13, `MadeIslandsLetGoTests`); `IslandPlan.Making` counts the islands being made or raised on a worker.

- **Steps of detail (I14):** a generated island in play comes in three steps, each made on the one worker, nearest first,
  and each drawn by the far view (`FarShapes` remakes its shape when the plan's `Detail` rises, and keeps its shape but
  takes the lighter plan when it falls, so the made ground is let go): the **stand-in** (`outline`, `Detail` 0, the
  recipe alone, at once, at any distance); the **coarse** island (`coarse`, `Detail` 1, `MadeIslands.CoarseOf`: the
  maker's own shape, `Fitted`, without its sites, on `CoarsePoints` (160) points a side, worked at once: about 0.1 to
  0.16 s and 3 MB for the city on the PC's core build), within `MakeWithin` (12 km) off its reach; the **whole**
  island (`Detail` 2: shaped again, its sites and earthworks settled, its ground's tiles on the mesh's grid: about 5 s
  and 37 MB for the city), within `WholeWithin` (5 km), which the raising alone waits for (`Islands` raises no
  outline or coarse plan) and which is let back down to its coarse step past `WholeLetGoPast` (8 km), and all of it past
  `LetGoPast` (15 km). Each step's cost: `MadeIslandStepsCostTests` (the Editor's file, built by the core; long). The
  coarse shape is the whole one's but for the sites' earthworks: its far shape stands within a fifth of the whole's height.
- **What a long sail holds (I16):** `MadeIslands.Holding()` says what the maker holds (whole, coarse, stand-ins, ground tiles
  and their MB, waiting) and `Busy(focus)` how much is left to make near the eye; the bench's sails print them with the far
  view's and the birds' at each end, and `-bench-weigh` lets each holder go in turn at the end of the last sail and weighs
  the managed heap after each. Measured (I16, the gorge's sail): the raised islands held most of it (89 MB in five), as
  managed copies of their meshes; a raised island now keeps only its grid's heights and colours once its meshes are made
  (the grass is laid from the heights, `GrassPlan.Near`), and the surf's field only in its native array and textures.
  `MadeIslandsMemoryTests` (long, the core) sails the maker alone past the gorge island and weighs it at each end.

- **Rivers and gorges** (D35): `Gorge.River(shape, gorge)` gives a `GorgePlan` (the river's points with ground,
  bed, half width and wall; the falls and the bridge; the rim walk's start and the lookout); `RiverWork` carves it
  (`IslandShape.rivers`; `IslandGround.River` where the water is); `Gorge.Sees`, `Eye`, `Lip`, `Pool` for the
  views. `WayFinder.Span` is a rope bridge (`WayKind.Bridge`, never touching the ground), `WayFinder.Along` a way
  along a given line (the rim walk).

- **Views** (D36): `SightTypes.All` (`SightType`: where it stands as `SightPlace`, its size, how far it is seen, its
  `tell`, when it `shows`, the `VantageKind`s it is seen from, its biomes; `flat` ones seen only from above); a biome's
  `canopy` hides what lies beyond the forest. `Views.Plan(shape, sites, lay)` (run by `IslandMaker.Shape` after the
  ways) gives `IslandViews` (`plan.views`): each `Sight` with its `Vantage`, its `ApproachKind` (`Trail` to its vantage,
  `Track` to the sight, `Wild`), whether a way `reached` it, how it is `found`, and its `reveal`; `Faults(shape)`.
  `Views.AcrossTheSea` and `SeenMetres` for what a summit sees on other islands.

- **Life** (D37): `Natures.Of(biomeId)` is a biome's `Nature`: its `Plant`s (a `PlantLayer`, a `PlantHabit`, heights, the
  grounds they grow on, the plants they grow `with`, what they give), its `Stone` (`StoneKind`, `StoneShape`,
  `StonePlace`, colour, sharp) and its `Animal`s (a `LifeRole`, a `BodySize`, when `ActiveAt`, ways, what it `eats`, its `tell`,
  `strangeFrom` for myths). `IslandNature.For(recipe, size)` is an island's own share: by its size (`Nature.RoomFor`)
  and seed, hunters only with their prey. A new plant, stone or animal is an entry in `Natures.cs`.

- **What grows and what is laid (I09):** `IslandGrowth.For(shape, sites, worldSeed, weatherFrom, ground)` (`Growth.cs`; the
  game is to pass `GroundLayers.WeatherFrom(worldSeed)` and the plan's own `MadeGround`, so it reads the drawn ground; without
  one it makes its own) plans an island's plants in 64 m tiles (`Tile(i, j)`, `Near(local, within)`, `Every()`; each tile
  from the seed and its place alone, so any order lays the same tile; thread-safe, a worker's). `Growths.For(biome)` gives
  each of the biome's `growth` names a `GrowthRole` (canopy, lone tree, undergrowth, ground plant, shore plant, hedge,
  grass) and the `ForestTrees.Kind` it is drawn as (a palm when `palm`; `placeholder` where the kind only stands in);
  a name not in `Growths` fails `EveryBiomesGrowthIsDrawnAsAKindTheGameDraws`. A tile holds `trees` (`ForestTrees.Tree`,
  the island's frame as the forest island's, with `treeGrowth`), `palms` (`GrownPalm`: foot, height, lean in metres and
  which way, how coastal), `grass` (16 x 16 cells of 4 m, 0 to 255) and `ways` (`WayPiece`: the stretch of each of
  `shape.ways` in the tile). The forest stands on low and mid ground no steeper than `Views.SteepestWood` (the views'
  canopy), its cell from the canopy (0.3 of it, 3.5 to 8 m), its height the biome's `canopy` times 0.8 to 1.15, lower
  to the weather (`weatherFrom`, within 160 m of the shore), high up (from 0.6 of the peak), on steep ground and within
  40 m of the sea (palms not); a biome with no canopy has lone trees on a 16 m grid. Nothing stands on cliffs, beaches
  (but shore plants), ways (`WayClear` past their half width), rivers, lakes, fields (but hedges, on `FieldPatch.Plot`'s
  hedge lines), within 0.9 of a site's radius, `LandingClear` of the trail's landing, `TrailClear` of the trail or
  `ViewClearing` of its view. **The trail** (`trail`, `GrowthTrail`): from every landing (`Landings()`: the anchorage's
  first, then `IslandCheck.Landings`, each walked inland to 1.2 m up) over the drawn ground's own grid, each step no
  steeper than `HillPath.Walkable` (0.6), off rivers and lakes and over `WayFinder.Lowest`, cheaper on the ways; the view
  is the highest place so reached with open sea in sight over the bare ground on at least `LeastSeaBearings` of 72
  bearings; the line is pulled straight where the ground allows (`Straightened`) and walked at 0.5 m (`steepest` on the
  drawn ground, `steepestExact` on the maker's own). Where the forest would hide the sea from it, a lane is cut toward
  the sea (`Lane`: no canopy tree whose top stands over the line from the eye to the sea, 12 to 30 degrees either side).
  `IslandGrowthTests` (the Editor's file, built by the core): the six islands' table, the forest's heights, nothing on
  the wrong ground, the trail, any order the same, one island drawn in characters.

- **The great cities' buildings** (C31): `City/` holds each city's building types and furniture as building kit
  recipes, their looks from the biomes' entries, and a whole city's cost; `unity/docs/building-kit.md` has the detail,
  `CityBuildingsTests` the rules, `buildings <city|all> [folder]` the sheets.
- **Each city's furniture is its own (C33, the owner: "not just reskin the same shape of furniture for each city").**
  A piece's shape comes from how its people live, not only its look; `KitLikeness` measures two recipes' likeness with
  the looks taken away and no two cities' pieces of a kind reach `KitLikeness.Bound`; each city has three or more pieces
  of a kind no other city has, each saying where it stands and what a visitor's hands do at it (`KitType.stands`,
  `use`); `KitFurnitureFade` says what a city's region's towns take. `furniture` (core/Islands) prints the audit;
  `buildings all` also draws `furniture-by-kind.svg`, every city's pieces of a kind in grey. How each people lives,
  which its furniture follows:
  - **The chalk city:** sheep and apple farmers of cold, wet downs who live indoors round one hearth through long damp
    winters, so their furniture is joined oak, heavy and high-backed against the draught, raised off the damp floor;
    they sleep shut in box beds in the wall and press wool and cider (own: the cider screw, the wool press, the hurdle
    fold; the loom, the cheese shelves and the mounting block too).
  - **The terraced cone:** a people of hot terraces on a live cone, where the ground is warm and ash falls but the
    plume shows it first; they sit on steps cut in the terrace, sleep on warm rock over a flue, eat standing at
    counters, sink their stores in cool lava, light by sulphur torches and cook in the cone's steam (own: the ash rake,
    the plume vane, the steam cooker; the forge's anvil and quench tub, the ohia trough).
  - **The white grid:** people of the salt pans' glare, where wood is dear and shade is everything; they live on the
    floor of shaded courts on mats and cushions round tray tables, sleep on string cots on the roofs in the night's
    cool, keep food in salt, light through gypsum and tell the hours by the brine (own: the brine clock, the salt-cone
    rack, the brine trough).
  - **The bone city:** whalers in a treeless place who build with the whale itself: every frame a rib, every footing a
    vertebra, every screen baleen; they sit astride ribs and in vertebra chairs, sleep in rib cradles, burn oil and
    ambergris and keep their harpoons racked at the shore (own: the ambergris censer, the harpoon rack, the jaw gate).
  - **The city on the giant's back:** riders on a living back that breathes, turns once a day in the giant's hour and
    must never be cut; nothing is fixed: every frame stands on padded baskets and every joint is lashed, beds, seats,
    tables and lamps hang so the roll passes under them, and every loose thing is tied down before the hour a drum
    calls (own: the lashing frame, the turning drum, the girth post).
  - **The stilt city:** a people of the tide whose floor is a deck over water and whose street is a channel; they sit
    on root stools, sleep on mats under nets against the flies, hang their stores from the roof away from damp and
    crabs, keep the fire off the deck on a legged mud box, trade from canoes and go down to the water by stairs that
    read the tide (own: the tide stair, the crab pots under the house, the hive log).
  - **The town in the caps:** dwellers in a fungus wood where everything soft grows and the walls are flesh that
    burns; they sit and sleep on what they grow (puffballs, shelf fungus, a cap's hollow), keep fire in stone under a
    hood well away from the flesh, and light the dark by glow moss they must feed (own: the moss lamp, the spore
    sieve, the quern).
  - **The cliff city of the birds:** fowlers on a cliff of a million birds whose every floor has a drop below; their
    furniture is cut from the cliff, not stood on it: seats and beds are ledges and shelves, tables slabs out of the
    rock, stores dry-stone cleits the wind dries birds in; they lower baskets on ropes and keep ledges for the birds
    (own: the egg basket, the nest ledge, the windlass, the ledge rail).
  - **The city of lashed hulks:** salvors living in dead ships lashed together and always working, with the sea in
    the bilge every day; everything is what a ship had: they sleep in berths with lee boards, sit on coils and
    thwarts, eat at a capstan, keep sea chests that will not tip, swing lanterns from yards and pump (own: the bilge
    pump, the fender bitts, the net rack).

## Rules

- Plain arithmetic, any thread; the same recipe makes the same ground.
- **The game makes the core's islands (I11):** the Editor and the build (Mono) work a float sum at double precision,
  the core (.NET) at single; a float turned into an int (a recipe's seed, `(int)(U(3) * 1e9f)`) is cast to `float`
  first, so both round alike, or the game lays another island than the chart's at the same place (seed 1's green
  downs at square -2,3: 614 m against the chart's 1,672 m). `MadeIslandsAsChartedTests` (the Editor's) holds it.
- Every island it gives has a landing: a change that makes `EveryBiomesIslandsHaveALanding` fail is a broken maker.
- Every island keeps the site rules (`SiteTests.EveryIslandKeepsTheSiteRules`; the census prints how many break one,
  and must print 0).
- No great sites in neighbouring squares, five cities, every lane joined, no gap round a cave mouth
  (`WorldSitesTests`).
- A ramp up a steep hill winds and is mostly ramp, not steps; no way fills the sea or cuts past its cap; a
  settled island keeps its landing and the site rules (`WaysTests`).
- Every biome within half and twice its share; home's neighbours ordinary (`BiomeBalanceTests`).
- Seascapes hold their shares, no land touches, great sites keep 9 km apart (`IslandLayoutTests`); `horizon`
  for what a crew sees.
- Every great city has a quay, every island an anchorage (`ShipAccessTests`).
- From every gorge's bridge the lip and the pool are in sight, the lip about 20 m up and the river about twice as
  far down; rivers run downhill; the trail reaches the rim and the bridge (`GorgeTests`).
- An island's first sight has a way; every sight is in sight from its vantage and big enough in the eye; nothing is
  found by luck alone; at most one island in ten has no vantage showing something out of reach; the bridge looks down
  on a cave (`ViewsTests`).
- Every biome has ground cover (and a canopy and understory where it is wooded), partners that grow in it, stone on
  its beach and inland, birds and prey; every hunter has prey and a sign; myths only on strange islands; an islet has no
  large land animals; the same island has the same life (`NatureTests`).
- Every biome's growth is drawn as a kind the game draws; the forest stands about its canopy and lower to the weather;
  no plant on a cliff, way, river, lake or field but a hedge, none on a beach but a shore plant; every island's trail is
  walkable on the drawn ground and its view sees the sea; the same seed lays the same tiles in any order
  (`IslandGrowthTests`).
- No two cities' pieces of furniture of a kind as alike as `KitLikeness.Bound`; every city three pieces of its own;
  towns take furniture by the fading rule (`CityBuildingsTests`).
- Judge a change on the sheets: `dotnet run --project core/Islands -c Release -- sheet 1 biomes.png 20` and
  `... sheet 1 near.png 20 world`; `census 1` for the counts, `faults 1` for why recipes fail; `closeup 1 c.png` for streets, ramps, terraces and
  fields at 1 to 1.5 m a pixel; `lineup 1 l.png` for sizes at one scale; `biome 1 downs d.png` for ten of a biome.

## Not yet

Installing the source in play, as raising steps (I01): the ground step already reads the plan; new steps bring
the biome's grounds and colours, the sites, the ways, the fields and the anchorage; the cave mouth needs one hook
in the ground step to leave its cut cells out.

What grows, in play (I09's Unity half): a raising step that asks `IslandGrowth.For` on the island's worker (with the
plan's `MadeGround`) and hands each tile's `trees` to `ForestStand` (drawn by `ForestShapes.Of(kind)`, scaled by height
as the forest island's), its `palms` to `PalmsStep` (made `PalmGroves.Palm`s there: `Drawn` for the shape, size and turn,
`PalmPlan.CrownReach` for the crown, in place of `PalmGroves.Place` for a made island), its `grass` to `GrassPlan.Near`'s
clear and its `ways` to the hill path's worn look; the trunks to `SolidTrunks`. Not built.


The bridge into play: an `IslandPlan` whose height comes from an `IslandShape`, the land shader's colours from the
biome's grounds, plants from its growth list, the far shape (`IslandFar`) from the draft. Known faults: faint radial
creases at summits, coarse grids for big islands, landings counted generously on low islands.
