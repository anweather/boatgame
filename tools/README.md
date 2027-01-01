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
| `castle-town/` | the castle town (#1824): `make.mjs` lays it and makes its page, one file to walk in; `shot.mjs` its pictures, `walked.mjs` the page walked by its keys, `windows.mjs` its shaders asked of Windows, `plan.py` and `sheet.py` its grey plan and its sheet |
| `sky-bench/` | the sky's pictures without Unity: the game's own sky shaders compiled to SPIR-V and drawn on a software Vulkan driver, set beside the golden views (#1547) |
| `ashore-bench/` | an ordinary island's pictures from where a player stands, without Unity: raised by the game's own raising steps, drawn by its own shaders on a software Vulkan driver; and what its plants cost to draw beside home's |
| `castle-bench/` | the island with the Japanese castle by the game's own shaders without Unity (#1823), at the page's places and any hour: `castle-bench/README.md` |
| `great-fall-page/` | the great fall one can walk behind, one file (634): `make.mjs`, `look.mjs` (pictures) |
| `plank-walk-page/` | the plank walk on a sea cliff, one file (700): `make.mjs`, `look.mjs` (pictures), `play.mjs` (walks it, steps off it), `windows.mjs` (its shaders by Direct3D) |
| `dam-page/` | the island with a dam and the lake behind it to walk in, one file (701): `make.mjs`, `look.mjs` (pictures), `windows.mjs`, its test |
| `castle-page/` | the island with the Japanese castle to walk in, one file (#1823): `make.mjs`, `look.mjs` (pictures), `windows.mjs`, its test |
| `last-boat-page/` | the page to try the last boat's rule on (`docs/work/reviews/the-last-boat/play.html`), one file: `make.mjs`, its test |
| `ledges-page/` | the pass through broken ledges to walk in, one file (brief 699): `make.mjs`, `look.mjs` (pictures, `--walked`), `windows.mjs`; `Spots/` lists the islands that could hold it |
| `cave-page/` | the test ground of a body in a cave, a page of its own on the branch `pages/body`: its rock, what a hand can hold there, and the game's rules of it (`docs/design/studies/a-body-in-a-cave/README.md`) |
| `cities/` | a great city from its recipe: laid, asked what it promises and pictured on one sheet in about a minute (`make-city.mjs`), beside today's way (`pairs.py`), and whether a changed planner still gives the same chalk city (`alike.mjs`): `docs/work/make-a-city.md` |
| `kit-bench/` | a building's pictures without Unity: its recipe drawn by the kit's own shader on a software Vulkan driver, four sides, a corner and its variations |
| `atlas/` | the world's chart in a browser |
| `erosion-page/` | the erosion page (#1770): an island worn by thousands of years, a storm along its stream, a bank kept or forsaken, run by the game's own C#; `make.mjs`, `look.mjs` (pictures), `windows.mjs` |
| `paper-table/` | a paper prototype on a table in the browser, for friends who play in a call: P16, a new home, and P2's sun board |
| `loop/` | the loop prototype, played by the computer and by hand |
| `nature/` | the field guide's page |
| `city/` | a great city's paper map: its island exported (`city/plan-export.mjs`, C131), the planner (`city/planner.html`, C132) and its pictures |
| `sound/` | the game's sounds with no Unity: rendered to WAVs from the game's own recipes, pictured (pitch against time) and measured, and set beside real recordings (T179) |
| `dark-by-ear/` | the listening page of the way into the cave city: the rock asked what it gives back (.NET), the score, the page, and its measuring with no ears (brief 320) |
| `deep-by-ear/` | the city under the sea by ear: its page, its sounds, what is measured of them (`docs/design/cities/deep/sound.md`) |
| `third-note/` | humming back to the people under the sea: its page, its sounds, what is measured of them (`docs/design/cities/deep/third-note.md`) |
| `reef-people/` | the people of the city under the sea: made from our own figure by sums, their skin, moves and page (`docs/design/studies/reef-people/`) |
| `telemetry/` | what agent work cost, as commit trailers |
| `analyzers/` | the game's own Roslyn analyzers, the lint's rules held by Unity's compiler (R17) |
