# F03. The horizon's dip is worked out in one place

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

Three copies of the horizon's dip, with different floors on the eye's height, in the sea, the sky and the far islands (`docs/studies/audit-2026-11-22/horizon-pipeline.md`, section 5).

## Build

1. One `HorizonDip(eye height)` asked of the world's shape (`IWorldShape`), in the core and in `Air.hlsl`, with one floor. The three callers use it.
2. A lint rule: the sum appears once.

## Done when

- A core test of the dip against the shape's own drop, at radius 600, 2,000 and 6,371 km and flat, from 0.5 m to 500 m.
- The golden views before and after within the golden limits, or the moved views named.
- The check layers the change touches.

## Not in this task

- Bending the sea.
