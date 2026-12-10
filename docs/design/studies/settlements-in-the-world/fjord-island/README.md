# The fjord island (C168): the fjord test ground kept inside an island

D56's step 8, the core's half. The fjord test ground (800 m, no seed) is carried into an island's shape as a **site
ground**: exact inside its **kept ground**, blended into the island's own over 120 m outside it. Code:
`unity/Assets/Boat/Scripts/IslandMaker/SiteGround.cs` (the general piece, for the next biome's island) and
`FjordIsland.cs`; tests `core/Tests.Islandmaker/SiteGroundTests.cs`, `FjordIslandTests.cs`. Not in the game: nothing
the game makes by default has changed.

Made by `dotnet run --project core/Islands -c Release -- fjord-island <folder> [seed]` (seed 1 here).

| Picture | What it shows |
|---|---|
| `hillshade.png` | the island from above, 2 m a pixel, north up; the kept ground outlined in yellow, the blend's outer edge dashed, the boat's lane red. Beside it, at the same scale and in its own frame (not turned), the test ground over the kept ground and its blend, its own 800 m square dashed white, its ground past the square darker |
| `seam.png` | the kept ground and its blend at 1 m a pixel, lit as bare rock so only the shape shows; the kept edge dashed |
| `section.png` | 2.9 km from the open sea up the inlet, over the delta by the river to the village, back across the fjord's head and up the fan and the fall to the hanging valley; 1 m a pixel across, 0.5 m up; kept ground brown, the island's own grey, the test ground's own heights red in the blend; the line's corners blue |
| `panorama.png` | eye height (2.6 m, a deck) 350 m off the inlet's mouth on its line, looking up the inlet, 62 degrees wide |

## Its place

50.5 km from home's middle at 10 degrees (middle at 8,769, 50,033): in the cold band (40 to 57 km north), its land
inside the world's north edge. Searched every 5 degrees from -40 to 40 and every 500 m from 40 km to the edge for the
place farthest clear of the maker's islands (their land reach and the layout's 250 m apart), the plan's own islands
and the five cities' sea lanes (1 km off), over seeds 1 to 20 (`fjord-island place 20`): at worst 907 m clear past
all that (seed 10, the plan's island at 11,073, 47,942); no island moves for it. The site ground is turned -21.4
degrees so the inlet's mouth faces home, the way a boat comes from.

## Numbers (seed 1)

- **Land** 4.0 km2, highest 453 m; a squared ellipse of 2.0 by 2.6 km, its coast wobbled by the seed.
- **The main inlet**: the test ground's trough carried 900 m on to the coast, water 256 to 315 m wide there (197 to 250
  m in the test ground's own reach, which is kept as it is), the walls 280 to 405 m over it from 600 m in, falling to
  the strandflat in the last 300 m at the mouth; a sill offshore where it crosses the shelf. North of the kept ground
  the valley's floor climbs 300 m in 520 m to a head under the fells.
- **The second inlet**: 830 m (the seed's: 740 to 860 m), west of the first, its mouth on the same coast, a delta at
  its head, walls over 200 m from 500 m in.
- **Strandflat and skerries**: 110 to 280 m of low rock round the outer coast (every bearing off the inlets crosses
  60 m or more under 6 m); 151 skerries, none within 210 m of a lane in.
- **The lane**: 2.3 km from 800 m out at sea up the inlet's middle to the river's mouth, at least 17 m deep (a ship's
  4.5 m everywhere), then up the river's middle, at least 1.7 m (a boat's 0.8 m), to the fjord village's slip;
  `IslandCheck.Landable` lands on the slip. The island's own landing check finds 11 beaches round its outer coast.
- **Kept exact**: 96,240 heights over the kept ground at 1.7 m, the worst 0.55 mm off the test ground. The village's
  buildings, terraces, plots, lanes and works, and the fjord town's 111 buildings (checked against C152's plan on a
  throwaway merge; on this branch, without C152, the test holds its plan's spans), all inside it, the nearest 36 m in.
- **No seam**: the mean bend across the kept edge over 8 m is 1.10 m against 1.14 m 12 m inside and 0.97 m 12 m outside;
  across the blend's outer edge 1.50 against 1.69 and 1.46.
- **Making**: its grid 860 x 860 at 4 m in 0.98 s on 4 threads (3.6 s on one), 2.8 MB of heights; the test ground's
  own 1 m grid beside it (4.8 MB, made once a process, 1.6 s). Its ground mesh at the raising's 72 bytes a point would
  be 51 MB: the valley isle's size, 4 collider tiles.

## How it reads (honest)

- From the sea it reads as a fjord: the panorama shows walls closing in up the inlet and the valley's head beyond.
- The strandflat is too even a ring: the same green band all round, from above a doughnut. It wants breaks where the
  fells come down to the sea as cliffs, and bays.
- The fells are the cap's cone and the test ground's shoulders softened together: smooth grey domes with noise, no
  corries or ridges of their own; the east half is a wide basin left by the hanging valley carried on, dark in the
  hillshade. Far less worked than the kept walls, so the kept ground stands out by its detail, not by a seam.
- The second inlet's head is a flat rectangle with a straight, too regular valley end; its channel and the main one run
  on as straight dark bands across the shelf before the sill fades them.
- The skerries are blobs of one kind; a real skerry field is denser near the coast and lined along the rock's grain.
- The walls near the main inlet's mouth fall to the strandflat over 300 m, so a sailor sees low land first and the
  walls only some 600 m in.

## What a Unity builder must do to raise it in the world

1. Give `IslandWorld` the fjord island beside the valley isle: an `IslandPlan` at `FjordIsland.Centre` whose `made` is an
   `IMadeGround` over `FjordIsland.Height` (its tiles on `IslandPlan.GridPoints`' grid as `MadeGround` works them), added
   to `HandMade(seed)` with its reach, the plan's own squares dropping one that crowds it (as `CrowdsValley`); an ADR
   amending D55/D26 for a sixth fixed island.
2. Its looks: `FjordIsland.Cover` (the test ground's covers, read from the island's own heights outside the kept ground)
   mapped to `MadeLook` and the pine fells' palette; the river and the fall's stream as river ground.
3. The far view: its 453 m peak shows over the horizon from about 46 km; hand it the forest island's far reach (60 km)
   and a far shape (`IslandFar`), and check the hand-over from the shore (the island sizes study's task 1).
4. Raise it with the bench (`-bench-isles`) and hold the worst frame under 16.6 ms for its 860 x 860 ground.
5. Lay the fjord village (and later the town) by its plan through `site.ToIsland`, the pads' heights from the
   site ground (exact), and its look, the scatter and the fall from the test ground's drawers, turned by `site.turn`.
6. A boat's way in: the lane (`LaneInIsland`) for the landing and any testing jump, as `ValleyApproach` does.
