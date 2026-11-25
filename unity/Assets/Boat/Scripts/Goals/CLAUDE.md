# Goals: deeds, asks, coins (D25)

The gameplay loop's rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and
tested there (`core/Tests/GoalsTests.cs`, `core/Tests/EconomyTests.cs`). It uses only the `world` module (`Seeded`); nothing in the game uses it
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
- **`Crewing`** and **`Hireling`**: `ForHire(seed, place, day, slot)`, `Hire`, `PayDay(strongbox, now, port)` returns
  who left; with a `port` (its chest) the wages go there, without one they leave the world (the old, open way).

## The closed economy (K22)

Every coin is in a settlement's chest, a trade ship's strongbox, a hoard lying where it fell (`Economy.Lies`), or a
crew's hoards, and is only moved: `Economy.Coins(crew's hoards)` is the same at every step.

- **`Settlement`** (`SettlementKind`, `Job`): `Settlement.Make(seed, place, kind, goods, fish)` sizes its people by
  its kind from the seed (`PeopleOf`), shares them into jobs by fixed shares (`JobsOf`, largest remainder), sorts its
  goods into fish, crops (`Goods.Food`) and wares, and fills its `chest` (coins `CoinsEach` a person, and its stock).
- **`Market`**: `Price`, `AsksFor` (what the next unit costs), `Pays` (what the next unit sold fetches), `PriceAt`:
  worth x (a week's need / stock)^1.5, between a quarter and four times the worth, in integers.
- **`Economy`**: `Add`, `Lane(a, b)` (a `Trader`), `Day()` (each settlement by place: spoil, make, weave, eat, use,
  drop the surplus; then each trade ship both ways), `Sell`, `Buy`, `CostOf`, `Claim(journal, ask, at, into)` (from
  the giver's chest, what it can), `Spend` (a crew's coins into a port's chest), `CutOff(place)`, `Coins`.
- **`Trader`**: buys the good with the widest gap, up to `Cargo` a day each way, and spends what it holds above
  `Float` in the port it sold in.
- `Journal.Claim(ask, at, into, giversChest)` is the closed claim; the old `Claim(ask, at, into)` and `Stall` still
  make coins from nothing and are for the game to retire once it uses the economy.

## Rules

- Nothing here reads the clock, the scene or another module: it is told deeds and times.
- No randomness: anything that differs comes from `Seeded` with the place, the day and a slot.
- Not saved yet: a save will need the journal's asks and deeds and the hoards (`../Save/CLAUDE.md` for how a field
  is added).

Checks: `dotnet test core --filter "FullyQualifiedName~GoalsTests|FullyQualifiedName~EconomyTests"` (`EconomyTests.AHundredDaysOfFiveSettlementsKeepEveryCoin`
prints the hundred days' table); `dotnet run --project core/Islands -c Release -- asks 1 5`.
