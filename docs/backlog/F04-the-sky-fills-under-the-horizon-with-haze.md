# F04. Under the horizon the sky draws the far haze, not a dark fill

**Size:** S · **Milestone:** M1 · **Needs:** F02, F03 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

Since `176dbb5a` the sky paints a dark fill under the horizon, trusting the sea to cover it; wherever the sea does not, it shows as black or grey wave shapes (B178, B192).

## Build

1. The sky under the horizon is `FarHaze` on that bearing. `_SeaHidesBelow` and the dark fill go.
2. The frame rate of the sea views, three rounds before and after.

## Done when

- With the sea's renderer switched off, under the horizon the sky reads the far haze on each bearing within 2 of 255 and nowhere darker than it (the curator, 2026-11-22: the first wording asked "never flat" of a fill that is one colour a bearing by design; the builder showed 52 of 52 flat and the haze itself near black on two grey nights, both as built).
- The sea views' frame rate within 7% of before.
- The check layers the change touches.

## Not in this task

- The sea's own far edge (F06).
