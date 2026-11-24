# W02. The world wraps east to west

**Size:** S · **Milestone:** M2

## Goal

The user, 2026-11-18: the world wraps east to west, with an ice wall to the north and a long sandy beach
with a sandstorm beyond it to the south. Size (the user): 40 map squares around (240 km, about 12 hours'
sailing to circle it) by 20 north to south (120 km), about 480 islands. Today the sea goes on for ever
(D13: 6 km squares from the seed). This: the wrap.

## Build

1. The map is 40 squares around: sailing east past the last square brings you to the first, seamlessly.
   The islands' grid, the weather (cells, fronts, storms, B105's drift), the swell and the sea's waves
   all repeat with that period, in the sums the core builds; no seam to see or feel.
2. Positions stay small: a raft crossing the seam is moved by the circumference with everything near it
   (the crew, loose things, the camera), the same on every machine in a session.

## Done when

- Core tests: the islands, weather and waves equal across the seam (x and x + 240 km); a raft sailed
  across it by script, and two players across it together.
- The check layers the change touches; ADR D13 updated (the world's size and edges).

## As built: the plain part (core, 2026-11-19)

- **`World`** (`unity/Assets/Boat/Scripts/Sea/World.cs`, in the core): the world's size and wrap in one place.
  `Around` 240 km (`SquaresAround` 40 of `IslandPlan.Square`), `NorthSouth` 120 km (`SquaresNorthSouth` 20);
  the seam is the line `West` = `East` - `Around`: `West` -123 km, `East` 117 km, a squares' edge, so the
  home island (0, 300) is 117 km from it one way and 123 km the other. `South` -63 km and `North` 57 km are
  only named (W03 builds the ice wall, W04 the sand coast). `Wrap(x)` into [`West`, `East`); `Toward(from,
  to)` the shortest way east (negative west) across the seam or not; `Offset`, `Distance`; `Near(x, to)` the
  copy of a place nearest another; `Column` wraps a lattice's index; `Fit(size)` the nearest size that goes a
  whole number of times round (`CellsAround`). Each leaves a number away from the seam exactly as it was.
- **Islands** (`IslandPlan`): a square past the seam is the square 40 along, moved by `Around`:
  `For(i, j)` for i outside -20..19 is `For(i ± 40, j).Moved(±Around)`, the same island (its seed, kind,
  shape, village, hill path) with its `centre`, village, dock and path moved, and its ground read from the
  original (`Shape` delegates, so the heights are exactly the original's). `MovedBy`, `Original`. `Near` finds
  the islands on the other side of the seam where they are seen from this side (the wreck island too). The
  islands of squares -20..19 are as before.
- **The pressure systems** (`WeatherCells.Now`): their slots now lie on a grid square to the map,
  `GridEast` 120 km (two slots a row around the world, `SlotsAround`) by `GridNorth` 100 km, that drifts the
  steering way at 20 m/s as before; a slot past the seam is its column's (`World.Column`). Each low sits
  anywhere in its slot (`Pace.TrackSpread` both ways), each high between rows as before. Before, the grid lay
  along and across the steering way (100 by 120 km), which can never repeat every 240 km east to west, so
  **the lows and highs, and so the fronts, the cells, the fronts' wind and its levels, are not where they
  were** (the start's low of the first hour is: it is the one nearest the place asked). The background damp
  (`MapSize` 120 km, two to the world) already repeated. **Since `claude/W02-home-wind` the home waters keep
  the old grid:** a low or high within `HomeKeep` (100 km) east or west of the home island is the old grid's
  (along and across the steering way, `HomeAlong` 100 by `HomeAcross` 120 km, `HomeJitter` 0.12, the same
  slots and searched as before), and between `HomeKeep` and `HomeFade` (120 km, the far side of the world)
  the old grid's are faded out and the wrapping grid's in, each low's depth and each high's strength by its
  share (the old grid's copies are seen the short way round, so it still repeats every 240 km). Only the far
  weather, toward the seam, is the wrapping grid's.
- **The storms** (`Storms`): the sites' lattice is 8 km, 30 sites a row around the world; a site past the
  seam takes its column's numbers (`Storms.Column`, `SitesAround`), so its storms, sizes, times, drift and
  ids repeat; distances to the home island and to the stormy seas (and the turn round home, `Track`) go the
  short way across the seam. Every site between `West` and `East` keeps its own numbers: **the storms are
  where and when they were.**
- **Calm and fog** (`Calm`, `Fog`): their lattices are fitted to go a whole number of times round
  (`World.Fit` of `calmKm`, `fogKm`): fog's 6 km is 40 around, unchanged; **calm's 9 km is now 240/27 =
  8.89 km** (its sites move a little, by up to about 1.3 km at 120 km out; at the village the calms come at
  the same times, 6.6 km across instead of 6.7). A place is read at its wrapped copy, a site past the seam
  takes its column's plan (planned at the column's own site, so the answer never hangs on which copy asked
  first). With 27 or 40 sites a row, two neighbours across the seam may share a third of the period (the
  thirds need a multiple of 3): they then calm or fog at about the same time.
- **The breezes, the swell's lee and the storms' swell** come from the islands and the storms, so they repeat
  with them (`LandAndSeaBreeze`, `SwellBend`, `StormSwell`). The far swell (`SeaWaves.FarSwell`) does not
  depend on the place.
- **The sea's waves** (`SeaWaves.Bank`) **and the gusts** (`WindGusts`): each wave of the bank, and each of the
  gusts' five waves, is turned by a hair (`SeaWaves.AroundTheWorld`: at most 1.3e-5 rad/m in its east-west
  wavenumber, under a twentieth of a degree for the longest) so that it goes a whole number of crests round
  the world and meets itself at the seam. Near home the crests are where they were (a hundredth of a radian
  a kilometre out); tens of kilometres out they have slid.
- **The fog's edge where two banks meet** (`Fog.At`): a bank arriving within `Apart` of one already over a
  place was left out there all at once, so its signs (the wind falling light) ended at a line: the wind
  rose from 2.4 to 6 m/s in 25 m. The new weather moved the fogs' plans so the long test `NothingJumps`
  sampled one. Now that sign alone is left out by degrees: over `SignRim` (600 m) inside the first bank's
  edge, its gate from 0.2 to 0.8, and the first and last `Look` of `Apart`. Its fog and haze are left out as
  before (faded too, they made thin fogs at the edge that never thickened: `FogTests` caught it).
- **`NothingJumps`** (`WeatherTests`, long): a 200 m step along x with the wind changing 3 m/s or more is now
  looked at in four 50 m steps, each under 1.5 m/s: a steep front turning the wind is allowed, a leap is
  not. (The new lows put a deep low's warm front square across one of its lines: the wind veers smoothly
  through the front's trough, 1.5 m/s every 100 m, 3.03 m/s in the 200 m step.)
- **The kept Editor answers** (`core/Tests/editor-numbers.txt`) that the new lows (the wind's levels and way,
  the sea from it, the fogs' plans) or the calm's width feed were written again **from the core**: `count
  seasout`, `count seas`, `count village ... --home-share 1`, `home village`, `calm village`, `calm
  across60`, `fog village`, `fog across60`, `ahead seas ...`, `ahead crossing ...`, `waves 100`. The storm
  counts (`count village`, `wreck`, `crossing`, `across20/40/60`) did not change. **The Unity merge must write
  them again from the Editor** (`node tools/measure/weather/weather.mjs kept`) and check `--both` agrees.
- **What moved for seed 1:** the home island, its village, dock and hill path, the starting island, the
  starting wind and the first crossing (its wind is the starting wind's until landing) are as they were. The
  storms are at the same sites and times, the home waters as calm. The calms at the village come at the same
  times, 6.6 km across (6.7). What moved is the fronts' weather: the lows and highs, so the wind's level and
  way (at the dock in the first six minutes about wind level 2.1 from 22 degrees, before 1.1 to 1.4 from 31
  to 42; at ten minutes 3.0 from 21, before 2.2 from 39), the fronts' cloud and rain, the sea it raises, and
  the fogs' times (planned from that wind and rain). `IslandPlan.BreezeStrength` (1.6, "the world's own wind
  there in its first six minutes") and `WreckBearing` (35) no longer match the world's wind there as well as
  they did: when the starting wind gives way after landing it now gives way to a fresher wind from a little
  further north.
  **Restored by `claude/W02-home-wind`** (the batch merge was held on B134's start-aboard upright check, 19
  degrees against 11): the wind at the dock and the wreck over the first hour is the tip's to 0.002 of a wind
  level and 0.1 degree (`HomeWindTests`), so `BreezeStrength` and `WreckBearing` match again; `weather.mjs
  home` and `calm village` are the tip's line for line.
- **Proved** (`Editor/Tests/WorldWrapTests.cs`, in the core): for seeds 1, 7 and 2026, islands, their ground,
  the weather (every amount, the wind, the fronts, the lows', highs' and cells' places), the storms (ids,
  sizes, times, places, tracks, the storms raising swell), calm, fog, the swell's lee and the storms' swells
  the same at x and x + 240 km and x - 240 km, at many places and times; nothing jumps a metre across the
  seam (weather, wind, a storm over it, a calm and a fog bank lying over it); the short way across it; the
  home island over 100 km from it; the sites between the edges keep their numbers.

## The Unity part (not built)

What the Unity side must do, so a raft crosses the seam and nothing is seen or felt:

1. **Keep every position between `World.West` and `World.East`.** Once a frame (in `FixedUpdate`, on the
   owner of the raft's body: the host's or the owner's machine), when the raft's (or, ashore, a player's)
   x passes `World.East` (or falls below `World.West`), move it by `-World.Around` (`+World.Around`), and in
   the same step move by the same amount everything that goes with it: every player aboard or within reach
   (their `CharacterController`s: `enabled = false`, move, `enabled = true`), the loose things aboard and
   near (`LooseThings`), lashed things, the anchor and its rode, the camera and its smoothing (`Camera` rig,
   the aim ring), the wake's trail, the spray, the footprints and the wet sand's square (`WetSand`), the
   birds and the fish near (`Life/`), the lightning's bolts in flight, and every interpolation buffer (the
   net transform's history, the raft's last pose). Rigidbodies by `position` and `MovePosition` both, with
   their velocities kept. A margin of hysteresis (move at `East + 50 m`, back at `West - 50 m`) so a raft
   lying on the seam does not move back and forth.
2. **The same on every machine:** the owner decides the move; it is sent as one message ("moved by
   `World.Around` at tick n"), and every machine moves its copy, its interpolation and its camera by the same
   amount at that tick, so no one sees a jump. A position that comes over the net is always read as
   `World.Near(x, my view's x)` (a far player's raft beyond the seam is drawn on this side of it).
3. **The sea's origin** (`Sea.originX`, the surface mesh's place): moved by `World.Around` with the view.
   The bank's waves go a whole number of crests round, so their phases at `origin ± Around` are the same (to
   a hundredth of a radian for the shortest): no jump. **The far swell and the islands' bent swell do not:**
   their length and way wander in time, and a wave whose length changes cannot go a whole number of times
   round at every moment, so at the move their crests jump by `k * dir.x * Around` (mod 2 pi). Either accept
   one jump of the swell as the raft is moved (a lurch, out at sea, once each time round the world), or
   (better) build the far swell from a few fixed swell waves round its way, each a whole
   number of crests round (`SeaWaves.AroundTheWorld`), whose heights follow its wander (D12's way for the
   wind sea), and the bent swell the same.
4. **The islands** (`Islands`): built islands are keyed by their centre, so after the move the copies' keys
   differ: move the built islands' roots by the same amount and re-key them (`Islands.Key` of the moved
   plan), or they are dropped and built again. `IslandPlan.Near` already gives the islands over the seam
   where they are seen from this side.
5. **The sky** (`Sky`): the weather's map is drawn round the camera from `WeatherCells.Now` at the camera, so
   it is right on either side; the cloud map's own drift (`Sky.MapSize`, 120 km, two to the world) repeats.
   Clouds standing over land (`Sky.LandClouds`) come from `IslandPlan.Near`: right. The lightning, the storm
   sites and the cells are read from `Systems` in the camera's frame: right.
6. **Saves**: a save keeps positions as they are (always between the edges once the move is built); one
   made before W02 with a position past an edge (over 117 km east or 123 km west of home) is moved into the
   world on loading (`World.Wrap`, with everything near it).
7. **Checks:** a raft sailed across the seam by script (the scripted run: a section that lays the raft 200 m
   west of `East` with a fair wind east): no jump in its height, pitch or roll, the sea's surface and the
   island over the seam (if any) seen across it; two players across it together (one each side, then both
   over); the frame meter at the move.
8. **After the merge, before any of that:** the fronts' wind has moved (above), so the scripted run's kept
   numbers (`node tools/check/tour.mjs`), the core run against Unity (T20) and the Editor's weather answers must be
   kept again on the Unity machine; the first crossing itself should match (the starting wind), the legs
   after it in the world's wind will not.

## Checked in play (2026-11-23, the Mac, batch 8)

`TOUR_ARGS="-tour-wrap" node tools/check/tour.mjs <file>` (`TourRunner.Wrap`): the raft laid 200 m west of `World.East`
at the home island's z, wind level 3 blowing east by hand, sailed east by the helmsman for 240 s in a build.
- It crossed the seam 64 s in and ended 508 m east of it: no jump. Frame to frame at the seam its ride over the sea
  moved 0.001 m, roll 0.05 and pitch 0.04 degrees, its step off its own speed 0.001 m (the worst frames anywhere on
  the leg: 0.008 m, 0.26, 0.46 degrees, 0.012 m).
- The six islands within 12 km past the seam are the copies of those past the west edge (centre moved by `Around`,
  the same kind): 6 of 6. The wind at x and x - 240 km is the same (0.000 m/s apart).
- **The sea at x and x - 240 km differs by up to 0.54 m** (41 points along the seam): the far swell and the islands'
  bent swell do not repeat (item 3 above). So positions are not wrapped yet (the raft keeps going east past `East`,
  which is seamless because everything past it is the copy), and a move by `Around` would lurch the swell.
- Not built: item 1 (positions kept between the edges, the move with everything near), 2 (the move sent to every
  machine), 3 (the far swell made to repeat), and two players across the seam (a two-player test is added through
  `NetSession`, which R03 is changing).
