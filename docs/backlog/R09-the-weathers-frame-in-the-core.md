# R09. The weather here and now as one plain value, in the core

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Split from R04 (D22): its half that needs no Unity**

## Goal

R04 has the sky stop pushing the weather into the sea, the sound, the boats and the shaders; they read one value instead. This is that value and its tests, without Unity, so R04's Unity half only wires it.

## Build

1. A plain value in the core: the weather here and now, everything `Sky.Apply` and `Sky.Feel` hand out today (the wind and its gusts, the cloud's parts, rain, fog, the storm overhead and the nearest, the light, the air), named in the glossary's words. `docs/studies/modules-2026-11-22.md` and `Sky.cs` say who is handed what.
2. A plain function that makes it from what the sky and weather already work out in the core (`WeatherHere`, `WeatherCells`, `Storms`, `Air`), with tests against the bench's kept weather lines for five views.
3. A table in the log: each thing `Sky` pushes today, to whom, and the field that replaces it. No Unity file changes.

## Done when

- `dotnet test core` with the new tests.
- The table of pushes and fields, every push in `Sky.cs` accounted for (the count).
- The check layers the change touches.

## Not in this task

- Wiring it in Unity (R04).
