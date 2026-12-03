# The air (`Boat.Air`)

The air's sums (R15, R19): the air between the eye and what it sees, the far haze's ring, the atmosphere's tables, the
clouds' shadows as the shaders read them, and the one writer of each into the drawing. It is not the sky's look or the
weather: the sky writes the air's inputs, every shader reads the air through `Air.hlsl`.

- **Faces:** none filled by the game; its sums are read by the far view, the sky, the sea and the shapes.
- **May reference:** `Boat.World`, `Boat.LandPlan`.
- **Shaders:** `Shaders/Air.hlsl` (the haze, the horizon's dip, the world's drop; the one place the fog colour is read, the
  lint) and `Shaders/CloudShadow.hlsl`, included by most shaders of the sky, the sea, the far view, the look, the land and life
  by relative path (`../../Air/Shaders/Air.hlsl`). **Tests:** `core/Tests.Air/` (`FarHazeTests`), and
  its Unity tests in `Tests/`, its own test assembly `Boat.Air.Tests` (R26): `AirTests`, `FarHazeShaderTests` (`AirTests` in the core too, `dotnet test core/Tests.Air`).
- **Prove a change:** `picked.mjs --run`, the lint (the far rules: fog colour, dip and drop written once), then the pictures:
  the golden views (`node tools/check/golden.mjs take`, `compare`) and the horizon set's guards (`node tools/check/guards.mjs
  horizon-black horizon-flat horizon-haze horizon-near horizon-block`).
- **Gotchas:** a rename or move of `Air.hlsl` breaks every include of it; a shader that will not compile draws magenta and
  says nothing (ask `ShaderUtil.GetShaderMessages`); the numbers typed in both the haze and the sky's shaders are held equal
  by the lint (F25).
- **Doc:** `../../../../docs/sky-and-light.md`, "The air".
