# F05. The sea is bent by the world's shape and reaches the true horizon

**Size:** M · **Milestone:** M1 · **Needs:** F03, T54 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The user (2026-11-22): "bending the sea is the right path because then we can do cool things later like oddly shaped worlds"; a parameterized bend based on the radius of the world. Today the sea is a flat square 12 km across and everything else is drawn for a round world.

## Build

1. The sea's surface drops with distance from the eye by what the world's shape says (`IWorldShape`: a drop at a flat distance, asked for and never assumed to be a sphere's), in the drawing only: the boats, the waves' sums and the physics stay flat.
2. The sea reaches the true horizon for the eye's height, to 500 m up, and its rings thin with distance in 3D from the eye.
3. Near islands, the village and built things bend by the same drop, so nothing stands over or under the sea.

## Done when

- At radius 600, 2,000 and 6,371 km and flat, from 2, 15, 60, 250 and 500 m: the sea's drawn edge within 1 pixel of `HorizonDip` across the picture (a table from the build's pictures).
- A far island 4 km off seen from 500 m sits on the sea, not under or over it (pictures at the four radii, `docs/backlog/pictures/F05/`).
- A raft's waterline and a hut's foot at 100 m move by less than a pixel (the near-only pictures before and after).
- Lint finds the bend's sum in one place.
- The check layers the change touches.

## Not in this task

- The sea's colour at its far edge (F06). Above 500 m.
