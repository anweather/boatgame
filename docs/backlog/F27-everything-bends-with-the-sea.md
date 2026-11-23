# F27. Boats, players, built things, the bolt and the fog wall bend with the sea

**Size:** M · **Milestone:** M1 · **Needs:** F08 · **Found by the review of the far field's batch (`docs/studies/audit-2026-11-22/review-batch2.md`, finding 7; F05's third Build line, unmet)**

## Goal

The sea, the islands and our own shaders bend by the world's shape; Unity's lit things (boats, players, the kit's parts), the lightning bolt and the fog wall do not. A ship 3 to 4 km off rides 3 to 6 pixels over the horizon on a 600 km save, 1 to 2 on a new game's world.

## Build

1. Every thing drawn takes the same drop from the world's shape as the sea under it, in every pass (depth, shadows) and with its bounds, so nothing is culled or shadowed wrongly.
2. A view in the horizon set: a ship at 1, 3 and 6 km at radius 600 and 2,000 km.

## Done when

- The ship's waterline against the sea's surface at 1, 3 and 6 km, at 600 and 2,000 km and flat: within 1 pixel (the table from the build's pictures), before and after.
- A lightning bolt and a fog wall at 10 km stand on the sea (pictures).
- Lint: the bend's sum is still in one place; nothing drawn lacks it (the list of shaders and whether each bends).
- The check layers the change touches.

## Not in this task

- Physics: the boats float on the flat sea as before.
