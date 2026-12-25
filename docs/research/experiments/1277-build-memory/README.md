# #1277, #1278: where a build's 12 GB go, and the meshes kept readable

**Answer (#1277): about 10 GB of the 12 is the graphics driver's shader cache, outside Unity and the same whatever the player does.**
Unity's own share is 1.8 GB at home and 3.8 GB at the great city's quay. **Answer (#1278): take it.** The readable copies of
meshes nothing reads back are 0.2 GB at home and about 0.58 GB at the city, a fifth of Unity's own memory there.

## How it was measured (PC, RTX 4080 Super, 2026-12-16)

- `measure/bench.mjs 2560 1440 <out> -bench-views fair-sea -made-islands -bench-sail "gorge@29635,260" -bench-sail-past -bench-city 0.3 -bench-memory`
  on a development build: after each view, `Measure/BenchMemory` writes `<out>.memory.txt`. It holds every byte counter
  in Unity's memory category, the largest 25 textures, render targets, meshes, shaders and sounds, and the readable
  meshes by the object that owns them (and how much of them a collider reads).
- From outside: the game's private bytes and working set (`Get-Process`), and the machine's in-use, committed and
  available memory before, during and after a run (`Win32_OperatingSystem`, `\Memory\Committed Bytes`).

## The 12 GB

| | home (fair-sea) | after a 30 km sail | the city's quay |
|---|---|---|---|
| the game's resident memory (App Resident) | 11,966 MB | 13,079 MB | 13,767 MB |
| of it committed by the game (App Committed) | 2,331 | 3,692 | 4,506 |
| Unity's total reserved | 1,793 | 2,785 | 3,767 |
| the managed heap reserved (used) | 702 (125) | 1,283 (228) | 1,730 (1,010) |
| meshes (Mesh Memory) | 287 | 511 | 1,118 |
| textures | 390 | 387 | 431 |
| render targets (sum of the objects) | 266 | 259 | 291 |
| graphics driver (Unity's count) | 464 | 612 | 946 |
| physics | 56 | 40 | 83 |

- Windows' own numbers for the plain build at home: private 2.4 GB, working set 12.2 GB. While it runs, the machine's
  available memory falls by 12.2 GB (22.9 to 10.8 GB), but its committed memory rises by only 2.5 GB.
- The extra ~10 GB is the same under Direct3D 11 and 12, at 1280x720 and 2560x1440, and in the small sea-and-sky
  scene (`-scene SeaSky`). Started with `-batchmode -nographics` (no graphics device), the working set is 1.3 GB.
- The game's own files in NVIDIA's shader cache (`%LOCALAPPDATA%\NVIDIA\DXCache`, prefix `fc52a93c`) total 25.6 GB:
  one file of 16 GB, one of 2 GB and many smaller. One of 4 GB was written during these runs. The whole cache is 35 GB.
  The driver maps these files into the game; Windows counts the pages it reads as the game's in use, though not as
  committed. **This is the 10 GB.** It grows with every shader variant the driver compiles, build after build, and is
  never cleared by itself.
- Unity's own memory grows with the sail (+1.0 GB) and the city (+2.0 GB at the quay): the managed heap (to 1.7 GB
  reserved), meshes (to 1.1 GB) and the driver's share Unity sees (to 0.9 GB).

## The readable meshes (#1278)

| | home | after the sail | the city |
|---|---|---|---|
| readable meshes | 728, 230 MB | 747, 303 MB | 4,345, 618 MB |
| of which a collider reads | 0.1 MB | 12.6 MB | 40.2 MB |

At the city: the city's own meshes 327 MB (a collider reads 28 MB), meshes on no renderer or collider found in the
scene 230 MB (455 meshes), the sea's 19 MB (a collider reads 13), the village's stand-ins 16 MB. The largest single
mesh is the raised island's "Path stones" (1.76 million vertices, 74 MB each copy, `Land/Raising/PathStonesStep.cs`).

## What to do, a task each

1. **The shader cache (the user's to choose; not done here, it is the driver's folder):** clear the game's files in
   `%LOCALAPPDATA%\NVIDIA\DXCache` (prefix `fc52a93c`), or set NVIDIA's "Shader Cache Size" lower, and measure again.
   A shipped game cannot set this, so also: find what makes the game compile so many shader variants on this PC
   (the many builds, each a new cache entry, or the variants themselves).
2. **Let go of the readable copies** (`UploadMeshData(true)`) where nothing reads them back: the city's drawn meshes
   (about 300 MB at the quay), the raised island's path stones (74 MB), and the meshes drawn with no renderer
   (230 MB). Check the golden views and the scripted run's fingerprint the same.
3. **The path stones' mesh:** 1.76 million vertices for one island's paths; worth its own look.
4. **The managed heap at the city** (1.7 GB reserved, 1.0 GB used): what the city lays on the heap.

## After the shader cache was cleared (2026-12-16, evening)

The user had the game's files in the driver's shader cache cleared earlier that day. Then one ordinary session on a
fresh build of `develop` (0e1f8579e, version 0.0.13, its first run after the clearing was earlier in the day): the bench's
fair sea, the storm and the storm near, four minutes each, a 30 km sail to the gorge and the great city's quay
(`measure/bench.mjs 2560 1440 unity/Builds/e1277-regrow/session.csv -bench-views fair-sea,the-storm,storm-near
-bench-seconds 240 -made-islands -bench-sail "gorge@29635,260" -bench-sail-past -bench-city 0.3 -bench-memory`), 22
minutes from start to quit, the game's memory read every 20 s from outside (`Get-Process`):

| | at home (2.5 min) | the storms (6 to 15 min) | after the sail (18 min) | the city's quay (21 to 22 min) |
|---|---|---|---|---|
| working set | 1,430 MB | 1,700 to 2,430 | 2,530 | 3,170 (the most) |
| private | 2,130 MB | 2,410 to 3,290 | 3,480 | 4,310 (the most) |

- **The working set now stays under the private bytes** (3.2 GB against 4.3 at the most). Before the clearing it was
  12.2 GB against 2.4 at home: the 10 GB the driver mapped from its cache are gone.
- **The cache's file `fc52a93cf3de4b4a.nvph`** (its size read only): 16 MB before the session (written 19:58 that day),
  256 MB after it (21:33). The game's files in the cache: 10.36 GB before, 10.61 GB after (120 files; the 4 GB
  `fc52a93c7495b3df` was touched at the session's start but did not grow). So one session grew the game's newest file by
  about 240 MB, a tenth of what the old 16 GB file had grown to over many builds.
- The frame rates at the three views were within their kept lines (283, 343 and 336 fps); not a speed measure, since
  the shaders were still filling the new cache.
