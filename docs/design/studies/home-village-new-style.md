# Should the home village get the new building style? (a study, 2026-12-10)

The user asked whether the starting village, the one by the first dock, should get the building style made on
the test grounds this week (2026-12-09's rulings: built into the ground, households' things, ground cleared
before building, no outside stain inside). This study answers piece by piece. It writes no code.

**The short answer: yes, but only the parts that are about the ground and about people living there. Not
the stone cottages, not the earthwork, not the gabled roofs.** The home village keeps its round palm and reed
huts, its round thatch that moves in the wind, its fire, its shelter and its dock. What comes over is how those
huts meet the ground (worn paths, damp at the foot, plants tucked in, a stain low on the walls), and that
someone lives in each one (their things inside and out, a hearth that glows at night). Most of that can reuse
what the test grounds built, but it must be fed by the home village's own plan and its own plants and stuff.

## What the two places are now

**The home village** (`unity/Assets/Boat/Scripts/Land/`, built by `Village.Start`, `Village.cs:76`):

- One level round of ground, 18 m across its middle, eased into the island beyond it
  (`LandPlan/IslandPlan.cs:364-365`, levelled in `IslandPlan.cs:643-648`). Every hut stands on that flat.
- A clearing of trodden earth: one flat disc 8 m round the fire, its shadow off (`Village.cs:98-100`).
- Six round huts, 6.5 to 8 m across, in a ring 12.5 to 13.5 m from the fire, doors to the fire
  (`HutPlan.cs:32-44`). Walls are woven reed panels (the kit's mat look) with a lashed post at every second seam,
  the posts sunk 0.2 m (`Village.cs:290-320`, the post at `:316`). Floor a raised disc of trodden earth 0.1 m up
  (`:276`), a plank threshold (`:307-311`).
- Inside each hut (`Village.cs:322-378`): eight rafters lashed at the knee, a ring of hearth stones, never lit
  (`:343`), three sleeping mats (`:344-350`, placed by `VillageLayout.cs:19-21`), a net hung from a rafter
  (`:351-367`) and a bundle of flax (`:368-377`). Every hut holds the same.
- Round thatch on every hut and a four-sided one on the shelter, frayed, five courses, stirring in the wind
  (`BuildingKit.Pitch`, `BuildingKit.cs:177`; the shape in `ThatchShape.cs`), drawn by the trees' shader.
- The fire: a ring of stones, three logs, four log seats round it, a bench, the game post and the race stake,
  smoke and a glow seen from 2 km (`Village.cs:119-147`, `VillageLayout.cs:7-13`).
- The dock, its piles, bell, torches, the flax rack, the loom under the shelter, the new mast, the canoe yard
  (`Village.cs:149-160`, `:380-540`).
- Nothing grows in the village: grass is kept out to 1.25 times its round (`Look/GrassPlan.cs:58-63`), plants,
  rocks and loose things to 1.6 or 1.7 times (`LandPlan/InlandPlants.cs:213-216`, `BeachPlants.cs:237-240`,
  `IslandRocks.cs:315-318`, `Land/Strewn.cs:91-92`), palms to 1.25 times (`PalmGroves.cs:44-48`). So the huts
  stand in a bald round about 22 m from the fire, with a hard ring where the grass starts.
- Its people (9 to 12, one or two a hut) are counted only by the economy (`Goals/Settlement.cs:3`, its jobs
  `:14`); no hut knows who lives in it.
- Drawn by distance (`VillageLevels.cs`, `VillageStandIns.cs`): every kit part merged by look into one group,
  whole to 300 m (9 draws, about 92k triangles), plain to 600 m, a block to 2.5 km.
- The ground is the island's own: `Land.shader`, its colours from a 3 m grid, with the palms' shade map
  (`Land.shader:29-30`, 0.5 m texels: darker earth round each palm's foot, `docs/islands-and-land.md` "palm
  shade") and the hill path's worn earth in the vertex colour (`Land.shader:304-306`).

**The new style** (`unity/Assets/Boat/Scripts/IslandMaker/City/`, drawn only in the test grounds' own scene):

- Level pads cut into slopes and filled below, with scars and retaining walls (`Grounds/GroundWorks.cs:98-130`).
- The ground under and round each house cleared of grass, stones and plants, with a ragged margin of bare
  trodden earth fading out to 1.9 m (`Grounds/WorkedGround.cs:334`, `:370-376`).
- A damp band on the ground 1.3 m round every wall foot, greener 2.9 m out, wetter under the drip line
  (`WorkedGround.cs:127`, `:254-272`).
- Plants tucked at wall feet (nettle, dock, fern, rush, tussock) and fallen stones at stone walls
  (`WorkedGround.cs:380-436`), spoil heaps below cuts (`:446`).
- A stain on the built things low over the ground, splashed dirt and blots of moss fading up 0.3 to 0.85 m,
  and fine streaks down limewashed walls (`Materials/Shaders/KitGround.hlsl:1`, `:49-100`), switched on by
  handing the kit a height map (`Materials/KitGroundStain.cs:8-15`); a hollow home's inside lining kept clean of
  it (`KitGround.hlsl:76`).
- Stone, cob, log and plank cottages with quoins, sills, plinths and steps (`Grounds/CottageDress.cs:4-10`).
- Gabled thatch copied from the home huts' thatch, in courses with a straw palette of fresh and old
  (`Grounds/GabledThatch.cs:4-9`, laid by `Grounds/CottageRoof.cs`), standing still.
- A household for each cottage by its trade (`Things/CottageHousehold.cs:4`), its things laid inside
  (`Things/InteriorPlan.cs:119`, for a rectangular room) and in its yard (`Things/YardPlan.cs:53`, for a plot
  with a rectangular house), from a catalog of things (`Things/ThingKind.cs`, `Things/ThingKit.cs`).
- Hollow cottages: an open doorway, lined walls, the floor worn along the household's ways, embers and a point
  light in the hearth, soot near the hearth and under the roof (`unity/docs/building-kit.md`, "Drawn on the test
  grounds").

## Piece by piece

Size: **small** is a day or less for one builder, **medium** two or three days, **large** a week or more. "Cloud"
means plain code a cloud builder can write and test; "PC" means it needs the Editor and pictures.

### 1. Pads cut and filled (earthwork)

1. **Now:** the whole village sits on one flat round, already levelled (`IslandPlan.cs:643-648`); every hut
   is on it (`HutPlan.cs:32-44` keeps the ring inside 18 m).
2. **Come over? No.** There is no slope to cut. A beach village on sand would not dig terraces, and the flat
   round already does what a pad does. The one thing worth taking is the idea that a floor sits a little up
   from the ground round it, and the huts already have that (the 0.1 m earth floor, `Village.cs:276`).
3. **Touches:** the island's height (`IslandPlan.Height`), which the dock, the hill path, the grass, wet sand,
   footprints, the saves' places and the scripted run all read. **Risk to the golden views: high** (the dock,
   the hill, the hut). **Frame rate:** none.
4. **Size:** large, for nothing the player would miss. Leave it out.

### 2. Ground cleared before building, with a worn margin

1. **Now:** the opposite problem. The whole round is bald (grass gone to 22.5 m from the fire,
   `GrassPlan.cs:58-63`; plants to 29 m, `InlandPlants.cs:213-216`), and the clearing is one hard-edged earth disc
   (`Village.cs:98-100`). Nothing says "this ground was cleared for this hut"; it says "nothing grows here".
2. **Come over? Yes, turned round.** The rule "each footprint cleared, a ragged margin of bare earth fading into
   the grass" fits the home village if the blanket bald round shrinks to what people actually wear bare: each
   hut's footprint and a ragged margin of 1.5 to 2 m, the fire's round, the paths between doors and to the dock
   and the beach. Between and behind the huts, where the island is green, grass comes back. **Sketch:** a small
   plain map of the village (like the palms' shade map: 0.5 m texels over about 60 m square) worked out from
   `HutPlan`, `VillageLayout` and the dock's line: one channel how bare the ground is. The ground's shader reads
   it as it reads the palms' shade; the grass's clear test reads the same map instead of the round. Palms, rocks
   and loose things keep their wide clear round (they are not the problem, and moving them moves the dock's
   view).
3. **Touches:** `Land.shader` (one more map read, as the palms' shade), `GrassPlan`'s clear rule (the village's
   own case only), the clearing disc (taken out or faded at its edge). Shared with every island only through
   the shader; the map is the home island's alone, so another island draws as before. **Golden views:**
   `village-hill` (looks down on the village) will move; `village-from-sea` may; `hut-inside` a little through
   the doorway. **Frame rate:** one texture read on the ground; more grass blades in the village where grass
   comes back (small, the grass is cheap shells), watched on the bench's `village-night` and `island-ashore`.
4. **Size:** medium (cloud: the map and its tests; PC: the shader and the grass's rule, the pictures).

### 3. Contact shade on the ground at the foot

1. **Now:** none. A hut's wall meets sand or earth with no change in the ground beside it. The only foot shade
   on the home island is the palms' (`Land.shader:29-30`).
2. **Come over? Yes.** The same map as piece 2, a second channel: a damp darker band about 1 m out from each hut
   wall, the shelter's and bench's posts, the fire's stones, the dock's landward piles, fading out raggedly; a
   wetter strip under each hut's drip line (the round thatch hangs 0.6 m past the wall, `HutPlan.cs:7`). Sand
   goes darker and damper, earth darker, never green moss on beach sand; where the ground is green, lusher
   grass in the band, as on the test grounds. The rule stays "from the plan's data, not from screen shading"
   (2026-12-09).
3. **Touches:** the same as piece 2 (one map, one shader). **Golden views:** `village-hill`, `village-from-sea`.
   **Frame rate:** nothing past piece 2.
4. **Size:** small once piece 2's map is there.

### 4. The stain low on the built things, and footings

1. **Now:** the huts' panels start at the ground with no change of colour (`Village.cs:306`, `:312`); the posts
   go 0.2 m into the ground (`:316`), the bench's posts stand in stone footings (`:524-540`), the fire in a
   stone ring (`:120`). The kit's shader already has the stain (`KitGround.hlsl`), but it is off outside the
   test grounds: only the test ground hands it a height map (`City/Scene/TestGroundScattered.cs:130`).
2. **Come over? Yes, the stain; mostly no to the footings.** Turn the stain on over the village: hand the kit
   the home village's heights over a rect about the village. Adapt it: splashed dark sand and damp, little or no
   moss (the three colours are fixed in `KitGround.hlsl:8`; make them settings the village gives, the test
   grounds keeping today's). Write the sea's ground as far below in the height map, so nothing over the water
   (a boat at the dock, the dock's outer piles) is stained; the piles already have their wet sleeve below the
   tide line. The huts' insides must be kept clean (the 2026-12-09 ruling): the panels are drawn both sides by
   one part, so give each hut an inner lining of panels on the clean layer, as the cottages have. Footings: the
   reed huts do not want a stone course. What fits their people is a low ridge of earth and sand banked against
   the panels' foot (a hand high) and the posts already sunk; that ridge is a ground colour in piece 3's map
   plus one ring of the kit's earth look per hut, not a new part.
3. **Touches:** the kit's shader, shared with every built thing and every boat (`Kit.shader` via
   `KitPatches.hlsl:166`). The danger is staining a boat or the wreck: the rect and the sea's far-down heights
   keep it to the village; `node tools/measure/land/kit-shots.mjs <folder> boats|village|huts` before and after
   must show boats and the wreck unchanged. The hut lining adds panels and needs its own merged group in the
   stand-ins (the clean layer is a renderer setting), so 2 to 4 more draws in the whole village (9 now).
   **Golden views:** `village-from-sea`, `village-hill`, `hut-inside` (if the lining is wrong, the inside goes
   dark: that is the test), `dock-noon` and `dock-night` (the landward piles). **Frame rate:** the stain is a
   few noise reads per pixel on the kit, already paid on the test grounds; the lining's draws; bench
   `village-night`, `dock-night`, `torch-night`.
4. **Size:** medium (PC only: the shader settings, the lining, the stand-ins' group, the pictures).

### 5. Worn rings and plants at the feet

1. **Now:** no worn ground at the log seats round the fire (`Village.cs:126-133`, `VillageLayout.cs:7`), the bench, the game post,
   the gong, the doors; nothing grows at any hut's foot (piece 2's clear rules).
2. **Come over? Yes, with the island's own plants.** Worn rings: bare dark earth in front of each log seat and
   the bench where feet go, round the game post and race stake, the gong, each threshold and the dock's foot,
   all as a third channel of piece 2's map (no new parts). Plants: the test grounds' nettles and docks are
   a cold country's weeds; the home island has its own small plants (`InlandPlants`, `BeachPlants`: ferns, vines,
   sea grass, shells). Lay a few of those, by a fixed hash of the hut, at the backs and sides of the huts and
   by the shelter's back posts, never at a door or on a path (the test grounds' "tucked" rule,
   `WorkedGround.cs:438-444`, says where; the island's own lists say what). No fallen stones at reed walls; a few
   loose stones by the fire ring and the bench's footings at most.
3. **Touches:** the map (as 2); the island's plant lists get a list of "at the village's feet" places from the
   village's plan, laid by the same code that draws the other small plants, so no new drawing. **Golden views:**
   `village-hill`, `village-from-sea`. **Frame rate:** a few dozen more small plants inside the 90 m they are
   drawn to; bench `village-night`, `island-ashore`.
4. **Size:** small for the rings, medium for the plants (cloud: the places and their tests; PC: pictures).

### 6. Households' things, inside and out, by trade

1. **Now:** every hut holds the same three mats, a net and a flax bundle (`Village.cs:344-377`); outside there
   are only the shared things (the bench, the seats, the torches' rack, the loom, the canoe yard). Nobody lives
   in a hut by name or trade (`Goals/Settlement.cs:3`).
2. **Come over? Yes: this is what would most make the village feel lived in. But the things must be theirs.**
   Give each hut a household from a fixed hash of the hut, matched to the economy's people (one or two grown a
   hut, children in some) and its jobs (fishing, growing, flax and weaving, canoe building). What fits a palm and
   reed people from today's catalog (`ThingKind.cs`): stools, baskets, clay pots (crocks), buckets, a wash tub,
   a woodpile, a chopping block with an axe, oars, a heap of net, net floats, crab pots, fish baskets, a broom,
   and the toys (ball, spinning top, doll, toy boat, kite, a swing from a palm). What does not: tables with
   chairs, box beds, dressers, chests, spinning wheels, anvils, scythes, pitchforks, barrows, staved barrels.
   New kinds they would need, added at the catalog's end (its rule), each a word in the glossary first: a
   fish-drying rack, a gourd or coconut-shell cup, a digging stick, a carrying pole with two baskets. Inside: the
   hearth stays in the middle of the round hut (not on a gable wall, the cottages' rule); mats at the back as
   now; a low shelf or hung baskets; the trade's things by the door, as if put down. Outside: by the door on the
   shaded side, a woodpile against the side away from the wind, toys strayed toward the clearing where children
   live, a fish rack on the sea side of a fisher's hut. The things drawn in the home looks (log, pole, rope,
   mat, flax, shell, earth for clay), tinted by the home theme.
3. **Touches:** two real walls to get over. First, the furniture kit and both plans live in the island maker
   (`Boat.IslandMaker`), which the land's module may not use (its list in `tools/work/modules.txt`; the land's
   `CLAUDE.md` names what it may reference). That needs the curator's call: let the land use the island maker,
   or move the plain furniture kit to a small module of its own below both. Second, the interior plan lays a
   rectangle and the yard plan a rectangular house on a plot (`InteriorPlan.cs:5-27`, `YardHousehold.cs:4-8`);
   a round hut needs its own small layout (a ring of zones round a middle hearth) and the yard plan a round
   footprint. The things merge into the village's groups by look, so little new drawing cost.
   **Golden views:** `hut-inside` will move (wanted; the user approves the new one); `village-hill` a little.
   **Frame rate:** each thing is a few boxes and rounds (a box 12 triangles, a round 56); six huts of 15 to 30
   things is about 10k to 25k more triangles in the whole level (92k now), no new draws if merged by look;
   bench `village-night`, `dock-night`; `node tools/measure/land/village-standins.mjs` for draws and triangles.
4. **Size:** large in all: the module decision (small, the curator), the new kinds (medium, cloud), the round
   hut's inside and the yards (medium, cloud), drawing and pictures (medium, PC).

### 7. Hollow homes with a lit hearth

1. **Now:** the huts are already hollow and walked into (B234: doorway, floor, wall solid 0.6 m through;
   `HutPlan.cs:7`, `Village.Indoors`), with a ring of hearth stones never lit (`Village.cs:343`). The village has
   one real fire, at its middle (`Village.cs:136`, `:551`), and the four nearest fires are handed to the sea's
   shader for their light on the water (`Village.cs:53`, `:685`).
2. **Come over? Yes, the lit hearth.** Embers in each hut's ring (the kit's ember look from the test grounds),
   and a small warm light over them lit from dusk to dawn by the shared hour (as the big fire and the torches
   are), so at night each doorway glows. The rafters near the peak and the underside of the thatch darkened by
   smoke (soot, as under the cottages' roofs), the mats kept clean. A thin smoke out through the thatch's top
   is a maybe, after the frame rate is seen. The hut fires are not added to the four handed to the sea (they are
   inside and would steal the sea's light from the torches).
3. **Touches:** six more point lights. That is the cost to watch: no shadows from them, and only the nearest two
   or three lit at once (within about 40 m of the eye), the rest embers alone. **Golden views:** `hut-inside` (at
   10 o'clock: embers only), `dock-night` (the village behind the eye: likely unchanged). **Frame rate:** bench
   `village-night`, `torch-night`, `dock-night` must stay inside their lines (221, 221, 195 on the PC).
4. **Size:** medium (PC).

### 8. Weathering

1. **Now:** the dock's planks are already worn pale down their middles and green at their ends (`DockDeck.cs`);
   the huts' reed and thatch are one even colour each.
2. **Come over? A little, and not the limewash streaks** (the huts have no limewash: `KitGround.hlsl:49`'s
   streaks only show on a washed wall, so they would not appear anyway). What fits: the foot stain (piece 4) is
   most of it. Beyond that, huts of different ages: one or two roofs greyer and older, one with a fresh patch of
   new straw where it was mended, and the reed walls a shade paler high up where the sun bleaches them. All from
   the hut's fixed hash.
3. **Touches:** the round thatch is drawn many at once by the kit (`BuildingKit.cs:46-52`), with its colours in
   the shape; an old or mended roof needs a colour per roof in that drawing (small) or a second roof shape
   (more memory). **Golden views:** `village-from-sea`, `village-hill`, `home-from-sea` (the roofs at 1.5 km;
   the plain far roofs, `ThatchShape.Plain`, must take the same colour or the hand-over shows).
   **Frame rate:** none to speak of.
4. **Size:** small to medium (PC).

### 9. The shared thatch

1. **Now:** the huts' thatch is the original: the cottages' gabled thatch was copied from it
   (`GabledThatch.cs:4`), and the huts' sways in the wind, which the cottages' does not.
2. **Come over? Nothing needs to come back.** The home village keeps its round, moving thatch. The one piece the
   cottages added that the huts could use is the straw palette of fresh and old (`GabledThatch.cs:7`,
   `Straw`), which piece 8 would use for older roofs. The gabled shape, the ridge roll and the still roof stay
   on the test grounds.
3. **Touches:** only through piece 8.
4. **Size:** none on its own.

### Not coming over

The stone, cob, log and plank walls, quoins, sills, plinths, steps and chimneys (`CottageDress.cs`), the
gabled roofs (`CottageRoof.cs`), retaining walls, scars and spoil heaps (`GroundWorks.cs`, `SpoilGround.cs`),
field walls, and the cold country's weeds. The home village must not become the test grounds' stone cottages.

## The recommended order

Each task is small enough to picture before the next, and each needs the user's yes on the pictures before it
merges, since all but the first move views the user approved. The PC takes the pictures (below) before the
first and after each.

0. **Pictures first** (PC, small, a chore). Take the golden views and the eye-height set below on develop's
   tip and keep them as the "before". *Done when:* the set is in the task's folder and the user has it.
1. **Worn paths and rings, the bald round softened** (pieces 2 and 5's rings; cloud plans the map, PC draws it;
   medium). *Done when:* standing at the fire, a player sees bare paths worn from each hut's door to the fire and
   to the dock, darker trodden earth in front of each log seat and the bench, and grass coming back between and
   behind the huts; there is no hard round edge to the clearing.
2. **Damp at the foot** (piece 3; small). *Done when:* standing 3 m from a hut, the ground darkens and looks
   damper toward its wall all round, wettest under the thatch's edge, and the same at the shelter's posts and the
   bench's feet.
3. **Plants at the feet** (piece 5's plants; medium). *Done when:* a few of the island's own ferns and small
   plants stand at the backs and sides of the huts and the shelter's back posts, none at a door or on a path, and
   two huts' feet never look alike.
4. **The stain low on the huts** (piece 4; medium). *Done when:* each hut's reed wall is darker and splashed
   with sand for the first hand or two above the ground, fading upward unevenly, and the dock's landward posts
   the same; inside a hut nothing is stained; the boats at the dock and the wreck look exactly as before.
5. **Lit hearths** (piece 7; medium). *Done when:* at night from the fire, each hut's doorway glows warm; inside,
   embers lie in the hearth ring and the rafters are dark with smoke near the top; by day the embers glow faintly
   and there is no light.
6. **Who lives in each hut** (piece 6; large, in three tasks: the curator's module call; the catalog's new
   kinds and the round hut's layout, cloud; the drawing, PC). *Done when:* walking into each hut shows a
   different household: a fisher's with a net heap, floats and a fish basket by the door; a weaver's with flax
   and baskets; a family's with a toy on the floor and a ball or toy boat out in the clearing; and nothing a
   palm-and-reed people would not have (no tables and chairs, no box beds, no barrels).
7. **Older roofs** (pieces 8 and 9; small). *Done when:* from the hill one or two roofs are greyer than the rest
   and one shows a fresh mended patch, and from the sea at 1.5 km the roofs do not change colour as they pass
   from near to far.

Leave out the earthwork and the cottages' walls and roofs (above).

## Pictures the PC takes before and after each task

**The golden views** (`tools/check/golden-views.txt`, `node tools/check/golden.mjs take` then `compare`). Those
that look at the village and may move: `village-hill`, `village-from-sea`, `hut-inside`, `home-from-sea`,
`dock-noon`, `dock-night`, `second-player`. The rest should not move; if one does, that is a fault.

**Eye-height pictures of the village** (a new views file, say `tools/views/near/home-village-views.txt`, taken
with `node tools/views/views.mjs`; eye 1.7 m, noon, golden hour 17.5 and night 22 unless said):

1. From the fire, looking at the nearest hut's door (the paths, the seats' rings).
2. Between two huts, looking out at their backs and the grass beyond (the softened round, the plants).
3. 3 m from one hut's wall, looking slightly down at its foot (the damp, the stain, the plants), noon and golden
   hour only.
4. From the dock's landward end, looking back up into the village (the piles' stain, the paths).
5. In the doorway of two different huts, looking in (the households, the hearth), noon and night.
6. From the clearing at night, the ring of huts with their doorways (the hearths' glow).
7. From the beach 30 m off, the whole village at eye height (it must still read as the same village).
8. From the hill path's first bend, looking down on it (the same as `village-hill`, at golden hour too).

**Measured each time:** `node tools/measure/land/kit-shots.mjs <folder> boats|wreck|village|huts` (boats and
wreck must be unchanged), `node tools/measure/land/village-standins.mjs <folder>` (draws and triangles of each
level), `node tools/measure/land/hut.mjs --hour 22` (walking in at night), and the frame rate on a build
(`node tools/measure/bench.mjs`), its `village-night`, `dock-night`, `torch-night` and `island-ashore` views
inside their lines.
