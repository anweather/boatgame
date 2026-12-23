# Home's asks in play (#1554, D25)

## As a module (R25)

- **Is:** `Boat.Asks`: the one class play calls for home's ask board, its text and what a token shows, as plain C#. Not the rules
  themselves (`../Goals/`), not the board, the mat and the hands in Unity (#1560, `Drawn/`), not who gives an ask (`../Talk/`).
- **Faces:** none filled by the game; the land hands in where flax grows (`AskPlaces.Of`'s function). **May reference:**
  `Boat.World`, `Boat.LandPlan` (where the islands are), `Boat.Goals`, `Boat.Chart` (what is sighted), `Boat.Kit` (the
  token's parts), `Boat.Materials` (`KitLook`, the parts' looks).
- **Shaders:** none. **Tests:** `core/Tests.Asks/` (4 files). **Scene part:** none.
- **Prove a change:** `dotnet test core/Tests.Asks core/Tests.Goals`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`;
  `dotnet run --project core/Islands -c Release -- home-board <folder> [seed] [days]` for the boards as a table and the tokens
  on a sheet, close up and as seen at 3 m.
- Doc: this file; the rules in `../Goals/CLAUDE.md`; the sheet in `docs/design/studies/home-board-1554/`.

## Its face

- **`AskPlaces.Of(seed, flaxGrows, reachKm)`**: the places by number: home 1 (as on the chart), the wreck cay 2, the forest island 3, the
  valley isle 4 (12.25 km off, so past the reach today), any other its square's key (`SquareKey`, the same number as the
  island maker's `IslandRecipe.Key`). The game hands in `p => Flax.Stands(p).Count > 0`.
- **`HomeSea`** (`IAskWorld`): those of the handed places within 8 km. Only home is peopled. `Sighted` and `Charted` read the
  crew's chart if one is handed in (none of today's kinds asks them).
- **`CrewAsks`**, one a crew, on the host: `Advance(world)` (true when anything changed), `board` and `Hanging()`,
  `Take(ask, player, now)`, `GiveUp(ask)`, `Tell(deed)` (how many of the thing it took: the rest just lies there),
  `Collect(ask, player)` (the coins paid, -1 if it pays nothing), `Purse(player)`, `TakerOf`, `Find(id)`, `Tokens(now)`, `Coins`
  (every coin there is, the same at every step). A player is the save's own id for them, a string (`CrewPlace.id`).
- **`AsksSaved`**: `Write`, `Into`, `Parse` (`Read`, `Empty`, `Newer`, `WillNotRead`), version 1. About 1.4 KB.
- **`AskToken`**: the numbers, `parts` (kit parts) and `discs` (each a part and its `CoinMetal`; draw it in `ColourOf`, the kit
  having no look for metal). It hangs from the origin, its face to +z, about 14 by 22 cm.

## Gotchas

- **The giving is the whole ask.** The goals' gather and catch are two steps in order (Got five, then Gave five), so a nut laid
  before the fifth was picked counted for nothing, and two hands carry two. `CrewAsks` drops the getting: only Gave at
  home counts. Got and Caught may still be told; nothing here waits for them.
- **Whether a fish is still fresh is the teller's to say** (`Goods.Spoiled`): tell no Gave for a spoiled one.
- **A thing is counted once**, for the ask soonest due, then the oldest. `Journal.Record` counts it for every ask that wants it, so
  play calls `Tell`, never `journal.Record`.
- **What home has promised is kept back** when a board is laid, so every ask held is paid whole; a crew that takes asks and leaves
  them undone sees fewer new ones until it gives some up.
- **The day turns at the world's clock's whole days** (`GameDay`, 20 minutes from its zero), not at the sky's midnight
  (`PaceSettings.Days` adds the start hour).
- A crew that begins on a later day (an older save) begins with that day's board; the days before are not run.
- A settled ask is put away as the day turns: its standing stays (`Journal.standings`), it and the deeds go, so the text does
  not grow.
- **Home's board does not look at home's stock** (#1642): the rule that a place asks for nothing its own stall sells
  (`AskTerms.stock`) is not handed in here, since home has no stall yet and its first week's resin and flax would keep
  every fetch off the board. The stall's task (#1564) hands in what the stall has for sale.
- **Home runs out of spare coins** in 14 to 16 game days if a crew does all it can without a voyage, 7 to 10 if it does every
  ask, spending nothing (seeds 1 to 5): the stall (#1564) brings them back. `ReserveMilli` (250) is for until then.
