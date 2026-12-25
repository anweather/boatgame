# Boat Game (working title)

A co-op game of boats, the sea and finding your way, in Unity 6 (URP). You begin wrecked on a small island, build a raft
by hand from what washed up and sail to a village's smoke; from there a canoe is built from the forest island's timber,
a three-masted ship is sailed from her wheel and rowed from her oars, and the island maker's islands and great cities
(the bone city first) lie across a sea whose weather, waves and islands come from the world's seed and one clock. One
player or several together, with their voices placed in the world.

Almost nothing is left to chance (D2, D23): what you don't know is hidden, not rolled, and every danger has a sign you
can learn to read. Combat is physical (D24): a thing in a hand, a hull that rams; harm shows on the body and the boat.
Few actions (D7): move, look, jump and two hands.

**Now:** alpha 0.0.13 is released (`v0.0.13-alpha`, 2026-11-27, on `main`). Work goes on in `develop`, by git flow
(D54): a task on `feature/<id>-<name>` or `bugfix/<id>-<name>` from `develop`, merged back after its checks; `main`
moves only when the user releases. Where the work stands: `docs/work/HANDOFF.md`.

## Where to start

| Read | For |
|---|---|
| `CLAUDE.md` | The rules, and where everything else is |
| `docs/work/HANDOFF.md` | Where the work stands now, then its history |
| `docs/work/how-we-work.md` | The branches, how a task is taken, built, proved and merged |
| GitHub's issues | Every task and its write-up: `node tools/work/backlog.mjs next` |
| `docs/README.md` | The map of the docs: a line a file or folder |
| `docs/work/ROADMAP.md` | The milestones |
| `docs/design/DECISIONS.md` | The decisions (ADRs in `docs/design/adr/`) |
| `docs/design/GLOSSARY.md` | The words we use |
| `unity/CLAUDE.md` | The Unity project's map, and its topic files in `unity/docs/` |
| `core/` | The game's code built and tested with .NET alone, no Unity |
| `tools/CLAUDE.md` | The tools and the checks |
| `world/` | Data made from the world for planning by hand: a great city's paper map export (`world/cities/<city>/plan/`, `tools/city/README.md`) |
