# K25. Treasure is sold as a good, never minted

**Size:** S · **Milestone:** Later · **Needs:** K22 · From the research, 2026-11-24.

## Goal

Treasure found (pearls, ambergris, a wreck's bell) is sold to a settlement for the coins it holds, so it adds no money
to the world; its own price falls as more is found and the buyer's chest runs dry. Minted as new coins it made the money
11.7 times as much in a game year and doubled every price (`node tools/loop/money.mjs treasure`).

## Done when

- A test: selling a hundred pearls leaves the coins in the world unchanged and the pearl's price lower than the first.
