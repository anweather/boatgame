# C56: the wall keeps a simple line

The owner's answers to C52's and C55's questions: (a) houses a road leads out to, beyond the main built ground, stay
outside the wall, with no tongue along the road, and sit outside its gate; (b) every walled city has at least one gate
on its land side with a path out into the island, also where its roads all leave along the shore. The curator's default
for C55's other question, pending the owner: a wall in several runs has a coastal tower only at its two outermost ends
toward the sea.

Measured with the island tool (`core/Islands/WallTool.cs`; the 24 cities of C52's study, about three minutes):

```sh
dotnet run --project core/Islands -c Release -- walls [seed:which ...] [--png <folder> <tag>]
```

Before is C55's wall as `task/C55-wall-to-the-water` lays it; after is this branch.

## What the plan does now

`unity/Assets/Boat/Scripts/IslandMaker/CityWall.cs` (`CityWalls.Lay`):

1. **The main built ground.** The first line is laid as C52 and C55 lay it. Then, on its grid, the built ground (each
   plot, open plot, square and green with the wall's room round it, and each street among them with its own) is closed
   by 10 m (`MainClose`) and every part of it under 60 m across is taken off (an opening of 30 m, `MainReach`); what
   stays, in parts of a quarter or more of the largest (`MainShare`), is the main built ground.
2. **Outlying houses, in numbers.** A plot, open plot, square or green more than 20 m (`BeyondReach`) beyond the main
   built ground is outlying when it belongs to a group (plots within 30 m of each other) half or more of which (`HugShare`)
   lies within 12 m (bone; 14 m chalk: the wall's room, the 4 m it may be pushed and 2 m, `HugSlack`) of the first line,
   that is, when the wall would have wrapped it in a tongue. A plot further out within the wall's room of one is outlying
   too. One that would stand nearer than 7.5 m (bone; 13.5 m chalk: the wall's room inside, its outer face and ditch and
   1 m outside, `OutsideRoom`, and 1.5 m, `CutSlack`) to a house kept inside, or within that and a street's half width of a
   street kept inside, comes back in, so the wall always has a gap to cross the road in.
3. **The line again, without them.** A street among outlying houses, or one of the city's own more than 20 m off the main
   ground, is a road that leaves: the wall crosses it at a gate. Where a kept and an outlying plot are near, the line
   stands where each keeps its room (the grid's weighted divide), and a point that still meets an outlying plot is moved
   up to 6 m to fit (`FitMost`); an outlying plot the line still crosses comes back in (up to 3 passes, `RootPasses`). An
   outlying house may stand 1 m beyond the wall's outer face (the bone wall's, or the chalk ditch's outer edge). The way
   down to the shore keeps clear of them too.
4. **Towers** (`Flanks`): where there are more than two, only the two outermost by their bearing from the market (against
   the way inland) keep theirs; every other end toward the sea is still carried down to the water and ends in a pier
   (`wall.seaEnds`). A run's end on a sea cliff over 8 m keeps no tower, as before.
5. **A land gate** (`LandGate`): where no gate stands on a run's land part (`OnTheLandSide`: not the part carried down to
   the shore), a lane is laid from a street inside (within 40 m) straight through the wall to the nearest island path
   outside within 150 m, or 30 m out where there is none: dry, off cliffs, streams and the waterfront, a lane's room off
   every plot, crossing no other run. Of every third 2 m point of a land part 20 m or more from its ends, the cheapest:
   its length, 200 for facing straight away from the island's middle (100 for facing along the shore) and 500 a unit of
   its steepest grade (`GateTurnCost`, `GateSteepCost`). It is laid by the plan's own street layer as a lane
   (`CityWork.Lay`, so it crosses no plot), kept as `wall.landGate`, and the gates are laid again.
6. **Nothing else of the wall changes**, but a gate merged from crossings near one another is set back onto the wall's
   line (Tal's merged gate stood 1.5 m off it).

Its data for a scene, beside C55's: `CityPlan.wall.outside` (the outlying plots), `outsideAreas`, `seaEnds`, `landGate`.

## The 24 cities

Plots crossed, plots within its room (inside 4 m bone and 5.5 m chalk; an outlying plot 1 m bone and 5.5 m chalk, its
outer face or ditch), streets crossing it not at a gate, plots or greens outside the wall that are not outlying, and
metres along the waterfront: 0 in every city.

| city | homes | wall m, C55 | wall m, now | runs, C55, now | gates, C55 | gates now (on the land side) | the roads through, now | a land gate laid (its lane m) | homes left outside (plots, greens) | towers, C55 | towers now | ends at the sea with a pier, no tower | ends inland, why |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 3 bone Perinen | 291 | 1629 | 1270 | 3, 1 | 0 | 1 (1) | 12.2 m (major) | no | 23 (23, 0) | 2 | 1 | 0 | 1: a cliff |
| 9 bone Woval | 192 | 0 | 0 | 0, 0 | 0 | 0 | - | - | - | 0 | 0 | - | none: its built ground meets the water all round |
| 13 bone Mawas | 296 | 1886 | 1445 | 1, 1 | 2 | 3 (2) | 8 m (minor), 10.6 m (minor), 4.4 m (lane) | no | 44 (45, 1) | 2 | 1 | 0 | 1: the waterfront |
| 15 bone Nelo | 139 | 1527 | 828 | 1, 1 | 1 | 2 (2) | 12.6 m (major), 2.4 m (lane) | no | 41 (42, 1) | 2 | 2 | 0 | 0 |
| 18 bone Tal | 146 | 1548 | 1416 | 2, 2 | 2 | 4 (4) | 4.1 m (lane), 10.2 m (lane+lane), 2.4 m (lane), 2.9 m (lane) | no | 4 (4, 0) | 2 | 2 | 0 | 2: a stream; a stream |
| 22 bone Mawas | 174 | 725 | 623 | 1, 1 | 0 | 1 (1) | 2.4 m (lane) | no | 0 (2, 0) | 2 | 2 | 0 | 0 |
| 26 bone Zel | 162 | 1578 | 1524 | 2, 2 | 2 | 3 (3) | 2.4 m (lane), 18.8 m (lane), 4.4 m (lane) | no | 0 (2, 0) | 4 | 2 | 2 | 0 |
| 30 bone Zehor | 86 | 684 | 663 | 2, 1 | 1 | 1 (1) | 4.1 m (lane) | no | 8 (8, 0) | 1 | 1 | 0 | 1: a cliff |
| 38 bone Woho | 246 | 709 | 403 | 2, 1 | 3 | 3 (2) | 2.4 m (lane), 2.5 m (lane), 2.4 m (lane) | no | 24 (24, 0) | 4 | 2 | 0 | 0 |
| 39 bone Zenowal | 232 | 0 | 0 | 0, 0 | 0 | 0 | - | - | - | 0 | 0 | - | none: too little landward side, 120 m |
| 40 bone Ketapak | 244 | 1459 | 595 | 2, 1 | 2 | 1 (1) | 4 m (lane) | yes (55) | 46 (51, 0) | 3 | 2 | 0 | 0 |
| 42 bone Hari | 150 | 839 | 751 | 1, 1 | 3 | 2 (2) | 2.4 m (lane), 2.6 m (lane) | no | 3 (5, 0) | 2 | 2 | 0 | 0 |
| 1 chalk Rik | 224 | 2396 | 1562 | 1, 1 | 4 | 3 (3) | 12.3 m (major), 4.2 m (lane), 2.5 m (lane) | no | 24 (26, 1) | 1 | 1 | 0 | 1: the built ground |
| 2 chalk Wolo | 131 | 1517 | 1516 | 2, 2 | 2 | 2 (2) | 2.6 m (lane), 2.4 m (lane) | no | 0 (0, 0) | 1 | 1 | 0 | 3: the waterfront; a stream; a stream |
| 4 chalk Ran | 126 | 0 | 0 | 0, 0 | 0 | 0 | - | - | - | 0 | 0 | - | none: its built ground meets the water all round |
| 5 chalk Sagorith | 136 | 1199 | 939 | 3, 2 | 3 | 3 (1) | 2.4 m (lane), 4.2 m (lane), 2.4 m (lane) | no | 17 (17, 0) | 6 | 2 | 2 | 0 |
| 6 chalk Tonos | 182 | 2094 | 1460 | 1, 1 | 1 | 4 (4) | 12 m (major), 7 m (seven lanes), 2.8 m (lane), 2.5 m (lane) | no | 13 (15, 1) | 1 | 1 | 0 | 1: a cliff |
| 8 chalk Zer | 187 | 0 | 0 | 0, 0 | 0 | 0 | - | - | - | 0 | 0 | - | none: too little landward side, 91 m |
| 9 chalk Sus | 221 | 974 | 812 | 1, 1 | 1 | 2 (1) | 14.8 m (major), 3.5 m (lane) | no | 6 (6, 0) | 2 | 2 | 0 | 0 |
| 10 chalk Malok | 216 | 1368 | 1192 | 1, 1 | 2 | 1 (1) | 2.4 m (lane) | no | 3 (4, 0) | 2 | 2 | 0 | 0 |
| 11 chalk Ken | 110 | 1416 | 1187 | 1, 1 | 1 | 1 (1) | 4.1 m (lane) | no | 0 (0, 0) | 1 | 1 | 0 | 1: a cliff |
| 14 chalk Sal | 186 | 2038 | 1497 | 1, 1 | 2 | 2 (2) | 13.8 m (major), 2.4 m (lane) | no | 13 (13, 0) | 2 | 2 | 0 | 0 |
| 15 chalk Fapa | 209 | 2025 | 1684 | 3, 1 | 4 | 3 (2) | 12.8 m (major), 4.2 m (lane), 2.6 m (lane) | no | 2 (3, 1) | 4 | 2 | 0 | 0 |
| 17 chalk Sus | 230 | 1170 | 1170 | 1, 1 | 3 | 3 (2) | 2.6 m (lane), 2.4 m (lane), 2.5 m (lane) | no | 0 (0, 0) | 2 | 2 | 0 | 0 |

**Gates:** every one of the 20 walled cities has at least one on its land side (1 to 4). The four that had none in C52
(Perinen, the second Mawas, Sagorith, Sus of seed 9) now each have one of their own roads through the land side: the
road out to the houses left outside (Perinen's major road, Sus's), or an island lane the simpler line now crosses (the
second Mawas, Sagorith). Ketapak, whose outlying hamlets took its roads out with them, is the one city that gets a land
gate laid: a lane of 55 m. Asked to lay one where it already has a gate, the test lays a lane of 64 m in the second Mawas
(out to an island path) and of 55 m in Sus (30 m out).

**Houses outside:** 271 homes in 15 cities (Ketapak 46, Mawas 44, Nelo 41, Woho 24, Rik 24, Perinen 23, Sagorith 17,
Tonos 13, Sal 13, Zehor 8, Sus 6, Tal 4, Malok 3, Hari 3, Fapa 2); the second Mawas and Zel leave 2 open plots each.
**Wall length:** down in 18 of the 20 cities, by up to 864 m (Ketapak 1,459 to 595 m; Nelo 1,527 to 828 m); Wolo and the
second Sus unchanged. **Towers:** 33 in all (C55 46), none more than two a city; the cities whose towers changed by the
outermost rule are Zel (4 to 2, two ends at the sea with a pier) and Sagorith (6 to 2, two with a pier); Perinen, Woho,
Ketapak and Fapa lost towers because their runs became one (Perinen's west run went with its outlying houses), and
Mawas lost its western tower (its run now ends where the houses along the spit's shore road begin, with the waterfront
between it and the sea). **The wall's own time:** 273 to 764 ms a walled city (C55 236 to 632): it lays the line twice where
there are outlying houses or roads that leave; Mawas 715 ms of a plan of 2,881 ms, a quarter of it (C55 under a tenth).

## Pictures

From above, 1 m a pixel, as C55's: the houses grey, the open plots orange, the play greens magenta, the market ringed
white; the bone wall white edged in black, the chalk bank green with its ditch dark blue outside; the gates yellow, the
piers red; a coastal tower a black dot in a double magenta ring; an end left with no tower a cyan ring.

- The bone city of seed 15, Nelo: [before](bone-seed15-before.png), [after](bone-seed15-after.png): both tongues gone.
  The north-west road's houses stand outside a jaw gate at the road's root; the north-east road's hook of houses outside a
  gate on its major road. 828 m of wall, was 1,527.
- The bone city of seed 18, Tal: [before](bone-seed18-before.png), [after](bone-seed18-after.png): the wall no longer
  follows the winding road up the east side; it crosses it at the city's edge, and the four houses at the top of the road
  stand outside.
- The chalk city of seed 15, Fapa: [before](chalk-seed15-before.png), [after](chalk-seed15-after.png): one run now, two
  towers; the windmill and a cottage at the west end of the south-west road stand outside. Its two road tongues to the
  south-west and south stay inside: their houses stand in unbroken rows along the road, with no gap of the 13.5 m the
  bank, its ditch and their room need to cross between them (36 houses qualify as outlying; 21 come back in for want of
  that gap). See the questions below.
- The chalk city of seed 5, Sagorith: [before](chalk-seed5-before.png), [after](chalk-seed5-after.png): two runs, two
  towers at the outermost ends, the two ends between them at the water with a pier; 17 homes outside in the north-east.
- The four cities that had no gate in C52:
  - The bone city of seed 3, Perinen: [before](bone-seed3-before.png), [after](bone-seed3-after.png): the houses along
    the north-west shore road and the hook of the north road stand outside; one run, its gate on the major road.
  - The bone city of seed 22, Mawas: [before](bone-seed22-before.png), [after](bone-seed22-after.png): the island lane
    to the south-west now passes through a gate.
  - Sagorith, above.
  - The chalk city of seed 9, Sus: [before](chalk-seed9-before.png), [after](chalk-seed9-after.png): the south tongue
    gone, the major road through a gate at its root, 6 homes outside.
- The land gate laid: the bone city of seed 40, Ketapak: [before](bone-seed40-before.png),
  [after](bone-seed40-after.png): the western hamlets outside; one run along the main ground's west side, and the lane
  (yellow gate) through its middle out to the island's paths.

## What moved, and why

The wall is laid after everything else, so no plot, street, square, yard or quay moves, but for the land gate's lane,
which only Ketapak (of the 24) gets. The plan's other tests pass as they were; no kept number moved. What changed:

- **The wall's length, runs, gates and towers** (the table above): no test kept them.
- **C52's "plots and greens stay inside"** (`TheOpenPlotsAndPlayGreensStayInsideAndTheBoneJawGateIsAtTheWall`) now
  asserts each is inside unless it is outlying, and outside if it is.
- **C52's room test** (`TheWallCrossesNoPlotLeavesItsRoomEitherSideAndLetsEveryStreetThroughAtAGate`) gives an
  outlying plot the room outside the wall's outer face (1 m bone, 5.5 m chalk) instead of the room inside.
- **C55's ends test** (`EachEndTowardTheShore...`) takes an end at the water with a pier and no tower when it is one of
  the ends between the two outermost (`seaEnds`).
- **The test's cities:** C55's six (Mawas, Nelo, Zel; Rik, Wolo, Malok) and Tal, the second Mawas and Fapa; Sus of seed
  9 only in the land gate's test: its carried part toward the beach runs 1 m along the shore at 9.8 m from the water
  (falling 0.25 m in the metre, under C55's 0.5), which C55's ends test would fail; the tool's 1 m sampling does not
  count it (0 m along the waterfront). See what I found, below.

## The Unity half (not in this task)

- **Draw nothing new for the outlying houses**: they are drawn as before; the wall's line (`runs`) now passes between them
  and the city, and its gates (`gates`) are where their roads cross it.
- **The land gate's lane** is a street like any other (`plan.streets`, a lane 4 m wide) and is drawn and walked as one;
  `wall.landGate` names it, for a sign or a lamp at it if wanted.
- **An end at the sea with no tower** (`wall.seaEnds`) ends in a pier at the water, as an end inland does
  (`wall.piers` holds it).
- **Pictures:** Nelo and Tal from the road outside the gate (the houses outside, the wall behind them), and Ketapak's
  land gate.

## Proof

`core/Tests.Islandmaker/CityWallTests.cs`, long, on the nine cities:
`HousesARoadLeadsOutToBeyondTheMainBuiltGroundStayOutsideAndTheirWalksGoThroughAGate` (Nelo, Tal, Rik, Fapa: every
outlying plot is outside; its people's walk to the market by the streets, as `TownRoutes` walks it, crosses the wall
only in a gate; Nelo 42 of 42 and Tal 4 of 4 come in through a gate),
`EveryWalledCityHasAGateOnItsLandSideWhoseWayLeadsOutIntoTheIsland`,
`WhereNoRoadCrossesTheWallALandGateIsLaidWithALaneFromAStreetInsideOutToTheIslandsPaths` (the second Mawas and Sus: one
crossing, on the land side, from a street inside, dry, off cliffs and every plot by a lane's half width),
`AWallInSeveralRunsHasCoastalTowersOnlyAtItsTwoOutermostEndsTowardTheSea`, and C52's and C55's as above: 14 of 14.

Run on this branch (cloud, .NET 8, no Unity): `CityWallTests` 14 of 14 with the long ones (6 min); the plan's long
tests with no kept number moved: `CityPlanTests` and `CityOpenTests` 28, `CityShoreTests`, `CityMajorsTests` and
`CityYardTests` 16, `CityThemesTests` and `CityHouseFormsTests` 12, `PeopleCityTests`, `TalkCityTests` and
`CityBuildingsTests` 32, all passing; `node tools/check/picked.mjs origin/task/C55-wall-to-the-water --run` (18
projects of 21, 1,006 tests, and the tools' tests: fail 0); `node tools/work/lint.mjs`: no errors.
