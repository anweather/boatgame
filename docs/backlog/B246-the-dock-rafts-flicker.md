# B246. The rafts at the dock flicker and can't be used

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.10 (three players)**

## Goal

The user: "The boats on the dock were doing a very rapid flicker and they didn't seem usable." In a three-player
game the moored rafts (B215) flickered fast, and no one could take one. Likely the machines fighting over the
rafts' place (each setting it), or the mooring and the sea pulling them each frame.

## Build

1. Reproduce with `net.mjs`, three players if it can, else two; film the moored rafts from the host and a joiner.
2. One machine owns each moored raft until a player takes it; the others follow it smoothly. Taking one works from
   any player.

## Done when

- The film before and after from each machine; a joiner takes a moored raft and sails it.
- The check layers the change touches; the two-player runs (moored mode).

## Leads (the PC, 2026-11-22, stopped before a result)

- No fault seen by reading `Boat.Stow`, `Settle`, `Ride` or `NetBoat`'s copying.
- The players each had a raft of their own, so they likely asked for them from the debug panel. Giving one out
  can take a moored raft from the dock: reproduce with three players each asking for their own raft, then look at
  the dock (`net.mjs <folder> 60 local warp` compares own rafts 2 and 3 but doesn't ask for them).
