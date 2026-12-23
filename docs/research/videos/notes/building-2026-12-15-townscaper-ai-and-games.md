# How Townscaper Works: A Story Four Games in the Making

- **Link:** https://youtu.be/_1fvJ5sHh6A
- **Channel:** AI and Games (Tommy Thompson; 231k followers), with Oskar Stålberg interviewed throughout
- **Numbers:** 234,200 views, 7,800 likes (3.3% of views, high for a long-form breakdown), 140 comments, 39 min,
  2022-03-28.
- **Why picked:** the first `building` note. Four searches (procedural city GDC, procedural buildings, wave function
  collapse town, modular kit level design) turned up Fallout 4's modular kit (GDC, 196k), Spider-Man's Manhattan (GDC,
  89k), Paul Merrell's "Beyond Wave Function Collapse" (28k) and this. This one is the closest to our question
  (villages and towns from parts, laid on ground that varies, by rules, fixed by numbers), and the maker himself
  explains it across three games: Brick Block, Bad North (islands with villages on them) and Townscaper. A channel no
  note has read. Merrell's talk and the Spider-Man talk are kept for later `building` runs.
- **Tags:** houses, ground-works, village-layout

## What it teaches

- **"What happens when things change" (5:45 to 7:00).** Stålberg's rule for all his work: a plain wall is not where
  the interest is; the corner, the place a wall meets a roof, the step where a wall goes up and flat again, the seam
  where one material meets another is where the artist should "comment on the thing that happened". A building tool
  that extrudes a footprint and repeats modules along the walls is fine for ordinary houses and says nothing at the
  changes.
- **Pieces chosen by their neighbours: wave function collapse (10:00 to 14:40).** Bad North has about 300 hand-made
  tiles (rock faces, stairs, beaches, cliff edges). A script reads each tile's edges to learn what may sit beside it;
  the solver starts with every tile possible in every cell (water below, sky above), places houses first, and the
  choices ripple out as constraints (a house high up needs land round it, which needs land leading down to the beach).
  Hand rules keep it from looking generated: no two identical or mirrored tiles side by side; some tiles cover two
  cells so it looks hand-made. It is bad at long thin things (walls, pipes) that must run from somewhere to somewhere.
- **Play's needs built in, not checked after (15:10 to 18:00).** Each tile knows where you can walk in and out of
  it, so the solver only places houses where they can be reached from the beach. The land that can't be reached is
  given forest: "it made it visually obvious that you can't go there". A finished island is validated against hard
  and soft constraints and restarted from a saved state if it fails; small tall islands that need long beaches fail
  most.
- **An irregular grid of four-sided cells (20:20 to 24:00).** For Nightcall, Stålberg bent a quad grid to Paris's real
  blocks and filled each cell with simple buildings: "from the street level you can't really tell at all. You can skew
  the pieces quite a lot before it starts to become a problem." Townscaper makes its grid by splitting a hexagonal grid
  into quads, splitting again and relaxing the points, so its towns bend like old European ones.
- **Corner pieces, not cell pieces (24:00 to 25:00).** Because the cells are skewed, a tile is no longer a whole block
  but one corner of a building (marching cubes' idea): the corners are fitted into each skewed cell, so walls meet
  wall to wall and roofs join whatever the angle.
- **Shape first, dressing after (25:00 to 26:40).** The solver picks a cell's module; dressing (windows, chimneys,
  bushes, benches) is worked out afterwards from the space round it. Windows are cut out of the finished walls with a
  stencil, not built into tiles, so a window is never halved at a corner.
- **"Recipes": rare pieces with strict rules and high priority (27:00 to 30:20).** A garden appears only in a fully
  enclosed flat space (its only edge pieces are against a wall), so it appears however large the space and always
  when you enclose one. Low stone walls appear at a house's corner or where a house's colour changes, read as the
  bounds between properties. "I want the larger shapes to feel very predictable, but the smaller shapes are allowed to
  vary." The rules are meant to be learnable by a player.
- **Read at a distance (30:20 to 32:00).** Scandinavian vernacular was chosen because it is colourful but not
  ornamental: ornament costs polygons and turns to clutter and aliasing when zoomed out; a little abstraction lets the
  player imagine the detail.

## Against ours

Ours: the building kit (`unity/Assets/Boat/Scripts/Kit/`, `unity/docs/building-kit.md`), the cities' plans
(`Scripts/IslandMaker/CityLayouts.cs`, `CityRows.cs`, `TownCore.cs`), the settlements' one plan and its pieces
(`Scripts/IslandMaker/City/Grounds/SettlementPlan.cs`, `QuarterPieces.cs`), the test grounds' villages
(`Scripts/IslandMaker/City/Villages/`), and the plan for settlements in the world
(`docs/design/studies/settlements-in-the-world/`, D56).

- **Ahead (ground first):** our villages are planned from the ground up as real places: every building on a pad cut
  and filled with scars and retaining walls (`GroundWorks`), a household and a trade, ways worn from door to gate, a
  gate wherever a way crosses a bound (`SettlementPlan.Gated`), a cottage dug into its slope. A tile solver over a
  grid gives a toy-like settlement whose ground is made of the same tiles; ours sits on an island made separately and
  answers it. The cities' plans (streets from the ground, quarters, a quay, a wall, terraces with flights) carry far
  more purpose than Townscaper's blocks.
- **Ahead (whole buildings with insides):** our buildings are recipes of real parts (posts, beams, logs, rubble,
  thatch), each a whole building with rooms, doors, beds and a hearth one walks into; a tile set of corner pieces
  can't easily give a cottage a floor plan.
- **Level (transitions between neighbours):** we already do some of what Stålberg calls the changes: two joined
  buildings' eaves are raised to match (`SettlementPlan.JoinEaves`), a roof drops its verge where it abuts another
  (`QuarterPieces.Abuts`), a pad's edge gets a retaining wall, windows are openings placed per wall in the recipe so
  they never fall on a corner. Not as systematic (no rule for a change of wall look between neighbours), but the idea
  is there.
- **Level (fixed, learnable rules):** "large shapes predictable, small ones vary" is our D2 already: every variation
  is fixed by the seed or a hash of the place, never rolled.
- **Behind (villages placed by hand):** every test-ground village is fixed data chosen by hand on its own ground
  (`CoastalVillageData`: "the coastal hamlet's places chosen by hand"; `FieldVillageLayout`, `MountainVillageLayout`,
  `TundraVillageLayout`, `ForestVillagePlan`, `FjordVillage`), and the settlements study names it: "no test-ground
  village can be laid anywhere but its own ground." Step 10 of D56 wants villages by biome on made islands, which hand
  placing can't give. Bad North's way is the missing piece: local rules pick where a building may go (houses first,
  then what they need round them), reachability is part of the rule rather than a check after, failures restart from a
  saved state, and land that can't be reached is given a readable cover (forest) so the player sees why nobody built
  there. On screen: a village on every made island that fits its ground, instead of a handful of hand-made ones.
  Experiment #1120.
- **Behind (gaps along bending lanes):** our houses are rectangles turned to their front. Along a bending lane in a
  town's core a row of rectangles leaves wedge gaps or overlaps at the bend, and the user said after C114's pictures
  that "the lanes still don't read as corridors"; C118 measures it (`CityRows.Fronted`: the share fronted and the
  widest gap). The kit has no four-sided footprint that isn't a rectangle (no skewed or splayed footprint anywhere in
  `Kit/` or the plans). Stålberg's finding is that a building's footprint can be skewed a good deal before anyone sees
  it at street level, which is how an old town's row closes up round a bend. On screen: an unbroken street wall along
  a curving lane. Experiment #1121.
- **Not for us (a tile solver for whole settlements):** wave function collapse over a grid of hand-made tiles. It
  needs hundreds of tiles a style (Townscaper about 500; "two months" a style, the maker says) where we have nine
  cities' and seven biomes' looks; it is bad at long things that run from somewhere to somewhere (lanes, walls,
  quays), which are the bones of our plans; and our buildings have insides. The rule-based placement in #1120 takes
  Bad North's ideas (houses first, reachability inside the rule, readable cover for the unreachable) without the tile
  solver.
- **Not for us (the stencil window):** cutting windows out of finished walls in the shader; our openings are real
  holes one can see and climb through, placed per wall in the recipe, so the corner problem it solves doesn't arise.

## Experiments

- #1120: could a village maker made of local rules lay a believable village on a ground it has never seen, matched
  against the hand-placed fjord village on its own ground?
- #1121: would houses with skewed four-sided footprints close the gaps along a bending lane so it reads as a corridor,
  and does the skew show at street level?
