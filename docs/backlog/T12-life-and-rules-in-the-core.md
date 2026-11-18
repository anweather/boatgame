# T12. Plain rules into the core: life, placing things, the walking pace

**Size:** S · **Milestone:** process

## Goal

The user, 2026-11-18: decouple more from Unity. Much of the game's logic is already plain C# but is not
in the core build: the life (`Life/Colony.cs`, `Shoal.cs`), the island's rocks (`IslandRocks.cs`), the
plans behind the village and the shrine. In the core, cloud builders can change and test them.

## Build

1. Add to the core every game file that needs no Unity engine part beyond the core's `UnityMath` shim
   (extend the shim where a file needs a little more, e.g. a missing `Mathf` call), with their EditMode
   tests that need no scene. Where a file mixes a rule with a component, split the rule into its own file.
2. Write in `unity/CLAUDE.md` the rule for new code: the plan (numbers, placing, rules) in plain C# the
   core builds; the drawing and the Unity parts thin.

## Done when

- The list of files moved into the core, and of those left out and why; `dotnet test core` runs their
  tests; the Unity compile and the quick scripted run unchanged.
