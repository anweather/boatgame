# The chance moments (`Boat.Chances`)

The rare exception to "almost no chance" (D23): the one book that begins and settles them, and the kinds that are the world's own (#1788, out of
the base). The bite is life's, the bolt on the mast the boats'; they ask the book.

- **Faces:** `FreakWaves.Running` and `RaiseAgain` (#1582: the meteors' module fills them, the menu saves and loads through them).
- **May reference:** `Boat.World`, nothing else.
- **Shaders:** none.
- **Tests:** `core/Tests.Chances/`, and `core/Tests.Save/` for what the save holds.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, the lint, `node tools/make/compile.mjs`.
- **Files:** `ChanceBook` (at most one waiting, none within `Gap` of the last), `ChanceMoment` (what travels between players and into the save), `ChancesInPlay` (the game's one book; the host settles), `FreakWaves` (the great
  storm's wave at a boat), `HeldGlow` (#1343), `ChanceBag` (below).
- **The chance moments from a bag (experiment #1341, off by default):** `-chance-bag` (`ChanceBag`) raises each kind's odds
  after every sign that passed harmless, from a lower start held to today's strikes; the book counts them
  (`ChanceBook.Harmless`): the bite's in `ChanceShared.bitesHarmless`, sent with the chance message and saved (version 31),
  ready to turn on; the other kinds' are the book's own. Off, every draw is today's (`core/Tests.Save/ChanceBagTests.cs`). The answer:
  `docs/research/experiments/1341-chance-signs/README.md`.
