# Island sizes and shapes, by biome

The user, 2026-12-09: "We can also reshape islands. If we want fjord or tundra, we might need bigger islands." This
study measures what the game holds today, what each biome needs to read as itself, and what it would cost to make
islands bigger. It changes no code. Every number marked *computed* came from the game's own code run in .NET on a
4-core cloud machine (a throwaway console project referencing `core/World/World.csproj`, not committed); the rest are
read from the code and the docs, or are real places' sizes, rounded.

## The question to decide first

**Should the home island grow?** The proposal (section 3, "The home island") keeps the village's corner, the dock, the
reef's gap, the wreck cay and the first crossing exactly as they are, and raises a ridge of about 300 m to the west of the
village, away from every sea lane the game uses, so the island holds the warm zones from the reef to a cloud-capped top.
The island would be about 1.65 by 1.1 km instead of about 240 m across. The other choice is to leave home small and give
the warm zones to a new warm high island within a short sail. Everything else in this study works either way; the order
of the tasks in section 5 depends on this answer, and so does the swap of the new village (C149), whose before and after
pictures should be taken once, on the island it will live on.

---

## 1. Today

### The islands the game lays by default (the islands' plan)

Without the made-islands switch, the sea holds the plan's own kinds (`IslandPlan`, D13) and four hand-made islands.
Within 40 km of home on seed 1 (*computed*): 41 high islands, 31 atolls, 21 sand cays, 9 rocky islets.

| Island | Kind | Size | Peak | Land | Shape | Biome |
|---|---|---|---|---|---|---|
| **Home island** | high | radius 118 m (sampled land: 0.046 km², as a circle of 121 m) | 27 m in the plan, 21.3 m highest point sampled | 0.046 km²; 0.011 km² over 10 m | three hills on a ridge, a reef ring at 190 m with its gap at 131 degrees, the village on its east shore | warm, palms |
| **Wreck cay** (where a new game starts) | cay | radius 46 m | 2.4 m | 0.005 km² | a low sand bank on a reef flat, 816 m north-east of home's middle | warm, palms |
| **Forest island** | tall | 900 by 500 m oval | 150 m (157 m sampled) | 0.343 km²; 0.300 km² over 10 m | a ridge with weather cliffs of 55 m, one cove with the only beach, a valley with a waterfall step of 18 m | temperate forest |
| **Valley isle** | read from its file | 2,592 m square of ground | 164 m | 4.13 km² (as a circle of 1,146 m) | the 5e game's valley in a hill island, landing on its south-east beach | green downs outside the valley |
| High island (plan) | high | radius 70 to 190 m, stretched 1 to 1.7 | radius × 0.2 to 0.42, at most 62 m | about 0.015 to 0.19 km² | hills along a ridge, beaches, most with a reef | warm, palms |
| Atoll (plan) | atoll | reef ring at 150 to 270 m, stretched 1 to 1.5 | none | only the islets on the reef | a ring of reef round a lagoon 6 to 12 m deep, one or two ways in | warm |
| Sand cay (plan) | cay | radius 24 to 60 m, stretched 1.2 to 2.4 | about 2 m | under 0.02 km² | a sand bank on a wide flat | warm |
| Rocky islet (plan) | islet | radius 22 to 64 m | 0.7 to 1.2 × radius (26 to 41 m near home) | under 0.02 km² | a crag out of deep water, no landing | none |

### The island maker's islands (behind the switch)

`IslandRecipe` gives each island a size class, a biome, a landform (dome, ridge, caldera, mesa, spires, twins,
crescent, shelf, rolling), a stretch of 1 to 1.8 and a peak. Size classes (`IslandRecipe.Radii`) and what seed 1's world
holds (547 islands, *computed*):

| Size | Radius range | Seed 1: count, radius (least, middle, most) | Peak (least, middle, most) | Land, km² (least, middle, most) | Farthest reach |
|---|---|---|---|---|---|
| Islet | 25 to 60 m | 164: 22, 38, 68 m | 1, 18, 40 m | 0.00 to 0.02 | 460 m |
| Small | 60 to 150 m | 181: 53, 104, 171 m | 2, 24, 153 m | 0.01, 0.04, 0.11 | 610 m |
| Medium | 150 to 300 m | 137: 131, 211, 346 m | 2, 32, 202 m | 0.06, 0.14, 0.54 | 1,132 m |
| Large | 300 to 560 m | 55: 264, 397, 620 m | 4, 46, 192 m | 0.18, 0.53, 1.43 | 1,672 m |
| Huge | 560 to 900 m | 10: 502, 589, 831 m | 42, 83, 348 m | 0.83, 1.06, 1.85 | 2,520 m |

The peak is the biome's range scaled by size: 0.35 times at 25 m radius up to 1.7 times at 950 m
(`IslandRecipe.PeakForRadius`). The 22 biomes, as written in `Biomes.All` (land is a rough estimate at the range's ends,
stretch 1.2, a dome's share):

| Biome | Radius | Peak | Landforms | Land, km² | Seed 1: count, middle radius, highest peak |
|---|---|---|---|---|---|
| Palm isle | 80 to 260 m | 20 to 80 m | dome, ridge, twins, crescent | 0.02 to 0.20 | 27, 87 m, 67 m |
| Green downs | 150 to 700 m | 18 to 70 m | rolling, ridge | 0.07 to 1.48 | 38, 158 m, 76 m |
| Cloud jungle | 220 to 620 m | 90 to 260 m | ridge, dome, mesa | 0.15 to 1.16 | 26, 123 m, 202 m |
| Thorn scrub | 80 to 260 m | 15 to 70 m | mesa, ridge, dome | 0.02 to 0.20 | 24, 107 m, 63 m |
| Mangrove maze | 150 to 420 m | 3 to 10 m | shelf, crescent | 0.07 to 0.53 | 27, 110 m, 6 m |
| Pine fells | 160 to 520 m | 60 to 200 m | ridge, dome, twins | 0.08 to 0.82 | 34, 113 m, 192 m |
| Wind moor | 80 to 260 m | 30 to 110 m | mesa, dome, ridge | 0.02 to 0.20 | 16, 155 m, 83 m |
| Ice-bound skerry | 60 to 220 m | 10 to 90 m | dome, spires, shelf | 0.01 to 0.15 | 1, 157 m, 12 m |
| Smoking cone | 180 to 500 m | 120 to 320 m | caldera, dome | 0.10 to 0.75 | 16, 120 m, 348 m |
| Organ pipes | 80 to 260 m | 40 to 140 m | mesa, spires | 0.02 to 0.20 | 31, 82 m, 94 m |
| Singing bamboo | 80 to 260 m | 20 to 80 m | ridge, twins, dome | 0.02 to 0.20 | 32, 104 m, 78 m |
| Mushroom wood | 80 to 260 m | 20 to 80 m | dome, caldera, twins | 0.02 to 0.20 | 17, 201 m, 58 m |
| Salt pans | 140 to 380 m | 3 to 18 m | shelf, caldera, crescent | 0.06 to 0.44 | 27, 113 m, 12 m |
| Whalefall | 80 to 260 m | 8 to 40 m | crescent, dome, shelf | 0.02 to 0.20 | 10, 162 m, 16 m |
| Glass dunes | 80 to 260 m | 10 to 60 m | dome, spires, crescent | 0.02 to 0.20 | 28, 106 m, 37 m |
| Lodestone red | 80 to 260 m | 30 to 130 m | mesa, spires, ridge | 0.02 to 0.20 | 25, 97 m, 122 m |
| Risen reef | 80 to 260 m | 10 to 45 m | mesa, crescent, caldera | 0.02 to 0.20 | 36, 85 m, 42 m |
| Geode isle | 80 to 260 m | 40 to 120 m | caldera | 0.02 to 0.20 | 21, 122 m, 90 m |
| Sleeping giant | 120 to 300 m | 12 to 40 m | shelf, dome | 0.04 to 0.27 | 12, 146 m, 33 m |
| Ash garden | 80 to 260 m | 20 to 80 m | caldera, dome, mesa | 0.02 to 0.20 | 42, 93 m, 77 m |
| Lantern moss | 80 to 260 m | 20 to 80 m | ridge, dome, twins | 0.02 to 0.20 | 17, 150 m, 108 m |
| Bird mountain | 70 to 200 m | 50 to 160 m | spires, dome | 0.01 to 0.12 | 40, 116 m, 152 m |

What this shows: **no biome is a fjord, a tundra or a true mountain**, and the ones nearest (pine fells, wind moor, the
one ice skerry) have a middle radius of 113 to 157 m. Half the made islands have a radius under 110 m, the size of home.
Only 27 of 547 peaks pass 96 m, 9 pass 150 m, one passes 250 m. The cold north is thin: 22 islands lie more than 40 km
north of home, mostly wind moor and lantern moss, one ice skerry; the warm south (40 to 63 km south) has 87, mostly risen
reef and mangrove, 8 cloud jungle and 8 smoking cones.

### The test grounds, which already read well

Each is a hand-shaped square drawn in the city's workbench (C143), judged by the user on 2026-12-09: "the world looks
really good here". *Computed* over each square at 2 m (the river valley's water is its river):

| Ground | Square | Lowest to highest | Relief | Dry share | Slope over 0.8 (39 degrees) | What makes it |
|---|---|---|---|---|---|---|
| River valley | 400 m | -2.0 to 56.6 m | 58.6 m | 0.95 | 0.01 | a hillside to two summits, gullies, crags, a river bend |
| Forest | 400 m | 0.1 to 32.8 m | 32.7 m | 0.99 | 0.00 | a brook on a flat floor, wooded hills to 20 to 40 m, two dells |
| Field | 400 m | 0.6 to 13.1 m | 12.5 m | 0.99 | 0.00 | a gentle slope to a brook, hedged fields, a sunken lane |
| Coast | 400 m | -2.8 to 33.9 m | 36.7 m | 0.84 | 0.05 | a cove between two headlands, sea cliffs, dunes, a stream |
| Tundra | 400 m | 0.2 to 16.2 m | 15.9 m | 0.88 | 0.00 | ice-wedge polygons 10 to 30 m across, thaw ponds, a pingo of 13 m, a braided stream |
| Mountain | 640 m | 45.9 to 357.8 m | 311.9 m | 0.98 | 0.68 | a cirque with a tarn, an arete and a horn, a rock step, a meadow bench |
| Fjord | 800 m | -55.5 to 457.5 m | 513.0 m | 0.81 | 0.50 | a drowned trough, walls 350 to 480 m, a hanging valley's waterfall, a delta at the head |

The fjord's water is 207 to 217 m wide along its trough and its walls stand 278 to 478 m over it (*computed* at four
places along it); at 300 m up its rims are 470 to 800 m apart. Every one of these grounds is already larger than the home
island's high ground: the fjord ground alone is 0.64 km², 14 times home's land; the mountain ground 0.41 km².

### What the world and the drawing allow

| Part | The line today | What it means for a bigger island |
|---|---|---|
| **The world** (`World`) | 240 km round east to west, 120 km north to south; squares of 6 km; home at the middle; the north edge 57 km north of home, the south 63 km south | the cold islands (fjord, tundra) belong 40 to 57 km north, the warm high ones 40 to 63 km south: a long sail either way (section 4) |
| **One island a square** (`IslandLayout`) | an island's reach must stay `Apart` (250 m) inside its square's edge after its wander of up to 1 km | land may reach about 2.8 km from its middle if laid at the square's middle; a reach of 2 km leaves 875 m of wander. Seed 1's largest reach today is 2,520 m |
| **Drawing near or far** (`Reach`) | built within 3.2 km of an island's edge, dropped past 4.6 km; drawn as itself within 2 km of its **middle** (1.2 km for the forest island), as its far shape past that | the hand-over is measured from the middle, not the shore: an island whose land reaches 1.5 km from its middle would swap to its far shape when a boat is 500 m off its beach |
| **The far shape** (`IslandFar`, `FarShapes`) | at most 160 points a side for a made island; one far shape raised a frame; low islands looked for within 30 km (from 25 m over the eye, a 96 m top, `LowTallest`) and drawn to 40 km at most; the forest island to 60 km | a 2.6 km island's far shape has a point every 21 m, fine for a 250 m inlet; a 500 m peak stands over the curve of the world to 46 km from a deck, but the air (9 to 30 km) hides it first |
| **The ground's grid** (`IslandPlan.GridPoints`) | 2 m under a half-size of 330 m, 3 m to 480 m, 4 m past that; one square grid round the middle; a made island's ground worked in tiles of 32 by 32 points (22 KB each) | the grid grows with the square of the island's size; the home village drawn at 3 m today would be drawn at 4 m if home grows past a half-size of 480 m |
| **The ground's collider in tiles** (`GroundTiles`, I31) | one collider under 2,097,152 indices (about 590 by 590 points); cut into square tiles above that | the valley isle is 4 tiles; every proposal below is 1 or 4 |
| **The island cache** (`IslandsKept`, T124) | a made island kept on disk after it is first made; Mawas made in 13.0 s in the Editor, read in 0.05 s, 629 KB | a big island costs its making time once a machine, then almost nothing |
| **Steps of making** (I14) | a stand-in at once; a coarse island (160 points a side, 0.1 to 0.16 s, 3 MB for a city) within 12 km; the whole island (about 5 s and 37 MB for a city) within 5 km; let down past 8 km, let go past 15 km | the whole island is wanted only 5 km out: at a ship's 9 knots that is 18 minutes of making time, at a raft's 4.5 knots 36 |
| **The frame-rate lines** (T75) | the slowest frame held to 16.6 ms: one raising step a frame, one far shape a frame, the ground packed off the main thread and copied in one call; the valley isle's chemistry 3 ms a frame | a bigger ground is a bigger single copy in one frame; the valley isle's 649 by 649 ground is the largest raised today and the yardstick |

---

## 2. What each biome needs to read as itself

Real places, rounded, from common references (Norwegian and Faroese survey figures, the Alaska and Mackenzie coastal
plains, island atlases). Then the size a game island needs, measured against the test grounds that read well. The test
grounds show the game's scale: **widths near the real narrowest, heights at about a third, lengths at about a tenth to a
twentieth.** A person at 1.8 m judges a valley by its width and its walls' angle, which the game keeps; nobody can see
17 km of fjord at once, so the length is what the game may cut.

### Fjord

- **Nærøyfjord** (Norway): about 17 km long, 250 m wide at its narrowest and under 1 km for most of it, its sides rising
  to mountains of 1,200 to 1,700 m.
- **Geirangerfjord** (Norway): about 15 km long, about 1 km wide, walls of 1,000 to 1,400 m with waterfalls (the Seven
  Sisters fall about 250 m).
- **Funningsfjørður** (Faroes): about 8 km long and 1 km wide, the slopes rising 500 to 800 m in grassed steps of lava
  beds.
- **What reads:** water much narrower than the walls are high (the test ground: 210 m of water under walls of 350 to
  480 m, a ratio of about 1 to 2; Nærøyfjord's narrows about 1 to 5); walls steep low down and rounded above; a delta or a
  flat at the head where people live; a waterfall from a hanging valley; the walls closing in as you sail.
- **Game size:** an inlet 1.2 to 1.5 km long from its mouth to its delta, water 200 to 320 m wide, walls 300 to 480 m,
  a head flat of 150 to 250 m. A ship sails it in 5 or 6 minutes, a raft in 10 or 11 (section 4). The test ground is
  800 m of one such trough: the inlet is about two of it end to end.

### Tundra coast

- **The Alaskan Arctic coastal plain** (the North Slope): about 100 to 200 km broad and almost flat, relief under 10 m
  but for pingos; thaw lakes 0.5 to 5 km long, oriented across the wind; ice-wedge polygons 10 to 30 m across.
- **Ibyuk pingo** (Tuktoyaktuk, Canada): about 49 m high and 300 m across its foot.
- **Svalbard's strandflat**: a low coastal flat a few kilometres wide with raised beach ridges, under mountains of 400
  to 1,000 m.
- **What reads:** breadth. A flat, pale land to the horizon with water in it, low bluffs at the sea, a pingo standing
  out, snow in the lee. On 400 m (the test ground) it reads up close; from a boat it would read as a sand bar.
- **Game size:** land 2 to 2.5 km long and 1.5 km wide, so from its middle the land runs out of sight in every direction
  (a 1.8 m eye sees the curve of a 2,000 km world hide a 2 m rise past about 5.5 km, but grass and low rises close the
  view at 0.5 to 1 km); its highest 35 to 45 m (a bluff of 8 to 15 m at the sea, one or two pingos of 13 to 25 m, a
  low ridge of old beach); 6 to 12 thaw ponds of 60 to 400 m. Five or six test grounds' worth of plain.

### Mountain island

- **Arran** (Scotland): about 32 by 16 km, Goat Fell 874 m, granite ridges and glens.
- **Skye's Cuillin**: a ridge of about 12 km with tops near 1,000 m, corries with lochans, scree to the sea.
- **Hoy** (Orkney): about 20 by 10 km, Ward Hill 479 m, sea cliffs of 300 m.
- **What reads:** a horn and an arete over a corrie with a tarn, rock steps, scree fans, a tree line, snow late on top;
  from the sea a skyline of peaks, not a dome.
- **Game size:** 2 by 1.6 km, peak 600 to 650 m: the mountain test ground (640 m square, 312 m of relief) is one corrie
  and its bench; the island holds two corries back to back under one horn, a glen falling to a bay with the landing and
  a village on its flat.

### Warm high island

- **Rarotonga** (Cook Islands): about 11 by 7 km (32 km round), Te Manga 658 m; a reef 0.3 to 1 km out; lowland and
  gardens to about 100 m, valleys cutting to the middle, cloud forest on the ridges from about 400 m.
- **Moorea** (French Polynesia): about 16 km across, Mount Tohiea 1,207 m, two bays 3 to 4 km deep, a lagoon 0.5 to
  1 km wide.
- **Bora Bora**: the main island about 9 km long, Mount Otemanu 727 m, inside a lagoon of about 8 km.
- **What reads:** the island flora study's eight zones from the reef flat to the summit
  (`docs/design/studies/island-flora/README.md`, Part 1): reef, beach, coastal scrub, lowland gardens, wet gullies,
  the dry lee, montane and cloud forest, the windswept top. The game needs height for the last three and valleys for the
  gullies.
- **Game size:** 2.2 by 1.6 km, peak 380 to 420 m, three to five valleys from the shore toward the top, a fringing reef
  150 to 300 m out. Zones by height: beach and scrub to 10 m, gardens and groves to 80 m, gullies below 150 m, montane
  from about 200 m, the cloud forest from about 260 m (where the cloud cap sits, as the forest island's does), the open
  top over 360 m.

### Low atoll

- **Tetiaroa** (French Polynesia): a ring about 7 km across of a dozen islets (motu), each 100 to 600 m wide and 2 to
  3 m high.
- **Funafuti** (Tuvalu): a lagoon of about 18 by 14 km, land strips of 20 to 400 m, its highest 4.6 m.
- **What reads:** a ring of palms and breakers with nothing behind, the lagoon's colour, passes, islets of different
  lengths.
- **Game size:** a ring 1.2 to 1.6 km across, islets 60 to 200 m wide and up to 3.5 m high, a lagoon 6 to 12 m deep with
  one or two passes. The plan's atolls today are rings of 300 to 540 m across: a raft crosses them in about 2 minutes,
  and a ring that small reads as one islet, not a lagoon.

---

## 3. A proposal per biome

Each is shaped by hand as plain sums in the core, as the forest island (`TallLand`) and the test grounds are, its
variety (the bearing and length of each inlet, valley or pond) from the seed, placed as an island maker's landform so
it takes a square like any made island. The sizes below are land length by width; the radius is the circle of the
same land; the grid is what `GridPoints` gives with 250 m of sea round the land (*computed*).

| Island | Shape | Land | Radius | Peak | Grid (points, spacing) | Ground mesh | How many, where |
|---|---|---|---|---|---|---|---|
| **Fjord island** | a mountain block cut by two inlets (1.4 km and 0.8 km) from one coast, each with a delta at its head, a hanging valley and waterfall on one wall, a flat strandflat round the outer coast | 2.6 × 2.0 km, about 4.1 km² | 1,140 m | 480 m | 777², 4 m | 55 MB, 4 collider tiles | 3, in the cold band 40 to 57 km north |
| **Tundra island** | a low plateau: bluffs of 8 to 15 m at the sea, 6 to 12 thaw ponds across the wind, a braided river to a gravel spit, one or two pingos | 2.4 × 1.6 km, about 3.0 km² | 980 m | 40 m | 729², 4 m | 49 MB, 4 tiles | 3 or 4, in the cold band |
| **Mountain island** | a massif: a horn and arete, two corries with tarns, a glen down to a bay, scree fans to the sea, a tree line | 2.0 × 1.6 km, about 2.5 km² | 894 m | 650 m | 629², 4 m | 36 MB, 4 tiles | 4 to 6, from 25 km north to the cold band |
| **Warm high island** | a ridge of peaks with three to five valleys to the shore, a fringing reef and lagoon, a dry lee and a wet weather side | 2.2 × 1.6 km, about 2.8 km² | 938 m | 420 m | 677², 4 m | 42 MB, 4 tiles | 6 to 8, in the warm south and one within a day's sail of home |
| **Low atoll** | a ring of 5 to 12 islets of different lengths, two passes | ring 1.6 km across, islets about 0.25 km² in all | 800 m (the ring) | 3.5 m | 529², 4 m | 26 MB, 1 tile | 15 to 25, warm, many near home |
| *For scale: the valley isle* | read from its file | 2.6 km square | 1,146 m | 164 m | 649², 4 m | 39 MB, 4 tiles | 1, in play today |

Each of the first four is about the valley isle's size: the largest ground the game raises today. None needs a new kind
of drawing, only a new shape. These 31 to 46 big islands are under a tenth of the 547 on seed 1; the rest stay as they
are. The fjord's and the mountain's peaks are above anything made today (348 m): section 4, the far view.

### The home island

Today: radius 118 m, land 0.046 km², highest point 21 m. The village is on its east shore (81 degrees from the middle),
the dock east of it, the reef's gap at 131 degrees, the wreck cay north-east (36 degrees from the dock, 650 m), the
forest island south-south-east (160 degrees, 6 km), the valley isle north-west (315 degrees, 12.25 km from the island's
middle, `World.HomeCentre`, a constant that does not move with the island).

**The proposal:** keep the east end as it is and grow the island west.

- **Kept whole:** a circle of about 250 m round the village's middle (the level round, the huts, the dock, the landing,
  the canoe yard, the flax rack, the fire) keeps today's heights to the centimetre, blended into the new ground over
  60 m outside it, as the valley isle's kept middle is blended into its dress (I30). The new village plan (C149) takes
  the ground from its caller, so it stands on the same ground and its tests hold.
- **Kept clear:** nothing new east of a line north-south through the village: the reef's gap, the reef's tunnels, the
  first crossing's sea, the bearing to the forest (160 degrees, its first kilometre from the dock held off land by the
  rule `ForestIslandTests` checks) and the wash-up places on today's shore within the kept circle.
- **The new land:** a ridge rising west from behind the village, its top about 300 m high some 1 km west of the dock;
  two or three valleys falling north and south to the shore, one with a stream and a pool; the reef ring following the
  new shore 150 to 250 m out, its east part as it is. Land 1.65 by 1.1 km, about 1.4 km² (30 times today's), radius 674 m.
- **The zones it then holds:** the beach and scrub on today's shore and the new beaches; gardens and breadfruit round the
  village to 40 m; candlenut in the valleys to 150 m; the dry lee on the south-west; montane above 180 m; cloud forest
  over 220 m under a cap that forms over the ridge as the forest island's does; the open top.
- **The grid:** 541² at 4 m (27 MB), or 721² at 3 m (about 47 MB) to keep the village drawn at today's 3 m spacing; the
  second is safer for the village's look and the golden views.
- **The start and the sail out:** the start is on the wreck cay, the crossing is to the dock: neither moves. Sailing out
  to the forest island leaves from the east: unchanged. The new ridge is behind the village as seen from the dock and the
  wreck cay: it fills the sky west of the village, which is the change a player sees first.

---

## 4. Costs and risks

- **The ground's tiles and memory.** Each proposal's ground mesh is 26 to 55 MB (72 bytes a point with its looks, a
  point every 4 m) and its maker's tiles 6 to 13 MB, against 39 MB and 9.5 MB for the valley isle and 6 MB for home today
  (*computed*). With the build and drop lines (3.2 and 4.6 km from the edge) at most two big islands are raised at once
  where they lie close. Past the valley isle's size the mesh grows fast: a radius of 1,500 m would be 181 MB and 9
  collider tiles, 2,200 m 375 MB and 16. **Line:** keep islands to the valley isle's size (land within a 2.6 to 3 km
  square) until the ground is drawn in chunks with coarser points far from the eye.
- **The making time** (*computed*, one thread, .NET, the whole island: shaped, settled, its heights and grounds over the
  drawn grid): radius 150 m 1.2 to 1.6 s, 300 m 1.2 s, 560 m 1.8 s, 900 m 2.9 to 3.2 s, 1,200 m 4.7 to 5.0 s (pine fells
  and cloud jungle). The settling is about 1 s whatever the size; the grounds grow with the area. The Editor's Mono ran
  the city's settling about six times slower than .NET (T123), so a big island may take 15 to 30 s in the Editor the
  first time. With the cache it is read in well under a second after that. A ship at 9 knots takes 18 minutes to cover
  the 5 km in which the whole island is wanted: enough, even in Mono.
- **The far view.** Low islands are looked for within 30 km and drawn to 40 km; a 480 m fjord island stands over the
  curve of the world to 46 km from a deck, a 650 m mountain to 54 km. In clear air (30 km) they would show at the edge of
  the search and could pop in. **Fix:** let `Reach.Wanted` search as far as the world's tallest island can be seen, and
  give the big islands the forest island's line (60 km). Their far shapes, at 160 points a side, have a point every 16 to
  21 m: enough for an inlet or a valley. And the near hand-over is measured from the island's middle (2 km): measure it
  from the shore (the island's reach plus 0.5 km), else a boat 500 m off a big island's beach sees its far shape.
- **The frame rate.** The raising already runs one step a frame and copies the ground in one call; the valley isle's
  ground of the same size is raised in play today. What is not measured: the frame its 40 to 55 MB copy lands in, and
  its four collider tiles baking. **Check:** `bench.mjs` with `-bench-isles` and a big made island's arrival; if a frame
  passes 16.6 ms, split the copy into the four tiles the collider already uses.
- **The sailing distances** (*computed*, minutes; canoe 1.8 to 4 knots, raft 4 to 4.7, ship 7 to 9.3 in a fresh wind,
  rowed raft 1.5, rowed ship 2):

  | Leg | Distance | Canoe | Raft | Ship | Raft rowed | Ship rowed |
  |---|---|---|---|---|---|---|
  | the first crossing, dock to wreck cay | 0.65 km | 5 to 12 | 4 to 5 | 2 to 3 | 14 | 11 |
  | a fjord inlet, mouth to head | 1.4 km | 11 to 25 | 10 to 11 | 5 to 6 | 30 | 23 |
  | across an atoll's lagoon | 1.4 km | 11 to 25 | 10 to 11 | 5 to 6 | 30 | 23 |
  | home to the forest island | 6 km | 49 to 108 | 41 to 49 | 21 to 28 | 130 | 97 |
  | round the fjord island | 7.3 km | 59 to 131 | 50 to 59 | 25 to 34 | 158 | 118 |
  | home to the cold or warm band | 45 km | 364 to 806 | 310 to 364 | 156 to 208 | 974 | 728 |

  A fjord's wind runs along it, so a raft beats up an inlet only if it is wide enough to tack: 200 m is the least.
  The cold and warm bands are two and a half to three and a half hours by ship. That is the world's size, not the
  islands'; if the user wants a fjord within an evening's sail, one should be placed by hand nearer home, as the forest
  island and the valley isle were.
- **The save.** A save keeps world positions (the raft, the ship, the feet, every loose thing, every flax pulled) and the
  world's radius (version 24). A made island's shape is not saved: it comes from the seed, so a reshaped biome changes the
  ground under saved positions near it. **Rule:** a save made before the change loads with any position under the ground
  lifted onto it and any boat inside land moved to the nearest water a boat floats in; home's kept circle means nothing
  saved in the village moves.
- **The golden views that would move** (`tools/check/golden-views.txt`, the PC's and the Mac's): if home grows,
  `home-from-sea`, `village-from-sea` and `village-hill` change for certain (the new ridge behind the village, the hill
  path's top); `dock-noon`, `dock-night`, `second-player`, `palm-noon`, `palm-sunset` and `beach-sand` change if they look
  west; the nine open-sea views 300 m off, `whitecaps` and `wreck-island` change only if home stands in their frame. `forest-far`,
  `forest-trees`, `hut-inside` and `raft-deck-sail` should not move. The made islands' views
  (`tools/views/far/made-island-*.txt`) move for every reshaped biome. Each needs the user's approval of new pictures.
- **Other things a bigger home touches:** the land and sea breeze and the starting wind near home (a 300 m ridge makes
  a stronger one), the cloud over it, the birds' roosts, the hill path to the top (`HillPath`), the palms (home's palms
  are most of its 400 ms of making today: they must stay on the coastal belt, not scale with the area), and the island
  flora study's note that the game makes the weather side drier, which on a 300 m island would put the cloud forest on
  the wrong side.

---

## 5. Small tasks, in order

0. **The user decides:** grow the home island (section 3), or keep it small and give the warm zones to a new warm high
   island near home. *Done when:* the answer is in `docs/work/RULINGS.md`.
1. **The hand-over from the shore.** An island is drawn as itself from its reach plus 0.5 km, not from 2 km round its
   middle; the far view looks for islands as far as the tallest can be seen. *Done when:* sailing straight at the valley
   isle from 3 km, its near beach and surf are drawn from 1.5 km off the shore, with no swap in the last 500 m, and a
   300 m made island shows on the horizon from 30 km in clear air.
2. **A big island's raising measured.** The bench's arrival at the valley isle and at a made island of a radius of
   900 m, its worst frame and hitches. *Done when:* the bench's table shows the worst frame of each arrival under 16.6 ms,
   or names the step that passes it (then split that step by the collider's tiles).
3. **The fjord island shaped (the core only).** Two inlets, deltas, a hanging valley and waterfall, the outer strandflat,
   from the seed, as plain sums with tests and a hillshade sheet. *Done when:* its sheet, beside the fjord test ground's,
   shows the same trough (water 200 to 320 m wide, walls 300 to 480 m) twice, and a boat's landing at each delta.
4. **The fjord island in play.** Three in the cold band, with the pine fells' looks. *Done when:* a player sails into an
   inlet and sees the walls close in and the waterfall ahead, and lands on the delta's flat.
5. **The tundra island shaped and in play.** *Done when:* standing on its middle a player sees flat pale land with ponds
   to every side and a pingo standing out, and from the sea it reads as a long low line with a bluff.
6. **The mountain island shaped and in play.** *Done when:* from the sea a skyline of peaks stands over the island, and
   from its bay a player can walk up a glen to a tarn under a corrie's wall.
7. **The warm high island shaped and in play.** *Done when:* sailing round it a player sees a reef, beaches, gardens,
   valleys with streams and a cloud cap on its ridge, and walking up one valley passes from palms to cloud forest.
8. **Atolls at a lagoon's size.** The plan's and the maker's atolls become rings of 1.2 to 1.6 km. *Done when:* entering
   by a pass, a raft sails for about ten minutes across a still lagoon between islets of different lengths.
9. **The home island grown** (if the answer to 0 is yes). The kept circle round the village, the ridge to the west, its
   valleys and reef; then the zones' plants from the island flora study. *Done when:* from the dock a player sees a green
   ridge rising behind the village with cloud on its top, the village, the dock, the first crossing and the sail out to
   the forest island are as before, and the new golden views are approved.
10. **The new village swapped in on the grown home** (C149). *Done when:* the before and after pictures of the village's
    golden views are taken on the island it will live on, and approved.
11. **Old saves after a reshape.** *Done when:* a save made before a reshaped island loads with every player, boat and
    loose thing on ground or in water, none inside a hill.
12. **Bigger than the valley isle** (only if wanted later): the ground drawn in chunks, coarser far from the eye.
    *Done when:* an island of 4 km across raises with no frame over 16.6 ms and under 60 MB of ground.
