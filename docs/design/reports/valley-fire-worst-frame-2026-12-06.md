# The valley fire's worst frame (I32, 2026-12-06)

The valley isle's chemistry (I26c) on the Mac's build (Apple M2 Pro, Metal, 1920x1080, no Editor open), before and
after I32: `node tools/measure/bench.mjs 1920 1080 <out.csv> -bench-views valley-fire,valley-blaze` and, in a game of its
own, `-bench-views valley-wake` (new in I32: the chemistry made fresh by the landing, held through the settle and let go
as the measuring begins, so the first wake is measured). Each view 10 s. The judge is the main thread (Andrew's ruling,
2026-12-06): this Mac's frame is the graphics card's (59 ms of GPU a frame here, 28 ms a frame), so the frame mean
hides what the chemistry adds.

"Step" and "Look" are their cost lines' most in one frame (`ValleyChemShown.Step`, `ValleyChemShown.Look`; before I32
the look ran inside the step, so the step's number holds the look's). The bar is the valley's ~4.2 ms budget.

## The table

| View | Build | Step, worst frame (ms) | Look, worst frame (ms) | Frame mean (ms) | Main thread mean / p95 / worst (ms) | Worst frame (ms) | Ticks a second |
|---|---|---|---|---|---|---|---|
| valley-fire | before (Mono) | 8.83 | 4.73 | 28.10 | 10.21 / 14.42 / 19.10 | 33.92 | 6.08 |
| valley-fire | after (Mono) | **3.56** | **1.30** | 28.08 | 9.99 / 13.26 / 17.57 | 34.30 | 5.99 |
| valley-fire | after (IL2CPP trial) | 7.84 | 1.31 | 28.08 | 7.14 / 8.89 / 11.90 | 33.76 | 5.89 |
| valley-blaze | before (Mono) | 25.01 | 21.45 | 28.16 | 12.70 / 27.05 / 33.89 | 33.92 | 4.49 |
| valley-blaze | after (Mono) | 10.79 (the core's start of a tick, 10.52; else 3.6) | **3.64** | 28.11 | 10.51 / 13.15 / 16.81 | 33.89 | 3.60 |
| valley-blaze | after (IL2CPP trial) | 15.54 (the tick's start, 14.82) | 3.50 | 28.14 | 7.75 / 9.08 / 19.59 | 33.99 | 3.79 |
| valley-wake (first wake) | before (Mono) | 415.56 | 411.97 | 29.26 | 10.75 / 13.87 / 422.98 | **422.97** | 5.60 |
| valley-wake (first wake) | after (Mono) | 5.34 (the first plan, 5.09) | 3.57 | 28.06 | 9.30 / 12.68 / 15.88 | **33.68** | 5.19 |
| valley-wake (first wake) | after (IL2CPP trial) | 4.96 | 3.68 | 28.05 | 7.02 / 9.19 / 30.64 | 34.07 | 5.49 |

Outputs: `unity/Builds/I32/` (`before*`, `after*`, `il2cpp*`: the tables, costs and logs) in the I32 worktree.

- **Look is under the bar in every view** (1.3 to 3.7 ms), and the first wake's 0.42 s frame is gone (33.7 ms, the
  graphics card's frame).
- **Step is under the bar in `valley-fire`, not in `valley-blaze`:** there one frame every 64 ticks (about 17 s) takes
  10.5 ms in the core's start of a tick (below, the core's chance table pruned); every other frame's step is 3.6 ms at
  most. In the first wake the first plan takes 5.1 ms once (the first call to the planner; later plans 0.4 to 2.4 ms).
- **The pace:** the step's budget is now capped at 4 ms a frame (3.5 for the step, 0.5 kept for the look), where before
  it was 15% of the last frame, 4.2 to 5 ms here. The blaze stepped 4.49 ticks a second before and 3.60 after: a tick
  of the blaze costs about 30 ms of main thread on this Mac, Mono or IL2CPP alike, so at 35 frames a second a 3.5 ms
  budget gives under 4 ticks a second. 6 ticks a second and a worst frame under 4.2 ms do not both fit on this Mac's
  main thread in a 300 s blaze.

## How each stage is cut now

- **The plan** (`ValleyChemistry.StepOne`, `Part.Plan`): the core's `ChunkPlanner.Plan` alone, a part of its own (0.05
  ms a frame on average, 0.4 to 2.4 at most, 5 the first time).
- **The first wake and every waking** (`Part.Unpack`, `Part.Switch`): each chunk the plan wakes is unpacked ahead, it
  and the eight round it, one chunk a part (the core's public `World.Unpack`), then each switch on or off is applied
  alone (`World.SetActive`), in the plan's order. The first wake is 1 plan, 121 unpacks and 81 switches, then the tick;
  the same cell hash as the wake whole (`TheFirstWakeIsCutAChunkAPartAndIsTheWakeWhole`).
- **The catch-up**: a woken chunk's catch-up runs inside its own switch, so two never share a frame; one chunk's
  catch-up is still whole (below).
- **The tick**: its start (`Part.Begin`, the core's `BeginTick` and its first slice), then the core's slices one a part.
- **The budget**: a part starts only if the dearest of the last 16 of its kind (a slice's kind is its stage) fits what
  is left of the frame's budget, or nothing has run yet this frame. The budget is 15% of the last frame, at least 3 ms
  and now at most 4 ms (`StepMostMs`), 0.5 ms of it kept for the look.
- **Look**: after each tick `ValleyCellLook.Ticked` marks the awake chunks live this tick or the last (the core's
  `LastLive`), those a deed touched and those drying; `LookSome` packs them a chunk at a time in what the step left of
  the budget. It no longer asks the core's chunk hashes (`RefreshChunkHashes` hashed every touched chunk at once: 2 to
  5 ms a tick on .NET in a fire, and all 729 chunks on the first look, 0.3 s on .NET, the 0.41 s of the first wake on
  the Mac). Every awake cell is drawn as the world has it after 60 s of fire looked at a chunk at a time
  (`ALookAChunkAtATimeWhileTheFireBurnsIsTheWorlds`).
- **The 5-minute log** no longer says the whole isle's cell hash in play (0.26 s on .NET); the run ahead still does.

## The same world

The cell hash a part at a time is the hash whole: the first wake; 90 ticks of fire; 600 ticks of the landing's fire
(`bfe5cffa`, the golden, unchanged); a fire walked away from for 1,900 ticks (past its 5-minute linger, so 12 chunks
caught up on waking) and back (`b72e161b` both ways). RngState stays the seed (1), dice sites 0.

## What only the core can cut (for the 5e repo's release)

1. **The counted chance's prune** (`Runtime/ChanceCounted.cs`, `ChanceCounted.Ticked`, called from `World.BeginTick`):
   every 64 ticks it walks the whole counts table (LINQ `Where` over every (site, x, y) count, then a `Remove` each) in
   one go; in a 300 s blaze that is 10.5 ms on Mono and 14.8 on IL2CPP in one frame. Wanted: prune a share of the
   table each tick (a cursor), or keep the cooled keys as they cool.
2. **The tick's start** (`Runtime/World.Sim.cs`, `BeginTick`): `CollectBurning` reads every awake cell (81 to 105
   chunks of 4,096) for the burning list before the first slice, 0.65 ms on .NET a tick, 2 to 4 ms on the Mac. Wanted:
   collect the burning cells a range of spans a slice, as the Burn stage's first slices.
3. **A woken chunk's catch-up** (`Runtime/World.CatchUp.cs`, `CatchUp`, from `SetActive` through `Resume`): up to
   `catchUpTicks` (720) ticks of the chunk in one call. Wanted: a resumable catch-up the next `StepSome` runs a few
   ticks a slice before the tick begins (the chunk a wall till then).
4. **The chunk hashes** (`Runtime/World.ChunkHash.cs`, `RefreshChunkHashes`): every stale chunk at once. The look no
   longer needs it; a lockstep check that does would want `RefreshChunkHashes(Func<bool> stop)`.

## The IL2CPP trial (not kept)

The Mac build with the scripting backend IL2CPP (`Mac Build Support (IL2CPP)` added to the 6000.3.27f1 Editor; built
by `BuildPipeline.BuildPlayer` from the Editor, since `WindowsBuild.Build` sets Mono): it built (301 s, the app 379 MB
against 191, beside it a 3.8 GB folder of IL2CPP's own to keep and not ship) and ran all three views with no exception.
The main thread's mean fell 25 to 30% in every view (10.0 to 7.1 ms on `valley-fire`), but the chemistry did not step
faster: a blaze tick still costs about 30 ms of main thread, and the core's prune frame was dearer (14.8 ms). The
backend was set back to Mono, nothing of it committed. Only these three views were run on it; the tour, the golden
views and the two-player run were not.

## The core's cuts, chem-core 0.1.2 (I35, 2026-12-07)

The 5e game's chem-core-0.1.2 (8489ba65) synced in (`tools/make/chemistry.mjs sync`), with the four cuts above: the
counted chance's prune a 64th of its table a tick, the burning cells collected a slice at a time (a tick stage of its
own, `Collect`; `ValleyChemShown.Stages` 11), a woken chunk's catch-up resumable (`SetActiveSome`, `CatchUpSome`) and
the chunk hashes refreshable in parts (not needed: the look reads none). The valley now wakes a chunk with
`SetActiveSome`, its first catch-up tick in the switch, and the rest a tick a part (`Part.CatchUp`, its own cost line)
before the next switch, under the same budget as every other part.

The same Mac (Apple M2 Pro, Metal, 1920x1080, no Editor open), the same views and commands as above. "Before" is
develop (B385's build at eee5c1e9, the same code as develop's 9b8b686a), "after" this branch.

| View | Build | Step, worst frame (ms) | Look, worst frame (ms) | Frame mean (ms) | Main thread mean / p95 / worst (ms) | Worst frame (ms) | Ticks a second |
|---|---|---|---|---|---|---|---|
| valley-fire | before | 3.56 | 1.50 | 28.09 | 9.96 / 13.04 / 15.75 | 33.92 | 5.98 |
| valley-fire | after | **3.64** | **1.29** | 28.10 | 10.03 / 13.12 / 18.38 | 34.34 | 5.98 |
| valley-blaze | before | 13.57 (the tick's start, 13.57) | 3.50 | 28.15 | 10.58 / 13.16 / 20.63 | 34.08 | 3.49 |
| valley-blaze | after | **4.03** (the tick's start 0.95 at most) | **1.57** | 28.17 | 10.56 / 13.02 / 15.53 | 34.53 | 3.60 |
| valley-wake (first wake) | before | 5.90 (the first plan, 5.16) | 3.52 | 28.05 | 9.30 / 12.51 / 15.82 | 33.99 | 5.20 |
| valley-wake (first wake) | after | **4.09** (a wake's part; the first plan 3.73) | **3.16** | 28.08 | 9.40 / 13.23 / 15.00 | 33.71 | 5.09 |

Outputs: `unity/Builds/I35/` in the I35 worktree (`before*`, `after*`: the tables, costs and logs).

- **Every Step and Look worst is under the 4.2 ms bar.** The blaze's one dear frame (the prune at a tick's start,
  13.6 ms on develop) is gone: the tick's start is under 1 ms. The first wake's dearest frame is 4.1 ms.
- **The pace is unchanged:** the blaze still steps about 3.6 ticks a second under the 4 ms cap (a blaze tick is about
  30 ms of main thread here, above), the fire and the wake about 6 and 5. The frame means are unmoved (28.1).
- **The same world:** the cell hash whole and in parts is the same for the first wake (419e9fd7), 90 ticks of fire
  (773ad573), the landing's 600 ticks (bfe5cffa, the golden) and the fire walked away from for 1,900 ticks and back
  (b72e161b, as before: 12 chunks caught up, 5,336 ticks of catch-up in 5,324 parts besides their switches); RngState
  the seed (1); the bench's run-ahead hashes as before (eec34131, a44b624e).
