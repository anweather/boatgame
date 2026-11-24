# Patches: wet, heat and fire on a thing's surface (D38)

The patches' rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and tested there
(`core/Tests/PatchesTests.cs`). The `patches` module uses only `world`; it knows nothing of boats or huts, and nothing
in the game uses it yet (X12 cuts boats and buildings into patches; X13 to X18 wet, light, draw, harm and share them).
The study behind it: `docs/design/studies/5e-effects-engine.md`; the user's answers: issue #79 and D38.

## Its face

- **`PatchMaterial`**: a material's numbers in seconds and heat (catch heat, burn time, heat given a second, how long a
  damp patch holds off a flame, how long sun and a fresh wind take to dry it a step), worked once into whole numbers a
  step. `Plank`, `MastTimber`, `Canvas`, `Thatch`, `TarredPlank`; a new one is a row.
- **`Patches`**: one thing's patches. Build it with `AddSkin` (a skin a part: columns and rows, a `Place` that says where
  each patch is in the thing's frame or that there is none, `wraps` for a ring) or `AddGrid`, link skins with
  `LinkSkins(a, b, reach)` (every pair of patches closer than `reach`), then `Finish`. Neighbours in a skin are its 8
  round it. A link's weight is set by its slope: heat goes up twice as much, down half (`WeightOf`).
- **`Step(drying)`**: one step of `StepSeconds` (0.25 s). `Drying(sun, wind)` is 1 in full sun and a fresh breeze, 0.15
  at night in a calm; 0 while it rains (the caller's).
- **What a caller does:** `Light(i)` (a dry patch only), `Heat(i, amount)` (a flame held: a damp patch dries off under
  it, a soaked one only steams), `Wet(i, to)` (raises a step; soaking a burning patch puts it out), `Douse(i)` (water on
  it: soaked and out).
- **What a caller asks:** `WetnessOf`, `HeatOf`, `Smokes` (warmed to half its catch, or burning), `Scorched` (warmed to
  three quarters once: stays), `Burning`, `BurntThrough`, `BurntShare`, `Steams` (soaked and hot), `CouldCatch`,
  `BurningCount`, `CountOf(which, skin)`, `Hash` (every patch's state). The step's cost is the caller's to time (the
  game's `Cost.Of`; `TheStepCostsLittleForTheShipsReckonedTwentyThousandPatches` times it in the core).

## Rules that hold

- No roll, and no float in the step: heat, wetness and time are whole numbers summed in index order, so the same start
  gives the same `Hash` on any machine and thread (`TheSameStartGivesOneHashTwiceAndOnAnotherThread` keeps one).
- A patch's catch differs from its neighbours' by up to an eighth, by its column, row and skin alone (the ragged front).
- Fire does not creep down a strip one patch wide (a burning patch's half-weight heat downward stays under its catch);
  on a wider skin it goes down slowly, three burning patches above warming each one below.
