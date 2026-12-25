# The fjord island (C168): the fjord test ground kept inside an island

D56's step 8, the core's half. The fjord test ground (800 m, no seed) is carried into an island's shape as a **site
ground**: exact inside its **kept ground**, blended into the island's own over 120 m outside it. Code:
`unity/Assets/Boat/Scripts/IslandMaker/SiteGround.cs` (the general piece, for the next biome's island), `FjordIsland.cs`
and `FjordValley.cs` (a side valley with its cirque); tests `core/Tests.Islandmaker/SiteGroundTests.cs`,
`FjordIslandTests.cs`. Not in the game: nothing the game makes by default has changed.

Made by `dotnet run --project core/Islands -c Release -- fjord-island <folder> [seed]` (seed 1 here). Round 3 is below
round 2; the numbers and the honest list are round 3's.

| Picture | What it shows |
|---|---|
| `hillshade.png` | the island from above, 2 m a pixel, north up; the kept ground outlined in yellow, the blend's outer edge dashed, the boat's lane red. Beside it, at the same scale and in its own frame (not turned), the test ground over the kept ground and its blend, its own 800 m square dashed white, its ground past the square darker |
| `seam.png` | the kept ground and its blend at 1 m a pixel, lit as bare rock so only the shape shows; the kept edge dashed |
| `section.png` | 2.9 km from the open sea up the inlet over the sill, the delta and the river to the village, back across the fjord's head and up the fan and the fall to the hanging valley; 1 m a pixel across, 0.5 m up; kept ground brown, the island's own grey, the test ground's own heights red in the blend; the line's corners blue |
| `panorama.png` | eye height (2.6 m, a deck) 350 m off the inlet's mouth on its line, looking up the inlet, 62 degrees wide |
| `panorama-far.png` | eye height 3 km off the inlet's mouth on its line, looking at the island's middle, 52 degrees wide: the whole skyline |
| `panorama-second.png` | eye height (2.6 m) 350 m off the second inlet's mouth on its line, looking up it to 420 m in, 62 degrees wide (round 3) |
| `slant.png` | the island from 1.5 km up and 3.6 km off its middle on the inlet's line, looking down at its middle, 50 degrees wide |
| `slant-north-west.png` | the same from the north-west (in the world's frame), over the wide strandflat and the outer reef (round 3) |

Since round 3 every picture draws the breakers (water under 1.2 m deep on the outer reef, or off an open shore toward
the weather) white, the hillshade's water nearly flat (its bed's slopes no longer shade it, which drew round 2's
"blurred rectangles"), and the slant views and panoramas give a face in shadow a little sky light by how much it faces
up, so a shadowed face shows its relief.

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

## Round 3: the island's own shape again

The curator's list after round 2, worst first, and what was done for each. The kept ground is as it was: every height
in it the test ground's to 0.55 mm, the village and the town inside it, no seam; the lane, the landing at the slip, the
gate at the mouth and the island's place are kept. Round 2's tests hold, two restated for the better shape (below).

1. **The second inlet was a ruler's trough.** Its axis now winds (`SecondLine`: a sway of 55 m or so a side over a
   720 m wave and the seed's bend, resampled so it is 830 m long along its line): 72 m off the straight line from its
   mouth to its head. Its width breathes (`SecondHalf`: a 310 m swell of 14% on each side apart, 24% and 8% noise along
   each side on its own, so its walls jut in as spurs and stand back as bays; the two sides differ by 8% on average) and
   pinches to a **narrows** 360 m in (214 m across against 423 m at its widest). Its bed (`SecondBottom`) is a **sill**
   7 m deep at the shore (`secondShore`, found from the coast), a basin of 34 m behind it, a threshold of 14 m at the
   narrows and an inner basin of 38 m before the delta, so it reads as the main inlet's smaller sister. Off its mouth
   10 skerries within 350 m (`MouthRocks`), kept 60 m and more off a boat's way up it (`SecondLaneClear`). Its head is
   round as in round 2 (the delta's front 156, 154 and 142 m from its apex). Weak still: its seaward west shore is the
   low strandflat, so on that side it opens without a wall for its first 300 m; from deck height
   (`panorama-second.png`) it reads as a gap between a horn and a wall, the bend hiding the rest.
2. **The main channel ran on out to sea as a dark band.** The trough now ends at its **sill** (`MainSillAt`: 19 m at the
   coast, the basin 55 m deep 500 m in), and off the cliffs the shelf falls steeply (`Shelf`: to 21 m within 40 m of
   the shore where the strandflat is gone, 37 m by 300 m out), so the water in front of the gate is as deep as the lane
   all round and no band shows; the skerry belt comes to 120 m of the lane's line (170 in round 2), its edge ragged. From
   60 m off the coast the lane is at most 2.7 m deeper than the shelf 200 m either side (round 2: 8.5 m from 200 m off).
   The lane keeps 17.0 m.
3. **The east massif was one dome with horns on a table.** The fells are now **summits** of their own heights (425 to
   656 m, eleven placed by hand, moved and raised by the seed) over **cols** at 165 m and noise (`Plateau`,
   `ColBase`; horns and aretes only on the high ground), and the east massif is cut from the south coast to the east
   coast by a **through valley** (`through`, `Pass`): a U 220 m across, its floor rising from the sea at both ends to a
   col of 129 m. Two summits low by the gate hold the walls at the mouth. From 3 km off the main mouth the skyline has
   5 peaks standing half a degree or more over their cols (267, 369, 441, 465 and 656 m; `Skyline`, `Peaks`), where
   round 2's was a pinnacle and two masses. Weak still: seen end-on from the mouth the east massif's summits stack, so
   its peaks rise from a high shoulder; the through valley's notch is hidden by the far wall where it bends east, and
   its two deepest cols show only from the slant views. The table of round 2 is gone from above (`slant.png`).
4. **The strandflat was a band.** Tidal channels (1.1 m deep) and sounds (2.2 m) cut it (`Sounds`: the zero lines of two
   noises warped, and an inner sound along its foot in some reaches), so it is low islands joined at low water: 37 of
   40 bearings across its wide reaches cross water inside it. An **outer reef** lies about 420 m out off its wide
   reaches (`Reef`), broken into stretches, a shoal under a metre with stacks, where 55 of 71 points are awash or
   breaking (`Breaking`); it keeps off the lanes and inside the grid.
5. **Cirques read as craters.** A cirque's head wall now stands over its sides (`FjordValley.Headwall`), its floor is
   knobbed (`Knobs`), it is closed by a **lip** 3 m over its floor, stepped down 40 m at most over 70 m below it
   (`Floor`), and a stream's channel (`Stream`) leaves through a notch in the lip (the tarn's **outlet**) and runs down
   the valley's floor. Weak still: the tarn itself is still flat water in an oval, and from above (`hillshade.png`) the
   east valley's cirque still reads as a bowl: its valley runs into the kept ground's wall, so its open side is short.
   Only one cirque holds a tarn on seed 1 (two in round 2: the lower cols put one valley's cirque floor over the ground
   round it, so the maker drops it).
6. **The shore's colours followed height alone.** The shore is now by its shelter and exposure (`Shore`, `Shelter`,
   `Exposure`): sand and mud only in an inlet, the through valley's bays, a flooded valley's bay, a cove in the lee or on
   the second inlet's delta (507 points of sand or mud on the shore, every one so sheltered), shingle where half
   sheltered, bare rock toward the weather (166 of 171 points of the weather shore) and up to 3 to 8 m over the sea there
   where the waves wash it.

**Restated tests.** `SkerriesAreDenser...` holds a skerry 60 m off the second inlet's way (`SecondLaneClear`, a
boat's), not 170 m, so skerries can stand at its mouth; `TheFellsAreCutByCirques...` still asks 3 hanging valleys (two
of round 2's hanging over the main inlet now lie where the through valley runs: one of them is gone, and one hangs over
the east cliffs instead). New: `TheSecondInletHasAFjordsPlan...`, `TheMainTroughEndsAtItsSill...`,
`TheEastMassifIsCutByAThroughValley...`, `TheWideStrandflatIsCutBySounds...`, `EachCirqueOpensToItsValley...`,
`SandLiesOnlyInShelteredCoves...`.

## Its place

50.5 km from home's middle at 10 degrees (middle at 8,769, 50,033): in the cold band (40 to 57 km north), its land
inside the world's north edge. Searched every 5 degrees from -40 to 40 and every 500 m from 40 km to the edge for the
place farthest clear of the maker's islands (their land reach and the layout's 250 m apart), the plan's own islands
and the five cities' sea lanes (1 km off), over seeds 1 to 20 (`fjord-island place 20`); round 2's land reach is 1,583
m (1,466 in round 1: the coarser coast), and the place still clears every seed
(`FjordIslandTests.ItsPlaceIsClearOfEveryOtherIslandAndTheSeaLanes`). The site ground is turned -21.4 degrees so the
inlet's mouth faces home, the way a boat comes from.

## Numbers (seed 1)

- **Land** 4.04 km2, highest 662 m (547 in round 2, 453 in round 1); its coast within 1,583 m of its middle.
- **The main inlet**: the test ground's trough carried 900 m on to the coast and ended at its sill, water 256 to 315 m
  wide there (197 to 250 m in the test ground's own reach, kept as it is), the higher wall 300 to 471 m over it from
  400 m in, the lower 172 m or more from 700 m in, both walls standing at the mouth (64 and 324 m 100 m in). North of
  the kept ground the valley's floor climbs 300 m in 520 m to a head under the fells.
- **The second inlet**: 830 m along its winding line (the seed's: 740 to 860 m), west of the first, its mouth on the same
  coast, its sill, basins and narrows above, a delta at its round head, walls over 200 m from 500 m in.
- **The through valley**: about 1.5 km from the south coast to the east coast, its col 129 m.
- **Valleys**: 9 side valleys, 3 hanging, 1 tarn.
- **Skerries**: 133 at 2 m (59 within 150 m of the coast, 40 at 150 to 300, 31 at 300 to 450, 3 beyond; 72 under 200 m2),
  35 m along the grain to 17 across on average; 124 at the grid's 4 m.
- **The lane**: 2.3 km from 800 m out at sea up the inlet's middle to the river's mouth, at least 17.0 m deep (a ship's
  4.5 m everywhere), then up the river's middle, at least 1.7 m (a boat's 0.8 m), to the fjord village's slip;
  `IslandCheck.Landable` lands on the slip. The island's own landing check finds 7 beaches round its outer coast.
- **Kept exact**: 96,240 heights over the kept ground at 1.7 m, the worst 0.55 mm off the test ground. The village's
  buildings, terraces, plots, lanes and works, and the fjord town's 111 buildings (by its plan's spans on this branch,
  C152's plan not merged), all inside it, the nearest 39 m in.
- **No seam**: the mean bend across the kept edge over 8 m is 1.13 m against 1.14 m 12 m inside and 0.97 m 12 m outside;
  across the blend's outer edge 1.18 against 1.36 and 1.00.
- **Making**: its grid 893 x 893 at 4 m in 1.1 s on 4 threads (2.5 s on one; round 2's 0.57 and 1.1 s): the summits,
  the through valley, the sounds and the reef cost, and most of all the summits' slope worked at every point inland for
  their ribs (four more `Plateau` sums). Under 2 s on 4 threads; on one thread over. The test ground's own 1 m grid beside
  it (4.8 MB, made once a process, 1.6 s). Its ground mesh at the raising's 72 bytes a point would be 55 MB.

## How it reads (honest)

Judged against photographs I know of fjord coasts: Lofoten's outer coast (Moskenesøy, Flakstadøy: walls straight from
the sea, horns over cirques, villages on strandflat beaches), the skerry belts of Helgeland and Vega (low, bare, lined
rocks in their hundreds) and Nærøyfjord's or Geirangerfjord's walls with hanging valleys and falls.

- **From above and at a slant** (`hillshade.png`, `slant.png`, `slant-north-west.png`) it reads as a mountain island of
  separate summits split by two inlets and a through valley; the north and west strandflat is low islands among sounds,
  with an outer line of breakers; sand shows only in coves and on the delta.
- **Still weak:**
  - From the sea end-on (`panorama-far.png`) the east massif's summits stack behind one another, so they rise from a
    high shoulder rather than standing apart over deep cols; the through valley's notch does not show from there. Five
    peaks, but the east is still one mass with peaks on it from that one bearing.
  - The summits are cones placed by hand; their faces in shadow are smooth in the pictures (the panorama into the second
    inlet shows a horn whose shadowed face is one tone), and a few steep summit flanks and cirque walls draw the kept
    walls' ledges as stacked rims (`slant-north-west.png`, the east horns).
  - The second inlet's west shore near its mouth is low strandflat, not a wall; its spurs and bays are gentle (the
    sides differ by 8% on average).
  - Cirques: the head wall, lip, outlet and stream are there, but tarns are flat ovals and the east cirque still reads
    as a bowl from straight above. Only one tarn on seed 1.
  - The outer reef is a band at about one distance from the coast, broken by noise; a real one follows the shelf's
    edge.
  - The tidal channels and sounds are the zero lines of noise: they meander like rivers in places rather than running
    along the grain.
  - The pictures are the core's: a hillshade, ray-marched column panoramas and slants, no water reflections or real sky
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
