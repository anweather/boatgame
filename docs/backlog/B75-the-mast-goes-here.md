# B75. Picking up the mast and where it goes are obvious

**Size:** S · **Milestone:** M1

## Goal

The user's playtest, 2026-11-17 (`docs/playtests/2026-11-17-the-users-first-playtest.md`): "I can't figure out how to put the mast on the raft. I can put the logs on, but I don't know how to put the mast on, so let's figure that out and make it more obvious." And, after: "Also can't figure out how to pick up the mast or place it."

## Build

1. Find why a player cannot pick up the mast where it lies (on the starting island's far side, with its sail): can the aim ring be found on it, from how far, with one hand or two, and is it hidden or awkward to reach? Make picking it up as plain as picking up a log. Then find why a player holding the mast cannot see where to let it go (the raft's frame, its mast's socket, the order: logs first). Say what the player saw.
2. Make it plain without words (no words on screen): while a hand holds the mast, the aim ring and its grab icon show on the mast's socket on the raft whenever the player looks near it, and letting go anywhere near the socket steps the mast. While logs are still missing, the socket shows nothing and the empty log places do (say how).
3. Holding a log shows the next empty log place the same way.

## Done when

- By script: walking up to the mast where it lies, the aim ring shows on it from the same distance as on a log, and one hand (or the hands it needs, said plainly by the grab icon) picks it up.
- By script: holding the mast with all logs laid, looking within 20 degrees of the socket from 3 m, the aim ring is on the socket (a number: the angle at which it first shows); letting go there steps the mast.
- Holding the mast with a log missing: the empty log place shows, the socket does not.
- Pictures of each for the user (`docs/backlog/pictures/B75/`); the check layers the change touches.
