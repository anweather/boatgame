# CLAUDE.md

A co-op exploring and sailing game in Unity (see `README.md`). We are in the
paper prototype phase: before building something, check `docs/PROTOTYPES.md`
for whether a paper prototype should answer the question first.

- **No chance** (D2): no dice, no shuffled decks, no random rolls. Anything
  unknown is fixed by the map or the world's seed and only *hidden*. Every
  danger has a sign the player can learn to read.
- **Words:** use the words in `docs/GLOSSARY.md`; add one there before
  naming a new idea.
- **Decisions are ADRs:** `docs/DECISIONS.md` is the index, one file per
  decision in `docs/adr/`.
- **Unity infrastructure comes from `anweather/5e-compatible-game`** (D1):
  multiplayer, voice, the Velopack updater, the release tooling, the sea
  shader, probes and scene builders. Copy and adapt; don't add a dependency
  on that repo.
- **The water and boats live in the engine-free core** (D4): `core/Sea/`
  (netstandard2.1, C# 9, no dependencies), every number in `rules/*.json`.
  Change a number in the rules, not in code. A change to how the water or a
  boat behaves comes with a scenario or test in `core/Sea.Tests` and the
  measured table in `docs/design/water-and-boats.md` updated
  (`dotnet test core/Sea.sln`; `dotnet run --project core/Sea.Runner -- all`).
- Line endings are LF.
