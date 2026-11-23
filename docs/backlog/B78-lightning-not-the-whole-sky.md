# B78. Lightning lights its own cloud, not the whole sky

**Size:** S · **Milestone:** M1

## Goal

The user's playtest, 2026-11-17 (`docs/playtests/2026-11-17-the-users-first-playtest.md`): "When lightning is happening the entire sky appears to flicker, and when time is sped up the clouds are just constantly flashing white, which is weird. It shouldn't be happening."

## Build

1. A flash lights the cloud it is in and the clouds near it, fading with distance; a far storm's flash is a glow on its own towers, never the whole sky. (B07 made each flash light the whole cloud deck a little: undo that part.)
2. With the game run faster (F5, Shift F5), flashes do not become a constant strobe: no more than a few flashes in view a second of real time, the rest skipped (they are looks only; the count by the game clock for the tools stays).

## Done when

- By script in a storm and with a storm 20 km off: the sky's brightness away from the storm jumps by no more than 2% at any flash (numbers); the storm's own cloud still lights.
- At 4 and 8 times speed: flashes seen per real second (a number, at most 3); a film shows no strobing.
- Pictures (`docs/backlog/pictures/B78/`); the check layers the change touches.
