# Better Mountain Generators That Aren't Perlin Noise or Erosion

- **Link:** https://youtu.be/gsJHzBTPG0Y
- **Channel:** Josh's Channel (90k followers)
- **Numbers:** 748,700 views, 49,200 likes (6.6% of views, very high), 1,400 comments, 18 min, 2024-04-01.
- **Why picked:** the theme is land, and this was the best-received video of three searches on terrain, islands and
  biomes, with a transcript, and from a channel no note has read. It goes straight at our question: how to make
  land from numbers that doesn't look like noise, without a full erosion simulation. Also seen: Acerola's "Sculpting
  Terrain With Math" (that channel is read twice already), GDC's Far Cry 5 and No Man's Sky world talks (kept for
  a later land run: placement and biomes rather than shape).
- **Tags:** ridges-and-valleys, cliffs

## What it teaches

- **Why plain fractal noise looks wrong (0:17 to 3:00).** Layered noise (fractal Perlin) gives every slope the same
  mix of bumps, so it reads as a sum. Erosion looks real but is slow, has many touchy numbers, and needs the whole
  map at once, which an endless world made a chunk at a time can't have.
- **The gradient trick (3:00 to 9:20, from Inigo Quilez's noise-derivatives article).** Work out each noise layer's
  slope (its gradient, by a finite difference or exactly from the noise's formula) and keep a running sum. Each finer
  layer is added weakened by `1 / (1 + k * |sum of slopes|^2)`: on steep ground the small bumps fade, on gentle ground
  they stay. It isn't erosion, but it mimics one of its effects (fast water smooths steep faces), keeps the noise's
  speed and lets it still be made a chunk at a time. One number, `k`, sets how pointy the result gets.
- **Ridges by diffusion-limited aggregation (DLA) (9:30 to 15:00).** Start with one pixel; let random walkers wander
  until they touch the cluster and stick. The cluster grows into a branching tree that looks like a mountain's ridge
  lines seen from above. On its own it is very slow, so: run it on a small image, upscale, run again, and so on.
  Keep each pixel's parent; at each upscale redraw the links as lines, each split in two with its midpoint jiggled, so
  no straight lines show.
- **Heights from the tree (15:00 to 16:30).** Give each pixel a weight one more than the largest downstream of it (the
  tips 1, the trunk highest), pass it through the same smooth falloff so the fine late branches don't pile height on
  the summit, then blur.
- **The blur as a chain (12:00 to 13:00, 16:30 to 17:30).** A crisp image and a blurry image are both upscaled each
  step, a small round blur after each; each step's new detail is added to both, so the coarse structure ends up very
  blurred and the fine detail only a little: another fractal, and cheap. The walk can be confined to a region (an
  island's outline, a cell of a Voronoi map) so it can be made a region at a time. CPU only.

## Against ours

Ours: the island maker's natural ground (`unity/Assets/Boat/Scripts/IslandMaker/IslandShape.cs`, `Raised`, `Fbm`), the
grown home (`Scripts/LandPlan/GrownHome.cs`), the forest island's cliffs (`Scripts/LandPlan/ForestCliffs.cs`,
`docs/design/studies/cliffs.md`), and the test grounds (`Scripts/IslandMaker/City/Grounds/MountainGround.cs`).

- **Ahead:** the whole-map problem doesn't bind us. An island is bounded (a few km) and made whole on a worker, so
  we can afford real process models where they matter, and do: the forest island's sea cliffs are cut by the sea,
  falling rock, rain and frost with stream-power erosion (C184), and the mountain test ground is shaped as a glacier
  and a stream left it. Each made island also has a landform chosen by its biome (dome, ridge, caldera, mesa, spires,
  shelf, rolling), an intent the video's terrain lacks.
- **Level:** layered noise. `IslandShape.Fbm` is three octaves of seeded value noise, the plain fractal the video
  starts from; the coast's wobble and the rolling hills use it the same way.
- **Behind (slope-blind detail):** `Raised` adds `peak * 0.1 * Fbm(q / 40) * u` everywhere, the same bumps on a steep
  flank as on a flat top, so the made islands read as a smooth shape with noise on it. The gradient trick would make
  steep faces clean and gentle ground broken, at almost no cost. Experiment #1116.
- **Behind (no branching ridges):** a Ridge island is `peak * u^0.8 * exp(-3 * across^2)` about one straight line and a
  Dome a smooth cone; no made island has spurs, side valleys or a drainage tree. Real high islands (Tahiti, Kauai,
  Moorea) are exactly a radial tree of knife-edge ridges with valleys between, the shape DLA grows. The grown home
  has buttresses and gullies, but placed by hand-tuned noise, not grown. Experiment #1117.
- **Not for us:** the chunk-at-a-time constraint and the worry about running DLA on the GPU; we make islands on the
  CPU, whole. The walkers' randomness is fine under D2: it is fixed by the island's seed, made once, never rolled in
  play.

## Experiments

- #1116: slope-faded noise detail on the made islands' hills (S).
- #1117: a DLA ridge network grown from the summit for dome and ridge islands (M).
