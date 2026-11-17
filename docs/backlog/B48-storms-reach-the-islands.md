# B48. Storms can reach the islands

**Size:** M · **Milestone:** M1 · **Needs:** B43 (the weather's pace and the forecast tool)

## Goal

The user, 2026-11-16: "Yes storms should be able to reach the island."
A crew near home meets real storms from the weather, with their warning
signs, at a pace that can be tuned.

## Now

- Found by B43: with the world's seed as it is, no storm passes over the
  village, the starting island, the first crossing or the storm skip point
  in 30 days of weather (the strongest anywhere there was 0.06 of a
  storm). Places 8 to 56 km to one side get one to a few storms in two
  days; the other side gets none.
- Why: the lows and highs sit on a fixed staggered grid (100 km along, 120
  km across) that drifts in one fixed direction (`Sea/WeatherCells.cs`:
  `GridAlong`, `GridAcross`, `Steering`, `Jitter` 0.12). A low stands
  within 12% of its slot, and storm cells are born only on a low's cold
  front and in its warm sector. So every place keeps the same distance to
  the side of the lows' tracks for ever, and the home waters happen to lie
  between tracks.
- The storm skip point (F8) forces a storm by hand for that reason.
- `node tools/weather.mjs [place]` prints the weather ahead for a place
  (B43), and the weather's pace and start can be set (`Sea/Pace.cs`).

## Build

1. **Let the lows' tracks move sideways over time**, so that every place
   is crossed by storms now and then: a slow drift or sway of the grid
   across the steering way, or lows that wander within their slots by much
   more than now, or tracks that differ each time a slot's low is born
   again. Choose the simplest that meets "Done when"; say why.
2. **Everything still comes from the seed and the clock** (the no-chance
   rule, D2): the same seed gives the same storms on every machine, and
   `tools/weather.mjs` forecasts them exactly.
3. **How often, as numbers in one place** (beside the pace's): about how
   often a storm passes over a place (aim: one in two to four game days at
   the default pace), and a quiet spell at the start of a world (aim: no
   storm over the home waters in the first 40 minutes).
4. The storm skip point may stay forced; say if the real thing could
   replace it.
5. The decision record for the weather systems (D11) gets its "As built".

## Done when

- `node tools/weather.mjs` over 30 game days, at the village, the starting
  island, the middle of the first crossing and three other places 20 km
  apart: each sees between 6 and 20 storms (a storm: `storm` over 0.5
  overhead), none in a world's first 40 minutes at the two home places.
  The table is in the log.
- A storm that reaches the village, by script in play: its warning signs come
  in order before it (the high veil, the grey veil, the towers; the wind
  rising), and the time from the first warning sign to the storm overhead is at
  least 8 minutes at the default pace. Numbers for each.
- The forecast is exact: for three storms, the time the tool gives and
  the time it arrives in play agree within 30 s.
- Two players see the same storm at the same time (`pace.mjs net` or the
  two-player report: `storm` within 0.02 between machines).
- The first trip is unharmed: the scripted run's first-crossing line is
  what it was (the starting wind holds), and the scripted run repeats
  (`repeat 2` agrees with itself). Its other lines will change, since the
  weather has: list them.
- The frame rate is not worse (three views within 3%).
- The always-checks, both lint rules clean.

## Not in this task

- What a storm does to the village (a story idea of the user's: see the
  backlog's "later").
- How a storm looks (B07) or sounds (B05).
- Storms the raft cannot survive near home: if the first real storm at the
  village flips over a moored raft, say so; do not tune it.

## Notes

- For the user to tune by playing: how often, and how long the quiet
  start lasts.
