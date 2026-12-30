# Home's asks, coins and stall in play (#1554, #1561, #1562, #228, D25)

## As a module (R25)

- **Is:** `Boat.Asks`: the one class play calls for the villages' ask boards, their text, what a token shows, and where and how everything of a
  trade lies and looks, as plain C#. Not the rules themselves (`../Goals/`), not the hands in Unity (#1560, `Drawn/`, a module of its
  own, `trade`), not who gives an ask (`../Talk/`).
- **Faces:** none filled by the game; the land hands in where flax grows (`AskPlaces.Of`'s function). **May reference:**
  `Boat.World`, `Boat.Faces`, `Boat.LandPlan` (where the islands are), `Boat.Goals`, `Boat.Chart` (what is sighted), `Boat.Kit` (the
  token's parts), `Boat.Materials` (`KitLook`, the parts' looks).
- **Shaders:** none. **Tests:** `core/Tests.Asks/` (16 files). **Scene part:** none.
- **Prove a change:** `dotnet test core/Tests.Asks core/Tests.Goals`, `node tools/work/lint.mjs`, `node tools/make/compile.mjs`;
  `dotnet run --project core/Islands -c Release -- home-board <folder> [seed] [days]` for the boards as a table and the tokens
  on a sheet, close up and as seen at 3 m; `... first-hour <folder>` for the first hour played by a crew of two, a line a deed.
- Doc: this file; the rules in `../Goals/CLAUDE.md`; the sheet in `docs/design/studies/home-board-1554/`.

## Its face

- **`AskPlaces.Of(seed, flaxGrows, reachKm)`**: the places by number: home 1 (as on the chart), the wreck cay 2, the forest island 3, the
  valley isle 4 (12.25 km off, so past the reach today), any other its square's key (`SquareKey`, the same number as the
  island maker's `IslandRecipe.Key`), and where several islands share a square one more `8192 * 8192` for each before it (`PlaceOf`). The game hands in `p => Flax.Stands(p).Count > 0`.
- **`HomeSea`** (`IAskWorld`): those of the handed places within 8 km. Home and the near village are peopled (`AskPlace.peopled`), and a peopled place counts as sighted: they have kin there. `Sighted` and `Charted` read the
  crew's chart if one is handed in (`SendsOut` asks them).
- **`VillageAsks`** (#1728), one for each village with a board (`CrewAsks.AsksOf(place)`, `villages`; home's is `HomesAsks`, whose `board`, `Hanging`, `Give` and `Unpromised` `CrewAsks` passes on): `Turns(day)` lays the day's
  board within what that village's chest can spare, `Hanging()` its pegs, `Wants`, `Give` and `given` its mat, `Unpromised` what is left for its stall, `ParcelComing`, `ParcelSent`. **A third village is one more of these**, a `Settlement` and an `IStall`; `HungAsk` says what one ask is to a board.
- **`Parcels`** (#1728): a `carry` ask between two peopled places. The hand that closes on its token holds the parcel (`TradeDone.inHand`); laid on the other village's mat it is given and its token hangs there to be paid, from the
  sender's chest; laid back on its own mat, or closed on with the parcel within 6 m, in anybody's hand, it hangs free again; closed on with no parcel it was lost (`OwnUp`): over, no pay, no standing lost. One from a village at a time. Who it is between: `Drawn/ParcelKin`.
- **`CrewAsks`**, one a crew, on the host: `Advance(world)` (true when anything changed), `board` and `Hanging()`,
  `Take(ask, player, now)`, `GiveUp(ask)`, `Tell(deed)` (how many of the thing it took: the rest just lies there),
  `Collect(ask, player)` (the coins paid, -1 if it pays nothing), `Purse(player)`, `TakerOf`, `Find(id)`, `Tokens(now)`, `Coins`
  (every coin there is, the same at every step). A player is the save's own id for them, a string (`CrewPlace.id`).
- **`ShipCity`** (#1655, the last argument of `CrewAsks` and of `AsksSaved.Parse`): the great city nearest home, its place's number,
  goods, fish and yard's offer, read by the game off the seed's islands. With it the city is in the crew's economy and
  `CrewAsks.yard` builds the ship: `Quote(player, count)`, `PayTheYard(player, now, count)`, and `yard.LayByTheSlip`, `Standing`,
  `Rising` for the slip. **Hand in the same city for a load:** a text with a yard in it will not read against none or another.
- **`SlipPay`** (`CrewAsks.bench`, #1655): paying the wright by hand: `Lay(player, coins, now)` on the bench, `TakeBack` until the knife begins, `Step(now)` says `Cut` when the
  tally is through and the piece is paid, `Cutting(now)` for the drawing, `GiveBack()` when nobody is there; a save has the coins in their purses. Any player's: `TradeAct.Bench` (an empty hand), `BenchFromPalm` (an open palm), stepped by `Drawn/TradeInPlay` on the host, wherever it is; a friend is told what lies there.
- **`CrewBook.Here`**: the crew's one `CrewAsks` in play, whoever keeps it: `Drawn/TradeInPlay` with `-trade`, `City/Game/CrewBookInPlay` when only the ship is made
  (`-ship-made`). **What draws or sells a thing the crew has paid for asks here** and keeps no count of its own; nobody makes a second `CrewAsks`. `Yard` is the
  nearest great city's whose yard builds ships (`City`, found on a worker); `PayAPieceByHand` is the Debug page's: no coin moves.
- **The village gives** (`gift`, `VillageGift`): `VillageGives(now, hour)` asked once a second by the keeper lays the cloth (45 days without a keel, 12 since the
  last piece; the evening; half of what home's chest has beside its promises at most); `TakeTheCloth(player)`. `GiftCloth` is its shape. A crew given to is
  vouched for: `BeginOnTheirWord(player, now)` (-1 for one that can pay), `yard.owed`, `SettleWithTheWright(player)`. The slip's bench calls these two
  (`SlipPay.OnTheirWord`, and coins laid there while something is owed settle it).
- **`AsksSaved`**: `Write`, `Into`, `Parse` (`Read`, `Empty`, `Newer`, `WillNotRead`), version 6 (4 the yard and the gift, 6 the other village's board and mat, 5 the hands' jobs and their givers' purses; a friend also hears which lids are up; before them jobs, trades, what lies given, the raft's steps, the gull's day, the near stall). About 1.4 KB. `Into`'s third word adds
  what lies on the mats, for a friend only.
- **`CrewAsks.still`**: true while the village has no board to ask from (the great storm, everybody aboard): what hung there and in people's hands is cleared, nothing new is laid, and
  the cloth is not given. `BoardStands` (`City/Game/`) says when. **The ship can be paid for by what home gives:** `Shipyard.wordFrom` counts home's good word at the yard, and a trade ship
  (`economy.Lane` from home to the city) brings coins home; without either no crew ever paid for her sails (`TheWholeVoyageTests`).
- **`AskToken`**: the numbers, `parts` (kit parts) and `discs` (each a part and its `CoinMetal`; draw it in `ColourOf`, the kit
  having no look for metal). It hangs from the origin, its face to +z, about 14 by 22 cm.

- **`CrewHoards`** (`CrewAsks.hoards`, #1561): `Purse(player)`, `chest` (the crew's, at home; not the village's), `strongbox`,
  `piles`. `Handful(from, purse)`, `Pour(purse, into)`, `WashedUp(player, places)` (the places from `Strewn.Places`, three asked
  for), `ShipLost(where)`, `PickUp(pile, player)`, `Pile(number)` for a pile named over the network. Each says how much moved,
  0 when nothing may. Whether a friend's purse is open is play's to say.
- **`CoinsLaid(sum)`** (#1561): the coins to draw for any sum, lying on the origin, +y up, +z away from the one who looks; each
  disc in `AskToken.ColourOf`. The same for a palm, a dish, a chest, a pile and a price.
- **`HomeStall`** (`CrewAsks.stall`, #1562): `ForSale()`, `Buy(offer, player)`; `Lay(thing, good, gotAt)`, `TakeBack(thing)`,
  `Answers(now)`, `Sell(answer, player, now)` (the numbers of the things sold, none when refused). Hand back the offer the hand
  saw: it is refused if another hand has traded in that kind since or the coins have moved. What lies on the mat is not saved
  here: lay the loose things again after a load. With `CrewAsks.givesTheRaft` it sells the raft's rack and shelter after two jobs.
- **`NearStall(economy)`** (#1571): the near village's stall by `Settlement.Near` (place `AskPlaces.Near`, 5, there once its isle is in the sea):
  `Settle(economy, seed)` puts the village in the crew's economy; `ForSale`, `Buy`, `Answer(good, count)`, `Sell`. In play it is `NearCounter`
  (`CrewAsks.OpenNear`), an `IStall`.
- **`IStall`**, one way for every stall: `Place`, `Mat` (`StallMat`), `ForSale`, `Buy`, `Answers`, `Sell`. A new place's stall is a class with these.
- **`NextShore`** (`CrewAsks.shore`, on with `eachToAnotherShore`, which play always sets; why and the numbers: `docs/design/studies/first-evenings-jobs/`): **the day's shore**,
  the one everything asked over the water lies on. None until the first pay at home, which hangs a job over the water that same moment (`Paid`); then a village never been to, then the shore
  told of (`Told`, handed in by play from `KnownHere`), then the nearest never been to; once all have been, the village every second time and between them the one longest ago; never the last one. `Been(place)` is any landing on a shore with nobody on it, `sent` the days, saved; a village's turn is
  taken only by a job there (`Took`), or a crew that calls to sell loses the parcel by it (`docs/research/checks/her-launch-in-time.md`). `Ways`: the first job to a shore with nobody on it pays the way there and back, a parcel does every time.
  What lies over the water home pays out of its reserve too (`VillageAsks.FromTheReserve`), never more than its chest holds. `NotFromAHand()` is what `Errands` may not ask for. Off (the tests' default), the board is as it was.
- **`SendsOut`** (`CrewAsks.sending`, none unless play sets it; #1568, `docs/research/asks-that-send-you-out/`): what the board asks a crew to go and **see**. `chart`: the day's shore
  (`NextShore.today`), half of it or all, and nothing else asked there until it is drawn; with it half the shore of another undrawn island that lies by the way home, its way paid once. `find`: the nearest
  island within 20 km not on the chart. One ask a day at most past 8 km. Hand in the coasts (`ChartCoast.Of`) and `Signs` (`KnownIsles.SignsOf`: asks who lives there, so on a worker first); the sea is
  `new HomeSea(AskPlaces.Of(seed, flax, SendsOut.FindsKm), SendsOut.FindsKm) { Reads = () => the crew's chart }`. An ask's `sends` is its island, `wonder` its question (`WhyThere`, `../Goals/`: the table, where a new one is a row); `Answer(ask)` is what the asker says when it is shown.
  Of two shores nobody was sent to, a kind of land not stood on comes first while it lies at most 1.5 km farther (`Before`, `ShoreSigns.AnotherLandWithin`); the shore told of keeps to the same rule (`KnownIsles.Next`, `KnownHere.Board.tellsOfAnotherLand`), or the two would name different islands.
- **`ChartTells`** (#1569), one on the host: `Feed(chart, asks, now)` once a second after the chart's own looks, `Landed`, `HeldUp(asks, board, metres, now)` for every chart in anybody's hands. A find is done by the chart too, not by a landing.
- **`SentOut.Here`** (`-asks-that-send`, off; #1569), all of these as play holds them, one a machine: `Knows(SentSea, asks)` once a worker has read the sea out to 20 km (12 to 19 s: the board stands without it), `Sets(asks)` for every book
  (begun, loaded, a friend's copy), `Looks` once a second and `Shows(asks, board, metres, now)` on the host, `Marks(asks)` on every machine (a new list only when they change), `Question` and `Answer` by the island's place. The chart comes
  through `ChartInPlay` (`../Chart/`), so tests hold two machines at once (`SentOutTests`).
- **`AskMarks.Of(asks)`**: the red marks for `ChartDrawing.Draw(..., asked:)`, the same on every machine. **`CrewAsks.Token(ask, now)`** makes the token with its island: use it, not `new AskToken`.
- **Kinds on:** gather, catch, fetch, carry; with `sending` find and chart. **Off:** race (its deadline is at the old speeds, so any boat wins, #742), ferry (nobody who can be carried), supply, raise, hunt
  and sound (no hermit, wreck, beast or lead line to do them with), weather (no deed yet).
- **`TradeRound.Do(asks, deed, player, now)`**: what a hand closed on (`TradeDeed`: a token, a thing for sale, an answer, fallen coins), done or not at all.
- **`TradePlaces`, `TradeFrame`, `TradeMat`**: where everything lies, in the board's or the stall's own frame. **`TradeThings`**: the same as kit recipes,
  drawn alike by the game and the picture bench (`--trade`).
- **`RaftEarned`**: which of the raft's eight steps are bought, given and by whom, or the crew's own (`Ways`); **`GullTax`**: the gull's day.
- **`ChartDeeds(chart)`** (#228), one beside the crew's chart, made anew whenever the chart is (a load; `ChartTells` does it): `Landed(at)`, `Look(now)` gives the
  deeds for `CrewAsks.Tell`. `ShoreDrawn(island)` is what of a shore is drawn already.

- **`HandAsks`** (`CrewAsks.hands`, #1567): the jobs people give from their own hands, never on the board. `Lay(day, asks)` once a day keeps those whose pay
  is, or can be put, in their giver's own purse (`Purse(person)`); `Of(person)`, `Take`, `GiveUp`, `Wants`, `Give(person, good, gotAt, now)`, `Pay(ask, player)`,
  `Gift(person, player)`. Which asks, and in whose words, is `../Talk/Errands`. An id is `hand/<day>/<person>` (`HandAsks.PersonOf`).
- **By hand** (#1563): `OpenHand` (the hand that has the purse out), `CrewHoards.FromPalm`, `IntoBox`, `FromBox`, `Lid` (boxes 1 the chest, 2 the strongbox; both
  shut give and take nothing), `open` (whose purse lies open, play's to fill on the host). `TradeAct.Lid` to `Hand` are their deeds. `PurseThings` draws a purse,
  a palm's coins (`InPalm`: rows of five, so nine are counted) and a chest.

## Gotchas

- **The talk knows home as place 0, the asks as 1** (`HomeSea.Home`): a job from a hand is counted where its own step says (`HandAsks.Give`). Until 2026-12-24 it was counted at 1, and none could be done in play.

- **A village asks for a parcel, and for what it has none of, with what it can** (`VillageAsks.Covers`): the near village can spare about 50 for a way worth 80. Any other ask it cannot pay whole is not hung.
- **The near village asks for flax gathered while its stall sells some**, as home does with coconuts: buying it there and laying it on the mat pays a little.
- **Parcels are alike.** With both in hand, the one laid on a mat is the one that mat waits for.
- **Hand jobs are home's alone still** (`HandAsks` counts people by number and pays from home's chest); nobody of the near village asks from their hand.
- **`CrewAsks.Coins` counts the villagers' purses too**; `CrewHoards.Kept()` does not, for no hand of the crew's reaches into them.

- **The chart cannot tell a second landing** (a side landed on stays so), and a find or a race ends with a landing at home: so
  `ChartDeeds.Landed` is told, not read off the chart.
- **A shore drawn before a chart ask is taken is not told again**: so its count is what the chart holds (`SendsOut.CatchesUp`), at the taking and at every feed, and never a sum of deeds.
- **What home has promised its asks is not the stall's to spend** (`CrewAsks.Unpromised`): an answer goes when it would eat into it.
- **Food can be bought and given to an ask**: a coconut costs 1 at the stall and a gather pays 3 each, a fish 3 or 4 and a feast 8.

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
- **`KitRecipe.Add` lifts what lies just under 0** (`Settles`); a mat's ground falls below its frame's foot, so `TradeThings` lays by `Solid`.
- **The near village's coins join the crew's when its stall first stands** (`OpenNear`), so `CrewAsks.Coins` jumps once, then never.
