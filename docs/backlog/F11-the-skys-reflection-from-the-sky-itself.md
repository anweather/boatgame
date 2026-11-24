# F11. The sea reflects the sky from the sky itself, and at night is never brighter than it

**Size:** M · **Milestone:** M1 · **Needs:** F06, F24 · **The user, 2026-11-22** (D20; `docs/studies/audit-2026-11-22/plan.md`, stage 2)

## Goal

The user: "The night sea should not be brighter than the night sky. The light is coming from the sky, so it should
be brighter than the sea, right?" And: "I want to have their reflections based on the world."

After the far field's rebuild (F06) the night sea is still 14 to 26 of 255 brighter than the sky just over the
horizon in 9 views (`docs/backlog/pictures/F06/hz-0000-fair-before-after.jpg`), and at dusk the far sea is much
darker than the glow it should mirror. The builder's reading, not measured: the sea's reflected sky comes from a
small blurred picture of the whole sky (a 128-pixel probe with no cloud pass), not from the sky in the mirrored
direction; and the night sky draws a darker band just over the line than above it.

## Build

The review (`docs/studies/audit-2026-11-22/review-batch2.md`, finding 2) found the night fault is mostly the sky's far clouds (F24, which this
needs), and that the sea (28, 31, 34 of 255) is brighter than even the clearest night sky in red: it has light
beyond its reflection of the sky, and which term was not measured.

1. Find the cause first, with numbers: at midnight, dusk and noon, each term of the far sea's colour just under the
   line (the reflected sky, the light from within the water, foam, glitter, the haze) against what the sky draws in
   the mirrored direction. In the log, with the term that carries the excess named.
2. The sea's reflection of the sky asks the sky itself for the mirrored direction (the sky's own sums or a picture
   of the sky made from them, clouds, sun, moon and stars in it), roughened by the waves. No read of the screen.
3. Every other term of the sea's colour is lit by the sky and the sun as they are at that hour, so that with no sun,
   moon or lightning the sea cannot be brighter than the sky it lies under. By mending the term at fault, not by a
   clamp on the sum: a clamp would pass the rule with the cause left in.

## Done when

- The horizon set from the build: no night, dusk or dawn view fails "the sea meets the haze" for a sea brighter than
  the sky (9 fail today), and they come off `tools/check/guards/horizon-known.txt`. The table before and after.
- At sunset the far sea under the glow reads within a stated share of the glow above it (the number before and
  after, and the picture pair), for the user: `docs/backlog/pictures/F11/`.
- The glass sea at night still mirrors the stars (the `night-north` golden view and a glass-sea picture, before and
  after).
- The sea's own lines that read the screen for the sky's reflection: 0 (the count before and after).
- The sea views' frame rate within their kept lines.

## Not in this task

- Far islands' and near things' reflections (F12, F13). The grey dawn's near-black sea (the user will look at it).
