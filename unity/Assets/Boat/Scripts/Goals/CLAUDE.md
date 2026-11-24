# Goals: deeds, asks, coins (D25)

The gameplay loop's rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and
tested there (`core/Tests/GoalsTests.cs`). It uses only the `world` module (`Seeded`); nothing in the game uses it
yet. The study behind it: `docs/design/studies/gameplay-loop-2026-11-23.md`.

## Its face

- **`Deed`** (`DeedKind`): what the game tells it. `Deed.Anywhere`, `Deed.AtSea`; places are ints (an island's
  square, `IslandRecipe.Key(i, j)`, is what the tool uses; the game may use its own ids). Times are game seconds.
- **`Ask`**, **`AskStep`**, **`Reward`**, **`AskState`**: an ask moves only on `Ask.Take(deed)` while `Taken`; steps
  in order wait their turn; a deed past `until` fails it (`Lapse(now)` too).
- **`AskBoard.For(seed, place, day, world)`**: three asks of different kinds, the same for the same arguments.
  **`IAskWorld`** is what an archetype may know: places near, sighted, charted, and each place's goods, fish,
  beasts, wrecks, distances. The game implements it; `core/Islands/MadeSea.cs` does from the island maker.
- **`Archetype`** and its kinds in `Archetypes.cs` (`FetchAsk` ... `StormAsk`): a new kind is a class and a row in
  `Archetype.All`. Return null when the world gives nothing to ask.
- **`Journal`**: `Take`, `Record(deed)` (keeps every deed, for the save and lockstep), `Lapse`, `Claim` (pays once,
  only at the asker's place), `Standing(place)`.
- **`Hoard`** (`Purse`, `Strongbox`, `Chest`): all-or-nothing moves; `WashedUp()` takes half a purse and returns what
  was lost (to strew on the beach); `Sunk()` empties a strongbox into the wreck's.
- **`Coins`**: bronze, silver, gold (1, 10, 100 bronze); every sum is an int of bronze; `Coins.Say(sum)`.
- **`Goods`**: value, weight, spoiling hours; an unlisted good is worth `Goods.Default`.
- **`Stall`**: `Pays`, `AsksFor`, `Sell`, `Buy`; local goods at `Plenty`, others up to `Wanted` by the seed; a glut
  of `GlutStep` a unit, halving each day.
- **`Crewing`** and **`Hireling`**: `ForHire(seed, place, day, slot)`, `Hire`, `PayDay(strongbox, now)` returns
  who left.

## Rules

- Nothing here reads the clock, the scene or another module: it is told deeds and times.
- No randomness: anything that differs comes from `Seeded` with the place, the day and a slot.
- Not saved yet: a save will need the journal's asks and deeds and the hoards (`../Save/CLAUDE.md` for how a field
  is added).

Checks: `dotnet test core --filter GoalsTests`; `dotnet run --project core/Islands -c Release -- asks 1 5`.
