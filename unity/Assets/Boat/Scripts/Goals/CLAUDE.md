# Goals: deeds, asks, coins (D25)

The gameplay loop's rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and
tested there (`core/Tests/GoalsTests.cs`, `core/Tests/EconomyTests.cs`). It uses only the `world` module (`Seeded`); nothing in the game uses it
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
- **`Crewing`** and **`Hireling`**: `ForHire(seed, place, day, slot)`, `Hire`, `PayDay(strongbox, now, port)` returns
  who left; with a `port` (its chest) the wages go there, without one they leave the world (the old, open way);
  `Economy.PayWages` is the closed way (K27).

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

## Things to spend on (K27)

The owner's ruling (2026-11-25): "Give the crew things to spend on", the world staying closed. Every coin spent goes
into a settlement's chest; the goods spent are used up.

- **`Provisions`**: the boat's `stores`; `Stow` (caught, gathered), `Stock(economy, payer, place, mouths, days)` (the
  cheapest food that keeps, into the port's chest), `Eat(mouths)` a unit a mouth, what spoils first; `Low` (under
  `WarnDays` left: the warning, the stores seen low); going short weakens a sailor's pull (`strengthMilli`, a fifth a
  day to half, back as they eat), never a death; `LeaveIfHungry(hands)` at a dock after `HandsStayDaysShort`.
- **`Shipyard`** (`Harm`, `Build`, `ShipPrice`, `ShipOrderState`; K27 and K17 made one): `CostOf`, `Mend(economy, payer,
  spares, place, harm, size)`: goods (the crew's spares, the rest bought from the port) and `HoursFor` x `AnHour` into
  the port's chest, at a port with a boatwright; `CostOfCanoe`, `BuildCanoe` the canoe (any such port, 30 coins, 2
  timber, 5 resin). The ship and a second one after her (D34; the owner's ruling, 2026-11-25: ordered at the nearest
  great city, not built at home): `new Shipyard(cityPlace)`; `Lacks(at, journal, coins, goods)` says what is missing
  (at the city, standing 5 there, 6 gold = 600 bronze, 10 timber, 6 resin, 3 woven sails) or null; `Order(at, journal,
  coins, goods, now)` takes it all or nothing from the goods in hand, the coins into the yard's `chest`;
  `Order(economy, at, journal, payer, kit, now)` is the closed economy's way: what the kit lacks is bought at the city
  (a woven sail as `clothASail`, 3, sailcloth: 12 flax either way), the coins into the city's chest;
  `Launch(at, now)` at the city once `buildMinutes` (20, one game day) of play have passed; one ship building at a
  time.
- **`Economy.PayWages(hands, strongbox, place, now)`**: the hired hands' wages into the port's chest, and who left.
- **`VillageWorks`** (`VillageWork`, `WorkPlan`, `Ladder`): a settlement's `works`; `PayIn`, `GiveIn`, `Raise` when the next
  rung is paid, each after the one below. The smokehouse (`Smoke` in the day), the loom house (`LoomTimes`), the
  signal fire (the game's), the longhouse (`Settlement.Grow`), the shipwright's shed (`ShedDivides`) and the dredged
  quay (a lane to `quayLaneTo`, its trade ship fitted out from the village's chest).
- **Two shortages mended:** timber is used at `Market.TimberUsedMilli` (20, a fiftieth of a log a person a day; it was
  100, and the world had none by day 40), and weavers leave `Economy.WeaversLeaveDays` of flax (`weaversLeaveDays` on
  an economy; 0 is K22's way, when the world had no flax by day 10). `Market.Wants` is a setting: `UsesWith(milli)`.

`EconomyTests.TheCrewSpendsAndTheWorldKeepsItsCoins` prints the hundred days before (K22's crew and rules), mended
only, and after (the crew that spends, on K27's rules): the crew's share of the coins, each chest, timber and flax
every ten days, what was spent on, and the day each boat and work was bought.

## The economy holds steady (K28)

With K17's pay (a job pays by its minutes) the test's crew, which does a job of hours in a game day, ended a hundred
days with 62% of the coins and asks paid 14,819 short: the asks and the crew's trade drained the chests that paid
most (the downs, the harbour) and nothing stopped them. Two rules mend it; two more answer the owner's open questions.
Every number is a field on the `Economy` (or the work, or the boat's `Wear`); 0 is K27's way.

- **A chest's reserve** (`reserveMilli`, 750): `Reserve(s)` is that share of the coins its people started with,
  `Spare(s)` what it holds above. A settlement buys from a crew (`Sell`) and from a trade ship (`Trader.Sail`'s
  `toKeeps`) only with its spare.
- **Asks within means** (`askShareMilli`, 200; `InKindGoods`, 3): `Offer(ask)` before the board shows it cuts its coins
  to that share of the giver's spare and pays the rest in the giver's own goods that keep, beyond a week of its need,
  at their worth; it returns what neither could cover (not offered). `Claim` pays it as before.
- **Upkeep** (the owner's question, built as recommended): a built work owes `upkeepMilli` (10) of its coins a day
  (`VillageWorks.Wear` in the day, `KeepUp` into the village's chest) and stands idle past `idleAfterDays` (5) owed
  (`Working`, `Settlement.Has`); a boat's `Wear` owes `hoursADay` (1) shipwright's hour a size a day, paid by `Mend` at
  a port with boatwrights, and every `holeAfterDays` (6) unkept opens a hole.
- **Orders** (the owner's question, the research's "every chest spends what it doesn't need"): a chest above
  `richMilli` (1000) of its start spends the rest each day, `Orders(buyer, seller)` along each lane before its ship
  sails: up to a cargo of what it lacks most, at the seller's price, into the seller's chest.
- **`Ledger`** (`economy.ledger`): every coin a known hoard moves, by who paid, who was paid and `why` (set by the
  caller, or given to `MoveCoins`); `Flows()`, `Between`. A hoard the book does not know reads "lying where it fell".

`EconomyTests.TheEconomyHoldsSteady` runs a hundred and three hundred days and holds the targets (the crew's share a
tenth to a third and not climbing, no chest under a tenth of its start over ten days running nor over half the
world, asks paid short under a tenth of what was offered, the canoe in 2 to 4 hours and the ship ordered in 6 to 10),
printing the chests and who paid whom; `EachRuleOfK28AndWhatTheWorldIsWithoutIt` takes each rule out alone.

## Rules

- Nothing here reads the clock, the scene or another module: it is told deeds and times.
- No randomness: anything that differs comes from `Seeded` with the place, the day and a slot.
- **What play must call (nothing does yet):** `AskBoard.For` with the game's day (`PaceSettings.Days(world)` floored)
  and an `IAskWorld`; `Journal.Record` with each deed and `Lapse(GameClock.World)` now and then; `Goods.Spoiled` with
  the world's clock when a fish is sold or given; one `Shipyard` for the nearest great city (`HomeLane.Of(seed)` is
  where it is; its place id is the game's), `Order` from the city's yard with the strongbox or purse and the hold.
- **One clock** (the owner's ruling, 2026-11-25; `GameDay`, in the world module): every time here is seconds of play;
  a game day is `GameDay.Minutes`, 20 minutes of play: a board's day (`AskPace.dayMinutes`), the economy's step
  (`Economy.Day`), `Stall.Day` (the glut's halving, a hireling's day of wages), a day of provisions. Spoiling is minutes
  of play (`Goods.spoilsAfterMinutes`; a fresh fish `GameDay.FreshFishMinutes`, 90); a stock counted by the day loses
  each day the share a day is of its keeping (`Goods.LeftAfterADay`: a fish two ninths a day).
- Not saved yet: a save will need the journal's asks and deeds and the hoards (`../Save/CLAUDE.md` for how a field
  is added).

Checks: `dotnet test core --filter "FullyQualifiedName~GoalsTests|FullyQualifiedName~EconomyTests|FullyQualifiedName~LoopPaceTests"` (`EconomyTests.AHundredDaysOfFiveSettlementsKeepEveryCoin`
prints the hundred days' table); `dotnet run --project core/Islands -c Release -- asks 1 5`.
