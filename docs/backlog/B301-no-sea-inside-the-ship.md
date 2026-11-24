# B301. No sea inside the ship unless she is sinking

**Size:** S · **Milestone:** M1 · **Needs:** B261 · **The user, 2026-11-23, on the ship's first pictures**

## Goal

The user: "there's a bunch of water in the base of the boat. I'm not sure it's clipping through or how we make that happen, but we can't have water in the boat unless it's sinking." The lower deck sits under the waterline, and the sea's surface is drawn through her hull (`docs/backlog/pictures/B261/ship-lower-deck.jpg`).

## Build

1. See it wrong first, from the build: the lower deck, the cabin and looking down the hatch, in a calm, a 1 m swell and a fresh sea, heeled and level. Say why the sea's mask that keeps the raft's and canoes' insides dry does not keep hers (her shape under the waterline, the mask's size, her decks' height).
2. The sea is not drawn anywhere inside her hull's own shape, at any heel or pitch, seen from inside or from outside through a port, the hatch or the stern's windows; its foam, spray and wake neither.
3. Water she has truly taken in (over the rail, through open ports: B280) is drawn as her own water at its own level, lying in the lower deck and sloshing level as she heels; with none taken in, none is seen.
4. A guard from the build's own pictures: from set stands inside her, the share of pixels that are the sea's, in three seas.

## Done when

- The guard: 0 sea pixels inside her in a calm, a 1 m swell and the fresh sea, level and heeled 15 degrees; it fails on the tip before the change (the number).
- With 5 cubic metres taken in on purpose: her own water seen in the lower deck, level, and none with 0.
- Pictures before and after from the lower deck, the cabin and down the hatch: `docs/backlog/pictures/B301/`, for the user.
- The raft's and canoes' insides as before (their golden views).
- The check layers the change touches.

## Not in this task

- Sinking as a danger and what it costs (later).
