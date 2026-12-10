# The home island grown (C151, the core only)

The island sizes study's section 3 and task 9, ruled on 2026-12-10 (`docs/work/RULINGS.md`): the starting island keeps
the village corner, the dock, the reef gap, the wreck cay and the first crossing exactly as they are, and gains a ridge of
about 300 m to the west. This is its shape as plain sums (`unity/Assets/Boat/Scripts/LandPlan/GrownHome.cs`), behind a
switch. The game still makes today's island; nothing is drawn in Unity yet.

Pictures, seed 1 (the game's), from `dotnet run --project core/Islands -c Release -- home-island <folder> [seed]`. Round 3
answers the user's two faults with round 2: today's island still read as a knob on a thin neck (it was kept whole inside
a 150 m circle), and the ridge from the dock was a single smooth cone. Round 4 (2026-12-10) answers the next fault: from
the dock the ridge's second top was a flat-topped slab with ribbed sides, a cut-off cylinder (the crest swung 330 m
aside to it over 230 m of ridge and stood on the south shore, its flanks the ridge's cross-section sheared, its gullies
parallel lines across the ridge). It is now a summit of its own: a round dome with a broken, rounded top (`WestTopAt`,
`WestShoulderAt`), spurs and gullies running down every side, set further from the shore (`WestAside` 260 m), lower than
the summit, the saddle between them kept. All the pictures are redrawn:

- `hillshade.png`: from above, north up, 2 m a pixel, lit from the north-west, contours every 50 m, tinted by the island
  flora study's zones (deep sea dark blue, reef pale green-blue, lagoon blue-green with coral heads, strand sand, salt
  scrub light green, gardens orange, lowland green, stream banks blue-green, dry lee gold, montane forest dark green, cloud
  forest olive, the open top grey-pink). The white outlines are the **kept pieces**: the village's ground and beach, the
  lanes to the gap and out through it, the line out from the dock, the first crossing, the sail out to the forest
  island, and the circle south of the village, the start at sea at the world's middle. Red: the summit; orange: the west
  peak; white dot on the ridge: the falls; white dot by the shore: the village; black: the dock head; yellow: the
  village's hill path found again on the grown ground (C170), magenta its top, the shrine.
- `hill-path.png`: the hill path close up (C170), 300 m square at half a metre a pixel round the village and the
  foothill, contours every 5 m: the path in yellow, today's in red under it (seen where the two part), the shrine in
  magenta with the storm shrine's bowl (blue) and the calm stone (white) beside it, the village white, the kept pieces
  outlined; 50 m bar.
- `section.png`: a side cut from 260 m out on the village's sea side, over the village (left dotted line) and the summit
  (right dotted line) to 500 m past it; 1 px a metre along, 2 px a metre up. Green is the grown ground with the zone along
  its top, the red line today's; the grey band is where the cut crosses kept ground; the dashed line is 220 m, the cloud
  cap's foot; darker green is 160 m and up. Today's hills (about 20 m) are the first rise behind the village.
- `before-after.png`: today's island (left) and the grown (right) on one square and scale, the kept pieces outlined on
  both, 500 m bar.
- `panorama-dock.png`, `panorama-wreck-cay.png`, `panorama-reef-gap.png`: the island at eye height (2.7 m) from the dock
  head, from the wreck cay's camp where a new game starts, and from 150 m out past the reef's gap, leaving; each 66
  degrees across, looking at the summit; the heights marched over the 2 m grid (and the cay's own), the zones' tints lit
  by a morning sun and hazed with distance, the streams drawn blue-green and the falls white, the cloud cap on the higher
  top only (`core/Islands/HomePanorama.cs`). Houses, palms and plants are not drawn.

## The island (seed 1)

| | Today | Grown |
|---|---|---|
| Land | 0.046 km², about 240 m across | 1.35 km², 1,716 by 1,110 m, one island, the village on its east point |
| Shoulder | | at least 268 m across from 120 m behind the village to 600 m, today's hills its foothills |
| Peak | 21.3 m | 314 m, 1,000 m from the dock head; a saddle (226 m on the crest's line) and a west peak of 271 m to the other side, a rounded summit of its own |
| Skyline from the dock | | the summit 17.5 degrees up; the west peak 23.5 degrees to its left, 12 degrees up, the saddle between 0.8 degrees under it; three buttress spurs toward the dock standing over 15 m above their gullies |
| Falls | | 63 m, 826 m from the dock head, the whole drop in sight from it, out of a hanging valley on the summit's dock face |
| Valleys | none | 3: the falls' valley to the south coast (879 m), one from the saddle to the north coast (713 m), one from the west peak to the west coast (848 m), each from 225 to 255 m to a small delta |
| Reef | a ring at about 190 m | today's by the gap, 120 m either side of it, joined to a new ring 150 to 250 m off the new shore |
| Ground grid | 257² at 3 m, about 5 MB of mesh | 805² at 3 m (half 1,206 m), on today's points, about 44 MB; 4 collider tiles |
| Heights over the grid | 0.14 s | 2.7 to 3.1 s, one thread, .NET, a 4-core cloud machine; the plan itself 0.25 s |

Zones (km², seed 1): reef 0.13, lagoon 0.77, strand 0.11, salt scrub 0.13, gardens 0.04, lowland 0.52, stream banks 0.08,
dry lee 0.33, montane 0.07, cloud forest 0.06, top 0.01.

## How it is made

- **The kept ground** (`kept`, `KeptPiece`, `KeptWeight`). The curator's reading of the ruling: it keeps the village
  corner, the dock, the reef gap, the wreck cay and the first crossing, not the whole of today's island. So today's
  ground is kept bit for bit only on these pieces, eased into the new ground over the next 60 m: the village's ground
  (55 m round its middle: the round, its worn ground and the new village plan's footprint, C149, u -38 to 31 and v -31 to
  42 m from the fire); the landing beach (45 m either way along the shore from the dock's foot, 20 m deep each side); the
  dock and the water 30 m round it out to 60 m past its head; the line out from the dock head, 1.5 km, 40 m each side
  (the scripted run's rows, the golden views at sea, the two-player runs); the lanes from the dock head to the gap and
  400 m out through it, 40 m each side; the reef 120 m along the ring either side of the gap, 25 m each side of its crest
  (as far as a boat in the gap lane sees it break as the gap's own sides; past that the new reef carries the same line
  of surf on); the first crossing, the dock head to the wreck cay, 80 m each side, and the cay, 120 m round; the sail out
  to the forest island from the dock head and from the crossing's start, 1.5 km; the start at sea at the world's middle,
  60 m round (the Editor's raft and the bench's views there); and the bench's arrival lane.
- **No new land in the kept water.** The new shore and the new reef keep 85 m and more out of every kept water piece
  (`WaterClear`), so the lanes stay open water, the reef's line bends round them, and the start stays deep sea.
- **One island.** Today's island is no longer kept whole: the new ground takes the higher of today's and the new, so
  today's hills stand where they are as the low foothills of the ridge, and its west and south shores, its lagoon there
  and the west half of its reef ring are new ground. The shore runs from the village's point out at 38 degrees either
  side (`PointAshore`) into the broad outline (narrow on the side of the world's middle, `EastNarrow`, so the start stays
  open sea; broad on the other, `EastBroad`), one beach line and one reef.
- **The ridge** (`CrestHeight`, `CrestAside`, `Relief`, `Buttress`). The crest runs from the foothills out to the summit
  140 m to one side of the line from the dock and on toward the west peak 260 m to the other side, with a saddle between,
  so from the dock both tops stand on the skyline. Near the summit the flanks are sharper (`PeakSharp`). Three buttress
  spurs fan from the summit toward the dock with gullies between; spurs and gullies run down every flank. The west peak
  (round 4) is not the ridge's cross-section but a dome of its own about 520 m round (`Dome`, `WestRound`, its reach
  uneven by direction, `WestUneven`), its top rounded (`WestTop`) and broken by a shoulder 70 m off it a little lower
  (`WestShoulderAt`), five spurs running down it (`WestSpurs`) with winding gullies between them (`WestFine`), joined to the
  ridge where they meet, so the saddle stays (`CrestRaw` is the ridge's crest and the dome's along the spine).
- **The hanging valley and its falls.** The first stream rises 140 m from the summit on its dock face, between two
  buttresses, runs 70 m in a shallow hanging valley 32 m wide, and leaves it over a step of about 60 m into a deeper valley
  that runs on toward the dock for 260 m before it turns for the coast, so the falls stands in a notch seen straight on
  from the village (`falls`, `fallsLip`, `FallsAt`).
- **The streams.** Each walked down the fall line with a sway and kept apart; the walls follow a smooth axis; the bed
  falls at least 0.2% a step and keeps above 0.4 of the ground's height, so no valley floods inland; below 16 m the
  floor widens into a floodplain where the stream meanders, and it leaves a small delta of sand at its mouth, never in the
  kept water.
- **The zones** (`Zone`, `Wetness`), as in round 2: wetness by the slope's facing, the rain shadow, height, the streams
  and hollows, drier on steep ground; the cloud cap lower on the wet side; gardens on gentle ground near the village.

## What the tests hold (`core/Tests.Landplan/GrownHomeTests.cs`, 19)

Today's home is what the islands' world makes by default. The kept pieces are today's ground to the bit at every metre
(every 2 m on the long lanes; about 380,000 points on each of seeds 1, 2, 6 and 13) and on their edges; the village, the
dock's foot and head, the gap, the canoe yard, the new village plan's footprint, the landing beach, the reef's crest
100 m either side of the gap and the cay's camp and raft site are kept; every lane the game's own runs sail (worked out
from the runs' own formulas, not from the pieces), 35 m each side, and the start at sea are today's, the start deep
water; no new land in today's water by any kept water piece and its blend, and the new reef outside it. One island (seeds
1, 2 and 13): dry land from the village to the summit, a shoulder over 250 m across from 120 to 600 m behind the village,
one piece of land over 20,000 m², the village at its seaward end, today's hills standing and under 70 m. From the dock:
the higher top is the summit, a second top with a saddle at least 0.7 degrees below it (0.5 on other seeds), three
buttress spurs (one on other seeds); a falls of over 45 m from a hanging valley six times gentler, 90% of its drop in
sight from the dock (60% on other seeds). Round 2's checks hold: the size, the peak, the ridge behind the village, the
saddle and no plateau, the streams in valleys to deltas, the reef and beaches, every zone, the dry lee, the same seed the
same island.

## Limits

- Seed 6 (its village faces north): the sail out to the forest island crosses where the ridge would rise, whatever its
  turn, and the lane is kept open water, so a channel 300 m wide cuts the island in two. Seeds 1, 2 and 13 are one
  island; seed 1, the game's, is clear.
- On seed 13 the lee stream wanders (1.9 times longer than straight) before it finds the sea.
- The falls is the drawing's white line; from the wreck cay and the reef's gap it is hidden behind the summit's spurs.

## What the PC must do to swap it in

In `swap.md` beside this file: the switch, what `centre` means, the list of what of today's island is no longer kept and
so moves (the hill path, the shrines, rocks, plants, the far reef's breaks and tunnels, roosts, shoals, wash-up places,
the views that stood on today's far side), raising the ground, its looks, and the views to take to the user.
