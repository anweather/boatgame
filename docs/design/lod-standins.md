# Stand-ins at distance: the survey and the plan (F46)

The user, 2026-11-30: "Yea let's get a LoD standin set up here. Everything needs cheap LoD models for distance."
The decision is D53 (`adr/0053-every-thing-has-stand-ins-made-from-its-own-recipe.md`). This file holds the survey it
rests on, the levels in detail, the order of work and the questions. It was written from the code on the integrate tip
with F44 (`task/F44-city-before-seen`, 14fdc51a) merged locally. Nothing here was measured in a build: every triangle
count is from the code or from an earlier study, as named.

## 1. What is drawn at distance today

Every kind hangs on the island's own distances (`Far/Reach.cs`): an island is made on a worker and raised within
`BuildWithin` 3.2 km, dropped past `DropBeyond` 4.6 km; it is drawn itself within `ShownFrom` 2.5 km (1.5 km for the
forest island: the hand-over `LowNear` 2.0 km or `TallNear` 1.2 km, and `HandOverBand` 0.25 more); beyond, its **far
shape** (`Far/FarShapes.cs`, `Scripts/Far/Shaders/FarIsland.shader`) to 40 km (60 for the forest island), the horizon or the air.
Across 2.5 to 2.0 km (F40) both are drawn and the far shape, blended after the sea and pulled 2% toward the eye, fades
out (`Reach.FarLeft` into `_FarLeft`): an alpha fade, not a dither. `Islands.ShowNearOrFar` shows and hides a raised
island by `forceRenderingOff` on all its renderers at once. Unity's `LODGroup` is used inside a shown island
(ground, palms, the village, the shrine, the city's tiles and furniture), its screen shares worked out from metres by
`Reach.Share` and set again when the field of view changes (`RaisedIsland.cs:90`). No `layerCullDistances`, no static
batching, no GPU resident drawer; the SRP batcher is on. The camera's far clip is 525 km.

| Kind | Built, shown, hidden | Levels today | Cost near (from the code or a study) |
|---|---|---|---|
| **Islands** | Made within 12 km (`MadeIslands.MakeWithin`), raised within 3.2 km, shown within 2.5 km, far shape beyond | Ground: near grid to 800 m (1.6 km at the PC's LoD bias of 2), every fourth point to 4.2 km (`GroundLookStep.cs:59`, an `LODGroup`); far shape, one mesh an island, `Detail` 0 to 2 swapped in place; F40's fade | Ground about 180k to 220k triangles (2 to 4 m grid, reckoned; the water report says up to 350k); far ground about a sixteenth; far shape 726 (wreck) to 11,418 (forest), one draw each, 97 wanted from the dock on seed 1 |
| **Great cities** | Laid by `CitiesInWorld.Lay` once its island is raised (3.2 km), a few streets a frame; drawn only while laid and its island is shown (F44, `DrawnAsItsIsland`); let go with the island at 4.6 km | Houses merged into 64 m tiles, each an `LODGroup`: near (round bones) over 0.25 of the screen (about 300 m), "far" (plain bones, no furniture but walls) to 0.004 (`CityHouses.cs:7,115`); furniture tiles cull under 0.012 (`CityFurniture.cs`); **nothing beyond 2.5 km but its smoke** | Mawas 4.77 M triangles laid (`studies/C65`), 449,718 weighed by `-city-weigh`; one mesh a look a tile a level (`KitDrawn.cs`). C36's reckoning a city type: 36k to 131k near, 3.5k to 9.3k as blocks, 606 to 852 far, against C31's bars of 150k, 20k and 2k |
| **Towns and villages** | Towns are plans only (`TownPlans.cs`), not laid in the sailing world. The home village is built once (`Village.cs`) | One `LODGroup`, one level, culled under 0.01 of the screen; hidden with its island past 2.5 km | 6 huts of about 60 to 100 renderers each, one a kit part, none merged |
| **Houses and huts** | With their city or village | The city's tiles (above); huts none | Thatch 3,252 to 3,968 a roof, a box 12, a post 28 (`building-kit.md`); roofs instanced, skipped past 600 m (`BuildingKit.RoofsDrawnTo`) |
| **Walls and towers** | Kit recipes (`CityWall.cs`, `BoneWall.cs`) placed by `CityFronts.cs`, merged into the city's tiles | Kept in the tile's far level; the shrine an `LODGroup` culled at 0.006 | The coastal bone tower 6,262 to 7,450 (C55); C87's towers not on this tip |
| **Trees and plants** | With their island | Forest: whole within 240 m, plain beyond, instanced in 64 m squares (`ForestStand.cs`); low growth to 110 m; palms an `LODGroup` each, near to 140 m, simple to 2.52 km, then the far shape's crowns; home plants to 90 or 220 m and then nothing; grass to 24 m; flax always while shown | Timber 1,248 whole, 140 plain; up to 6,000 trees and 24,000 under; 100 to 240 palms, two renderers each, not instanced |
| **Rocks** | With their island | All an island's rocks merged into one near and one far mesh in its `LODGroup`, near to 800 m (1.6 km at the LoD bias of 2) | Up to 700 rocks an island |
| **Boats and ships** | Always, while they exist | None to draw; physics and sail shaping every fourth frame past 300 m (`Boat.cs:132`) | The ship about 46,000 to 48,500 triangles in eight meshes (budget 60,000); other players' boats the same |
| **Props and loose things** | With the village or the city | Village's one cull; city furniture tiles; loose things none (`CreatePrimitive`, a draw each) | A draw a loose thing |
| **People** | City people within the city | Instanced; about 700 triangles near, a 40-triangle shape past 45 m, none past 150 m (`PeopleShapes.cs`) | At most 120; players' bodies a skinned model, no levels |
| **Smoke and lights** | The village's smoke and glow; the city's try-works smoke; lamps by the hour | Smoke is the one part of a city drawn from far off; the village's glow quad sized to be seen to 2.7 km; city lamps a point light each, not by distance; no lit windows | Smoke up to 360 particles a column, 50 s life |

**What the survey found:**

1. A great city has nothing drawn between 2.5 km and its far shape's end but smoke, and the far shape knows nothing
   of it. That is the gap the user saw.
2. The city's recipes already hold a cheap level nobody draws: every `KitRecipe` has a `block` list (12 to 24
   triangles a building), costed by `KitCityCost` (C31) and drawn in the core's pictures, never in Unity. C31 already
   planned three city levels: whole within 150 m, blocks to 2 km, and from 2 km "a roof's quad a building raised into
   the island's far shape, with its great building and towers as blocks", 3 draws (the far mesh, the landmarks, the
   night's lights).
3. The city's "far" tile is not cheap: it is the near mesh less its round bones and furniture. Its switch at about
   300 m is a hard swap (no cross-fade).
4. Most kinds already have two shapes from the same code (`ForestShapes.Of(kind, whole)`, `PalmShape.Build(near)`, the
   rocks' near and far, the people's far shape, `KitMesh`'s `plainBones`); what is missing is the farthest level and a
   fade between them. Boats, the village's huts, loose things and the players' bodies have none.
5. **Nothing measures draws or triangles.** `FrameMeter` and `bench.mjs` measure frame times; no `ProfilerRecorder` reads
   batches, SetPass calls, triangles or mesh memory, and the audit's per-band budget (2026-11-22) was never set.

## 2. One stand-in system

### The levels

A thing's **stand-ins** are its cheaper shapes by distance, each made by the same recipe as its whole shape, on a
worker, when its island is made or raised (or, for a boat, when it is built). Four levels:

| Level | What it is | From the eye | Drawn by |
|---|---|---|---|
| **Whole** | The recipe's full shape, as today | to its own near line (150 m for a city's buildings, C31; 240 m a tree; 140 m a palm; 150 m a boat) | the thing, in an `LODGroup` |
| **Plain** | The same parts with their small ones left out and round ones squared (`KitMesh.plainBones`, `leavesWithin`; `ForestShapes` plain; a boat's parts as boxes) | to 600 m | the same `LODGroup` |
| **Block** | The recipe's `block` list: a box and a roof a building, a crown and trunk a tree, a hull, mast and sail a boat; merged by 64 m tile or by quarter, one draw a look | to the island's hand-over (the shown island's edge, 2.5 km) | the same `LODGroup` |
| **Far** | Part of the island's far shape: a building a roof quad on its walls' height, its landmarks (the great building and anything 12 m or higher, C31's `LandmarkHigh`) as blocks, its night lights as points | from 2.5 km (fading in across 2.5 to 2.0 km with the far shape) to where the far shape is no longer seen | `FarShapes`, with the far shape |

The distances are metres, kept in one plain table (`StandIns`, beside `Reach`, in the core with its tests, T12), each
kind's line set from its size, and turned into `LODGroup` shares by `Reach.Share` as the ground's are, so the field of
view and the quality setting's LoD bias do not move them.

### A city's skyline and the far shape

The city's far level, its **skyline**, is a merged low mesh drawn beside the island's far shape, not baked into it
and not impostor cards:

- **Not baked:** the far shape is made from the island's plan on the far module's workers and swapped in place by
  `Detail`; the city's plan comes later and from another module (`city` uses `far`; `far` uses only `world` and
  `landplan`, `tools/work/modules.txt`). Baking it in would make the far module reach into the city's recipes or
  remake the island's far shape when the city's plan arrives.
- **Not impostor cards:** a card is a picture, so it needs rendering it from the near city (a camera pass the far
  field forbids reading back, D20) or painting by hand, and it shows its flatness as the boat sails round a 600 m
  city. A roof quad a building is 2 triangles: 300 buildings are 600 triangles, under C31's 2,000 bar with landmarks.
- **So:** the city module makes the skyline (positions, a colour a vertex from `CityLooks.ColourOf`) from its plan's
  plots and recipes' `block` lists on a worker, and hands it to the far module through a face of its own
  (`FarShapes.Beside(island, mesh)`), which draws it with the island's far shape: the same shader, air and haze
  (`Air.hlsl`, D20), bend of the world, pull, and the same `_FarLeft` fade across 2.5 to 2.0 km. Three draws a city:
  the skyline, its landmarks, its night lights (C31's `FarDraws`). A plan that is not made yet draws no skyline; the
  skyline fades in over its first 2 km so it never appears in a frame.

The laid city is already drawn under the fading far shape across the band (F44), so the skyline hands over as the
island's ground does. Because the skyline's heights come from the same `block` lists the block level draws, the roofs
stand where the block tiles' roofs stand.

### No pop between levels

- **Far to the island (the band, 2.5 to 2.0 km):** F40's way, kept: both drawn, the far shape and the skyline fade out
  by alpha over the shown island. The survey (T130) counts it: F40 took Rik's hand-over from 29 patches to 3.
- **Within a shown island (whole, plain, block):** Unity's `LODGroup` with **cross-fade**: `fadeMode` cross-fade,
  `animateCrossFading` on with about half a second (`LODGroup.crossFadeAnimationDuration`), each of our opaque shaders
  given `LOD_FADE_CROSSFADE` (URP's `LODCrossFade.hlsl` dither) for both levels in the swap. A dither over half a second
  holds for fewer than T130's six frames either side, so the survey does not count it as a pop; a swap of one frame is
  what it counts.
- **Things that just stop** (plants past 220 m, people past 150 m, loose things): fade by the same dither to nothing,
  or hand to the block level of what they stand in.

### `LODGroup` or our own showing

Both, each where it fits the rules:

- **Inside a shown island, `LODGroup`:** the island's things exist as objects there already, the ground, palms and
  city tiles use it, its cross-fade is free on the GPU and it costs nothing on the main thread. Its shares come from
  metres (`Reach.Share`), so the rule "distances in metres in `Reach`" holds.
- **Beyond, our own showing (`FarShapes`, `Islands`, `Reach`):** past 3.2 km an island has no objects (it is dropped at
  4.6 km), its far shape is made on workers and drawn by `Graphics.RenderMesh`, and D20 says the far field is drawn from
  the world and hazed by the air alone. A `LODGroup` there would mean keeping objects for 97 islands. The skyline rides
  that path.
- **Boats** have no island: a boat gets its own `LODGroup` for whole, plain and block (it is near the eye, in the middle
  band), and past the shown island's line (2.5 km) its block is drawn by the far path as a far thing, hazed by the air.

Every level's shader takes the air's haze (`Air.hlsl`), and a new far file takes a row in `tools/work/layers.txt`; the
lint's far rules (`work/rules/far.mjs`) apply unchanged.

### The budget, and how it is measured

The Mac is the bar (its kept bench lines are 17 to 35 fps at 2560x1440, already under the 60 fps the rulings set),
so the stand-ins must lower the cost of what is seen, never raise it:

| Band | A city (C31's bars) | Everything else in view |
|---|---|---|
| Whole, within 150 m | 150,000 triangles, 100 draws | as today |
| Plain and block, to 2.5 km | 20,000 triangles, 30 draws | a tree 140, a boat at most 3,000 plain and 200 as a block |
| Far, past 2.5 km | 2,000 triangles, 3 draws | one draw an island, as today |

Memory: a city's skyline about 50 KB and its block level about 0.5 MB; under 8 MB of stand-ins in all at once.
Measured by:

- **Draws and triangles:** `FrameMeter` gains `ProfilerRecorder`s for draw calls, batches, SetPass calls, triangles and
  mesh memory (Unity's render and memory counters; if a release build reads zero, the bench runs a development build
  for those views), written beside the frame times, so `bench.mjs` keeps a line for them as for fps.
- **The city's own:** `-city-weigh` (`CityWeighed`) counts each level's meshes, triangles and bytes.
- **Pops:** `measure/land/survey.mjs` and its arrival film (T130, T131) on the views each task names: 0 patches at each
  hand-over.
- **Frame time:** `bench.mjs` on the Mac with a city in view from the sea (a new view, `city-sea`), within the 7% rule.

## 3. The order of work

The city's skyline first (the user's ask), then by what the player sees most from the sea: the city coming in, the
boats about them, the trees on every island, the village, then the small things. Each is a task for the curator to
file; the first is F46 itself.

**S1. A great city's skyline (F46).** The skyline and its landmarks and lights beside the far shape; the draw and
triangle counters in `FrameMeter`.
Done when:
- Rik (seed 1) from 10, 5, 2.5 and 1 km, before and after: the city seen from every distance
  (`unity/Builds/pictures/F46/`).
- The arrival film from 6 km to the quay: 0 patches popping at 2.5 to 2.0 km (`survey.mjs`, T131's arrival).
- `CITY WEIGHED` for the skyline: at most 2,000 triangles and 3 draws.
- `bench.mjs` `city-sea` on the Mac within its line; the new counters in its output.
- `work/layers.mjs` names the layers touched (far and middle); lint "no errors".

Built (F46, 2026-11-30): `CitySkyline` (the city's plan and its recipes' block lists; a roof quad and two crossed walls
a building, since a roof quad alone is edge-on from a deck; the great building as blocks; lamp posts, inns' lamps and
fires and smoky works as points), handed by `CitiesInWorld` to `FarShapes.Beside` and drawn with the far shape's
shader (`_Cull` off) and its fade, lights by `FarLights.shader`. Rik: 1,496 triangles and 75 lights (1,646 with the
points), 2 draws by day and 3 at night with the far shape. What the plan had wrong: a city's plan was made only with
its island whole (within 5 km), not at 12 km; the island maker now plans a great city's island with its coarse shape
(`MadeIslands.CityPlanOf`). A release build reads Unity's render counters (draws, batches, SetPass, triangles,
vertices) but not "Mesh Memory" (0): the bench counts the meshes held from their buffers instead. Measured with
`bench.mjs -bench-city` (views of the city nearest home toward home), before with `-no-skyline`.

**S2. A city's block level and its cross-fades.** The recipes' `block` lists merged by tile from 600 m to 2.5 km; the
plain level from 150 to 600 m; cross-fade on every city tile.
Done when:
- Mawas from 2, 1, 0.6, 0.3 and 0.15 km, before and after; the approach film with 0 pops at 600 and 150 m.
- `CITY WEIGHED`: blocks at most 20,000 triangles and 30 draws.
- `bench.mjs` `city-sea` and the main street's frames no worse than S1's.

Built (F47, 2026-11-30): the city's tiles as three levels in one `LODGroup` each, cross-faded over 0.5 s, the lines
in metres in `StandIns` (`Scripts/World/`, tested in the core: `StandInsTests`; not beside `Reach`, which the city's
assemblies may not name) with the LoD bias allowed for; plain (`KitMesh.plain`) and block (`KitMesh.AddBlock`, a
recipe with no block list its box) one mesh a tile in a palette of the looks' colours (`KitDrawn.Paletted`); the
street furniture to 600 m and the signs to 150 m. Rik: block 6,082 triangles in 73 draws (C31's bar 20,000 and 30:
the draws are a tile each; quarters would meet it). Draws from the sea at 1.5 km 3,115 to 1,381. The bench's city
views nearer than about 1 km put the eye under the island's land, so their pictures show nothing of the levels; the
arrival film shows them instead.

**S3. Boats and ships.** Whole, plain and block from each boat's own parts (`ShipParts`, `HullShape`); the block drawn
as a far thing past 2.5 km.
Done when:
- The ship and the canoe from 100, 300, 600 m, 2 and 5 km, before and after; a film of the ship sailing away from
  the dock to 5 km with 0 pops.
- The ship plain at most 3,000 triangles and one draw a look, its block at most 200.
- `make/net.mjs`: the other player's ship the same from both machines.

Built (F48, 2026-12-01): `BoatStandIns` gives every boat not lashed under another (the other players' too) one
`LODGroup`: whole to 150 m, plain to 600 m, block to 2.5 km (`BoatLevels`, metres turned into shares for the field of
view and the LoD bias), dither cross-faded over 0.5 s; past that `FarShapes.Thing` draws the same block in the same
shader to the horizon or the haze. What the plan had wrong: a block drawn in the kit's shader and handed to the far
field across a fading band was seen to change colour and go see-through across the band; the block is instead drawn in
the far islands' shader from 600 m (which now takes the LoD dither), so the far field's copy beyond 2.5 km is the same
picture and needs no band. The plain is one mesh in the kit's stone with a palette of the boat's own looks. Seen in the
Editor: the ship whole 51,132 triangles in 86 draws, plain 814 in 1, block 140 in 1; the village canoe whole 4,166 in
30, plain 756 in 1, block 152 in 1. The film of the ship sent from her pier to 5 km (Editor, about 10 frames a
second, the view narrowed to keep her a third of the picture high): her levels change at 150, 600 and 2,500 m and
`survey.py` counts no pop on her (two one-patch pops in the sea's foam). Two players (`make/net.mjs ... standins`): at
400 m, 1.5 and 4 km both copies draw the host's ship alike (plain, block, far), the same triangles and her block's
corners within 0.2% (the booms' swing a few degrees apart); the test first pictured each look from the next one's eye
(a picture is taken at the frame's end) and now holds each eye a second past its picture. Pictures in `unity/Builds/pictures/F48/` (not in git). An `LODGroup`'s share cannot
pass 1, so with a view narrowed so far that a boat 150 m off would fill the screen her whole level shows past its line;
at the game's own field of view it never does. The steadier parts of the plan stand: the boats' table is `BoatLevels` until
`StandIns` (F47) lands, when its lines can move there.

**S4. Trees and plants.** Cross-fade the forest's whole to plain (240 m) and the palms' (140 m); palms instanced as the
forest is; the home plants and the low growth fade out rather than stop.
Done when:
- The forest island and home from 300, 150 and 80 m, a drift film over each: 0 pops at those lines.
- Palms' draws on home: from about 480 to under 10 (the counters).

Built (F49, 2026-12-01): `TreeLevels` (in the core with its tests) holds the lines and the half-second fade; every
place drawn from a buffer carries a dither band in its bottom row (`TreeLevels.Banded`, `Scripts/Look/Shaders/StandIn.hlsl`), so
`ForestStand` cross-fades a forest square's trees from whole to plain at 240 m (its bushes at 24 m) and thins its low
growth away at 110 m, and `PlantStand` thins an island's small plants away at 90 m and the rest at 220 m, a square
out of the view taking its level at once. The palms are no longer a thing and an `LODGroup` each: `PalmStand` draws an
island's palms from buffers with `Boat/Palm Stand` (Boat/Palm's Lit passes; since B409 each level's five shapes its own
mesh, a draw a shape and part; before it each level's five shapes in one buffer and a palm's corners pulled by its shape), whole within
140 m of each palm and plain past it, cross-faded the same way. Changed the same day: the old palms' 140 m line was
stretched to about 280 m by the PC quality's LoD bias of 2, so moving them to a true 140 m made palms 140 to 280 m off
plain (lighter fronds); asked whether to keep 140 m or the old look, Andrew chose "Whole to 280 m": `PalmWholeTo` was
280 m, and 180 m from 2026-12-12 (the user, C174: the frame rate the bigger home island costs). Measured in the Editor at 150 m off home's shore:
the palms' own draws 959 before, within the frame's noise after (4 calls a frame and their shadows); their
triangles 891k to 431k (the shorter shapes padded to the longest in a level). A palm is 2,781 triangles whole and
806 plain (the mean of its shapes); the forest's timber 1,248 and 140. Pictures and drift films (320 to 60 m) in
`unity/Builds/pictures/F49/` (not in git, `tools/measure/land/tree-standins.mjs`): `survey.py` counts 0 pops on
home and the forest island after, and also 0 before: at the film's 480 by 270 a tree's swap is under its patch's
bar, so the films do not tell the two apart. What the plan had wrong: a palm's draws were 2 a palm (about 960 on
home), not 480. Off: `TreeLevels.Off` (`-no-tree-standins`).

**S5. The village and its huts.** The village's kit parts merged by look (as `KitMesh` does a city's), with plain and
block levels from the same calls; its glow and smoke as today.
Done when:
- The village from 50, 200, 600 m and 2 km, before and after; the approach film with 0 pops.
- The village's renderers from about 500 to under 30.

Built (F50, 2026-12-01): `VillageStandIns` merges the village's kit parts, once laid, by material (and shadow) with
`Mesh.CombineMeshes` into one `LODGroup` about its fire (`VillageLevels`, in the core with its tests): whole to 150 m
(91,798 triangles in 9 draws), plain to 600 m (the parts 0.5 m long and 6 cm thick and up, a round one a prism; 8,362
in 6), the block to 2.5 km (each hut's wall a prism, the shelter's posts, the dock's boards and piles, the clearing,
laid by the same calls in `Village` as the whole; 492 in 4), dither cross-faded over 0.5 s. The thatch stays the kit's
instanced draw: frayed to 600 m and a plain cone in the same straw past it (`ThatchShape.Plain`, 36 triangles a hut's
roof), cross-faded by the trees' dither band (F49) in each roof's place (`BuildingKit.BandRoofs`). The shrine's bowl and
calm stone on the hill are merged apart, drawn at every distance as before; the glow, the smoke and the flames are as
they were. The village's renderers drawn: 800 of 823 before, 26 after; the frame's draws in the Editor from the sea
2,059 to 279 at 50 m, 1,812 to 274 at 200 m, 1,827 to 217 at 600 m. Sharp narrowed drifts (1920x1080, down on the huts
from inland, the palms and the smoke hidden): across 600 m the largest jump 9.71% of the picture before (the old
thatch, drawn only within 600 m of the eye, appearing in a frame at 613 m) and 0.08% after; across 150 m 0.13% before and
0.10% after, neither at the line. The approach film from 2.2 km to 40 m: `survey.py` 0 pops before and after (as F49
found, a film at 480 by 270 does not tell them apart). Pictures in `unity/Builds/pictures/F50/` (not in git,
`tools/measure/land/village-standins.mjs`). What the plan had wrong: the block's roofs in the kit's thatch material
read far darker than the frayed straw (a mean of 123, 103, 59 against 184, 156, 105 at 600 m), so the roofs took a
plain level of their own in the straw's colours; `KitMesh` was not reused (it lays a city's `KitRecipe`s, in the island
maker's assembly, and the village is laid from the kit's parts), so no city class is named outside the city; an
`LODGroup`'s share cannot pass 1, so the village's group is sized 2 m (`GroupSize`), which keeps its lines in metres in
views narrowed to a few degrees (the boats' are not). Off: `VillageLevels.Off` (`-no-village-standins`), turned at run
time too (the parts' renderers are turned off, not destroyed).

Changed after (F50, 2026-12-01): the whole level now runs to **300 m**, not 150 m (Andrew: "Keep detail to 300 m";
`VillageLevels.WholeTo`, `VillageLevelsTests`); the plain level runs from 300 to 600 m and the rest is as above. A sharp
narrowed drift across 300 m (1920x1080, 9 degrees, from 430 to 250 m looking down on the huts from inland and 200 m up,
no sea in the box, the palms and the smoke hidden): the largest jump 0.16% of the picture before and 0.20% after, both
at 283 m (the same frame in both runs, not the stand-ins), so no pop at the line. The 200 m stills, clock and weather
held, now show the whole village before and after (the frame's draws 1,818 before, 251 after).

**S6. Rocks, props, loose things and people.** Cross-fade the rocks' near and far at 800 m; loose things and city
furniture cross-faded to nothing by their size; the city's people faded at 45 and 150 m; the players' bodies a plain
stand-in past 150 m.
Done when:
- A drift film over a rocky shore and down a city street: 0 pops at those lines.
- A walk through the village: no draw counted for loose things past their line.

Built (F51, 2026-12-01): `SmallLevels` (in the core's world module, with `SmallLevelsTests`) holds the lines and
`SmallStandIns` keeps each small thing's `LODGroup` to them (shares turned from metres for the view and the LoD bias,
each change a dither cross-fade over 0.5 s). **Rocks:** an island's near and far ground and rocks were already one
`LODGroup` (`GroundLookStep`); it now cross-fades (`Land.shader` takes `LOD_FADE_CROSSFADE` in all four passes) and is
sized 2 m (`GroundGroupSize`) so its share stays under one in a narrowed view. `RocksNearTo` is 1.6 km from the island's middle, where
the line always was at the game's view (Andrew, 2026-12-01: "Keep 1.6 km"), now said in the game's own metres: the
ground's group turns it into a share with the LoD bias taken out (`IslandLods.nearAsSeen`, by `SmallLevels.Share`, as
the other stand-ins do), where it was 800 m that the quality's LoD bias of 2 doubled; `RockTests` holds the line at
1.6 km at a bias of 1 and of 2; measured again in play, the line 1,600 m in a 60 degree view, the sharp drift's largest
jump 1.57% before (at the line) and 0.02% after (home: 173 rocks, 85 small ones drawn near only). A sharp drift at 3 degrees across it, down on a knot of small
rocks above the beach (no sea in the box): the largest jump 1.40% of the picture before (at the line), 0.02% after.
**Loose things:** each one an `LODGroup` of its own, its line 150 m a metre of its longest side, 30 to 600 m (a mould
40 to 50 m, a torch 120 m, a log 600 m); aboard a boat it is left out of the boat's own stand-ins. A walk from the
village's dock head through the fire to 170 m inland, looking at the fire, 16 stops: 66 loose things in view past
their line, all 66 drawn before (98 renderers), none after; the 64 within their lines drawn both times. **City
furniture:** each 64 m tile split by its pieces' size (to 1, 2 and 4 m), each class faded to nothing at 150, 300 and
600 m from the tile's middle; larger pieces keep the old cull (Mawas: 29 tiles of the 2 m class, 20 of the 4 m, none
of the others). **People:** across 45 m each figure's whole and far shapes cross-fade in complementary parts of
`PersonFade`'s dither (`_FadeFrom`), in sixteenths; past 150 m they already faded out (C57). **Players' bodies:**
another player's body (`RobotBody`, not one's own) cross-fades to the people's far shape at 150 m, its body and legs in that player's own dye (the colour of their belt and bands, so they are told apart from afar; Andrew, 2026-12-01: "Match their clothes") and only its head in the skin, and out at
600 m (`BodyPlainTo`; nothing drew it plain before). Pictures and films in `unity/Builds/pictures/F51/` (not in git,
`tools/measure/land/small-standins.mjs`). What the films could not tell apart: the city's people and furniture and the
body, at 1920x1080 with a narrowed view, showed no pop at their lines before either (a figure's swap at 45 m is under the
jump measure; the largest jumps in the people's drifts, 1.2 to 1.35%, are the view shifting in one frame in both runs,
not the people), so their proof is the stills and the counts. Off: `SmallLevels.Off` (`-no-small-standins`), turned
at run time too.

Mended (#1766, 2026-12-26): the village's and the cities' farther levels are painted from the whole houses (`unity/docs/building-kit.md`, "Houses from afar"). Past 600 m a city's building has some 60 triangles in its own outline and one picture a city (#477).

**S7. Towns (when they are laid).** A town laid in the sailing world takes S1 and S2 as they are, from its own
recipes; nothing new is built for it. Done when its first laying shows a skyline from 5 km with no task of its own.

## 4. Questions for the user

1. **How far off is a city's skyline drawn?** A city's plan is made when the island maker makes its island (within
   12 km). Recommended: from 12 km in, fading in over the first 2 km; past 12 km a 6 m roof is under a pixel at
   2560x1440, and making cities' plans farther out would spend workers' time on nothing seen.
2. **Should a city's lights show at night from the sea?** Recommended: yes, but only the lamps and fires the near city
   has (C31's third draw); no lit windows, as the city has none close up.
3. **How far is another boat seen?** Recommended: as an island is, until it goes under the horizon or the air hides it
   (a ship's mast about 15 km), as a hazed block; past the shown island's line it is drawn by the far path.
4. **What comes after the city?** Recommended: the order above (boats, then trees, the village, the small things).
   Say if trees come before boats: they are on every island, boats only where the crews are.
