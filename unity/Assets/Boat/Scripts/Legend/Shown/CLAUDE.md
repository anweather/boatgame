# The legends in play (`Boat.LegendShown`)

The giant bird's shadow (#1633) and the unicorn's tracks (#1635) shown on the islands as raised, from the plain sums of
`../CLAUDE.md`. Behind `-legends`, off; it wants `-made-islands` and `-island-plants`, and a whole crew starts alike.

## As a module (R25)

- **Is:** `Legends` (the scene's one object), and in `Plain/` what the core tests: `LegendIsle` (an island's legend made
  from the island raised), `GroundMarks` (prints, rings, the lay, the streak as `PrintQuads`), `TreadSquare`, `LegendHeard`.
  Not when or where a creature is (the legend's), nor how birds hush (life's `ColonyHush`).
- **Faces:** none of its own; it fills `MadeIslands.Planted` (the bare ledge), `Hushes.Answer` and `Colony.Crowds` (life's).
- **May reference:** the world, the faces, the land's plan, the sky, the air, the island maker and its islands in play, the legend,
  the look, the land, life; URP (the sun's cookie).
- **Shaders:** `Shaders/GroundMarks.shader`. Read by others' shaders: `Air/Shaders/GreatShadow.hlsl` (`GreatShadowShown`),
  `Look/Shaders/Tread.hlsl` and the rush in `GrassWind.hlsl` (`TreadShown`).
- **Tests:** `core/Tests.Legendshown/`, `core/Tests.Life/ColonyCrowdTests`, `core/Tests.Islandmaker/LegendSwitchTests`.
  **Scene part:** `../Editor/LegendPart.cs`.
- **Prove a change:** `dotnet test core/Tests.Legendshown`, the lint, `unity-compile.mjs --shaders`, and a film with no Unity:
  `node tools/ashore-bench/bench.mjs film <seed> <key> <shot> <folder>` (`tools/ashore-bench/README.md`).

## How the shadow is drawn, and why

One sum of a place (`GreatShadow.hlsl`, the same as `RocPassing.Shade`) in our own lit shaders, times the cloud's shade; it
reads one small picture of the outline. No pass; it is compiled in only while a shadow passes or tracks glow, by the words of
`Sky/LooksCompiled.cs`, which other looks share so that the variants do not multiply. What URP lights itself (the kit's decks and hulls, palms, the sailors' bodies and hands) has the same sum laid on
the sun's **cookie**, 128 texels a side, filled on the CPU while it passes: those shaders already have the cookie's keyword.
A square of its own round the view would be a pass a frame and still need reading; a cookie alone would double the variants
of nine shaders of ours.

## Gotchas

- The sun's light must have no cookie of its own, and the pipeline asset must keep light cookies on.
- A shader of ours that takes the sun by `GetMainLight()` has no shadow until it multiplies by `GreatShadow(p)`: the
  sails' glow from behind, spray, fish and the far islands do not.
- `Legends` asks a worker for the passing and the night's track (`Held`, `On`: up to seconds the first time); the main
  thread only reads the last answer.
- `Colony.Crowds` sets how many birds a mountain has when its colonies are first made: it must be filled before that.
- `LegendIsle.Of` runs once an island is raised, when its planting is gone (#1802): what it needs of the plants it asks of
  `IslandPlantsStep.Made.walkedRound`. The bench raises without letting go, so a film of it cannot show this fault; `core/Tests.Integration.Islands/UnicornGroundTests` does.
- The log says `UNICORN: island ..., its ground goes round ... solids, tracks on ... of the next 9 nights` once for each of its islands raised.
