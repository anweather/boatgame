# Craft: "Making Alba: How to build a performant open-world game" (Manesh Mistry, ustwo games, Unite 2022)

- **Link:** https://youtu.be/YOtDVv5-0A4
- **Channel:** Unity (1.27M followers); the speaker the lead programmer of ustwo games (Monument Valley), on Alba: A
  Wildlife Adventure, a small island open world made in Unity by a team of 2 growing to 30.
- **Numbers:** 135,027 views, 3,630 likes (2.7%), 94 comments; 32:31; 2022-11-11.
- **Why this one:** the curator named craft and asked for a new channel and question, with the PC's main thread found
  creeping up across many changes. Searches: "Unity URP performance optimization GDC talk", "frame budget profiling
  open world game GDC", "GPU driven rendering instancing draw calls talk", "Unity profiling main thread CPU
  optimization Unite", "GDC Unity game optimization postmortem", "keeping frame rate performance regression testing
  game GDC". This one is a studio's own talk on a Unity island open world that found itself off its frame rate half way
  through and won it back, with how they kept it from sliding again; 135k is very high for a Unite talk. Passed over:
  Marvel's Spider-Man: A Technical Postmortem (KDhKyIZd3O8, 191k, a console engine; a later run), Unity's "Supercharging
  the Unity Render Pipeline" (_zclpXNtK9E, 22k), Unite 2024's profiling tools (_cV1B2hqXGI, 10k), git-amend's
  instancing and batching tutorial (vm95z0PwGD4, 36k), Aurailus's indirect rendering (YS_t3FtnQXw, 41k).
- **Tags:** frame-bench, distance-levels

## What it teaches

- **A world made before play, from objects (4:36 to 11:00).** The ground is a Unity terrain, but nobody paints it:
  movable ridge, valley and leveller objects make a mesh that a camera from above renders into the height map; roads
  are waypoints joined by a slope-aware A* and drawn as lines into the same height and splat maps; foliage comes from
  volumes. A "world generation" chain of steps (the scene cleared, the terrain, the foliage, the splats, things
  snapped to the ground, colliders, a foliage position texture for sound, light maps, occlusion) runs in about a
  minute before play, any step skippable to iterate faster, and in CI. The inputs never reach the build. A warning: as
  the tool grew, people feared to touch it, the inputs so coarse and the output so detailed.
- **They didn't plan an open world (12:14 to 13:53).** No streaming, no impostor plan, no sight-line design: they found
  they were making an open world only once it stood before them, half way, not hitting frame rate even on the best
  devices, and too late to re-architect. Performance then took the highest priority.
- **The loop (14:08 to 16:18).** Work on the target device (an iPad Mini 4 at 30 fps, the worst of all worlds).
  Measure a baseline, optimise, measure again. Targeted against baseline optimisations. Outside that loop an
  automated one: a week, a month, six months later, are the gains still there? Catch spikes, not averages (standing
  in one place, looking one way, the frame rate tanks); and always work on the worst case, as a best-case shortcut can
  make the worst case worse.
- **The tools together (16:23 to 18:00, 24:16 to 25:59).** Unity's profiler, frame debugger, memory profiler and the
  Profile Analyzer, which takes 200 frames, finds the dearest markers across them, and compares 200 frames before a
  change with 200 after, marker by marker. The platform's own: a frame capture timing every shader, a time profiler
  down into the engine (repeated `.gameObject` and `.transform` calls showed as the dearest part of a component, and
  were cached), and a thread view showing where a thread waits or is pre-empted, the only place the audio thread
  showed. Each tool sees what the others don't.
- **Everything was dear (18:02 to 18:43).** The GPU on foliage, the render thread and GPU on the number of objects,
  the main thread on animators and many busy objects, and memory. "Prioritise and conquer," one at a time.
- **Foliage (19:10 to 22:44).** Their impostor trees, the cheap way, were the dearest shader on the device: alpha
  cut-out breaks hidden-surface removal on mobile tiled GPUs, so every overlapping billboard is shaded. Not seen on
  desktop. The art was redone as geometry-only trees with transferred normals for softness, good LODs made for them,
  and the new trees sat better in the style.
- **One distance-and-angle service (22:44 to 24:15).** Hundreds of animals, people and props each running animators,
  audio and scripts far from the player. One self-contained distance and angle check, asked by ID, turns their
  animators, audio and behaviour off; moved to Burst and jobs it went from several ms to under 1. Spatial partitioning
  then only moved the work around: the gains were taken.
- **Don't draw the world twice (26:02 to 27:18).** The photo camera rendered the world a second time; on low devices
  the outside is a cube map taken over several frames and blurred, wrong only when you look away and things move.
- **Small wins (27:21 to 28:40).** Unused Cinemachine cameras cost CPU; `Physics.autoSyncTransforms` off; shaders
  warmed in advance to stop first-draw hitches; import settings (ASTC, mesh compression, key reduction) set by asset
  preprocessors so nobody has to remember.
- **Plain counting tools (28:42 to 29:30).** Windows that count game objects by scene, group renderers by material and
  shader, walk a prefab's variants; object validation tests in the test runner before every build.
- **The automated run (29:31 to 30:17).** Anchors across the island: teleport there, turn the camera a full circle
  in third person and in first, record the frame rate statistics; run by CI daily or weekly. In lockdown it was how
  they knew they weren't regressing without the devices to hand.
- **Lessons (31:00 to 31:50).** Ambition informed by reality (directed, not given up); optimisation driven by
  profiling.

## Against ours

Ours: `tools/CLAUDE.md` ("Frame rate", "Guards", the scripted run), `unity/Assets/Boat/Scripts/Measure/FrameMeter.cs`
and `BenchViews.cs`, `tools/lib/benchlines.mjs`, `tools/measure/bench-lines.txt`, `unity/Assets/Boat/Scripts/World/Cost.cs`,
`docs/work/baseline-2026-12.md`, the T81 issue (#615).

- **Ahead, the automated loop.** Theirs ran daily or weekly; ours is a 31-view bench in a build, three rounds
  judged as a median against kept lines that only the curator moves, failing a view 7% under (T55), run by the nightly
  against the lines and not the night before so a slow slide still fails (T59), with arrivals, casts, sails past
  islands and the city's own walk beside it. Each long frame is named by the player loop's phases and our dearest
  part (T75, T83), and every Update of ours is timed by name (`Cost.Of`).
- **Ahead, spikes and the worst case.** Their point is our habit: `p99_ms`, `worst_ms` and the share of frames over
  16.6 ms a view, hitches listed with their parts, garbage a frame and the collector's runs (T84), the stall
  measurer (T85). And #1128 already asks which island in the world is the heaviest.
- **Ahead, the world made before play.** Their non-destructive chain is offline only; ours is the island maker in
  the core, the same plan from the seed every time, made on workers as the boat comes, its steps named and timed.
- **Level, their distance-and-angle service.** Ours fades and drops by distance per kind (`TreeLevels`,
  `SmallLevels`, `VillageLevels`, birds given bodies only within their reach), each kind its own, not one shared
  service in jobs; not worth an experiment until a profile says a far thing's update is dear.
- **Level, small wins.** `Physics.autoSyncTransforms` is already off (`ProjectSettings/DynamicsManager.asset`);
  warming shaders is T81's mend, already a ready task.
- **Behind, what a line holds.** Our kept lines hold frames a second and nothing else. On the PC the graphics card
  sets the pace (about 3.4 ms a frame against the main thread's 2.3 ms median in the December baseline), so the main
  thread can grow by a millisecond, part by part, and no line moves until it overtakes the card; that is the creep the
  PC found today. The bench writes `main_ms` and each named part's cost in `<out>.costs.txt`, but nothing keeps them or
  sets two runs side by side the way the Profile Analyzer compares before and after: #1170.
- **Behind, one bearing a place.** Each bench view looks one way, chosen when it was added; theirs turned the eye a
  full circle at every stop, as the worst frame hid in one direction: #1171.
- **Not for us, mobile's tiled GPUs.** Alpha cut-out breaking hidden-surface removal is a mobile GPU's trap; we target
  PCs first (the Mac's Apple GPU is tiled too, so a Mac bench of the forest views would be where it shows). The photo
  camera's second render has no twin in our game.

## Experiments

- #1170: a kept main-thread line for each bench view and a side-by-side of our named parts between two runs; does it
  catch the creep the frame-rate lines missed? (unity, S)
- #1171: a full turn of the eye at each bench place; is any bearing much dearer than the one the view holds?
  (unity, S)
