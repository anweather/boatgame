# CLAUDE.md

A co-op exploring and sailing game in Unity (see `README.md`). We are in the
prototype phase (paper, and the U1 sailing test in `unity/`): before building
something, check `docs/PROTOTYPES.md` for whether a paper prototype should
answer the question first.

- **No chance** (D2): no dice, no shuffled decks, no random rolls. Anything
  unknown is fixed by the map or the world's seed and only *hidden*. Every
  danger has a sign the player can learn to read.
- **No combat** (D5): dangers are read, avoided, outwitted or escaped.
- **Few actions** (D7): move, look, jump and two hands; what a hand holds
  decides what it does. Don't add a button for a new job.
- **Words:** use the words in `docs/GLOSSARY.md`; add one there before
  naming a new idea.
- **Decisions are ADRs:** `docs/DECISIONS.md` is the index, one file per
  decision in `docs/adr/`.
- **Unity infrastructure comes from `anweather/5e-compatible-game`** (D1):
  multiplayer, voice, the Velopack updater, the release tooling, the sea
  shader, probes and scene builders. It's a starting point, not a rule: copy
  what's good for this game, rework or replace what isn't, and don't add a
  dependency on that repo.
- Line endings are LF.
