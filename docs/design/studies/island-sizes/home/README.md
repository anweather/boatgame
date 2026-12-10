# The home island grown (C151, the core only)

The island sizes study's section 3 and task 9, ruled on 2026-12-10 (`docs/work/RULINGS.md`): the starting island keeps
the village corner, the dock, the reef gap, the wreck cay and the first crossing exactly as they are, and gains a ridge of
about 300 m to the west. This is its shape as plain sums (`unity/Assets/Boat/Scripts/LandPlan/GrownHome.cs`), behind a
switch. The game still makes today's island; nothing is drawn in Unity yet.

Pictures, seed 1 (the game's), from `dotnet run --project core/Islands -c Release -- home-island <folder> [seed]`:

- `hillshade.png`: from above, north up, 2 m a pixel, lit from the north-west, contours every 50 m. Tinted by the island
  flora study's zones: deep sea dark blue, reef pale green-blue, lagoon blue-green (the dots are coral heads), strand
  sand, salt scrub light green, gardens orange, lowland green, stream banks blue-green along the streams (blue dots),
  dry lee gold, montane forest dark green, cloud forest (over 220 m) olive, the open top grey-pink. The white circle is
  the kept circle (150 m round the village's middle); the dotted line runs through the village across its way to the sea,
  and nothing on its sea side changes. Red: the summit; white: the village; black: the dock head.
- `section.png`: a side cut from 260 m out on the village's sea side, over the reef, the village (left dotted line) and
  the summit (right dotted line), 500 m past it; 1 px a metre along, 2 px a metre up. Green is the grown ground, the red
  line today's; the grey band on the left is the kept ground, where the two are one line; the dashed line is the cloud
  cap's foot (220 m); darker green is montane forest (160 m and up).
- `before-after.png`: today's island (left) and the grown (right) on the same square and scale, 500 m bar.

## The island (seed 1)

| | Today | Grown |
|---|---|---|
| Land | 0.046 km², about 240 m across | 1.24 km², 1,670 by 1,114 m |
| Peak | 21.3 m | 310 m, 1,054 m from the dock head, behind the village |
| Valleys | none | 2 (seed 1; 2 or 3 by the seed): one on the weather side (512 m), one in the lee (432 m), each stream's bed falling from about 210 m to the sea |
| Reef | a ring at about 190 m | the same ring round the village's end, joined to a new ring 150 to 250 m off the new shore, with two shallow breaks; the gap where it is |
| Ground grid | 257² at 3 m, about 5 MB of mesh | 825² at 3 m (half 1,236 m), on today's points, about 47 MB of mesh at 72 bytes a point; 4 collider tiles (`GroundTiles`) |
| Heights over the grid | 0.14 to 0.18 s | 1.2 to 1.6 s, one thread, .NET, a 4-core cloud machine; the plan itself 0.2 to 0.3 s |

The Editor's Mono has run such sums about six times slower than .NET (T123): about 8 to 10 s the first time, then the
island cache (T124) reads it in well under a second.

Zones (km², seed 1): reef 0.13, lagoon 0.75, strand 0.09, salt scrub 0.13, gardens 0.07, lowland 0.43, stream banks 0.03,
dry lee 0.31, montane 0.10, cloud forest 0.08, top 0.02.

## How it is made

- **The kept ground.** `GrownHome.KeptWeight` is 0 within 150 m of the village's middle, on the village's sea side, and
  within 80 m of the first crossing (dock head to the wreck cay's beach) and of the sail out to the forest island (its
  first 1.5 km); there the height, the coral, the rock and the shore distance are today's plan's own numbers, bit for bit.
  The new ground is eased in over the next 60 m. The study proposed about 250 m; today's island ends about 170 m west of
  the village, so a circle that wide would have kept today's lagoon as a moat between the village and the ridge. 150 m
  holds every piece of the new village (C149's plan reaches about 70 m from the fire), the dock, the canoe yard, the reef's
  gap (114 m) and the old hill path.
- **The ridge.** Along a line from behind the village away from the sea, turned a few degrees by the seed and further, if
  need be, until the new reef keeps 80 m clear of both lanes: a summit of about 300 m some 830 m along, a lower knob west
  of it, flanks falling to the shore with a rounded crest, spurs and gullies from noise. The island narrows toward the
  village so it joins today's island at its west end.
- **The valleys.** Two or three streams, each walked from near the ridge down the fall line toward its own bay, kept apart;
  each bed falls all the way to the sea (never rising), cut into a valley with a 9 m floor widening to 34 m at the mouth.
- **The reef and lagoon.** A ring 150 to 250 m off the new shore, joined smoothly to today's ring (found by bearing) where
  the two meet; near today's ring the ground is today's own reef, its gap, tunnels and rocks.
- **The zones.** By height, distance from the sea, the streams and the village, and wetness: the weather side wet (the
  ground facing where the weather comes from, `WeatherSteering`), the lee dry, wetter with height, and in cloud above
  220 m. The flora study's rule that the weather side is the wet one, not the game's `GroundLayers` today.

## What the tests hold (`core/Tests.Landplan/GrownHomeTests.cs`, 14)

Today's home is what the islands' world makes by default; the kept circle is today's ground to the bit at every metre
(70,697 points, seeds 1, 2, 6 and 13) and on its edge; the village, the dock, the gap and the hill path inside it; the
first crossing, the sail out and the way through the gap every metre, 40 m to each side; the sea side every 7 m over
1.5 km; the drawn ground (`DrawnAt`) on today's grid points within 1 mm; the size, the peak, the ridge behind the village,
the streams, the reef ring and beaches, every zone present, the weather side wetter and the dry lee in the lee; the same
seed the same island.

Limit: on seeds whose village faces north (seed 6 among the four tried) the ridge lies across the sail out to the forest
island whatever its turn, and the lane's band cuts a channel through the new land. Seed 1, the game's, is clear.

## What the PC must do to swap it in

1. Turn the switch where the game makes its islands' world: `IslandWorld.Current.Options = IslandWorld.Current.Options.WithHomeGrown(true)`
   (a flag such as `-home-grown` first, then the default), before the home plan is first asked for.
2. The home plan's `centre` (-678, 201 on seed 1) and `half` (1,236 m) now come from `GrownHome`; its `village`, dock,
   `path`, `radius` (118) and `reefAt` (190) stay today's. Look over every reader of `IslandPlan.Home(...).centre`,
   `.radius`, `.reefAt` and `.half` (the palms, the beach and inland plants, the rocks, the birds' roosts, the land and
   sea breeze, the far shape, `Reach`, `IslandWorld.HandMade`'s avoid list, the wash-up places past the kept circle) and
   decide for each whether it means today's island or the grown one.
3. Raise the ground in tiles (825² points) and check its arrival on a build (`bench.mjs`): no frame over 16.6 ms.
4. Give the new ground its looks from `GrownHome.Zone` and `Wetness` (the flora's plants, the next task), and the cloud
   cap over the ridge from 220 m.
5. Take the golden views that move (`home-from-sea`, `village-from-sea`, `village-hill` for certain; the others the study
   lists if they look west) to the user, with the new village (C149) on this island, once.
