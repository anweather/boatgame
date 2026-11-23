# B62. Rays at sunrise: the clouds' light and shadow in the air

**Size:** M · **Milestone:** M1

## Goal

The user, 2026-11-17, with a photograph of a sunrise
(`docs/backlog/pictures/B62/the-users-sunrise.jpg`): "Here's a sunrise
with clouds near the horizon. Do we have something like this effect in the
systems?"

What the photograph shows, and what the sky has today:
- **A field of small heaped clouds (altocumulus) lit from below at a low
  sun**, bright rims and grey bellies: the layer exists (`Sky`); how its
  rims and bellies read at dawn is to be judged against the photograph.
- **Thin high cloud (cirrus) above it**, catching the light: exists.
- **The warm band along the horizon**: the atmosphere (Hillaire's tables,
  `Atmosphere`) gives it.
- **Rays:** the lower clouds' shadows thrown up across the air and onto
  the high cloud as dark bands fanning out from the sun below the
  horizon, with light between them (crepuscular rays). **Not built**: the
  clouds' shadows fall on the sea (`CloudShadow`) and the sun's shafts are
  drawn under water, but nothing is drawn in the air.

## Build

1. **Shadows on the high cloud:** where the high cloud is marched, how
   much sun reaches it past the lower clouds toward the sun, so a low
   cloud throws a band of shadow across the cirrus at a low sun.
2. **Rays in the air:** at a low sun (from a little below the horizon to
   about 15 degrees up), shafts of light and shadow in the air from the
   clouds toward the sun's direction, faint, strongest looking toward the
   sun and in hazy air; the same at dusk. At any sun height they follow
   the real geometry (they converge at the sun; seen away from the sun,
   anticrepuscular rays converge at the opposite point).
3. **Dawn's clouds:** compare the altocumulus at sunrise with the
   photograph (bright rims, darker bellies, the colour of the light), and
   change only what the comparison shows.
4. Fixed by the seed and the clock like every cloud (D2); the frame cost
   within the curator's 7% rule at noon, and stated at dawn.

## Done when

- `tools/sky.mjs` at sunrise and sunset for seed 1 on three mornings with
  a field of altocumulus and cirrus: pictures before and after, beside the
  photograph, in `docs/backlog/pictures/B62/`.
- By number, at dawn in those views: the brightness along a line across
  the cirrus that crosses a low cloud's shadow band, before (flat) and
  after (a dip of at least 15% in the band).
- At noon the pictures unchanged (the mean difference per pixel within
  what the tool gives run twice, B44's method).
- Frame rate: noon views within the 7% rule; a dawn view's cost before and
  after, stated.
- The check layers the change touches (`docs/backlog/README.md`).

## Not in this task

- Rays in fog (B60) or under water (built).
- Rainbows, haloes and other sky lights: their own tasks if wanted.
