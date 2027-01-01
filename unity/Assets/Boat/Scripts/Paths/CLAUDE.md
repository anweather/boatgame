# The path kit (`Boat.Paths`)

Every worn path in the game is made with it (C172; the user, 2026-12-10: "a path kit we can use on any path"). A path is
handed to it as plain data and it gives the rest; it names no island, village or path.

## As a module (R25)

- **Is:** `Boat.Paths`: the plain plan of a worn path (`WornPath`) and what is made from it, and its drawing
  (`Shaders/PathKit.hlsl`).
- **Faces:** `WornPath` handed in; `PathNear`, `PathStones`, `PathEarthLook`, `PathFar` handed out. **May reference:**
  `Boat.World` (`Seeded`). Referenced by `Boat.LandPlan` (the hill path, a made island's ways), `Boat.Land` (the
  raising steps that draw them), `Boat.MadeIslands`.
- **Shaders:** `Shaders/PathKit.hlsl`, included by the land's `Land.shader` and the look's `Grass.shader` (its noise,
  `PathNoise`, is the ground's own `GroundNoise`, written again so the kit reaches nothing above it). **Tests:** `core/Tests.Paths/PathKitTests.cs` (a test a part) and `PathKitRulesTests.cs` (the rules: grounds and widths through
  the map, stones by wear, ground and side, bedded stones and roots, the shader's verge the C#'s sums, tufts and no seam at the verge, stones on both sides;
  `dotnet test core/Tests.Paths`); the hill path's own in `core/Tests.Landplan/PathNearTests.cs`. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`; the pictures
  of the hill path (`tools/views/near/f63-grass-views.txt`), the golden views (`village-hill` holds the hill path).

## How to hand it a path

- `WornPath.Along(points, halfWide, wear, ground, seed)`: its middle line in the world's frame (x, z), its half width
  (each point keeps its own in `halfWide`, up to `PathNear.MostHalfWide`, 2 m), how worn (1 a footpath worn to bare
  earth, the hill path; lower a fainter way: less trodden line and rut), the `PathGround` it crosses (lawn, dry grass,
  sand, forest floor, rock, mould) and a seed (its stones).
- `WornPath.Trodden(middle, reach, wear, ground, seed)`: a trodden area (a doorstep, a fire's ground, a yard): a path of
  one point.
- An island hands its paths by `IslandPlan.WornPaths()` (the hill path, `HillPath.AsWorn`; a made island's footpaths
  and tracks, `IMadeGround.WornPaths`). The land's raising draws them all: `GroundLookStep` makes the near map and the
  earth's table and hands them to the ground's and the grass's shaders (`_PathNear`, `_PathNearRect`, `_PathKinds`,
  `_PathFarLook`), `PathStonesStep` lays the stones.

## Its seven parts

1. **The near map** (`PathNear`): four bytes a cell (the distance to the nearest path's middle over `Range`, 4 m; its
   wear; its half width; its ground), a third of a metre a cell (wider only when the paths spread past `MostCells`,
   1,024, on a side), read filtered, so the edge is smooth. Where two paths meet the one whose edge is nearer wins.
2. **The verge** (`PathVerge`, `PathVerge` in `PathKit.hlsl`): the hill path's rounds 6 and 7 (F63): the edge breathes
   along the path and is ragged at two scales; the grass is whole past it, a fringe of tufts reaches just over it and a
   few blades stand just inside, none out on the earth; a dark line under the grass's edge. The C# is the same sums as
   the shader's, for the tests.
3. **The earth by ground** (`PathEarthLook`, `PathEarthColour`): the trodden line paler, the sides rougher, dry cracks, a
   rut and damp in hollows, tinted by the ground; a lawn's is the hill path's as it was.
4. **The stones** (`PathStones`): small faceted stones sunk in the earth, more at a path's sides, as many as its ground
   shows (few on sand), over an area more toward its rim; one mesh in the island's frame, casting shadow.
5. **The far look** (`PathFar`, `PathEarthFar`): from `From` (45 m) to `Till` (90 m) the ragged verge gives way to a soft
   line as wide as the near earth on the mean (`Over`), so it reads as one worn line from afar and does not flicker.
6. **Trodden areas**: `WornPath.Trodden`, drawn and stoned as any path.
7. **Stones and roots laid by others** (C149): `Bedded` sets one stone as a path's are set, `Root` a root hanging
   from a cut bank's lip in the earth's colour (`FineGround.Bank`); both in the same mesh.

## The trodden ground of a place (`-trodden-ground`, off)

What is done on a place's ground, told by the ground. `Trodden/TroddenSite` is handed the works (each well, fire, door, rack as a
`TroddenMark`), the ways and the walls; `TroddenMap` makes one small map of them (r how trodden, g the tone: soot and mud to ash and
scales, b fine litter, a how hollow), `Shaders/TroddenGround.hlsl` draws it with one read (`TroddenAt`, the rain a parameter),
`TroddenBits` and `TroddenShapes` lay what is loose, in 8 m tiles drawn within 18 m. No dice: every place by a fixed hash. A new work
is a word in `TroddenWork`, a case in the map and one in the bits. Settlements' sites: `IslandMaker/City/Trodden/`. In play only the
starting village has one (`HomeVillageLaid.Tread`). `TroddenGroundTests`; the study `docs/design/studies/trodden-ground/README.md`.

## The kit of steps (`Steps/`, 699)

Where a path climbs, steps of what lies there. `StepsLaid` says where each lies and what a foot stands on (`Height`), and how far the land's mesh must keep below (`Under`); `StepsShapes` makes one mesh of them; `StepsWay.Round` leads a line
round blocks; `StepsPlace.Chosen` picks the stuff. How to use it: `docs/design/places/ledges-pass/steps-face.md`. `StepsKitTests`. Its lists are asked of `StepsSkin`, not `StepsShapes`, by the page's turner.
**On the paths there are (704, `-steps-of-what-lies`, off):** `PathFlights` cuts what climbs of a path into flights with a landing between (a landing is longer than two
hems, or one flight's earth lies over the next one's pit); `Land/Raising/PathStepsStep` lays them on an island: only the fine skin is lowered under them
(`FineGround.Sink`, `Drawn`), the heights stay; the earth is drawn by the land's shader, stone and wood by `Land/Shaders/PathSteps.shader`. `PathFlightsTests`,
`PathStepsRaisedTests`; what it costs and looks like: `docs/research/looks/steps-in-game/`.

## Gotchas

- `PathKit.hlsl`'s `PathVerge` and `PathVerge.cs` must stay the same sums: change both, and the tests.
- The near map is made on the main thread as the island is raised; a made island with many ways gets a coarser cell.
