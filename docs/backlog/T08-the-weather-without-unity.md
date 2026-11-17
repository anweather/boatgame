# T08. The weather and the sea's numbers run without Unity

**Size:** M · **Group:** process

## Goal

The user, 2026-11-17: Linux machines with Claude, .NET and git but no
Unity "could do core work if there's stuff that's decoupled from Unity."

The world is pure functions of the seed and the clock (D2, D3, D17), and
much of it is plain C#: `Sea/SeaWaves.cs`, `WeatherCells.cs`,
`Storms.cs`, `WeatherAhead.cs`, `Pace.cs`, `IslandPlan.cs` use Unity's
math types (`Vector2`, `Vector3`, `Mathf`) and nothing of the engine. The
weather's tasks (storms B50, home waters B55, calm B59, fog B60, breezes
B61) spent most of their time on numbers from `tools/weather.mjs`, which
today runs its C# inside the open Editor.

## Build

1. **A .NET project** (`core/`, `dotnet build` and `dotnet test` on
   Windows, the Mac and Linux, .NET 8 or later) that compiles those files
   from where they are in `unity/Assets/` (linked, not copied), with a
   small stand-in for the Unity math types they use (`core/UnityMath/`:
   the same formulas, single precision). Where one of those files reaches
   into the engine (a `Sky` call, a `Time` read), move that piece behind a
   plain function so both sides compile; the game's behaviour unchanged.
2. **The weather tool without the Editor:** `node tools/weather.mjs ...
   --core` (or a `dotnet run` the tool calls) gives the same tables from
   the .NET build: `storms`, `home`, `seas` and the forecast.
3. **Tests that need no Unity** for the weather and the sea's numbers, in
   `dotnet test` (the storm counts, the home waters, the stormy seas,
   a wave's height at a place and time against the Editor's).
4. `unity/CLAUDE.md` and `docs/backlog/README.md` say what can be built
   and checked on a machine without Unity, and that it is still checked
   in the Editor before a merge.

## Done when

- `dotnet test core` passes on the PC and on the Mac (and in a Linux
  container or session if one is at hand).
- `weather.mjs storms` over 60 hours at the six B50 places: the .NET
  build's table and the Editor's identical, number for number; the same
  for `home` and `seas`, and `SeaWaves` heights at 100 places and times
  (identical, or the largest difference stated and explained).
- The scripted run unchanged on this machine; the always-checks; lint
  clean (the new C# follows the no-comments rule).
