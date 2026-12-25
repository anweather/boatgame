# The city's faces (`Boat.CityFaces`)

What the city needs from the game, as small faces (T114): `CityFaces.Sea`, `.Islands`, `.Crew`, `.Boats`, `.People`, `.Nights`, filled by the game in
`../Game/CityFacesFilled.cs` before the first scene loads; the only place the two meet. It holds no code that does anything.

- **May reference:** `Boat.World`, `Boat.IslandMaker`. Sealed: only `Scripts/City/` may name it.
- **Shaders, tests, scene part:** none; the faces are proved by the city's scene running (`../Scene/`).
- **Prove a change:** the lint, `compile.mjs build`, the city's scene (`tools/measure/city/city.mjs`).
- **Gotchas:** a face is the least the city needs (the sea's level, not the `Sea`); a new need is a new member here and a
  line in `CityFacesFilled`.
- **Doc:** `../CLAUDE.md`, "Its assemblies".
