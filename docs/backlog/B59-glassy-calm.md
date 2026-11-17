# B59. Glassy calm: the wind dies and the sea turns to glass

**Size:** M · **Milestone:** M1 · **Needs:** B50 (storms as a layer), B55 (the home waters)

## Goal

The user, 2026-11-17: "glassy calm, fog and land breezes, write them up."

Now and then the wind dies away and the sea goes flat as a mirror, with
only a long, slow swell moving under it. The sail hangs; you row, or you
wait. It is the opposite of a storm and as much a part of the sea: lovely
to look at, a problem for a crew far from land, and something to read
coming.

## Build

1. **Calms**, from the seed and the clock like the storms (D2): over a
   region some kilometres across, the wind falls to nothing for a while.
   Settings beside the pace's: how often a place has one (default about
   once every 2 days of the day's length), how long it lasts (default 4 to
   8 minutes), how wide (default 6 to 12 km). Never with a storm overhead
   or coming; in the home waters as often as anywhere (a calm is peace).
2. **Its warning signs**, in order, from at least 3 minutes before: the
   wind easing step by step, the small waves dying so the water turns
   smooth and oily in patches before it is glass, the clouds standing
   still and flattening. After it, the wind comes back as a darkening of
   the water from one side (a gust's sign, D12).
3. **The sea in a calm:** the wind's small waves (`SmallWaves`) and the
   foam go to nothing; the wave set's wind sea dies down as it remembers
   the wind (D12, unchanged); the swell stays. Reflections are sharp: the
   sky, the clouds and an island stand in the water.
4. **The boat in a calm:** a sail gives no push; rowing is unchanged; a
   boat drifts only with the swell.
5. The starting wind (B35) still blows on the first trip: no calm in its
   way until the crew has landed.
6. `tools/weather.mjs` forecasts calms; a second player takes the host's;
   a save keeps the settings. "Calm" in the glossary, a line in D11's
   "As built", every setting in `unity/CLAUDE.md`.

## Done when

- Over 60 hours of play (`weather.mjs`): at the village, the crossing's
  middle and three places 20 km apart, the count of calms, each one's
  length, and that none overlaps a storm (a table in the log). Between 0.5
  and 2 times the setting's rate at each place.
- In a calm's middle: the wind under 0.5 m/s; the small waves' height
  under 2 cm; foam none; the swell's height within 10% of before.
- The warning signs in order for the first five calms at the village,
  the first at least 3 minutes before (numbers).
- A raft under full sail in a calm: speed under 0.2 m/s after a minute;
  rowed by one player, the same speed as on a still day today (numbers).
- Pictures for the user in `docs/backlog/pictures/B59/`: the sea coming
  calm, glass with the island reflected, and the wind coming back.
- The forecast exact (a calm in play within 30 s of the tool's time); two
  players (`pace.mjs net`); a save keeps the settings.
- The first trip's lines in the scripted run unchanged (no calm in it);
  the always-checks; frame rate (the curator's 7% rule); lint clean.

## Not in this task

- Currents that carry a becalmed boat; thirst and food on a long calm.
- Choosing the final numbers: the user's, by playing.
