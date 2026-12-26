# The tools

Sorted by what a tool is for (T76). How each is used, and which to run for a change: `CLAUDE.md` here and the
backlog's "checks, in layers" (`docs/work/how-we-work.md`). Run them from the repository's root: `node tools/<folder>/<name>.mjs`.

| Folder | What is in it |
|---|---|
| `work/` | the backlog and GitHub's issues, the lint and its hook, the layers and the module map, a batch stacked and bisected, the curator's merge with its gates, the experiments' board and a builder's clone watched, the guards of the repository itself (the player's saves, the tools' paths); `work/rules/` the lint's rules |
| `see.mjs` | the one door to every way of seeing or hearing the game without Unity: `node tools/see.mjs` lists them |
| `rule-page/`, `crossing/` | one rule moving on a page of its own; the plain files that run in the browser, held against .NET |
| `make/` | compiling, building, the release, two players on one machine, the Editor closed and opened, the nightly run and its task |
| `check/` | what a task or a batch runs to see nothing got worse: the EditMode tests, the scripted run and its kept answers, sailing without Unity, the guards (`check/guards/`), the golden views, the playthrough |
| `views/` | the game's own pictures, films and contact sheets; the lists of views by layer: `views/near/`, `views/far/`, `views/sky/` |
| `measure/` | the frame rate and its kept lines; the checks in play of one area each: `measure/sea/`, `measure/weather/`, `measure/boats/`, `measure/land/`, `measure/play/` (the player's body, eyes and hands), `measure/sound/` |
| `lib/` | what the tools share: driving the Editor, the graphics lock, the machine, the reports |
| `sealook/` | the storm sea's look without Unity, and its bench in a browser |
| `sky-bench/` | the sky's pictures without Unity: the game's own sky shaders compiled to SPIR-V and drawn on a software Vulkan driver, set beside the golden views (#1547) |
| `ashore-bench/` | an ordinary island's pictures from where a player stands, without Unity: raised by the game's own raising steps, drawn by its own shaders on a software Vulkan driver; and what its plants cost to draw beside home's |
| `kit-bench/` | a building's pictures without Unity: its recipe drawn by the kit's own shader on a software Vulkan driver, four sides, a corner and its variations |
| `atlas/` | the world's chart in a browser |
| `erosion-page/` | the erosion page (#1770): an island worn by thousands of years, a storm along its stream, a bank kept or forsaken, run by the game's own C#; `make.mjs`, `look.mjs` (pictures), `windows.mjs` |
| `paper-table/` | a paper prototype on a table in the browser, for friends who play in a call: P16, a new home, and P2's sun board |
| `loop/` | the loop prototype, played by the computer and by hand |
| `nature/` | the field guide's page |
| `city/` | a great city's paper map: its island exported (`city/plan-export.mjs`, C131), the planner (`city/planner.html`, C132) and its pictures |
| `sound/` | the game's sounds with no Unity: rendered to WAVs from the game's own recipes, pictured (pitch against time) and measured, and set beside real recordings (T179) |
| `telemetry/` | what agent work cost, as commit trailers |
| `analyzers/` | the game's own Roslyn analyzers, the lint's rules held by Unity's compiler (R17) |
