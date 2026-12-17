# Craft: "Continuous World Generation in No Man's Sky" (Innes McKendrick, Hello Games, GDC 2017)

- **Link:** https://youtu.be/sCRzxEEcO2Y
- **Channel:** GDC Festival of Gaming (555k followers); the speaker a programmer at Hello Games who worked on the
  game's generation, placing and engine from its start.
- **Numbers:** 81,176 views, 2,139 likes (2.6%); 55:40; 2017-08-09.
- **Why this one:** the first note on the craft theme. Three searches ("GDC procedural generation talk", "GPU
  profiling game optimization GDC", "game performance optimization talk frame budget"); the last gave only players'
  settings guides. This talk is both halves of the theme at once: a whole world made from numbers while the game runs,
  on a small team's budget, and how they keep its cost in check. A GDC talk at 81k is high. Passed over: Kate
  Compton's "Practical Procedural Generation for Everyone" (WumyfLEa6bU, 446k, more on design than making), Sean
  Murray's "Building Worlds in No Man's Sky Using Math(s)" (C9RyEiEzMiU, 113k, the noise itself, nearer the land
  theme), Noita's tech (prXuyMCgbTc, 291k) and Unite 2024's Unity 6 profiling tools (_cV1B2hqXGI, 10k); left for later
  runs.
- **Tags:** frame-bench, making-as-you-sail, distance-levels

## What it teaches

- **Where to make a thing (27:15 to 28:15).** Offline is cheapest, then at load, then while playing; they make
  textures and models' vertex data at load, and the ground only as the player moves, in the background like texture
  streaming.
- **A region's steps, off the main thread (28:16 to 29:20).** Each 32 m region goes: generate, mesh, bend onto the
  sphere, physics mesh, navigation mesh, then plants, creatures and buildings. All in jobs, touching the world only at
  a few sync points (fill a vertex buffer, add to physics, place things). The physics and navigation meshes cost more
  than making the ground (45:46).
- **Order by what the player sees (29:18 to 31:20).** A coarse level fills in first, then finer over it; what is in
  front of the camera before what is round it.
- **A chain of generators with the data between them kept (31:19 to 33:20).** System, then planet, then terrain, each
  taking the last one's output; the data between steps can be written out, so a bug can be stepped into at any level,
  a planet replayed, and old planets loaded again to check for slowdowns.
- **Data-local generation (34:25 to 35:25).** One voxel knows nothing of its neighbours, so erosion is modelled as
  the look of an end state, not run as a process.
- **The ground (35:26 to 45:30).** A cheap 2D elevation and height map first, then 3D noise faded with height (no
  floating blobs), worms added or cut for caves; dual contouring keeps corners marching cubes loses; triplanar
  textures across the whole planet at two scales.
- **Placing things (46:28 to 49:30).** Noise thresholds with a second noise thinning them; the artists' rule that a
  tree with a bush, small plants and pebbles at its foot reads better, recursively down in scale; a jittered grid for
  things that must be found from anywhere (the nearest building from any point, from space); things placed on a coarse
  level slide onto the finer ground when it arrives, rather than popping.
- **Fades (49:30 to 51:30).** Creatures' paths are planned before they are spawned, so leaving and coming back finds
  them where they were. Things fade in by a dither when their region is ready (by time); he would rather fade by
  distance, which shows less, but that needs the ground made far enough ahead.
- **Judge it in bulk, every build (51:31 to 53:32).** Artists see many planets at once, not one. A smoke test runs
  every build and captures pictures and performance on the same planets, because some planets are full of foliage and
  push the game and some cost nothing: keep track of the heavy ones.

## Against ours

Ours: `unity/docs/islands-and-land.md`, `unity/Assets/Boat/Scripts/Land/Islands.cs` and `Land/Raising/`,
`tools/CLAUDE.md` (the bench, the scripted run, the core's island tools), `unity/CLAUDE.md`.

- **Level, making off the main thread in steps.** An island is made on a worker (`Islands.Begun`, `Task.Run`) as
  ordered steps (`MakeOrder`), raised one step a frame on the main thread (`RaiseOrder`, `Islands.RaiseSteps`), its
  collider baked on a worker; the finer cliff chunks are raised within 2 ms a frame, the valley isle's chemistry within
  3 ms. Each step's cost is named (`<Step>.Raise`, `.Later`, `.Collide`), so a long frame names its cause. Theirs in
  spirit.
- **Ahead, fades by distance.** What he wants and lacks we have: trees, palms, bushes, rocks and the near and far
  ground hand over at set distances by a dither cross-fade over half a second (`TreeLevels`, `SmallLevels`,
  `FadeSeconds`), nothing changing level in one frame, and the pops counted (`measure/land/tree-standins.mjs`).
- **Ahead, replaying from the seed.** Their kept XML between generators is what our plain-C# plan gives by rule (T12):
  any island is the same plan from the same seed, drawn without Unity by `dotnet run --project core/Islands` (`sheet`,
  `biome <id>` ten of a kind, `lineup`), tested in `dotnet test`, and the scripted run's hash says a change left the
  islands the same to the bit.
- **Level, judging in bulk.** Their artists' many planets at once are our island sheets and biome lineups, and the
  golden views each release.
- **Behind, the heavy places in a world of variety.** Our bench holds a kept line for each of a fixed set of views on
  seed 1 (home, the forest island, the valley isle, the castles, the nearest great city) and fails a drop of 7%; it is
  their smoke test on the same planets. Their warning is the other half: in a made world some places are far heavier,
  and we have no measure that finds which island in the world is heaviest to make, raise or draw (the home alone
  takes 17 s to make on the PC). If the worst is much heavier than what the bench watches, a slowdown there goes
  unseen. Experiment #1128.
- **Level, probably moot, the order of making.** We begin every island within 3.2 km at once on the thread pool and
  raise whichever is ready, with no preference for the one ahead of the bow; the far shapes go nearest first. Islands
  lie kilometres apart, so few start together; not filed, but #1128's numbers would show it if it mattered.
- **Not for us, the planet machinery.** Spheres projected to cubes, a voxel octree of six levels, dual contouring,
  caves cut by worms: our world is a flat wrapped sea of height-map islands (`Scripts/World/`), and our islands are
  small enough to plan whole from the seed, so we can run real flows (rivers, cliffs' talus) where they must fake an
  end state.

## Experiments

- #1128: which island in the world is the heaviest to make, raise and draw, and is it much heavier than the few the
  frame-rate bench watches?
