# K22. The closed economy in the core

**Size:** M · **Milestone:** M2 · **Needs:** nothing · **The user, 2026-11-24:** "Trade should be an economy. I want a closed economy game."

## Goal

Every coin in the world is counted. Each settlement's people make goods by their jobs from what their island has and
use goods every game day; a good's price follows its stock against its need; each settlement keeps a chest, pays its
asks from it, buys a crew's goods with it and takes what a crew spends. No coin is made or lost but those strewn at sea.
Prototyped in `tools/loop/economy.js`; the runs and the research are `docs/studies/closed-economy-research-2026-11-24.md`.

## Build

1. The settlements, their people's jobs, stocks and chests in the core (D9: integers, data apart from systems), one step
   a game day in a fixed order.
2. The price from stock against a week's need, times the goods' worth, between a quarter and four times; buying past
   what a village can spare drives it up (the user: "supply and demand kick in"): try the ratio to the power 1.5.
3. Asks paid from the giver's chest (a broke village pays what it can); the trade ships buy cheap and sell dear on the
   city lanes and spend their profit in port.

## Done when

- A test: the coins in the world the same at every step over 40 hours of the computer crew (the prototype's 134,660).
- A test: the same seed plays the same; buying a village's whole stock of a good costs more for the last than the first.
- The computer crew earns the canoe and the ship in about the prototype's hours (4 and 8 at the tuned pace).
