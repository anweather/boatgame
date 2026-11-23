# B259. The ship's sails only for speed: any set of them holds the heading

**Size:** S · **Milestone:** M1 · **Needs:** B256 · **The user, 2026-11-22**

## Goal

With two of the ship's three sails set (the middle and the fore), the ship pulls off course toward the wind: the
fore sail pushes the bow away (B256). The user: "Sails should only be for speed, so two up shouldn't throw off
heading."

## Build

1. Each sail adds drive along the ship's line; which sails are set changes the speed, never the turn. The tiller
   alone steers.
2. Keep the speeds B256 measured for one, two and three sails.

## Done when

- With every set of sails (each one alone, each pair, all three) the ship holds its heading with the tiller
  centred, in a fresh wind from 40 to 180 degrees off it; the heading's drift over a minute for each.
- The check layers the change touches; two players.
