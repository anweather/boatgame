# F02. One function gives the far haze's colour for any direction

**Size:** M · **Milestone:** M1 · **Needs:** T54 · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The far field has no owner: seven separate sources give "the far colour" (`docs/studies/audit-2026-11-22/horizon-pipeline.md`, 2.2), and the sea reads it back off the screen. One function, owned by the air, answers it for everyone.

## Build

1. `FarHaze(direction)` in the air (`Air`, `AirInPlay`, `Air.hlsl`): the colour of the haze at the horizon on a bearing, from the sky's own sums (the sun, the hour, the weather, cloud and rain on that bearing). In plain C# in the core and in HLSL from a small ring of colours by bearing filled once a frame.
2. The mean of the ring is the one fog colour handed to Unity's own lit things; nothing else writes it.
3. No drawing changes yet but where a caller is switched to it in this task: far islands, far rain and the fog wall.

## Done when

- `dotnet test core`: `FarHaze` equals the sky's colour just above the horizon at 16 bearings and 8 hours in fair, grey and storm-edge weather, within 2 of 255 a channel; the C# and the HLSL ring agree (a test that fills the ring on the CPU).
- Lint: `unity_FogColor` is read only in `Air.hlsl`; the count before and after.
- The horizon set from the build before and after: far islands, far rain and the fog wall move by no more than the golden limits, or the moved views named with pictures.
- The check layers the change touches.

## Not in this task

- The sea and the sky's fill (F04, F06).
