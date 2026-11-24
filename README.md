# Boat Game (working title)

A co-op exploring game in Unity. Build boats from what your village makes of
the things you bring home, sail a long way to new islands you chart
yourself, and follow the verses of an old song toward an island no one has
seen in generations. The vibe is Valheim's (moody weather, building, friends
together), but the game is about boats, the sea and mapping, and there is no
combat (D5).

There is **no chance** in the game: the sea, the weather and the islands are
fixed by the map and the world's seed. The danger is what you haven't seen
yet, and whether your boat is good enough for it (D2).

There is an **alpha** in `unity/` (0.0.5 built, 0.0.4 released): it begins
wrecked on a small island, the raft is built by hand from what washed up, and
it is sailed to a village's smoke, by one player or two together with their
voices. Nothing yet happens after arriving. Where it goes next is
`docs/work/ROADMAP.md`; the paper prototypes (`docs/design/PROTOTYPES.md`) guard the parts
not built.

| Read | For |
|---|---|
| `docs/README.md` | The map of the docs: a line a file or folder |
| `docs/design/IDEAS.md` | The game: the water, boats, risk, charting, multiplayer |
| `docs/work/ROADMAP.md` | Where it is going, in milestones, and the questions still open |
| GitHub's issues | Every task, its state and its write-up (`node tools/work/backlog.mjs next`); `docs/work/how-we-work.md` how a task is worked |
| `docs/work/HANDOFF.md` | Where the work stands now |
| `docs/design/PROTOTYPES.md` | What to prototype, in what order, and what each one answers |
| `docs/design/paper/` | Rules for the three paper prototypes, ready to play |
| `docs/design/research_notes/sea-core/` | The first sea and boats model, with its rules as data (`rules/sea.json`, `boats.json`) |
| `core/` | The engine-free C# core (`Sea`), its tests and a scenario runner |
| `docs/design/DECISIONS.md` | Decisions (ADRs in `docs/design/adr/`) |
| `docs/design/GLOSSARY.md` | The words we use |
| `unity/CLAUDE.md` | The Unity project's map: where things are, and the topic files in `unity/docs/` |
