# C58: the wall reaches the water at both flanks, and inner ends get a turret

The owner's answers to C56's questions: a wall stopped by outlying houses is carried past them to the water ("Yes,
carry it to the water"), so a walled city has a coastal tower at both flanks where there is shore to reach; and an inner
end of a wall in several runs ends in "small turrets", not a bare pier.

Measured with the island tool (`core/Islands/WallTool.cs`; the 24 cities of C52's study, about three minutes):

```sh
dotnet run --project core/Islands -c Release -- walls [seed:which ...] [--png <folder> <tag>]
dotnet run --project core/Islands -c Release -- kind bone "turret" --furniture <folder>
```

Before is C56's wall as `task/C56-wall-simple-line` lays it; after is this branch.

## What the plan does now

`unity/Assets/Boat/Scripts/IslandMaker/CityWall.cs` (`CityWalls.Lay`):

1. **Past the outlying houses** (`PastTheOutlying`): an end that C55's straight ways cannot carry to the sea, with an
   outlying plot within 60 m of it (`PastNear`), looks for its way on a 2 m grid 150 m round it (`PastReach`): the
   cheapest way to the sea's reach line that keeps off the built ground and the outlying plots' room (the wall's own
   room rules, 1 m beyond its outer face for an outlying plot), the waterfront, the quay and the yard (15 m), a lake, a
   stream, a cliff and every other run, a metre within 10 m of the water costing 8 (`PastShoreCost`) so it comes to the
   water head on. It crosses roads freely: the outlying houses' road gets its gate as any road through the wall does.
   The way is pulled straight and its last metres turned square onto the water as C55's are; a coastal tower stands at
   its end (`CityWallTower.past`).
2. **They stay outside:** an outlying plot that the way would wrap in (inside the way and the straight line back to
   where it set out) is taken back in, given a house's room inside, and the way looked for again; up to four of them
   (`PastTakeMost`), else the end stays inland. Those taken back in are `wall.backIn`, and the way's ring is added to the
   wall's `bounds`, so they count inside.
3. **Turrets** (`Flanks`): where a wall in several runs has more than two ends at the water, the two outermost keep
   their coastal towers (C56) and each other end gets its kind's **turret** (`wall.turrets`, a `CityWallTower` with the
   style's `turret`, `turretHigh` and `turretWide`) in place of its pier; two ends within 1.5 turret widths of each
   other (`TurretShare`) share one, at their middle (`CityWalls.AtATurret`). `wall.seaEnds` still lists those ends.
4. **Nothing else of the wall changes:** in the 21 other cities the wall, its gates, piers and towers are as C56 left
   them, to the metre.

Its data for a scene, beside C56's: `CityPlan.wall.turrets` (each `at`, `facing`, `high`, `wide`, `foot`, `ground`,
`stands`, `fromWater`, `carried`, `run`, `atStart`), `CityWallTower.past`, `wall.backIn`; the style's `turret`,
`turretHigh`, `turretWide` (`WallStyle`).

## The 24 cities

Plots crossed, plots within the wall's room, streets crossing it not at a gate, plots or greens outside that are not
outlying, and metres along the waterfront: 0 in every city, as in C56.

| city | homes | wall m, C56 | wall m, now | gates, C56 | gates now (on the land side) | towers, C56 | towers now | turrets now | homes outside, C56 | homes outside, now | piers, C56, now | ends inland now, why | fewer than two towers, why |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 3 bone Perinen | 291 | 1270 | 1270 | 1 | 1 (1) | 1 | 1 | 0 | 23 | 23 | 3, 3 | 1: a cliff | its other end stops at a cliff whose foot is land |
| 9 bone Woval | 192 | 0 | 0 | - | - | - | - | - | - | - | - | - | unwalled: no landward side: its built ground meets the water all round |
| 13 bone Mawas | 296 | 1445 | 1520 | 3 | 4 (2) | 1 | 2 | 0 | 44 | 42 | 7, 8 | 0 |  |
| 15 bone Nelo | 139 | 828 | 828 | 2 | 2 (2) | 2 | 2 | 0 | 41 | 41 | 4, 4 | 0 |  |
| 18 bone Tal | 146 | 1416 | 1416 | 4 | 4 (4) | 2 | 2 | 0 | 4 | 4 | 10, 10 | 2: a stream; a stream |  |
| 22 bone Mawas | 174 | 623 | 623 | 1 | 1 (1) | 2 | 2 | 0 | 0 | 0 | 2, 2 | 0 |  |
| 26 bone Zel | 162 | 1524 | 1524 | 3 | 3 (3) | 2 | 2 | 1 | 0 | 0 | 8, 6 | 0 |  |
| 30 bone Zehor | 86 | 663 | 663 | 1 | 1 (1) | 1 | 1 | 0 | 8 | 8 | 3, 3 | 1: a cliff | its other end stops at a cliff whose foot is land |
| 38 bone Woho | 246 | 403 | 403 | 3 | 3 (2) | 2 | 2 | 0 | 24 | 24 | 6, 6 | 0 |  |
| 39 bone Zenowal | 232 | 0 | 0 | - | - | - | - | - | - | - | - | - | unwalled: too little landward side: 120 m |
| 40 bone Ketapak | 244 | 595 | 595 | 1 | 1 (1) | 2 | 2 | 0 | 46 | 46 | 2, 2 | 0 |  |
| 42 bone Hari | 150 | 751 | 751 | 2 | 2 (2) | 2 | 2 | 0 | 3 | 3 | 4, 4 | 0 |  |
| 1 chalk Rik | 224 | 1562 | 1562 | 3 | 3 (3) | 1 | 1 | 0 | 24 | 24 | 7, 7 | 1: the built ground | its east end, past its outlying houses, meets a sea cliff about 30 m high (over 8 m: no tower, C55) |
| 2 chalk Wolo | 131 | 1516 | 1516 | 2 | 2 (2) | 1 | 1 | 0 | 0 | 0 | 7, 7 | 3: the waterfront; a stream; a stream | its west end has the waterfront between it and the sea, and no outlying houses near; its other two ends stop at a stream |
| 4 chalk Ran | 126 | 0 | 0 | - | - | - | - | - | - | - | - | - | unwalled: no landward side: its built ground meets the water all round |
| 5 chalk Sagorith | 136 | 939 | 939 | 3 | 3 (1) | 2 | 2 | 2 | 17 | 17 | 8, 6 | 0 |  |
| 6 chalk Tonos | 182 | 1460 | 1460 | 4 | 4 (4) | 1 | 1 | 0 | 13 | 13 | 9, 9 | 1: a cliff | its other end stops at a cliff whose foot is land |
| 8 chalk Zer | 187 | 0 | 0 | - | - | - | - | - | - | - | - | - | unwalled: too little landward side: 91 m |
| 9 chalk Sus | 221 | 812 | 812 | 2 | 2 (1) | 2 | 2 | 0 | 6 | 6 | 4, 4 | 0 |  |
| 10 chalk Malok | 216 | 1192 | 1192 | 1 | 1 (1) | 2 | 2 | 0 | 3 | 3 | 2, 2 | 0 |  |
| 11 chalk Ken | 110 | 1187 | 1187 | 1 | 1 (1) | 1 | 1 | 0 | 0 | 0 | 3, 3 | 1: a cliff | its other end stops at a cliff whose foot is land |
| 14 chalk Sal | 186 | 1497 | 1497 | 2 | 2 (2) | 2 | 2 | 0 | 13 | 13 | 4, 4 | 0 |  |
| 15 chalk Fapa | 209 | 1684 | 1684 | 3 | 3 (2) | 2 | 2 | 0 | 2 | 2 | 6, 6 | 0 |  |
| 17 chalk Sus | 230 | 1170 | 1170 | 3 | 3 (2) | 2 | 2 | 0 | 0 | 0 | 6, 6 | 0 |  |

**Towers:** 34 in the 20 walled cities (C56 33). Fourteen have two, one at each flank. Mawas (seed 13) gets its western
tower back: its run ended where the houses along the spit's shore road begin, with the waterfront between it and the
sea; now it is carried 76 m from there south-west, across the island path to the spit's houses (a jaw gate of 2.7 m),
to the water beside the first of them, and the two houses at the road's root, which stood against the kept ground with
no gap for the wall, are taken back in (44 homes outside, now 42). **Six have one**, each for a reason that is not
outlying houses but for Rik: Perinen, Zehor, Tonos and Ken each have a single flank on the shore, the other end
stopping at a cliff whose foot is land; Rik's east end does stand by its outlying houses, but beyond them is a sea cliff
of about 30 m (no tower over 8 m, C55); Wolo's west end has the waterfront between it and the sea, with no outlying
houses near (not this task's case), and its other two ends stop at a stream.

**Turrets:** 3, in the two cities with inner ends at the water: Sagorith's two inner ends 67 m apart, a turret each, and
Zel's two inner ends meeting the water 1.4 m apart, one turret between them; each 0.5 m from the water. Their four piers
are gone (Zel 8 to 6, Sagorith 8 to 6).

**Gates:** Mawas's 3 to 4 (the spit's path); the rest as C56. **The wall's length:** Mawas 1,445 to 1,520 m (the 76 m
carried); the rest as C56.

## Pictures

From above, 1 m a pixel, as C56's: the houses grey, the open plots orange, the play greens magenta, the market ringed
white; the bone wall white edged in black, the chalk bank green with its ditch dark blue outside; the gates yellow, the
piers red; a coastal tower a black dot in a double magenta ring; a **turret a black dot in an orange ring**; an end left
with no tower a cyan ring.

- The bone city of seed 13, Mawas: [before](bone-seed13-before.png), [after](bone-seed13-after.png): in the west, the
  cyan ring at the root of the spit's shore road is now a gate on that road and a tower at the water beside it; the
  houses along the spit stand outside.
- The bone city of seed 26, Zel: [before](bone-seed26-before.png), [after](bone-seed26-after.png): the two runs' inner
  ends in the south-west meet the water at one turret (orange ring) where two piers stood.
- The chalk city of seed 5, Sagorith: [before](chalk-seed5-before.png), [after](chalk-seed5-after.png): the two inner
  ends on the north shore each end in a turret.

## The bone city's turret

`unity/Assets/Boat/Scripts/IslandMaker/City/BoneWall.cs` (`BoneWall.Make("turret", 0, seed)`), in the bone guide's
`architecture.md`: the coastal tower's drum made short and plain, from the same stuff.

- **A drum of great vertebrae** 2.5 m across, 6 or 7 courses of 0.6 m by the seed (3.6 to 4.2 m), staggered and turned
  as the tower's, narrowing a little, round a core of shingle; a bone gone here and there from the top course.
- **A cap**, one round of shoulder blade (the vertebra look) over the drum, and on it a **coping** of vertebrae stood in
  a broken ring (every other place of twelve).
- **No look-out:** no platform proud of the drum, no rib stakes, no crossed jaws, no lamp, no ladder. 4.4 to 5 m high,
  about half the coastal tower (7.8 to 9 m), 3.4 m across.

[The sheet](bone-turret.png) (from the street, a corner, 100 m, each close; [its facts](bone-turret.md)):

| # | Seed | Variation | Plot (m) | Built w x d, high (m) | Door: middle x, z; wide x high (m) | Triangles (reckoned, inside) | Shape |
|---|---|---|---|---|---|---|---|
| 1 | 1 | 0: furniture | 3.4 x 3.4 | 3.45 x 3.48, 5.02 | none | 2784 (800, 0) | `4925e974` |
| 2 | 2 | 0: furniture | 3.4 x 3.4 | 3.47 x 3.47, 5.01 | none | 2740 (788, 0) | `91f8f25b` |
| 3 | 3 | 0: furniture | 3.4 x 3.4 | 3.47 x 3.47, 4.42 | none | 2388 (692, 0) | `a21d8893` |
| 4 | 4 | 0: furniture | 3.4 x 3.4 | 3.48 x 3.48, 5.01 | none | 2740 (788, 0) | `32d2c4a5` |

The chalk city's turret is proposed in its guide (`docs/design/cities/chalk/architecture.md`): a plain flint drum 4.2 m
across (the bank is 4 m thick) and 3.8 m high, one chalk band, on the tower's sarsen plinth, a flat lid and a low
parapet of chalk blocks, no gallery, cap or cresset; the plan lays its place and size (`CityWalls.Chalk`), the recipe
waits on the owner.

## What moved, and why

The wall is laid after everything else, so no plot, street, square, yard or quay moves. The plan's other tests pass as
they were, long ones too; no kept number moved. What changed:

- **Mawas's wall** (seed 13): 75 m longer, one more gate, one more pier (the new gate's two, less the end's), its
  western tower, two homes taken back in.
- **Zel's and Sagorith's piers:** the inner ends' four piers are now three turrets.
- **C55's ends test** (`EachEndTowardTheShore...`) now asks an inner end at the water for a turret and no pier (was: a
  pier). **C56's outermost test** says the ends between the towers end at turrets.
- **C56's walks test** (`HousesARoadLeadsOutToBeyondTheMainBuiltGroundStayOutsideAndTheirWalksGoThroughAGate`) now
  walks Mawas's outlying houses too: 40 of 43 walks to the market come in through a gate, the rest round the wall's end.

## The Unity half (not in this task)

- **Draw each turret** (`plan.wall.turrets`) where a pier stood: the bone city's from `BoneWall.Make("turret", 0, seed)`
  set at `at`, facing `facing`, carried down to `foot`; the chalk city's waits on its recipe (a flint drum of
  `turretHigh` by `turretWide` meanwhile). No pier at an end at a turret (`wall.piers` already leaves it out).
- **Mawas's carried wall** is on its run's `line` like any carried part (`Shoreward()`), its gate in `gates`: nothing
  new to draw but the run, the gate and the tower already drawn.
- **Pictures:** Mawas's west flank from the spit's road (the gate, the tower at the water, the houses outside); Zel's
  turret from the shore.

## Proof

`core/Tests.Islandmaker/CityWallTests.cs`: `EachWalledKindHasItsTurretAboutHalfItsTowersHeight`,
`TheBoneTurretIsItsOwnBoneUnderFourThousandTrianglesWithNoLookOutInFourShapes` (2,388 to 2,784 triangles),
`AnInnerEndOfAWallInSeveralRunsEndsAtTheWaterInATurret` (Zel, Sagorith: every inner end at a turret, no bare pier, each
turret under 3 m from the water, off the towers and the other turrets),
`AnEndStoppedByOutlyingHousesIsCarriedBesideThemToTheWaterAndItsTowerAndTheyStayOutside` (Mawas: two towers, none
inland, the carried way wraps no outlying plot, crosses their road only at a gate, at most four taken back in and those
inside), and C52's, C55's and C56's as above: 18 of 18 (6.6 minutes with the long ones).

Run on this branch (cloud, .NET 8, no Unity): `CityWallTests` 18 of 18 with the long ones; the plan's long tests with no
kept number moved: `CityPlanTests` and `CityOpenTests` 28, `CityShoreTests`, `CityMajorsTests`, `CityYardTests`,
`CityThemesTests` and `CityHouseFormsTests` 28, `PeopleCityTests`, `TalkCityTests` and `CityBuildingsTests` 32, all
passing; `node tools/check/picked.mjs origin/task/C56-wall-simple-line --run` (18 projects of 21, 1,008 tests, and the
tools' tests: fail 0); `node tools/work/lint.mjs`: no errors.
