# C55: a city's wall runs to the water and ends in a coastal tower

The owner, asked whether the wall should stop 10 m short of the shore as C52 laid it: "Run to the water and end in a
coastal tower."

Measured with the island tool (`core/Islands/WallTool.cs`; by default the 24 cities of C52's study, about three
minutes):

```sh
dotnet run --project core/Islands -c Release -- walls [seed:which ...] [--png <folder> <tag>] [--parts]
dotnet run --project core/Islands -c Release -- kind bone "coastal tower" --furniture <folder>
```

Before is C52's wall as `integrate/core-waiting-2026-11-29` lays it (`walls ... --png <folder> before` run on that
branch); after is this branch.

## What the plan does now

`unity/Assets/Boat/Scripts/IslandMaker/CityWall.cs` (`CityWalls.Lay`, `ToTheShore`), after C52's runs are laid and
before the gates:

1. **Each end of a run** (a run that goes all round has none) looks for the sea from its end: the shortest way within
   90 degrees either side of the run's own line (5 degree steps, a turn costing up to twice the length), walked in
   0.5 m steps to the **high-water line** (the sea's reach, C41's `CityShore.Line`, the line the waterfront is raised
   to), that crosses no built ground (a plot, a green, a street among the houses and the wall's room round them), no
   waterfront, quay or yard (15 m, `WaterfrontClear`), no stream, no lake and no other run.
2. **A cliff:** a way that meets a cliff goes down it onto the rock at its foot if the cliff falls to the sea within
   15 m and is no higher than 8 m (`RockMost`); a higher sea cliff, or a cliff whose foot is land, ends the run where it
   is, the cliff standing for the wall: no tower.
3. **The last metres square onto the water:** from where the way comes within 5 m of the water (up to 20 m back), it
   turns straight to the nearest water, so the wall meets the shore head on and never runs along it.
4. **The tower** (`CityWallTower`) stands at the way's end, 0.3 to 0.5 m from the water: its place, facing (to the
   sea), height and breadth (its kind's), its foot (the lowest ground under its drum, to carry it down to), the ground
   at it and what it stands on, and how far the wall was carried to it. A tower takes the place of the pier at a run's
   end; an end with no tower keeps its pier.
5. **An end that cannot reach the sea** so keeps where it was, with its reason (`CityWall.inland`): a cliff, a sea
   cliff over 8 m, a stream (the wall stops either side of it, as C52 left it), the built ground or the waterfront in
   the way; one within 40 m of another run whose way to it is dry and clear joins that run (no tower).
6. **Never along the waterfront:** C52's landward part now also keeps 15 m off the waterfront's streets, the quay and
   the yard (it kept 10 m off the water; Fapa's bank ran within 15 m of an embankment along its north shore, so it is
   cut there and its two new ends carried down instead).
7. **Gates:** a road that left along the shore past a run's end (C52's four walled cities with no gate) now crosses the
   carried wall, so it gets its gate as any other road does.

Its data for a scene: `CityPlan.wall.towers` (each a `CityWallTower`: `at`, `facing`, `high`, `wide`, `foot`,
`ground`, `stands`, `fromWater`, `carried`, its `run` and `atStart`), each run's `shoreStart` and `shoreEnd` (the
points carried down at each end; `Landward()` and `Shoreward()` give the two parts' segments) and `inland`. The style
names its tower (`WallStyle.tower`, `towerHigh`, `towerWide`): the bone city's 9.2 m at most and 4.4 m across
(`BoneWall`), the chalk city's 7.5 m and 4.5 m (proposed).

## The 24 cities

The twelve bone cities of seeds 1 to 42 and the twelve chalk cities of seeds 1 to 17, as in C52. "Along the
waterfront": every metre of the wall within 15 m of a waterfront street, the quay or the yard and within 15 m of the
water, or within 10 m of the water on its landward part, or within 10 m of the water on the part carried down where
the water comes nearer by under half a metre a metre walked (the wall running along the shore, not down to it).

| city | kind | homes | wall m, C52 | wall m, now | runs | gates | towers | each tower: m from the water, m carried down, its ground | ends with no tower, why | m of wall along the waterfront, the quay or the yard | m of the landward part within 10 m of the water (the sea, its reach) | plots crossed | plots within its room | crossings not at a gate | plots and greens outside | the wall's own ms, C52, now | none because |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 3 bone Perinen | rib wall | 291 | 1496 | 1629 | 3 | 0 | 2 | 0.5, 70, low ground; 0.5, 60, low ground | 4: a cliff; joins another run; joins another run; a sea cliff 37 m high | 0 | 0, 0 | 0 | 0 | 0 | 0 | 358, 539 | - |
| 9 bone Woval | rib wall | 192 | 0 | 0 | 0 | 0 | 0 | - | - | 0 | 0 | 0 | 0 | 0 | 0 | 147, 148 | no landward side: its built ground meets the water all round |
| 13 bone Mawas | rib wall | 296 | 1823 | 1886 | 1 | 2 | 2 | 0.5, 30, low ground; 0.5, 33, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 269, 367 | - |
| 15 bone Nelo | rib wall | 139 | 1502 | 1527 | 1 | 1 | 2 | 0.5, 11, low ground; 0.5, 13, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 271, 358 | - |
| 18 bone Tal | rib wall | 146 | 1459 | 1548 | 2 | 2 | 2 | 0.5, 43, low ground; 0.5, 46, low ground | 2: a stream; a stream | 0 | 0, 0 | 0 | 0 | 0 | 0 | 292, 408 | - |
| 22 bone Mawas | rib wall | 174 | 656 | 725 | 1 | 0 | 2 | 0.5, 59, low ground; 0.5, 11, the beach's head | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 179, 268 | - |
| 26 bone Zel | rib wall | 162 | 1338 | 1578 | 2 | 2 | 4 | 0.5, 63, low ground; 0.5, 57, low ground; 0.5, 58, low ground; 0.5, 62, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 188, 345 | - |
| 30 bone Zehor | rib wall | 86 | 660 | 684 | 2 | 1 | 1 | 0.5, 24, low ground | 3: a cliff; a stream; a cliff | 0 | 0, 0 | 0 | 0 | 0 | 0 | 163, 314 | - |
| 38 bone Woho | rib wall | 246 | 497 | 709 | 2 | 3 | 4 | 0.5, 42, low ground; 0.5, 63, low ground; 0.5, 54, low ground; 0.5, 53, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 192, 398 | - |
| 39 bone Zenowal | rib wall | 232 | 0 | 0 | 0 | 0 | 0 | - | - | 0 | 0 | 0 | 0 | 0 | 0 | 114, 113 | too little landward side: 120 m |
| 40 bone Ketapak | rib wall | 244 | 1358 | 1459 | 2 | 2 | 3 | 0.5, 48, low ground; 0.5, 12, low ground; 0.5, 40, rock at a cliff's foot | 1: another run | 0 | 0, 0 | 0 | 0 | 0 | 0 | 250, 450 | - |
| 42 bone Hari | rib wall | 150 | 744 | 839 | 1 | 3 | 2 | 0.5, 51, low ground; 0.5, 45, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 150, 236 | - |
| 1 chalk Rik | bank and ditch | 224 | 2346 | 2396 | 1 | 4 | 1 | 0.5, 50, rock at a cliff's foot | 1: a sea cliff 28 m high | 0 | 0, 0 | 0 | 0 | 0 | 0 | 353, 413 | - |
| 2 chalk Wolo | bank and ditch | 131 | 1456 | 1517 | 2 | 2 | 1 | 0.5, 61, low ground | 3: the waterfront; a stream; a stream | 0 | 0, 0 | 0 | 0 | 0 | 0 | 375, 466 | - |
| 4 chalk Ran | bank and ditch | 126 | 0 | 0 | 0 | 0 | 0 | - | - | 0 | 0 | 0 | 0 | 0 | 0 | 78, 76 | no landward side: its built ground meets the water all round |
| 5 chalk Sagorith | bank and ditch | 136 | 904 | 1199 | 3 | 3 | 6 | 0.5, 43, low ground; 0.5, 52, low ground; 0.5, 52, a field; 0.5, 35, a field; 0.5, 55, low ground; 0.5, 59, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 265, 539 | - |
| 6 chalk Tonos | bank and ditch | 182 | 2040 | 2094 | 1 | 1 | 1 | 0.5, 54, low ground | 1: a cliff | 0 | 0, 0 | 0 | 0 | 0 | 0 | 474, 549 | - |
| 8 chalk Zer | bank and ditch | 187 | 0 | 0 | 0 | 0 | 0 | - | - | 0 | 0 | 0 | 0 | 0 | 0 | 121, 125 | too little landward side: 91 m |
| 9 chalk Sus | bank and ditch | 221 | 892 | 974 | 1 | 1 | 2 | 0.5, 60, low ground; 0.5, 21, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 177, 293 | - |
| 10 chalk Malok | bank and ditch | 216 | 1282 | 1368 | 1 | 2 | 2 | 0.5, 45, low ground; 0.5, 41, low ground | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 189, 271 | - |
| 11 chalk Ken | bank and ditch | 110 | 1365 | 1416 | 1 | 1 | 1 | 0.5, 51, the beach's head | 1: a cliff | 0 | 0, 0 | 0 | 0 | 0 | 0 | 229, 320 | - |
| 14 chalk Sal | bank and ditch | 186 | 1944 | 2038 | 1 | 2 | 2 | 0.5, 61, low ground; 0.5, 33, the beach's head | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 347, 421 | - |
| 15 chalk Fapa | bank and ditch | 209 | 1818 | 2025 | 3 | 4 | 4 | 0.5, 41, low ground; 0.5, 61, low ground; 0.3, 60, low ground; 0.5, 60, the beach's head | 2: the built ground; the waterfront | 0 | 0, 0 | 0 | 0 | 0 | 0 | 316, 632 | - |
| 17 chalk Sus | bank and ditch | 230 | 1111 | 1170 | 1 | 3 | 2 | 0.5, 41, low ground; 0.5, 19, the beach's head | 0 | 0 | 0, 0 | 0 | 0 | 0 | 0 | 202, 313 | - |

**Towers:** 46 in the 20 walled cities (24 bone, 22 chalk), each 0.3 to 0.5 m from the water (under 3 m: the test
asserts it), carried 11 to 70 m down to it; 0 m of wall along the waterfront, the quay or the yard in every city; the
landward part still 0 m within 10 m of the water; no plot crossed or within the wall's room; every street through it at
a gate. Most cities have two towers, one at each flank; a city whose wall is in two or three runs (Zel, Woho, Ketapak,
Sagorith, Fapa) has a tower at each run's end toward the sea (Sagorith 6). Eighteen ends have none: five at a cliff
whose foot is land (Perinen, Zehor's two, Tonos, Ken), two at a sea cliff over 8 m (Rik's east end, 28 m; Perinen's,
37 m), five at a stream (Tal's two, Wolo's two, Zehor's), three where the built ground or the waterfront stands between
the end and the sea (Wolo's west end, Fapa's two), one 15 m from another run with houses between (Ketapak), and
Perinen's two joined to its other run.

**Wall length:** up 24 to 295 m a city (Zehor 660 to 684 m, Sagorith 904 to 1,199 m); Zer lost 6 m of landward side
(97 to 91 m) to the waterfront rule and still has none. **The wall's own time:** 236 to 632 ms a city (C52 147 to
474 ms): the ways to the sea and the nearest-water search; still under 10% of a city's plan.

## The bone city's coastal tower

`unity/Assets/Boat/Scripts/IslandMaker/City/BoneWall.cs` (`BoneWall.Make("coastal tower", 0, seed)`), in the bone
guide's `architecture.md` ("The rib wall and its gates"). From the guide's own stuff: the vertebra is its footing and
its tallest walls (the bone store's two floors of coursed vertebrae), the rib its frame, the jaw its gate, the whale-oil
lamp in a vertebra's cup its light.

- **A drum of great vertebrae**, 3.5 m across, 8 to 10 courses of 0.6 m by the seed (4.8 to 6 m), each course
  staggered half a bone on the last, each bone turned a little and of uneven size, the drum narrowing a little as it
  rises, round a core of shingle; a bone gone here and there from the top course.
- **A look-out's platform** of shoulder blades (one round slab in the vertebra look) 4.2 m across, proud of the drum,
  ringed by eleven rib stakes leaning out, a gap left over the ladder.
- **Its crown:** two great jaws stood crossed over the platform as arches 2.6 m high, turned by the seed.
- **The lamp:** a whale-oil lamp in a vertebra's cup hung on a rope where the jaws cross (not lit: C55 has no beacon).
- **A rib ladder** up its landward side (its front, the recipe's z = 0), so the wall comes to it on the ladder's side.

[The sheet](bone-coastal-tower.png) (from the street, a corner, 100 m, each close; [its facts](bone-coastal-tower.md)):

| part | laid at (m, along x deep) | stands (m, w x d, high) | parts | solids by look | what it is |
|---|---|---|---|---|---|
| coastal tower, seed 1 (8 courses) | 4.4 x 4.4 | 4.44 x 4.56, 7.80 | 2 Arch, 25 Beam, 1 Floor, 2 Footing, 2 Tub | 48 bone.rib, 1 bone.shingle, 1 bone.soot, 88 bone.vertebra, 1 kit.rope | a drum of great vertebrae stacked in courses, a look-out's platform of shoulder blades ringed with rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp hung where they cross |
| coastal tower, seed 2 (10 courses) | 4.4 x 4.4 | 4.43 x 4.56, 9.00 | 2 Arch, 28 Beam, 1 Floor, 2 Footing, 2 Tub | 51 bone.rib, 1 bone.shingle, 1 bone.soot, 111 bone.vertebra, 1 kit.rope | a drum of great vertebrae stacked in courses, a look-out's platform of shoulder blades ringed with rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp hung where they cross |
| coastal tower, seed 3 (10 courses) | 4.4 x 4.4 | 4.44 x 4.56, 9.00 | 2 Arch, 28 Beam, 1 Floor, 2 Footing, 2 Tub | 51 bone.rib, 1 bone.shingle, 1 bone.soot, 112 bone.vertebra, 1 kit.rope | a drum of great vertebrae stacked in courses, a look-out's platform of shoulder blades ringed with rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp hung where they cross |
| coastal tower, seed 4 (9 courses) | 4.4 x 4.4 | 4.42 x 4.56, 8.40 | 2 Arch, 26 Beam, 1 Floor, 2 Footing, 2 Tub | 49 bone.rib, 1 bone.shingle, 1 bone.soot, 101 bone.vertebra, 1 kit.rope | a drum of great vertebrae stacked in courses, a look-out's platform of shoulder blades ringed with rib stakes, two great jaws crossed over it as its crown and a whale-oil lamp hung where they cross |

6,262 to 7,450 triangles (under 8,000: the test asserts it); four shapes of four.

## Pictures

From above, 1 m a pixel, as C52's: the houses grey, the open plots orange, the play greens magenta, the market ringed
white; the bone wall white edged in black, the chalk bank green with its ditch dark blue outside; the gates yellow, the
piers red; **a coastal tower** a black dot in a double magenta ring; an end left with no tower a cyan ring.

- The bone city of seed 13, Mawas: [before](bone-seed13-before.png), [after](bone-seed13-after.png): the run carried
  30 m down to the western spit's shore and 33 m to the eastern beach, a tower at each.
- The bone city of seed 15, Nelo: [before](bone-seed15-before.png), [after](bone-seed15-after.png).
- The bone city of seed 18, Tal: [before](bone-seed18-before.png), [after](bone-seed18-after.png): towers at both
  shores; the stream in the north keeps its gap.
- The bone city of seed 40, Ketapak: [before](bone-seed40-before.png), [after](bone-seed40-after.png): three towers,
  one on the rock at a cliff's foot; the western run's south end stops 15 m short of the other run, houses between.
- The chalk city of seed 1, Rik: [before](chalk-seed1-before.png), [after](chalk-seed1-after.png): the bank carried
  down a 7 m chalk cliff onto the rock in the south-west; the east end stands on a 28 m sea cliff with no tower.
- The chalk city of seed 14, Sal: [before](chalk-seed14-before.png), [after](chalk-seed14-after.png).

## What moved, and why

The wall is laid after everything else, so no plot, street, square, yard or quay moves. What changed:

- **The wall's length and its gates** (the table above): no test kept them.
- **The landward part's test** (`TheWallStandsOnlyOnTheLandwardSideTenMetresOrMoreOffTheWater`) now walks only the
  landward part (`run.Landward()`): the part carried down to the water is by design within 10 m of it, and is tested by
  the new `EachEndTowardTheShoreRunsToTheWaterAndEndsInACoastalTowerNeverAlongTheWaterfront`.
- **Zer's landward side** 97 m to 91 m (the waterfront rule); it had none before and has none now (its test asserts
  "too little landward side", not the metres).
- **The piers:** none at an end with a tower.

## The Unity half (not in this task)

- **Lay the carried part as the rest** (`City/Look/CityFronts.Wall`): it is part of each run's `line`, so the rib wall
  is already laid along it in stretches sheared to the ground's fall; where it goes down a cliff (Rik's south-west, 7 m
  in 3.5 m; Ketapak's), the stretches must step down the rock rather than shear to a slope of 60 degrees: lay each at
  its foot's height, carried down. The chalk bank and ditch is drawn by the ground: carry its earthwork down to the
  tower, the ditch ending at the drum.
- **Lay each tower:** for the bone city `BoneWall.Make("coastal tower", 0, seed)` (seeded by its place, as the jaw
  gate is) centred at `tower.at`, its front (the ladder) to the land (`-tower.facing`), stood at `tower.foot` and
  carried down (`CityBlocks.CarryDown`) to the ground under its drum, solid (an open recipe's collider), kept in the far
  shape (`CityHouses`: it is a `BoneWall` part, so the far mesh keeps it already). The wall's last stretch ends at the
  drum's face (`tower.wide` / 2 short of `tower.at`). The chalk city's tower waits for its recipe (`ChalkKit`, below).
- **Furniture** keeps off it as off the wall (`CityClear.AtTheWall` reads `wall.Nearest`, which takes the carried part
  already); keep it `tower.wide` / 2 + 1.5 m off a tower too.
- **Pictures:** the city from the sea at 300 m (the towers at the flanks should read on the skyline), and the tower
  close from the beach.

## Proof

`core/Tests.Islandmaker/CityWallTests.cs`:

- Quick: `EachWalledKindHasItsCoastalTower`, `TheBoneCoastalTowerIsItsOwnBoneUnderEightThousandTrianglesInFourShapes`.
- Long, on C52's six cities (Mawas, Nelo, Zel; Rik, Wolo, Malok):
  `EachEndTowardTheShoreRunsToTheWaterAndEndsInACoastalTowerNeverAlongTheWaterfront` (every open run's end either has
  a tower at it, under 3 m from the water and out of it, facing it, its foot at or under its ground, no pier; or a
  reason; no metre of any run within 15 m of the waterfront, the quay or the yard, or in the water, or running along the
  shore within 10 m of it), and C52's four, the landward one now on the landward part.

Run on this branch (cloud, .NET 8, no Unity): `CityWallTests` 10 of 10 with the long ones (3 min); the plan's long
tests with no kept number moved: `CityPlanTests` and `CityOpenTests` 28, `CityShoreTests` and `CityMajorsTests` 9,
`CityYardTests`, `CityThemesTests`, `CityHouseFormsTests`, `PeopleCityTests` and `TalkCityTests` 26, all passing;
`node tools/check/picked.mjs origin/integrate/core-waiting-2026-11-29 --run` (18 projects of 21, 1,006 tests, and the
tools' tests: fail 0); `node tools/work/lint.mjs`: no errors.
