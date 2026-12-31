# The asks, the coins and the stalls in play (#1560, #1564, `-trade`)

## As a module (R25)

- **Is:** `Boat.Trade`: the hands on the ask board, the stalls and fallen coins, what is drawn of them, the host's one book of it, the gull. Not the rules,
  the places or the looks (`../`, `Boat.Asks`: `TradeRound`, `TradePlaces`, `TradeThings`), not the village (`../../City/Game/`).
- **Faces:** none filled; it hangs itself on `LooseThings.Others`, `SpokenFor` and `CameAshore`, `VillagePeople.Watches`, `VillageTalk.Also` and `SpeaksUp`,
  `Shared.AsksTold` and `TradeAsked`, `KeptText.Asks`. **May reference:** `Boat.World`, `Boat.Faces`, `Boat.People`, `LandPlan`, `Goals`, `Kit`, `KitDrawn`, `Materials`, `Asks`, `IslandMaker`,
  `Sky`, `Land`, `Boats`, `Talk`, `City`.
- **Shaders:** none. **Scene part:** none (everything is made at run time). **Tests:** `core/Tests.Integration.Islands/VillageTradeTests` (`VillageTrade`),
  `core/Tests.Asks/TradeRoundTests` (what it calls).
- **Prove a change:** those two, `node tools/work/lint.mjs`, `node tools/check/unity-compile.mjs`.

## How it goes

- **The switch:** `-trade` with `-home-village-made` (`HomeVillageLaid.Trades`); without the made village it does nothing, for the old village has no board
  and no stall. It is a part of `-all-new`. With `-raft-made` too the raft starts bare and earns its steps (`RaftMadeShown.Earn`).
- **`TradeInPlay`** keeps the one `CrewAsks` on the host. **`TradeStand`** is a place to trade: `Stand(new TradeStand(place, frame, mat))`, and its stall in
  `CrewAsks.stalls`. **`TradeHands`** is what an empty hand is on. **`TradeGoods`** says which loose thing is which good.
- **A new stall in a few lines** (the ordinary islands', `-island-homes`): a class that is an `IStall` over their rules, put in `asks.stalls[key]`; when the
  place is drawn, `TradeInPlay.Instance.Stand(new TradeStand(key, new TradeFrame(foot, facing), new TradeMat(TradePlaces.Trading.middle, 1.8f, 1f, ground)))`, and
  `Gone(key)` when it is let go. `AsksSaved` needs a line for its village, as it has for the near one.
- **What is given is the village's at once**: the loose thing goes and a likeness lies on the mat till the day turns, so nothing is counted twice.
- **Coconuts** (#1559): `Land/Coconuts` says where, `Land/CoconutsLying` draws and offers them; only the trade begins them.

## Purses, palms, chests and hands (#1563, #1567)

- **`HandsAndPurses`** (added by `TradeInPlay`, after the bodies are laid, order 300) draws every purse, open palm, both chests, what a villager holds out and the
  mat of whoever waits, on every machine from the one text; steps this player's own hand; and plays coins by how the sums changed, so all hear the same.
- **The hand:** pressed on the purse and held 0.35 s it is open for as long as it is held; let go over something in `over` (a chest with its lid up, a price, a
  villager's hand) it goes there, else it is away. `Sailor.PurseHand` says so to the body (`OpenPalm`) and to the others (two bits of `NetSailor.hands`).
- **The host** (`Palms`, `LookAtTheHands`): whose purse is open, the lids (up as an open purse comes near or by a hand, down 3 s after everybody is 2.4 m off),
  and the thing let go before its asker or on their mat.
- **The villagers:** `VillageHands` (`../../City/Game/`) is between: `Asked` is filled here, `Out`, `Stands` and `Folk` there, `Tell` says what came of it. No
  `-talk`, no jobs.
- **Where:** `HoardPlaces` (the chest under the shelter, the mats by the doors; the core tests it), `StrongboxAboard` (`../../Boats/`).

## The asks that send a crew out (#1569, `-asks-that-send`, off)

- **`SeaSentOver`** reads the sea on a low worker (it waits for `-somebody-knows` to know who lives where; without that switch no ask has a question) and once a second feeds the chart to the asks (the host) and the marks to the sheet (everybody).
- **The chart held up** (`LookAtTheCharts`, five times a second on the host): anybody's, within 3 m of a board on the flat, does every ask there that waits for it. It is taken up at the lectern in the village or by the ship's wheel; the pay is a hand on the token after. While one's own chart is up, and in the frame it is put away, one's hands are on no token (`BehindTheChart`): the same press would give the ask back.
- **Who speaks:** the grown one nearest, within 12 m, says the question as the token is taken and the answer as the chart is up (`VillageHands.SaysOfTheBoard`, `TalkRound.SaysOfTheBoard`; the words from the asks' own text on every machine). Needs `-talk`.
- **A save made with it on** opens with it off: such a token hangs by its ribbon with a plain picture and is given back by a hand.

## Two villages (#1728)

- **A stand a place** (`TradeStand`), both with a board; every look at a board or a mat asks `CrewAsks.AsksOf(place)`. `VillageTrade.Board(plan, isle)` and `Stall(plan, isle)` are for any village whose plan has the two as pieces.
- **A friend there and the host elsewhere:** `NearIsleInWorld.Laid` hands the village's plan while a friend is within 600 m, though nothing is raised here, so the stand is there and the mats are looked at. What a friend lets go lies on the
  height the plan has (`LooseThings.HeldOffGround`), which is the mat's to a hand's breadth (`VillageTradeTests`), and `Keep` lays it down properly.
- **`ParcelKin`**: which of four families a parcel is between, by the seed and the day. `ParcelGoes` tells the talk (`VillageHands.ComesTo`, a deed of `CrewWatched.OfOne`), and whoever it is speaks up if they stand within 6 m; else they say it at the next raised hand.
- **Wet:** the sea wets a parcel in `LooseThings`, the rain here, once a second (`Parcels.RainWets`: not in a hand, not aboard a raft with its shelter). `Loose.Wet` is saved.

## Gotchas

- What moves (a palm, the ship's box) is handed to `TradeHands.Step` each frame, never put in `hands.all`, which is five times a second.
- A purse let go as the menu opens, or as the player falls in the water, is put away and pours nothing (`OpenHand.Did.PutAway`).

- `hands.all` is made again only a few times a second; a deed carries what the hand saw, so a late hand closes on nothing.
- The mats keep a round thing from rolling (`Keep`): the board's mat lies on up to 18 degrees of slope.
- A player's purse goes by the save's own key for them (`OwnRafts.MyKey`, `IShared.Key`), never by their number in the session.
- **Ready before it stands (638):** nine tenths of the 0.1 s the board and the stall took a minute after every start was code met for the first time: `TradeReady.GoneThrough` goes through a day of trade on a worker first (`TradeInPlay.MadeReady`), the shapes are `TradeShapes` by `KitComes`, a purse, a palm or a chest is made at once, one a picture. A new thing drawn here: put it in `GoneThrough` too. Marks: `TradeInPlay.Stands`, `.Begun`, `.Errands`, `.Show`, `KitComes.Raise`, `HandsAndPurses.Make`.
