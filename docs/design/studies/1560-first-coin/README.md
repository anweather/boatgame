# The first coin: the board, the stall and the raft that is earned (#1560, #1564, `-trade`)

Behind `-trade`, off; it needs `-home-village-made` (the old village has no board and no stall) and is a part of `-all-new`. Not yet seen in Unity.
The code's guide: `unity/Assets/Boat/Scripts/Asks/Drawn/CLAUDE.md`. The first hour, a line a deed, on five worlds: `first-hour.md`
(`dotnet run --project core/Islands -c Release -- first-hour <folder>`). The pictures: `pictures/`, from `views.json`, by
`node tools/kit-bench/scenes.mjs docs/design/studies/1560-first-coin/views.json <folder>`.

## The raft's eight steps: bought, given, or the crew's own

With `-raft-made` and `-trade` the raft begins bare.

| Step | How it is had | In play |
|---|---|---|
| The woven mat and the box | given by home for the crew's first job: rolled, on the giving mat | yes |
| The cargo rack | bought at home's stall after two jobs, 60 bronze: a bundle of poles | yes, to look at: what she carries does not change yet |
| The shelter with its cask | bought there, 90 bronze, with six flax lying on the trading mat: a roll of thatch and poles | yes, to look at: no rain kept off, no longer hops yet |
| The lamp | given by the first people the crew lands among after dark | yes, at the near isle (`-near-isle`) |
| The line of drying fish | the crew's own: three fish landed once the lamp's pole is there | yes, to look at |
| The painted sail | two pots of dye from a city | no: no city sells yet |
| The carved post | given where the crew lands a third time | yes, at the near isle |
| The small things | one from each city or friend | no |

What is bought or handed over is a thing in a hand: carry it to the raft and let go over her deck.

## What clashed with the made village

- The board does not stand by the fire: it stands 27 m from it, by the way up from the dock, and the fire's light does not reach it. A gourd lamp now hangs at its end.
- The keeper stood in the middle of his own counter. With the switch he stands behind it, and the two cloths that hid his face are gone.
- Two stays of the sail walk came down through the giving shelf and the trading mat: they lead aside now.
- One post of the sail walk stands right in front of the stall. Left as it is.
- The ground under the board's mat falls up to 18 degrees, so the mats keep a nut from rolling away.
- The painted papers, the baskets and the heap of coconuts gave way to real tokens and real things.

## Another place's stall

The near isle's stands on the same lines (flax for sale; salt is no thing in a hand yet). For the ordinary islands (`-island-homes`), whose rules are made on
their own branch: a class that is an `IStall` over them, put in `asks.stalls`; `TradeInPlay.Instance.Stand(new TradeStand(key, frame, mat))` when the place is
drawn and `Gone(key)` when it is let go; and a line in `AsksSaved` that opens it again.

## For the builder with Unity, in this order

Start line: `-aboard -home-village-made -people -talk -raft-made -near-isle -trade`

1. `node tools/make/compile.mjs`, then a build. No scene part and no shader changed.
2. `node tools/views/views.mjs tools/views/near/1560-first-coin-views.txt <folder> --game -trade --game -home-village-made --game -people`, beside `pictures/`: the
   tokens read at 3 m by day and by the lamp; the mats lie on the ground with no edge in the air and no grass through them; the coins can be counted.
3. The log says how many coconuts lie, then `TRADE the board is laid`. The raft at the dock is bare: no mat, no rack, no roof.
4. Look at the coconut token and close a hand: a knock, a ribbon in your colour. Close again: it is given back. Take it again.
5. Pick up two nuts under the palms, one a hand; they are gone from the ground. Let go over the giving mat: each stays where it falls, a notch fills. One that is not wanted just lies there and can be picked up.
6. With every notch full the coins lie in the dish. Close on the token: a clink, and the Debug page says your purse. A rolled mat lies on the giving mat.
7. Carry the roll to the raft and let go over her deck: the woven mat and the box are there in one frame. Time that frame.
8. The Debug page, "Fifty bronze from the village's chest", twice. Close an empty hand on the sail: the coins before it go, the roll is in the hand. Fit it: half as big again. With too few coins the hand closes on nothing.
9. Lay a fish on the stall's mat, in the morning: Viri looks down at it and speaks once; coins lie beside it in a second. Close on the coins: sold. Lay another, take it back: the coins go.
10. The Debug page, "The gull, now", with a fish on the mat. Stand 3 m off: it circles about half a minute, stoops, stands on one leg, goes with the fish. Again, standing beside the fish: it takes one of the stall's.
11. After two jobs the rack and the shelter stand by the stall. The shelter wants six flax on the mat: the little bundles by its price turn green one by one.
12. Save with an ask half done, nuts on the mat, coins in the purse. Load: all as it was. Then an older save: a new board, nothing lost. Look at every `TRADE` line: "coins in all" is one number, but for once when the near isle's stall first stands.
13. Swim out with coins in the purse until you wash up: half are gone from it and lie in up to three heaps on a red scrap of cloth. Pick them up.
14. Sail to the near isle after dark and step ashore: the raft has its lamp. Lay resin on Maru's mat: coins. The coils and the salt on the counter, do they stand in the flax for sale?
15. Two players (`node tools/make/net.mjs <folder> 400 local`, both with the start line): one takes, the other lays, either is paid; both see the same tokens, ribbons, notches and coins; what is bought is in the hand that closed; one who joins late sees it all. Both close on one answer at once, ten times: ten sales.
16. The frame at the board and at the stall with and without `-trade`: `TradeInPlay.Update` and `CoconutsLying.Update` in the cost lines, and while the gull flies (it is made again every frame).

## Left out

- No purse to look at in the game: its sum is a row on the Debug page (#1563). Coins cannot be passed from one player to another, so one of the two should close on every token.
- Nothing is in the ship's strongbox yet, so nothing is lost with her.
- The stall trades day and night, whether its keeper is there or not. He speaks from his whole book, not only of what was laid.
- Coconuts can be bought for one bronze and given to an ask that pays three.
- The two play-mode scripts the issues ask for (`ask-board.mjs`, the stall's) are not written; the core's tests hold the same steps.
