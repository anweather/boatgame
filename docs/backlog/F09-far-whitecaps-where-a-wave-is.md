# F09. Far whitecaps only where a wave is drawn

**Size:** S · **Milestone:** M1 · **Needs:** F07 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The user (0.0.8): "Foam rides on far waves you don't see." Past 350 m the sea is whitened by a wind formula with no wave under it (`Sea.shader:862-863`).

## Build

1. Far white follows the crests the far sea draws, thinning to a scatter with distance.

## Done when

- The `whitecaps` golden view and three horizon-set views at wind 4, before and after, for the user: `docs/backlog/pictures/F09/`.
- The share of the far sea in white by distance band, before and after (a table).
- The check layers the change touches.

## Not in this task

- Near foam.
