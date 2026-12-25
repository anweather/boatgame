# D15. The day runs by the clock, and the night sky is fixed by the seed (2026-11-15)

**Status:** Accepted (in force; built, see "As built"). **A day is 20 minutes**, not the 48 below (the user, 2026-11-17,
B50; `GameDay.Minutes`). Amended by D57 (the local hour and the sun's height by place) and D60 (how dark a moonless
night is)

- **Decision:** the time of day comes from the shared clock (D3): **a day is
  48 minutes** (the user, 2026-11-14; "maybe we go shorter on all, but
  later"), the same hour for every player. The night is not a black screen:
  it has a sky to steer by, and that sky is **the same every night for
  everyone** (D2): the stars are a catalogue from the world's seed, turning
  about a pole where one star stands still.
  - **The moon has a small moon of its own** (the user: not two moons). The
    moon goes round in a month of 8 days, rising later each night, and shows
    its phase by where the sun is; the small moon goes round it in 2.6 days,
    in front for half its round and behind for half.
  - **Night is dark but readable.** Deep in the night the light is the
    moon's, when it is up: the same air, clouds and sea, lit far more dimly
    and bluer, and the view adjusts (as it does at dusk). With no moon there
    are the stars, a faint glow in the sky, and black cloud against them.
  - **The year:** the stars rise a little earlier each night and come round
    in 48 days, so the sky at midnight changes with the season.
  - **Variety, on fixed dates** (the user): planets, meteor showers, comets.
    Not built yet.
- **Why:** night and the sky are how a crew without a chart finds its way
  (docs/design/IDEAS.md, "Lost", "Night"), the birds already live by the hour
  (D14), and a sunset at sea is most of why anyone goes sailing.
- **As built (2026-11-15, a first pass):**
  - **The clock** (`Sky`): `dayByClock` (on in play) sets the hour from
    `SeaClock`, starting at 10:00 (`startHour`). The test's `9` and `0` keys
    move the day on or back half an hour and it runs on from there. A tool
    that wants one hour to look at calls `Sky.SetHour` and the hour stands
    (`tools/views/sky.mjs`, `tools/views/water.mjs`, the benchmark's views).
    `Colony.hourStandsStill` follows it, so the birds' morning and evening
    streams are now the real ones.
  - **The stars** (`Sky.shader`, `Stars`): two sheets of stars on a cube
    turned with the sky, a few hundred bright and a few thousand faint, each
    with its place, brightness and colour from the seed; a mottled band of
    far stars; the pole star at the pole (north, as high as the latitude:
    15 degrees). They fade in as the sun goes from 2 to 12 degrees under.
  - **The moon and its small moon** (`Sky.NightSky`, `Body` in the shader):
    round bodies lit from where the sun is, so the phase is right by itself.
    Drawn four times the real moon's size.
  - **Whose light:** the sun's until it is 10 degrees down, then the moon's
    (at a fiftieth of the sun's when full: far more than the real one, since
    only part of the eye's adjusting is shown). The scene's one light turns
    to it, so the sea has a moon path and the boat a moon shadow.
- **Not yet:** planets, meteor showers and comets; constellations a crew can
  name (sixteen star groups to steer by are planned from the seed, #1598, and
  not drawn yet, #1599; the rest is a scatter: no names, no chart of them);
  the moon's pull (tides, D13's reefs dry at low water); glowing plankton in
  wakes; lamps; clouds lit by the moon from the side as well as they are by
  the sun; the weather's own ten minutes shortened to match.
- **Where the moon begins** (2026-12-24, `MoonStart`): 6.5 days into its month, a moon near full over a new game's first evening, so the
  first crossing by night is moonlit. The first night with no moon is the fifth, about 1 h 30 min of the world's clock on. A save keeps its own; one from before keeps the moon it had. `docs/design/studies/nights-one-can-play/README.md`.
- **A second switch to look at (`-short-nights`, the user decides):** six minutes of a day's twenty dark in place of 7.6, by the same one function.
- **A switch to look at (`-slow-sun`, 2026-12-23, the user decides):** the sun at a third of its pace within 7.5 degrees of the
  horizon, over and under, the rest of the day a little quicker; the day keeps its 20 minutes and noon, midnight, sunrise and
  sunset their moments. A sunset is 70 s in the hand where it was 24. One function (`SlowSun`) that the sun, moon, stars, lamps,
  birds, people, fogs, calms and afternoon storms ask. `docs/research/a-sunset-one-can-watch/README.md`.
- **Reopen if:** 48 minutes is too short to make a crossing in daylight (a
  raft takes an hour and a half for 6 km: every crossing has a night in it),
  or the night is too dark to play in on an ordinary screen.
