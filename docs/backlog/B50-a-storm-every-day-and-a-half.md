# B50. Days of 20 minutes, a storm about every day and a half, and the stormy seas

**Size:** L · **Milestone:** M1 · **Needs:** B48 (storms reach the islands), B43 (the pace settings)

## Goal

The user, 2026-11-17: "A full game day might be too long, 48 minutes.
Let's assume that the session is an hour. Maybe we should have 20 minute
days and then have a storm every day and a half so we have a mix of
daytime storms and nighttime storms. Make sure it's all configurable so
we can tune it."

In an hour of play a crew lives through three days and nights and meets
about two storms, some by day and some by night. Every number is a
setting.

And, the same day: "maybe there's a place in the world that is the stormy
seas and it has constant storms going on." One region of the map where a
storm is nearly always overhead: a place to dread, to skirt, and to steer
by, since its cloud and lightning stand on the horizon from far off.

And: "maybe we add an intensity dial for storms too ... more frequent
lesser storms, then a big storm every certain while, so we could have
light rain versus huge waves and lightning." Most storms are small; now
and then a great one comes; and the whole range can be turned up or down.

## Now

- A day is 48 minutes by default (`Sea/Pace.cs`, day length; settable in
  `pace.json`, on the command line and on the debug panel).
- Storms now reach every place (B48), but rarely: about 9 or 10 in 30
  days **of play time** at the village and the starting island, the first
  at the village after 2 days 5 hours of play. That is one about every 70
  hours; the user wants one about every 30 minutes.
- Why so rare: storms are born only on a low's cold front and in its warm
  sector, the lows sit on a grid 100 by 120 km and drift at 20 m/s, and a
  place meets at most 6 or 7 cold fronts in 24 hours. B48's builder
  judged that moving the tracks cannot close the gap; the weather's
  design (the weather-systems decision, D11: "one or two towers in view")
  has to give.
- The weather's pace setting hurries everything together, so it cannot do
  this alone: at the pace needed, a storm would pass in seconds.
- B48's numbers beside the pace's: `TrackSpread` 0.5, `StormShare` 0.75,
  `QuietStart` 2400 s.

## Build

1. **The default day is 20 minutes.**
2. **How often a storm comes is its own setting**, in days: 1.5 by
   default. Change how the weather makes storms so that a place meets one
   about that often, whatever the day length and the weather's pace are
   set to (the interval follows the day length: 1.5 days of 20 minutes is
   30 minutes). Choose how: smaller, quicker, closer systems; storms of
   their own between the fronts; or another way. Say why, and write it
   into D11's "As built" with what was given up.
3. **A storm keeps its shape in time whatever the interval:** settings for
   how long one lasts overhead (default 4 minutes) and how long its warning signs
   come before it (default at least 6 minutes from the first sign), so
   that a shorter interval does not make storms that pass in seconds or
   arrive unannounced. Every storm has its warning signs in order; none comes
   bare (B48 found one that did: no veils, towers and wind only).
4. **By day and by night:** the times of day storms come at are spread,
   not locked to one hour, with the interval at 1.5 days and at other
   values.
5. **The quiet start** is a setting in days (default 1: no storm over the
   home waters in a new world's first day).
6. **Nothing random** (the no-chance rule, D2): the same seed and
   settings give the same storms on every machine; `tools/weather.mjs`
   forecasts them exactly; a second player takes the host's settings; a
   save keeps them.
7. **How often storms come is a value of the place, not one number for
   the world.** Everywhere it is the setting above, but for **the stormy
   seas**: one region, placed by the seed, where a storm is overhead
   nearly all the time. Settings: how far from the home island its middle
   is (default 25 km), how wide (default 12 km across), and how stormy
   (default: a storm overhead 80% of the time inside it). Its edge is not
   a wall in the rules: the storms thin out over a few kilometres. Add
   "Stormy seas" to the glossary.
8. **Every storm has a size, from the seed,** on one scale from light to
   great:
   - *light:* rain, a fresh wind (about wind level 3), waves under 2 m,
     no lightning;
   - *middling:* a hard wind (about 4), waves to 4 m, some lightning;
   - *great:* a gale and more (5.5 and up), waves of 6 to 8 m, the sky
     black, lightning throughout.
   What a storm does (wind, waves, rain, lightning, how dark) all follows
   its size, smoothly between those.
   Settings: **how often a great one comes** (default: about one storm in
   five, not on a fixed beat), and **an overall dial** that scales every
   storm's size (1 as above; 0.5 makes the great ones middling; 0 leaves
   only rain).
   **The warning signs say the size:** a great storm's towers stand taller and
   darker and show lightning from further off, and its warning signs begin
   earlier, so a crew can tell from the sky which kind is coming. In the
   stormy seas, storms are mostly great (its own setting).
9. All of it beside the pace's settings: `pace.json`, the command line,
   the debug panel (F2), with what each number does in `unity/CLAUDE.md`.

## Done when

- With the defaults, over 60 hours of play (180 days) at the village, the
  starting island, the middle of the first crossing and three places 20
  km apart (`node tools/weather.mjs storms`): each place meets between 90
  and 150 storms (one every 24 to 40 minutes on average); the longest gap
  at any of them is under 90 minutes; none in a world's first 20 minutes
  at the two home places. The table is in the log.
- By day and by night: of each place's storms, between 30% and 70% have
  their middle at night (the sun below the horizon).
- With the interval set to 3 days and to 0.75: the counts follow (about
  half, about double, each within 25%).
- With the day set to 48 minutes and the interval left at 1.5: a storm
  about every 72 minutes (within 25%).
- Each storm lasts between 2 and 8 minutes overhead with the defaults; for
  the first ten at the village, the warning signs come in order and the first is
  at least 6 minutes before the storm. No bare storm in the 180 days at
  any of the six places (a count, by the tool).
- The stormy seas: at its middle, a storm is overhead between 70% and 90%
  of 60 hours; 10 km outside its edge the count is the world's own (within
  25%); the two home places are not inside it or within 8 km of its edge
  for any seed from 1 to 20 (a test). From the village, by script on a
  clear day, its storm towers are in sight in its direction (towers within
  the sky's drawing range that way, and a picture for the user in
  `docs/backlog/pictures/B50/`). With how stormy set to 0, the region is
  gone and the world's counts are unchanged.
- Sizes: of the 180 days' storms at the village, between 10% and 30% are
  great and at least half are light, and the gaps between great ones are
  not all alike (shortest under half the longest). For one light, one
  middling and one great storm in play at the same place: the wind level,
  the highest wave, the rain, and the count of lightning flashes, each
  rising with the size (a table). With the dial at 0.5, the greatest wave
  over the 180 days is under 5 m; at 0, no lightning and no wave over 2 m.
  `tools/weather.mjs` prints each coming storm's size.
- Told apart from the sky: for a light and a great storm coming, by
  script from 15 minutes out, the towers' height and the first lightning
  seen differ (numbers), and a picture of each coming for the user.
- The forecast is exact: three storms in play within 30 s of the tool's
  time.
- Two players: the joiner's storms are the host's (`pace.mjs net`), with
  the interval changed on the host.
- A save keeps the new settings; an older save loads with the world's own.
- The first trip is as it was: its line in the scripted run (the
  crossing, the gust, the row in, the new mast) is unchanged but for what
  the 20-minute day changes, said line by line; `repeat 2` agrees with
  itself.
- **What an hour of play is like, as numbers:** from a new world, for the
  first 60 minutes at the village: when each night falls and ends, when
  each storm's first warning sign shows, when it is overhead and when it has
  gone. In the log, for the user.
- The frame rate is not worse (three views within 3%).
- The always-checks, both lint rules clean.

## Not in this task

- What storms do to a moored raft or to a crew with empty hands (B48
  found a storm rolls a tied raft over): say what happens now, with
  storms this frequent; do not tune it.
- How a storm looks or sounds (B07, B05).
- The great storm of the user's story idea (S02).
- Anything to find or do in the stormy seas, and what a raft meets
  sailing into it (say what happens to one that tries; do not tune it).
- Choosing the final numbers: the user's, by playing.

## Notes

- With a storm every 30 minutes, lasting 4 and announced 6 or more ahead,
  about a third of all play is "a storm is coming or here". That is what
  was asked for; the settings are how it gets tuned.
- The scripted run's scenes in the weather's own wind will move. The storm
  skip point stays forced unless the real thing can replace it safely.
