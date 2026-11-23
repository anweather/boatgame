# B178. Black shapes on the horizon: find what changed and mend it

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **A regression**

## Goal

The user, 2026-11-20, playtesting: "If I look off the distance, I see some like black wave looking things on
the horizon, or it's like we're just missing textures or something. Try to figure out why that changed and fix
it. You should be able to see it pretty well if you just go to the skip point when you start the boat." Dark,
wave-like shapes stand along the horizon where the sea should melt into the haze, as if something is drawn
untextured. It did not look like this before. Later: "It's especially when moving. May need a video."

## Build

1. See it: the raft's skip points (F6, then F9), looking out to sea all round, by day; pictures of the
   horizon at full size and cropped, and a film of it while the raft sails and turns (it shows most when
   moving).
2. Find the change that brought it: the last release (0.0.7, 8700b70) as good, the tip as bad, a bisect with a
   picture of the same view at each step (`tools/stack.mjs` or `git bisect`). The suspects, all merged on
   2026-11-20: every island seen far off (B164), one far-shape drawer (B168), one model of the air (B166,
   B167), storm seas in long ridges (B157) and in sets (B158), the horizon band (B127).
3. Mend the cause in that change's own code (not a patch over it elsewhere): the far sea and anything drawn
   there hazed into the sky as it was at 0.0.7, the sharp horizon line in clear air kept (the user's decision,
   B167).

## Done when

- The commit that brought it, named, with the bisect's pictures (or a frame of a moving film) before and after it.
- The same views at the tip after the mend beside 0.0.7's: no black or untextured shapes on the horizon, all
  round, by day, at sunset and in the forced storm (F8). A film sailing and turning, before and after.
- `tools/sky-horizon-views.txt` and the far-island views unchanged elsewhere; the frame rate (the 7% rule).
- The check layers the change touches.

## Not in this task

Anything else the user flags in the next playtest: a task of its own.
