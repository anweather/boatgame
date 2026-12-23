# #1605: the sums for a boat's real wake

**The way chosen: the transform to frequencies and back, on a square of 512 texels over the same 128 m.** It is `WakeWaves`
(`unity/Assets/Boat/Scripts/Sea/WakeWaves.cs`), proved by `core/Tests.Sea/WakeWavesTests.cs`. The kernel of 13 by 13
texels cannot carry the waves that follow a boat, on any size of texel tried. This settles what #1172 left open; the
shader is #1606's.

`sheet.jpg`: the exact answer, the transform and four kernels, at 4 and 7 m/s, moving and 6 s after she stops.
`measure.txt`: every number below. Run again with
`dotnet run -c Release --project core/Experiments/E1605 -- <folder> [check|lives|ways|edge|long|again]`.

## Both ways against the exact answer

The trial's push, 90 m along the square, waves living 20 s, no fade at the edge. "Off" is the difference from the exact
heights 8 to 40 m behind the boat.

| | arms at 4 m/s | waves across, 4 m/s | off, 4 m/s | arms at 7 m/s | waves across, 7 m/s | off, 7 m/s |
|---|---|---|---|---|---|---|
| water's own | 19.5 (the cusp line) | 10.2 m | | 19.5 | 31.4 m | |
| exact (#1172) | 24.6 | 10.5 m | | 23.9 | 33.4 m | |
| transform, 0.125 m a texel | 24.6 | 10.5 m | 2.5% | 23.9 | 33.4 m | 0.4% |
| **transform, 0.25 m** | **24.5** | **10.5 m** | **2.5%** | **23.8** | **33.4 m** | **0.4%** |
| transform, 0.5 m | 24.3 | 10.5 m | 2.5% | 23.6 | 33.4 m | 0.7% |
| kernel, 0.125 m | 52.6 | 98 m | 160% | 30.9 | 244 m | 140% |
| kernel, 0.25 m | none | none | 126% | 40.6 | 134 m | 131% |
| kernel, 0.5 m | 34.2 | 9.6 m | 126% | 46.2 | 85 m | 91% |
| kernel, 1 m | 41.2 | 11.0 m | 72% | 38.7 | 39.6 m | 67% |
| kernel, Tessendorf's own, 0.125 m | 11.5 | 7.0 m | 120% | 7.4 | 12.7 m | 121% |

- **The arms at 4 m/s read 24.5, half a degree under the 25 the task asks.** That is the exact answer's own number, not
  the stepping's. The task's 25 to 27 came from #1172's two dampings: 27.2 at today's heavy one, 24.9 at the light one
  (24.6 here, with the square's mean height taken out). A shorter life does not raise it (24.2 at 10 s).
- **At 7 m/s, 90 m is a short run:** the waves across the track read 33.4 m in the exact answer too. After 25 s of
  sailing they read 31.5 m, the exact 31.9.
- **After she stops**, 75% of the wake's height is still running 6 s later at 4 m/s and 77% at 7, as in the exact answer.
- **At 1.5 m/s** there is almost no wake, as #1172 found.

## Why the kernel fails

A kernel sees only 6 texels each way, so every wave much longer than that runs at one speed, the kernel's fastest. A
boat that outruns it leaves a Mach cone again, as today, with nothing across the track:

| the kernel nearest to deep water | speed it gives the 10.2 m wave (should be 4) | the 31.4 m wave (should be 7) |
|---|---|---|
| 0.125 m a texel | 2.9 | 3.0 |
| 0.25 m | 3.9 | 4.1 |
| 0.5 m | 4.7 | 5.4 |
| 1 m | 4.1 | 6.9 |

At 1 m a texel the long waves come right, but the hull is under a texel wide and the feathered crests are lost.
Tessendorf's own kernel also lets some waves grow by themselves. "Nearest" is the best fit of that size to deep water over
the wake's waves, held so that none grows. The kernel's stepping was checked first on today's wake, whose exact answer
#1172 has: 1.9% off, arms 18.4 against 18.3.

## The edge

The square follows the boat at 7 m/s for 25 s, beside the exact wake on a square four times as wide.

| | off the wake with no edge, within 40 m | height left at the edge behind her | slope ahead of her, before the far edge |
|---|---|---|---|
| no fade | 8.8% | 90% | 5.55% |
| 8 m | 3.0% | 18% | 0.46% |
| 12 m | 3.0% | 7.4% | 0.22% |
| **16 m** | **3.1%** | **3.3%** | **0.13%** |
| 24 m | 3.1% | 1.1% | 0.06% |
| 16 m, half precision | 3.1% | 3.3% | 0.13% |

"Slope ahead" is where a wake that came back in at the other side would show, as a share of the slope 8 to 40 m behind
her; the wake with no edge has 0.02% there. Her wake alone, going round with no fade, is the 5.55%.
The heights ahead read 1.16%, against 0.43% with no edge: nearly level water, which draws nothing.

Chosen: 16 m. Inside it the wake is within about 3% of one with no edge. The sea's shader fades the wake's slope over the
last 8 m as well (`SeaNear.hlsl`), so a line at the edge has nothing left to show.

## Ten minutes

36,000 steps, the square following a boat that turns, slows, stops and runs on, up to 7 m/s. The highest wave of each
minute stays between 0.13 and 0.17 with no trend (0.159 in the first, 0.131 in the last; the trial's push), the row of
texels round the edge never over 0.0005. In half precision the highest waves are within half a percent of these. The first three minutes run
again gave the same fingerprint of every height and swing, minute for minute; the test holds two runs of ten minutes to
the same bits.

## The work

Reads of a texture, a step, for the ripples and what the Step pass does with them:

| | texels | reads a texel | reads a step | passes |
|---|---|---|---|---|
| today | 1024 x 1024 | 7 | 7.3 million | 1 |
| kernel of 13 by 13 | 1024 x 1024 | 171 | 179 million | 1 |
| transform, lines held in group memory | 512 x 512 | 5 (2 to take in the push, 3 for the transform) | 1.3 million | 4 |
| transform, a pass a stage as `SmallWaves.compute` has it | 512 x 512 | 74 | 19.4 million | 37 |

The foam's pass stays beside it at 1024, at 4 reads a texel (4.2 million). The transform also does
36 stages of butterflies, 4.7 million in all, in memory and not from textures. **It runs once a
frame, not once a step:** each wave is turned by its own angle, so a step may be any length. A step three times as long
is 7.8% off in place of 3.1%: the turning is exact, the push is laid once in place of three times. The time on a graphics card is not
known from here; #1606 measures it.

## The recipe for the shader (#1606)

1. **A texture of its own**, 512 by 512, two channels: height and swing (the height a quarter of a wave later).
   Half precision is enough. The foam, the bursts and the body's share stay in today's 1024 texture and its pass.
2. **Take in, once a frame**, `seconds` being the steps owed times 1/60:
   - read the last height and swing moved by whole texels of 0.25 m (snap the square's corner to 0.25 m, both textures
     alike), 0 outside;
   - add `rate * seconds * body.r` to the height: the body itself, not its change. Added to the height, it makes
     the same wake as today's change does added to a height and its last;
   - take a splash's depth off the height once;
   - multiply both by `WakeWaves.Kept` for x and for z.
3. **Three dispatches**, each a line of 512 in group memory (4 KB):
   - rows forward;
   - columns forward, times the turn, columns back;
   - rows back.

   The turn is `(re, im) = e^(-seconds / Life) (cos a, -sin a)`, `a = seconds sqrt(9.81 k)`, 0 at k = 0, over 512 x 512.
   Height and swing go in as one complex number, height + i swing, and come out so. Forward from natural order to
   bit-reversed and back again, as `WakeWaves.Stage` does, needs no reordering; the turn is then looked up by the
   reversed place.
4. **The push's strength.** At today's `push` of 0.035 (a rate of 0.035 x 60 = 2.1 m/s) the real wake's slopes are 2.6
   times as steep as today's at 4 m/s and 2.2 at 7. The same steepness needs 0.0135 and 0.0161, so start at
   **0.015 (a rate of 0.9 m/s)**. This is by the trial's hull, not the raft's.
5. **What reads it:** `SeaNear.hlsl` takes the slope from this texture, with its own texel size (0.25 m); the foam still from
   `_WakeTex` and `_WakeBurst`. The Step pass drops its four neighbours, and its burst from steep ripples reads the
   new height.
6. **Leave out** the clamp at 0.2 m and the `1 - 0.3 body` under the hull at first: neither is in these sums, and each
   cuts waves off short.
7. **Hold it to `WakeWaves`:** give both the same push for a few steps, read the texture back and compare.

If the time is over the millisecond, 256 by 256 gives the same boat's wake (24.3 and 23.6 degrees) at a quarter of the
work, but an oar's rings would be coarse.
