# The fjord island (C168): the fjord test ground kept inside an island

D56's step 8, the core's half. The fjord test ground (800 m, no seed) is carried into an island's shape as a **site
ground**: exact inside its **kept ground**, blended into the island's own over 120 m outside it. Code:
`unity/Assets/Boat/Scripts/IslandMaker/SiteGround.cs` (the general piece, for the next biome's island), `FjordIsland.cs`
and `FjordValley.cs` (a side valley with its cirque); tests `core/Tests.Islandmaker/SiteGroundTests.cs`,
`FjordIslandTests.cs`. Not in the game: nothing the game makes by default has changed.

Made by `dotnet run --project core/Islands -c Release -- fjord-island <folder> [seed]` (seed 1 here).

| Picture | What it shows |
|---|---|
| `hillshade.png` | the island from above, 2 m a pixel, north up; the kept ground outlined in yellow, the blend's outer edge dashed, the boat's lane red. Beside it, at the same scale and in its own frame (not turned), the test ground over the kept ground and its blend, its own 800 m square dashed white, its ground past the square darker |
| `seam.png` | the kept ground and its blend at 1 m a pixel, lit as bare rock so only the shape shows; the kept edge dashed |
| `section.png` | 2.9 km from the open sea up the inlet over the sill, the delta and the river to the village, back across the fjord's head and up the fan and the fall to the hanging valley; 1 m a pixel across, 0.5 m up; kept ground brown, the island's own grey, the test ground's own heights red in the blend; the line's corners blue |
| `panorama.png` | eye height (2.6 m, a deck) 350 m off the inlet's mouth on its line, looking up the inlet, 62 degrees wide |
| `panorama-far.png` | eye height 3 km off the inlet's mouth on its line, looking at the island's middle, 52 degrees wide: the whole skyline |
| `slant.png` | the island from 1.5 km up and 3.6 km off its middle on the inlet's line, looking down at its middle, 50 degrees wide |

## Round 2: the island's own shape (outside the kept ground)

Round 1's honest list said the island read as a ring round a model: an even green strandflat (a doughnut from above),
smooth grey domes for fells with a dark basin east, a second inlet ending in a flat rectangle, both inlets running on as
dark bands across the shelf, skerries as blobs of one kind, and the walls at the mouth falling to low land 600 m in.
Round 2 mends each, outside the kept ground, which is as it was (every round 1 test of it holds).

- **The coast and the strandflat.** The coast is the squared ellipse with a coarser wobble by bearing and its finer
  shape from plain noise over the ground (`Ragged`, 80 m), with coves bitten into it (`Cove`, kept off the second
  inlet and the main mouth); the strandflat's width (`StrandWidth`, 0 to 330 m) comes from a broad pattern by bearing
  and one over the ground, narrowed on the weather's side (seed 1's weather comes from 113 degrees, `WorldSites.WeatherFrom`)
  and to nothing either side of the main mouth. Where it is absent the fells rise from the sea over 260 m (a cliff); where
  it is wide, over 560 m. On land it is knobbed with the same grain-lined rock as the skerries, so it reads as heath,
  rock and bog, not lawn (`CoverOf`: grass only in its hollows). Of 54 bearings off the inlets 30 cross low rock 60 m
  wide or more and 12 meet a cliff over 40 m within 80 m of the shore; the cliffs face the weather (0.65 toward it on
  average, the wide reaches -0.06). Round 1: every bearing had 60 m of low rock or more.
- **The fells.** A plateau of 385 m swelling 70 m over 650 m, with horns (ridged, up to 150 m over it), aretes (55 m)
  and knobs scoured along the rock's grain (the grain runs at 30 degrees), and spurs and gullies down the coastal flanks;
  on steep ground the kept walls' own ribs, roughness, slabs and ledges (`Grained`, `FjordGround.Ledged`), turned to the
  way the slope falls. Nine side valleys (`FjordValley`): U-shaped, flat floored, each from a cirque (its floor stepped
  down at the cirque's lip) to a mouth that hangs over an inlet (three: 196 to 270 m over the water, a gully from each
  lip), opens on the strandflat (two) or floods into a bay (three, -17 to -22 m at the mouth). Two cirques hold a tarn
  (about one in three by the seed; the east valley always). The test ground's hanging valley runs on east of the kept
  ground as a valley of its own, its floor 213 m at the blend rising to a cirque at 312 m with a tarn, which fills the
  dark east basin of round 1. The mean bend over 8 m on ground over 120 m is 6.46 m on the island's own and 6.40 m on the
  kept ground: the kept walls no longer stand out by their detail.
- **The second inlet** now bends (12 degrees over seed 1's 830 m), and its head is round: its walls are a U round its
  apex, a delta in it whose front curves round the apex (114 m from it straight down the inlet, 140 and 148 m at 45
  degrees either side), 2 m high at its apex, and a hanging valley over the head (its lip 196 m) whose stream falls down
  a gully to the delta's apex and runs across it to the water.
- **The channels.** Each inlet's trough fades into the sea within 140 m of the coast (`SillReach`, 350 in round 1), so a
  sill closes each mouth; the main lane keeps a ship's channel 17.5 m deep and 120 m wide through the shallow skerry belt
  for 300 m (`SeaSide`), where the shelf itself reaches that depth. From 200 m off the coast the main lane is at most
  8.5 m deeper than the shelf 220 m to the deeper side, the second 6 m (round 1: some 45 m, -55 against -10).
- **Skerries** are rocks where the grain's relief (`Relief`: whalebacks 75 by 30 m and 32 by 14 along the grain, gathered
  on lines 520 m long) rises over a level that climbs from the coast out to 650 m (`SkerryLeast` to `SkerryMost`), so
  they thin out offshore; nothing within 170 m of a lane in (`LaneRoom`), none past the grid's edge. 93 skerries: 45
  within 150 m of the coast, 35 at 150 to 300 m, 12 at 300 to 450, 1 beyond; 44 under 200 m2, 29 of 200 to 1,000 m2,
  16 of 1,000 to 5,000, 4 over 5,000; on average 41 m along the grain to 19 m across.
- **The gate.** The strandflat is absent either side of the main mouth, the coast held out there (`GateNear`, `GateOut`)
  and the fells rise from the sea at its flanks, so the walls stand at the mouth: 77 and 324 m within 700 m either side
  100 m in (round 1: 1 and 2), 228 and 312 m 200 m in (3 and 9), 395 and 330 m 300 m in (60 and 111). From 350 m off
  (`panorama.png`) the walls close in from the frame's edges; from 3 km (`panorama-far.png`) the skyline is two massifs
  with the gate between.

## Its place

50.5 km from home's middle at 10 degrees (middle at 8,769, 50,033): in the cold band (40 to 57 km north), its land
inside the world's north edge. Searched every 5 degrees from -40 to 40 and every 500 m from 40 km to the edge for the
place farthest clear of the maker's islands (their land reach and the layout's 250 m apart), the plan's own islands
and the five cities' sea lanes (1 km off), over seeds 1 to 20 (`fjord-island place 20`); round 2's land reach is 1,583
m (1,466 in round 1: the coarser coast), and the place still clears every seed
(`FjordIslandTests.ItsPlaceIsClearOfEveryOtherIslandAndTheSeaLanes`). The site ground is turned -21.4 degrees so the
inlet's mouth faces home, the way a boat comes from.

## Numbers (seed 1)

- **Land** 4.06 km2, highest 547 m (453 in round 1: the fells' horns now stand over the kept walls); its coast within
  1,583 m of its middle.
- **The main inlet**: the test ground's trough carried 900 m on to the coast, water 256 to 315 m wide there (197 to 250
  m in the test ground's own reach, kept as it is), the higher wall 312 to 529 m over it from 200 m in, the lower 228 m or more. North of the kept
  ground the valley's floor climbs 300 m in 520 m to a head under the fells.
- **The second inlet**: 830 m (the seed's: 740 to 860 m), west of the first, its mouth on the same coast, bending, a
  delta at its round head, walls over 200 m from 500 m in.
- **The lane**: 2.3 km from 800 m out at sea up the inlet's middle to the river's mouth, at least 17.0 m deep (a ship's
  4.5 m everywhere), then up the river's middle, at least 1.7 m (a boat's 0.8 m), to the fjord village's slip;
  `IslandCheck.Landable` lands on the slip. The island's own landing check finds 7 beaches round its outer coast (11 in
  round 1: the cliffs took some).
- **Kept exact**: 96,240 heights over the kept ground at 1.7 m, the worst 0.55 mm off the test ground. The village's
  buildings, terraces, plots, lanes and works, and the fjord town's 111 buildings (by its plan's spans on this branch,
  C152's plan not merged), all inside it, the nearest 39 m in.
- **No seam**: the mean bend across the kept edge over 8 m is 1.10 m against 1.14 m 12 m inside and 0.97 m 12 m outside;
  across the blend's outer edge 1.26 against 1.61 and 1.11 (round 1: 1.50, 1.69, 1.46).
- **Making**: its grid 893 x 893 at 4 m in 0.57 s on 4 threads (1.1 s on one), 3.0 MB of heights; round 1's 860 x 860
  took 1.63 s on 4 threads on this same machine (0.98 s on round 1's): the trough's own sums are now worked only within
  650 m of its line, which pays for the valleys and skerries. The test ground's own 1 m grid beside it (4.8 MB, made once
  a process, 1.6 s). Its ground mesh at the raising's 72 bytes a point would be 55 MB: the valley isle's size, 4
  collider tiles.

## How it reads (honest)

Judged against photographs I know of fjord coasts: Lofoten's outer coast (Moskenesøy, Flakstadøy: walls straight from
the sea, horns over cirques, villages on strandflat beaches), the skerry belts of Helgeland and Vega (low, bare, lined
rocks in their hundreds) and Nærøyfjord's or Geirangerfjord's walls with hanging valleys and falls.

- **From above** (`hillshade.png`, `slant.png`) it no longer reads as a ring round a model: a mountain block split by
  two inlets, cliffs toward the weather on the east, a broken strandflat of rock and heath on the west and north,
  skerries lined along the grain, cirques and hanging valleys. The slant view is the most convincing picture.
- **Still weak:**
  - The east massif's top is too even: a plateau at about 400 to 450 m with horns stuck on it. Real fjell between
    cirques is cut by deep cols, and Lofoten's skyline is all saw-teeth; here only nine valleys cut it and the kept
    ground's 460 by 610 m keeps them off the middle, so the block between the inlets and the east cirques reads as a
    table with towers in `panorama-far.png`.
  - The coastal flanks are a steep apron of one slope all round the cliffs: spurs and gullies (`Flanks`, 55 m) break
    it only a little, and on the gentler rise west of the main inlet they show as faint flutes radiating from the
    island's middle (the rise is measured from the coast toward it).
  - Cirques are drawn as round bowls on a line; where a valley is short (the shortest is 270 m) its cirque is most of
    it and reads as a crater, not an armchair.
  - The strandflat is still a band where it is wide (north and west): wider in some reaches and gone in others, but
    with no sounds or islands cutting it off from the fells, which a real strandflat has.
  - The skerries stop at the grid's edge (fading over the last 80 m of it) and thin out offshore by a level only;
    there is no outer reef line or shoal where the shelf breaks.
  - The tarns are flat discs at one level, the streams lines of water cover only (no channel but the gullies and the
    delta's), and the colours are the test ground's covers read off the heights, so snow lies only where its rule says.
  - The pictures are the core's: a hillshade, a ray-marched column panorama and slant, no water reflections or sky
    light; how it looks in play is the Unity half's to judge.

## What a Unity builder must do to raise it in the world

1. Give `IslandWorld` the fjord island beside the valley isle: an `IslandPlan` at `FjordIsland.Centre` whose `made` is an
   `IMadeGround` over `FjordIsland.Height` (its tiles on `IslandPlan.GridPoints`' grid as `MadeGround` works them), added
   to `HandMade(seed)` with its reach, the plan's own squares dropping one that crowds it (as `CrowdsValley`); an ADR
   amending D55/D26 for a sixth fixed island.
2. Its looks: `FjordIsland.Cover` (the test ground's covers, read from the island's own heights outside the kept ground,
   with its tarns and streams) mapped to `MadeLook` and the pine fells' palette; the river and the fall's stream, the
   valleys' streams and the second inlet's delta stream as river ground, the tarns as lakes.
3. The far view: its 547 m peak shows over the horizon from about 50 km; hand it the forest island's far reach (60 km)
   and a far shape (`IslandFar`), and check the hand-over from the shore (the island sizes study's task 1).
4. Raise it with the bench (`-bench-isles`) and hold the worst frame under 16.6 ms for its 893 x 893 ground.
5. Lay the fjord village (and later the town) by its plan through `site.ToIsland`, the pads' heights from the
   site ground (exact), and its look, the scatter and the fall from the test ground's drawers, turned by `site.turn`.
6. A boat's way in: the lane (`LaneInIsland`) for the landing and any testing jump, as `ValleyApproach` does.
