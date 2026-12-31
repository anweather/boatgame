# City: a great city in play

The nine cities are planned in the core (`../IslandMaker/CLAUDE.md`: `CityLayouts.Lay` makes `IslandSites.city`, a
`CityPlan`; C35 to C37). This folder draws one in play. The `city` module uses `world landplan paths save sky air far sea look land
islandmaker boats talk goals boatplan citykindfaces citykind materials kit` (talk and goals for its people, C57); `menu` uses it (the Debug page's row); the player's code never names it (the curator's ruling): the city stands the player through `Crews.Here`, the face the player fills for everybody, and its walker (`CityWalk`) is in the `measure` module (`tools/work/modules.txt`).

## Its own scene first (C38; the user, 2026-11-26: "Let's get it in a dedicated scene first")

- **The scene:** `Scenes/Modules/City.unity` (`ModuleScenes`' "City", laid by `Boat > Build Sailing Test` beside the
  sailing test and in the build's scene list): the game's own sky, sea, under the sea, clouds, islands, building kit
  (`Land/Editor/BuildingKitPart`, split from the village's part), boats, boat physics, camera, player, helm, sound, robot figure
  and net, and the city's part (`Editor/CityPart`, `Wanted` false, so never in the sailing test). No village, no start
  and no sand; the own rafts' part brings the ship.
- **Into it:** a build or the Editor started with `-city` goes there once the first scene loads (`CityStart`); the Debug
  page's "The city of bone, in its own scene" goes there alone and "Back to the world" comes back (a new start).
- **`CityScene`:** on waking it has the island maker hand the islands' plan only the city's island (`MadeIslands.Only`,
  `IslandPlan.SourceAlone`: no home, wreck or forest island either) on its seed: the city of bone on seed 13 (`Seed`,
  `Theme`; the core's `CityPlanTests` use it), Mawas. The island maker makes only what lies near the view, so the raft
  and the player are put `OffshoreOff` (150 m) past the island's reach first; once its plan is made the raft is laid
  alongside the quay's end and the player stood at the quay's middle facing the city (through `Crews.Here`), so
  the island is raised round them; then the city is laid (its sums on a worker and its meshes made a few a frame, C78,
  C79: "In the sailing world", "Laid with no long frame"), and the player stood on the quay again.
- **The ground (`CityPaving`, plain; `CityGround` draws it):** every street a ribbon a few centimetres over the
  island's own ground, as wide as its way, sampled every 2 m, paved (the kit's stone) for main streets and streets,
  trodden earth for lanes, all of it drawn: since C41 the plan raises every street by the water to its line on fills
  (`CityPlan.waterfront`), and `wet` counts the metres whose middle's ground is still under that line (a check); squares a grid over their area; the quay a plank deck from 4 m inland of its landing out
  to its end (`CityPaving.QuayLine`) at the plan's freeboard (1.5 m over the sea), 8 m wide, solid (a box collider), on
  piles to the bed. The streets have no collider of their own: the island's ground is under them. The plan's waterfront
  (C41): a stone wall along each quay stretch's sea edge with bollards at its moorings, a boardwalk a plank deck on
  posts (the giant's and the stilt city's), each solid; buildings stand on their raised floors with a step up to a
  door; `CityBare` keeps the plants 5 m off each embankment's line, where its banks reach. Since C43 the island's ground as drawn carries every banked fill at
  its top (`IslandMaker/Banks.Drawn`, on the ground mesh's grid) and a walled quay stretch is built solid in stone across
  its width from under the ground to its top (`CityGround.Waterfront`, "Quay fill"; `Banks.Masonry`, which
  `CityScene.GroundLocal` reads as ground), so the streets' paving lies on ground at the plan's height.
- **Level across, its edges carried down (C85):** a street the plan set into the ground (`CityStreet.level`,
  `IslandMaker/StreetBeds`) is laid at its line's height across its whole width, not on the ground at each strip's
  corners, so it never tilts side to side and the hill never pokes through it; each of its edges is carried down
  `SideUnder` (0.3 m) into the ground in its kerb's stuff (a lane's own trodden earth) (`CityPaving.Side`), the low wall
  where the ground's grid falls away from an upper terrace's edge. Compiled here against the core with a stand-in for
  `CityBlocks`; not yet seen in a build (`docs/design/studies/C85/`).
- **The small squares where streets meet (C84):** each of the plan's `CityArea`s of kind `joint` or `lane joint`
  (`CityJoins`, where streets meet and could not be laid to meet as one surface) is a disc of rings over the ground
  (`CityPaving.Joint`, `JointRing` 1.5 m apart, `JointSpokes` 32 round), paved or trodden (two lanes), `JointLift` 4 cm
  over the streets so their kerbs and worn strips stay under it; `CityBare` keeps the grass `Pad` round it. Not yet seen in
  a build (`docs/design/studies/C84/`). Since C97 a place where the main roads meet (`CityArea` of kind `place`, `CityPlaces`) is drawn the same way (`CityJoins.IsJoint` takes it), paved, with its furniture from the plan (a well-head and a trough, stalls, benches); not yet seen in a build (`docs/design/studies/C97/`).
- **The streets kept bare (`../IslandMaker/CityBare`):** the island maker gives a city island's plan a mask of its
  streets (1 m cells, each street's width and 1.5 m beside, `IslandPlan.bare`, in the island's frame) when it makes it,
  so the grass (`Look/GrassPlan.Clear`), the rocks (`IslandRocks`, a rock's middle and 2.5 m round) and the beach and
  inland plants keep off them from the first raising.

## Its buildings and signs (C39)

- **Every building a plain shape (`CityBlocks`, plain; `CityHouses` draws it):** each plot's building (`CityPlot.Building`,
  `BuildingWidth` by `BuildingDepth`, turned to its front) a block 3 m a floor high on the lowest ground under it, a
  pitched roof along its frontage (flat on the great building and the market's), a dark door on its front; a plot that
  holds water (a shipyard, a floating or wading building, or one whose ground is under the sea) a roof on posts and no
  walls. Walls and roofs in the city's own colours (its materials' entries as their looks colour them: the material library's swatch, `CityLook.Colour`, M04), three
  meshes for the whole city drawn from both sides, a box collider a walled block, turned as its walls are (P02: before,
  every block's but a square one's lay a quarter turn off its walls, so one walked 2 m into a house and the third-person
  camera stood in its walls; `CityBlocksTests`). The same three meshes are the city
  from any distance, so its skyline does not change as one sails in.
- **Street signs:** each of the plan's street-corner signs (both ends of every signed street) a post 0.6 m beside the
  street and 2 m in from its end, a board across the way lettered on both faces with the street's name (`TextMesh`, in
  the scene's own "City letters" material: URP's unlit, clipped by the font's alpha and its back culled, as the font's
  own material draws through the board). Since C86 the letters stand `CityHouses.LettersOff` (3 cm) off each face of the
  board (`BoardThick` 5 cm; 5 mm off before): a great city lies far from the world's middle (Mawas at 101 km), where a
  position is held to about 8 mm, and the board hid letters at some distances ("Pos Stree:" at 3 m).
  `node tools/measure/city/sign-distance.mjs <folder>` pictures one sign from 2 to 40 m.
- **No speckle on the near ground (F35):** the land's shader takes a steep face's normal from the change of the place
  from one pixel to the next; far from the world's middle that change is lost in the place's own precision, so close to
  the eye flat ground lit only by the sky one pixel in seventy (the user: "black-and-white speckling ... static ... only
  when I'm close"). It now reads it from the place less the eye's, worked out per corner (`Land.shader`'s `fromEye`):
  1.59% of a lane's pixels speckled at Mawas before, 0.01% after (`node tools/measure/city/still-flicker.mjs`). The
  same precision moves a body's corners about 8 mm there, which is likely the hands' flicker held out close to the eye.
- **A yard (C42):** the plan's slip (`plan.slip`, `CitySlip`; the core's `CityYard` cuts its ground, so the island's
  ground already runs down it) is drawn as an open shed on posts down its bed, each post on its own ground, its roof
  over the head by the ship's height, with the ship's cradle from `shipFrom` to `shipTo` at her keel's heights (keel
  blocks every 2 m, a shore either side every 4 m, the kit's log look; `CityBlocks.Slipway`). A floating yard is drawn
  as before. `CityBoats.LayInYard` lays a boat afloat off the slip's ways, her stern at its foot, heading out along
  the slip, when the plan says the slip holds her and the ground as drawn is 2.5 m or more under the sea under all of
  her (`YardDeepest`, `ShallowestUnder`), and says why not otherwise.
- **Squares and doors (C42):** only the market's square is paved (`CityPaving.Paved`: a `CityArea` of kind
  `CityYard.Square`; a pan or a cap is not a square), at its `top` where it has one; a door's quay (`CityEdge.door`) is
  paved as a street along its line, and its wall and bollards (a quay) or deck (a boardwalk) drawn as C41's.

## Seen (Mac, Editor; `tools/measure/city/city.mjs <folder> [--walk]`)

- Mawas (bone, seed 13): 224 streets, 13.6 km, no squares in its plan, 328 plots; laid over 21 frames (31 with its
  buildings). Before C41, 1.1 km of street lay under 0.6 m and was left out; since, none is left out, the main street
  runs on an embankment over the sea, 17 quay wall pieces (27 m) and 3 bollards stand at its quay, and 410 m of street
  still has its middle's ground under the line as drawn: the ground's grid (`MadeGround`) smooths the plan's narrow
  fills, by up to 0.57 m under Mora Lane (2,576 m of street laid 0.1 m or more over the ground as drawn).
- The pictures: from the sea 1 km and 300 m off the quay's end, from the quay, down the main street and the highest
  back lane, from 250 m above (`unity/Builds/pictures/C38/`).
- The walk (`CityWalk`, a measurer): from the quay along the core's route (`CityNetwork.Route`) to the place farthest from the
  market and on to the place farthest from that (`CityNetwork.Farthest`; 1,652 m apart by the streets, the core's
  `CityPlanTests.TheRouteBetweenTheCitysTwoFarthestPlacesIsItsWalk`).

- The boats at the quay (`city.mjs --boats`, `CityBoats.LayAtQuay`; the scene holds the own rafts' part for the ship):
  the raft, the canoe and the ship each laid alongside the quay's end and stepped ashore from (walked and jumped for the
  quay's deck) 5 of 5; the ship reaches 2.2 m under the sea in water 3.6 m deep at its shallowest along her.
- The slowest frames, named (not yet held; `CityHitches`, a build started with `-city -city-walk` walks the route by
  itself, `CityWalk.RouteOf`; Mac build at 2560x1440): arriving 821 ms at 0.6 s, the raft moved 100 km to the island
  (`Boat.LateUpdate` 418 ms, the sky's cells 201 ms); after arriving 946 ms at 309 s with our own parts at 27 ms (the
  hulls' step), the rest outside our code; on this Mac most frames are over 16.6 ms at 2560x1440 (its graphics card; the
  bar is the PC's, C40).

- C39: 328 buildings of the plan's 328 plots, 4 of them open over water; none on a street (0 m2, each street's own
  width, counted on a worker, `CityScene.OnStreets`); 122 signs of 122, read in pictures from 10 m ("Satal Street",
  "Modu Street", "Kehos Street", "Nemupas Street"); the walk still reaches the end (2,893 m, dry); bone's spine slip
  stands on dry beach and grass (its ground over the sea), so no ship lies in it (a question for the curator); the
  frames in a build (`-city -city-stand`, Mac, 2560x1440): on the main street the middle 39.1 ms (26 fps), from the
  sea 300 m off 44.9 ms (22 fps), against the Mac's kept lines `island` 18 to `aboard-fair` 24 and `fair-sea` 22;
  hitches of about 240 ms in the slowest 1% of both (C40's).

## The ground in the city's own looks (C45)

- **From the guide** (`docs/design/cities/bone/materials.md`, `architecture.md`): `CityGround.LooksOf(theme)` names each
  surface's city look; a theme with none keeps the kit's looks. The bone city: streets and lanes of beaten bone sand
  (`bone.bonesand`, "the paving and floors of beaten white sand"), a vertebra kerb strip (`KerbWide` 0.35 m) along
  each edge of a paved street, a lane's middle worn to grey shingle (`WornShare` 0.4 of its width), the market's square
  a shingle floor ("A shingle floor"), the quay a deck of rib slats on vertebra piers and its wall vertebra boulders
  (the guide says nothing of the quay: the fish landing's "a deck of rib slats ... on paired vertebra piers" taken for
  it). Drawn through `KitDrawn.Material`, so each averages its entry's colour.
- **Laid across, not only along:** a street is strips every `AcrossEvery` (1.5 m) across its width, each on the ground
  at both its edges; before, a 12 m main street was one span from edge to edge, and on a fill whose sides fall away
  its middle sagged under the fill's flat top, so the island's road look showed through it. Its texture is tiled by
  the world's metres (`CityPaving.Tiled`, 4 m), not stretched across the street. `city.mjs` prints the solid ground
  against the paving at every street point (0 of 4,769 over it).
- **The market's square and the open plots (C45, round 2):** their unpaved ground (`Surface.Bare`, C53's worn earth) is
  trodden shingle and bone grit with broken bone in it (`BoneCobbles.Bare`: 30% earth in its joints, a fifth of its
  pieces left), not the reddish-brown earth before (80% `Earth`): the whalefall has no soil (`materials.md`).
  `unity/Builds/pictures/C45/round1/` against `before/`.
- Pictures: `unity/Builds/pictures/C45/paving-before-after.png`. Left: a thin band at the seaward edge of the main
  street on its fill where the bank shows past the kerb.

## A level street's raised side is a low wall (C93, the user: "low bone walls")

- Where a street laid level (C85's beds, `CityStreet.level`) stands over the ground beside it, each side down to the
  ground is drawn in its own surface (`CityPaving.Surface.Wall`, the city's wall look, `KitGround.wall`), not as the
  kerb's or the street's face as before. In the bone city it is a dry-laid retaining wall of coursed vertebrae
  (`BoneCobbles.Wall`: the kit's own courses, 0.43 m high and 0.62 m long as the oil seller's and the bone store's,
  tight dark joints, now and then a vertebra end-on), painted from numbers like the setts (`BoneCobbles.Courses`), its
  courses level whatever the street's slope; the vertebra kerb along the street's edge is its coping. Variations
  pictured for the user (`unity/Builds/pictures/C93/C93-wall-variations.png`: the kit's courses, bigger drums,
  end-on, weathered); the kit's courses taken. Mawas: 8,042 m of street side standing 0.3 m or more over its ground
  (`CityPaving.walled`, printed by `city.mjs`), all drawn as the wall. `CityPavingTests`; pictures from 30 m up, the
  street and below its side (`city.mjs` views `raised-30m`, `raised-street`, `raised-below` on Kaliduth Street at
  its highest side, and `market-30m`): `unity/Builds/pictures/C93/C93-before-after.jpg`.

## Ground raised out of the sea looks like ground (C48)

- On an island a city has filled (`IslandShape.banks`), a point of the ground's grid under the sea but within
  `MadeGround.BankToe` (3 m) of it and beside a point over it takes the beach's look (`MadeGround.BesideLand`), not the
  sea's: the ground between them rises up to 2.8 m within a 4 m cell, and drawn half in the sea floor's colour, a fill's
  flank showed washed white beside the main street. Mawas: 183 places (2 m apart) drawn 0.2 m or more over the sea
  looked like the sea, 0 after (`FilledGroundLookTests`: 85 on the core's grid before). Every other island's coast is
  as it was. `unity/Builds/pictures/C48/C48-before-after.jpg`.

## Its hinterland's farmsteads (C96, the user: "Yes, city pieces")

- **Its land drawn round it:** the island maker lays the hinterland when it settles a great city's island
  (`IslandMaker.Settle`, `Hinterland.Lay`: `IslandShape.hinterland`), so the island cache keeps it and a lay pays nothing
  for it. D30's field patches are laid on its farmland only (`FieldPatch.only`), each plot its crop; its gardens are
  drawn as holdings of beds (beach rye and sea kale on the bone city's islands), its pasture the biome's grass or, where
  the biome's ground is not green (the whalefall), rye pasture (`Hinterland.Looks`, through `IMadeGround.Look(look,
  local)`); its woods grown with the biome's trees (its lone tree where it has no forest) and its farmland, gardens and
  pasture kept clear of trees, bushes and, in the tilled uses, grass (`IslandGrowth`). The wrack, the quarry and the
  gardens' beds as things wait on the user's look. Pictures: `city.mjs <folder> --only
  hinterland-300m,hinterland-300m-side,wall-looking-out,farm-1,farm-2,farm-3,woods`.
- **Laid with the city:** a bone city's sums (`CitySums`, given the island's `IslandShape`) take its kept hinterland
  (planning one only for a shape without it) after the fronts, and `CityFarmsteads.Lay` lays a farmstead at each of its farmstead places: its
  layout (`BoneFarmstead.Plan`, four) and hand from the seed of its place, its front toward its road's last bend, its
  loft rib house and kelp hut store laid as the city's plots are (`CityBlocks.Add`: entered, floored, carried down), its
  yard wall and its garden's beach rye and sea kale stood as the fronts are. The lay's log says `CITY farmsteads:` with
  each one's place, layout and hand. Its roads are not drawn yet (C96's next kinds).
- **Its fishing hamlets (the user: "Yes, with a dugout"):** `CityHamlets.Lay`, after the farmsteads, lays one at each of
  the hinterland's hamlet places: its layout (`BoneHamlet.Plan`, four) and hand from the seed of its place, its sea side
  to the lowest ground round it (`Seaward`), its water's edge where the ground meets the sea (`WaterAlong`), moved inland
  while its landing's end would stand deeper than `LandingWades` (else `CityBlocks` draws the landing as a roof on posts);
  its kelp huts and fish landing as the city's plots, its racks, drying line, harpoon rack, baleen chest and dugout canoe
  (`BoneHamlet.DugoutKind`) as its fronts. `CITY hamlets:` in the lay's log; views `hamlet-1` to `hamlet-3`,
  `hamlet-1-near`. Mawas: 3 of 3 (10 huts, 3 landings, 18 pieces).
- **Its villages (the user: "Yes, city pieces"):** `CityVillages.Lay`, after the hamlets, lays each village the island
  maker laid (`Hinterland.villages`: `BoneVillage`'s plan, its spine and rib lanes already the island's ways): its rib
  houses (each in its form, the village's hand) and kelp huts as the city's plots, its play things, the green's rib
  fence, its midden and kelp racks as its fronts, none on a way but its own streets. `CITY villages:` in the lay's log;
  views `village-1`, `village-2`, `village-1-near`. The hinterland's roads to the farmsteads, hamlets and villages are
  drawn as the island's own ways are (worn paths and streets on the ground), and a farmstead now turns to its own road.
  Its fields are whole plots in straight rows and its gardens whole holdings (`../IslandMaker/CLAUDE.md`); views
  `fields-70m`, `fields-70m-2` (the edge of the fields, or of the gardens where there are none, about 380 m out).
- **Its field walls (the user: "Smooth them first"):** `CityFieldWalls.Lay`, last of the hinterland, walls every edge
  of its field plots once with `BoneFieldWall` (grey shingle heaped knee high, capped with whole vertebrae, in 2 m lengths
  each on its own ground), broken at a way and round a farmstead, kept in the plain far level (`CityHouses`), so the
  straight edges read from 300 m. `CITY field walls:` in the lay's log. Rik: 867 edges, 22.9 km of wall; Mawas has no
  fields (its gardens' fences are the gardens' kind, next).
- **Any city's, by role (C110):** the three layouts (`BoneFarmstead`, `BoneHamlet`, `BoneVillage`) ask the city's own kit
  for each piece: homes by building role (`KitBuildings.HomeOf`), play things its own (`KitBuildings.Play`), the rest by
  settlement role (`SettlementRole`, `IKit.SettlementPiece`, `KitBuildings.Settlement`) and the field walls by its
  `fieldWall` (`KitBuildings.FieldWall`). A role the kit has none of is the missing look's block of the part's size (a field
  wall a block a length, `MissingRun`), never bone's. Bone names every role (`BoneFace`), so Mawas is unchanged; chalk names
  only its landing (C113: its own fish landing, laid as the city's plots are), so Tonos's 2 villages, 9 farmsteads and 3
  hamlets stand with magenta yard walls, gardens, fences, racks and boats round its plain flint houses and cottages, and
  47 km of magenta field wall, until round 14.
- **One kind on the workbench:** `node tools/measure/city/kit.mjs <folder> bone --types farmstead --blueprints` (the
  four layouts and their mirrors; `KitBuildings.HinterlandKind`), `core/Islands kind bone farmstead --variants
  0,4,24,28 <folder>`; `BoneFarmsteadTests`.

## Its street furniture (C45)

- **What the plan places, as the kit's own pieces** (`CityFurniture`, laid after the signs): the market's stalls, its
  well-head and troughs, the quay's bollards and the waterfront's moorings, the lamp posts every 25 m and benches every
  60 m along the major roads (`plan.furniture`, the core's `CityLayouts.Furnish`), each drawn as its city's piece of that
  kind (`CityFurniture.PieceOf`; the bone city: the kelp stall, the oil lamp, the jawbone bench, the bone bollard, as
  `furniture.md` proposes), on the ground at its place, its front the way the plan faces it. The kit has no well-head
  or trough: a vertebra ring and a vertebra box (the guide is silent on their shapes). These plain shapes (the well-head,
  the trough, the inn's fire) stand only for a kit whose `plain` names them (`KitBuildings.DrawsPlain`; only bone's,
  C116), else the missing block below.
- **A piece the kit does not have (C109):** where a city's kit has no piece for a kind the plan places and no plain shape
  is drawn for it (chalk's stalls, lamp posts, benches and bollards; since C110 the inn's tables, benches and lamp, which
  have no plain shape any more; since C116 every kit's but bone's inn fire, well-heads and troughs, but chalk's well-heads, its own sarsen well-head since C117, `ChalkKit`'s `streetPieces`), a block of the part's size stands in its place in
  the missing look, magenta checked with black (`KitBuildings.Missing`, the material library's `Missing`; `KitDrawn`
  gives its faces the checker's UVs), never another kit's piece; a city with no people's looks draws its people as
  magenta figures (`CityPeople`, `KitBuildings.People`). So what still needs a material is seen at a glance.
  **In a player's build none of it shows** (`Undrawn`, the one place that decides): the piece is left out with its
  collision, the people wear the nearest looks there are (chalk's wool), and a street's stair is cut in the city's
  footing stone; `-undrawn` brings the marks back, the Editor and the core's tests always have them.
- **The other seven cities' street pieces** (`<City>StreetKit`, `docs/design/studies/streets-furnished/`): each names its
  kit's own pieces for the street and adds what it had none of (`KitType.Street`, four variations picked by the place);
  `KitCity.flames` says where a lamp's flame burns on its piece (none named, as bone's and chalk's: `CityLamps`' heights).
  `islands not-drawn` counts what is still lacking. The hulks' pieces stand on the sea bed until they ask the walkway.
- **The guide's own street things the plan does not place, by a rule** (`Guided`): the jaw gate over the main street
  where it comes into the market, the ambergris censer beside it ("at the market's mouth"), a harpoon rack beside the
  quay's landward end ("on the beach where the boats come in").
- **Nothing in a street's way or a doorway:** a piece within a street's width (and `StreetClear`) or a doorway's step
  (`InADoorway`) is slid along its way up to 8 m, else moved straight off, else left out; inside the market's square no
  street counts (the square is open ground). No colliders. Drawn in 64 m tiles (`Tile`), a mesh a look a tile
  (`KitDrawn`), each tile split by its pieces' size (F51: a piece's longest side, in `SmallLevels.SizeClasses` to
  1, 2 and 4 m), each class dither cross-faded to nothing at its line from the tile's middle (`SmallLevels.LineOf` of
  the class's top: 150, 300 and 600 m; `SmallStandIns`), a larger piece (the jaw gate, the racks) drawn to
  `StandIns.CityPlain` (600 m, a `LODGroup`). `-no-small-standins` draws every class as the largest.
- Seen (Mac, seed 13): 1 jaw gate, 1 censer, 1 harpoon rack, 1 well-head, 12 stalls, 13 bollards, 29 benches, 3
  troughs, 67 lamps in 27 tiles; 26 moved, 55 left out (54 of them lamps and benches that lie within the main street's
  own width as the plan places them: the plan's question, for the core); 0 within a street's width or a doorway after.
  The walk reaches its end dry. **Round the market hall (C45, round 2):** the market's hall stands across the main street
  where the plan's market is (Mawas: 99 m from the quay); a route through it goes round it by its shorter side
  (`CityBlocks.RoundTheMarket`, its corners `RoundBy` 2 m past `MarketClear`), as a walker would: the scripted walk
  (`city.mjs --walk`) and the two-player walk (`net.mjs ... citywalk`) were stuck at its side, 121 m in, and now reach
  their ends (1,802 m; both players at Samer Rib). `CityBlocksTests`. A build at 1280x720: on the main street the middle 18.8 ms, the worst 26.5 (19.0 and
  27.2 before); in the market (a new stand) the middle 11.9, the worst 21.5. Pictures:
  `unity/Builds/pictures/C45/C45-before-after.png`.

## Its bones (C49, the user: "more curve and more taper")

- **Every bone of every recipe changes together, and no recipe had to:** the drawer (`KitMesh`) draws a box or round
  post in a bone look (the look's own `CityLook.Bone`, C173: `bone.rib`, `bone.vertebra`) as that bone fitted in it: a rib a rod of 8 sides,
  oval as its box, thick at its lower end and tapering to its tip, its heads swollen and a long one bowed; a vertebra a
  waisted drum with stubs of its two side processes and its spine. `KitParts.Arch` is two ribs, one from each foot, in
  short segments tapering to 0.6 of the foot at the crown, each running a little past it so they meet and cross at their
  thin tips (its call shape kept). The jaw gate, the stalls, the stool, the bollard, the houses, huts and workshop
  change with it. The colour is the guide's (`#D6D1BD`, materials.md, averaged over the paint's texture); darker in the
  hollows and at the foot is not done (the kit's paints take no vertex colour).
- **Near and far (C49, replaced by F47's three levels below):** the city's buildings from their recipes were drawn in
  64 m tiles, each a near mesh of round bones and a far one of the bones as their boxes (`KitMesh.plainBones`), handed
  over at a quarter of the screen's height (about 220 m, where a 0.3 m rib is a pixel or two). Mawas: 449,718 triangles before, 1,251,354 with round bones everywhere,
  the near and far meshes both kept; a build at 1280x720, the main street's middle frame 19.4 ms before, 20.4 with round
  bones everywhere, 19.5 with the tiles (the market 12.4, 13.4, 12.5).
- **Three levels, cross-faded (F47, D53 step S2):** since F47 each 64 m tile is an `LODGroup` of three levels set in
  metres (`StandIns`: whole to 150 m, plain to 600 m, block to 3.2 km, past the island's shown line, which hides the
  city first), turned into shares by `StandIns.Share` with the camera's field of view and the LoD bias (the PC
  quality's bias is 2, which halved every line set by screen share before), set again when either moves
  (`KitLevels.FollowTheView`), each hand-over a dither over 0.5 s (`LODFadeMode.CrossFade`, the kit's shader's
  `LOD_FADE_CROSSFADE`). Plain is `KitMesh.plain` (bones as boxes, round shapes squared, parts under 0.4 m or thinner
  than 0.12 m left out, no furniture but the walls); block is `KitMesh.AddBlock` (the recipes' `block` lists, the
  wall's parts as their boxes). Plain and block are one mesh a tile in one material, the looks' colours in a palette
  texture (`KitDrawn.Paletted`). The street furniture's tiles are drawn to 600 m and the street signs to 150 m, faded
  the same way (before: every sign's four draws and the furniture to the island's line). Rik (seed 1): 79 tiles; whole
  1,453 draws, 3.59 M triangles; plain 73 draws, 667,004 triangles; block 73 draws, 6,082 triangles, 0.4 MB
  (`CITY WEIGHED levels`, logged with `-city-weigh` since #1507: summing it was a 20 ms frame on arriving). C31's block bar is 30 draws: a draw a 64 m tile is 73; meeting it
  wants blocks merged by quarter, whose hand-over would then be measured from the quarter, not the tile. Seen (Mac
  build, Rik from the sea toward home, 2560x1440): at 600 m draws 2,150 to 1,050 and triangles 11.3 M to 8.7 M; at
  1.5 km 3,115 to 1,381 and 8.5 M to 6.6 M; frame times within noise (the views are bound by the graphics card, about
  21 fps). Mawas: 81 tiles; whole 3.83 M triangles in 1,328 draws, plain 728,112 in 74, block 6,246 in 74; the main
  street 30.6 to 29.8 ms, the market 22.5 to 21.9, the sea 300 m off 38.3 to 37.2 (`stand.mjs`). T131's arrival film
  over Rik (local run only) counts no pop on the city at 60, 120 and 150 degrees of view (the wider ones bring the eye
  to about 200 m over the streets): its only pops are the cut from the arrival to the drift (the eye jumps) and surf
  at the frame's corner. The bench's city views nearer than about 1 km put the eye under the island's land, so their
  pictures show the sea (before and after alike). Pictures `unity/Builds/pictures/F47/` (not in git).
- **A shingle roof's facets meet:** each runs on past its upper end toward the bend or the ridge (`KitParts.ShingleRoof`:
  before, a V gap opened on the outer face at every bend and the ridge; `KitShapesTests.AShingleRoofsFacetsMeetAtEveryBendAndTheRidge`).
- Pictures: `unity/Builds/pictures/C49/C49-sheet.png` (a rib arch, the stool, the bollard and the jaw gate before and
  after beside the figure; the rib house, kelp hut, workshop and stall after); `kit.mjs --bones`.

## Its assemblies (T111, T114; the user: "build and test independently")

| Assembly | Folder | Uses | Who may name it |
|---|---|---|---|
| `Boat.World` | `Scripts/World/` (`World`, `Seeded`, `GameClock`, `Cost`, `Every`, `MenuRows`) | nothing | anyone |
| `Boat.IslandMaker` | `Scripts/IslandMaker/` (the plans, the recipes in `City/`) | `Boat.World`, `Boat.Paths`, `Boat.Materials` (M04: the cities' looks are the library's), `Boat.CityKindFaces`, `Boat.Kit` | anyone the module map lets use the island maker |
| `Boat.CityLook` | `Scripts/City/Look/` (`CityPaving`, `CityBlocks`, `CityFurniture`, `CityFronts`) | `Boat.World`, `Boat.IslandMaker`, `Boat.CityKindFaces`, the building kit (`Boat.Kit`, `Boat.KitDrawn`, C164) | `Scripts/City/` only |
| `Boat.CityFaces` | `Scripts/City/Faces/` (`CityFaces`: the sea, the islands, the crew, the boats) | `Boat.World`, `Boat.IslandMaker` | `Scripts/City/` only |
| `Boat.CityScene` | `Scripts/City/Scene/` (`CityScene`, `CityGround`, `CityHouses`, `CityStart`, the test grounds' drawing) | the four above, `Boat.CityKindFaces`, the building kit, `Boat.Materials` | `Scripts/City/` and the scene builder and its tests (`Editor/`) |
| `Boat.City` | `Scripts/City/Game/` (R21: `CityFacesFilled` fills the faces, `CityBoats` the boat code, `CitiesInWorld`, `CityViews`, the starting village's `HomeVillage*`; its shaders in `Game/Shaders/`) | the module's map, the four above, `Boat.CityKinds` and `Boat.MadeIslands` | anyone the module map lets use the city |
| `Boat.Parts` | `City/Editor/` (the parts, by `.asmref`, R21) | | the scene builder |
| `Boat.Measure` | `Scripts/Measure/` (`CityWalk`, `CityVisit`, `CityChecks` and the other measurers) | the module map's `measure` row | |
| the game's (`Assembly-CSharp`) | nothing of ours since R24 | | |

- **The faces (T114):** the city's scene names none of the game's classes; it asks `CityFaces` for the sea's level, the
  islands (only the city's island made, its plan, made, raised, its height and shape), the crew (stand, aboard) and
  the boats (lay the raft, leave the spare ones out, which hulls step), which `City/Game/CityFacesFilled` fills before
  the first scene loads. Its Debug row is added through `MenuRows` (the world's), so the menu no longer names the city.
  The kit's post is the city's own (`KitDrawn.Post`) and its looks are the material library's (`KitDrawn.Paint`, through `MaterialFaces`; `KitPaints`, the scene's copy, until M04). A change in `CityHouses`:
  Unity compiles `Boat.CityScene` alone, 1.8 to 2.1 s (a change in the game's assembly 2.7 to 2.8 s), then its domain
  reload, 6.5 s either way; `make/compile.mjs` 29 to 33 s against its own 25 s with nothing changed. `picked.mjs` runs
  the island maker's test project for it.
- **What moved:** `Sea/World.cs` and `Sea/Seeded.cs` to `Scripts/World/` (the home island's middle a constant there,
  `World.HomeCentre`, which the islands' plan and `WorldSites` both read: `WorldSites` had asked `IslandPlan.Home` for it,
  the island maker's one use of the islands' plan); the island maker's four game-facing files (`MadeIslands` with
  `MadeGround`, `Growth`, `NearestCity`, `InPlay/MadeIslandsInPlay`) to `Scripts/MadeIslands/`, still the island maker's
  module; the drawer, the paving, the blocks and the furniture to `City/Look/`. The look's kit paints came from
  `KitPaints` (the scene's copy of the building kit's looks by name) until M04; they come from the material library's
  face now (`KitDrawn.Paint`), so the look still never names the game's `BuildingKit`.
- **What stopped a cleaner cut at T111** (T114's faces, above, ended it): the city's scene code (`CityScene`, `CityGround`,
  `CityHouses`, `CityWalk`) stood on the sea, the islands' raising, the player (`LandCrew`), the boats and the kit's parts
  (`BuildingKit.Post`), so it stayed in the game's assembly, and that assembly used the look; so a change in the look or a
  recipe recompiled the game (Unity's own recompile of a change is about 4 s over the 26 s `make/compile.mjs` takes with nothing changed, its
  forced reload; the same before and after). The gain is the pictures: a kind's on the workbench in seconds.
- **The workbench** (`Scenes/Modules/CityWorkbench.unity`, `../Kit/Editor/WorkbenchPart`, the kit's since C164): the building kit, a sun as the
  game's by day and its sky light, a bare pad, a 1.8 m figure, a camera; no sea, sky, weather, islands, boats, player or
  net; not in the build. `tools/measure/city/kit.mjs` draws a kind there in the Editor without Play mode and renders the
  camera: a building type's four variations and five pictures 2.3 s, the whole run with the scene's opening 7 s (46 s in
  the city's scene in Play mode before). The city's scene stays for laying a kind in the streets.
- **The test ground** (C143, the user 2026-12-08: one quarter made right first on made ground, no seed;
  `docs/design/studies/city-from-ground/README.md`): `Scenes/Modules/CityTestGround.unity` (`Editor/TestGroundPart`, not
  in the build). The ground is the core's `IslandMaker/City/TestGround` (plain numbers chosen by hand, `TestGroundTests`):
  400 m square, x east and z north from its south-west corner. Organic (the user, 2026-12-08, after the first sheet: "no
  pool-table flat and no smooth dome"), every unevenness a fixed hash of the place (`TestGround.Noise`, `Hash`, constant
  salts), never a seed: a flat stretch about 2.5 m in the south rolling gently on every scale (`Rolls`: 70, 29, 12 and
  4.5 m waves, 0.32 to 0.03 m, more on the hill), a hillside rising from a foot line about z 210 to 245 by 30 to 44 m over
  110 to 150 m past a small break of slope at its foot (`Toe`: a 1.6 m rise, then a bench, then the slope), its broad
  hollows (`Hollows`, warped noise at 70, 42 and 22 m) then rained on (`Gullied`; since the crags' round, below, the flow
  traced over the filled hill on a 1 m grid from z 150 and each cell's catchment counted, a gully cut where 60 m² drains
  to it, deeper and wider as its catchment grows, at most 3 m, `MostCut`, five passes so a gully draws its neighbours'
  water; before, 95,000 droplets): gullies that start part-way down, branch, join, the small ones soaking away before the foot, unevenly apart
  (`RainCarvesGulliesThatBranchDeepenDownhillAndStandUnevenlyApart`), with two knolls on it and a low one on the flat
  (`Knolls`), its gully walls up to about 1.07 (97% of it under 0.8); a river bend whose width wanders 14 to 23 m (`HalfAt`, edges ragged by `Ragged`), its
  water held at 1 m, deepest toward the outside of its bend (`Thalweg`), its outside bank cut steep (`CutBank`) and a
  shingle bar 8 m wide on its inside (`BarWide`, `BarOver`), bulging 60 m south into the flat; a usable strip 26 m wide
  (slope under 0.08) between its north bank and the hill at x 230 (where the fishing quarter is to go: river, road,
  homes). Two worn lines (`Worn`). `TestGround.Look` gives each point's blend: river bed, mud along the water, shingle on
  the bar, earth scarred by a noise past slope `EarthFrom` (0.8) and on the worn lines (wandering), grass lush in hollows and by the water and drier on
  the crowns. The ground is drawn out 1.6 km past its edges, so the horizon is ground in haze.
  `Scene/TestGroundDrawn` draws it in the Editor too ([ExecuteAlways], never saved): a metre apart in the square, wider
  out, the same mesh its collider, coloured by a picture of half-metre points blended from `Look` (no sawtooth), each
  edge's last 60 m folded back and forth beyond it (its alpha how much is grass); about 1.5 s to make. Drawn in its own
  material (`Game/Shaders/TestGround.shader`, "Boat/Test ground": URP's Lit with `TestGroundSurface.hlsl`'s grain at every
  scale from 3 cm to 140 m by a fixed hash, faded where a pixel spans it, the turf bumped, and grass lit through by a low
  sun ahead of the eye, `_Glow`). Its stones and tufts (`IslandMaker/City/TestGroundScatter`, `TestGroundScatterTests`:
  stones in the gullies, on steep ground, at the cut bank's foot and the bar's pebbles, a few field stones; tussocks in
  the lush grass, rushes by the water; since round 4 up to six pebbles a 0.7 m cell on the shingle bar, 3 to 12 cm; about 30,000 and 32,000) drawn by `Scene/TestGroundScattered` (two meshes, faceted
  lumps and clumps of blades, shadows on; a built village's gabled thatch, `KitMesh.thatch`, as a third, "Thatch", in the
  tufts' material with its own straw palette, `StrawPicture.Colour`, and no glow). Grass blades round the camera (C143 round 2, `IslandMaker/City/TestGroundBlades`:
  each blade of a cell placed by a fixed hash, so any eye sees the same blade; three to a 0.1 m cell to 6 m, four to a
  0.2 m cell to 14 m, four to a 0.5 m cell out to 36 m, only on grass, taller where lush; about 80,000) drawn by
  `Scene/TestGroundGrass`, made again as the test ground's camera begins to draw once it has moved 3 m. Past the square
  the ground goes on in its own broad shape (its gullies folded back and forth from the edge, `TestGround.Folded`, as the
  ground's picture is) and the river runs on to 900 m each way; before, the edge's heights were drawn out in straight
  lines to the haze. A frame of the flat view in the Editor: 20 ms with the stones and tufts, 35 with the blades.
  Round 3: the sward in patches (`TestGround.Patch`, warped noise with soft edges, 35 m across: lusher and drier swards;
  48 m: seeding grass, paler with a few tall pale stems, `TestLook.seeding`, `TestBlade.seed`), rushes in rushy patches
  only, the outside of the bend's cut bank bare earth (`face` in `Look`), gentler lush hollows; about 30 ms. `dotnet run --project core/Islands -c Release -- testground <png>` draws it from
  above as a hillshade without the Editor (heights in about 0.4 s in .NET). The water a plane at its level; a 1.8 m figure. Round 5: the gullies cut unevenly (`GullyStrength`, a 55 m patch, and `Rainy`, a 75 m patch of where the rain falls), the lush grass in only some hollows (a 30 m patch), the hill's crest broken (`Crest`: a saddle, a knoll and a hump) with three crags (`Outcrops`: raised, grey stony ground and boulders to 3.4 m), the worn lines' width wandering 0.3 to 0.9 m; the river's water its own shader (`Game/Shaders/TestGroundWater.shader`: rippled at three scales along the flow, turbid and darker where deep by `_TestGroundDepth`, the depth picture `TestGroundDrawn` makes, reflecting the sky and low down the banks' dark, the bank's shadow, the sun's glint); the procedural sky's air, tint, exposure and disc set by the hour (`TestGroundLight.air`, `tint`, `exposure`, `disc`, on the scene's own "Test ground sky" material, put back to noon when `ground.mjs` ends). Round 6: the crest's saddle 10 m deep, its knoll 6.5 m; the crags 2.4 m high, 8 to 13 m across, off the knoll's crown; tussocks in clumps (a 22 m patch); the water reflects the hour's sky low and high (`TestGroundLight.skyLow`, `skyHigh`, handed as `_TestGroundSkyLow`, `_TestGroundSkyHigh`), not the ambient light's peach. **Its gullies, col and crags (C143's cloud round, 2026-12-09, the PC's critique: gullies combed from the flat and faint from above, the saddle a hilltop, the crags too low to see):** the gullies as above; the hill's top line dips at x 185 between two `Summits` (53 and 57 m), a ridge (`RidgeAt`, `RidgeRise`) along the north edge and the ground falling past it (`FallFrom`, `FallSlope`), so the col is a dip both ways; five `Crags`, bands of hard rock 5 to 11 m high facing down the hill (`CragAt`: a jagged lip, a bench behind it that narrows, talus below), their bare rock `Rock01` (the face and slabs up to `CragRim` back over the top; `TestLook.rock`, `TestSurface.Rock`), their talus `Scree01` (half shingle, half earth), fallen blocks on it in the scatter, and no gully on them (`RockNear`). `testground <png> <folder>` also writes the dump `tools/measure/city/ground_eye.py` reads, with `ground-views-valley.txt`; the rounds in `docs/design/studies/city-from-ground/grounds/valley/`.
  **The biomes' test grounds (C143's overnight biomes):** each a 400 m square behind one face, `IslandMaker/City/Grounds/TestGrounds` (`ITestGround`: heights, cover as a `TestLook`, its `TestPalette`, its water's level, its scatter with trees, `TestTree`), chosen by key (`TestGrounds.Use`; the river valley `valley` by default, wrapping `TestGround`); the scene draws whichever is in use (`TestGroundDrawn`, `TestGroundScattered` with its trees: a six-sided tapering trunk, a conifer's tiers of cones, a broadleaf's heap of lumps, in the tufts' material; `TestGroundBlades`). `ground.mjs <folder> --biome <key>` switches it, takes `ground-views-<key>.txt`, and puts the valley back. The forest (`ForestGround`, `ForestGroundScatter`, `ForestGroundTests`): a slow brook on a flat valley floor, wooded hills, two side dells, a glade on its south bank (the quarter's site), litter and moss under the trees, broadleaves low and conifers higher, the wood run on 150 m past the square; about 9,000 trees, a glade frame 31.5 ms in the Editor. Since forest round 2 the trees are drawn by `Scene/TestGroundTrees` (bark in its own material, "Test ground bark", no light through it; spruce and larch as many thin drooping whorls, broadleaves, pines and shrubs as clouds of small smooth lumps; snags, logs and fallen branches lying on the ground; fewer whorls and lumps past the square), each tree a species (`TestSpecies`, its bark and leaf colour) and an age (poles, mature, veterans, snags); undergrowth (`TestTreeKind.Shrub`) and ferns (`TestTuftKind.Fern`); about 14,700 trees, shrubs and logs, a glade frame 22.5 ms. Round 3: a crown shaded within (the tree palette's three leaf rows, dark inside and under, light at its top and outer lumps), spruce whorls star-rimmed, near lumps subdivided round, bark grained; 23.2 ms. **The cloud builders' grounds fitted (C143's overnight biomes):** the tundra, the mountain and the coast (each its own `*Ground` and `*GroundScatter`, made in the cloud) stand behind the face through `Grounds/BiomeGrounds` (`TundraTestGround`, `MountainTestGround`, `CoastalTestGround`: each maps its own cover to `TestLook`'s slots and its plants and stones to `TestTree`, `TestTuft`, `TestStone`). The face grew for them: `Size` (the mountain's square is 640 m; the drawn grid, its colour picture and the blades follow it), `WaterAt` (water at its own level, a tarn, a stream falling, a pond: drawn by `TestGroundDrawn` as one "Test ground waters" mesh over the wet metres in the water's material; `Water` the one plane's level, under the ground where a ground has none), and `TestLook`'s and `TestPalette`'s `rock`, `snow` and `sand` slots. The mountain's sums reach only about 700 m either side of its valley, so its adapter holds the haze apron inside that (`ApronAcross`, `ApronAlongBelow`, `ApronAlongAbove`); `BiomeGroundsTests` holds every ground's heights finite out to the haze. **The field** (`Grounds/FieldGround`, `FieldGroundScatter`, `FieldGroundTests`): enclosed fields on a slope down to a brook, each field one use (plough in furrows, corn in drill rows with tramlines, stubble, pasture, meadow, ridge and furrow) and its furrows turned its own way, hedges on low banks along most edges with gaps and hedgerow oaks, an uncut headland inside them, a sunken lane winding across between hedge banks, alders by the brook; the site a green by the lane's bend at (240, 236). **The fjord** (`Grounds/FjordGround`, `FjordGroundScatter`, `FjordGroundTests`, from the cloud, fitted by `FjordTestGround`): sheer granite walls over deep water, a hanging valley's fall, a delta with birch and juniper. **Steep faces (all grounds):** the colour picture is taken from above, so a cliff smeared down its face; the shader grains a bare face steeper than about 52 degrees in its own plane (beds, thin layers, joints, stains, `TestGroundSurface.hlsl`), and `TestGroundDrawn.Steadied` averages a steep point's normal over the 5 m round it (`SteadyFrom`, `SteadyFull`, `SteadyReach`), as the 1 m grid's columns down a face each faced their own way and striped it. Since the PC's overnight round 4 a face keeps its value from the picture, which `TestGroundDrawn` darkens toward the face's foot and in the water's mark over a sea (`TestGrounds.FaceShade`: the highest and lowest ground 3 to 20 m round); every face is streaked dark down its fall line; a ground whose `Granite` is true (the fjord, the mountain) draws its faces as granite (curved sheet joints, cross joints, lichen; `_TestGroundGranite`), else sediment beds. `Ragged` (metres; the fjord, the mountain) reads a ground's cover twice that far apart and blurs its bright cover (snow, foam) over that reach (`Softened`), so snow lies in soft torn patches. `Rippled` (the coast, the fjord) puts its sand and wet sand into `_TestGroundDepth`'s green and blue, which the ground shader ripples (`TGRipple`: wind ripples 11 cm apart, swash ripples 30 cm on wet sand, runnels) and gives a wet sheen; the coast's wrack line is `CoastalTestGround.Wrack`. Trees of kind `Mat` (krummholz, juniper: low flattened lumps rising to their lee end, turned by `BiomeGrounds.Lee`) and `Hedge` (a field hedge's shrub: squashed lumps along its edge's line, `FieldGroundScatter.HedgeRuns`) are drawn by `TestGroundTrees.Matted` and `Hedged`. Round pc2: the leaves' renderer is leafy (`_Leafy` on its property block: a 3D hash breaks a lump into leaf and spray shades and cuts it away toward its silhouette, judged by the facet's own normal, so crowns are ragged with sky through them); conifer whorls are a mesh apart ("Needles"), drawn solid, as the cut cost more on them than it showed; pale bark (a birch's) is marked with dark dashes and bands (`_Bark`); a `Littered` ground (the forest) strews its bare ground with fallen leaves (`_TestGroundLitter`).
  **PC overnight round 5 (2026-12-09):** past the square the ground is coloured from its own look at its own place
  (`TestGroundDrawn.Far`, a 3 m picture out to the haze, `_TestGroundFar`), met by the square's picture folded back
  pixel by pixel over the first 30 m (`_TestGroundFold`, set on the ground's renderer alone); before, the edge's last
  60 m were mirrored out to the haze and stretched between the far mesh's wide cells, so straight seams and rows of
  repeated ponds ran to the horizon. A ground that mirrors its whole square beyond (`ITestGround.FoldBand` its size: the
  field) keeps its mirrored picture. The fjord's and the mountain's steep rock are stepped into cliff bands and ledges
  as drawn (`BiomeGrounds.Benched`: about 16 m bands of varying pitch, only where a 110 m patch says, sheer between), the valley's land past its ridge falls at most `FallMost` (32 m; it fell under the water and drew a sea), its crags have joint blocks along their lip and a ledge part
  way up (`CragJoint`, `CragLedge`), the forest floor has drifts of low green undergrowth (`ForestGround.Undergrowth`),
  a hedge's shrub is a dark body under many small lumps lit as one mass, and a crown is many small lumps round a large
  dark one, its round lumps knobbly (0.74 to 1.26 of their radius); the coast's marram is drawn as tussock clumps; the far
  mesh's cells grow 3% a line past the square (5% before); the bands are 0.38 of a step deep; the pingo's flank is in
  patches of heath and lichen; the coast's gorse its own species (`TestSpecies.Gorse`, dark green going gold where it
  flowers); the forest's undergrowth in clumps (a 1.6 m patch over its drifts).
  `Scene/TestGroundSky.Hold(light, facing)` holds the sky at `TestGroundLight.Noon` (62 degrees up from the
  south-south-west) or `Golden` (8 degrees up, behind what the eye looks at and 35 degrees to one side so slopes catch
  it, warm, the sky's light raised so a backlit flat is not olive-dark), over Unity's procedural sky (the game's own sky
  needs its weather and Play mode: not taken). `TestGroundSceneTests` reads the scene's collider
  against the core (within 1 cm at the grid's points). `node tools/measure/city/ground.mjs <folder> [--film]` takes
  `tools/measure/city/ground-views.txt` (ten views: the flat, the river from the flat, along and across the bank, the
  strip, up and down the slope, across the hill, two above) at both hours and a contact sheet, about 10 s; `--film` the
  views file's walk at golden hour (69 s of film, about 40 s to make).

- **Earthwork on a test ground (C144):** `IslandMaker/City/Grounds/GroundWorks` (plain, `GroundWorksTests`): pads
  (`EarthPad`: a turned rectangle and its floor) worked in order of their floors, the lowest first: inside a pad its
  floor; uphill the cut's scar rising from its edge as steep as the ground stands bare (`EarthStands` 1.2, `RockStands`
  3); downhill a fill deeper than `WallFrom` (0.35 m) at the edge held by a retaining wall `WallThick` (1.3 m) across, the
  ground stepping at its middle (`WallBack`), else banked at `BankStands` (0.6); `Terraces` stacks pads up a fall line,
  each at the mean of the ground under it. `Grounds/WorkedGround` is another ground with its pads done, behind the same
  face (`ITestGround`): its look on the pads (worn earth, ragged at the edge), the scars (raw earth, stones, rock where
  deep) and the fills (turf); its scatter cleared off the worked ground, with stones on the scars and the walls as dry
  stone (`WallStones`: slabs, `TestGroundScatter.Slabs`, in wandering courses, battered back, through and pinning stones,
  a cope on edge); drawn at `MeshStep` 0.5 m (the other grounds 1 m) so a wall's step hides inside it. The valley's proof
  is the ground `valley-earthwork` (`ValleyEarthwork`: a cut pad, a filled pad, three terraces): `ground.mjs <folder>
  --biome valley-earthwork`; from above without the Editor `dotnet run --project core/Islands -c Release -- earthwork
  <key> <png> [x0 z0 x1 z1 step]`. Rounds in `unity/Builds/pictures/villages/` (not in git).

- **The fishing quarter and grounding (C145):** `Villages/FishingQuarter` (plain, `FishingQuarterTests`) plans the
  valley's poor fishing quarter (`valley-quarter`): a road levelled along the river on 2 m pads, cottages in rows up the
  hill on cut and filled pads, fences, boats, net racks, a landing, clutter and a green; `Grounds/QuarterPieces` builds
  them from the kit's plain parts (the shared looks `kit.rubble`, `kit.thatch`, `kit.net` ...), drawn by
  `TestGroundScattered` through `ITestGround.Built`. Built into the ground, not plopped (the user): a cottage stands on a
  footing sunk `Sunk` (0.3 m) and `FootProud` proud, its foot stained in four ragged bands (`kit.damp` to `kit.splash`)
  fading up to about 0.75 m; `WorkedGround`'s footings (a plan's house outlines and fences, and its retaining walls'
  feet and tops) make a contact band on the ground (`ContactBand`: lusher grass, damp on bare earth, no blades within
  `Underfoot`), tufts tucked at every foot (`Hug`), fallen stones along stone lines (more by older ones) and a spoil heap
  at each cut over `SpoilFrom`; a worn way (`WornLines`) gravels at its edge. `SettlementPlan` (C163, D56) is the one plan
  every maker gives and the shape any village is drawn from (`VillageGround.Make`; `TestGroundVillages.Plan(key)`). Its houses (C146, homes-r6/r7): thatch and turf laid in sagging, uneven courses over the roof's body with a thick
  butt eave (`GabledThatch`), no verge where a gable meets a neighbour (`QuarterPieces.Abuts`), a plank wall one look with
  its battens, a stone plinth course on the quarter's cottages; `WorkedGround` clears laid stones only well inside a
  house (`IndoorLaid`), so every house keeps its face and plinth stones (`GabledThatchTests`); the views' eye placer
  (`ViewRoom`) searches wider round a door and keeps hedges out of the near frame. Views `ground-views-valley-quarter.txt`; rounds in
  `unity/Builds/pictures/villages/` (not in git).

- **A test-ground village by distance (lod-r1):** `TestGroundScattered` draws a built village's kit in 40 m cells
  (`QuarterPieces.Cell`, `KitLevel`, `KitMesh.Made` inside `KitMesh.LaidAs`: each recipe in the cell its middle stands in,
  a yard's wide recipe each solid its own), each cell an `LODGroup` set in metres by `KitLevels.Set`: whole with its thatch
  fringed to `FringeTo` (70 m from the cell's middle, so at least about 40 m from any house in it), then the thatch bare
  (`GabledThatch.Of(laid, fringed: false)`) and the yard things left out to `NearTo` (160 m), then the kit's plain shapes
  (`KitMesh.plain`, no furniture or yard things) in one paletted draw to `MiddleTo` (520 m), then only shapes longer than
  `SkylineLeast` (1.6 m) to `SkylineTo` (1.6 km), past that nothing; the furniture inside in 10 m cells drawn only within
  `InsideTo` (22 m). In edit mode the levels change at once (no cross-fade), so a picture never catches a fade.
  `TestGroundScattered.LevelsOff` (`ground.mjs --levels-off`) draws it as before. `tools/measure/city/levels.mjs <out>`
  counts each village's triangles, draws and materials by part at 3, 15, 60, 250 and 1,000 m, as before and with the levels
  (`Measure/LevelCount`); `dotnet run --project core/Islands -c Release -- parts` the kit's triangles by part without the Editor.
  Seen: the near views the same to the pixel; the coastal village at 1 km 75 draws and 1.3 M kit triangles before, 24 draws
  and 9,400 after. The plants (1.6 to 40 M triangles a ground, one mesh drawn at every distance) are what the test grounds
  cost now, not the kit (`unity/Builds/pictures/villages/lod-r1/report.md`, not in git).

## Drawing a kit recipe (C45, for C44 too)

- **In:** one or more `KitRecipe`s (`KitBuildings.Make(city, type, frontage, depth, seed, variant)` for a building,
  `KitBuildings.Furniture(city, piece)` for a piece), added to a `KitMesh` (`Kit/KitMesh.cs`, the kit's module, plain, in
  the core: `KitMeshTests`): `mesh.Add(recipe, corner, turn)` puts the recipe's plot corner at `corner` (the recipe's x
  along its street, z back from it, y up) turned by `turn`; any number of recipes into one `KitMesh`. `mesh.Add(recipe, corner, turn, mirrored: true)` lays it left for right across its plot's street axis (x to
  frontage less x), its normals and winding turned with it (the user's rule: a common building's four blueprints each also
  mirrored; `KitMeshTests.ARecipeLaidMirroredIsItsMirrorAcrossThePlotWithItsFacesOutward`).
- **Out:** `KitDrawn.Draw(parent, name, mesh, solid)` makes a child of the parent with one mesh a look (each shape of
  the recipe's near list as flat-shaded faces; the kit's own triangles for a box, prism, pyramid, round post and cone,
  a plain pyramid or cone for thatch), in the kit's paint for the look (`KitMesh.PaintOf`) coloured the look's own
  colour (`KitMesh.ColourOf`, the same the core's building sheets use), one material a look shared by every caller
  (`KitDrawn.Material(look)`, made by the material library from the look's kit paint, `MaterialFaces`' `Averaging`, M04). `solid` true gives each look's mesh a static mesh collider; false none.
- **A bone drawn plain or laid (C44):** a box or round post in a bone look is drawn as its bone fitted in it (`KitMesh`,
  a rib along its longest axis, a vertebra an upright drum with its processes, about 160 triangles); a recipe asks
  otherwise per solid with `r.Bones` (`BoneForm`, kept on each `KitSolid` added while it is set): `Plain` a dressed
  block drawn as its box (12 triangles: the bone city's coursed walls away from the street, the shells behind them, the
  sills and the landing's deck), `AlongX`/`AlongY`/`AlongZ` a vertebra laid along that axis of the solid, a waisted drum
  of three rings with no processes (44 triangles: the street fronts' drums, the quoins, parapets, vault walls, the
  slip's way and the garden's ring). Set it back to `Fitted` after.
- **One kind alone:** `node tools/measure/city/kit.mjs <folder> <city> [--types a,b] [--furniture a,b] [--seed 13]
  [--mirrored] [--blueprints] [--candidates]` lays a type's four variations (the variants a street of them takes from the
  seed, `KitBuildings.Variants`: before C44 it laid variants 0 to 3, which differ only in the roof's age, so a recipe that
  reads no age drew one house four times) or a piece on the city's workbench beside its 1.8 m figure, and pictures the
  row from the front quarter, its street side and 100 m off, and each variation close from the quarter and its corner
  (the `city-kind` skill). `--mixed [a,b,c]`: a street of twenty mixed as the plan mixes them (rib houses by blueprint and
  hand on the plots they need, kelp huts about one in four, a workshop, the single buildings named), from across at eye
  height (`-across`, `-across-middle`), along it and from its corner; the pad grows to hold what is laid.
- **The rib house (C44, bone's commonest: 222 of Mawas's 328 plots):** two or three rib arches on vertebra feet, the
  end arches white and the middle one under the kelp; the kelp laid to the ground in courses (`KelpCourses`: two to four
  by the roof's age, a renewed bottom course from age 2); each end baleen plates stood edge to edge to the arch's curve
  with gaps between (`EndPlates`); the door in white rib jambs and a lintel round a dark opening set back (`Doorway`;
  the guide does not say how a door is framed: a dark doorway on black baleen could not be seen); and with its back room
  (the variant's `extra`) the house 6.2 m deep and a room 2.2 m deep behind under two low ribs, which before never fitted
  a 5 x 9 plot. Pictures: `unity/Builds/pictures/C44/rib-house/`.
- **Laid in the city (C44):** a plot whose type's recipe is in `CityBlocks.FromRecipe` (the rib house) is laid as its
  recipe (`KitBuildings.Make`, at the building's footprint, seeded by its place, `PlotSeedFrom`), its corner at the
  building's front edge and turned to look along `-front`, on its floor, over a footing to its foot where the floor stands
  higher; its block's box stays its collider and its step stays. `CityHouses.Blocks` draws them all as one `KitMesh`
  through `KitDrawn` ("Buildings from their recipes", a mesh a look). Mawas in play: 223 of 327 buildings, 211,796
  triangles in 6 meshes (the blocks left 5,278). A build at 2560x1440 on the PC, standing on the main street 20 s: the
  middle frame 3.2 ms, the 99th percentile 8.5, the worst 36.7 (as blocks 3.2, 8.3, 44.1); 300 m off 3.3, 13.3, 35.4 (3.3,
  12.9, 41.1). `city.mjs --only house-lane`: the lane with the most houses along it.
- **The kelp hut (C44, 74 plots in play):** six ribs leaning together whose tips cross white above the kelp's point, the
  kelp heaped in one to three layers by the roof's age on a ring of vertebrae, a porch of two little rib arches under a
  kelp mat against the hut before a dark doorway at the heap's foot (inside the heap it could not be seen); sized 0.8
  to 1 of its room by the seed and set left, middle or right on its plot. Laid in the city with the rib house: 297 of 327
  buildings from their recipes, 254,218 triangles; the walk still reaches its end (2,934 m, 13 of 1,743 half-seconds off
  the streets, none in the water). A raised hut stands on a footing of its whole plot's rectangle, which reads as a white
  slab under a round hut (not mended).
- **Four blueprints, each mirrored (C44, the user's rule):** `IslandMaker/City/KitBlueprints` (plain): a common type's
  blueprint is its variant's `tall` and `extra`, `Fits` its rule for a plot, `Pick` a street's choice (never the same
  blueprint and hand as a neighbour of its type within `Beside`, 12 m, where another fits); `CityBlocks.Recipe` lays the
  rib house so, any other recipe type mirrored by the seed. `kit.mjs --blueprints` pictures the eight and a street of
  twenty. The kelp hut has two forms (the user, 2026-11-27): the single hut and a pair sharing one porch across both doors on a plot 7.2 m wide or more (`BoneCityHuts.HutFits`; its `extra`), each hut of the pair its own size and height; its `tall` a taller heap, so its four blueprints are two forms by two heights.
- **Chalk's wool hall (C124):** `FromRecipe` names it, so Tonos's great building is drawn from `ChalkKit`'s recipe (18.8 m
  high there; the names chalk shares with bone, the workshop, fishmonger, inn and fish landing, were already drawn so).
  From C121's eight eye-height spots its roof shows from three: `docs/design/studies/chalk-city/`, "The wool hall at its
  full height".
- **Chalk's windmills (C129):** `FromRecipe` names the windmill, and the plan lays two (`CityLayouts.Works`: the miller
  on the summit, and a second on the highest free ground within the town's radius across its middle from it, `MillFromGreat` or more from
  the great building), each a 12 x 12 plot for the post mill's sails. `docs/design/studies/chalk-city/`, "A second
  landmark".
- **Its frames in a build:** `node tools/measure/city/stand.mjs <log>` (after `make/build.mjs`).
- **Every kind laid (C44, the user's "every kind laid"):** `CityBlocks.FromRecipe` holds all eighteen of the bone city's drawn
  types. A rib house's plot carries its form and hand from the plan (C47, `plot.form`, `plot.mirrored`); a kelp hut picks.
  A recipe building's floor stands at most `KitFloorOverStreet` (0.3 m) over the ground at its front's middle (the plan's
  terraced floor stood some 1 to 3 m over the ground as drawn, a white plinth under each house), its back set into the
  slope, and no step box (it stood at the plot's middle, away from a hut set left or right). An open recipe (the hall, the
  works, the shops, the inn) has no box collider but its plain-bone mesh as a hidden collider ("Open buildings, solid"), so
  it can be walked into. The works by the water and the fish landing are laid as their recipes on their ground or the sea,
  whichever is higher, where the ground is no more than `WadesUnder` (1.5 m) under it; the spine slip's recipe is laid
  down its slip in place of the shed and cradle, each part lowered by the keel's fall at its distance back (`Sheared`, C51:
  tilted before, its frames leaned seaward), so its frames stand upright on the sloping way, and carried down. The plan has no market plot: the rib bay
  market is laid at the market's middle facing the quay (`CityBlocks.Market`), and the plan's furniture within it and 1 m
  round is left out (`kept`; the well-head). `city.mjs` counts the recipes' triangles near and far, and has a
  `fish-landing` view.
- **The workshop (C44, 16 plots):** the bone city's own (it was the kit's shared `KitWorkshop`, a box walled in rib
  slabs under a flat lean-to): a rib hump under kelp to the ground open at its street end, its back baleen plates, two
  arches or three (`tall`), a kelp awning on two rib posts before it or none (`extra`), the baleen bench on vertebrae and
  the vertebra block either side of a 1.2 m door, baleen stock leaning inside, 0.85 to 1 of the plot's width and 2.8 to
  3.1 m high by the seed. The guide has no row for it: the recipe follows the bone carver's "low humped workroom of three
  ribs under kelp to the ground" and the general lines. In the city: 313 of 327 buildings from their recipes,
  286,874 triangles.
- Seen (Mac, Editor): the bone city's rib house's four variations (2,448 triangles), its kelp stall, oil lamp, bone
  bollard and jaw gate, each its recipe's shape. The kelp read near black: its colour (0.36, 0.32, 0.16) times the
  kit's thatch paint's bark texture; since, a look's material colour is its entry's colour divided by its paint texture's
  mean in linear light (the material library's `StandInLooks.Under` and `MeanOf`), so what is drawn averages the guide's colour and keeps the
  texture's grain: the rib house's roof and the kelp stall's awning kelp brown (`unity/Builds/pictures/C45/kelp-sheet.png`).

## On the ground, fronted (C51)

- **Every part carried down to the ground in its own stuff** (`KitOnGround.CarryDown`): a recipe's floor stays at most
  `KitFloorOverStreet` over the ground at its front, and each of its parts that stands on that floor (its bounds' foot
  within `OnTheGround`) is carried down to the lowest ground under it and `CarriedUnder` (0.3 m) into it: a bone as up
  to `CarriedCourses` stacked vertebrae (laid drums, `BoneForm.AlongY`), a doorway's opening as a vertebra sill, kelp,
  baleen or a wall as itself (a round heap on a round drum); no plain plinth. `city.mjs` prints the highest a foot
  stands over the ground (`footOver`) and the largest gap left under one (`footGap`, `Gap`: the stack under each foot's
  corners and middle against the ground). Mawas: 179 cm over the ground at most, the gap 179 cm (a white plinth) before,
  0 after; 7,980 parts carried; the near meshes 1.31 to 1.56 million triangles.
- **Fronted:** `city.mjs` prints, for each road rank and the way from the quay to the market (`CityNetwork.Route`),
  the share of its length on each side with a building or made thing (`CityBlocks.made`, each laid recipe's footprint)
  within `FrontedWithin` (3 m) of its edge, outward.
- **What stands between the houses** (`CityFronts`, plain, laid by the scene after the buildings): the city's front
  pieces (`KitBuildings.Fronts`; the bone city's rib fence, yard wall, drying line, midden and kelp rack, `BoneKit.Fronts`,
  `furniture.md` "Between the houses") laid end to end `Off` (0.4 m) off a street's edge, their backs to it, on each
  free stretch (no building or piece within `Taken` of the spot, no other street within `Clear`, no doorway `DoorWay`
  out from a door, no plot without a building, not the market and `MarketOff` round it, on land `OnLand` over the
  sea): between two buildings of a row no more than `RowGap` (30 m) apart, along a street with `HouseLaneHouses` (4)
  houses or more on it (both sides), and along the major roads (kelp racks half the pieces). Each on the ground at its
  middle and carried down; drawn with the buildings from their recipes (no collider). Mawas: 942 pieces, rib fence
  1,992 m, yard wall 675, kelp rack 414, drying line 305, midden 160; fronted before and after: major roads 26 to 74%,
  minor streets 13 to 26%, lanes 10 to 21%, streets with four houses or more 33 to 88%, the way from the quay to the
  market left 24 to 61%, right 9 to 44%. The rib houses' fronts stand 1 to 2 m from the street's edge, the kelp huts'
  porches 2 to 3 m (the plan's plots front 1 to 2 m off it). The recipes' near meshes 1.56 to 2.49 million triangles.
- **The market a market:** the rib bay market is laid as wide as holds the plan's stalls under its arches (`CityBlocks.Market`,
  a metre wider at a time from the type's 16 m to `MarketWidest` 40 m until its recipe places as many kelp stalls as the
  plan has, `StallsIn`; Mawas 12 of 12), and the plan's stalls are then left out of the street furniture
  (`CityFurniture.Lay(..., stallsHeld)`, `heldBy`); its well-head, under the market, is stood `BesideKept` (2.5 m) before
  its front; the square is paved out to the buildings round it (`CityPaving.Reach`: on 72 bearings to the first plot,
  the sea's line or `ReachBeyond` past its radius, smoothed; Mawas out to 50 m from 30) at `SquareOver` (0.15 m: the
  streets' kerbs showed through it as white dashes at 0.08), and the island's plan keeps its grass off the square and
  `CityBare.SquareBeyond` (20 m) round it; the market carried down as the rest. **Since C53** only the market's own floor is paved (`CityPaving.MarketFloor`: the market laid and `FloorBeyond` 4 m round it, shingle, at `SquareOver`); the rest of that reach is worn earth (`Earth`, `Surface.Bare`, `EarthUnder` 2 cm under the streets so the ways into it show on it), and on it, `SquareFromFloor` out from the floor on 24 bearings where no street, building or piece is, kelp racks, jawbone benches facing the market, a drying line, a harpoon rack and a midden (`CityFronts.Square`). Mawas: paved 5,142 m2 before (the whole reach, out to 50 m), 680 m2 after; 15 pieces on the earth. Not done: the buildings round it still front their own streets, not the square (the plan's).
- **The quay's deck** (`CityFronts.Quay`): the bone city's quay kerb (`BoneKit` "quay kerb", a course of vertebrae laid
  end to end) along both its edges from `QuayKerbFrom` (4 m) in 5 m pieces with `KerbGap` (1.2 m) between where boats
  tie, a drying line and the quay's goods at its landward end (three baleen chests, one on another, a stool, a harpoon
  rack), laid on the deck's height; along a major road whose edge falls to the water, the kerb just inside its edge
  (`KerbIn`). Mawas: 16 things on the deck. The works by the water stand where the plan put them (the fish landing 25 m
  along the shore from the quay, the kelp drying racks 124 m, the try-works 178 m): moving them onto the quay is the
  plan's zoning, not done.
- **Paths and plants (the user's two, on C51):** a path from each door that stands back from its street
  (`CityPaving.DoorPaths`, from `CityBlocks.Doors()`: straight out along the building's front to `PathIn` inside the first
  street, within `PathLongest` 14 m, `PathWide` 1.1 m, a paving skin of its own, `Surface.Path`; the fronts keep off it):
  Mawas 358 paths, 934 m. Plants at about half the houses by the seed (`CityPlants`, `PlantsShare`): the bone
  island's beach rye (`Natures` whalefall: "beach rye", the only land plant with a look; bone lichen has none, kelp and
  sea grass grow in the sea), a tuft by the door on one side or both, a vertebra pot of it, or a row of three to six
  along the front; Mawas 324 plants at 146 houses; the city 3.58 to 3.60 million triangles with the paths and plants (fewer fronts where paths run). Pictures `house-door`, `hut-door`,
  `house-door-2` (`city.mjs`).
- **Bone cobbles (the user, on C51: "the road is made of pieces of bone in a cobblestone effect"):** the bone city's
  paved streets, lanes, worn lane middles, square and door paths are drawn in a picture made from numbers
  (`Look/BoneCobbles`, plain: setts in a jittered grid that wraps, each its own bone hue and wear, some vertebra discs
  with their dark ring, the joints grey shingle and sand; `Rough` per surface: the streets fine and close, a lane's edges
  coarse with wide joints and pieces gone, its worn middle smooth, the paths sparse), made a texture once a surface
  (`CityGround.Cobbled`, 512 pixels over `BoneCobbles.Metres` 12 m; about 0.17 s each in the Editor, once at laying) and
  laid over the paving's own UVs; no geometry. No seam or grid at eye height or from 30 m (`cobbles-close`,
  `cobbles-30m`). **Since C53** smaller and alike: 512 pixels over `Metres` 6 m, a sett 0.15 to 0.18 m, a vertebra end a
  round disc `Disc` 0.125 m in radius set over the setts with a faint ring and hollow, the joints pale shingle and sand, the
  contrast about half C51's; a major road's middle `SmoothShare` of its width smoother still (`Surface.Smooth`); and the
  island maker keeps its grass `CityBare.Pad` 4.5 m off every street (1.5 before: the grass is drawn between the ground's
  4 m grid points, so a grassy point 1.5 m off grew blades over a lane's edge).
- Five more pictures (`walk-1` to `walk-5`): at eye height along the route from the quay to the market and on to the
  house lane.

- **The catch and the yard wall (C53):** a split fish on a drying line, the fishmonger's frame and the fish landing's
  (`BoneCityParts.HungCatch`) is hung by its tail: a forked tail (two lobes in a V), a body widening down and its head, each
  its own size and sway, `FishApart` 0.19 m apart (0.28 before), so at 30 m a line of them reads as a silver line; a
  yard wall's vertebrae are short bodies (`WallBody` 0.65 of their width) `WallGap` apart, their round ends out, each
  turned a little, with a spine stood on some of the top course (C51's were drums longer than wide, which read as logs).
  Views `fish-5m`, `fish-30m`, `wall-5m`.
- **From the sea (C53):** the guide's skyline (`README.md` "From the sea": "white arches against the sky, a cloud of
  gulls over them, and black smoke leaning off the tail end where the try-works boil"): the try-works smoke black from
  its chimney's sooted top (`CitySmoke`, a particle column in the village fire's `Boat/Smoke` shader, `SmokeLife`
  50 s rising `SmokeRise` 3.2 m/s, leaning `SmokeLean` downwind by the plan's wind), so the city stands up from the sea:
  at 1080p (pictures at 720p, by their dark pixels over the waterline) the city stood 51 pixels at 300 m and 25 at
  1 km before, its smoke now 485 and 138 (its pale top higher still, out of the frame at 300 m). **Since C54** the smoke is grey-brown and thin at the chimney (`SmokeBrown`, a puff 0.9 to 1.4 m, alpha 0.42), paling to grey and then pale grey (`SmokeGrey`, `SmokePale`) as it spreads to `SmokeWide` times its size and fades out, leaning `SmokeLean` 3.6 m/s downwind: close up it is a thin plume over the street, not a black mass; from 300 m and 1 km a grey-brown plume leaning off the city's tail end. Not drawn: the gulls (the city's scene names no
  bird), the hall lit at night. **The far shape** (`CityHouses`, past a tile's quarter of the screen) leaves out the
  pieces between and before the buildings (every recipe of the furniture's role: `CityHouses.thinned` counts their
  solids, 36,956 in Mawas); `city.mjs` prints those pieces' near triangles by kind (Mawas: 1.24 million of the city's
  3.59, the rib fence 407,060 and the yard wall 291,978 the dearest; `BoneCityFronts.FencePostsApart` 1.3 m, 0.9 before).
  The city: 3,598,212 triangles at C51, 4,005,964 with C50's open ground and C53's pieces before thinning, 3,588,506
  after.


- **Lanes through empty ground (C54):** no front piece along a street other than a major road where no plot, open
  plot or green lies within `CityStreetSides.PlotWithin` (15 m) of the spot (`Plotted`, a 16 m grid of the plan's plots).
  Mawas: 6,240 m of otherwise free street side left bare; the fences, walls, lines and middens 4,442 to 4,269 m (rib
  fence 3,147 to 3,016, yard wall 721 to 709, drying line 374 to 349, midden 200 to 195), the pieces between the
  buildings 2,052,760 to 2,019,604 near triangles. Most bare lane sides were already bare (no row, under four houses).

## Its open space (C53, from C50's plan; the user: "like a park or something for the kids to play in")

- **The play greens** (`CityArea` of kind `CityOpen.Green`): beaten bone sand over their rectangle (`CityPaving.Open`,
  `Surface.Green`, `BoneCobbles.Green`: no piece whole), their play things from `BonePlay.Make` at the plan's places
  facing their street (`CityOpenGround.Open`). **The open plots** (`plan.open`, by `use`): worn earth (`Surface.Bare`,
  `BoneCobbles.Bare`) and their things: a yard a drying line at its back, a chest, a stool and rib fences down its sides;
  a garden patch rows of beach rye; a bone midden two or three heaps; a kelp drying ground rows of kelp racks; a boat
  hauled up (the guide gives the bone city no boat) a drying line, a chest and a harpoon rack. The island maker keeps its
  grass off both (`CityBare`). No front piece or plant on either, nor between a green, a midden or a kelp ground and its
  street (`CityOpenGround.ToStreet`); a yard and a garden keep their street's fence. Mawas: 6 greens (1,720 m2, 24 play
  things), 86 open plots (6,242 m2: 35 garden patches, 29 yards, 22 middens; none by the water), 1,243 things on them.
  `city.mjs` views `green`, `green-2`, `open-yard`, `open-garden`, `open-midden` (each the nearest the market of its kind).
- **Since C54** (the curator from C53's pictures: "wide bare sand plains", "hard straight edges"): a green's play things
  stand in rows centred near its street side (`CityOpen.Play`), beaten sand only `PlaySand` round them
  (`CityOpen.PlayGround`), a worn path from the sand to the green's back (`PlayPath`, the lanes' worn shingle), the rest
  the island's grass (`CityBare` marks only the sand and the path) and beach rye in clumps (`CityOpenGround.Green`), a rib
  fence round its sides and back and either side of a `GateWide` way in, and a jawbone bench at the sand's back edge.
  Mawas: 6 greens, 30 fence pieces, 6 benches, 203 tufts. **Soft edges** (`CityPaving.Rect` and `Grid`, `SoftBand`):
  the open plots, the greens' sand and the market's worn earth on a 1 m grid, each point kept or sunk `SoftSink` under
  the ground by its distance in from the edge against a noise (`Noise`, `SoftScale` 2.5 m and a fine jitter), so the
  edge wanders and thins out over 1.6 m either side (inward only on the street side and at the earth's reach); the
  open ground `OpenLift` 1 cm under the streets, so a soft edge never laps over one. The square's lighter streaks (the
  island's ground through a 2 m grid) went with the 1 m grid.

## Its wall (C54, from C52's plan; the user: "Maybe we need some city walls ... obviously we don't want walls at the waterfront")

- **Drawn from the plan's wall** (`CityWallLaid`): each run of `plan.wall` cut at its gates (`AtAGate`: the gate's
  frontage and `GateBeside` along it, `GateDeep` across) and laid as `BoneWall`'s "rib wall" in equal stretches of up to
  `BoneWall.Stretch` (6 m), their front to the city's inside (`Inward`: the wall's bounds, else the market's side), each
  sheared to the ground's fall along it (its parts lowered by x times the fall, upright still) at the highest the ground
  rises over that line, then carried down (`CarryDown`), so no gap is left under it; the great jaw gate at each gate at
  `GateFrontage(width)`. Both recipes are open (`KitRecipe.open`: a hidden plain-bone collider, so the wall is solid and
  the gate's bays walked through) and kept in the far shape (`CityHouses`: `BoneWall.Part`). The market's jaw gate goes
  (`CityFurniture`, C52). `city.mjs` views `wall-in`, `wall-out`, `wall-gate`, `wall-gate-out`, `wall-above`; `Said()`
  prints the wall's metres, pieces, gates and the largest gap under it.
- **The rib wall's recipe** (`BoneWall.Wall`): three courses of vertebrae laid on their sides end to end (`DrumLong`
  0.5 m, staggered, a few gone from the top: the guide's coursed walls), three ribs a stretch bowed outward in three
  tapering lengths, baleen plates edge to edge between them with gaps and ragged tops (the light in strips), a rib rail
  across; before, each course was one 6 m box drawn as one stretched vertebra and the screens solid black slabs
  (`core/Islands kind bone "rib wall" --furniture`).
- Mawas: 1,793 m in 303 stretches of the plan's 1,823 m (the gates' widths and their piers left open), 2 gates, the
  largest gap under it 0 cm; the rib wall 754,124 near triangles.

- **From the sea (C54):** the rib hall's ribs 0.9 m by 0.75 m (`BoneCityGreat.HallRib`, `HallRibDeep`; 0.5 by 0.45 before), so
  each pair reads as one broad white rib at 300 m and the hall as a row of arches, not a grey lattice; the wall a dark
  line with pale ribs along the hill behind the city. `city.mjs` views `sea-wall-300m`, `sea-wall-1km` (off the wall's
  first end, looking along it). The jaw gates stand on the island's inland side, out of sight from the sea.

- **To the water (C57, drawing C55's plan):** each `plan.wall.towers` is `BoneWall`'s "coastal tower" stood at the lowest
  drawn ground under its drum, its ladder to the land (`-facing`), carried down and kept in the far shape; the run it ends
  stops `wide / 2` short of its middle, at the drum's face. A stretch steeper than `WallSteepest` (0.45) is stepped:
  `StepLong` (2 m) level pieces each at the highest ground over it, carried down (`Stepped`). The street furniture keeps
  `TowerClear` (1.5 m) off a drum (`CityFurniture.byTower`). Mawas: 2 towers, 0 stretches stepped, the wall 1,851 m in 313
  pieces, the tower 6,922 triangles near. Views `tower-in`, `tower-out`, `tower-sea-300m` (`towers[0]`). A run's open end with no tower (C56: `wall.seaEnds`, or Mawas's western run stopped inland where its outlying shore-road houses begin) is `BoneWall`'s "wall's end pier" (a vertebra pier as the gate's, `CityFronts.EndPier`), the run stopping at its face; views `wall-end`, `wall-end-above`. Mawas after C56: the wall 1,400 m in 239 pieces, 3 gates, 1 coastal tower, 1 end pier. The chalk
  city's bank and ditch is not drawn in play yet, so not carried down either. Each great jaw gate is laid square to the street through it (`CityWallLaid.Through`, the nearest within
  `GateOnStreet` 2 m): Wodun Lane crosses the wall 27 degrees off square, and the scripted walk stopped at a pier
  (point 809 of 1,405); after, it reaches its end (2,699 m, 13 of 1,654 half-seconds off the streets, none in the water).

## Its people (C57, from K33's crowd; the user: "Where do people with jobs and places to be land? City is empty.")

- **Made by the game, drawn by the scene:** `CityFaces.People` (`ICityPeople`, `CityFigure`, `CityPose`, `CityAge`) is
  filled by `City/Game/CityPeopleFace`: once the city is laid (`CityScene` adds `CityPeople` and calls `Begin`) it makes
  the talk's town from the plan and the island (`City/Game/TalkTowns`, moved from the core, which still compiles it; its
  weather signs stay in the core's `TalkWeather`), its folk and `CityCrowd`, and the game day, on a worker (Mawas, 1,478
  people: about 8 s in the Editor); each later day is prepared on a worker as it begins, the last frame's people shown
  meanwhile (the crowd locks while it prepares). Each frame `Seen` gives the nearest out of doors at the sky's hour of
  `GameClock.World` over the city (`CityPlan.Laid`, the plan's centre on its island's world centre, `CityScene.Centre`: the
  plan's own centre is in its island's frame, and before #1400 Mawas, 100 km east, kept the home island's hours; the
  doors' `CITY DOORS` line reads that same hour) (so the pictures' `ShiftHour` moves them), each with a height, build, skin and cloth from its person
  by the seed (`Person.U`, salts from `CityPeopleFace.Salt`). The city module uses talk and goals for it.
- **Drawn** (`Scene/CityPeople`, shapes `../People/Shapes/PeopleShapes`, in the world's assembly since B368 so the ship's hands are drawn by them too): instanced (`Graphics.RenderMeshInstanced`), a mesh a pose
  frame in four parts (skin; kelp cloth, two shades; baleen dark; bone), about 700 triangles near, a far shape of about
  40 past `PeopleShapes.FarFrom` (45 m, no shadow), none past `CityPeople.Reach` (150 m), both lines from
  `SmallLevels` (F51): across 45 m a figure's whole and far shapes cross-fade over 0.5 s, each kept in its part of
  `PersonFade`'s dither (the whole the band's start, `_FadeFrom` on for the far shape; `-no-small-standins` swaps them
  in one frame as before), and past 150 m it fades out as one going (below); at most `CityPeople.Most`
  (the Debug page's "People drawn in the city" row, through `MenuRows`, kept in `PlayerPrefs`: 0, 40, 80, 120 by default,
  200, 300). The stride's frame by the metres walked, at work a two-handed motion, a child at play running with its arms
  up and hopping, sitting on a bench (within 1.2 m of one of the town's benches) or on the ground, the old stooped and
  white-haired, a carried thing at the right hand by its word (`PeopleShapes.ThingOf`: a pole for the whalers and
  watch, a pot for oil, a baleen plate, a bone, else a basket). Within `Clear` (0.9 m) of the view a figure stands aside;
  none is solid.
- **In their city's own clothes** (`-city-clothes`, #562): `Scene/CityFolkDrawn` in place of `PeopleShapes`; `../People/CLAUDE.md` has it.
- **Two machines:** nothing is sent; every `SaysEvery` (10 s) each logs one walking person's place at the last whole
  10 s of world time (`CITY CROWD`), which `make/net.mjs ... citywalk` compares.
- **Seen:** `city.mjs` waits for the people and says how many each view draws; views `people-walking`, `people-work`,
  `people-play`, `people-sitting`, `people-carrying`, `people-stall` (the nearest of that pose to the market among those
  drawn). `measure/city/people-film.mjs <folder> [--hour 10]` walks and films from the quay to the market, the lane with
  the most houses and its nearest green. `-city-stand` stands at noon (`CityWalk.StandHour`) and logs each stand's
  people in the view's frame (`CityPeople.InView`, behind buildings counted too).
- **The follow-on (after K34 and C56):** Mawas has 454 people (K34). Keepers and buyers stand at the stalls as drawn
  under the market's arches: `CityBlocks.Market` keeps each placed stall's front and facing (`KitRecipe.placedAt`,
  `stallsDrawn`) and `CityPeople.Begin` hands them to the crowd (`ICityPeople.Prepare`), which uses them in place of the
  plan's stall places. A figure that appears or goes fades over `FadeSeconds` (0.5 s) in `FadeSteps` (16, F51) steps, drawn in
  `Game/Shaders/PersonFade` (lit by the sky and sun, cut away in a screen dither; no shadow while fading; the scene keeps the
  shader, `CityScene.fade`); one that goes walks on along its heading while it fades; a jump of the world's time over
  `JumpSeconds` (the pictures' `ShiftHour`) shows and hides at once. A figure on the quay stands on its deck
  (`FootAt`). `people-film.mjs` walks the market's leg along the aisle between its two rows of stalls to its middle
  and prints how many are fading; `city.mjs` views `green-play` (the green with most children at play).
- **Not done:** the weather (`DaySky`) is always fair; no faces; at 18:00 the city's lanes empty within a few game
  minutes; no child plays on a play green at noon or mid-afternoon in Mawas (they play on the open plots).

- **Turrets (C58's plan):** each `plan.wall.turrets` (an inner end of a wall in several runs at the water) is
  `BoneWall`'s "turret" at its `foot`, facing the land, the run stopping at its face (`CityFronts`, `TurretOf`); none
  in Mawas (Zel, Sagorith). Mawas's west run carried to the water past its outlying houses is drawn by the run, gate and
  tower already laid.
- **Watchtowers (C87):** each of `plan.wall.watchtowers` is `BoneWall`'s "watchtower" at its
  `foot`, its ladder side inward, the wall's stretches stopping at its pier's faces (`AtAWatchtower`); counted in
  `Said()` with the towers and turrets.

## Made to be entered (C59, the user: "let's do that now before we get too far on chalk buildings")

The rule is the kit's (`unity/docs/building-kit.md`, the `city-kind` skill's "A building is made to be entered"); here
is what the city does with it.

- **Collider:** a recipe with a walled room (`KitRecipe.Walled`) has no box and no hidden mesh collider: its shell
  (`KitShell.Of`) is laid as box colliders on one object a building (`CityHouses`, "Shell, <type>"), each wall's top
  kept within `CityBlocks.LookDown` (2.9 m) of the lowest ground under it (a walker looks down from 3 m over its feet: a
  wall whose top is higher than that is walked through, as every block's box was, the player's feet finding the ground
  by a ray from 3 m up) and at least `ShellLeast` over the floor. The floor slabs reach `KitShell.FloorUnder` under the
  walls: a crack of part of a cell between a wall and a floor dropped a foot to the ground under it and held it there.
  An open recipe with no walled room keeps its hidden plain-bone mesh collider.
- **Floor and door:** the floor is raised to clear the drawn ground under its rooms and thresholds (`RoomGround`,
  `OverRoom`), so C51's 0.3 m at the front can be more (`raised`, `raisedMost`); from each door a ramp of the floor's
  stuff runs down at `RampGrade` to `RampSink` under the ground where it ends (`ramps`, `rampMost`), with a collider: a
  walker cannot step up more than about 8 cm in a frame.
- **Far shape:** the rooms' floors and loft slats (`KitRecipe.within`) are in the near tiles only (`leavesWithin`).
- **People:** each walled building's rooms are kept (`CityBlocks.floors`) and handed to the town's ground
  (`TownGround.indoors`, and `TalkBox.inside` on its footprint) when the people are prepared; no one is stood indoors yet.
- **The walk in:** `city.mjs <folder> --walk-in` (`CityWalk.WalkInto`) walks the player's own feet from 1.8 m before
  the door of one of each kind nearest the market (a rib house of each form), through each door to its walled room's
  middle, against its back and side walls 2.5 s each and out again; `CITY WALK IN` a line each.
- **Mawas (seed 13, with K35's people and C58's wall):** 12 kinds walked into and out of (the inn, the screen-house,
  the kelp hut single and pair, the rib house's four forms, the oil seller, the baleen maker, the bone carver, the
  workshop), 0 stuck, at most 0.05 m past a wall; floors before their doors 0.03 to 0.59 m over the ground (ramped).
  The city's meshes 4,475,150 triangles before, 4,904,358 after (the buildings near 3,452,496 to 3,732,828, far
  776,750 to 925,582: most of it the kelp hut's heap in courses); at 2560x1440 on the PC the middle frame 3.5 ms on
  the main street, 3.7 300 m off and 2.8 in the market, before and after (99th percentile 8.6, 13.1, 7.4 before;
  8.7, 13.3, 7.3 after). Pictures `unity/Builds/pictures/C59/` (not in git).

## After the walk-in round (C61)

- **The kelp hut** heaped to a point again (the guide's line; `docs/design/cities/bone/architecture.md`): a beehive
  leaning in to 1.27 m from its middle at head height and a steep cone to its point, 3.3 m (3.7 the taller); about 3,850
  triangles a hut (5,300 after C59, 3,500 before it).
- **Dim insides:** `KitMesh.Indoor` draws every face turned into a walled room in its look's indoor skin (0.45 of its
  colour), near only: no triangles, a material more a look in the near tiles. The inside pictures' mean light fell 2.3 to
  4 times (the oil seller 0.135 to 0.033; out of doors before the doors 0.19).
- **No sky from the screen-house's or the inn's room:** the walls' rye mats run up to the roof and a mat fills each
  gable (`BoneCityWalls.RoofGable`); `KitRoomTests.NoSkyShowsFromAWalledRoomBetweenItsWallsAndItsRoof`.
- **The shell** cuts a room or threshold out of a wall box (`KitShell.Cut`), where trimming the whole box left a 3 cm
  slit; the city's tall kelp hut was walked through (its room 0.69 m across, the walker at its middle within 0.3 m).
- **The inn's evening (K36's Unity half):** the bone city's inn table, bench and lamp are the kit's shoulder-blade
  table, jawbone bench and oil lamp; another kit's are plain shapes in its footing look (`CityFurniture.Plain`);
  `Scene/CityLamps` lights each inn lamp or fire (a point light and a glowing flame, the material `City lamp glow`)
  from 17.6 to 6.4 by the sky's hour (`CityFaces.Hour`). A figure sitting within 1.2 m of an inn bench sits as on a
  bench; one standing with a cup holds it out. `-city-at <theme>:<seed>` (or `BOAT_CITY_AT`) puts another city in the
  scene: Taho (`stilt:26`), whose inn has company, draws as blocks with its people. `measure/city/evening-film.mjs`.
- **Mawas:** 12 kinds walked into and out of, 0 failed; the city's meshes 4,904,358 triangles before, 4,772,974 after
  (the buildings near 3,732,828 to 3,625,512, far 925,582 to 894,766); at 2560x1440 on the PC the middle frame 3.5 ms
  on the main street, 3.7 300 m off and 2.8 in the market, before and after (three rounds). The worst single frame 300 m
  off: 34.6, 56.9 and 16.4 ms in the three rounds (main street 15.1, 21.4, 57.4): one frame each, our own code under 3 ms
  of it and no collection in it, a frame waiting outside the game's code. Pictures `unity/Builds/pictures/C61/`.

## Doors and furnished rooms (C64, the Unity half of C62 and C63)

The owner: "We need doors on the houses that opens if you interact and it's unlocked. We also need interior furniture."

- **The owner's answers of 2026-11-28** (`docs/work/RULINGS.md`): the lock rules as C62 proposed them; indoors only
  the island's own stuff (bone, baleen, kelp, rye, shingle; no hide, no wood).
- **Made on a worker:** once the city is laid and its people made (`CityScene.Ready`, `City/Game/CityIndoorsShown.Begin`
  through `CityFacesFilled`), `City/Game/CityIndoors` (plain, in the core: `CityIndoorsTests`) settles every laid
  recipe's leaves (C62's 3 to 8 ms a building, never in a frame), gathers them by doorway (`KitLeaf.doorway`), matches
  each doorway to its door in the people's town by its plot (a home's by `TalkHome.at`, a shop's, the inn's, a works' or
  a store's by `TalkSpot.at`), and furnishes each walled room (`BoneRooms.Furnish`) for the household at its plot
  (`CityIndoors.HouseholdOf`, as `RoomsTool`'s) or the trade in it; the meshes are made there too; then the Unity
  objects a dozen a frame. Each laid recipe keeps its plot (`CityBlocks.Laid.plot`).
- **A leaf is its own body:** the city's meshes draw no leaf (`KitMesh.leavesApart`); each leaf hangs on its hinge
  (mirrored with its building), with its latch cord on it and its doorway's bar beside it, and a box collider and no
  rigid body, so the feet's wall check meets it (`../Play/CLAUDE.md`, "Walls on foot"). It swings to what its doorway's
  state says (`CityIndoors.Open`: the people's day, `CityDoors`, or a hand's swing until the day next changes it) at
  `Swings` degrees a second and stops short of a player's body (`BodyRoom`). The cord shows while it is shut and
  unlocked, the bar while it is locked with nobody in. Leaves are drawn within `LeafReach`, states read within
  `StatesNear`, every `StepEvery`.
- **The hand, no new button (D7):** looked at within reach with both hands empty, a leaf shows the aim ring
  (`IHere.LooseAt`), and a hand closed on it pushes it: unlocked, it swings open or shut (`Door: baleen`, `Door: mat`,
  `Door: planks`); locked and pushed from the street, it moves a finger's width and rattles (`Door: rattle`, or
  `Door: bar` when barred) and stays shut; from inside a locked door opens, so nobody is shut in. Proposed lock rules,
  C62's (`Talk/CityDoors`), unchanged.
- **Two players:** the host decides. A crew member's push goes to it (`Shared.Send.Door`, `NetWorld.DoorRpc`) and every
  other machine is told (`DoorSwung`, through `CityDoorsTold.Held`, the world's port); the people's day is the same on every
  machine from the seed and the shared clock. `CITY DOORS` every 10 s of world time: the doorways' states and a hash.
- **Furnished rooms, drawn only where seen** (the owner, on C64: "cull stuff that's obscured by the edges of a
  doorway"): each piece of each walled room is its own mesh, in the indoor shade of its distance from the nearest
  doorway, no shadows; drawn only while the view is inside its building (`CityIndoors.InsideOf`) or, within `RoomReach`
  (40 m), sees it through one of its doorways that stands open or has no leaf: the line from the eye to the piece's
  middle or top passes through the doorway's opening (`CityIndoors.SeenThrough`), so what a doorway's edges or lintel
  hide is not drawn and a shut door shows nothing inside; no reach at which furniture appears in plain sight. Mawas
  (`CityRoomsFurnished.Seen`, the eye 1.6 m over every street point, 4,567 of them): from the main street's middle 0
  rooms at 08:30, 10:30, 13:30, 18:30 and 20:30; the worst street point 1 to 2 rooms, 2 to 5 pieces, 690 to 1,064
  triangles (C63's proposal, drawn within 24 m: about 80,000). Not done: the darkness in an open doorway seen from
  afar that clears as one nears (the rooms' falloff from the door darkens a room's depth). Each piece that stops a
  walker in life (`CityIndoors.Solid`: beds, tables, benches, chests, shelves, casks, hearths, the trades' benches,
  racks and stock; not mats, stools, lamps or hanging things) a box collider from the floor to its top, drawn or not;
  none in a room too small to stand in clear of them. The places at each piece go to the town's ground
  (`TownGround.uses`).
- **Darker away from the door** (the owner): a walled room's faces and floors are drawn in one of three indoor
  shades by their distance from the nearest doorway (`KitMesh.IndoorLook`: 0.6 of the look's colour within 2 m, 0.4,
  0.25 from 4 m), in place of C61's even 0.45.
- **A lamp by an unlocked door at night** (the owner: "Add a lamp at night"): after dark (its city's night, `CityScene.Night.LampsLit`, C111) the bone
  city's oil lamp stands lit beside each door still unlocked (its cord out, or a shop or the inn open), its light
  within `LampLightWithin` (30 m). So a door's signs: the cord out, it opens; the bar across, nobody is home; neither,
  they sleep inside; a lamp after dark, still open to a knock.
- **The kelp hut grown a little** (the owner: "Grow the hut a little"): every hut takes its plot's whole room
  (`HutSmallest` 1, from 0.8) and its vertebra ring sits nearer its wall (`HutStonesIn` 0.34, from 0.42), so a
  household of three has a small hearth and two sleeping places (`rooms map "kelp hut"`); the pointed beehive kept.
- **The inn's tables lit:** a small lamp on each inn table within `CityLamps.TableFrom` of an inn's light.
- **Measured:** `city.mjs --walk-in` opens each door by hand (`CityWalk.PushByHand`), walks to a place in the room clear
  of its pieces and reached straight from the door (`CityIndoors.StandIn`), walks into its nearest solid piece, and
  last pushes a locked rib house's door and walks into it (`TryLocked`); `doors.mjs --rooms` and `--film`
  (`CityDoorsFilm`); `stand.mjs --doors` times a build through the film (`-city-doors-film`); `make/net.mjs ... citydoors`.

## Rooms you can see in (C66)

- **Lit from within, no Unity lights:** a face the kit draws indoors keeps its own colour; `KitDrawn` puts its shade
  (near, far or farthest from a doorway, `KitMesh.ShadeOf`) in its renderer's rendering layers (`IndoorLayer`, bits 8
  to 10), and the kit's shader (`Scripts/Light/Shaders/KitIndoors.hlsl`, from `KitPatches.hlsl`) multiplies only the sky's light on it
  (the material's occlusion) by that shade. Every `StepEvery` `CityRoomsLit.Light` hands up to
  `IndoorLight.Rooms` (16) rooms near the view (`LitReach` 32 m; the one the eye is in, or one seen through an open
  doorway, nearest first) to the shader through `Light/IndoorLight`: a box a room (its walled rooms and thresholds and
  `BoxOut` round), its doorways, its hearth and its first lamp. Inside a box the sky's light falls off from the nearest
  doorway (`KitDrawn.DoorReach`, to `DeepestSky` deep in), the sky's light through the doorway lights what faces it
  (`DoorLight`), and the hearth and the lamp light what is round them, warm, falling off (`FireReach`, `LampReach`), no
  shadow. How a hearth burns follows its door (`CityRoomsLit.Burning`): by day embers (`FireDay`), after dark
  bright while the door is unlocked (`FireEvening`, the lamp lit too), low asleep behind a shut door (`FireAsleep`),
  banked with nobody in (`FireBanked`); a small flame over a burning hearth or a lit lamp. Cost: a loop over 16 boxes
  for every pixel of a kit material, the rest only inside a box; the arrays 16 vectors a few times a second.
- **No grass through a floor:** `CityBare.built` (a `LandPlan/KeptGround` at 0.4 m) marks every building's footprint,
  `BuiltRound` round it and `BuiltStep` more before its front; the island's plan carries it (`IslandPlan.built`),
  the grass's shader cuts its blades by a texture of it (`GrassShells`, `_GrassOff`), and no plant or rock stands there.
  Why: the grass's shells are drawn on the ground's 4 m grid, its clear blended between the grid's points, so marking
  the bare mask (C64's try) could only thin the grass round a house, never clear its floor.
- **Nothing across a doorway:** the side-on rib house's second doorway is a door of its recipe (`BoneKit`; before it
  had a threshold and a leaf but no `r.Door`, so the fences, plants and paths did not know it); `CityFronts` lays no
  fence, wall or line across any door's way (`AcrossADoor`, `acrossDoors`), stands door plants clear of the threshold
  (`DoorHalf`, `PlantClear`) and out of every door's way (`InADoorWay`); the street furniture keeps off the laid recipes'
  own doors too (`CityFurniture.Lay`'s `laidDoors`).
- **The hand on the door:** a hand closed on a leaf reaches to the point it touched (`Sailor.Touch`, `TouchIn`) and
  follows it as it swings; the push comes once the hand is there.
- **A far doorway dark:** one mesh, a dark quad just inside every doorway's leaves (`DarkDoorways`, `Boat/DoorwayDark`,
  the scene's `CityScene.doorwayDark`), clear within 8 m, wholly dark past 24 m, its back culled; past the leaves' reach
  (70 m) it stands in for them.
- **Measured** (`Measure/CityChecks`, `doors.mjs --checks`): the buildings whose floor the grass would grow through (the
  grass's own patch and the kept ground, every 0.25 m of every room and threshold), and the doorways something of
  another's crosses within 1.2 m and within 4 m; `--rooms` each room's furniture's mean brightness (the picture taken
  again with the pieces hidden, the pixels that changed); `--night`, `--lane`; the film (`--film`) adds a room at dusk
  and a lane looked down. Mawas: grass through floors 305 of 324 buildings before, 0 after; doorways crossed within
  1.2 m 66 of 371 before (56 rye tufts, 12 pots, 2 street things), 0 after; within 4 m, 6 rib fences and a drying line
  before, none after (74 are a neighbour's door path, flat on the ground).

## In the sailing world (C68, the study's way A: `docs/design/studies/C65/`)

- **The laying apart from the scene's start:** `CityScene` lays a city round an island it is handed through
  `ICityIslands`. In its own scene that is the game's `CityFaces.Islands` (the city's island alone on its seed, the raft
  put offshore, laid alongside, the player stood on the quay: the scene's start, as before). In the sailing world it is
  handed one raised island's face (`InTheWorld`) by `City/Game/CitiesInWorld`, the sailing test's "Cities in the world"
  (laid by `Editor/CitiesPart` with the letters, smoke, fading, doorways' dark, lamp glow and the kit's paints): every
  `LookEvery` (0.5 s) it looks among the islands raised for a great city's (`MadeIslands.CityAt`) and lays it; nothing is
  seeded or installed, no boat moved or left out, the player never stood. `Ready` is said once it is laid, so the
  doors and furnished rooms follow (`CityIndoorsShown`), and its people are made as in the scene (`ICityPeople.Prepare`
  takes the island's shape from the city). Once the island is dropped (`Reach.DropBeyond`, 4.6 km off its ground) the
  city is let go: `CityScene.LetGo` destroys every mesh made under it (`CityWeighed.LetGo`; the engine's primitives
  kept), then its object goes with its streets, buildings, signs, furniture, lamps, smoke, people (`CityPeople` destroys
  its meshes and materials and ends the crowd: `ICityPeople.End`; a crowd still being made for a city let go is never
  shown), doors and rooms (`IndoorLight.None`, `CityDoorsTold.Held` cleared). One city at a time.
- **Drawn with its island (F44):** the city is drawn only once it is laid and only while its island itself is shown
  (`CitiesInWorld.DrawnAsItsIsland`: every renderer under the city but the smoke's kept from drawing,
  `forceRenderingOff`, as `Islands` hides an island's own parts; looked again whenever its hierarchy grows while
  hidden), so it comes in under the far shape fading out across the island's hand-over band (F40, 2.5 to 2.0 km for Rik)
  and never as all its houses in one frame; the smoke still shows from far off. Since B529 the parts are turned on
  `ShownAFrame` (48) a frame, nearest the eye first, and `Unlaid` holds until all are on: the card's first draw of all
  of Rik (4.4 M triangles, 1,882 draws) took a 45 ms frame as it came into view on the arrive guard's sail (`-bench-sail
  "city@-11471,18858"`, PC 1920x1080); the slowest frame there now 20.6 ms. `Islands.Ready` waits for a shown city
  island's city to be laid (`Islands.Unlaid`). Before, the city was drawn from far off the moment it was laid, about
  2.7 km out on the survey's arrival (17 to 19 patches of the survey's grid in one frame, F40's view; T131's arrival
  film at 6.2 s). Seen (Mac build, seed 1, T131's `survey.mjs --arrive` on Rik and F40's 34-degree view, both from
  3 km): no pop of the city on either; the arrival's one pop (6 patches at 1.6 s, 2.9 km) is the far shape's look
  coming in, not the city; the city laid 7.8 s in, at 2.44 km, under the far shape, Ready false for those 39 frames;
  no drift frame not ready. Pictures `unity/Builds/pictures/F44/` (not in git).
- **Each town's own night (#1671, `-town-nights`, off):** the skyline's lamps laid by the rows of its night look
  (`CityNights.Own`, `NightRow`, `CityNightLights`), at most 300 lights with the windows, in the same one draw; a light's
  size is its colour's alpha and how it moves `TEXCOORD2` of `FarLights.shader`, timed by the hour, so the same on every
  machine. Close to, `CityLamps` and the windows take its colours but stand where they stood. The shader has not been
  compiled or seen in Unity. `docs/research/experiments/1671-town-lights/`.
- **Its skyline from the sea (F46, D53):** from 12 km in, the nearest great city whose plan is made is drawn beside its
  island's far shape as its skyline (`CitySkyline`, plain C# in `IslandMaker/City/`, tested in the core:
  `CitySkylineTests`): every building a roof on its recipe's block height with two crossed walls (the largest first
  while C31's 2,000-triangle bar lasts), the great building as its recipe's blocks, the lamp posts, inns' lamps and
  fires and smoky works' fires as points lit by its city's night (`FarLights.shader`; C111: `CitiesInWorld.NightOf`, its people's day's hours in its night's colours). Made on a
  worker by `CitiesInWorld.Skyline` and handed to `FarShapes.Beside`, which draws it with the far shape's shader
  (`_Cull` off), air and pull, shown by degrees from 12 to 10 km (`CitySkyline.Shown`) and over `BesideComesIn` s once
  handed, and faded out over the island across the hand-over band with the far shape. The plan is there from 12 km
  because `MadeIslands` plans a city's island with its coarse shape (`CityPlanOf`; before, only once made whole within
  5 km). Rik: 249 buildings, 1,496 triangles, 75 lights, 3 draws at night. `-no-skyline` leaves it out (before and
  after). `CITY SKYLINE` in the log says what was made. The near city lights its lamp posts (F55, below).
- **It stays until the city stands (#1820, `-skyline-stays`, off):** the skyline goes with the far shape whether the city is laid or
  not, so a ship hurried in a strong wind (12.2 m/s, four times) saw chalk's island 41 s without its city, 3.2 to 1.2 km off. On, it stays
  at its true place, tested against the land and the houses, until the city is drawn whole (`CitiesInWorld.Standing`, `BesideStays`, the
  core's `BesideStaysTests`), then fades in 2 s; its lamps give way as the city's come; a city that never stands is waited for 300 s, and
  within 200 m of a building nothing stays, so that nobody stands among its crossed walls. Not yet seen in the game.
  Seen (Mac release build, seed 1, Rik, 2560x1440, toward home, noon and 18.6 h): the skyline from 10 km in, its
  lamps a dotted line at dusk, nothing at 12 km (shown 0 there by the rule); before and after the same at 2 km (the
  laid city), so no pop; the skyline adds 2 to 3 draws, about 3,000 triangles counted (the depth pass draws it too)
  and 0.1 MB of meshes, frame times within noise. T131's arrival film (local run with T131): 0 pops arriving and
  drifting. Pictures `unity/Builds/pictures/F46/` (not in git).
- **Only with the island maker's islands on** (`MadeIslandsInPlay.On`: `-made-islands` or the Debug page's row); `-no-cities`
  keeps them on without their cities (a measure before and after). A run a tool drives ignores the kept switch, so the
  scripted run, the bench and the views lay none.
- **Weighed:** `-city-weigh` logs `CITY WEIGHED` as a city is laid (its meshes, vertices, triangles and bytes on the card
  and in memory, `CityWeighed.Of`; Unity's allocated memory and the managed heap, `CityWeighed.Memory`) and, in
  `-city-stand`, once its doors and rooms are made. The lay's own parts are named in its frames' costs
  (`CityScene.Lay streets`, `... plots`, `... buildings drawn` ...), so a `CITY HITCH` says which.
- **Measured:** `tools/measure/city/visit.mjs` (`CityVisit`, `-city-visit <folder>`): carried off the nearest great
  city, laid, weighed, pictured, walked from the quay, carried 5 km off its reach and let go, three rounds (the pictures and the walk in the second); `--at bone:13` puts
  the world on seed 13 first and does it at Mawas.
- **The fronts' free test by cells (C68):** `CityStreetSides.Free` asked every street of the plan, every metre of every
  street side (`Side`), how near it lay: bone Rik's 732 streets took 44 s in one frame; it now asks only the street
  segments listed in the spot's 32 m cell (`StreetCells`, `Crosses`, the same sums as `Way.Nearest`), the same pieces
  laid (Mawas 1,099 pieces and 270 plants, 4,760,810 triangles; Rik 993 and 242, before and after); 0.8 s.
- **Seen (PC build, 1920x1080, `visit.mjs`, C68):** seed 1's Rik (bone since C67) laid 8.0, 6.4 and 6.5 s after its
  island was raised (the frames' lengths summed), over 49 frames; its slowest frames the ground drawn (1.1 s), the plots
  (eight frames of 0.23 to 0.36 s), the market, door paths and fronts (2.4 s, of it the door paths 1.4, the fronts 0.8)
  and the buildings drawn (2.2 s), all in one frame each and on the main thread; its doors and rooms made 13 to 14 s
  later on a worker. Its meshes with doors and rooms 8,485, 5,254,728 triangles, 260 MB on the graphics card and as
  much again in memory (all kept readable); Unity's allocated memory 168 to 622 MB laid; carried 5 km off its reach,
  0 of its objects left and 96.4, 96.3 and 99.7% of it given back in three rounds (the first lay keeps about 16 MB, the
  walk's round 17 MB more; Unity's reserved memory grows, 264 to 732 MB, and is not given back). The walk from the quay
  reaches its end dry (2,672 m, 5 of 1,673 half-seconds off the streets). Mawas, laid in the world on seed 13
  (`--at bone:13`): 95.8, 95.1 and 99.8% given back. Pictures `unity/Builds/pictures/C68/` (not in git).
- **Sailing in, for testing (the user, 2026-11-28: "a testing teleport, the map unchanged"; seed 13 for Mawas):** the
  Debug page's "Sail in to ..." row (the host or alone; in a game begun aboard it begins the start first) or
  `-sail-in <theme>:<seed>` at the start (`CitiesInWorld.SailIn`): every machine started so puts its world's islands and
  sky on that seed (one started without takes the host's, C77, below), then the host jumps the crew and the raft as the start's other jumps
  (`Castaway.SkipTo`; each crew machine follows the jump, `NET WARPED`) just off the city's island, waits until the whole city is drawn there (`SailInWait`, #1820: "Rik is being made" on the host's screen, given up after 300 s), and jumps them five minutes' sail off its quay's end with a fair
  wind (C71, below; C68 jumped them 600 m off on the bearing nearest 15 degrees off dead before the wind the sea had there,
  `CityApproach.Find`, after `WindSettles`, and found no way in at Mawas and no wind at Rik); the sail set, heading at the quay. Start files in the build:
  `Start aboard five minutes off Mawas.bat` (`-made-islands -aboard -sail-in bone:13`), `Start aboard off Rik.bat`
  (`bone:1`). Measured: `-sail-in-measure <folder>` (`CitySailIn`) steers at the quay and says the minutes; two players
  `make/net.mjs <folder> 120 local citysail`. Found (C68): at the start's hour on seed 13 the wind blows 13 m/s
  straight out of Mawas's quay (toward 296 degrees, the quay facing 297), so no way in lies before the wind and the
  raft is blown off (734 m from the quay after a minute); at Rik on seed 1 there is no wind at all (0.0 m/s, the raft
  drifting 0.3 to 0.5 m/s). Both machines laid Mawas, followed both jumps and saw each other; the raft's copies within
  4 m, the players within 5.3 m; the pennants up to 42.7 degrees apart (the limit 10; not looked into, likely the world put on another seed
  under a running game, the sea's wind on the joiner taking it a moment later).
- **The walk in Mawas stuck** at (100714, 24704), point 1,162 of 1,405 (2,256 m), in its own scene and in the world
  alike (C68 found it): a street sign's post (`CitySigns, drawn by CityHouses.Sign`, a 0.1 m pole with a collider) stood on Saval Street,
  the main street, at the corner where the street it named ended. Since C71 a sign is never laid on another street
  (`CitySigns.SignSpot`, `OnAStreet`: `SignClear` off every street's edge; the other side, then farther in, else left
  out; `CITY laid` says how many moved): Mawas 101 of the plan's 102, 22 moved, 1 left out, and the walk reaches its end dry (2,695 m, 14 of 1,671 half-seconds off the streets, none in the water; `city.mjs --walk`); Rik 106 of 106, 18 moved.
- **The fair wind and the crew's own boat (C71):** the sail-in jump brings the boat the host is aboard (`Jump`, `Aboard`;
  the raft by `Castaway.SkipTo` when aboard none) `SailInSeconds` (300 s) of its pace (`BoatPace`'s fair-weather pace: the raft
  510 m, the canoe 780; the ship's as measured on the fair wind, `ShipInTheFairWind` 3.0 m/s, 900 m: at `BoatPace`'s
  4.8 m/s she took 7.7 minutes from 1,440 m) off the quay's end on the deep bearing nearest the quay's seaward way
  (`CityApproach.Fair`), heading at it, sails set, and sets a fair wind on its quarter (`CityApproach.Quarter`, 45
  degrees off the way in, from the open sea's side) for ten minutes (`Castaway.FairWind`, `Land/CLAUDE.md`), on every
  machine. `-sail-in-ship` boards the ship first (a measure's). `visit.mjs --sail-in <theme>:<seed> [--ship] [--film]`
  sails it in by the tool's helm (the way made held at the quay, leeway allowed), lays it alongside and walks the
  player ashore. Measured (PC build, 1920x1080, the clock unhurried): Mawas on the raft 4.7, 4.6 and 4.6
  minutes from the jump to 30 m off the quay's end (the wind 6.4 m/s toward 72 degrees, 46 to 55 degrees off the way
  in), on the quay 4.8, 4.7, 4.7; Rik on the raft 5.2 each time (toward 258 degrees), on the quay 5.3; Mawas on the
  ship from 900 m 4.8, 5.1, 4.7 (from 1,440 m, at `BoatPace`'s ship pace, 7.7). The slowest frames are the city's lay a
  few seconds after the jump, while the boat is still 450 m out and more, each one frame on the main thread (`CITY
  HITCH`): Mawas the buildings drawn 2.5 to 2.6 s, the market, door paths and fronts 1.6 s (door paths 0.9, fronts
  0.5), the ground drawn 1.2 s, the plots eight frames of 0.25 to 0.4 s, the furniture, lamps and smoke 0.14 s; Rik the
  market, paths and fronts 2.4 s (door paths 1.4, fronts 0.8), the buildings drawn 2.2 s, the ground 1.1 s; after it,
  a few frames of 34 to 56 ms (the hulls, the sky, the world's sound). The film `unity/Builds/pictures/C71/mawas-sail-in.mp4`.
  The tool's helm once steered the bow at the quay and the raft slid onto the beach beside it (28 degrees of leeway);
  it now holds the way made.
- **A room by day and by night (C69, the owner: "dim room, bright by the door"):** inside a lit room's box the sky's
  light falls off from the doorway as the square of C66's fall-off (`KitIndoors.hlsl`, `KitFallsSteep`) to
  `DeepestSky` 0.025 (0.16), within `DoorReach` 1.4 m (1.9), the daylight through the doorway `DoorLight` 1.8 (0.9);
  the hearth glows by day (`FireDay` 0.9, 0.45) and by night lights what is near it (`FireReach` 0.85 m, `LampReach`
  0.75, steep, `FireEvening` 2.4, `LampNight` 3.6), so a room is not an even orange. An indoor face is drawn on rendering
  layer `KitDrawn.UnlitByLamps` (bit 1) and not the lights' layer 0, so no Unity light reaches it (the door lamps' point
  lights, 4.5 m with no shadow, lit a room's walls through them; the sun's leaks through thin kelp): its light is the
  shader's alone.
- **Poor, middling, well-off (C69):** a room's pieces are drawn in their stuff by the household's standing
  (`CityIndoorShapes.ByStanding`: a poor household's ` worn`, a well-off one's ` fine`; `WornOf`, `FineOf`, each from the look's own `CityLook.WornTint` and `FineTint` since C173, a look with none the plain default): worn bone and rye
  greyed and dulled, baleen weathered grey; fine bone oiled to honey, rye dyed red-brown, baleen new and black. The guide
  names no dye (`materials.md`): the red-brown rye is the curator's to keep or change. Mawas's poor all live in kelp
  huts; no rib house there is a poor household's.
- **The inn never locks (C69, the owner: "open all night"):** `CityDoors.At` keeps an inn shut with its cord out when
  no one works in it, open while one does; its people stay at work in it from the day's work to the evening's end
  (`DayPlanner`, `c.duskTo`), so its hearth burns and its door lamp is lit all night. Mawas, `doors.mjs --inn`: 19:00
  and 21:00 open, its keeper in, hearth 2.4, lamp 3.6; 02:00 shut, unlocked; no guests at any of the three (the inn's
  company is the people's, K36, K37).
- **The back of a deep house by day, the inn's fire with nobody in, the dye (C73, the owner: "a little lighter at the back",
  "Keep red-brown"):** a hearth's embers by day (a hearth no brighter than `KitDrawn.GlowMost`, 1: `FireDay` 0.9 and
  `FireBanked`) also glow faintly as far as the room's back (`KitIndoors.hlsl`'s `KitGlow`: `GlowShare` 0.6 of the
  hearth's brightness, falling off as C66's curve, not its square, over `GlowReach` 4.5 m; `_KitHearthGlow` through
  `IndoorLight.Reaches`); a hearth burning after dark lights only what is near it, as C69. The back third of each room
  (`doors.mjs --rooms`: the pixels whose ray from the door's picture lands in its walled rooms two thirds or more of their
  farthest from the door), mean brightness of 255 at 11:00 in Mawas, before / after: the low rib house with its back room
  11.2, 15.7, 8.5, 9.4 / 30.1, 28.3, 28.7, 28.8; the tall one with its back room 9.9, 9.7, 8.7, 8.4 / 30.9, 22.9, 21.8,
  27.1; the low one 13.5, 12.6, 12.7, 15.8 / 32.9, 31.8, 28.7, 30.7; the kelp hut's 32.6, 30.4, 33.5, 33.3 / 40.9, 39.4,
  40.0, 37.6; the shops' (no hearth) unchanged. `--glow <reach>,<share>,<most>` sets it for a picture (`0,0,0`: as before).
  **The inn with nobody in** (`CityDoors.AnyoneIn`: no one of its people or its guests at it, `CityIndoors.EmptyInn`):
  its hearth banked (`FireBanked`) and its lamp low (`LampLow` 0.9) in place of C69's evening fire all night; its door
  stays unlocked with its cord out and its door lamp lit. Mawas (`doors.mjs --inn`, pictures `inn/inn-2000.png`,
  `inn-0200.png`): 19:00 to 21:00 its keeper in, hearth 2.4, lamp 3.6; 02:00 nobody in, hearth 0.25, lamp 0.9. The guide
  names red-brown the city's one dye (`docs/design/cities/bone/materials.md`). **"Open over water"** in `CITY laid` had
  counted every building laid with no box of its own (since C59 every walled recipe's shell, and every open recipe):
  Rik's 247 of 250; it now counts only those standing in or over the water (`CityBlocks.overWater`: the wading works, a
  roof on posts over the sea, the slip), with the no-box count beside it: Mawas 4 of 329, Rik 4 of 249.
- **The quay's deck in slats (C71):** it was one box in the deck's look averaged to a flat colour (no planking seen);
  now the box is drawn dark (`CityLooks.Opening`; the pier's pale look first, whose joints barely read) and its top is laid in slats across it in the deck's look with gaps
  (`CityGround.Slats`, `SlatEvery` 0.32 m; the bone city's rib slats, the kit's worn planks elsewhere), a boardwalk too.
- **The market on level ground (C71):** the plan has no market plot; the rib bay market was laid at the plan's market
  point facing the quay with its floor level, and on Rik that point lies on a slope of about one in one (the ground
  under its footprint from 12 to 32 m): its shingle floor, carried down, stood as one grey wall 20 m high on the cliff
  behind the quay. It is now laid where the ground under it falls least within the market's radius, clear of the plan's
  buildings and the sea (`CityMarketPlace.MarketPlace`, kept at the plan's point where it falls no more than
  `MarketLevelEnough`, 1.5 m), its floor, square and the pieces round it with it (`marketAt`); `CITY laid` says how far
  and how much it falls. Rik: 26 m off the plan's point, falling 3.3 m (19.7 there). Mawas's falls 0.5 m at the plan's point and stays there.
- **Two machines:** each lays the city from the same seed when its own view raises the island; the people need nothing
  sent. The doors are the host's (C64): a push or a swing names a doorway by its number only, so it is lost on a machine
  whose city is not laid (the host's too: a joiner's push at the city while the host is away from it goes nowhere), and a
  hand's swing is forgotten when the city is let go (the people's day sets every door again on the next lay). The raft
  at the quay is the host's: `CityBoats.LayRaft` lays it on the host alone and ends with the boat's jump, so a joiner's
  copy snaps with it (B423, `CityBoatsTests`).
  **Since C80** a push names its city too (`CityScene.Centre`, `Shared.Send.Door(city, ...)`): a machine whose doors
  there are not made (its city not laid, or laid but its doors not yet made) keeps the swing (`Doors/KeptDoors`, plain:
  the last swing of a doorway by its city, `KeptDoorsTests`; `CityDoorsTold.Kept`, `CityDoorsTold.Asked`, `Kept.Shown`), the
  host tells the other machines as it would, and once that city's doors are made there it takes them
  (`CityIndoorsShown.TakeKept`, `CITY DOOR n open, as swung while ...`), so a joiner's push reaches a host who is
  elsewhere and holds until the day next changes that door, as any hand's swing. `make/net.mjs <folder> 620 local
  cityaway` (`CityDoorsTwo`'s `-city-doors-away`): after citytwo's ten rounds the host is carried 6 km off the quay's end
  until its city is let go, the joiner pushes ten more home doors, the host comes back, and both say those doors
  (`reports.cityAway`).
  Since B453 the host tells every swing its laid city holds again every 5 s (`CityIndoorsShown.SwungToldAgainEvery`,
  taken quietly where it changes nothing, `CityIndoors.HeldAs`), so one who joins late, or lays the city again after
  sailing off, has the host's held doors within seconds; and a machine that lets its city go keeps its swings by the city
  in `CityDoorsTold.Kept` and takes them back when it lays it again. `make/net.mjs <folder> 260 local citylate`
  (`Net/Runs/NetCityLateTest`, the city's own scene): the host pushes five home doors alone, the joiner joins 2 minutes
  later, and the two machines' `CITY DOORS` hashes must agree from 6 s after the joiner's doors are made
  (`reports.doorsAgreeFrom`); `... 700 local cityawayjoiner` is cityaway with the joiner carried off instead
  (`-city-doors-away-joiner`, the joiner 90 s late). At B453 it, citytwo and cityaway stopped short on develop: a joiner
  that starts with the host is dropped as it joins (`ClosedByRemote`), and joining later, round 2 finds no two shut and
  unlocked home doors left.
- **Moored at the quay (C75, C81):** once a city laid in the world is laid, `CitiesInWorld.LayPosts` puts a `Bollard` on
  each of its drawn bollards (`CityFurniture.placed` of kind `bollard`, its head `PostHead` 0.85 m over what lies under
  it), numbered from `Bollard.FirstNumbered` (10,000) in that order, so a city laid or let go never moves the village's
  numbers and every machine that lays the city names a post alike. A painter is made fast to them as at the village's
  dock (`Sailor.FindPost`). Every city's posts count from 10,000, so over the network a numbered post is named by its
  number and its place (B452: `AskMoor`'s and `NetBoat`'s `moorAt` carry its head, `Bollard.At(index, top)` takes the one of
  that number within `SamePostWithin` 2 m); a machine without that city laid keeps a stand-in post at the place
  (`standIn`, logged `POST ... kept by its place`), so a friend's tie at a city the host is not at is neither dropped
  nor made to another city's post 30 km off. `QuayPostByPlaceTests`; two players: `node tools/make/net.mjs <folder> 120
  local quaytie` (`Net/Runs/NetQuayTieTest`). Since C81 the plan's bollards on the quay (its six on the quay's middle line, 4 m from either
  edge, out of a painter's 6 m reach from a boat alongside; the sixth at the quay's very end, its ray past the deck
  finding the sea bed 5.5 m under) are laid instead at both edges, `BollardIn` (0.35 m) in from each, on the deck
  (`QuayBollards`, `OnTheQuay`): at `BollardFirst` (1.5 m) from its landward end, in each gap of its kerb, and at its
  end where `BollardEndRoom` (0.5 m) is left past the last kerb piece; none past its end. A bollard whose ground lies
  under `BollardOverSea` (0.1 m) over the sea is left out (`underSea`). The kerb-gap posts (C75's `KerbGaps`) went: a
  bollard stands in each gap. Mawas: 18 bollards, 10 on the quay (at 1.5, 9.6, 15.8, 22.0 and 28.2 m along, 0.35 m in
  from each edge, 1.50 m over the sea), 8 at its quay landings 0.61 to 1.25 m over the sea, one left out (0.05 m under);
  Rik: 19, 10 on the quay as Mawas's (the first on its seaward edge slid to 7.5 m along, off a way), 9 at its landings 0.97
  to 13.12 m over the sea (two on its cliffs' tops, 7.87 and 13.12 m, out of any boat's reach). Since C82 (the user:
  "Leave them out") a bollard whose ground stands more than `BollardHighest` (2 m) over the sea is left out too
  (`outOfReach`, said in `CITY street furniture`).
  **Saved and loaded there:** save version 24 (`../Play/CLAUDE.md`). `tools/measure/city/stay.mjs <folder> [--ship]
  [--film]` (`CityStay`, with `-sail-in-save` and then `-sail-in-loaded <folder>`): sailed in, made fast (a boat laid
  along the quay only as far as brings her bow within the painter's easy reach of the nearest post: the ship 7.7 m, 10.2
  before), ashore, walked to the market (from the quay's middle line, by the route, then into the market by its aisle's
  open end, `CityBlocks.MarketWayIn`, leaving out the route's points inside it, `InMarket`), saved, quit, started again
  and loaded; how far the boat and the player are from where they were saved, the tie, at the load and 10 s after
  (`CITY STAY`). C81: the raft's and the ship's walks reach 1.6 m from the market's middle (6.7 m and 28 m out before:
  the route ended at the market's node among its stalls; the ship's walk began beside the quay's landward end, on the
  earth, blocked by a pile of the deck standing out of it). **Saved and loaded there:** save
  version 24 (`../Play/CLAUDE.md`). `tools/measure/city/stay.mjs <folder> [--ship] [--film]` (`CityStay`, with
  `-sail-in-save` and then `-sail-in-loaded <folder>`): sailed in, made fast, ashore, walked to the market, saved,
  quit, started again and loaded; how far the boat and the player are from where they were saved, the tie, at the load
  and 10 s after (`CITY STAY`).
- **Two players at the city (C77):** the host's generated-islands switch and islands' seed go to every crew machine
  (`NetWorld`'s `islands`, through `Shared.IslandsHere` and `Shared.IslandsFollow`, which `CitiesInWorld` sets), and a
  crew machine started without them switches to the host's (`MadeIslandsInPlay.Switch`, `CitiesInWorld.FollowTheHost`;
  `ISLANDS made by the island maker, as the host has them`), so a joiner sees the host's world without `-made-islands`
  or `-sail-in`. The switch is a new source (`IslandWorld.Sources`, `IslandPlan.Sources`), and on one the raised
  islands (`Islands`) and the far shapes (`FarShapes`) drop what they had for the old and ask again at once (#1397: before,
  the joiner's old islands stayed drawn and solid until sailed tens of kilometres off). Each city laid logs its plan's hash (`CITY plan of ...: hash`, `CitiesInWorld.PlanHash`).
  `make/net.mjs <folder> 330 local citytwo` (`CityDoorsTwo`, `-city-doors-two`): the host alone started with the
  generated islands and the sail-in to Mawas; at the city each pushes ten home doors by hand, ten rounds, and both say
  what they see of all twenty (`reports.cityTwo`).
- **Laid with no long frame (C78, C79; C76's split):** laying a city took one long frame a part on the main thread
  (Mawas: the buildings drawn 2.5 s, the market, door paths and fronts 1.5 s, the ground 1.1 s, the plots eight frames of
  0.36 s). Now:
  - **Its sums on a worker (C78, `CitySums`):** once its island is made (C79: not once it is raised) every sum that
    touches no Unity object runs on a worker in the order the lay took them before, so the same plan lays the same
    city: the paving (streets, squares, door quays, open ground), the plots' buildings, the market and its floor, the door
    paths, the fronts, the buildings' tiles and their vertices (`CityHouses.TilesOf`: since C79 the tiles side by side,
    each kit's recipe in one tile only and its leaves never read there), the signs' spots (`CitySigns.SignSpots`), the
    furniture and its tiles, the bone cobbles' pixels (`CityGround.CobblesWorked`, alongside the rest, handed over by
    `CityGround.Worked`), and the ground's skins cut into 64 m tiles with their normals summed (`CityGround.CutUp`,
    C79). The island's ground is read through its own locked tiles (`MadeGround`). `CITY sums on a worker` says what each
    part took (`GameClock.WorkerSeconds`). The ground is drawn once at the end (before C78 the square's skin was drawn
    twice: once before the market's floor was added to it).
  - **Its island stands (#1818):** the city waits for its own island's ground, drawn and solid (`RaisedIsland.Stands`), in its own scene as
    in the world; never for `Islands.Ready`, which also waits for the fine rock, plants and stones near the eye (14 s on the giant's
    island, which nothing of a city stands on). What measures a city's scene waits for those itself (`CityWalkAsked`).
  - **Made a few a frame (C79):** once the island is raised the meshes, colliders and objects are made as jobs within
    `LayingPace` (2 ms since #1647, 4 when measured below) a frame (`GameClock.RealSeconds`; at least one a frame), in phases, each nearest the eye first:
    the ground's tiles, the quay, the waterfront and each building tile's far shape (its LOD the far mesh alone, which
    stands in until the near parts are made); then the near meshes (a tile's near renderers turned on and its two LODs
    set once its last is made); then the shells' and blocks' box colliders, the walked-into buildings' solid meshes (a
    tile at a time, their colliders baked on a worker, `Physics.BakeMesh` with `Cooking`, and given to their
    `MeshCollider`s as each bake ends), the street signs (their letters drawn into the font's texture when the cities
    start, `CityHouses.WarmLetters`: the first sign's rebuild took 18.6 ms in one job), the furniture's tiles, the inn's
    lamps and the smoke. `CITY made a few a frame` says the jobs, the frames, the time and the longest job. A load at
    the city (`PauseMenu.AtTheCity` sets `CitiesInWorld.Waited`) makes them within `LayingPace.DarkMs` (50 ms), and the city's own
    scene within `AwaitedMs` (33 ms) until it stands (#1818): there the player waits on the quay and sees it come; no dark covers it. Chalk on
    the Mac: 42 s at 2 ms, 7.5 at 8, 4.2 at 16, 2.8 at 33, 2.4 at 50, 2.2 at 100. **Never make them in another order:** a painted mesh holds
    its paint's place in a sheet handed out as first asked, so its numbers change with the order; and nothing of a city in the world is drawn before all of it is laid.
  - **Measured (PC build, 1920x1080, `measure/city/visit.mjs --sail-in`, three runs each unless said):** the lay's
    longest frame, before / after C78 alone / after C79: Mawas 2,505 to 2,581 ms (the buildings drawn) / 224 ms (the
    buildings drawn, one run) / the city's longest job 7.2 to 7.4 ms; Rik 2,402 to 2,425 ms (the market, paths and
    fronts) / 185 ms / 4.1 to 4.6 ms. The plan's hash the same throughout (Mawas 1f89f973, Rik 6b92473c). The sums on
    the worker 8.4 s (C78) and 4.9 s (Mawas) and 5.3 s (Rik) since C79; the making 2,784 jobs and 108 baked colliders on
    Mawas over 49 frames (0.4 s unhurried, 0.7 hurried), 2,939 and 122 on Rik over 47 frames. The city laid 7.7 to 8.0 s
    after its island was raised before, 5.3 to 5.6 after (Rik 7.9, 5.7 to 6.0). With `--hurry` (the player seated: the
    hurry eases to 4 times as land nears, so the sail-in from 510 m off never reaches 8) the slowest frame on the way
    36.8, 45.6 and 38.2 ms at Mawas and 58.7, 45.6 and 40.4 at Rik, each the game's own at four times (the hulls'
    physics, the sea's remembered waves, the hurry's own check), none the city's; unhurried the slowest arriving 24.9 ms
    at Mawas (the sky and the world's sound) and 36.0 at Rik (the sky 17.5 ms), the frames over 16.6 ms from the raise to
    the city laid 7 and 8 (17 and 18 before). Pictures from the quay before and after,
    `unity/Builds/C79/quay-before-after.jpg` (not in git): the city the same.

## Its lit windows (F53; the user, 2026-11-30: "Lamps and lit windows")

- **The window parts** (`KitRecipe.windows`, `r.Window`): every wall opening with a sill (`KitParts.Wall`: the baleen
  maker's slits, the bone store's windows, every other city's windows), the bone city's loft door
  (`BoneCityHouses.LoftDoor`) and, for a lived-in house or hump (`EndPlates` with its roof's rise), panes behind the baleen
  plates of both its ends (`StripsLit`: between the plates and the rye mat, 0.45 to 2 m up, never across the doorway),
  so the guide's "light coming through in strips" shows. Not drawn by `KitMesh`; the kelp hut has none (the guide gives
  it none: its light is its door lamp).
- **When a window is lit** (`CityWindows`, core): after dark (17.6 to 6.4, as `CityLamps`), each house from its own
  time over the first 0.8 h (`LightsFrom`, by its seed). Near, by who is in, read from its first doorway as the
  room's hearth is (`CityRoomsLit.Burning`): someone awake, lit; asleep, the embers of about one house in three
  (`EmbersSeen`, `AsleepGlow`); nobody in, dark. So at dusk the households at the rib hall leave their houses dark. A
  building with windows and no doorway takes the far rule.
- **Drawn** (`City/Game/CityWindowsShown`, begun by `CityIndoorsShown` once its doors are made): every pane in one mesh
  (`Boat/City Windows`: added warm over what is behind, faded out from 300 to 500 m) and a point a building at its
  front window (`Boat/Far Lights`, fading in over the same 300 to 500 m), each building's colour set every 0.5 s of the
  game's clock and sent only when one changed. Mawas: 203 buildings with window parts, 2,000 panes, 24,406 triangles
  in two draws.
- **On the skyline** (`CitySkyline.Windows`): the homes gathered a point a 16 m square, each lit from its seed's
  `FarFrom` to its bedtime (`FarUntil`: 21 to 23.6 h, about one in twelve all night) by the material's `_Hour`
  (`FarLights.shader`'s hours in `TEXCOORD1`; a lamp carries none). They take the far bar's triangles before the walls
  while 0.6 of the plain buildings keep theirs (`WallsKept`). Rik: 198 window points beside its 75 lamps, 237 buildings
  with walls (248 before).
- `-no-windows` leaves the layer out near and on the skyline (before and after). `stand.mjs --hour <h> [--no-windows]`
  times it at night (`-city-stand-hour`); `visit.mjs --at bone:13 --night <h>` takes Mawas from the sea at 1, 5 and
  10 km at that hour, the sky held fair (`-city-visit-night`).
- Seen (Mac, Editor and release build): Mawas at 19:30 has 97 of its 203 lit (half its households at the rib hall),
  at 21:00 121, at midnight 70 (most of those embers); from the sea the laid city's houses a row of warm dots at
  1 km, the skyline a band of lights at 5 and 10 km (196 window points beside its lamps). A build at 2560x1440 at
  21:00 (`stand.mjs --hour 21`, one run each), off and on: the main street 31.2 and 31.1 ms, the sea 300 m off 36.6
  and 36.6, the market 22.3 and 22.2. Pictures `unity/Builds/pictures/F53/` (not in git).

## Its lamp posts and glows at night (F55; the user, 2026-11-30 and 2026-12-01)

- **The lamp posts** (the user: the near city lights its lamp posts, so the skyline's lights hand over to real ones):
  `Scene/CityLamps.LayPosts` draws the flame of every lamp post the plan lays (Mawas: 74) in one mesh (`Boat/City
  Windows`, added warm, faded out from `FadesFrom` 300 to `GoneBy` 500 m as the lit windows' panes are) and every lamp
  post, inn lamp and inn fire a point where the skyline puts it (`Boat/Far Lights`, `CitySkyline.LightOver` over the
  ground, its colour, fading in over the same 300 to 500 m), both lit by `CityNight.LitBy` (the city's night, on
  over `ComesOnOver`; C111: its hours its people's day's, `CityDay.lit`, its colours its night look's, `CityNights`). Only the `PostLights` (4) posts nearest the eye within
  `PostLightWithin` (45 m) have a real light (`PostRange` 11 m), moved every `PostsEvery`. Two draws.
- **The glows** (`KitRecipe.glows`, drawn by `CityWindowsShown` in the windows' mesh, so no new draw): a rib house's
  kelp sides (`BoneCityHouses.SidesLit`: thin panes just outside the lowest courses of its kelp, both sides, `SidesLow` 0.45
  to `SidesTop` 2 m, clear of a side-on house's doors) at `CityWindows.SidesBright` of a window at their foot, fading up
  them (`CityWindowsShown.SideWeight`); a kelp hut's smoke hole, a small cone over its point, at `HoleBright`. Lit by
  `CityWindows.Glow`: someone awake, full; all asleep, `GlowAsleep` only in the third of houses whose windows keep
  their embers (`EmbersKept`; the user, 2026-12-01: "One in three for all"), the rest dark, windows, sides and smoke
  hole; nobody, dark. The side glow is `SidesBright` 0.07 (the user: "Softer"). While someone is awake in a hut within `WispsWithin` (150 m) a lit wisp rises from its smoke
  hole: one particle system for the city, emitted by hand, `Boat/Smoke` with `_Glow` 1 (its colour unlit), warm at the
  hole, dark above. Mawas: 319 buildings with windows or glows, 74 smoke holes, 20,980 triangles of glows.
- `-no-night-lights` (`CityLamps.NightShown`, settable in play for pictures) leaves the posts dark and the glows and
  wisps out; the windows stay (`-no-windows`).
- Seen (Mac Editor, Mawas, the sky held fair and the hour held; `unity/Builds/pictures/F55/`, not in git, `sheet.png`):
  the main street at 21:00 with its posts lit (2 of the 4 real lights in use there), a rib house side-on at 19:30
  glowing softly up its kelp sides, a kelp hut at 19:30 (its point lit, its wisp rising) and at midnight (one of the two keeps a faint ember, the other dark; Mawas 113 buildings glowing at midnight,
  295 before the one-in-three rule), and Mawas from the sea 1 km at 21:00 (the waterfront's posts a line of points), each with
  `CityLamps.NightShown` on and off. Frame times in a build at 2560x1440, 21:00 (`stand.mjs --hour 21
  [--no-night-lights]`, one run each), off and on: the main street 32.2 and 32.6 ms, the sea 300 m off 37.1 and 37.2.

## Its frames and two players (C40, Mac builds)

- **Measured by the build itself** (`CityWalk`, a measurer): `-city -city-stand` stands on the main street and 300 m off
  the quay's end; `-city-sail` carries the raft once round the island 200 m off its ground at 12 m/s; `-city-walk` walks
  the route. `CityScene` logs every frame over 33 ms with its dearest parts and whether the collector ran (`CITY HITCH`).
- **Mended:** the home, wreck and forest plans were kept for one seed (`IslandPlan`), so a scene on seed 13 with
  something asking for seed 1 made them again about every 1.4 s (200 ms frames); the city now sets the sky's seed
  with the islands'; the raft and the player are laid off the city when the scene is built (no 100 km move at the
  start).
- **At 1280x720:** standing on the main street the worst frame 26 ms (435 before); 300 m off 24 ms at 62 fps before
  C41's fills, a run of 50 to 100 ms frames after (our parts about 20 ms each, the hulls' physics catching up);
  sailing round, 7.6 km, the middle 14.3 ms, the 99th percentile 25 ms, 180 frames over 33 ms led by the hulls'
  physics (about 15 ms), one of 988 ms outside our code. Not yet held: 16.6 ms is the PC's bar; this Mac's graphics
  card keeps most frames just over it at 2560x1440.
- **Since C43 (1280x720, Mac build):** the city's scene leaves out the boats it has no use for, as the world's start
  does (`CityBoats.LeaveOut`, through `CityFaces.Boats`: the motor canoe), and a stowed boat stills every hull under it (`Boat.Stow`: the stowed
  canoe's outrigger float stepped), so one hull steps (the raft's; three before): the hulls' physics 3.4 to 1.3 ms a
  frame, our own code on the main street 9.2 to 6.4 ms a frame (`CITY STAND <place>'s costs`, `Cost.Report`). Standing
  on the main street the middle 19.0 ms, the worst 27.2 (the rest of the frame is this Mac's drawing); 300 m off the
  middle 16.4, the worst 22.9; sailing round (7.6 km) the middle 14.9 ms, the 99th percentile 22.7, the worst 55.6 (988
  before), 3 frames over 33 ms (180 before; `CITY SAIL costs`). Left: the sea's remembered waves (`Sea.Remember`, once a
  second, about 14 ms in one frame and 164 ms the first time, at 10 s: the sky's past weather at 10 lags, cold), a
  `Boat.LateUpdate` of 51 ms once while the raft is carried round, and the arrival's 208 ms frame (our code about 10 ms of
  it; the rest outside our code, likely the city's meshes drawn for the first time).
- **Since C40's Mac half (2026-12-20, Mac build at 1280x720, `stand.mjs --hitches`, `--heap`):** the scene kept the
  worker's whole `CitySums` once its meshes were made, so the managed heap stood at about 870 MB live in the city (172
  MB with its island raised); it lets it go now: 213 MB live standing on the main street (Mono's heap 304 MB, 1 GB
  before). Our own code on the main street 3.5 ms a frame (`Cost`'s whole now counts a part inside another once; it read
  12.5 with the sky's region counted twice and its bake still on the main thread before B488). The stand says each
  place's garbage a frame (the managed heap's growth over frames with no collection; the main street 41 KB, 3
  collections in 20 s, a whole collection 15 to 17 ms however large the heap) and `--heap` the live heap at each step
  (`CITY HEAP`, collecting each time). No frame over 61 ms in the stand, which is about the sea's first mix waiting for
  the plan; the laying's `Lay buildings drawn` 36 to 43 ms. Left for the PC: three quiet rounds against 16.6 ms, the
  build for the user; the arrival's hulls and people are B529's.
- **Since C40's garbage and laying (2026-12-22, the same stand, two runs):** the stand's costs list each part's garbage
  a frame (`Cost.WeighsGarbage`, the most first) and `CITY the longest jobs` the laying's five longest, each saying what
  it made. The people, doors and windows asked who is seen and each person's fair day with a new set, list, `DaySky`
  and key each call (`CityCrowd.Seen`, `Folk.Day`); they keep them now: the main street's garbage 41 to 8 KB a frame,
  0 or 1 collections in 20 s. A paint's first skin read its texture's mean back with `ReadPixels`, waiting on the
  graphics card 15 to 38 ms; `KitDrawn.WarmLooks` asks them all by `AsyncGPUReadback` as the cities start: the
  laying's longest job 4.7 ms. The live heap after a whole collection is 217 to 465 MB from run to run on the same
  build (Mono's collector is conservative and keeps more or less of the let-go sums).
- **Two players** (`make/net.mjs <folder> 90 local city`): both started with `-city`, the host hosts and the guest joins
  in the city's scene, each sees two players, both stand on the quay, the boats' copies within 0.93 m. Walking to the
  same street (`make/net.mjs <folder> 260 local citywalk`, `-city-walk-street`): both walk the route's first 300 m from
  the quay and reach Zen Street, each seen by the other 0.00 m from where it stands, 0.10 m apart; the copies of the
  boats within 0.56 m and of the players within 0.49 m.

- C42 (Mac, Editor, the measurer's own run): Mawas's plan in play has 223 streets, 327 plots, one square (its market,
  paved, one area of one), the spine slip from its head 1.9 m up to its foot 3.2 m under (3.2 m of water there by
  the plan in Mono's sums; the core's study says 4.0), 611 m of way out; its shed and cradle (16 keel blocks, 12
  shores) drawn; the ship laid off its ways with 3.5 m of water under her at the shallowest; one door's quay paved (the
  fish landing's).
- C43 (Mac, Editor): metres of street with the middle's ground under the plan's line as drawn 437 before (410 at C41's
  tip), 0 after; 26 m of quay built solid; the walk reaches its end dry (2,894 m, 13 of 1,813 half-seconds off the
  streets, none in the water); pictures of Mora Lane by its quay wall and the main street by the water before and after
  (`unity/Builds/pictures/C43-sheet.png`; `city.mjs --only mora-lane,main-by-water`).

## Its terrace stairs (C91, the user's picks: look C, "switchback down the face", "rib rail on high landings")

Each plan stair (`CityPlan.stairs`: a street's end at a terrace's top and the foot of its drop) is laid as a switchback
of the bone guide's vertebra stair (`IslandMaker/City/TerraceFlights`, core-tested in `TerraceFlightsTests`; play's half
`Look/CityStairs`, summed in `CitySums`): a head landing at the street's end, flights of two flat vertebrae a step on a
spine of tall ones (`BoneCityStairs.Flight`: 0.3 m rise, 0.55 m tread, at most 18 steps, so 5.4 m over 9.9 m a flight), each
turning back on a vertebra landing (`BoneCityStairs.Landing`, 3 m deep) one lane (3.2 m) farther out, the steps shared evenly so
the last flight ends at the foot's height; a rib arch over the first head, a fan and two bone bollards at the last foot,
a rib rail on the outer side of any flight or landing more than 2 m over the ground. Four layouts are tried (along the
face either way, or straight off the edge with the lanes to either side) and the best kept. The head stands at the drawn
ground's rim at the street's end (the highest ground under the head landing, `TerraceFlights.Rim`) where that lies under
the plan's top (Perinen's was 0.9 m under); laid at the street's end alone, Perinen's lay 0.2 m under its terrace's rim
and a walker coming up stopped at that ledge (the feet climb no ledge, only a slope). Where the street's ground before
it is lower, a ramp collider (`Landing.ramp`) rises from the street to the landing's floor. Its collider: a ramp along
each flight (28.6 degrees, no kerbs: kerbs along a ramp stopped the walker at its head) and a floor under each landing,
kerbed 1.1 m high round its edges but for a gap at each way in (`CityBlocks.held`). The way a walker takes
(`Way.way`) runs in line off each flight onto its landing's middle, along the landing and in line onto the next flight,
never to a landing's middle: Rik's Kame Rib turns on a 20 m landing between flights 17 m apart, and a walk to its middle
left the flight by its side, onto the floor outside the kerb (down) or into the gap beside the ramp, 5 m to the ground
(up). A walk follows the way to within `WayReach` (0.5 m) of each point (`CityWalk.reach`): the city walker's 1.6 m is
more than a head landing off the edge is deep (1.4 m), so it turned off the flight before its end. The landings are
carried down to the ground under them (`TerraceFlights.CarryDown`, as `KitOnGround.CarryDown`), but a landing's support
that would stand on or across a face (the ground under its foot, or within `FaceReach`, 1 m, of it, falling more than
`FaceDrop`, 1.5 m: steeper than about 56 degrees) is left out: under Perinen's head landing, over a 65 degree face, they
reached the ground (measured against the island's collider and the drawn mesh) but read as columns hanging in the air. Walked in play
(C91, both ways): Perinen's Mapatar Rib and Rik's Kame Rib.

**Drawn by the city's kit (C137, the user, seeing C119's stills of Tonos: "Draw real flights"):** `Look/CityStairs`
draws each laid stair as its kit's stair (`KitStair`, `KitCity.stair`; `unity/docs/building-kit.md`): bone's vertebra
stair as above, on the drawn ground; chalk's of flint with chalk treads and chalk-block edges, cut into the bank: the very
flights the plan laid and cut the drawn ground under (`CityStair.laid`, `StairBed`), each plan step drawn as two of
0.15 m over 0.275 m, cheek walls down each side to under the ground, landings as flint blocks under chalk slabs with
parapets where the plan kerbs them, the colliders the same ramp and floors (a walker's feet ride the ramp, which passes
through every tread's middle, so they are never more than half a drawn riser, 0.075 m, off the tread under them). Tonos
(seed 6) on C137: its 5 stairs drawn, 7 flights, 7 landings, 154 drawn treads; walked down and up each in play (the feet
-0.07 to +0.07 m off the tread under them going up). **Not clean yet:** the first one or two drawn treads at a flight's
foot where the ground rises beside it (Tonos's Rava Lane 0.13 m, Ran's Woki Street 0.54 m; 2 of 154 and 5 of 320): the
drawn ground's grid (3 to 4 m) cannot make the corner where flat ground meets the foot, and cutting deep enough there
would sink the flight's lower half in a hollow. Ran's Nihol Lane (seed 4, its only waterfront terrace stair) is drawn
but its street's own paving runs down past it and its foot stands 0.9 m over the ground (a 2.3 m ramp meets it): walked
down and up.

**When a stair fits (the rules the plan must meet; play lays only a stair that fits, `TerraceFlights.Way.Fits`):**

- **The foot on land or a quay:** the ground where the last flight ends is above the sea's line and within 1 m of the
  foot's height (`FootOffMost`). A foot over water, or on a cliff face with nothing at its height, never fits.
- **No tread buried:** no tread more than 0.15 m under the ground (`Buried`).
- **Height above the ground:** no tread more than 6 m over the ground under it (`ProudMost`); over 2 m it is railed.
- **The largest drop:** on a sheer face, 6 m (the first flight starts at the top and stands over the ground at the foot).
  A higher drop fits only where the ground under the stair falls with it: a slope no steeper than the stair (0.3 in 0.55)
  or terraces no more than 6 m high, so each flight has ground within 6 m under it.
- **The run and the room per drop:** a drop of D m takes N = D / 0.3 steps (rounded) in ceil(N / 18) flights. Along the
  face it needs about 1.5 + 0.55 x min(N, 18) + 3 m (14.4 m for any drop over 5.4 m), and out from the face 3.2 m a
  flight (3.2 m for up to 5.4 m, 6.4 m for up to 10.8 m, 9.6 m for up to 16.2 m, 12.8 m for up to 21.6 m), all of it
  land at the heights above, clear of buildings and other streets. Laid straight off the edge, the same footprint turned:
  0.55 m of run per 0.3 m of drop down the street's line (9.9 m a flight), 3.2 m of width a flight beside it.

**Seen against the plans at C91** (`TerraceFlightsCityTests`, the ground as the core lays it): Woval (seed 9) fits none of
its 8: its ribs end on sea cliffs, the ground beside and under each foot is the sea (-1 to -30 m), so every layout stands
20 to 28 m over the water and most feet end 5 to 23 m in the air (C100 moves them). Perinen (seed 3) fits its one
(Zenepal Rib, 7 m). Rik (seed 1) fits Kame Rib (7.2 m); Totaner Rib (8.5 m) stands 8.2 m over the ground, Nith Rib (19 m)
16.9 m and Ralis Rib (15 m) 20.8 m with its foot 8 m off the ground.

## Not yet

- Each building's own design (its kit recipe) in the cities but bone's (`CityBlocks.FromRecipe` names every type drawn from one); every frame under 16.6 ms (the hulls' physics, the sea's frame as the
  island is made, the 40 to 90 ms frames as it is raised and laid)
  (C40); the city laid in the world is C68's (above), with its island maker's islands on only.
