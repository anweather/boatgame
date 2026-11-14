# Boat Game (working title)

A co-op exploring game in Unity. Explore a small island, build a boat, and
sail a long way to a new island you have to chart yourself. The vibe is
Valheim's (moody weather, building, friends together), but the game is about
boats, the sea and mapping rather than fighting.

There is **no chance** in the game: the sea, the weather and the islands are
fixed by the map and the world's seed. The danger is what you haven't seen
yet, and whether your boat is good enough for it (D2).

We are in the **paper prototype** phase, with the **water and boat core**
built and tested outside Unity (`core/`, `docs/design/water-and-boats.md`).
Nothing is built in Unity yet.

| Read | For |
|---|---|
| `docs/IDEAS.md` | The game: the water, boats, risk, charting, multiplayer |
| `docs/PROTOTYPES.md` | What to prototype, in what order, and what each one answers |
| `docs/paper/` | Rules for the three paper prototypes, ready to play |
| `docs/design/water-and-boats.md` | How the sea and the boats work: the model, the numbers, what each boat does |
| `rules/` | The sea and the boats as data (`sea.json`, `boats.json`) |
| `core/` | The engine-free C# core (`Sea`), its tests and a scenario runner |
| `docs/DECISIONS.md` | Decisions (ADRs in `docs/adr/`) |
| `docs/GLOSSARY.md` | The words we use |

## Commands

```sh
dotnet test core/Sea.sln                                 # the core's tests (about 3 minutes)
dotnet run --project core/Sea.Runner -- all              # every scenario, every boat
dotnet run --project core/Sea.Runner -- weather dugout   # one scenario, one boat
```
