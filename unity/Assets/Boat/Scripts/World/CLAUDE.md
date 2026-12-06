# The world (`Boat.World`)

The floor every other module stands on (T111, R17): the world's size and wrap, the one seeded hash (`Seeded`), the clock
(`GameClock`) and the cost lines (`Cost`), the player's settings and the game's folders, the crew's face (`Crews`,
`Shared`), the sounds asked for by name (`Sounds`), the chance moments, the city names, the menu's rows (`MenuRows`).
It is not the weather, the sea or anything drawn: only what everything may use.

- **Faces:** `Crews` and `Shared` (who is here, who is shared; the player fills them), `Sounds` (a sound by name, the sound
  module answers), `MenuRows` (a module adds its row, the menu reads them), the hull's water contract (`WaterFaces.cs`, R29: `IWaterSurface`,
  `IBreakingWater`, a gale's `BreakingWater`; the sea answers it, `HullWater` asks it), the home lane's city (`LaneFaces.cs`, R35:
  `INearestCity`; the made islands' `NearestCity` answers it, `HomeLane` asks it), the fire's looks (`FireLooks`, I26b: the
  flame's and smoke's shaders, the village hands them in, the valley isle's chemistry asks), the chemistry's cells on the
  ground (`GroundCells`, I26b: the one writer of the cells' texture and its place into the drawing; the valley isle's
  chemistry shows them, the ground and the grass read them), the wind over the land (`WindOverLand`, I33: the sea's wind,
  filled by `SeaFacesFilled`; the valley isle's chemistry asks, its fire running downwind).
- **May reference:** nothing but `Boat.Analyzers`. Everything references it, so a change to its public face recompiles every
  assembly.
- **Shaders:** `Shaders/KitIndoors.hlsl` (the rooms' light, which the material library's `Kit.shader` and the boats' `Sail.shader` reach by
  a relative include); `Shaders/ValleyCells.hlsl` (I26b: the valley isle's cells as `Land.shader` and `Grass.shader` draw
  them, from what `GroundCells` sets; nothing where they are 0 or none are set). **Tests:** `core/Tests.World/` (`SeededTests`, `UnityMathTests`, the save folder, stand-ins, levels, doors); its Unity tests in `Tests/`, its own test assembly `Boat.World.Tests` (R26): `ClockAsksTests`, `SettingsTests`.
- **Prove a change:** `node tools/check/picked.mjs <base> --run` (a world change picks most projects), the lint, `node
  tools/make/compile.mjs`; the quick scripted run (`node tools/check/tour.mjs quick`) when the clock, the hash or the wrap moves.
- **Gotchas:** a number from the seed comes from `Seeded`, never a new hash, and a replaced variant keeps its old copy in
  `SeededTests`; tell the time by `GameClock`, never Unity's `Time` (the lint); nothing here may name a type above it.
- **The settings (`Settings`):** `Sound` and `Voices` 0..1 (the voices on top of the world's sound), `Mouse` and `Pad`
  0.25..3 times `Sailor`'s turning, `Width` and `Height` 0 by 0 for the screen's own size, `Detail` 0 low (drawn at three
  quarters and scaled up), 1 normal, 2 high (the clouds traced whole every frame), `Fov` the view's height in degrees.
  A size given on the command line (`SizeGiven`, the tools') and `-detail` (the benchmark's) are not kept;
  `-settings-window <w> <h>` is kept as the menu would keep it (a test). `Settings.Keys` names every key it keeps, for a
  test that must leave PlayerPrefs as it found them.
- **`Cost.Report`:** each name's milliseconds a frame since the last report, dearest first; it starts the count again.
- **Doc:** `../../../../docs/game-clock.md`; the assemblies: `../../../../../docs/design/MODULES.md`.
