# Goals: deeds, asks, coins (D25)

## As a module (R25)

- **Is:** `Boat.Goals` (R17): deeds, asks, the board, coins and hoards, stalls, hirelings as plain C#. Not the board drawn or the people who ask (`Talk/`).
- **Faces:** `CrewSea` (what the crew has done at sea), `Archetypes`. **May reference:** `Boat.World` (its `.asmdef`, held to `tools/work/modules.txt` by the lint), `Boat.Faces`, `Boat.Climate`.
- **Shaders:** none. **Tests:** `core/Tests.Goals/`. **Scene part:** none.
- **Prove a change:** `node tools/check/picked.mjs <base> --run`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`; `dotnet run --project core/Islands -c Release -- asks|pace` for the board over days. The rest of this file is its detail and its gotchas.

The gameplay loop's rules, plain C# built in the core (`core/World/World.csproj` takes every file here) and
tested there (`core/Tests.Goals/GoalsTests.cs`, `core/Tests.Goals/EconomyTests.cs`, `core/Tests.Goals/PlayedCrewTests.cs`, `core/Tests.Goals/MarketRunTests.cs`). It uses only the `world` module (`Seeded`); in the game the talk uses it (`Talk/`: a person's asks from `Needs`, taken
and paid through `Talker`'s `Journal`, purse and town's chest) and the chart reads `AskPace`. The study behind it: `docs/design/studies/gameplay-loop-2026-11-23.md`.

## Its face

- **`Deed`** (`DeedKind`): what the game tells it. `Deed.Anywhere`, `Deed.AtSea`; places are ints (an island's
  square, `IslandRecipe.Key(i, j)`, is what the tool uses; the game may use its own ids). Times are seconds of play (the world's clock, `GameClock.World`; K17).
- **`Ask`**, **`AskStep`**, **`Reward`**, **`AskState`**: an ask moves only on `Ask.Take(deed)` while `Taken`; steps
  in order wait their turn; a deed past `until` fails it (`Lapse(now)` too). `Ask.by` is the person who gives it (K32: the talk's `AskGivers` names
  one for every ask on a board, the board being where the place's people hang their tokens).
- **`AskBoard.For(seed, place, day, world, slots, pace)`**: three asks of different kinds, the same for the same arguments;
  `day` is the game's day (20 minutes of play: `AskPace.dayMinutes`), its asks offered at `day * DaySeconds`.
  **`IAskWorld`** is what an archetype may know: places near, sighted, charted, and each place's goods, fish,
  beasts, wrecks, distances. The game implements it; `core/Islands/MadeSea.cs` does from the island maker.
- **The far cities' first signs (`-hear-of-the-cities`, `../Crossing/`):** `CitiesHeard.Of(city, where it stands, HeardSea)` gives a city's sign at home, its marks half way, and the best line in; `FarPlaces` the places the three have while each stands
  alone. `Between` what goes there by itself on the way from any shore. Move a city and its signs move: no number of a place is kept in either.
- **A shore told of (`-somebody-knows`, `../Crossing/`; why: `docs/research/second-evenings/`):** `ShoreSigns` is the table of every sign that can be
  seen, its hours, how far off it shows and its words; `Promised` picks the one to tell. `HalfWay.Meets` and `Where` say which of six small things lies half
  way and where. `KnownShores` is the crew's book of both, one text for the save and the network.
- **What a crew brings to the three far towns** (D67, brief 417; `docs/design/studies/why-one-goes-back/`): `CityWants` the rows (thing, how many, from which visit its empty place is shown, what is given),
  `CityBook` the crew's one book of it (`There` counts a visit after half a day away, `Lay`, `Due`, `Gave`), `CityBookText` its text for the save and friends, `CityMarks` what stands there on a day, `BroughtRound` one look at what
  lies in the places, `SeaTook` the wreck a hand on the bell's rim is pointed to and the strongbox given back. Places and shapes: `../Asks/BroughtPlaces`, `BroughtThings`; in play `../City/Game/FarTowns/`. Tests: `CityBookTests`, `BroughtTests`.
- **`Untold`** (S05): an `IAskWorld` with one place left out, so no board, trader or elder can name it (the new home).
- **`AskPace`** (K17, the user's ruling of 2026-11-25; `AskPace.Default`, every number a field): a job pays
  `Pays(km)`, the minutes the slowest boat that can sail it takes (`SlowestThatCan`: the raft to `raftReachKm` 8, the
  canoe to `canoeReachKm` 25, else the ship; 1.7, 2.6 and 4.8 m/s) at `bronzeAMinute` 1, and the ship's work at
  `farRate` 4 times that; a ferry's deadline its crossing `ferryTimes` (2) over in that boat and `ferrySpareMinutes`
  (10) more, a race's there and back `raceTimes` (2) over, run
  from when it is taken (`Ask.lasts`, #1641; `Ask.DueBy(now)` says when any ask would be due if taken then), a feast's the fish's own keeping (`Goods.KeepsSeconds`). Each
  kind pays its share of the trip as before (one way, twice, half). `dotnet run --project core/Islands -c Release --
  pace 1` prints ten of home's asks with their deadlines and pay.
- **`Archetype`** and its kinds in `Archetypes.cs` (`FetchAsk` ... `StormAsk`): a new kind is a class and a row in
  `Archetype.All`. Return null when the world gives nothing to ask. **What nobody can do yet is in `Archetype.Waits`**
  (#1641) and on no board: raising and hunting for every boat, sounding until the canoe, a storm ridden out until the
  ship. The task that makes one of them doable takes its row out. A hunt's beasts are the island's own (`IslandNature.Beasts`,
  #1643).
- **`Journal`**: `Take`, `Record(deed)` (keeps every deed, for the save and lockstep), `Lapse`, `Claim` (pays once,
  only at the ask's `PaysAt`: the asker's place, or for a carry or a ferry where it is delivered, K29), `Standing(place)`
  (each paid ask's `standingGot`, its standing times `standingTimes` when paid, and `standingThere` for the place a
  delivery reached, `deliveredStanding`).
- **`AskTerms`** (#1554, the last argument of `AskBoard.For`; `Economy.BoardTerms(place, boat)` makes a place's): the
  `boat` the crew has (#1641: the first three asks lie within its reach, `AskPace.ReachKm`; told no boat, any distance
  and a raft's kinds), the place's own `stock` of a good (#1642: it fetches nothing it has more than
  `Trader.LeavesStock` of, as its stall would sell it), only these `kinds`, `mostEach` of a thing (`mostOf` a kind), and
  `sends` (the places its asks may send anybody to) and `ways` (how many times over the way there is paid; both `NextShore`'s, `../Asks/`), and
  `covers`: an ask its giver cannot pay is made again for one fewer, until it can or is not offered. `Economy.paysInKind`
  false: coins alone. `Journal.GiveUp`, and `PutAway` (a settled ask goes, its standing kept in `standings`).
- **`Hoard`** (`Purse`, `Strongbox`, `Chest`): all-or-nothing moves; `WashedUp()` takes half a purse and returns what
  was lost (to strew on the beach); `Sunk()` empties a strongbox into the wreck's.
- **`Coins`**: bronze, silver, gold (1, 10, 100 bronze); every sum is an int of bronze; `Coins.Say(sum)`.
- **`Goods`**: value, weight, spoiling minutes of play (`spoilsAfterMinutes`: fresh fish `FreshFishMinutes`, 90; glow moss
  270, lantern caps 180; K17), `Spoiled(id, gotAt, now)`; an unlisted good is worth `Goods.Default`.
- **`Stall`** (the older one, which makes coins from nothing; home's in play is `HomeStall`, `../Asks/`): `Pays`, `AsksFor`, `Sell`, `Buy`; local goods at `Plenty`, others up to `Wanted` by the seed; a glut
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
  K35 (the owner's answers): a city 180 to 450 people (the plan's count); a village one or two a hut. The economy
  still counts a village as before (`CountOf`, `Counted`: a village 36 to 48, a small village 14 to 24, by the same
  seeded draw), and that count is what it makes, eats, uses, keeps and starts with (`StartCoins`, the reserve and the
  rich mark from it) and what its jobs are shared over; its people (`PeopleOf`) are the count over `CountsTimes` (a
  village 4, a small village 2, else 1): a village 9 to 12, a small village 7 to 12. The home village (C149, the user's approved plan) holds its plan's 24 people in nine homes (`Settlement.Home`, `HomeVillagePeople`), counted as before (`CountOf`, so its coins, stock and jobs are as they were; `EconomyTests.TheHomeVillageHoldsItsPlansPeopleAndIsCountedAsBefore`, and `HomeVillageTests` holds the plan's households to it). So the
  villages trade exactly as before and the first days play as before; the longhouse brings `LonghouseRoom` 3 people (12
  counted, as before). `new Settlement(place, kind, people, ...)` counts `people x CountsTimes`.
- **The near village** (`Settlement.Near`, #1571, D61): a small village of its plan's 12 people, salt and flax to spare, mullet to
  eat, no coconut, salted fish or resin, and `weaves` false (its people weave none, so the flax stays). A raft's load is priced
  2.7 to 4.6 times home's there and 1.5 or more back, but its chest pays only 36 to 120 coins of one
  (`NearVillageTradeTests`); `EconomyTests.TheEconomyHoldsSteadyWithTheNearVillageInIt` runs the hundred and three hundred
  days with it. In a world of the two villages alone a raft's trade dries up after four or five trips.
- **`Market`**: `Price`, `AsksFor` (what the next unit costs), `Pays` (what the next unit sold fetches), `PriceAt`:
  worth x (a week's need / stock)^1.5, between a quarter and four times the worth, in integers.
- **`Economy`**: `Add`, `Lane(a, b)` (a `Trader`), `Day()` (each settlement by place: spoil, make, weave, eat, use,
  drop the surplus; then each trade ship both ways), `Sell`, `Buy`, `CostOf`, `Claim(journal, ask, at, into)` (from
  the giver's chest, what it can), `Spend` (a crew's coins into a port's chest), `CutOff(place)`, `Coins`.
- **`Trader`**: buys the good with the widest gap, up to `Cargo` a day each way, and spends what it holds above
  `Float` in the port it sold in. `Bought(at, byDay, out cargo)` is what it last bought there by that day.
- **`TradeCargo.Of(seed, economy, from, to, sailedOnDay, goods)`** (#1558): the good and count a ship on a sea lane
  carries: the lane's `Trader`'s last buy by the day she sailed, or a seeded one of the port's goods with no economy.
- `Journal.Claim(ask, at, into, giversChest)` is the closed claim; the old `Claim(ask, at, into)` and `Stall` still
  make coins from nothing and are for the game to retire once it uses the economy.

## Ice sold by the warmth (W24, D57)

`IceTrade`: ice is a good in units of 20 kg (`Goods`, worth 2). A settlement pays for it by `iceHeatMilli`, which the game sets once from where it lies
(`IceTrade.HeatMilli(place)`: 0 where the day's mean is 15 degrees or less, 1000 at home, 2000 on the sand coast; unset it buys none).
`IceTrade.Sell(economy, place, stack, into)` weighs a stack and sells what the chest can spare for, the rest staying aboard; the glut is the
market's own (`IceTrade.UsedMilli` a person a day). In the core's world 2 t fetch 663 bronze at a city as warm as home, 1,327 on the coast. Straw and
sawdust are goods too (worth 1), but no island gives them yet. A barter village does not take ice. `Provisions.Eat(mouths, iceKg)` keeps the food on ice longer
(`IceKeeps`). `core/Tests.Goals/IceTradeTests.cs`.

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
  great city, not built at home): `new Shipyard(city)`; `Lacks(at, journal, coins, goods)` says what is missing
  (at the city, standing 5 there, 8 gold = 800 bronze, 10 timber, 6 resin, 3 woven sails) or null; `Order(at, journal,
  coins, goods, now)` takes it all or nothing from the goods in hand, the coins into the yard's `chest`;
  `Order(economy, at, journal, payer, kit, now)` is the closed economy's way (#1654): the yard sells what the kit lacks at its worth
  (`ShipPrice.yardWorthMilli`, 1000; a woven sail as `clothASail`, 3, sailcloth) from its own store, which is for ships only and
  never runs out, so the city's market and its prices are as they were; all the coins go into the city's chest. `Quote(...)` is
  what she costs line by line (`YardQuote`, `YardLine`): each good, how many the crew brings (`own`), how many the yard sells,
  `Saved`, `Total`, `Open`, and `Said()`, the yard's words. Tests: `YardQuoteTests`.
  `Launch(at, now)` at the city once `buildMinutes` (20, one game day) of play have passed; one ship building at a
  time.
- **What the village sells for the raft** (#1656, `RaftThings`, `RaftFit`): the **cargo rack** (60 bronze; she holds 420 kg, not
  `CrewPace.raftKg` 150) and the **raft shelter** with its water cask (90 bronze and 6 flax; hops of 14 km, not `AskPace.raftReachKm`
  8), once each, after `AfterStanding` (2) standing at home. `RaftFit.HoldKg`, `ReachKm`. The boards' own reach and pay stay a bare
  raft's on purpose: a job past 8 km goes on paying a canoe's rate. `PlayedCrew` buys neither. Tests: `RaftThingsTests`.
- **`SlipDays(paidAt, now)`** (#1655): the same count as `Shipyard.Standing` and `Rising`, from when the pieces were paid alone, so the ship's own story is enough to draw her.
- **The ship in five pieces** (#1655, `ShipPieces.Five`, `ShipPiece`): her keel, ribs, planks, deck and masts, sails and name. A
  piece's coins, goods and minutes are the `ShipPrice`'s shared by weights (`PieceShare`), so the five always sum to her whole
  price; the standing wanted is 1 to 5. `yard.Next`, `Quote(e, at, journal, kit, count)`, `Pay(e, at, journal, payer, kit, now,
  count)` pay the next `count` in order (`Order` pays all that are left). `LayByTheSlip(at, from, good, count)` leaves goods at the
  yard (`slip`) for pieces not paid yet. The yard builds one after another: `Standing(now)` pieces are up, `Rising(now)` is how far
  the next has come, `DoneAt(k)`, `ReadyAt`. All of it is `paidAt`, `slip` and `launched`, which is what is saved
  (`../Asks/AsksSaved.cs`). `state` is read from them. `PlayedCrew` still pays her whole. Tests: `ShipPiecesTests`.
- **The old song in pieces** (`SongPieces`, behind `-song-in-pieces`, in `-all-new`; `docs/design/studies/ship-to-the-door.md`; the village has `VillageLine` from the first evening, though nobody has been `Heard`): `Of(cities)` says which
  city keeps which of the four lines, by how far each lies from home; `SongHeard` is what one crew knows: `Heard(place)` (the yard's
  city's line is known at once, a far city's singer comes `Aboard`), `CameHome()` (their lines become known), `Sung()` (a null is the
  silence), `Next(from, metres)` (the city named next), `SaysWhereToSail`, `Whole`, and its `Text()`.
  `SongStory` is that and all else of the story a save keeps (who lives at home since when, who waits by the gangway, the Evening
  Door seen, when the storm was given); `SongTold` is what the deciding machine tells the others; `SongKeeping.Step(SongSeen)`
  makes every change of it, from what is seen a few times a second; `QuaySong` what a singer on a quay sings by the second;
  `RuinBegins` when the swell may begin. In play they are read by `City/Game/SongInPlay`. Tests: `SongPiecesTests`,
  `SongStoryTests`, `SongKeepingTests`, `RuinBeginsTests`, `SongCitiesTests` (long: 60 worlds).
- **`VillageGift`** (#1655): when the village lays a cloth with coins on its board, how many, and that whoever took it is trusted at the yard
  (`Shipyard.vouched`, `Trusts`, `BeginOnTheirWord`, `owed`, `Settle`): one piece at a time; while something is owed no other is paid for; a debt does
  not hold the launch. Its numbers come from the crews' study (`docs/design/studies/1655-the-village-gives/`). Tests: `VillageGiftTests`.
- **`YardOffers`** (`YardWork`, `YardOffer`; C37, the user's answers of 2026-11-26): what a great city's yard does, by its
  kind (`CityKinds.Yard(kind)`, C103, by its theme): a shipbuilding city (`YardOffers.Builds`: chalk, cone, bone,
  giant, stilt, caps, cliff) orders, mends and refits; the white grid (`Mends`) mends and refits; the hulks (`Breaks`) mend,
  `Buy` and `Salvage`. `new Shipyard(city, price, chest, offer)` (the offer `YardOffers.Builder` when none is given): `Order`
  refuses with `NoShipsBuilt` where the yard builds none; `MendCost`; `RefitCost`, `Refit(economy, at, payer, kit, size,
  wear)` (2 sailcloth, 3 flax, 4 hours a size, the wear cleared); `BuyPrice(boat, harms)`, `BuyOld(economy, at, boat,
  harms, seller)` (a quarter of the building coins less a tenth of that a harm, never under an eighth, from the city's
  chest; her parts, `PartsOf`, into the yard's `salvage`, which starts with `HulksStock`); `SalvageCost`, `BuySalvage`
  (half a part's worth). Tests: `core/Tests.Goals/YardOffersTests.cs`; the table: `docs/design/studies/cities-C37/README.md`.
  The game still builds one `Shipyard` with no offer for the nearest city (`PlayedCrew`): giving it the city's offer is
  the loop's to do.
- **`Economy.PayWages(hands, strongbox, place, now)`**: the hired hands' wages into the port's chest, and who left.
- **`VillageWorks`** (`VillageWork`, `WorkPlan`, `Ladder`): a settlement's `works`; `PayIn`, `GiveIn`, `Raise` when the next
  rung is paid, each after the one below. The smokehouse (`Smoke` in the day), the loom house (`LoomTimes`), the
  signal fire (the game's), the longhouse (`Settlement.Grow`), the shipwright's shed (`ShedDivides`) and the dredged
  quay (a lane to `quayLaneTo`, its trade ship fitted out from the village's spare, above its reserve: K23 and K24
  together left home poor 97 days on seed 2 when it took the whole chest).
- **Two shortages mended:** timber is used at `Market.TimberUsedMilli` (20, a fiftieth of a log a person a day; it was
  100, and the world had none by day 40), and weavers leave `Economy.WeaversLeaveDays` of flax (`weaversLeaveDays` on
  an economy; 0 is K22's way, when the world had no flax by day 10). `Market.Wants` is a setting: `UsesWith(milli)`.
- **The cities' own goods** (the integration of 2026-11-28): whale oil (12, an 8 kg jar; made on the whalefall's islands,
  the bone city's try-works; burned as lamp oil by every settlement, in `Market.Wants` at `LuxuryMilli`, so a settlement
  that makes none starts with a week of it), the giant's scale (10, 3 kg) and the barnacle pearl (25, 0.02 kg; both made
  on the giant's back, `Biomes.cs`, and wanted everywhere at a luxury's rate). A city that uses one more than another
  (scale for the hulks' roofs and hulls) needs a use by place the economy does not have yet.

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
- **A fetch pays no more for its goods than the asker's own market charges** (#1658, `marketCapsPay`): `Offer` cuts the goods' part
  (`FetchAsk.ForGoods`) to that market's price, the way's part left whole. `SellsItself(ask)`: a fetch of what the place's own
  stall holds is not to be offered; `onTheStall` says what lies there (home's: `HomeStall.Spare`), else all stock but the two a
  trader leaves. Over 40 seeds the crew's share after a hundred days is 12.1% (12.3% before); one seed's swings from 4 to 16, so
  the tests hold the middle of nine (`EconomyTests.MiddleShare`), as #1641's branch does. Tests: `FetchPayTests`.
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
printing the chests and who paid whom; `EachRuleOfK28AndWhatTheWorldIsWithoutIt` takes each rule out alone. Since K35
(the owner: "shrink, accept the drift") the cities are a third the size and the targets' floor is
`EconomyTests.CrewShareFloor` 9% (K28's tenth before): seed 1's crew ends a hundred days at 9% (18% before), its second
ship launched on `SecondShipDay` 94 (day 104 before) and the K22 crew's asks paid short `ShortPaidBeforeK27`
22,408 (11,141 before). Since #1641 the boards draw from fewer kinds, so every seed's boards fell otherwise: over 40 seeds
the crew's share is as it was (12.3% before, 12.8% after a hundred days) and the ship a day sooner, but seed 1's crew buys its second
ship on day 84 and holds 8% then. So the share's floor is held to the middle of `SeedsJudged` (9) seeds, one seed's to
`OneSeedsShareFloor` (5), and `ShortPaidBeforeK27` is 18,555. The tests' crew sails between cities, so its boards are a ship's.

## Home's sailcloth goes to market (K23)

The user (2026-11-24): "home's export is sailcloth". Home's weavers turn `Economy.FlaxForACloth` (4) flax into a
sailcloth a game day each (K22's weaving, leaving the weavers' week of flax; the loom house doubles it), and the ship
carries home's spare goods to market.

- **`MarketRun.Offer(economy, home, day, world, boat, pace, terms)`**: null unless the boat is the ship. Its goods are
  `SpareGoods(home, mostEach)`: up to `MarketTerms.mostEach` (10) of each good home holds beyond a week of its need,
  that keeps and is worth something. Its market is the settlement within `reachKm` (40) of home whose chest can pay
  most for them (`WorthAt`: each unit at the price it would fetch there, capped by that chest's spare, K28). The ask
  (archetype `market`, its id `home:day:market`) is two steps, Got `MarketRun.Load` at home and Gave it at the market,
  paid on delivery; its offered coins are `crewShareMilli` (250) of the worth.
- **`Take(economy)`** moves the goods out of home's chest into the run's `load` when the crew loads them;
  **`Sell(economy, journal, at, into)`** at the market, once the ask is done, sells them unit by unit at `Market.Pays`
  while the market can spare the price, the coins into home's chest; sends back to home what was not bought
  (`GiveBack`, also when the crew drops the run); sets the reward to the crew's quarter of what they fetched and
  claims it from home's chest. `fetched`, `homeKept`, `crewPaid`.
- **`PlayedCrew`** offers it on home's board while in the ship, one run at a time (`marketTerms`, null for none;
  `marketRuns`), scores it as any ask and counts `CrewTally.marketRuns`, `marketFetched`, `marketHomeKept`.

`core/Tests.Goals/MarketRunTests.cs`: the weaving, the ship only, the market within 40 km that pays most, the
three quarters and the quarter with every coin kept, what is not bought going back, the same seed, and two runs
bringing home under a tenth of the world's coins (seeds 1 to 3: 5.7%, 3.6%, 4.2% after 30 game days).
`PlayedCrewTests.FortyHoursOfTheCrewThatDoesEverything` holds the ship's launch at 6 to 10 hours and prints home's
chest at 40 hours. In the core's world (about 20,000 coins, K35's smaller cities, against the prototype's 134,660)
home's chest at 40 hours is 679 (825 before K23): the market cities keep nearly all their coins as their reserve,
and home spends what it gets above its own on the crew's goods and its asks, so the write-up's 5,000 is not reached.

## A crew played by the core (K09)

`PlayedCrew` (`CrewSea.cs`: `ICrewSea`, `CrewStorm`, `CrewPace`, `CrewPlays`, `CrewTime`) plays the loop on an
`Economy` with real minutes, the loop prototype's computer crew (`tools/loop/crew.js` on
`claude/boat-game-gameplay-loop-kdgtlr`) its model. It is a measuring tool; nothing in the game uses it.

- **The sea it asks** (`ICrewSea`, an `IAskWorld`): its `Places`; `WayKm(from, to, reachKm)`, the way by legs no
  longer than the boat's reach (`AskPace`: the raft 8 km, the canoe 25, the ship any); `Ahead(...)`, the first storm
  overhead on that way for a boat leaving then at its speed (`CrewStorm`: how far out, how long overhead). The goals
  module knows no positions: the test's sea (`core/Tests.Goals/PlayedCrewTests.cs`) lays the economy's five settlements and
  the forest island on each seed's own sea (home, the downs at the nearest great city along the home lane, the rest
  turned to that lane and set on the nearest real island; every real island within 70 km a place to pass) and asks
  `Storms.Weather.Here` every 30 s of the passage.
- **Two clocks:** `now` is the world's clock (the economy's day every 20 minutes of it, deadlines, storms, fish);
  `played` is the player's (`CrewPace.hurryTimes`, 4, as `Hurry.Top`: a passage hurried and a wait rested through
  pass four times as fast; a storm's signs, landing, work ashore and fishing do not). `Play(until)` runs to `until`
  seconds of the player's; the tally (`CrewTally`) counts time, era and milestones on the player's clock.
- **What it does** (each number a `CrewPace` field): lands (2 minutes, the ship 6 at anchor), calls at a settlement
  (3), loads (1 an item), gathers (timber 4 a log, resin 2), fishes a feast at the day's catch of a fisher who reads
  the signs (21 fish in 5:00 to 20:00 of a day, `FishingTests.ADaysFishingFromARaft`, so 12.5 minutes of a 20-minute
  day), sounds (4 a cast). A storm signed within `signMinutes` (15) of leaving is waited out ashore 5 minutes at a time;
  one signed at sea is turned back from when the way back is shorter than its lead, else ridden out (the canoe parts a
  line, the raft is holed and loses its cargo, the ship sails through); `Deed.Weathered` is recorded.
- **How it chooses:** an ask is scored by its pay (coins and the goods it can carry, less goods bought) over the
  minutes it adds to the places already on the crew's way (`Tour`), so two lying the same way cost little more than
  one; at most 3 held; deadlines first, then nearest. Cargo: the good that pays most to the next place, within the
  far chest's spare. Idle, it sails to the board that paid best for the time to reach it (`guessBronzeAMinute`, 2,
  for one unseen), or waits for the next board. Goals in order: the canoe (its kit gathered at the forest island,
  `BuildCanoe` at home, keeping `Float`), standing at the city (once it has six tenths of the ship's price it lives at
  the city and takes only its asks), the ship ordered and launched there, home's works, a second ship. `CrewPlays`:
  `AsksOnly` never buys cargo; `TradeOnly` takes asks only until the canoe. Harm comes from storms and unkept wear
  (`lineEveryDays` and its like, K28's test schedule, are 0); repairs keep the float.
- **What-ifs** (fields, default off): `paidWhereDone` (claimed where the last step is done, not back at the giver),
  `wearHoursADay`; with `AskPace.bronzeAMinute` and `ShipPrice.standing` they are the levers
  `PlayedCrewTests.WhatWouldBringThePaceToTheOwnersReference` tries.

`PlayedCrewTests.ThePacingTable` (long) prints 40 and 150 hours, seeds 1 to 3, the three crews; `FortyHoursOfTheCrewThatDoesEverything`
and `TheFirstHoursOfTheCrewsLog` (each voyage, ask taken and paid) are quick.

**What each kind of ask earns** (#218, `AskKinds.cs`; `CrewTally.kinds`): a row a kind, by the boat in use, of the asks
read on a board, taken, paid, given up and lapsed, their coins and goods at their worth, the crew's own goods handed over
(a fetch's), the minutes the scoring said each paid ask added to its way (the world's clock) and what those are meant to
pay (`AskPace.Rate` of its farthest stop; `farRate` for a market run and a storm, which the crew does in the ship only).
It only counts. `ThePacingTable` and `ThePaceAgainstTheReference` print it, and under it the kinds over twice or under
half their rate and those never offered or taken. Read it with care: an ask on the way adds few minutes or none, two
taken off one board are each measured alone, and an ask given up can still be paid. The test's sea has no island
unsighted or uncharted, no beast and no wreck, so find, chart, hunt and raise are never offered there.

## The pace meets the reference (K29)

The owner's ruling (2026-11-25): "Pay on delivery, and more jobs nearby". Each number is a setting (`AskPace`,
`CrewPace`, `WorldSites`).

- **Pay on delivery:** `CarryAsk` and `FerryAsk` set `onDelivery` (`AskPace.onDelivery`); `Ask.PaysAt` is the last
  step's place; the coins come from the asker's chest as before. They go only to places `IAskWorld.Peopled` says
  people live, so the far end has a board.
- **Asks nearby:** `AskBoard.For` adds `nearAsks` (3) asks drawn from `Archetype.Near` (`GatherAsk`, catch, fetch,
  carry) with their places within `nearKm` (8) of the board (`AskSeed.withinKm`); the first `slots` are as before. A
  board asks about the `nearMost` (12) places nearest it.
- **Standing:** `canoeStandingTimes` (2) while the crew sails the canoe (the crew sets `Journal.standingTimes`), and
  `deliveredStanding` (1) to the place a delivery reaches.
- **Costs at the hurried rate:** `CrewPace.costs` (`CrewCosts`): `ByWorldDay` is K28's (a day of upkeep, wear, wages and
  food each game day), `ByPlayedMinutes` a day each 20 of the player's minutes, `Lighter` (the pick) a day each
  `lighterTimes` (4) game days. Not `ByWorldDay`, the crew charges home's works (`VillageWorks.wornInDay` false) and
  pays its hands by that clock (`CostNow`). The game's own rates are not changed yet: a game that uses the economy
  charges a quarter of them.
- **The crew mended** (each a `CrewPace` flag, on by default): it forgets a board's pay after `forgetDays` (6) and looks
  again; it leaves at a port the paid-in goods nobody buys when its hold is half full (`leaveUnsold`); in the canoe it
  carries only the ship's goods the city lacks (`shipKitAtCity`: the city has timber, but its sailcloth and resin run
  out within a few game days), buying them where they are sold (`KitMarket`); it piles the canoe's timber at home
  (`pileAtHome`: two logs are 120 of the raft's 150 kg); while it fetches a boat's goods it takes only asks on its way
  (`onTheWayToTheShip`); and it does the oldest ask without a deadline first (`oldestFirst`).
- **The island maker's rule:** the nearest great city lies within 24 km of home (`WorldSites.HomeCityWithinKm`; see
  `../IslandMaker/CLAUDE.md`).

`PlayedCrewTests.ThePaceAgainstTheReference` (long) plays seeds 1 to 5 for 150 hours, each rule alone and all together,
and holds the economy's targets at 150 hours on K29's rules: the middle seed of the five meets each, and no seed is more
than a fifth beyond one (the curator, 2026-12-23). The crew keeps its float when it pays the works' arrears, as it does
before every other coin it spends. `HurryingDoesNotMultiplyUpkeep`, and in `GoalsTests` the
delivery, standing, peopled, nearby and gather tests, are quick.

## Far villages barter (K24)

The user (2026-11-24): far villages barter, with no common measure. `Barter.cs`; tests `core/Tests.Goals/BarterTests.cs`.

- **Who barters:** `Barter.Add(economy, world, place, kind, goods, fish)` makes a settlement as `Settlement.Make` does, but
  one not a city lying more than `Barter.FarKm` (40) from every city (`FromCitiesKm`, by `IAskWorld.KmBetween`) is a
  **barter village** (`Settlement.barters`): its chest holds no coin, and it makes one good of its own
  (`Settlement.special`, from `Barter.Specials` by the seed, one no other settlement makes) that every coin market wants
  (used at `Market.LuxuryMilli` a person a day, so a city with none pays four times its worth).
- **Coins buy nothing there:** `Economy.Buy`, `Sell`, `Spend` and `PayWages` refuse it, no trade ship sails to it, and
  `Offer` pays all of its asks in its goods (what it cannot cover is not offered).
- **The swap:** `Barter.Quote(village, give, count, get)` is how many of `get` it hands over: it values what it is given
  at what it would pay (`WorthOf`) and what it gives at what it would ask (`AskedFor`), gives less than it gets by its
  own prices, and only what it has beyond a week's need. `Barter.Swap(village, hoard, give, get)` takes no more of
  `give` than that many needs and moves no coin. Each swap is judged on its own: the next is priced on the stocks
  the last one left.
- **The elders' tale:** `Barter.Tells(hasShip, atHome)`, and `Barter.Tale(economy, world, home)` lists each barter
  village, its good and how far it is from home, nearest first; the game's elders say it (not yet built).
- **The computer crew** (`PlayedCrew`): knows no barter village until told (`told`, at home with the ship); a **trade
  run** is buying at a coin port what the village values above its price there, swapping it for the village's good,
  and selling that good at a coin port (`SwapPlan`, `SwapStop`, `BuyForSwap`, `SwapCargo`, `SellSwapped`), taken when
  it pays `SwapLeast` (60) or more; `CrewTally.swapRuns` and `swapGain`. At a barter village it pays no wages, upkeep,
  repairs or stores, and takes no new asks while its hold has swap cargo.
  `PlayedCrewTests.TheCrewMakesATradeRunABarterVillagesGoodPaysForInFortyHours` lays one barter village on each seed's
  sea (the island nearest home over 40 km from every city) and prints the runs.

## Rules

- Nothing here reads the clock, the scene or another module: it is told deeds and times.
- No randomness: anything that differs comes from `Seeded` with the place, the day and a slot.
- **What play must call: `CrewAsks`** (`../Asks/`, #1554), which calls all this for home; nothing does yet. Beneath it, `AskBoard.For` with the game's day (`PaceSettings.Days(world)` floored)
  and an `IAskWorld`; `Journal.Record` with each deed and `Lapse(GameClock.World)` now and then; `Goods.Spoiled` with
  the world's clock when a fish is sold or given; one `Shipyard` for the nearest great city (`HomeLane.Of(seed)` is
  where it is; its place id is the game's), `Order` from the city's yard with the strongbox or purse and the hold.
- **One clock** (the owner's ruling, 2026-11-25; `GameDay`, in the world module): every time here is seconds of play;
  a game day is `GameDay.Minutes`, 20 minutes of play: a board's day (`AskPace.dayMinutes`), the economy's step
  (`Economy.Day`), `Stall.Day` (the glut's halving, a hireling's day of wages), a day of provisions. Spoiling is minutes
  of play (`Goods.spoilsAfterMinutes`; a fresh fish `GameDay.FreshFishMinutes`, 90); a stock counted by the day loses
  each day the share a day is of its keeping (`Goods.LeftAfterADay`: a fish two ninths a day).
- Saved by `AsksSaved` (`../Asks/`), the text not yet in a save: #1560 adds the field (`../Save/CLAUDE.md` for how a field
  is added).

Checks: `dotnet test core --filter "FullyQualifiedName~GoalsTests|FullyQualifiedName~EconomyTests|FullyQualifiedName~LoopPaceTests|FullyQualifiedName~PlayedCrewTests"` (`EconomyTests.AHundredDaysOfFiveSettlementsKeepEveryCoin`
prints the hundred days' table); `dotnet run --project core/Islands -c Release -- asks 1 5`.
