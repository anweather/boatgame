# B73. A skip point to the glass sea, cycling day, dusk and night

**Size:** S · **Milestone:** M1 · **Needs:** B65 (the sea in a calm)

## Goal

The user, 2026-11-17, before a playtest: "let's add playtest points in the
cycle forward to the glass sea." A calm comes only now and then (B59), so
to look at the glass sea a playtester needs to get there at once, and see
it by day, at dusk and at night (the stars in it, B74).

## Build

1. **Shift F9** (beside F9, the open sea in fair weather): the raft on the
   open sea in the middle of a calm, the sea already glass, by day. Pressed
   again: the same calm at dusk, then at night, then by day again.
   In a session it is the host's, like the other skip points. A button for
   it under the debug panel (F2) beside the others.
2. The calm holds while you look (a few minutes), then the wind comes back
   as it would.
3. Debug only; nothing on the screen outside the debug panel; no new
   button in play (D7).

## Done when

- By script, each of the three presses: the wind under 0.5 m/s, the small
  waves under 2 cm, the sun's height (day, dusk, night as meant), and a
  picture of each (`docs/backlog/pictures/B73/`).
- Two players: the joiner goes along (`net.mjs` or `pace.mjs net`).
- The check layers the change touches.
