# W11. The sea is the same at x and at x less the world's width

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **Split from W02 (found by the Mac's batch 8)**

## Goal

W02 found the crossing of the seam seamless to ride (0.001 m), but the sea differs by up to 0.54 m between x and x less 240 km, because the far swell and the islands' bent swell do not repeat. Until they do, nothing can be moved across the seam without a jump.

## Build

1. In the core: the far swell and the swell bent round islands made to repeat with the world's width (their wave numbers a whole count round the world, the islands looked up wrapped), by the world's own size, not a number typed.
2. A test: the sea's height, slope and foam at 200 points and x less the width, at four times.

## Done when

- The greatest difference between x and x less the width: under 1 mm, with the number before (0.54 m).
- The sailing and bench kept lines: unchanged, or each moved line named with its size for the curator.
- `dotnet test core`; the scripted crossing of the seam (`5dec7d80`) still 0.001 m or better.
- The check layers the change touches.

## Not in this task

- Moving positions across the seam (W12), two players across it (W13).

## The curator's ruling (2026-11-23)

Neither rounding each swell to a whole count (a turning swell jumps: 0.86 rad against 0.02) nor blending counts everywhere. The sea is left as it is over the whole world but in a band at the seam (say 20 km either side, a number): there the sea is the sea at x and the sea at x less the width, faded from one to the other across the band, worked out twice only inside the band. At the seam's two edges the two agree to the bit. Say how much lower the swell stands in the middle of the band (two swells out of step fade to about 0.7), and whether a boat crossing would see it; the frame rate inside the band against outside. `TheCrestsNeverJump` stays as it is.
