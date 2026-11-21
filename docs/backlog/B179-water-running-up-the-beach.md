# B179. Water running up the beach, not a straight cut line

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

The user, 2026-11-20, playtesting: "The water on the shore just looks really bad. It's like a clean cut line
where the wave comes up. It should be more uneven and look more like water coming up on a beach, not just
lying where the water is." Today the sea meets the sand in a hard, even line, as if the flat water is simply
clipped by the ground.

## Build

1. The wash's edge uneven along the beach: each wash runs up as a thin sheet with a ragged, lobed front
   (tongues further up in some places, held back in others, from the sand's own bumps and the wave), a line of
   foam riding its front, and draws back leaving the wet sand (B94) behind; no two washes in a row the same.
2. Where water meets sand the water thins to nothing: shallow, see-through over the sand, then a film, then
   gone, never a hard clipped edge; the same on the lagoon's beaches and the outer ones, by day and at sunset.
3. Deterministic: from the seed and the game clock as the surf is now (`Surf`, `ShoreField`), the same on
   every machine; looks only, nothing floats differently.

## Done when

- Pictures from `tools/surf.mjs` (`tools/surf-views.txt`) before and after: close, from standing on the beach,
  and from a raft just off it; the edge ragged and thinning, no straight cut line.
- A short film of a few washes running up and drawing back on the home beach, before and after, for the user
  to judge.
- The frame rate on the beach views (the 7% rule).
- The check layers the change touches.

## Not in this task

The breaking waves further out (B06, kept), the wet sand itself (B94, kept).
