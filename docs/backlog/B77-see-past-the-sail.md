# B77. See past the sail when it is in the way

**Size:** S · **Milestone:** M1

## Goal

The user's playtest, 2026-11-17 (`docs/playtests/2026-11-17-the-users-first-playtest.md`): "When I'm on the raft sailing, the sail is just in my way and I can't see where I'm going. I get that's sort of how it would really be, but it's super annoying. Can we do some dithering on it so we can see through the sail?"

## Build

1. Where the sail stands between the eye and what is ahead, close to the camera, draw it see-through: a dither (screen-door pattern) fading the sail out near the view's middle and where it is within a few metres of the eye, so the way ahead shows through. Only for this player's own view; others see the sail whole.
2. The sail still reads as a sail at its edges and from further off; its shadow and how it pulls are unchanged.

## Done when

- Pictures aboard the raft under sail, looking ahead past the sail, before and after (`docs/backlog/pictures/B77/`); in the after, the island ahead visible through the sail (a contrast number).
- From another boat or 10 m off, the sail looks as before; no flicker in a film (`tools/film.mjs`); frame rate; the check layers the change touches.
