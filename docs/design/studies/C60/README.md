# C60: a wall that ends below a high sea cliff has its coastal tower on the cliff top

The owner's answer to C58's question about Rik's east end: "A tower on the cliff top". C55 left a wall's end bare where
the ground beyond it is a sea cliff over 8 m (`RockMost`): a wall is not carried down a face that high.

Measured with the island tool (`core/Islands/WallTool.cs`; the 24 cities of C52's study, about four minutes):

```sh
dotnet run --project core/Islands -c Release -- walls [seed:which ...] [--png <folder> <tag>]
```

Before is C58's wall as `task/C58-wall-both-flanks` lays it; after is this branch.

## What the ground is at these ends

None of these ends stands on the sea cliff's top itself. Since C56 kept the line to the main built ground, each one
stops at the **foot of an inland cliff**: the ground rises in a cliff from the wall's end onto a flat top, and that top
ends 40 to 60 m further on in a sea cliff over 8 m. Rik's east end is at 12 m, below a 15 m chalk step onto a top at
28 m whose edge falls 28 m to the sea 47 m away (its outlying houses stand on that top, which is why its reason is "the
built ground"); Perinen's south-east end is at 3 m below a 33 m cliff onto a top at 36 to 38 m, the island road along it,
falling 37 m to the sea. Zehor and Ken are the same ground; Tonos is not (below).

## What the plan does now

`unity/Assets/Boat/Scripts/IslandMaker/CityWall.cs` (`CityWalls.OnTheCliffTop`):

1. **The sea cliff's edge:** an end that cannot reach the water (C55's ways, C58's way past outlying houses) and joins
   no other run is looked out from on C55's bearings (within `ShoreTurnMost`, 90 degrees, of its line, in `ShoreTurn`
   steps) up to `ShoreReach` (120 m) (`SeaCliffEdge`): the way may climb a cliff and cross the top beyond, never a
   stream, a lake, the built ground or the outlying houses' room, the waterfront, the quay, the yard or another run; it
   ends where the last stretch of cliff ground meets the water within `CliffAcross` (15 m) and the ground at that
   cliff's top stands more than `RockMost` (8 m) over the sea. A shore the ground reaches by low ground, or by a
   cliff of 8 m or less, is not this case (C55 already goes down to it).
2. **The tower's foot, set back:** the full coastal tower of its kind (`towerHigh`, `towerWide`) stands on that way
   back from the edge, its drum's side **`CliffBack`, 2 m, from the first cliff ground** or further: the ground's kinds
   (`GroundAt`) are known on a 2 m step, so the edge itself is known only to 2 m, and 2 m more keeps the plinth on the
   top's own ground, none of it on the face. It is moved back in 0.5 m steps (no more than `CliffBackMost`, 12 m)
   until the ground 2 m round the drum is neither cliff, road, stream nor water and the drum keeps a street's room
   (half its width and `StreetPad`) and 2 m off every plot (`SafeFoot`). The nearest such tower wins, a turn costing as
   C55's do. The four laid are 2.5 to 3.5 m back; the ground under each drum falls no more than 0.4 m.
3. **Its data:** it is in `wall.towers` with the other coastal towers, `cliffTop` set, `overSea` its ground's height
   over the sea, `fromEdge` its drum's side back from the edge, `fromEnd` the straight way from the wall's end below,
   `facing` out over the sea, `carried` 0; `run` and `atStart` name the end it stands for.
4. **The wall is not carried up to it.** The cliff stands for the wall between the end and the tower, as C55 let a cliff
   do; the end keeps its pier and its reason in `wall.inland`. Flanks treats the tower as any coastal tower (no city
   has a third).
5. **Nothing else of the wall changes:** gates, piers, turrets, the homes outside, the lengths and the line are as C58
   left them in all 24 cities, to the metre.

## The 24 cities

Plots crossed, plots within the wall's room, streets crossing it not at a gate, plots or greens outside that are not
outlying, and metres along the waterfront: 0 in every city, as in C58. Every column but the towers is C58's.

| city | homes | wall m | gates (on the land side) | towers, C58 | towers now | on a cliff top: where from the market, m over the sea, m back from the edge, m from the wall's end below | turrets | homes outside | piers | ends inland, why | fewer than two towers, why |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 3 bone Perinen | 291 | 1270 | 1 (1) | 1 | 2 | the south-east tower, over the south shore: 37 m, 3.0 m, 53 m | 0 | 23 | 3 | 1: a cliff |  |
| 9 bone Woval | 192 | 0 | - | - | - | - | - | - | - | - | unwalled: no landward side: its built ground meets the water all round |
| 13 bone Mawas | 296 | 1520 | 4 (2) | 2 | 2 | - | 0 | 42 | 8 | 0 |  |
| 15 bone Nelo | 139 | 828 | 2 (2) | 2 | 2 | - | 0 | 41 | 4 | 0 |  |
| 18 bone Tal | 146 | 1416 | 4 (4) | 2 | 2 | - | 0 | 4 | 10 | 2: a stream; a stream |  |
| 22 bone Mawas | 174 | 623 | 1 (1) | 2 | 2 | - | 0 | 0 | 2 | 0 |  |
| 26 bone Zel | 162 | 1524 | 3 (3) | 2 | 2 | - | 1 | 0 | 6 | 0 |  |
| 30 bone Zehor | 86 | 663 | 1 (1) | 1 | 2 | the south-west tower, over the south shore: 38 m, 2.5 m, 49 m | 0 | 8 | 3 | 1: a cliff |  |
| 38 bone Woho | 246 | 403 | 3 (2) | 2 | 2 | - | 0 | 24 | 6 | 0 |  |
| 39 bone Zenowal | 232 | 0 | - | - | - | - | - | - | - | - | unwalled: too little landward side: 120 m |
| 40 bone Ketapak | 244 | 595 | 1 (1) | 2 | 2 | - | 0 | 46 | 2 | 0 |  |
| 42 bone Hari | 150 | 751 | 2 (2) | 2 | 2 | - | 0 | 3 | 4 | 0 |  |
| 1 chalk Rik | 224 | 1562 | 3 (3) | 1 | 2 | the east tower, over the south-east shore: 29 m, 2.5 m, 41 m | 0 | 24 | 7 | 1: the built ground |  |
| 2 chalk Wolo | 131 | 1516 | 2 (2) | 1 | 1 | - | 0 | 0 | 7 | 3: the waterfront; a stream; a stream | its west end has the waterfront between it and the sea, and no outlying houses near; its other two ends stop at a stream |
| 4 chalk Ran | 126 | 0 | - | - | - | - | - | - | - | - | unwalled: no landward side: its built ground meets the water all round |
| 5 chalk Sagorith | 136 | 939 | 3 (1) | 2 | 2 | - | 2 | 17 | 6 | 0 |  |
| 6 chalk Tonos | 182 | 1460 | 4 (4) | 1 | 1 | - | 0 | 13 | 9 | 1: a cliff | its other end stops on a terraced slope whose low cliffs step down to the shore by the waterfront: no sea cliff |
| 8 chalk Zer | 187 | 0 | - | - | - | - | - | - | - | - | unwalled: too little landward side: 91 m |
| 9 chalk Sus | 221 | 812 | 2 (1) | 2 | 2 | - | 0 | 6 | 4 | 0 |  |
| 10 chalk Malok | 216 | 1192 | 1 (1) | 2 | 2 | - | 0 | 3 | 2 | 0 |  |
| 11 chalk Ken | 110 | 1187 | 1 (1) | 1 | 2 | the north-east tower, over the north-east shore: 26 m, 3.5 m, 50 m | 0 | 0 | 3 | 1: a cliff |  |
| 14 chalk Sal | 186 | 1497 | 2 (2) | 2 | 2 | - | 0 | 13 | 4 | 0 |  |
| 15 chalk Fapa | 209 | 1684 | 3 (2) | 2 | 2 | - | 0 | 2 | 6 | 0 |  |
| 17 chalk Sus | 230 | 1170 | 3 (2) | 2 | 2 | - | 0 | 0 | 6 | 0 |  |

**Towers:** 38 in the 20 walled cities (C58 34): **four on a cliff top**, each the full coastal tower:

- **Rik's east tower** (chalk, seed 1): 28.7 m over the sea, 2.5 m back from the edge, 41 m from the wall's east end
  below it, facing south-east over the sea; its outlying houses on the same top stand inland of it, outside the wall.
- **Perinen's south-east tower** (bone, seed 3): 37.1 m over the sea, 3.0 m back, 53 m from the end, facing south; the
  island road runs along the top between the end's cliff and the tower.
- **Zehor's south-west tower** (bone, seed 30): 38.0 m over the sea, 2.5 m back, 49 m from the end, facing south.
- **Ken's north-east tower** (chalk, seed 11): 25.8 m over the sea, 3.5 m back, 50 m from the end, facing north-east.

Now **eighteen** walled cities have a tower at both flanks; **two** have one: Wolo (its west end has the waterfront
between it and the sea; its other ends stop at a stream) and Tonos.

## The ends at a cliff whose foot is land (C58's four), for the owner

C58 named Perinen, Zehor, Tonos and Ken as ends "at a cliff whose foot is land". Measured, three of them are plainly
Rik's case and now have their tower; one is not, and is unchanged.

| city | the end now | the ground | what it has now | proposed (the owner's) |
|---|---|---|---|---|
| Perinen | south-east, 3 m up | a 33 m cliff rises from the end onto a top at 36 to 38 m (the island road on it), whose edge falls 37 m to the sea 52 m south | **changed:** a pier at the end, the coastal tower on the cliff top | as built; or carry the wall up the cliff (below) |
| Zehor | south-west, 15 m up | a cliff rises to a top at about 38 m, falling to the sea 59 m south | **changed:** as Perinen | as Perinen |
| Ken | north-east, 3 m up | a cliff rises east onto a top at about 26 m, falling to the sea 60 m north-east | **changed:** as Perinen | as Perinen |
| Tonos | north-east, 10.5 m up | terraces step down south-east in low cliffs (each a few metres, their feet land) to the beach 26 m off, the waterfront running along that beach from just south-west | **unchanged:** a pier, the end bare | carry the wall down the terraces to the beach (a way that goes down cliffs whose foot is the next terrace, each under `RockMost`) and end it in a coastal tower at the water, kept `WaterfrontClear` off the waterfront; or a turret on the last terrace over the beach |

## Pictures

From above, 1 m a pixel, as C58's: the houses grey, the open plots orange, the play greens magenta, the market ringed
white; the bone wall white edged in black, the chalk bank green with its ditch dark blue outside; the gates yellow, the
piers red; a coastal tower a black dot in a double magenta ring (a cliff-top one the same); a turret an orange ring; an
end left with no tower at the water a cyan ring.

- The chalk city of seed 1, Rik: [before](chalk-seed1-before.png), [after](chalk-seed1-after.png): east of the city the
  cyan ring at the wall's end keeps its pier; the new tower stands 41 m south-east of it on the cliff top over the sea.
- The bone city of seed 3, Perinen: [before](bone-seed3-before.png), [after](bone-seed3-after.png): south-east, beyond
  the island road, the tower on the cliff top 53 m from the end.
- Zehor, seed 30: [before](bone-seed30-before.png), [after](bone-seed30-after.png); Ken, chalk seed 11:
  [before](chalk-seed11-before.png), [after](chalk-seed11-after.png).

## What moved, and why

The wall is laid after everything else, and the new tower changes no line, gate or pier: no plot, street, square, yard
or quay moves, and no kept number. What changed: four towers more (Rik, Perinen, Zehor, Ken, 1 to 2 each), and C55's
ends test (`EachEndTowardTheShore...`) now looks only at the towers at a wall's end (`!cliffTop`); a cliff-top tower
has its own test.

## The Unity half (not in this task)

- **Draw each cliff-top tower** (`plan.wall.towers` with `cliffTop`) as the coastal tower is drawn (the bone city's
  `BoneWall.Make("coastal tower", 0, seed)`, the chalk city's `towerHigh` by `towerWide`), at `at`, facing `facing`
  out to sea, carried down to `foot` (the ground falls under 0.4 m under them).
- **No wall from the end to it:** the end keeps its pier; draw nothing between (the cliff stands for the wall).
- **Its lamp or look-out faces the sea** from `overSea` (26 to 38 m): seen from a boat it should read as the city's
  flank mark on the headland.
- **Pictures:** Rik's east tower from the sea below the cliff, and from the wall's end looking up; Perinen's from the
  island road.

## Proof

`core/Tests.Islandmaker/CityWallTests.cs`: `AnEndBelowACliffWhoseTopMeetsTheSeaHasItsCoastalTowerOnTheCliffTopItsFootSafe` (Rik,
Perinen: two towers, one on a cliff top, its end kept with its reason and pier, the full tower, over `RockMost` over
the sea, `CliffBack` to `CliffBackMost` back from the edge, the ground under the drum falling under 1 m, its foot off
cliff, road, street, plot and water, a cliff's edge before it on its facing and the sea within `CliffAcross` below;
the outlying houses still outside), `AnEndBelowACliffWhoseTopFallsToALowShoreHasNoCliffTopTower` (Tonos), and C52's to
C58's as before: 20 of 20 (10 minutes with the long ones).

Run on this branch (cloud, .NET 8, no Unity): `CityWallTests` 20 of 20 with the long ones; the plan's long tests with no
kept number moved: `CityPlanTests`, `CityOpenTests`, `CityShoreTests`, `CityMajorsTests`, `CityYardTests`,
`CityThemesTests`, `CityHouseFormsTests`, `PeopleCityTests`, `TalkCityTests` and `CityBuildingsTests`, 88 of 88 (47
minutes); `node tools/check/picked.mjs origin/task/C58-wall-both-flanks --run` (18 projects of 21, 1,008 tests, and the
tools' tests: 269 pass, 0 fail, 20 skipped); `node tools/work/lint.mjs`: no errors.
