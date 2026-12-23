# D56. One way to make a settlement: a plan laid on a ground it is handed, drawn by one drawer, in the world (2026-12-10)

**Status:** Accepted (the user, 2026-12-10, by three answers: one hand-made village on several islands at first,
yes; made islands turned on with the first village in the world, not before; the first village in the world is the
fjord village); its order amended 2026-12-22 (a second village near home before the fjord's, below). Written by the
curator, 2026-12-10. Asked for by the user's rulings of
2026-12-09 ("start over": the starting village and, when they resume, the cities are rebuilt on the test grounds' way
of building) and 2026-12-10 (the starting island grows). Builds on D18 (one building kit), D22 (modules), D26 and D55
(islands from recipes, and islands fixed by hand), D28 (a village is a major site), D29 (a great site shapes its
island), D30 (ways and earthworks) and D53 (stand-ins at distance). The survey it rests on:
`../studies/settlements-in-the-world/README.md`.

- **The problem:** there are three ways of making a place where people live, and only the oldest is in the game.
  The great cities' way (`CityLayouts`, `CityScene`) is in the world but paused and no longer the look the user
  wants. The test grounds' way (`Grounds/`, `Villages/`, `Things/`: earthwork, households, furniture, gates) is the
  look the user approved, and it lives only in an Editor scene: no walls to walk into, no distance levels, a shader
  of its own, seven plan types that share nothing but their drawing, each tied by name to one hand-shaped ground.
  The starting village's rebuild (C149) is a third, joined to the land by hooks written for the home island alone.
- **Decision:**
  - **A settlement is one plan type.** A farmstead, a hamlet, a village, a quarter, a town, and later a great
    city's quarters are each a `SettlementPlan`: its pads, its buildings (each with its household and trade), its
    bounds and the ways through them, its ways, its yards and things, its works, and its ground map (trodden, worn,
    damp). That is what `VillageDrawing` is today, moved from the drawing step to the plan. The seven village plans,
    the fishing quarter, the fjord town and the starting village become **makers** that give one.
  - **A plan is laid on a ground it is handed, never one it names.** A small face (`ISettlementGround`: the height
    at a place, the water, the ground's wetness and look, a seed, the bounds the plan may use) is filled by a test
    ground, by the home island (`IslandPlan`) and by a made island (`IslandShape`). No maker reads a static ground.
  - **A settlement brings its site's landform with it.** The hand-shaped grounds are the thing the user approved,
    so they are kept: a ground (the fjord's delta, the field's lane and brook, the cove) becomes a **site ground**,
    a patch in its own frame that an island's shape keeps exact inside a kept area and blends into outside it, as
    the grown home island keeps the village's corner (C151) and as D29 says of a great site. An approved village
    goes into the world as it was approved. Variety comes from the seed and never from chance (D2): which site
    ground an island gets (by its biome and D28's tiers), turned and mirrored, its households, ages, states and
    things from the seed, its ways swayed by it. A maker that lays a village from rules on any ground is later
    work, brought forward only if copies show (see "Reopen if").
  - **One drawer.** `SettlementDrawn`, a module of its own below the city, turns a plan into the kit's meshes
    (`KitDrawn`) with what play needs: solid walls, floors and steps, doors and rooms with their beds
    (`RestingPlaces`), hearths lit by the clock, D53's levels (whole, plain and block by `KitLevels`' tiles; far as
    part of the island's far shape), its earthworks cut into the island's heights (`GroundWorks`) and its ground
    map handed to the island's ground and grass (the seam C149 made: `VillageWorks`, `VillageGroundOf`, widened
    from the home island to any island). The test-ground scene becomes that drawer on a test ground: a workbench
    for judging a settlement, no longer another way of drawing one.
  - **One kit** (D18 held). The kit is `KitParts`, `KitMesh`, `KitDrawn` and `CityLooks`; it moves out of the
    paused city's look into a module of its own that every settlement stands on. `Land/BuildingKit` ends when the
    round huts are kit recipes. Thatch is one shape. A pad's earthwork is `GroundWorks`; levelling at an island's
    scale stays `Earthwork`. A household's things are `ThingKit` with `InteriorPlan` and `YardPlan`.
  - **The order of work,** each step in the game before the next starts:
    1. the grown home island swapped in, and the starting village (C149) on it by the seam it has;
    2. the drawer cut out as its module, with walls, rooms, beds and D53's levels, and the starting village moved
       onto it (nothing seen changes; the test is that no picture moves);
    3. one test-ground village in the world: the fjord village on a fjord island fixed from home (D55's way), its
       ground a site ground in the island's shape;
    4. the other villages by biome on made islands: D28's "village" site given its work, a site ground by biome;
    5. the fjord town, the first settlement of a town's size, held to D53's bars;
    6. the great cities resume as quarters of settlement plans laid on `CityLayouts`' streets.
  - **Not done by this:** no old village's or city's look is carried over (ruling of 2026-12-09). The bone
    hinterland's villages, `TownPlans` and the cities' fourteen waiting tasks stay as they are until step 6.
- **Why:** the look the user approved cannot be sailed to, and every new village adds to the code that will have
  to be joined later. C149 showed the join is small when the plan is plain and the ground is handed in. Keeping
  the hand-shaped grounds exact is the fastest way into the world and the only one that keeps the approved look
  without a second round of judging; D29 and D55 already allow a site to shape its island and an island to be
  fixed by hand. One drawer means colliders, rooms, levels and the ground's blend are built once.
- **Reopen if:** the same village met on a second island reads as a copy however it is turned and peopled (then
  the maker from rules comes forward); a site ground cannot be blended into an island without a seam the eye
  finds; the drawer cannot hold the fjord town within D53's bars; or the user would rather every village were
  made from rules from the start.
- **Amended (2026-12-22): a second village first, on an island of its own.** The user, asked whether there should be one:
  "Yes, on its own island": near enough for the first raft, about ten minutes with time sped up, to sell coconuts and
  fish and carry parcels to. So one step comes before step 3 of the order of work: a small village of the island people
  on a palm isle about 7 km from home, the isle fixed from home as the valley isle is (D55's way), the village drawn by
  the one drawer of step 2 (#1571: the isle, the village's plan and its trade, in the core). It is the first other
  village a crew reaches; the fjord village comes after it.
  - **Not said by the answer:** whether the made islands are turned on with this village, now the first, or still with the
    fjord's. The answer of 2026-12-10 was "With the first village", when that was the fjord's. They stay off until the
    user says.
