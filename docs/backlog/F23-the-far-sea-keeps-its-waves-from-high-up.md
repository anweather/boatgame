# F23. From high up the far sea keeps its waves, drawn cheaply

**Size:** M · **Milestone:** M1 · **Needs:** F06, F07 · **The user, 2026-11-22**

## Goal

The user: "Smooth seas from high up sounds like a weird thing. Is there a way we can make that happen even if it's
something that's like a LOD low quality thing." From 60 m up and higher the far sea is a smooth, wave-less smear:
the mesh is too coarse there to carry the waves, and nothing stands in for them.

## Build

1. Where the sea's mesh can no longer carry a wave, the far sea draws it as a pattern on the surface instead: the
   swell's long crests and the wind sea's shorter ones as light and shade, and whitecaps as a scatter, each running
   the way and at the length the sea's own sums give there (the same wind, swell and seed, so it is the real sea
   drawn small and not a picture laid over it; D2).
2. The hand-over from waves in the mesh to waves as a pattern fades over a distance and cannot be seen as a line,
   from the deck to 500 m up.
3. It thins to nothing into the haze, and costs the far sea's views no more than 5% of their frame rate; at the
   lower detail level a cheaper pattern.

## Done when

- The horizon set's views at 60, 250 and 500 m, level, 30 degrees down and straight down: none fails the
  untextured rule, and they come off `tools/check/guards/horizon-known.txt`.
- The crests in the pattern run within 10 degrees of the swell's and the wind sea's own directions and within 20% of
  their lengths, at three winds (a table from the pictures against the sea's numbers).
- A film rising from the deck to 500 m and back, at noon and at sunset, for the user: `docs/backlog/pictures/F23/`.
- The far-sea views' frame rate within 5% of their kept lines.
- The check layers the change touches.

## Not in this task

- Above 500 m (F22). Near foam.
