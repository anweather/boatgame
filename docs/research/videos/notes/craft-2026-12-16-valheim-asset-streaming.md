# Craft: "Asset streaming in Valheim" (Ola Axelsson, Piktiv for Iron Gate, Unite 2025)

- **Link:** https://youtu.be/Fzu2Das_1FU
- **Channel:** Unity (1.27M followers); the speaker a senior programmer at Piktiv, the porting house that keeps
  Valheim running on its platforms for Iron Gate. Valheim is a Unity game, an open world made from a seed, all of its
  play in one scene: the nearest thing in the theme to ours.
- **Numbers:** 8,479 views, 291 likes (3.4%), 44 comments; 34:55; 2025-12-15.
- **Why this one:** the curator named craft and the question of memory, the PC's 32 GB having run out today with one
  Editor (7 GB) and one build (12 GB) open. The two craft notes read before were on making a world while it runs (No
  Man's Sky) and the frame rate (Alba); this one is the third leg, memory, and a studio's own account of a Unity world
  game whose memory grew with its content until it no longer fit. Searches: "Unity memory optimization talk", "game
  memory budget streaming GDC" (only hardware videos), "Unity memory profiler reduce memory build", "Unite memory
  management Unity". A Unite talk at 8k in its first year, with a high share of likes, from a team that shipped the fix.
  Passed over: Unity's "Understanding Unity memory" (0y3erF2tzbI, 13k, 3.7%; Unity's own engineers, general, a good
  later read), "Repairing your game's memory in Unity" (xjm6x0FUfn4, 1.6k), the Memory Profiler tutorials
  (I9wB4Cvgz5g, 74k; Uuzd39AjFWQ, 20k), "How to find memory leaks with the Memory Profiler" (AAXCX5pbK_4, 3k). The talk
  is shorter than its length: the questions after it are not in the captions.
- **Tags:** making-as-you-sail, memory

## What it teaches

- **Memory grows with content until it doesn't fit (1:57 to 3:15).** Iron Gate kept adding biomes and things; memory
  and load times grew with them, until the Ashlands update ran out of memory on the Xbox One. Asset streaming cut the
  game's memory in play by 38%.
- **Soft and hard references (4:08 to 8:44).** A soft reference must be loaded and let go by hand and loaded early
  enough (the spaceship whose bullet loads only when fired, late); a hard one is loaded with whatever holds it, so it
  is always ready and may never be used. Use hard where one thing makes another, soft where you need control.
- **One scene holds everything (8:52 to 12:06).** In plain Unity only scenes are loaded and let go; everything a scene
  reaches, directly or not, is in memory while it is open. Valheim's whole play is one scene, so every prefab that could
  ever stand in the world was loaded, though only things near the player are spawned and the far world is data only.
  Its low-poly style and small textures hid it for years.
- **What is worth streaming (12:12 to 14:36).** Something whose need is known well ahead (so it can be loaded
  unseen), not needed most of the time, and large and unique. For Valheim: locations (over 100 kinds of placed
  buildings, stones and dungeon entrances, one to three near the player at a time) and the rooms dungeons are built
  of; both are spawned by distance and the player moves slowly beside them.
- **Duplicates (17:51 to 20:40).** Two enemies share a model and textures; put each in its own bundle and their shared
  parts are copied into both, on disk and, loaded together, twice in memory. The fix: every shared part placed
  explicitly in a bundle of its own.
- **Letting go truly (20:50 to 25:20).** Unity can't let go one asset from a bundle; `UnloadUnusedAssets` walks the
  whole scene and makes a visible hitch, so the way is to unload whole bundles. Group every asset by the condition it
  must be loaded under (this material only with the greyling; this texture with either enemy), one bundle a
  condition, so each thing goes when the last thing needing it goes; the rule scales to thousands of assets. Scenes
  built as bundles too, or they and the bundles copy each other's assets (24:48 to 25:40).
- **Automate it (25:41 to 29:45).** Addressables leaves this grouping to people, which doesn't scale; they wrote their
  own layer that finds soft references and the dependency graph at build time and packs the bundles itself, so the
  studio's workflow didn't change, with no CPU cost seen.
- **Measure, and the overhead counts (29:45 to 31:20).** Memory captured on Windows in the menu and in play, before
  and after: 38% less in play, a little more in the menu (each bundle's overhead, where nothing is streamed). Cutting
  the bundles loaded at once from about 1,000 to a few dozen saved another 110 MB.
- **Get it right early (31:28 to 33:00).** Much easier at the start than in a shipped game, and it matters most where
  memory is a hard limit; a PC's virtual memory hides the cost by paging what's unused to disk.

## Against ours

Ours: `tools/CLAUDE.md` (the bench, its sail past and `-bench-weigh`), `unity/Assets/Boat/Scripts/Measure/FrameMeter.cs`,
`unity/Assets/Boat/Scripts/Land/Islands.cs` and `Land/Raising/` (each step's `Drop`), `unity/Assets/Boat/Scripts/City/Scene/CityWeighed.cs`,
`unity/Assets/Boat/Scripts/City/CLAUDE.md` (C68's numbers), issue #252 (I16).

- **Ahead, the world made when near and let go when far.** Valheim's trap was a world of hand-made prefabs all reached
  from one scene. Ours is made from numbers: an island's ground, cliffs, plants and buildings are made when the boat
  comes, and past `Reach.DropBeyond` it is dropped, each raising step destroying its own meshes and textures by hand
  (`Islands.Drop`, `RaisingStep.Drop`), never through `UnloadUnusedAssets` (only the city visit's measure calls it). Our
  one scene reaches little that is made by hand: the `Resources` folder is 23 MB (the fire's flipbooks).
- **Ahead, given back and checked.** Their before and after was by hand; ours is measured: a 16 km sail past the gorge
  island ends within a tenth of its start's managed heap since I16, and the great city carried 5 km off gives back
  95 to 99.8% of Unity's allocated memory, three rounds (C68).
- **Level, shared against own.** Their bundles a load condition is our split of what a thing owns from what it shares:
  the city's `LetGo` destroys every mesh it made but never the engine's primitives its posts and signs share.
- **Behind, the whole game's memory.** They captured the whole game's memory by kind, in the menu and in play. We weigh
  pieces: the managed heap (about 120 to 150 MB), a view's most mesh memory, the city's meshes. Nobody knows where a
  build's 12 GB go, whether the bulk is held whatever the player does (the sea's, sky's and clouds' tables and targets,
  the driver) or grows with the sail, or whether some of it is never used; and no kept line would see it grow. #1277.
- **Behind, a copy too many.** Their duplicates were assets loaded twice; ours are meshes kept readable, a copy in
  memory beside the graphics card's. The textures we make already let theirs go (`Apply(false, true)` in the ground's
  looks, the cliffs, the streams, the city's ground, the ship), but none of the 89 places that make a mesh calls
  `UploadMeshData(true)`: the great city is 260 MB on the card and as much again in memory, all kept readable. Some
  must stay (colliders baked from them, meshes read back), most likely needn't. #1278.
- **Not for us, asset bundles and addressables.** We have almost nothing hand-made to stream; what we hold is made
  while playing and already let go by distance. If the hand-made kit grows (the city's kinds, boats' parts), their
  rule (group by load condition, automate the packing at build time) is the one to remember.
- **Not for us now, consoles' hard limits.** We target PCs, where virtual memory hides a surplus; but a co-op player's
  16 GB PC is our hard limit, and the PC's own builders run an Editor and a build side by side, which is where the
  12 GB bites today.

## Experiments

- #1277: where do the built game's 12 GB go, by kind and by its largest things, at the home, after a long sail and at
  the great city, and how much is held whatever the player does? (unity, S)
- #1278: how much do the readable copies of our made meshes hold, and would letting go of those nothing reads back
  cut the memory with no picture changed? (unity, S)
