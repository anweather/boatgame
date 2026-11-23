# F06. The far sea takes its colour from the world, not the screen

**Size:** M · **Milestone:** M1 · **Needs:** F02, F04, F05 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The user (2026-11-22): reflections and the horizon "based on the world and not what the camera sees". The sea copies its far colour from a strip of the screen (`Sea.shader:408-437`), with a flat grey when a near thing covers the spot: the cause under the black wave shapes, the grey band and the muddy horizon.

## Build

1. The sea's far edge is hazed by its own distance through the air toward `FarHaze` on its bearing, as land is. The horizon copy, its fall-back to the fog colour, the strip the sky paints for it and the open-sky depth test go.
2. A crest that stands against the sky is the sea's own colour, hazed.

## Done when

- The horizon set from the build against the hardened rules (T58), before and after, at detail 2 and 0: no view fails that passed, and what still fails is named with its owner (the curator, 2026-11-22, on the builder's table: the night sea brighter than the sky is the sky's reflection, F11; the smooth far sea from 60 m up is F23; the grey dawn's near-black sea waits on the user's eye; the under-sea views are T60).
- The sea's far branch reads neither the screen's colour nor its depth (lint: the count of such lines in the far code is 0).
- Films from the deck at noon and sunset, the camera rocking in a 1.5 m swell, 20 s each, for the user: `docs/backlog/pictures/F06/`.
- The sea views' frame rate within 7% of before.
- The check layers the change touches.

## Not in this task

- Reflections (the plan's stage 2). Far whitecaps (F09).
