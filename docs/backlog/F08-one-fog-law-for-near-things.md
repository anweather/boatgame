# F08. Boats, players, palms and sails take the same air as the land and sea

**Size:** M · **Milestone:** M1 · **Needs:** F02 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

Three fog laws: boats, players, palms and sails use Unity's own, which agrees with ours only at 1.5 km (`docs/studies/audit-2026-11-22/horizon-pipeline.md`, finding 7).

## Build

1. Every shader of ours and every lit thing takes its haze from `Air.hlsl`.
2. A test view: white poles at 100 m, 1 km and 5 km beside a strip of land at the same distances.

## Done when

- Each pole against the land beside it within the golden limit, fair and grey, noon and sunset (the table).
- The golden views before and after, the moved ones named with pictures for the user.
- The check layers the change touches.

## Not in this task

- The fog's amount.
