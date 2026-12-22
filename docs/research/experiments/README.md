# The experiments

An experiment answers one question from the video research (`../videos/`) before
anything is built into the game (the user, 2026-12-15). Each one is a GitHub issue
labelled `experiment`. Its results are on the board, the artifact the curator keeps
from `board.json`.

## The rules

- **Isolated.** An experiment changes nothing the game runs. It is its own console
  project, `core/Experiments/E<issue>/E<issue>.csproj`. That project only *reads* the core
  through `<ProjectReference Include="../../World/World.csproj" />`. It is not in
  `Boat.Core.sln`, nothing references it, and it adds no file to `World.csproj` or
  `Tests.props`. If the question needs a change to a game type, the experiment copies
  the piece it changes into its own folder, as `<Name>Trial.cs`, and compares the two.
  Every kept number, fingerprint, golden view and test stays as it is.
- **Our design principles hold** (root `CLAUDE.md`):
  - every number from `Seeded`, with no chance (D2);
  - the plan in plain C# (T12);
  - no comments in code but one at the top of a file;
  - the words from the glossary.
  
  An experiment that would break one says so as its answer, and doesn't work around it.
- **Outside Unity first.** Whatever can be measured or pictured without Unity is done
  that way: numbers, maps, shaded relief, plots and drawn pictures, made by the
  experiment's own console program. Only the part that needs Unity's lighting, shaders
  or play goes to a Unity builder, and only after the outside half says it is worth it.
- **One answer.** The result is
  `docs/research/experiments/<issue>-<short-name>/README.md`, with its pictures beside
  it:
  - the question;
  - what was built;
  - what was measured or pictured, with numbers and before-and-after pictures;
  - the verdict: **take it**, **don't**, or **needs Unity to tell**;
  - for take it, what the real task would be.
  
  It goes as a comment on the issue too, or in the last commit's message if there is no
  `gh`.
- **Its own branch:** `chore/T162-e<issue>-<short-name>`, cut from `origin/develop`. Several
  experiments in one session may share one branch, each in its own folders. Never
  push develop or main, and never force-push; the curator merges the results.

## Running one

```sh
dotnet run --project core/Experiments/E1102 -- <its arguments>
```

A cloud session has no .NET: install .NET 8 first with `dotnet-install.sh`
(https://dot.net/v1/dotnet-install.sh, channel 8.0) and put it on the PATH. Before the
last push, check that nothing else moved:
- `dotnet build core/Boat.Core.sln`, with 0 errors;
- `node tools/work/lint.mjs`, which must say "no errors";
- `git diff origin/develop --stat`, which must show only the experiment's own
  folders.

## Where each stands

The curator keeps `board.json`: each experiment's issue, theme, question, where it
runs (`outside` or `unity`), its status (`queued`, `running`, `done`, `needs-unity`,
`taken`, `dropped`), its verdict, a line of result and its result's path. It also
renders the board artifact from that file.
