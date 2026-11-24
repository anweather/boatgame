# K26. The cities' own coins

**Size:** M · **Milestone:** Later · **Needs:** K22, K24 · **The user, 2026-11-24:** one coin first; this later.

## Goal

Once the far voyages exist, each great city mints its own coin; the rates float a little each game day toward what each
coin buys and with what the money changer takes and gives (3%), posted on each city's board. In the prototype the five
rates settle in 30 days between 0.84 and 1.20; a city that mints treasure falls to 0.40 in 90 days; a forged coin, 0.5%
more a day, falls from 1 to 0.63 in a year (`node tools/loop/money.mjs factions`).

## Done when

- A test: each city's coins are conserved apart; a coin made more of falls against the others.
