# The home island grown (C151, the core only)

The island sizes study's section 3 and task 9, ruled on 2026-12-10 (`docs/work/RULINGS.md`): the starting island keeps
the village corner, the dock, the reef gap, the wreck cay and the first crossing exactly as they are, and gains a ridge of
about 300 m to the west. This is its shape as plain sums (`unity/Assets/Boat/Scripts/LandPlan/GrownHome.cs`), behind a
switch. The game still makes today's island; nothing is drawn in Unity yet.

Pictures, seed 1 (the game's), from `dotnet run --project core/Islands -c Release -- home-island <folder> [seed]`. Round 2
(the curator's critique of round 1: a knob on a thin neck, a flat square summit, stepped slopes, straight streams, zones
in hard height blocks) redrew all four:

- `hillshade.png`: from above, north up, 2 m a pixel, lit from the north-west, contours every 50 m. Tinted by the island
  flora study's zones: deep sea dark blue, reef pale green-blue, lagoon blue-green (the dots are coral heads), strand
  sand, salt scrub light green, gardens orange, lowland green, stream banks blue-green along the streams (blue dots),
  dry lee gold, montane forest dark green, cloud forest olive, the open top grey-pink. The white circle is the kept
  circle (150 m round the village's middle); the dotted line runs through the village across its way to the sea, and
  nothing on its sea side changes. Red: the summit; white: the village; black: the dock head.
- `section.png`: a side cut from 260 m out on the village's sea side, over the reef, the village (left dotted line) and
  the summit (right dotted line), 500 m past it; 1 px a metre along, 2 px a metre up. Green is the grown ground with the
  zone along its top, the red line today's; the grey band on the left is the kept ground, where the two are one line;
  the dashed line is 220 m, where the cloud cap's foot lies on average; darker green is 160 m and up.
- `before-after.png`: today's island (left) and the grown (right) on the same square and scale, 500 m bar.
- `panorama.png` (new): what a player on the dock head sees looking west at the ridge, eye 2.7 m over the sea, 66 degrees
  across; the heights marched over the 2 m grid, the zones' tints lit by a morning sun, hazed with distance, the cloud cap
  lying on the top between 228 and 296 m (`core/Islands/HomePanorama.cs`). The sand in front is the village's own beach;
  the houses, palms and plants are not drawn.

## The island (seed 1)

| | Today | Grown |
|---|---|---|
| Land | 0.046 km², about 240 m across | 1.33 km², 1,751 by 1,110 m |
| Peak | 21.3 m | 316 m, 997 m from the dock head, behind the village; a saddle at 165 m, a west peak at 246 m, a spur east of the summit |
| Valleys | none | 3 (every seed): two on the weather side (739 and 654 m), one in the lee (700 m), each from the crest (280, 246, 208 m) to a delta |
| Reef | a ring at about 190 m | the same ring round the village's end, joined to a new ring 150 to 250 m off the new shore, with two shallow breaks; the gap where it is |
| Ground grid | 257² at 3 m, about 5 MB of mesh | 817² at 3 m (half 1,224 m), on today's points, about 46 MB of mesh at 72 bytes a point; 4 collider tiles (`GroundTiles`) |
| Heights over the grid | 0.14 to 0.18 s | 2.6 to 2.8 s, one thread, .NET, a 4-core cloud machine; the plan itself 0.25 to 0.3 s |

The Editor's Mono has run such sums about six times slower than .NET (T123): about 16 s the first time, then the island
cache (T124) reads it in well under a second. Round 1 took 1.4 s here; the soft valley walls and the gullies cost the rest.

Zones (km², seed 1): reef 0.14, lagoon 0.80, strand 0.10, salt scrub 0.12, gardens 0.03, lowland 0.39, stream banks 0.06,
dry lee 0.41, montane 0.12, cloud forest 0.09, top 0.02.

## How it is made

- **The kept ground.** `GrownHome.KeptWeight` is 0 within 150 m of the village's middle, on the village's sea side, and
  within 80 m of the first crossing (dock head to the wreck cay's beach) and of the sail out to the forest island (its
  first 1.5 km); there the height, the coral, the rock and the shore distance are today's plan's own numbers, bit for bit.
  The new ground is eased in over the next 60 m.
- **The east foot.** Today's island's west half lies outside the kept circle. Its shore and hills are kept as they are
  where they stand (`Grown` takes the higher of today's ground and the new), and the shore widens out of today's over
  70 m past the circle into the new outline (`Flare`), so the land runs on from the village at full width, no neck; a
  small cove is left on the south side where today's lagoon inside the circle meets the widening shore. The ridge's foot
  rises from today's hills (20 m) to about 35 m some 400 m behind the village, with gardens on its gentle ground.
- **The ridge.** Along a line from behind the village away from the sea, turned a few degrees by the seed and further, if
  need be, until the new reef keeps 80 m clear of both lanes. Its crest (`CrestHeight`) joins a spur, the summit (about
  300 m, some 850 m along), a saddle and a west peak, softly, so there are cols between them; across, the flanks fall from
  a rounded crest; spurs and gullies run down them (`Relief`: creased noise stretched down the fall line, strongest on the
  middle slopes), and a fine noise roughens it, all in smooth sums (no clamps, no steps).
- **The valleys.** Three streams, each walked from a point on the crest down the fall line of the uncut ground with a
  sway and a little inertia, kept apart; the valley walls follow that smooth axis (blended over the nearest stretches of
  it, so they have no facets), with rounded shoulders; each bed falls all the way to the sea, smoothed; below 16 m the
  floor widens into a floodplain up to 52 m across where the stream meanders, and at the mouth it leaves a lobe of sand
  in the lagoon, a small delta, its channel cut through it.
- **The reef and lagoon.** A ring 150 to 250 m off the new shore, joined smoothly to today's ring (found by bearing) where
  the two meet; near today's ring the ground is today's own reef, its gap, tunnels and rocks.
- **The zones.** Wetness (`Wetness`) counts the slope's facing to the weather, the rain shadow behind the crest (eased
  over 120 m either side, no line), height, the streams and the hollows of the valleys, and dries on steep ground. Each
  zone's edge moves with noise. The cloud forest starts lower on the wet side than in the lee, so the cap is a band
  round the crest; montane forest wants height and wetness; stream banks widen downstream; gardens take the gentle
  (under 0.15), lower (under 42 m) ground within about 400 m of the village, in plots.

## What the tests hold (`core/Tests.Landplan/GrownHomeTests.cs`, 18)

Today's home is what the islands' world makes by default; the kept circle is today's ground to the bit at every metre
(70,697 points, seeds 1, 2, 6 and 13) and on its edge; the village, the dock, the gap and the hill path inside it; the
first crossing, the sail out and the way through the gap every metre, 40 m to each side; the sea side every 7 m over
1.5 km; the drawn ground (`DrawnAt`) on today's grid points within 1 mm; the size, the peak, the ridge behind the village,
the streams, the reef ring and beaches, every zone present, the weather side wetter and the dry lee in the lee; the same
seed the same island. New in round 2: dry land all the way from the village to the summit and the land at least 260 m
across 230 m behind the village (436 m on seed 1) and 360 m across at 300 m (524 m); a saddle 30 m below the lower of the
summit and the west peak, and under 15% of the top nearly level; three streams, each 4% longer than straight (1.08 to
1.27) with a valley bending 90 degrees or more in all (209 to 418), and a sand delta off each mouth; in the 60 to 140 m
band the dry lee, lowland and stream banks each over 5%, and the gardens on gentler ground than the lowland beside them.

Limit: on seeds whose village faces north (seed 6 among the four tried) the ridge lies across the sail out to the forest
island whatever its turn, and the lane's band cuts a channel through the new land (the lowest ground from the village to
the summit there is 0.8 m). Seed 1, the game's, is clear.

## What the PC must do to swap it in

1. Turn the switch where the game makes its islands' world: `IslandWorld.Current.Options = IslandWorld.Current.Options.WithHomeGrown(true)`
   (a flag such as `-home-grown` first, then the default), before the home plan is first asked for.
2. The home plan's `centre` (-747, 189 on seed 1) and `half` (1,224 m) now come from `GrownHome`; its `village`, dock,
   `path`, `radius` (118) and `reefAt` (190) stay today's. Look over every reader of `IslandPlan.Home(...).centre`,
   `.radius`, `.reefAt` and `.half` (the palms, the beach and inland plants, the rocks, the birds' roosts, the land and
   sea breeze, the far shape, `Reach`, `IslandWorld.HandMade`'s avoid list, the wash-up places past the kept circle) and
   decide for each whether it means today's island or the grown one.
3. Raise the ground in tiles (817² points) and check its arrival on a build (`bench.mjs`): no frame over 16.6 ms.
4. Give the new ground its looks from `GrownHome.Zone` and `Wetness` (the flora's plants, the next task), the streams'
   water along `GrownHome.streams` (`at`, `bed`), and the cloud cap over the ridge from about 220 m.
5. Take the golden views that move (`home-from-sea`, `village-from-sea`, `village-hill` for certain; the others the study
   lists if they look west) to the user, with the new village (C149) on this island, once.
