# From the raft to the ship: what is drawn where, and who does what

For the builder with Unity, after #1654 to #1658's plain halves (branch `feature/1655-raft-to-ship`). The rules are in plain C# and
tested; nothing of them is in play or drawn yet. Every number is a field in `ShipPrice`, `ShipPieces.Five`, `RaftThings` or `Economy`.

## First, so that anything can be shown

| What | Plain half, there | Yours |
|---|---|---|
| The city in the crew's economy | `ShipCity` (place number, goods, fish, yard's offer), the last argument of `CrewAsks` and `AsksSaved.Parse` | Read the city nearest home off `WorldSites`, its goods and fish off its biome, its offer from `CityKinds.Yard`. Hand in the same one for a new game and for a load, or a text with a yard in it will not read |
| The save | `AsksSaved`, version 3: pieces paid, goods by the slip, the raft's things | Nothing beyond #1560's field for the asks' text |
| Two players | Each call is the host's to make: `PayTheYard`, `LayByTheSlip`, `stall.Buy` | A joiner's hand asks the host, as on the board (#1560) |

## The pieces on the slip (#1655)

Where: the nearest city's yard, on the cradle `CityBlocks.Slipway` draws (keel blocks and shores from `CitySlip.shipFrom` to `shipTo`). On
the giant's pontoon she is built afloat, so her keel and ribs need something to lie on there: decide with a picture.

`yard.Standing(now)` pieces are up, 0 to 5, and `yard.Rising(now)` (0 to 1) is how far the one in hand has come. `ShipParts.All` has every part
of her already, so a stage is a pick of its parts, not new art:

| Stage | Drawn, from `ShipParts` | While it rises |
|---|---|---|
| 1 her keel | the keel, the stem and the stern post | laid aft to fore |
| 2 her ribs | the frames (`Ribs`), which today stand only where a room shows them: she needs them her whole length | one pair at a time, from the middle out |
| 3 her planks | the strakes and wales (`Hull`), the stern's face | a strake at a time from the keel up, the pitch black and wet |
| 4 her deck and masts | the decks, beams, stairs, rails, rooms and masts | the decks first, then the masts under the sheer legs |
| 5 her sails and name | yards, furled sails, flags, lanterns; her name on the stern is new: nothing draws one today | the sails bent on, the name last |

- Goods lying by the slip (`yard.slip`): the crew's own logs, resin and rolled sails beside the head of the slip, as many as there are.
- The shipwrights: the yard's own crew works at her while `Rising` is over 0, and at their other work when it is 0.
- `Launch` at the quay when all five stand (`yard.ReadyAt`): the slip is bare again, `CityBoats.LayInYard` has her afloat.
- Two sets of parts at most should be drawn at once (what stands, and what rises); a stage is one mesh a look, as the boats are.

## The yard's quote (#1654)

Where: a board at the head of the slip, by the yard's door, read at 2 m like a token on home's board. `CrewAsks.Quote(player)` gives it; `Said()` is
the same in words, for the shipwright to say.

| Line | Shows |
|---|---|
| the piece | a small carving of it, and its price in coins (`CoinsLaid`) |
| each good | how many she wants as notches; those the crew brings filled in, the rest with the yard's price beside |
| what the crew's own goods saved | the coins that come off, laid apart |
| standing too low (`StandingEnough` false) | the city's mark, as many as are wanted, those earned filled in |

Goods let go on the ground by the slip are laid by it (`LayByTheSlip`; what she does not want stays the crew's). A hand closed on the piece's carving
pays (`PayTheYard`), or closes on nothing. No new button.

## The rack and the shelter (#1656)

| | At home's stall (#1564) | On the raft |
|---|---|---|
| **Cargo rack**, 6 silver | lies on the counter when `ForSale()` lists it (after two jobs at home) | two low rails across the logs aft of the mast with cross poles, lashed (`RaftParts.Lashed`); goods laid between them stay put. The logs' own float must carry 420 kg: check her waterline laden, and that she still sails (the study's sums say 13% slower at most) |
| **Shelter**, 9 silver and six flax | beside it, six flax's places marked before it; they must lie on the mat, and `Buy(..., out used)` names the bundles to take away | a bent-pole frame with a thatch over the stern half, a water cask lashed inside; clear of the steering oar, the sail's swing and the rowers. It keeps the rain off who sits in it |

Both are bought once and belong to the raft, not to a player. If she is lost, whether the things go with her is not decided.

**Reach** (`raft.ReachKm`, 8 or 14 km) is a rule of the asks and the study, not of the sea: the game stops no raft at 8 km. For the shelter to matter in play,
something must make the open water long without it: thirst, cold or tiredness. That is the user's to choose before the shelter is built.

## A fetch's pay (#1658) and the city nearest home (#1657)

Nothing to draw. On seeds 2 and up the kind of the nearest city may have changed since an old save (22 of seeds 1 to 200; seed 1 has not): a save on
one of them opens on a different city there. Its chart keeps the island.

## What to prove with Unity

1. It compiles, and the EditMode tests pass: new files under `Scripts/Goals/` (`YardQuote`, `ShipPieces`, `RaftThings`) and `Scripts/Asks/` (`ShipCity`).
2. A picture of each of the five stages at noon, from the head of the slip and from the quay, on the bone and the chalk city.
3. A film of one sitting: the keel paid for, a voyage out, and the keel lying there on the way back in.
4. The raft with both things on her: bare and laden, in a fresh wind; the scripted run's lines for her unchanged when she has neither.
