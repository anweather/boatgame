# The asks, the coins and the stalls in play (#1560, #1564, `-trade`)

## As a module (R25)

- **Is:** `Boat.Trade`: the hands on the ask board, the stalls and fallen coins, what is drawn of them, the steps of its days, the gull. Not the rules,
  the places or the looks (`../`, `Boat.Asks`: `TradeRound`, `TradePlaces`, `TradeThings`), not the village (`../../City/Game/`).
- **Faces:** none filled; it hangs itself on `LooseThings.Others`, `SpokenFor` and `CameAshore`, `VillagePeople.Watches`, `VillageTalk.Also` and `SpeaksUp`,
  `Shared.TradeAsked`. **May reference:** `Boat.World`, `LandPlan`, `Goals`, `Kit`, `KitDrawn`, `Materials`, `Asks`, `IslandMaker`,
  `Sky`, `Land`, `Boats`, `Talk`, `City`.
- **Shaders:** none. **Scene part:** none (everything is made at run time). **Tests:** `core/Tests.Integration.Islands/VillageTradeTests` (`VillageTrade`),
  `core/Tests.Asks/TradeRoundTests` (what it calls).
- **Prove a change:** those two, `node tools/work/lint.mjs`, `node tools/check/unity-compile.mjs`.

## How it goes

- **The switch:** `-trade` with `-home-village-made` (`HomeVillageLaid.Trades`); without the made village it does nothing, for the old village has no board
  and no stall. It is a part of `-all-new`. With `-raft-made` too the raft starts bare and earns its steps (`RaftMadeShown.Earned`).
- **`TradeInPlay`** steps the crew's one book (`CrewBook.Here.Asks`, opened, saved and told by `City/Game/CrewBookInPlay`) on the host. **`TradeStand`** is a place to trade: `Stand(new TradeStand(place, frame, mat))`, and its stall in
  `CrewAsks.stalls`. **`TradeHands`** is what an empty hand is on. **`TradeGoods`** says which loose thing is which good.
- **A new stall in a few lines** (the ordinary islands', `-island-homes`): a class that is an `IStall` over their rules, put in `asks.stalls[key]`; when the
  place is drawn, `TradeInPlay.Instance.Stand(new TradeStand(key, new TradeFrame(foot, facing), new TradeMat(TradePlaces.Trading.middle, 1.8f, 1f, ground)))`, and
  `Gone(key)` when it is let go. `AsksSaved` needs a line for its village, as it has for the near one.
- **What is given is the village's at once**: the loose thing goes and a likeness lies on the mat till the day turns, so nothing is counted twice.
- **Coconuts** (#1559): `Land/Coconuts` says where, `Land/CoconutsLying` draws and offers them; only the trade begins them.

## Gotchas

- `hands.all` is made again only a few times a second; a deed carries what the hand saw, so a late hand closes on nothing.
- The mats keep a round thing from rolling (`Keep`): the board's mat lies on up to 18 degrees of slope.
- A player's purse goes by the save's own key for them (`OwnRafts.MyKey`, `IShared.Key`), never by their number in the session.
