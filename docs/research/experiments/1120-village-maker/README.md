# 1120: a village maker of local rules on a ground it has never seen

Issue #1120, from the note on "How Townscaper Works" (Bad North's islands).

## The question

Every village on a test ground is fixed data chosen by hand on its own ground (`FjordVillage` and the five others).
D56's step 10 wants villages laid by biome on made islands, which hand placing can't give. Could a village maker made
of local rules lay a believable fjord village on ground it has never seen? The rules come from Bad North:

1. the landing first;
2. the houses next, each one reachable from the landing as part of the rule, not checked afterwards;
3. what the houses need round them;
4. a readable cover on the ground nobody can reach;
5. the finished plan checked, and remade if it fails.

## What was built

`core/Experiments/E1120/` is a console program on the core.

- **`VillageMaker.cs`** is the maker. It is handed one `ISettlementGround` (heights, water, wet ground, look, seed and
  site marks) and nothing else. It returns the fjord village's own plan words (`FjordVillagePlan`).
  `FjordVillage.Settlement` turns that plan into the same `SettlementPlan` the drawer takes, with its gates cut by
  `Gated`. The rules, in order:
  1. **The landing.** The maker scans the ground at 4 m. It looks for land 0.3 to 2.5 m above the water with
     water at least 1.5 m deep within 30 m, on the open sea (the largest connected water, not a pond) and with
     gentle ground behind it. It scores each by:
     - the gentle dry ground within 100 m;
     - how much open water lies near (so a fjord shore beats a stream bank);
     - turning away from the weather.

     It puts a slipway, one or two boat sheds and a shingle hard there. What it has made at that point is saved.
  2. **The houses.** It builds a walk field from the landing: a 2 m grid where each step may climb no more than 1 in
     3 (`FjordVillage.PathSteepest`), checked halfway along each step. Sea and pads are closed. A stream crossing
     costs extra. Three better houses come first (`Rule.Level`, as the hand village's houses), then 11 to 16
     cottages (`Rule.OnGround`). Each place is scored by:
     - its slope;
     - its aspect away from the weather;
     - its height over the shore (not below 1.2 m);
     - the walk from the landing;
     - for a cottage, being within 16 m of another house (and losing points beyond 30 m).

     A pad is laid along the contour and its door faces downhill. The cut and fill are first guessed from 9
     samples and must be under 2.5 m. **A pad is taken only if, with it closed, every door laid so far is still
     reached from the landing.**
  3. **The ways.** Ways are worn from the farthest door inwards: each door's walk back to the landing, then the
     cells already worn get cheaper, so later paths join the trunk. A run is straightened only where the straight
     line keeps off the pads and stays under 1 in 3. Each way is a path, an alley or a lane by how many doors use it.
  4. **Round the houses.** Each cottage gets a yard (the hand village's cottage-yard shape, with a fence or none,
     by a hash). Each better house gets a garden on the flattest of eight terraces round it, walled like the hand
     village's houses. The walled meadows go on the flattest reached ground near the village. The first goes on
     the best spot; each next one on the flattest free slot beside a meadow already laid, so they tile.
  5. **Cover.** The unreachable land within 40 m of the village gets a cover:
     - steeper than 1 in 1: cliff;
     - steeper than 1 in 3 and rocky: scree left bare;
     - wet: bog;
     - otherwise: trees.
  6. **The check.** Every door must be reached and on a way. Every pad's exact cut and fill (`FjordVillage.PadOn`)
     must be under the bar of 2.5 m. No way may cross a building, and no way may be steeper than 1 in 3 (with 15%
     slack), measured from the door's step. If the check fails, the faulty house's place is struck out and the plan
     is remade from the state saved after the landing. After 12 remakes, or with fewer than 8 houses, the maker
     moves to the next landing.

  Every varying choice is a `Seeded.Unit` hash of the seed and the place (D2).
- **`MakerGrounds.cs`** holds the two grounds the maker is handed:
  - **the fjord test ground**, as `SettlementGrounds` builds it, with seed 1;
  - **the fjord island's second inlet** (`FjordIsland.For(seed)`, C168), a 640 m square round the inlet's head.
    This is ground no hand ever placed a village on. The maker reads it through a cached 1 m height grid and 2 m
    cover grid in the island's site frame.

  The prevailing weather is given to the maker as a site mark (`weather`), the island's own `weather` (the test
  ground is island 1's kept site, so it takes island 1's).
- **`PlanPicture.cs`** draws the hillshades. It is copied from `FjordVillageTool`'s drawing and made to take any
  ground. `E1120Png.cs` is a copy of `core/Islands/Png.cs`.
- **No game type is changed and there are no Trial copies.** The maker only reads `FjordVillage.PadOn`,
  `FjordVillage.Settlement`, `GroundWorks`, `SettlementPlan`, `FjordIsland` and `SettlementGrounds`.

Re-run it with `dotnet run --project core/Experiments/E1120 -- <folder>`. It takes about 18 s and gives the same
pictures and numbers each time.

## What it shows

### (a) The hand-placed village and the rule-made one on the fjord test ground

![The hand-placed fjord village (left) and the rule-made one (right), on the same 210 m of the fjord test ground](compare.png)

Both panels show the same 210 m square. North is up, the river is on the west and the fjord is just off the bottom.

- **Buildings:** red are cottages, yellow better houses, blue boat sheds and purple barns. A white dot is a door.
- **Pads:** a pink outline is a pad cut or filled past 0.5 m.
- **Ways and walls:** tan lines are ways. Pale green with white walls are walled meadows. Yellow rings are gates.
- **Landing and cover:** the red ring is the maker's landing. Dark green dots are trees, light dots scree left
  bare, and dark strokes cliff.

The maker found the same delta and put the same kinds of things on it.

**Alike:**
- boat sheds on the river bank by the landing;
- the cottages in a tight cluster just behind it, on gentle ground, with worn ways joining into a lane to the
  landing;
- a block of six walled meadows tiled on the flattest delta, gated where a way crosses;
- trees on the river's far bank, scree left bare on the scree and a little cliff at the foot of the east wall.

**Different:**
- **The landing is about 75 m further up the river bank** than the hand village's slipway, not at the river's
  mouth on the fjord. The delta near the mouth is too low and narrow for the gentle-room score.
- **The better houses stand on the flat among the cottages.** The hand village puts them on terraces up the
  scree's toe, cut 2.46 m. The maker keeps every house on ground a walker can climb (1 in 3) and so never chooses
  that place.
- **The hand village has much more:** a fish store, a smokehouse, a byre, privies, lean-tos, fish racks, net racks,
  a gut heap and clutter. The maker lays only houses, sheds, yards, gardens, meadows and ways.

### (b) The maker on three made fjord islands' second inlets

![The rule-made village on fjord islands 1, 2 and 3 (left to right), each a 210 m square round the village](islands.png)

![The same three villages on the whole 640 m head of each second inlet](islands-wide.png)

- **Island 1** (the fjord island fixed from home) reads worst. The landing is at the delta's front. The village
  then strings 150 m along the delta's rough western edge: knobbly rock and pools, with 10 of 18 pads cut or filled
  past 0.5 m. One better house stands alone at the far end of a long path. It reads as scattered farms, not one
  village.
- **Islands 2 and 3** read as a village someone chose. The houses cluster on the dry upper delta, both sides of the
  stream on island 3, with the inlet's walls round them. A lane runs 100 to 150 m down to the boat sheds at the
  landing on the delta's front. That is a fair choice where the delta's front is barely above the water. The
  meadows sit round the cluster but mostly don't tile: the stream, the rock patches and the cottages break up the
  slots. Nothing near these two villages is unreachable, so there is almost no cover to read. The rule has nothing
  to say on an open delta.

### The numbers

The hand village's deepest pad is cut 2.46 m and filled 2.47 m.

| ground | doors reached from the landing | pads (cut or filled past 0.5 m) | deepest cut / fill | pads deeper than the hand village's deepest | highest retaining wall (`GroundWorks`) | plans remade before one passed | landings tried | cover laid |
|---|---|---|---|---|---|---|---|---|
| fjord test ground, by hand | 23 of 24 by the maker's walk rule (not the south house) | 45 (12) | 2.46 / 2.47 m | - | 2.81 m | - | - | - |
| fjord test ground, by the maker | 14 of 14 | 19 (2) | 0.84 / 0.92 m | 0 | none | 0 | 1 | trees 964 m², scree 188 m², cliff 72 m² |
| fjord island 1 (home's) | 14 of 14 | 18 (10) | 2.09 / 2.05 m | 0 | 1.27 m | 4 | 1 | cliff 808 m², scree 456 m², trees 484 m², bog 32 m² |
| fjord island 2 | 14 of 14 | 19 (0) | 0.20 / 0.38 m | 0 | none | 0 | 1 | trees 4 m² |
| fjord island 3 | 19 of 19 | 24 (1) | 0.25 / 0.53 m | 0 | none | 0 | 1 | none |

The rule-made plans had 14 to 19 houses, 14 to 19 ways and 4 to 6 meadows, with 10 to 23 gates. Their steepest way
is 1 in 3.1 on island 1 and 1 in 6.6 to 1 in 17.7 elsewhere.

On island 1 the four remakes were three worn paths steeper than 1 in 3 (1 in 2.4) and one cottage pad whose exact
fill came to 2.61 m where the 9-sample guess said it was under the bar. The path faults are finer than the 2 m walk
grid sees. In an earlier version, before the maker knew a pond from the open sea, island 1 also gave up two
landings.

## The verdict: **take it**

Bad North's way works on our ground without a tile solver, and keeping each door reachable inside the rule is cheap.

- **Reachability inside the rule:** every door on every made ground is reached from its landing. Most faults are
  prevented, not found afterwards: only 4 remakes in all, on the roughest ground.
- **Earthwork:** no pad is cut or filled deeper than the hand village's deepest.
- **Speed and determinism:** each ground takes 3 to 5 s and gives the same plan for the same seed.
- **Believable:** the plan reads as a village someone chose on the fjord test ground and on two of the three made
  inlets.
- **Not yet believable:** on rough, broken ground (island 1) the same rules give a straggle, not a village.
- **Thin:** the village is much plainer than the hand-placed one.

So the answer is yes for the siting and the bones (landing, houses, ways, meadows, cover). Tuning and dressing are
still to do.

### The real task

Build a fjord-biome village maker in the game, for D56's step 10: a maker that reads `ISettlementGround` and gives
`FjordVillagePlan` / `SettlementPlan`, as here. It would need:

- **The weather on the ground.** The prevailing weather would be part of the ground it is handed. `ISettlementGround`
  has none today; this experiment passed it as a site mark.
- **A cluster rule.** A village grows from one heart (the landing or the lane's first bend) and stops when the
  next house would stand more than about 30 m from the rest, so island 1's straggle can't happen.
- **Better houses on terraces.** A rule for the better houses that allows terraces reached by flights or a zig-zag
  path up ground steeper than 1 in 3, as the hand village does.
- **A landing that prefers the fjord.** The landing rule should prefer the river's mouth on the open water.
- **The rest of a fishing village.** It should lay what the hand village has: a fish store, smokehouse, byre,
  privies, lean-tos, racks and clutter, each by a local rule ("a fish rack within 30 m of the landing on shingle").
- **Meadows that tile round streams.**
- **The check at a finer grid,** or the paths' steepness measured on the grid the check uses.

## What a Unity builder would still have to do

- **Lay it in the game.** Lay a made plan through `VillageGround` / `WorkedGround` on a made island's ground (the
  fjord island's second inlet is a ready test) and walk it at eye height. Two questions only play can answer: do
  the clustered cottages and the long lane down to the sheds read as one village from the water? Does the cover
  (the trees on the far bank, the bare scree) read as "nobody can go there"?
- **The drawer's village view.** This experiment did not draw the drawer's eye-height village view of a made plan;
  it only drew hillshades.

## Not done, or unsure

- There is no eye-height render (above).
- **The weather comes in as a site mark,** an addition to the ground the maker is handed. On the test ground it is
  borrowed from island 1.
- **Where the maker looked on the islands was chosen for it.** On the made islands I chose a 640 m window round
  the second inlet's head. Searching a whole island is slower (the island's own heights cost about 10 µs each) and
  was not tried.
- **"Doors reached" counts a door on its worn way.** It does not walk the dressed `WorkedGround`.
