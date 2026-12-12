# Swapping the grown home island in (C151, for the PC)

The grown island is plain sums behind a switch (`IslandOptions.homeGrown`); the game still makes today's island and no
golden view has moved. Round 3 keeps today's ground only on the **kept pieces** (`GrownHome.kept`), not on today's whole
island, so more of today's island moves than in rounds 1 and 2. This is the list, in order.

## 1. Turn the switch

- Where the game makes its islands' world: `IslandWorld.Current.Options = IslandWorld.Current.Options.WithHomeGrown(true)`,
  before the home plan is first asked for. A flag first (`-home-grown`), the default once the golden views below are taken.

## 2. Decide what `centre` means

- `MakeGrownHome` sets the plan's `centre` to the grown island's middle (-726, 192 on seed 1, not `World.HomeCentre`) and
  `half` to 1,206 m, so its grid covers the island. Its `village`, `villageWay`, `dockFrom`, `dockLength`, `DockHead`,
  `path`, `radius` (118) and `reefAt` (190) stay today's.
- Every reader of `home.centre` moves with it. Either keep `centre` at `World.HomeCentre` and carry the grid's middle in a
  field of its own, or go through the readers one by one: `Land/Castaway.cs` (`AtHome`, the starting breeze let go about
  200 m round today's centre, would become about 900 m round the grown one; `OpenSeaAt`), `Chart/Chart.cs`,
  `Chart/ChartSpan.cs`, `Sky/Storms.cs`, `Sky/Fog.cs`, `Sky/WeatherCells.cs`, `Sky/WeatherAhead.cs`, `LandPlan/HomeLane.cs`,
  `Measure/TourRunner.cs` (`-tour-wrap`'s start y), `Measure/BenchViews.cs` (the arrival lane, `reef-under`),
  `Measure/IslandSurvey.cs`, `Life/Colony.cs` (roosts, cached by centre), `Life/Shoal.cs`, `LandPlan/LandLook.cs` (the
  sand, grass and wrack pattern is noise in `xz - centre`), `Land/WashUp.cs` (`Strewn.Edge` rays from the centre), the
  flax's nearest high island, and the tools `aground.mjs`, `lash-ground.mjs`, `sail.mjs`, `tree-standins.mjs`, `dock.mjs`,
  `washup.mjs`.

- **Done for "this island" (C154):** the readers that mean the island itself read `IslandPlan.Extent` (the swell's lee,
  the land and sea breeze, the whirlpools' edge, the birds' colony, the far reach and the far shapes' list, the chart's
  width, top and yardstick, the plant zones, the flora's section, the sea cliffs' rays, the bench's `reef-under` through
  `IslandPlan.UnderTheReef`). **Done (C174):** `Sky.cs` hands the breeze's shader the extent's ellipse (middle, shore
  radius, turn and stretch, 9d32f074), and the breeze blows along the ellipse's outward way
  (`LandAndSeaBreeze.Offshore`), not straight out from the island's middle 760 m west of the village: at the start
  place it blows within 11 deg of off the nearest land (27 deg before), on seeds 1 and 6 (`GrownHomeBreezeTests`);
  today's home, a disc, the same.

## 3. What of today's island is no longer kept, and so moves

Placed by today's island's shape outside the kept pieces; each must be found again on the grown ground or let go.

- **Today's three hills** (seed 1 tops at (-3, 357) 17.3 m, (13, 312) 18.3 m, (17, 249) 12.9 m): they still stand, now
  the ridge's foothills (the grown ground takes the higher of today's and the new, so each top is today's height or up
  to 0.8 m more), but the ground between and behind them is new.
- **Done, the hill path (C170):** the grown plan's `path` is found again on the grown ground (`HillPath.FoundAgain`) from
  today's foot to today's top, today's to the bit on and by the kept ground, nowhere steeper than today's steepest, off
  the streams and on the land, seeds 1 to 20 (`core/Tests.Landplan/GrownHillPathTests.cs`); on seed 1 194 points, the
  first 79 today's. The village shrine, the storm shrine's bowl and the calm stone (`HillPath.StormShrine`, `CalmStone`,
  `ShrineAside`, which `Land/Village.cs` now reads) stand where they stand today in the plane, 0.75 m higher on seed 1
  with the lifted foothill, clear of the rocks and palms. The rocks beside the path, the path's clearings in the rocks,
  palms, beach, shore, garden and inland plants and the grass, `PathStep`'s worn strip and `Footing` read `plan.path`,
  so they follow it with nothing more to do; the inland plants keep today's hilltop open (`GrownHome.OnTodaysHilltop`),
  the plant zones' hilltop and the hunter bird's roost stay the ridge's (C154). Pictures: `hillshade.png` (the path in
  yellow, the shrine in magenta) and `hill-path.png` (close up, today's path in red). **What a Unity builder must still
  do:** retake the golden view `village-hill` (from the shrine; it now looks up at the ridge) with the other views that
  move (section 6); check `playthrough.mjs`' `village-path` and `up-the-hill` walks on the grown island (they walk the
  path's points, so they should follow it; their kept numbers move with the 0.75 m); `Land/Village.cs`' one-line change
  (`ShrineAside` from `HillPath`) compiles only in the Editor. A longer trail on to the ridge is a later task.
- **The headland boulders** on today's west and south points (`IslandRocks.OnTheHeadlands`): those points are inland now.
- **Every island rock, palm grove, beach plant and inland plant** on today's west and south shores (now inland) and on
  the new land. Those inside the kept pieces stay (C155): every grid and ray that lays them is counted from the plan's
  anchor (`IslandPlan.Anchor`, `AnchorHalf`: today's middle and half), so the palms, the groves' floor, rocks, beach,
  shore, garden and inland plants, the reef's patches and the wash-up and strewn places on the kept ground are today's
  (`core/Tests.Integration.Islands/GrownDressingTests.cs`), and each cap grows with the land (`GrownHome.LandShare`,
  about 31 on seeds 1 and 13: some 4,800 palms). What the PC must still do for it: the drawn sand, grass and wrack
  pattern (`Land.shader`, and `Footprints`, `Sandcastles`, `Play/SailorSand` reading `LandLook` round the island's root)
  is noise in `xz - centre`; on the grown island it must be read in the anchor's frame (`xz - Anchor`), as the plants
  and the strewn places now read it, or the plants stand on sand the ground draws as grass.
- **The 14 rocks just under the surface** off today's shore, except any in the kept water; **the two shallow reef
  breaks** (on the far reef, `gapBearing + 60..300`); **the one to three reef tunnels** (west and south reef) and their
  roofs (`Life/Reef.cs` grows from `Shape`, so it follows); **the lagoon's coral heads** outside the kept water; **the
  west half of today's reef ring** past 120 m either side of the gap: it now lies under the shoulder or in the new
  lagoon (a new ring 150 to 250 m off the new shore replaces it).
- **The bird roosts** (`Life/Colony.cs`; the hunter takes today's hilltop) and **the fish shoals** (`Life/Shoal.cs`).
- **The wash-up places** on today's west and south shores (`Land/WashUp.cs`, `Strewn.Edge`); the fallback round the
  dock head (the village beach) is kept.
- **Views and tools that stood on or looked at today's far side:** the golden view `village-hill` (from the shrine at the
  path's top); the golden view `wreck-island` (its eye, 1,500 m from the cay through the village, (-365, -286) on seed 1,
  now in the new lagoon, 3.7 m deep, with the island between it and the cay); the bench's `reef-under` (on today's
  south-west reef at (-89, 223), now 8.4 m above the sea); the bench's `island-ashore` at (0, 6, 300) (still on land, 16.3 m
  against today's 15.6 m); the reef spot in `aground.mjs` and `lash-ground.mjs` (north-west of today's centre, now land);
  `playthrough.mjs`' `village-path` and `up-the-hill` walks (the hill path).

Kept, with today's ground under them to the centimetre (`GrownHomeTests`): the village and every piece of it laid from
the village, its way and the dock (the huts, the clearing, the shelter and loom, the fire, the game post, the gong, the
dock and its torches, the bell, the mast and flax rack, the canoe yard, the rolled sail), the new village plan's
footprint (C149: u -38 to 31, v -31 to 42 m from the fire), the landing beach, the dock's water, the gap and the reef's
crest 100 m either side of it, the first crossing, the wreck cay and every place and lane of the scripted run, the
bench's views at the world's middle and the two-player runs.

## 4. Raise the ground

- 805² points at 3 m on seed 1 (about 44 MB of mesh at 72 bytes a point), four collider tiles (`GroundTiles`); the heights
  over the grid take 2.7 s on one .NET thread here, so about 16 s in the Editor's Mono the first time, then the island
  cache (T124). Check its arrival on a build (`tools/measure/bench.mjs`): no frame over 16.6 ms.

## 5. Its looks

- The flora's plants by `GrownHome.Zone` and `Wetness` (the next task); the streams' water along `GrownHome.streams`
  (`at`, `bed`); the falls at `GrownHome.FallsAt` (a drop of about 63 m on seed 1, `falls`, `fallsLip`), its white water
  and spray; the cloud cap over the summit from about 220 m.

## 6. Take the views that move to the user, once

- `home-from-sea`, `village-from-sea`, `village-hill`, `wreck-island` for certain, and every view looking west from the
  sea or the dock (`horizon-*`, `dawn`, `low-sun`, `dock-noon`, `dock-night`, `palm-*`, `beach-sand`), with the new
  village (C149) on this island.
