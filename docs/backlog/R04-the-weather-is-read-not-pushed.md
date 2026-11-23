# R04. The weather is read by those who need it, not pushed into them by the sky

**Size:** M · **Milestone:** M1 · **Needs:** R01 · **The user, 2026-11-22** (D22)

## Goal

`Sky.cs` is the most-changed file in the project (70 commits, 36 tasks): it is where the weather, the clock, the light, the fog, the rain and the storm are each handed to the sea, the shaders, the sound and the boats. Every weather task adds a line there.

## Build

1. One plain value a frame, in the core: the weather here and now (wind, cloud, rain, fog, the storm, the light, the air), made once by the sky and weather's module.
2. The sea, the sound, the boats, life and the shaders' own setters read it; `Sky` no longer reaches into them. Each shader global keeps one writer, in the module that owns it.
3. R01's count of reaches out of the sky's module falls; say by how much.

## Done when

- Nothing a player sees or does changes: both scripted runs' hashes the same to the bit, the golden views and the horizon set within their limits against the tip, two players agree.
- The bench's weather lines for every view the same as the tip's (the table it prints).
- The reaches out of the sky and weather's module (R01's tool): before and after.
- The check layers the change touches.

## Not in this task

- Any change to the weather.
