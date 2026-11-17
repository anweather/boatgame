# B68. Rays at sunrise, second pass: like the photograph

**Size:** M · **Milestone:** M1 · **Needs:** B62 (rays, first pass)

## Goal

B62 drew the clouds' shadows across the air while the sun is below the
horizon. Beside the user's photograph (`docs/backlog/pictures/B62/`,
`dawn-before-after.jpg`), the curator's reading of what is still apart:
- **The photograph is just after sunrise:** the sun above the horizon,
  hidden behind a bank of cloud, a blue sky, the puffy clouds white with
  bright, glowing edges, and the rays dark and clear. Ours show only with
  the sun below the horizon, when the clouds are grey in the earth's shadow.
- **A fine dotted hatching** runs through our rays; two runs of a dawn view
  differ more than before (B62's log), so it may flicker.

## Build

1. Rays when the sun is above the horizon too, up to about 10 degrees,
   whenever a cloud stands between the eye and the sun: the shafts from
   behind it, strongest looking toward the sun.
2. The puffy mid-level clouds (altocumulus) in a low sun: rims bright
   where the light comes through them toward the eye, undersides darker.
   Change only what the comparison with the photograph shows.
3. No hatching: the rays smooth in a still and steady in motion.

## Done when

- Pictures beside the photograph at sun heights −2, 2, 5 and 10 degrees
  with a field of altocumulus between the eye and the sun, before and after
  (`docs/backlog/pictures/B68/`).
- In those views, the shadow bands at least 15% darker than the light
  between them (a line across them, numbers).
- `tools/film.mjs` at dawn for 10 s: no flicker; two runs of a dawn view
  differ no more than two runs of a noon view.
- Noon unchanged (B62's method); the dawn view's frame cost no worse than
  B62's; the check layers the change touches.
