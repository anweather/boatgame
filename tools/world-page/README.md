# The world as a page (D32, #1710)

A whole world of a seed as a sea chart in a browser, for us who build, not for players: ask it, time a voyage, see two worlds
side by side. It runs the game's own C# (`core/World`, and the winds study's `PlanCost`), compiled to WebAssembly; the
JavaScript draws and asks, and decides nothing about the game.

```sh
dotnet workload install wasm-tools            # once, beside .NET 8
node tools/world-page/make.mjs                # the whole page into out/ (about 5 minutes); --page: only the page's own files
node tools/world-page/serve.mjs               # out/ on this machine, under rules as strict as the host's
node tools/world-page/same.mjs 1 7            # every number the page tells against the game's own .NET build
node --test tools/world-page/world.test.mjs   # the questions, the way into the game, passages (after make.mjs)
dotnet test tools/world-page/Tests            # the page's own C#
node tools/world-page/publish.mjs "<what changed>"  # out/ on to pages/world, one commit put there by force
```

| Where | What |
|---|---|
| `Maker/Asked.cs` | what the page may ask, a method a question; `Program.cs` is the same for the browser, `Native/` for a terminal |
| `Maker/WorldHeld.cs` | the world as `-all-new` lays it, before any island is made |
| `Maker/IsleTold.cs`, `IslePicture.cs`, `RockfallTold.cs` | one island: its picture, places, cliffs, life, asks, new parts; its fallen rock |
| `Maker/SeaTold.cs`, `PassageTold.cs` | wind, belts, streams, storms, light, whales, ice; a passage (`PassageStudy.Sail`) and what is met on it |
| `Maker/Kept.xml`, `OnThePage.props`, `LowWork.cs` | what the browser's build must keep, and its one stand-in: a worker has one thread |
| `page/hands.js`, `worker.js` | the workers: one for the chart, some that make islands, the wanted ones first |
| `page/chart.js`, `ask.js`, `going.js`, `main.js` | the drawing; questions in words; the way there in the game; the drawer |

- **A type the game finds by looking through its assembly** (the kinds of weather) is left out of the browser's build unless `Kept.xml`
  names it, and nothing says so but a test.
- **What the game hands over as it loads** (`HomeLaneFilled`, `PlanFacesFilled`) `WorldHeld` must hand over too: without the home lane
  the storms near home are other storms.
- **The boats' speeds** are the two tables measured in the sailing code (`docs/research/evenings-to-the-ship/raft-speeds.txt`, the raft as
  built, and `docs/research/ship-to-the-door/ship-speeds.txt`): measure them again when the boats change, or every voyage is wrong.
- **One question over many worlds**, without a browser: `dotnet tools/world-page/Native/bin/Release/net8.0/worldnative.dll ask <seed>
  tools/world-page/build/data <world|islands|passage|...>`.
