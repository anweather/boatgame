# The building kit (B223, D18)

Every built thing in the world is put together from one kit: a few **looks** (materials) and a few **parts**
(shapes), with each island's people's **theme** a tint over the looks. A structure is a recipe of parts; it never
makes a material of its own. Glossary: building kit.

## Where it is

- `Scripts/Materials/KitPalette.cs` (plain, in the core; in the material library since M01, `Assets/Boat/Scripts/Materials/CLAUDE.md`: each look's colour, gloss, painting, strips and plank length is its substance's swatch, `KitPalette.SwatchOf(look)`, which the scene part reads): `KitLook` (WornPlank, FreshPlank, Log, Pole, Rope, Thatch,
  Mat, Stone, Cloth, Sealed, Opening, Sail, Resin, Flax, Shell, Earth, Tarred: a hull's dark red-brown planks, B302; Adzed: wood
  dressed with an adze, C176; Fish, M10), `KitTheme` (Home, Forest), `KitPalette.Tint` (a theme's tint for a look; Home is the look as
  painted), `KitPalette.Of` (a colour for a look, theme and wetness), `TideLine` (0.35 m: below it wood is wet and
  dark, `WetBy`). `KitTests` (core); `SwatchTests` (core) holds every look's numbers to those the scene part wrote before.
- `Scripts/Land/BuildingKit.cs` (the scene's "Building kit", made by `Land/Editor/BuildingKitPart`, R02): its looks are the
  material library's (`MaterialFaces`, M02, laid by `MaterialLibraryPart`), one painted material a look (Dock planks, Dock boards, Village bark, Kit pole, Coir rope, Thatch, Reed wall, Hearth stone,
  Kit cloth (both sides drawn), Sealed wood, Doorway, Kit sail (the cloth's colour and weave on the sail's own
  shader), Kit resin, Kit flax, Kit shell, Trodden earth (the clearing's too), Tarred planks, Adzed wood, Kit fish); `For(look, theme, wet)` gives the look's material, a theme's or a wet one made once and kept (`Made`
  lists every material the kit has given).
- `Scripts/Land/DockDeck.cs` (plain, in the core): a plank's box whose faces take one strip of
  `Paint.DockPlanks` (16 planks, each its own tone and grain, worn pale down its middle and green at its ends), and a
  decking of planks with a finger's gap between and ragged ends. `DockDeckTests` (core).

- **A plank takes one strip of its look's painting along its length** (B302): the wooden looks are painted as planks
  side by side, `KitPalette.Strips(look)` of them across the texture (Dock planks and Tarred planks 16, Dock boards 5,
  Kit pole and Sealed wood 3), each plank's grain running along u, with dark seams between them (and, on Tarred
  planks, at its butts: `Paint.HullPlanks`); a part laid as a plank maps v to its own strip and u to its length in
  `KitPalette.PlankLength(look)` (6 m or 3 m), as the dock's deck does (`DockDeck.Plank`) and the ship's planks do
  (`ShipMesh`). Laid by the metre instead (the ship before B302), a face showed every strip once a metre, and from
  tens of metres the stripes averaged to one flat brown.

## Its own material (X15, the user: "our own material for built things")

Every look but the sail is drawn with `Boat/Kit` (`Scripts/Materials/Shaders/Kit.shader`, the material library's since M02), URP's Lit copied whole (its properties and
passes, the comments taken out) with the forward pass's fragment our own (`KitPatches.hlsl`'s `KitPassFragment`,
URP's `LitPassFragment` with one call): before the lighting the surface is changed by the patches of the thing it is
drawn on (`ApplyKitPatches`): darker and glossier where wet, brown where scorched, black where charred, dark with
an orange glow in the wood's grain where it burns (brightest where the base texture is darkest, the plank gaps), cut
away where it has burnt through. The patches come as globals (one thing at a time: the ship for now), set only by
`Materials/KitPatches` (`Show`, `Hide`, `Holes`; the cells made and sent by the land's `KitPatchCells`): a 3D render texture in the thing's own frame, a cell each 25 cm (r wet, g scorched
to charred, b burning, a a patch there or 0.5 burnt through; whether a patch is there from its own cell, the rest
blended between cells), the matrix from the world into its box and the flicker's time on the game clock. Outside the
box, in an empty cell or with nothing shown it is drawn as Lit draws it: on the Mac (X15) the 24 golden views with the
kit on Lit and on `Boat/Kit` agreed, none moved (`unity/Builds/pictures/X15/golden-before-lit.jpg`,
`golden-after-kit.jpg`). The builder makes the looks with `SceneKit.Kit()` (`MaterialLibraryPart`) and turns their motion
vectors pass off as URP's Lit editor does; the kit carries the cells' compute shader (`BuildingKit.patchCells`,
`Scripts/Land/Shaders/PatchCells.compute`: `Clear`, and `Scatter`, which writes only the cells that changed).

## The parts (`BuildingKit`, static; world positions, a parent to hang them on)

| Part | What it makes |
|---|---|
| `Post(parent, foot, top, thick, theme, look)` | a round post (Log), with a wet sleeve from its foot to the tide line, `WetSleeve` (1.07) times as thick, laid in the post's own frame so it is scaled once (B304: it was scaled by the post's size twice, a thin dark pole over every post; `KitPostTests`) |
| `Beam(parent, from, to, thick, theme, look, name)` | a round beam or bearer between two points |
| `Lashing(parent, at, along, round, theme)` | a band of coir rope round a piece where another crosses it |
| `Plank(parent, at, turn, length, wide, thick, strip, theme)` | one plank (WornPlank), its strip of the painted planks |
| `Decking(parent, walkWidth, walkLength, headWidth, headDepth, seed, theme)` | a dock's deck: the walk's planks across it, the head's along it |
| `LongPitch(parent, at, halfLong, halfAcross, rise, turn)` | a long thatched roof along a ridge (C149's long houses), drawn with the other roofs |
| `Pitch(parent, at, size, turn, round, theme)` | a thatched roof, round (a hut's) or four-sided (a shelter's): seven courses of grass (C149, roofs-r1), each course's foot stood out from the one under it (`Lip`) with its butt ends darker, the low courses and patches greyed by weather, the eave's edge raggedest and its strands longest, strands of different lengths hanging past it with gaps between (`ThatchShape`, core), the fringe stirring in the wind; every roof drawn at once by the kit with the forest trees' shader (`BuildingKit.LateUpdate`, within 600 m; with the village's stand-ins, F50, frayed to 600 m and a plain cone, `ThatchShape.Plain`, to 2.5 km, cross-faded by a dither band given by `BandRoofs`) |
| `Panel(parent, at, size, turn, theme, look)` | a woven wall panel (Mat) |
| `Footing(parent, at, reach, stones, seed, theme, size)` | a ring of stones a post stands in, or a hearth's ring (`size` times a footing's stone) |
| `Floor(parent, at, reach, high, theme, look)` | a round floor (trodden Earth), a hut's, a step up |
| `Tub(parent, at, wide, high, turn, theme, look)` | a tub carved from one piece of wood, hollowed to a floor (`TubShape`, core; `KitTests`) |

The kit knows every part it made (`BuildingKit.IsPart`): `tools/measure/land/kit.mjs` fails a bare cube, cylinder or sphere in
a built thing. A part a structure needs and the kit lacks is added to the kit (and this table), never made beside it.

## A new structure

1. Pick its island's theme (`KitTheme`; a new people's theme is a new case in `KitPalette.Tint`).
2. Put it together from the parts above, in world positions, on one parent `GameObject` named for it.
3. Colliders are the structure's own (a box or capsule where it should be solid); the parts are drawn only.
4. Nothing random (D2): any choice (a plank's strip, a stone's turn) from the island's or village's seed.
5. Check: `node tools/measure/land/kit.mjs` (Play mode: the wreck laid out and one of each loose thing made) says every renderer
   of the village's structures, every boat, the wreck's parts and the carried things draws with a material the kit
   gave; the clearing's earth, the fire's glow, the bilge's water and the hull's mask are listed as left out on purpose.
   `node tools/measure/land/kit-shots.mjs <folder> [boats|wreck|village|huts]` takes a picture of each, for before and after.

## Built from it

- The dock (B222): decking, a bearer under each side of the walk and across the head, piles as posts (wet below the
  tide line) lashed under the deck. Its walk and head are solid by unseen boxes as before.
- The huts (the kit's second structure): their woven walls and frayed thatch; the shelter's posts
  (lashed at the top) and its thatch.
- The canoe yard's trestles (B153): a bar on two pairs of splayed legs, lashed.
- A bench by the fire: two posts in stone footings, lashed, and a plank seat.
- The boats (B232): the raft's logs a Log, the canoes' hulls and floats a Pole, the rig's spars, oars, rudder and
  motor Sealed, every line and coil Rope, the anchor a Stone, the sail the kit's Sail (`BoatsPart` makes no
  boat material of its own; the bilge's water and the hull's mask are not looks of a thing built).
- The wreck (B232): `Castaway.bark`, `cloth` and `wood` are the kit's Log, Cloth and FreshPlank, so what it lends the
  village (the new mast, the torches, the loom) is the kit's too.
- The carried things (B232): timber a Log, the mould's tub a Pole, resin Resin, a bundle of flax Flax, a rolled sail
  Cloth, a torch's stick a Log and its head Sealed (soaked in resin).
- The village's other built things (B233): the flax rack (four posts, two bars lashed across), the loom (two posts,
  a beam and a cloth beam, warp threads and its cloth of the kit's Cloth, a panel) and its hearth (a footing's ring,
  two fire sticks), the new mast (a Log spar, a rolled sail of Cloth), the torches (a Log stick, a Sealed head) and
  their rack by the fire (a bar on two lashed posts), the fire's ring (a footing), its logs and the seats round it,
  the canoe yard's logs and hollow, the mould's tub (a `Tub`), and the hut walls: a ring of woven panels
  (`HutPlan.Panels`: as many as make one panel's width `DoorWide`, 1 m) with a post lashed at every second
  seam, one panel left out for the doorway under a lintel at `DoorHigh` (1.85 m since B234) and a panel over it;
  inside (B234) a floor, rafters, a footing's hearth ring, mats (panels), a net of rope and a bundle of flax. The shrine's meshes
  are its own shapes drawn in the kit's looks of a theme (`Shrine.Make(path, seed, theme)`: Stone, FreshPlank, Log,
  and a Shell look for its shells), so the forest island's old shrine (B154) passes `KitTheme.Forest`.
- The village's own materials (`Village.thatch`, `wall`, `wood`, `bark`, `stone`) are filled from the kit when it
  builds, so what it hands on (the shrine, the loom, the flax rack, the new mast) draws with the kit's looks.
- The ship (B268, drawn by `ShipLook` since B261): `ShipParts` (core) lists her as kit parts: the hull's strakes, wales, keel,
  stem and flat stern Sealed; decks, stairs, rail posts and frames FreshPlank; bulkheads WornPlank; beams, masts,
  yards and the pole over the bow Pole; furled sails Sail; ladders Rope; flags Cloth; windows and ports Opening.
  New shapes it needs beside the kit's: a turned post, a ring (the wheel, a porthole's frame) and a
  flag's cloth (`ShipParts.Shape`).

## The great cities' buildings and furniture as recipes (C31, plain C# in the core)

The cities' design (E.3) as plans, before anything is built in Unity: `Scripts/IslandMaker/City/` (the island maker's
module: it reads the biomes' entries; `core/World/World.csproj` takes the folder), standing on the kit's own module
(C164, `Scripts/Kit/`, `Boat.Kit`: `KitRecipe`, `KitParts`, `KitSolid`, `KitShell`, `KitLeaf`, `KitMesh`, `CityLooks`,
`GabledThatch`, `KitNoise`; its drawing in `Scripts/Kit/Drawn/`, `Boat.KitDrawn`: `KitDrawn`, `KitLevels`; its map
`Scripts/Kit/CLAUDE.md`), tested by `CityBuildingsTests` (core),
drawn by `dotnet run --project core/Islands -c Release -- buildings <city|all> [folder]` (an SVG a city,
`buildings-<city>.svg`: each type from the street and from above with its block and its inside, a street of its houses,
its furniture in its own row with where one sits or lies and a second row of the same pieces in plain grey outline;
with `all`, `furniture-by-kind.svg`, every city's piece of each kind side by side in grey; and each city's table and
the whole city's cost printed); `... -- furniture` prints the furniture's audit by shape (`furniture bounds`: any
piece outside its plot). Sheets: `docs/design/studies/cities-C36/` (C36, with `recipes.md`; C33's in `cities-C33/`).

- **`KitSolid`**: one plain shape (box, prism, pyramid, round, cone, dome, the kit's thatch) with its look, place, size,
  turn in a plot's frame (x along the street from the plot's left corner, z back from it, y up), the part it belongs
  to and its triangles (`KitCost`: a box 12, a round post 28, the kit's four-sided thatch 3,252 and round 3,968 as
  `ThatchShape` makes them; a wall's pieces 8 and its corner pieces 4, the faces between them not drawn; a shingle roof
  two triangles a tab a course).
- **`KitParts`**: the parts as plan shapes. The kit's own (`Post`, `Beam`, `Lashing`, `Plank`, `Decking`, `Pitch`,
  `Panel`, `Footing`, `Floor`, `Tub`) and the new shared ones: `Wall` (coursed blocks, `Course` 0.3 m, corner pieces long
  and short in turn, a plinth, openings: doors and windows, stacked ones in a column), `FlatRoof` (a parapet), `ShingleRoof`
  (two slopes, a gable each end or none, curved like a shell with `curve`), `Arch` (between two feet, pointed when its
  rise passes half its span, hanging when negative), `Stair` (risers of `Riser`, 0.18 m, between two levels, cheeks),
  `Bridge` (a sagging span of planks with rails and end posts), `Tower` (`TowerHead`: slats, a cap, a dome, open, none;
  a cap or dome wider than the shaft with `topScale`), `Screen` (panes in a frame, or plates with none). None knows a city.
- **A city's terrace stair (`KitStair`, C137, the user: "Draw real flights"):** the kit's own data (`KitCity.stair`), never a
  check of the city's kind. `Laid` keeps a kit's own flight and landing recipes laid on the drawn ground and carried down
  (bone's vertebra stair, C91); `Stone(body, tread, edge)` draws each of the plan's steps (0.3 m up, 0.55 m along) as two
  steps of `Rise` 0.15 m over `Going` 0.275 m, each a block of the body stone from under the ground to its tread, a slab
  of the tread stone on top with a nosing, the top one run onto the landing; a cheek wall of the body stone `Cheek`
  0.35 m thick down each side, `CheekOver` 0.45 m over the treads (0.95 m where the plan rails the flight) and never under
  the ground beside it, coped and ended in the edge stone; each landing a block under a slab at the plan's floor, with a
  parapet of `Parapet` 0.55 m along each edge the plan kerbs. Chalk's is flint, chalk treads and chalk-block edges; a kit
  with none draws the stone stair in the missing look (C109). A stone stair is cut into the bank: the plan cuts the drawn
  ground under it (`StairBed`, `IslandMaker/CLAUDE.md`).
- **`CityLook`** (`CityLooks.All`): each a biome entry by name (`LookSource`: a stone or a plant in `Natures`, a ground in
  `Biomes`, a good the biome trades) with the kit look it is painted as; its colour (`Colour`) lands on the entry's: since M04 it is the material library's
  swatch for that kit look, in its kind (the chalk city's flint, chalk, sarsen, oak, ash, wool; the date palm a palm) or
  under the city's own layer, a ratio (`CityLooks`), so a change to a substance reaches the cities. Plants
  and goods had no colour: C31 gave the ones the cities use theirs in `Natures.cs` (`Tone`, `Good`). The kit's shared
  looks every city may use: a doorway's dark, rope, cloth, sail, and worn, tarred and fresh plank and stone (the hulks').
- **`KitRecipe`**: the parts, the shapes near, the `block` for the middle distance, the `inside` of an open building,
  its `doors` (on the street side), its `rests` (where one sits or lies, facing, how many: for `RestingPlaces`), its
  `sign`, its seeded `variant` (`KitVariant`: tall, door side, an extra such as a lean-to, the roof's age), and for a hulk
  its `waterline` (it rides as one body) or a span's `hinge` (hinged at one end, resting free on the other). `Place` puts
  a piece of furniture in, turned.
- **`KitBuildings`**: the nine cities (`KitCity`: id, biome, great site, its signs' lettering, its building types and
  furniture, `KitType`), found by name, biome or site id (`City`), a type by its name or role (`Type("house")`,
  `"great building"`, `"market"`); `Make(city, type, frontage, depth, seed)` sizes a type to a plot; `Street(city, type,
  plots, seed)` a row of houses no two alike (`Variants`: the variant index stepped by a seeded stride coprime to the
  48 variants). The cities: `ChalkKit`, `ConeKit`, `SaltKit`, `BoneKit`, `GiantKit`, `StiltKit`, `CapKit`, `RookeryKit`,
  `HulkKit` (its hulls are `HullPlan`'s at nine stations, held to it by `TheHulksAreTheBoatsOwnHulls`).
- **Furniture (C33)**: each piece a `KitType.Piece(kind, ...)`: its **kind** (`FurnitureKind`: seat, bed, table, store,
  lamp, hearth, stall, sign, water, tie, the common ones; empty for a kind of its own, named for the piece) and, for a
  city's own piece, where it `stands` and the `use` a visitor's hands make of it. A seat or bed's `KitRest` has a
  `pose` (`RestPose`: on a seat, on the floor, on an edge with the legs hanging, astride, slung, leaning, lying), each
  with its heights (`KitRest.Lowest`, `Highest`). **`KitLikeness`**: two recipes' likeness in shape alone (the cells of
  a 6-a-side grid over each one's bounds their solids fill, best of the quarter turns and mirrors, 0.4; proportions and
  size, 0.2; the kit parts' shares, 0.15; the plain shapes' shares, 0.15; the count of solids, 0.1); `Bound` 0.65.
  Before C33, 54 of the 87 common pieces had another city's piece of their kind at 0.65 or more; after, none (the
  likeliest pair 0.63). **`KitFurnitureFade`**: a region's towns take every piece near their city (share under 0.35),
  the common ones in the middle (under 0.75), one of the city's own pieces at the edge or between two cities (by the
  town's seed), and none past it; `InOwnLooks` makes a piece in a town's own looks by kit painting (`KitRecipe.Restyled`).
- **Every type its own recipe (C36):** each theme type is raised from a kit type of its own name (or merged, `==`,
  into one that is the same building), and no two building types of a city are as alike in shape as
  `KitLikeness.TypeBound` (0.8). A yard (`BuildingRole.Shipyard`; the giant's floating pontoon, a type of its plan since
  C37) keeps the **ship's room**: `KitRecipe.ShipOn(lo, hi)`, at least `ShipBerth.Needs` (the ship's beam, her hull's
  height with keel and rail, her length: 7 x 6.1 x 28 m, the hulks' `Ship` lines, held to `ShipPlan` by the test), with
  nothing of the recipe inside it. `buildings all <folder>` also writes `recipes.md`: every theme's types, the recipe
  each is raised from, its parts and triangles, its likest other type, and each city's reckoned cost.
- **The workshop (C37, `KitWorkshop`):** every city's `workshop` type, open to the street under a deep awning, its back
  and sides walled, a bench at the street edge, a rack of stock along a wall and its trade's own thing by the bench; each
  city's kit gives its own looks, roof (thatch, flat, lean-to, gable or dome), sizes and thing (`WorkshopOf`), and the
  hulks' is a longship's hull opened for work under a canvas awning with sheer legs over her bow (`HulkCityTrades.WorkshopHull`).
  Each is unlike its city's other types (`TypeBound`).
- **`KitCityCost`**: a whole city at the ruled size reckoned (300 buildings for 1,000 people over 600 m) near, as blocks
  and far, against bars, each a setting.

- **Made to be entered (C59):** a `KitRecipe` says its `rooms` (`KitRoom`: a rectangle of floor at its height, walled
  or open), its `thresholds` (each the way from a door's `face` to a room), what is drawn of them only near (`within`:
  the floor, drawn by `KitMesh` unless `leavesWithin`, the far shape, in its look's `Indoors` skin a shade darker; since C61 also every face of the near list turned into a walled room, its walls' and roof's inner faces, `KitMesh.Indoor`, so a room is dim and lit by its door) or
  why no one enters it (`shut`). `KitShell.Of(r)` is the walls a walker is held by: the building's footprint from its
  block and a ring `Thick` (0.4 m) round each walled room, less the rooms and the thresholds, merged into boxes up to
  `High` (2.2 m) over the floor, and a floor slab under each room and threshold. `KitRoomTests` holds every bone kind to
  it (the rule and its checks: the `city-kind` skill, "A building is made to be entered"). The bone city: the rib house's
  four forms, the kelp hut and its pair, the workshop, the bone carver's workroom (and its yard, open), the oil seller,
  the baleen maker, the screen-house and the inn walled; the rib hall, the market's aisle, the try-works and the
  fishmonger open; the oil store and the bone store shut (stores), the racks, the bone garden, the fish landing, the
  spine slip and the vertebra stair in the open with no room.

- **A door leaf in every entered doorway (C62):** `KitLeaf` is a leaf as its own recipe (`leaf`, in its frame: x from
  the hinge along it, y up, z through it, the street face at -thick), hung at a jamb (`hinge`, `side`), swinging in or,
  under a building's own porch, out (`swing`); `Turn`, `At(degrees, cordOut)`, `As(Drawn)` (open, shut with its latch
  cord out, barred: a store's always), its `cord` and its `bar` (the locked sign outside, the building's frame).
  `ClearTo` is the widest angle (to `Most`, 180) its whole swing touches nothing drawn; a doorway is a `KitLeaf.Choice`
  of ways (one leaf at either jamb, or a pair), settled when the recipe's `Leaves` are first asked for: the first whose
  every leaf folds flat with its rest out of the rooms' walking space, the thresholds and the plot (`RestsClear`), else
  the widest. A recipe hangs them with `KitRecipe.Hang`; `KitMesh` draws them near only, as `KitMesh.leaves` says (open
  by default). The bone city's leaves: `BoneDoors` (baleen plates on a rib frame; the kelp hut's rye mat, swung out
  under its porch; the stores' driftwood planks, barred), hung by `BoneCityParts`'s `Entry` and `EnterBy` (the rolled mat
  over the lintel gone) and its two stores. `KitDoorTests` and `KitRoomTests` (each leaf open, and shut and unlocked)
  hold them; `kind <city> "<type>" --doors <folder>` (core/Islands, `DoorPicture`) pictures them; when each is open,
  shut or locked is `CityDoors`' (Talk). `docs/design/studies/C62/`.

- **Furnished (C63):** a walled room is furnished by who lives or works there (`KitRoomPlan.Furnish`, the city's own
  rules in `BoneRooms`, its pieces in `BoneFurniture`): each indoor piece (`IndoorPiece`) in three forms of the city's own
  stuff, plain to fine, with its places at it (`KitUse`: stand, sit, kneel or lie, and the floor point walked to it
  from); a kind's layouts (zones of the room, `KitZone`, either hand) and the household's wants (`KitHousehold`: people,
  children, old, home craft, at the door, standing, seed `KitHousehold.SeedOf`) laid on a 10 cm grid of the recipe's
  floor where the drawn building leaves the piece's height clear, never in a threshold or the door's keep (1.1 m in
  from the doorway's face, C62's swing), no walking floor cut off and every place at a piece reached from the door.
  `KitFurnished`: what was laid, its `solids`, `uses`, what was left out or laid as mats instead, and the recipe's own
  placed pieces it lays in their stead (`KitRecipe.placedInside`, `dropped`); `KitRoomPlan.Faults` reads a furnished room
  back. Tests `KitFurnishTests`; pictures and tables `core/Islands rooms`, `docs/design/studies/C63/`.

Every door, stair, ladder, gangway, bridge and way of a town tried close up, with a body of the player's size and with a log: `... -- tried <settlement key> [...]` (`TownTried`, `TownsTriedTests`; `docs/design/studies/192-towns-one-can-climb/`).
A town walked by a body: `dotnet run --project core/Islands -c Release -- walked <settlement key> [folder]` (`TownWalk`, `TownWalked`) sets a person 0.30 m wide and 1.62 m tall down on its
first way and sends it over all of the town as drawn: every home, storey, stair, ladder, bridge and way, each door leaf and window, a line and a picture a fault; `walked <key> see <eye> <at>
<file>` draws one view, `walked <key> along <x,z> <x,z>` says what stands on a line and why a body can't. A stair drawn as a grown skin says its treads (`KitRecipe.climbs`); others are read from
their `KitPart.Stair` solids, so name a ladder's parts so.
`route <file>` walks a town's first walk (`tools/kit-bench/walks/*.json`, `TownRoute`), each leg's metres and climb. Both held by `TownsWalkedTests`; the towns' counts and what it doesn't see: `docs/design/studies/walked/`.

Small things every town wants: `Kit/SmallThings` (`Barrel`, `Coil`, `Basket`, `Jar`, `Sack`, `Crate`, `Loaf`, `Net`, `Bench`), each handed the town's own looks, colour and size, and grown
into the caller's skin. A town that needs another shape of one adds a number there, not a second recipe. They begin no part of the recipe themselves, so what is laid after them belongs to the
part begun last: a stair's part must be closed (`Begin`) before the crates, or their boxes are read as its treads. `SmallThingsTests`.

A recipe says what a hand or a foot can use where it draws it: `r.Ladder(foot, head, wide)`, `r.Rest(at, facing, pose, takes)`, and
`r.Handled(HandWords.Cup, () => ...)`, which measures whatever is drawn while it runs; `Grown` has the same three in its own frame. A new
kit's ladder, bench, bell or loaf needs that one line and is then climbed, sat on, struck or taken in every town (`TownHandsMade`).

What Unity's half draws: since C64 a door leaf as its own body on its hinge, swung by a hand and by `CityDoors`, and each walled room furnished, near only (`City/Game/CityIndoorsShown`, `KitMesh.leavesApart`). A recipe is drawn as one mesh a look (`KitDrawn.Draw`),
each city look's material its kit look's painting under its entry's colour (`KitDrawn.Material`), the plain and block
levels in one paletted draw (`KitDrawn.Paletted`, F47). Not built: a hulk parented to its hull's body, a span hinged.


## A household's things: the furniture kit (C146, plain C# in the core)

What a poor household owns, in its cottage and out in its yard (`docs/design/studies/city-from-ground/furniture-brief.md`),
as recipes the interior (C147) and yard (C148) plans place and the PC draws: `Scripts/IslandMaker/City/Things/`, tested
by `ThingKitTests` (core), drawn by `dotnet run --project core/Islands -c Release -- things-kit <folder>` (line pictures
over a wash of each look: `catalog.png`, one sheet a group and `kit.md`, the words, sizes and ground of every variation;
sheets in `docs/design/studies/city-from-ground/things/kit/`).

- **`ThingKind`**: the catalog, one name a piece, in the brief's order (furniture, stores, tools, toys, yard life); a
  new kind goes at the end, none is renamed or moved. `ThingKinds.GroupOf` and `Words`.
- **`ThingBody`**: the one rule of sizes: seat 0.45, table 0.75, door 1.8, hip 0.95, shoulder 1.45, reach 2, a body
  lying 1.8, a grip 0.026 to 0.05 thick, a rung 0.3 apart, a child 0.6 of a grown one.
- **`ThingKit.Make(kind, variation, wall)`**: a `ThingRecipe` (the same every time): its parts (`ThingPart`: a box, a
  round along its own up, or a ball; its place, size, turn, `ThingStuff` and so its `KitLook`; whether it is a mend, and
  a toy's dye), standing on y 0 with its front to -z; how it rests (`ThingRest`: stands, leans, lies, hangs on a wall,
  backed to a wall); how far it sinks into earth, the ground it treads round it and the ring it wears; its seat, top and
  grip heights; its words and its wear (`ThingWear`: sound, worn, mended, another make, missing a piece). Every kind
  has 3 or 4 variations with a worn and a mended one. Only the bench takes `wall` (a bench against a wall: its back on a
  rail pegged to the wall, no back legs).
- **The hand** (`ThingBuild`): every part a little out of true by `Seeded` (a degree or two, a few millimetres), never
  at load; fresh wood (`NewWood`) only as a mend; paint only on a toy.
- **`ThingMesh.Of(recipe)`**: the parts as triangles, each keeping its part and face (a box 12, a round 56, a ball
  196); the picture tool draws from it and the PC can make the meshes from it.
- **Iron** is drawn in the hull's dark look (`Tarred`) and **clay** in trodden earth's (`Earth`): the kit has no iron
  or fired clay of its own.
- **Drawn on the test grounds** (`ThingPieces`, furniture-brief.md part 4): each part a kit solid in a shared look
  (`ThingPieces.Look`: logs and straw in their old looks, stone as rubble, clay as cob, a mend fresh plank), its
  variation fixed by the house's seed (the hearth always the raised one, so its pot and kettle sit on it). A lived-in
  cottage of the fishing quarter or a village (one `CottageInteriors` lays out) is **hollow**: its openings
  `KitOpening.Opened` (no dark door or glass; a window a cross of tarred bars); its floor is the ground itself, made level
  a hair over the floor's height inside the footing (`WorkedGround`'s `floors`, so a cut hillside never bulges through)
  and drawn bare earth worn dark along the household's trodden ways (`ThingPieces.Ways`: door to hearth, hearth to each
  box bed, door to the partition's gap, the plan's own lines and worn spots); its
  things where `InteriorPlan` puts them, in their old, darker looks (`kit.oldplank`, `kit.oldlog`), embers (`kit.ember`) in the hearth and a point light over them
  (`KitMesh.hearths`, lit by `TestGroundScattered`, soft shadows, 4.5 m). Its walls are lined inside (`kit.lining`, the renderer
  `KitDrawn.Sheltered`, which the kit's shader leaves clean of the ground's foot stain and the wash's weathering). Every
  thing indoors carries the ` sheltered` suffix (`KitMesh.Sheltered`: drawn a shade darker, `ShelteredShade`, and on the
  sheltered layer, so no foot stain), those within `ThingPieces.SootReach` of the hearth ` sooted` (`SootShare` toward
  `KitMesh.Soot`); the wall over the hearth is smoked (`kit.smoked`), darkest under the roof. A two-room cottage has its
  partition of old boards with its gap open (`ThingPieces.Partition`). A thatch is laid by `CottageRoof.Thatched`: a body
  slab a side, a ridge roll, and over it the starting village's huts' thatch laid on a gabled roof (`GabledThatch`, the
  user, 2026-12-09: five courses from the eave up, each lower edge ragged with its lip showing, fine strands hanging past
  it, longest at the eave, a ragged verge down each gable, the straw from a small palette picture, fresh or old; carried
  in the recipe's `thatches` into `KitMesh.thatch` and drawn by the test ground in its tufts' material, so it does not
  sway, and a plain `KitMesh` (the far view) leaves it out); and in a lived-in cottage the underside
  (`CottageRoof.Underneath`): sooted rafters, purlins, a ridge pole and tie beams under a sooted slab. Logs, barrels and
  round things are `SolidShape.Smooth`, 16 sides (`KitCost.SmoothSides`), added at the enum's end. A yard thing on a slope stands raised level on chocks of stone or plank under its low corners
  (`YardThing.chocked`); a washline carries sheets, shirts and small things in linen, undyed, madder and woad.
  `things-interior --views` (core/Islands) prints them for the fullest cottage with a hearth and a window, and `gate-1` to
  `gate-3`, straight out from the door of the lived-in home and the two with the most yard things; `ground.mjs --no-figure`
  pictures them with the stand-in figure out of shot.

## The bone city's landing quarter (plain C# in the core)

All in `IslandMaker/City/Quarters/`.

- **`BoneSkin`** its shapes: `BoneShell` (a leaning pair of ribs' curve: `At`, `HalfAt`, `Face`, `In`), `Rib`, `Rod`, `Drum` (a vertebra),
  `Wall`, `Paver`, `Sail` (a hide overhead), `Pane` (a gut window), `Lamp`, `Thatch`, `Lining`, `Stair`, `Smoke`. `BoneParts` has the first study's.
- **`BoneHouses`** the leaning house, burrow, shop, inn and round hut, each a `BoneFrame` that says where its stair, fire and door stand;
  **`BoneHomes`** who lives in each and what is in the rooms; **`BoneGreat`** the hall, the ear seat, the skull, the spine's pieces.
- **`BoneTownWorks`** everything else, each loose thing laid only where `Free` (off every way, door path and building). **`BoneLandingWays`** the ways
  with their heights and the level places, graded into the land by **`BoneLandingGround`**.
- A thing indoors goes in a recipe's `within`, a small thing out of doors sets `KitRecipe.nearOnly`: neither is drawn from far. Smoke rises from a
  glow in the look `CityLooks.SmokeHole` (`BoneSkin.Smoke`); so far only the bench draws it.
- `VillageGround.Make(..., dryStone: false)`: the retaining walls are left to the settlement's own pieces.
- Tests `BoneLandingTests` (the plan), `TownsWalkedTests` (a body walked over what is drawn, the town's rules, the weight). Tools `bone-landing
  <plan png> [houses tsv]` and `bone-landing town <folder>`; pictures `docs/design/studies/city-from-ground/quarters/bone/`.

## A northern timber town's kinds (#1028, plain C# in the core)

- **`TimberParts`** (`IslandMaker/City/`): parts over the kit's for boarded and log buildings. `TimberFace` is one side of a
  building in its own frame (x along it as one stands before it, y up, z into the wall), `TimberHole` an opening in it; `Clad`
  boards a face lapped or standing, cut round its holes and up its gable; `Window`, `Hatch`, `Cased`, `Corners`, `Band`; `Hang` a
  plank door on its `KitLeaf`; `Stone` a dry-stone face course by course; `Logs`; `Roof` in boards, slates or turf, its ridge
  either way (`GabledThatch.Laid.Stood` turns the turf); `Chimney`.
- **`FjordTownKit.Make(building, below)`**: a `SettlementBuilding` whose `kit` names one of its kinds (wharf store, town house,
  church, loft on posts, boathouse) as a recipe, its door `doorOff` metres from the middle of its front, a `porch` before it where the plan has room, its feet carried
  down to `below`; the bare wood and stone kinds (cottage, barn, byre, stone hearth house, mill, shed) are in `FjordTownSteads`.
  `QuarterPieces.Village` draws a building with a `kit` from it (`mirrored` left for right) and the rest as before; a
  settlement's other works are `SettlementPlan.pieces`, recipes with their places (`FjordTownWorks`: quay, cranes, bridges, well, mill race; `FjordTownLife` lays `FjordTownThings`: boats, racks, stalls, goods, yard things; a
  piece whose height is `NaN` stands on the worked ground).
- **A recipe's own plain shapes** (`KitRecipe.Plain`, `PlainBox`; `Fine` to `FineTo` round the solids they stand for): at the plain
  level `KitMesh` draws them and the solids not so marked, at the far level the recipe's `block` alone. `TimberParts` says them
  itself (a boarded wall one box and a gable, a window a pane on its casing, a roof two slabs), so a kind made of its parts
  has them for nothing. A recipe with none is drawn plain as before. `GabledThatch.Laid.Lawn` lays turf as a coarser surface
  with blades along its edges only.
- Three board paints among the shared looks: `RedBoard`, `OchreBoard`, `WhiteBoard`; and `GreyLog`, a log weathered silver. Tests: `FjordTownKitTests`; sheets:
  `docs/design/studies/city-from-ground/towns/fjord/kinds.md`.
- **Its homes (#1709):** `FjordHousehold.Of(name)` says who lives in each of its 53 homes, by the trade the plan gives it: one of eight
  livings (`FjordLiving`), what is only theirs (`Owns`), their paint and dyes, no two of five neighbours the same. `FjordHomes.Lay` splits a house into its
  rooms (a hall, the warm room, a work room, a loft or a sleeping shelf up a ladder), lines them, opens true windows and stands `FjordThings` in
  them by the households' rule (`HulkRoom`: nothing before a door, a window or a stair, every place reached). A thing before a window shutters it.
  `FjordFolk.At(hour)` is who is at home, `FjordFolk.Heard()` where a fire, a clock and a room sound. A new thing is a `HulkThing` in
  `FjordThings`; its name is what `r.placedAt` and the tests call it. Tool `fjord-homes [name]`; `FjordHomesTests`, `FjordTownSoundTests`,
  and `walked fjord-town` walks every door, stair and ladder. Pictures: `docs/design/studies/what-gives-it-away/towns/fjord-rooms/`.

## The stilt quarter's kinds (2026-12-23, plain C# in the core)

- **`StiltParts`** (`IslandMaker/City/`): parts over the kit's for a city of poles, mud and nipa. `Stilt` (dark and
  oyster-crusted under `sea`, the high water's height in the recipe), `Under` (a deck's stilts and beams), `Deck`; `Roof` with
  `Gabled` (a ridge that sags, its ends leaning out) and `Gable`, `Hat` (a round or square roof from a line of reach and
  height), all laid in `Leafed`: a slab that stays far off, loose leaves that go; `Daubed` (a limed wall worn to its mud, cut
  round its `Hole`s), `Framed` (a frame, its bars, its propped shutter and its window's glow); `Canoe`, `Lamp`, `Netted`, `Hung`,
  `Canopy`, `Pennant`, `Jar`, `Basket`, `CrabPot`, `Heron`.
- **`StiltQuarterKit.Make(building, below)`**: stilt house, raft hut, stilt store, market shop (a trade by its household's
  use), water market, tide temple. `y = 0` is the building's floor; the sea at high water is at `-floor`.
- **A recipe laid in the world's heights** must not put parts within 0.15 m under its `y = 0`: `KitRecipe.Add` lifts them onto it.
  `StiltQuarterWorks` lays from a datum 10 m down for that.
- **`StiltTownKit`** (rain house, smokehouse, bark tannery, canoe yard, watch, long house) and `StiltQuarterWorks`' town half
  (`StiltTownWorks.cs`): a turned thing is made square in a recipe of its own and set down turned (`Turned`, which carries its glows; `KitRecipe.Place`
  does not). Sheets: `docs/design/studies/city-from-ground/quarters/stilt/town/kinds.md`.
- Five looks of the city's own: `stilt.leaf`, `stilt.youngleaf` (the gardens), `stilt.greynipa`, `stilt.oldnipa`, `stilt.greypole`. Tests: `StiltQuarterTests`; sheets:
  `docs/design/studies/city-from-ground/quarters/stilt/kinds.md`.
- **Its rooms:** `StiltInside` stands `StiltThings` and `StiltTrades` in each (laid once a building and kept), `StiltHeart` makes the
  temple's middle. Furniture goes in `KitRecipe.inside` (`KitMesh.AddInside`, the settlement's furniture part), a room's light in
  `KitRecipe.storeys` (`KitStorey`, `faces`: a face seen from a lit box is drawn indoors). `StiltInsideTests`; the study: `quarters/stilt/inside/`.

## Houses from afar (#1766, plain C# in the core)

A building past its line is a cheap shape painted from its whole self, never coloured by hand. `AfarShape` holds the faces (bands that go round, posts, plates);
`KitAfar` looks at the whole (`AfarWhole`) and the shape from all round (`AfarView`) and answers, for each dot or face, the colour that throws back the same
light under twelve suns (`AfarTold`, `AfarLight`: the kit shader's own sums; no shadow, for none is drawn that far). `Pictured` paints a part of a shared
picture (`AfarSheet`, `KitDrawn.Afar`), `Toned` gives each face a tone of one table (`Tones`), which is also the palette of `KitDrawn.Paletted`.

- **The home village** (`HomeAfar`, from `HomeVillageShapes`): plain and block are one mesh, on one picture. A new kind of house there needs its shape in `HomeAfar`.
- **A city** (`CityAfar`, all of it worked out on workers in `CityHouses.TilesOf`, #477). To 600 m its buildings' large parts, each face one tone, the round
  ones' corners shaded as round (`AfarTold.Rounded`). Past 600 m at most 66 triangles a building, whatever its kind, with nothing said in the recipe:
  - `AfarFitted` makes many pieces (shells of all of it, of one look or of a slice, `AfarProfile`; its own posts and slabs) and takes the few that keep its outline
    best from all round. Each doorway is a dark plate of its own (`KitDoorDark`, the very squares `CityDoorwaysDark` lays), for a painted one blurs.
  - `AfarSketch` paints it, `AfarSides` bends each side's facings so that every side as a whole answers the sun as the building does, never far from what stands there.
  - Houses of one kind, form, size, door and age share shape and picture, each let down to its own foot. One picture a city, one draw a tile (`AfarWorn`).
  - `CityAfarKept` keeps a city once worked out in `IslandCache/paintings/<the code's print>/cities/` (3 MB for the largest, the last twelve); `-no-island-cache` keeps none.
- **A city's near walls have no places on their paint's picture**, so they are drawn with none, in the look's own colour (`KitEven`, `EvenDrawn`, #480); the plain houses' walls and roofs too
  (`CityHouses.Painted`). Drawn with the picture, its first dot stood for all of it: half a mat's colour, a thirtieth of tarred wood's. `node tools/kit-bench/scenes.mjs
  docs/research/looks/city-walls-true-colours/views.json <folder>` pictures each substance over its swatch and three streets of each city.
- **A look of a town that would cost its tiles one more draw** says which look it is drawn with (`CityLook.With`, #483: the cap town's red-brown roofs with its pale walls): the two go into one mesh,
  a corner naming its colour in a small table (`KitTogether.Shared`, `EvenDrawn.Skins`). Both must have one paint and one wetness (`CapSkinsTests`).
- **Prove a change** with `node tools/kit-bench/levels.mjs home|bone <folder>` (its table and sheets; `bone=all`, `bone=rib house:2` a form, `bone=street` twenty houses at the lines), and what it was before with `home-before`, `bone-before`.
  What was found: `docs/research/looks/far-houses-as-near/README.md`, `docs/research/looks/far-city-houses/README.md`.

## Thinned: any recipe made light (plain C# in the core)

A town's recipes are drawn light by one step, with nothing said in the recipes. What it costs, pictured: `docs/design/studies/city-from-ground/towns-light/`.

- **`KitThin`** (a recipe, whole or from its own plain shapes) `.At(KitThinning, KitShapes)`: rows of alike boxes one box (`KitRows`), what is
  too small left out, what nobody sees left out (`KitHidden`: air let in over a grid of 0.1 m cells; faces under the ground; past 7 m, faces
  that look down lower than 1.4 m), every other skin thinned until a point would be farther off than the tolerance (`KitCollapse`).
- **`KitThinning(from, pixels, plain, rooms, leastPixels, thinnestPixels)`**: a level's numbers, all in dots of a screen of 1440 lines at 60 degrees,
  at the distance the level is first seen from.
- **Rooms** (`KitHome`): drawn only to an eye within the walls or within 10 m of a door and before it; else dark faces stand in the doorway and
  behind the windows (`kit.opening`).
- **`TownLight(plan, height)`** (`IslandMaker/City/Grounds/`): a settlement at five levels in cells of 10 m (40 m for the two far ones), a thing
  broader than 10 m its own group, and one far block; painted skins keep their places on their paintings. `LevelFrom` (its skins from `Laid`, unless its wide cell is `Whole`), `DrawnIn` (the lines nearer where a place would pass the budget; `DrawnInLast` where even that is not enough),
  `InSight`, `Seen` (all an eye is drawn, as one mesh, for the bench).
- **Loose leaves** (single cards in a leaf's or flower's look) are left fewer with the distance, each larger by as much. A crown of more than 2,000 is laid from
  the recipe's own plain shapes for the sea and the far block (`KitThin.Crowned`).
- **Not drawn by it:** a recipe's `thatches` (the turf and straw), left to `KitMesh`; colliders.
- **See it:** `towns-light <key> [sight | levels | feet]` (core/Islands); `bench.mjs scene ... --thin`. **Tests:** `KitThinTests`, `TownLightTests`
  (every town with kinds of its own is held to its budget as soon as it is in `PlaceList`).

## Painted: one closed skin with its parts drawn on it (plain C# in the core)

Made for the lashed ships' hulls (`docs/design/studies/city-from-ground/quarters/hulks/light/`), for any surface of many flat parts.

- **A painted look** is one line in `KitPaintings` (look, name, size, a function of u and v that repeats both ways) and one in `CityLooks`, whose
  colour is the painting's mean (a test holds it). `KitMesh.ColourOf` answers that mean, so a far level is the same colour as a near one.
- **Laying it:** `GrownSkin.Painted(points, normals, uvs, open)`: a grid whose faces share their corners. Make a hole's edges lines of the whole
  grid (`HulkSkin.Sides`), never cut one cell: a corner lying on a neighbour's edge is a crack.
- **`KitThin` carries it:** each corner keeps its place on the painting; a skin that closes on itself (a cask, a rope ring) is read the short way round.
- **`until`**: past that distance the look is laid in its mean colour with everything unpainted (`KitMesh.Afar`): one draw fewer for small things.
- **Drawn by** `KitDrawn` (made once from its function when first asked for, compressed) and the kit bench. `KitDrawn.Paletted` leaves painted
  skins as draws of their own beside the one with the looks' colours. Whoever keeps or packs a `KitMesh.Skin` must keep its `uvs`.
- **By the metre** (`KitLaying`): a painting with a laying finds each corner's place from where it stands, so a plain box in a painted look is boarded,
  coursed or slated with nothing said in the recipe; past 120 m (`KitPainting.MetredTo`) it is its mean colour.
- **`like`**: the painting is evened to another look's colour, as that look is really drawn (`KitPaintings.Seen`). A kit skin carries no place on its
  texture, so a plank look shows its texture's one corner texel: fresh boards at 0.36 of their look's colour, worn at 0.54, tar near black.
  Paint a thing to what is seen, not to `ColourOf`, or it comes out up to three times too bright.
- **A great city's plain walls and roofs** take their colour from `CityColours` (near, and in the skyline): its kit's look by the material's name, else its island's stone or plant, else
  the shared looks, else a wreck's tarred hull; a name found nowhere is a stand-in's and is logged (`Fallen`).
- **A far level drawn from the palette** whose near one has no places on its paint: `KitDrawn.Paletted(..., asSeen: true)`, and no `uvs` on the far skin, or it brightens at the line (the made ship's cloths did).
- **A curved wall** starts its painting where its door is and does not weld its two ends; rows laid one on another share one start (`CapGrowth.Stones`), else
  a thinned face takes one corner from each and smears. What runs out from a middle (gills) is painted as a disc and laid flat from below.
  `PaintedTownsTests.ThinnedAPaintingLaidByTheMetreStaysInMetres` measures it.
- **Never holed:** a painted face beside one that is seen is kept, though something hangs before it.
- **One sheet a town** (`KitSheet`): all a town's paintings one above another in one picture 2048 wide, its plain looks a swatch each, so a cell is one
  draw however many paintings stand in it. `Laid(skins)` moves the places on to it, `Cut` splits a face that crosses a painting's top, `Pixels()` is the
  picture. `TownLight.Sheet` is a town's; `KitDrawn.Sheeted` draws from it. Repeats across; up, each painting has its own edge of 16 rows.
- **Grain** (`KitGrain`, `GrainPaint`, #1709): a look with no painting of its own is laid with its stuff's (timber, bark, stone, flint, lava, chalk, salt, plaster, bone,
  straw, turf, cloth, hide, leaves, glass, a mushroom's skin, a flame), evened to the colour the look is seen in. A shared look's stuff is a line in `KitGrain`'s table, a town's
  own look says it in the catalogue (`.Grained(GrainPaint.Timber)`). It is laid **last**, on shapes already thinned, by `TownLight` (to 55 m) and `TownMade` (near shapes,
  rooms, what glows; in a kept town's cell only the three looks that cover most of it, for each is a draw of its own there), so it asks for no triangle; corners two faces share are parted (a third more corners near to). A new look: name its stuff, nothing else.
  On a sheet it lies at half size when the sheet would stand over 8192 rows, and what finds no room is a swatch. A skin with no places (`Painted` false) is drawn as it was.
- **There are:** ships' sides in four tones and their decks (`HullPaint`); street boards, casks, rope, lit panes (`StreetPaint`); boards, leaf roofs, tide
  posts, lime and mud walls, plait (`TidePaint`); lapped and stood boards, logs, slates, dry stone (`TimberPaint`); gills, tuff, scales, weave, laid rope,
  a tree's crown (`GrownPaint`); blocks, flags, rock close to (`RockPaint`). A painting that needs a place's own plan is handed in by that place (`KitPaintings.Hand`): the bird cliffs' whole face, each metre once (`RookeryFacePaint`, `RookeryWall`; `docs/design/studies/bird-cliffs/`). A recipe may carry its own shape for the sea and far levels (`KitRecipe.afar`), laid as given. Pictured: `docs/design/studies/city-from-ground/painted/`.

## Underfoot: what feet and hands meet (plain C# in the core)

- **`TownFooting(plan, height)`**: every thing's own shapes thinned as one stuff to 6 cm, rooms with them, in cells of 20 m (`Within(at, reach)` counts).
  Rope, net, cloth, leaves and fish are left out, doors are left to their own hinges, small things are their boxes. Hand physics the cells round a player.
- What is thinner than 21 cm across is left out too. **A hand rail** is said by the recipe (`KitRecipe.Rail(from, to, high)`): one upright face to each side,
  which stops a body. Leaves and feathers give way; what a recipe calls `soft` (undergrowth, wild caps, rock out at sea) is thinned to 25 cm, what hangs overhead more than the rest. **See it:** `towns-light <key> feet`.
  **Tests:** `HulkSkinTests`, `PaintedTownsTests`.

## The salt quarter's kinds (2026-12-23, plain C# in the core)

- **`SaltParts`** (`IslandMaker/City/`): parts for a city of salt block, which bears weight and never bends. `Wall` (a
  `SaltWalling`: leaning in, crusted at its foot, odd blocks let in, cut round its arched `Hole`s), `Vault` and `EndWall` on the
  same hung-chain curve, `Domed`, `Drum`, `WindTower`, `Stairs`, `Ladder`, `Lantern` (its glow a box as wide as deep), `LampPost`,
  `Awning`, `Matting`, `Washing`, `Heap`, `Jar`, `BlueTile`.
- **`SaltThings`** and its `SaltRoom`: a room's things set along its walls, keeping its door, stair and ladder clear; what found no
  place is listed in `KitRecipe.placed` as `left out: ...`, which the tests refuse.
- **`SaltRooms`**: each household's work and the one thing only it has (`Trades`, `Rakers`), and the furnishing of every kind.
- **`SaltQuarterKit.Make`**: court house, raker's vault, market arcade, salt works, wind gate, sweet cistern, great salt store (`SaltStore`).
- The city's twelve new looks are `salt.*` in `CityLooks`, each an entry of the salt biome's made things in `Natures`. Tests:
  `SaltQuarterTests`; sheets: `docs/design/studies/city-from-ground/quarters/salt/kinds.md`.
