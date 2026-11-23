# B70. Rays at sunrise, subtler, tested under a sky full of clouds

**Size:** S · **Milestone:** M1 · **Needs:** B68 (rays, second pass)

## Goal

The user, 2026-11-17, on B68's pictures: "The rays are a bit overdone. We
should add more clouds into our test view to compare. It's just that one
cloud: a little bit too much darkening of the sky above it. It's casting
too many shadows; they should be more subtle."

## Build

1. **A fair test view:** dawn views with a sky well covered in puffy
   mid-level clouds and some high thin cloud, as in the photograph
   (`docs/backlog/pictures/B62/the-users-sunrise.jpg`), not one small patch.
   Held weather, so every run draws the same sky.
2. **Subtler rays:** a single cloud or a small patch casts a narrow,
   faint shaft, not a fan across the sky; the open sky above it keeps its
   colour (no slate-grey). The rays' depth follows how much cloud stands
   toward the sun. Tune B68's strength settings down; keep the smoothness
   (no hatching or flicker).

## Done when

- Pictures beside the photograph, sun at −2, 2, 5 and 10 degrees, in the
  new cloud-filled views and in B68's one-patch views, B68 against now
  (`docs/backlog/pictures/B70/`).
- In the one-patch views: the open sky above the patch within 5% of its
  brightness with no rays (numbers). In the cloud-filled views: the bands
  between 10% and 30% darker than the light beside them (the photograph:
  29 to 38%).
- Noon unchanged; frame rate no worse than B68's; the check layers the
  change touches.

## The user's answer (2026-11-17)

"Faint version is fine. But log the finding as something to look at." The branch's faint rays are accepted as
they are; the cloud-filled views' 10 to 30% line is waived. What is left to look at is B72.
