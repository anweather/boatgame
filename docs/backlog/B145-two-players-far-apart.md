# B145. Two players far apart, one in a great storm

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-19: "if I were playing multiplayer, would I be able to have one person in one part of the
world in a huge storm and the other in clear water?" The weather is a function of the seed, the clock and the
place, so each machine knows it everywhere. The waves may not be: each machine builds one wave set for the
whole sea from the wind's last minutes where its own camera is (`Sky.Past`, `SeaWaves`), so a far boat moved on
a machine whose player is in a calm would float on calm water. Measure what really happens before deciding
anything (X02).

## Build

1. A two-player run (`tools/net.mjs`) with the host in clear water at the village and the other player's raft
   25 km out under a great storm (and the other way round), holding on aboard.
2. Find and write down who moves each boat, and on which machine's sea; nothing changed in play.

## Done when

- A table, from both machines, every 5 s for 2 minutes: the stormy raft's height, tilt and place as each machine
  has it, the significant wave height each machine's sea has at that raft, and how far the two machines'
  rafts are apart.
- A short written answer in the LOG: who moves which boat, on which sea, and whether a far boat rides the wrong
  waves anywhere (and the same for swimmers and loose things).
- The check layers the change touches (a test tool only).

## Not in this task

Changing how the waves are made or shared: that is X02's decision, from these numbers.
