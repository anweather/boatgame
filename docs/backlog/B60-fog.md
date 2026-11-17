# B60. Fog: the sea closes in and you find your way by sound

**Size:** L · **Milestone:** M1 · **Needs:** B05 (sound), B59 (calms)

## Goal

The user, 2026-11-17: "glassy calm, fog and land breezes, write them up."

Fog is cloud lying on the sea. In it you see a few dozen metres, the
horizon is gone, and the island you were steering for is gone with it. A
crew finds its way by what it hears (the surf on a reef, the birds over
their island, a crew mate's horn) and by what it already knows. It is the
weather most made for a game about finding your way (`docs/IDEAS.md`:
"Fog: cold air, a still sea; steer by sound").

## Build

1. **Fog banks**, from the seed and the clock (D2), drifting slowly with
   what wind there is: most often in the hour round dawn and after rain,
   in light winds only (none at wind level 3 or more; a stronger wind
   tears it away). Settings beside the pace's: how often (default about
   once a day of the day's length at a place, some days none), how long
   (default 3 to 10 minutes), how thick (how far you can see at its
   thickest, default 40 m). Allowed in the home waters (fog is not a storm).
2. **Its warning signs**, from at least 3 minutes before: the wind
   falling light, a haze growing over the water so the horizon softens
   and far islands fade, the light going white and flat, then a grey wall
   seen coming over the water.
3. **How it looks:** distance fades to the fog's grey; the sun a pale disc
   or gone; lights (the village's torches and fire) glow as blurs further
   off than shapes can be seen; things loom dark before they are clear.
   Its frame cost within the curator's 7% rule.
4. **How it sounds:** the surf, the birds, the village's fire and voices
   and the horn carry as they do on a clear day (fog does not muffle them,
   B05's levels), and the direction they come from is clear, so a crew can
   steer by them. Nothing new is drawn on the screen.
5. `tools/weather.mjs` forecasts fog; a second player takes the host's; a
   save keeps the settings. "Fog" in the glossary is updated, a line in
   D11's "As built", every setting in `unity/CLAUDE.md`.

## Done when

- Over 60 hours of play (`weather.mjs`): fogs at the village, the
  crossing's middle and three places 20 km apart, each one's length and
  hour; most (over half) within an hour of dawn or after rain; none at
  wind level 3 or more (a table).
- In a fog's thickest part: how far a dark shape can be told from the fog
  (a contrast measure, by script) within 25% of the setting; at 3 times
  that, nothing to be told; the village's fire seen as a glow from at least
  4 times that.
- The warning signs in order for the first five fogs at the village, the
  first at least 3 minutes before (numbers).
- By sound, by script: in fog, 150 m off the home island's reef, the surf's
  level and its direction from the listener against the true bearing
  (within 20 degrees), and the same for the horn at 100 m.
- Pictures for the user in `docs/backlog/pictures/B60/`: fog coming, in
  it, the village's fire through it; a short recording or a list for the
  user of what can be heard.
- The forecast exact; two players (`pace.mjs net`); a save keeps the
  settings; the first trip's lines in the scripted run unchanged (no fog in
  it); the always-checks; frame rate in fog and out (the 7% rule); lint
  clean.

## Not in this task

- A chart or a compass; fog at night (it is allowed; its look is judged
  by the user).
- Choosing the final numbers: the user's, by playing.
