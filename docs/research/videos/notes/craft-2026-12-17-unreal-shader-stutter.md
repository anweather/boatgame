# Craft: "Game Engines & Shader Stuttering: Unreal Engine's Solution" (Inside Unreal, Epic Games, 2025)

- **Link:** https://youtu.be/i35yf-wh3Bs
- **Channel:** Unreal Engine (1.28M followers), Epic's own weekly stream. Ari Arnbjörnsson (Epic's developer relations)
  gives the talk; Epic's rendering engineers answer the questions after it: the lead of Fortnite on PC, who built much
  of the pipeline-state precaching, the technical director of rendering, and the engineer who started the work.
- **Numbers:** 31,316 views, 732 likes (2.3%), 117 comments; 1:30:53 (the talk 13:16 to 36:30, the questions to the
  end; the first 9 minutes are the week's news); 2025-02-06.
- **Read in French:** the video has hand-made captions in seven languages but none in English, and no made ones; the
  French track was read. The timestamps are the video's.
- **Why this one:** the curator named craft and asked for a new channel and question. The three craft notes before were
  on making a world while it runs (No Man's Sky), the frame rate (Alba) and memory (Valheim); this one is the fourth
  leg, the hitch when a thing is first drawn, and the game has a live case: since T115 the PC draws under Direct3D 11,
  nothing warms a shader, and #1277 found the graphics driver's shader cache holding 10 GB of the game's 12 and growing
  240 MB in one 22-minute session. This is the engine makers' own account, with the people who shipped the fix in
  Fortnite. Searches: "shader compilation stutter PSO cache talk", "game loading times optimization GDC talk", "Unity
  shader warmup variant stripping", "fast loading open world streaming talk", "Unity 6 GraphicsStateCollection PSO
  warmup" (nothing), "shader compilation stutter explained", "frame pacing stutter game development talk". Passed over:
  Croteam's "Myths and Misconceptions of Frame Pacing" (_zpS1p0_L_o, 2.6k, 4.8%; a studio's talk on frame pacing, a
  good later read for the measuring question), Digital Foundry's "Here's How Epic Will Deal With UE5 #StutterStruggle"
  (Zs3ny7cuyMk, 69k, 3.3%, 7 minutes, a summary of this one) and "Do Old PC Games Stutter Way Less" (pxsfT4c-F-Q, 50k),
  the Gamedev Guru's "Shader Variant Stripping" (Ml6Ko06-9yM, 8k), "Unreal Engine 4: PSO Caching" (0tzrsEm6V9Q, 8.5k).
- **Tags:** shader-stutter

## What it teaches

- **A shader is a program compiled on the player's machine (13:16 to 14:47).** GPUs share no instruction set; each
  maker's changes from one generation to the next and even with the driver's version, so shaders cannot be compiled
  ahead for all of them. The game ships an intermediate form and the driver compiles it, on the player's machine.
- **The old interfaces hitched too, only less (14:47 to 16:00).** Under Direct3D 11 and OpenGL the driver sees a
  draw's state only when it is sent and compiles then, so a new state gave a small hitch, the first time only. "Direct
  3D 11 never stuttered" is nostalgia: its shaders were smaller. A single compile today can take over 100 ms, some
  200 ms, against a 16 ms frame (83:15 to 84:18).
- **The pipeline state object (16:57 to 18:41).** Direct3D 12, Vulkan and Metal bundle the shaders with the draw's
  state (blending, the targets' formats, the vertex layout) into one object the driver compiles ahead, if the game says
  early enough; if not, the game must block and compile at the draw, once a unique state. The driver keeps them in a
  cache on disk, which a driver update, a game update, or another game's shaders filling it, throws away; the drawing
  then "runs perfectly when shown to someone else".
- **The list recorded from play (19:31 to 22:27).** Compile every state the game uses at the start: no hitch in play,
  but a wait at every start after an update, fine for a linear game, hard in an open world, impossible with players'
  content. All variants are far too many (hours, the disk full), so studios record the states seen in played sessions,
  by hand or by a camera on a path, at every quality level, and compile that list. It is a heavy chore redone with every
  engine or content change (61:23 to 62:08; Fortnite recorded a fresh list every season), it compiles far more than a
  player sees in a session, and any state it missed still hitches: today's main cause of stutter.
- **Compile when the thing is loaded (22:38 to 27:01).** Unreal's answer since 5.3: when an object is loaded, compile
  the states it could need (a superset, about five times what is used, since a point light or the sun changes its shadow
  pass), hand them to the driver and drop them, so the driver finds them in its cache at the draw. No long start, nothing
  compiled for things never loaded. Its costs: the first load of a thing is slower, which can spoil fast streaming;
  materials swapped at run time are not known ahead; it takes CPU cores from everything else (so only a few are given
  to it); a change of quality compiles again; the global shaders (full-screen, compute) still need one start screen.
  The list and the loading-time compile work best together.
- **Decide what a miss does (35:45 to 36:05, 69:26 to 70:34).** By default a miss stalls the frame; the engine can
  instead hide the thing or draw it in a default material until it is ready (ugly, but no hitch), and the team would
  order the compiling by the thing's size on screen.
- **Fewer shaders first (42:32 to 45:00).** Each static switch makes a new set of variants to compile; many need not
  be static, since on today's GPUs a plain branch costs nothing unless it raises the shader's registers. Near-same
  materials made by two people double the count. The opposite end, one "uber shader" for everything, sinks under its
  worst branch's registers (57:31 to 58:59). Fortnite's whole map is about 20,000 pipeline states (69:26).
- **The driver's cache has a size (56:36 to 57:21).** A game whose states are too many fills it and starts evicting
  its own while still precaching. Keeping them in memory instead costs gigabytes (72:02).
- **Measure it as a player meets it (51:11 to 52:33, 87:34).** Put pipeline-state profiling in the performance
  routine and the playtests; the profiler names the hitch, the shader missed and the component it was for. Start with
  the cache cleared to see what a fresh install sees. Show "compiling shaders" with its progress on a start screen,
  30 s to a minute at most, so the player sees the game is working (50:04 to 50:54).
- **Not for anyone yet (29:59 to 32:07).** Handing compiled caches between players is a security hole (they are
  executable code) and too many to gather; Vulkan's graphics pipeline library, compiling the stages apart, is the
  hope.

## Against ours

Ours: `unity/ProjectSettings/GraphicsSettings.asset` (`m_PreloadedShaders: []`), `unity/Assets/Settings/UniversalRenderPipelineGlobalSettings.asset`,
`unity/Assets/Boat/Scripts/Play/CLAUDE.md` (the graphics API, T115; Direct3D 12's pipeline library, T95 and T99),
`unity/Assets/Boat/Scripts/IslandMaker/CLAUDE.md` (the island cache, T124; steps of detail, I14),
`unity/Assets/Boat/Scripts/Materials/Shaders/Kit.shader`, T81 (#615) and T99 (#684), #1277's README on `develop`
(`docs/research/experiments/1277-build-memory/README.md`).

- **Behind, nothing is warmed.** No `ShaderVariantCollection`, no `GraphicsStateCollection`, no preloaded shaders:
  every variant is compiled by the driver at its first draw, under Direct3D 11 on the PC (the default since T115, with
  12 the fallback) and Metal on the Mac. T81 suspects exactly this for its 35 to 51 ms stalls with none of our code in
  them, and both T81 and T99 hold warming as a ready task's second half, by "a shader variant collection made from a
  played round": the talk's recorded list. Its warning fits us: a played round won't see a storm, night, a roof on
  fire, the ice wall and every city's kinds, and it must be recorded again whenever a shader changes. #1326.
- **Ahead in shape, unused: the moment to warm.** Unreal had to add "compile when loaded" to a dynamic engine. We
  have that moment by design: an island is made on a worker within 3.2 km and raised a step a frame, its steps named
  and timed, seconds before it is drawn near, and a load at a city already waits behind a dark screen with its name
  (C82) while the island cache (T124) reads a settled island in 0.05 s against 13 s made. Warming an island's
  materials at the end of its raising would cost no start time. #1326.
- **Behind, the count.** Nobody knows how many variants a session compiles or which shader makes them. #1277 found the
  driver's cache grew 240 MB in one 22-minute session and the old file had reached 16 GB over many builds. Our two
  largest shaders are copies of URP's Lit with every keyword line kept, `Kit.shader` (the building kit's) and
  `TestGround.shader`, 103 `multi_compile`/`shader_feature` lines each over nine passes; then `Palm.shader` (42) and
  `Sail.shader` (22). URP strips unused variants at build time (`m_StripUnusedVariants`, `m_StripDebugVariants` on),
  which shrinks the build but not what the driver compiles in play. #1325.
- **Level, naming a long frame; behind on naming the shader.** `FrameMeter` names a long frame by the player loop's
  phases and our dearest part (T75, T83) and found the stalls where none of our code ran; it cannot say a shader was
  compiled in it. #1325's log gives T81 that line.
- **Level, the stale cache.** The talk's "a driver or game update throws the cache away" we met from the other side:
  Direct3D 12's pipeline library grew until its save crashed the quit, and T95 and T99 set a stale one aside. Since
  T115 the PC draws under 11 and that library is idle; the cache that matters now is the driver's own, which no tool
  clears (#1277's runs cleared it by hand). Both experiments run on a cold driver cache for that reason: it is what a
  player meets after every update.
- **Not for us, the uber shader and the cloud caches.** We have 47 shaders of our own, each written for one thing; one
  shader for all would only trade compiles for registers. Handing caches between players is unsafe, as the talk says.
- **Not for us now, quality levels.** The talk's "record again at every quality setting" would bite if the menu's
  quality choices switch shader keywords (not checked here); #1325's count, run at two settings, would show it.

## Experiments

- #1325: how many shader variants one session makes the driver compile, which of our shaders make most of them, and
  would dropping the keyword switches we never change in our copies of Lit cut them? (unity, S)
- #1326: would warming an island's shaders as it is raised, a few a frame before it is first drawn, take the first-draw
  stalls out of arriving on a cold driver cache, where a recorded list cannot cover a world made from numbers? (unity, M)
