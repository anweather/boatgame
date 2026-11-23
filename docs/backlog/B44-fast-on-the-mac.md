# B44. The game runs well on the Mac's graphics chip, with the same look

**Size:** L · **Milestone:** M1 · **Needs:** nothing (code changes wait for B42 to merge)

## Goal

The user, 2026-11-16: "good chance to optimize or add LoD settings? Prefer
optimized." Make the picture cheaper to draw without changing how it
looks. A lower-detail setting is the fallback, not the plan.

## Now

- On the Mac (M2 Pro, a built game at 2560x1440, 20 s a view): open sea
  27.0 fps (37 ms a frame), island 32.5 fps (31 ms). The game's own code
  takes 10 to 11 ms of that; the rest is the graphics chip. Closing the
  other Unity Editor made no difference.
- About every 5 seconds one frame takes 100 to 115 ms, in both views. The
  PC shows a single-frame hitch too (found by B17: four frames of 30 to
  45 ms aboard by the home island), never chased.
- On the PC (RTX 4080 Super, same size): 251 to 485 fps in sixteen views,
  so nothing there has forced the question. The project's target is 60 fps
  on an RTX 4070 at 1440p.
- What is drawn each frame that costs: the clouds traced at half
  resolution and kept over frames (`CloudPass.shader`, `CloudFeature`),
  the sky's air marched per pixel (`Sky.shader`, `SkyCommon.hlsl`), the
  sea (`Sea.shader`), the small waves' FFT and the foam on the graphics
  chip each frame (`SmallWaves.compute`, `SeaFoam.compute`), the wake,
  spray, the cloud shadows, underwater. The Settings page has a detail
  level (0: render scale 0.75; 2: clouds traced whole every frame).

## Build

1. **Measure where a frame goes, pass by pass,** on the Mac in a build:
   a table of milliseconds for each pass and compute step, in the open-sea
   and island views and in the storm. Say which tool gave the numbers and
   how far to trust them (the chip's own timer read longer than the whole
   frame). No code changes for this step; it can begin at once.
2. **Find the 5-second spike:** what runs then, on which thread.
3. **Cut the largest costs first, one at a time,** each its own commit
   with its before and after: fewer or cheaper samples where the picture
   does not change, work done once and reused, work skipped when it cannot
   be seen, a compute step run less often or smaller. After each: the
   frame time, and the pictures compared (below).
4. **Only if 60 fps cannot be reached with the same look:** say what is
   left, what it would cost in looks, and propose (do not build) the
   lower-detail settings that would get there.

## Done when

- The pass-by-pass table, before and after, in the log.
- On the Mac at 2560x1440, the benchmark's sixteen views: frames a second
  before and after for each. The aim is 60 in every view; if it is not
  reached, how far it got and what stands in the way.
- The spike: its cause, and no frame over 33 ms in a 60 s run of the
  open-sea view (or what remains and why).
- **The look is the same:** the sky, water and screenshot sheets
  (`sky`, `water`, `shots` tools) made before and after from the same
  clock times and views, with a number for how much each pair differs
  (mean difference per pixel) and the pairs in
  `docs/backlog/pictures/B44/` for the user. A change that moves the
  picture visibly is not in this task without the user's yes.
- The PC is not slower: named in the report for the curator to run there
  (`bench`, three views, within 3% of before).
- The sea is still one function on the processor and the graphics chip
  (D3): `tools/sea.cs` and `tools/float.cs` say what they said.
- Two players still agree; the tests pass; `node tools/lint.mjs` ends
  "no errors".

## Not in this task

- New quality or detail settings (B29): propose, do not build.
- Changing the waves, the weather or the clouds themselves.
- The game's own code on the processor, unless the spike is there.

## Notes

- Shader files are not touched by the game clock task (B42); the C# beside
  them is (`Sky.cs`, `CloudFeature`, `SmallWaves`...). Do step 1 and 2 now.
  Begin code changes from `u1-sailing-test` once B42 has merged there.
- Branch `task/B44-fast-on-the-mac`; push it; the PC merges.
