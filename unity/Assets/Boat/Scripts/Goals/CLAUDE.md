# Goals: deeds, asks, coins (D25)

The gameplay loop's rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and
tested there (`core/Tests/GoalsTests.cs`). It uses only the `world` module (`Seeded`); nothing in the game uses it
yet. The study behind it: `docs/design/studies/gameplay-loop-2026-11-23.md`.

## Its face

- **`Deed`** (`DeedKind`): what the game tells it. `Deed.Anywhere`, `Deed.AtSea`; places are ints (an island's
  square, `IslandRecipe.Key(i, j)`, is what the tool uses; the game may use its own ids). Times are seconds of play (the world's clock, `GameClock.World`; K17).
- **`Ask`**, **`AskStep`**, **`Reward`**, **`AskState`**: an ask moves only on `Ask.Take(deed)` while `Taken`; steps
  in order wait their turn; a deed past `until` fails it (`Lapse(now)` too).
- **`AskBoard.For(seed, place, day, world, slots, pace)`**: three asks of different kinds, the same for the same arguments;
  `day` is the game's day (20 minutes of play: `AskPace.dayMinutes`), its asks offered at `day * DaySeconds`.
  **`IAskWorld`** is what an archetype may know: places near, sighted, charted, and each place's goods, fish,
  beasts, wrecks, distances. The game implements it; `core/Islands/MadeSea.cs` does from the island maker.
- **`AskPace`** (K17, the user's ruling of 2026-11-25; `AskPace.Default`, every number a field): a job pays
  `Pays(km)`, the minutes the slowest boat that can sail it takes (`SlowestThatCan`: the raft to `raftReachKm` 8, the
  canoe to `canoeReachKm` 25, else the ship; 1.7, 2.6 and 4.8 m/s) at `bronzeAMinute` 1, and the ship's work at
  `farRate` 4 times that; a ferry's deadline its crossing `ferryTimes` (2) over in that boat and `ferrySpareMinutes`
  (10) more, a race's there and back `raceTimes` (1.15), a feast's the fish's own keeping (`Goods.KeepsSeconds`). Each
  kind pays its share of the trip as before (one way, twice, half). `dotnet run --project core/Islands -c Release --
  pace 1` prints ten of home's asks with their deadlines and pay.
- **`Archetype`** and its kinds in `Archetypes.cs` (`FetchAsk` ... `StormAsk`): a new kind is a class and a row in
  `Archetype.All`. Return null when the world gives nothing to ask.
- **`Journal`**: `Take`, `Record(deed)` (keeps every deed, for the save and lockstep), `Lapse`, `Claim` (pays once,
  only at the asker's place), `Standing(place)`.
- **`Hoard`** (`Purse`, `Strongbox`, `Chest`): all-or-nothing moves; `WashedUp()` takes half a purse and returns what
  was lost (to strew on the beach); `Sunk()` empties a strongbox into the wreck's.
- **`Coins`**: bronze, silver, gold (1, 10, 100 bronze); every sum is an int of bronze; `Coins.Say(sum)`.
- **`Goods`**: value, weight, spoiling minutes of play (`spoilsAfterMinutes`: fresh fish `FreshFishMinutes`, 90; glow moss
  270, lantern caps 180; K17), `Spoiled(id, gotAt, now)`; an unlisted good is worth `Goods.Default`.
- **`Stall`**: `Pays`, `AsksFor`, `Sell`, `Buy`; local goods at `Plenty`, others up to `Wanted` by the seed; a glut
  of `GlutStep` a unit, halving each day.
- **`Shipyard`** and **`ShipPrice`** (D34, K17: the ship ordered at the nearest great city, not built at home):
  `new Shipyard(cityPlace)`; `Lacks(at, journal, coins, goods)` says what is missing (at the city, standing 5 there, 6
  gold, 10 timber, 6 resin, 3 woven sails) or null; `Order` takes it all or nothing; `Launch(at, now)` at the city once
  `buildMinutes` (20) of play have passed.
- **`Crewing`** and **`Hireling`**: `ForHire(seed, place, day, slot)`, `Hire`, `PayDay(strongbox, now)` returns
  who left.

## Rules

- Nothing here reads the clock, the scene or another module: it is told deeds and times.
- No randomness: anything that differs comes from `Seeded` with the place, the day and a slot.
- **What play must call (nothing does yet):** `AskBoard.For` with the game's day (`PaceSettings.Days(world)` floored)
  and an `IAskWorld`; `Journal.Record` with each deed and `Lapse(GameClock.World)` now and then; `Goods.Spoiled` with
  the world's clock when a fish is sold or given; one `Shipyard` for the nearest great city (`HomeLane.Of(seed)` is
  where it is; its place id is the game's), `Order` from the city's yard with the strongbox or purse and the hold.
- `Stall`'s glut and `Hireling`'s wages still count a day as `Stall.Day`, 86,400 s (24 hours of play): not ruled on.
- Not saved yet: a save will need the journal's asks and deeds and the hoards (`../Save/CLAUDE.md` for how a field
  is added).

Checks: `dotnet test core --filter "FullyQualifiedName~GoalsTests|FullyQualifiedName~LoopPaceTests"`; `dotnet run --project core/Islands -c Release -- asks 1 5`.
