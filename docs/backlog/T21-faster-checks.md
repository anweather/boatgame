# T21. Faster checks: Unity runs only what needs Unity

**Size:** S · **Milestone:** process

## Goal

The user, 2026-11-20: "Why are our builds taking so long again. Can we make them faster?" The Editor's
EditMode run is about 20 min on the PC and 30 to 42 on the Mac, and each task runs it once or twice. Of its
66 test files, 43 are also built and run by `dotnet test core` (core/Tests/Tests.csproj), and the Editor's
runner (`tools/tests.cs`) ignores `[Category("Long")]`, so it runs every long test too (on the Mac
`WorldWrapTests` 515 s, `HomeWindTests` 322 s, `CalmTests` 250 s). The Editor also slows over hours of
driving (the Mac ten times) and has hung twice for 20 min before being killed.

## Build

1. `tools/tests.cs` (or `tests.mjs`) runs by default only the test classes that the core does not build
   (read the list from core/Tests/Tests.csproj, so a file moved into the core leaves the Editor's run by
   itself), and skips `[Category("Long")]`. `tests.mjs --all` runs everything as today, for a merge that
   touches the Editor's own maths or when a builder doubts it.
2. The rule in `docs/backlog/README.md` and `tools/CLAUDE.md`: while working, the classes touched; before
   a merge, `tests.mjs` (the Unity-only set), `dotnet test core` and its long set once (not again after a
   rebase that touched nothing they cover), and the scripted runs as now.
3. `tests.mjs` restarts nothing itself, but warns when the Editor has been up more than 3 hours (its pid's
   start time) and says to restart it first; it gives up after 10 quiet minutes, not 20, with how to kill
   the Editor by pid.
4. The core's long tests run in parallel where they share nothing (NUnit `Parallelizable` by fixture), if
   that keeps every printed table identical.

5. The heavy layers once a batch of tasks, then bisect on a regression (the user, 2026-11-20; the rule is in
   `docs/backlog/README.md`, "Unity tasks in a batch too"): `tools/` gains whatever makes that quick, for
   example a script that runs a named check at each stacked task's commit and says the first that fails.

## Done when

- The Editor's default run timed before and after on the PC, its class count both ways; `--all` still
  passes.
- `dotnet test core` long set timed before and after, every table the same.
- The docs say the new rule.
