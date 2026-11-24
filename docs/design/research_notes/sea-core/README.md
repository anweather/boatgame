# The sea core from the design session (reference)

An earlier, separate water and boat core, written on 2026-11-14 in the design
session before the game's own core (`core/`, `unity/Assets/Boat/Scripts/Boats/`)
grew up. It is kept here as a **reference**, not as game code: it isn't in
`core/Boat.Core.sln`, Unity never sees it, and it predates the rule against
comments in code. What it has that the game's core lacks is written up in
`docs/studies/sea-core-mining.md`; take ideas and numbers from it, not files.

- `water-and-boats.md`: how it works and what it measured (its paths say
  `core/Sea` and `rules/`: read them as this folder).
- `Sea/`: the library. `Sea.Tests/`: 40 tests. `Sea.Runner/`: the scenarios.
- `rules/`: its numbers. `decision-engine-free-core.md`: the decision it was
  built under (superseded by the game's own D4 and T12 to T17).

```sh
dotnet test research_notes/sea-core/Sea.sln                       # about 3 minutes
dotnet run --project research_notes/sea-core/Sea.Runner -- weather dugout
```
