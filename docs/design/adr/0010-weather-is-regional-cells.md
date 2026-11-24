# D10. Weather is regional cells from the seed (2026-11-14)

**Status:** Proposed (first pass in the sailing test); its cells are now
the smallest of D11's three sizes (D11, "As built"): they live 30 to 40
minutes, are born on cold fronts and in warm sectors, and move with their
low, not with the wind. The rest stands.

- **Decision:** the weather is a handful of **weather cells** tens of
  kilometres across, drifting with the wind over the map (`WeatherCells`).
  Each lives out a life of about 40 to 55 minutes: it **builds** (cumulus
  growing into towers), then either becomes a **storm** (a dark
  cumulonimbus with an anvil, a grey sheet round it, rain under it) or
  **dissipates**. When it's gone another is born elsewhere. Between cells the
  air is damper or drier by region: clear sky, fair-weather cumulus, grey
  sheets of stratocumulus.
- **Where you are, the weather is felt:** the wind and the sea follow it in
  half steps of wind level (sail under a storm and you're in a gale with a
  high sea), the sun dims under cloud and the haze thickens in rain.
- **It's a pure function of the seed and the shared clock** (D2, D3): every
  player sees the same storms, and it's the same next time. Nothing is
  rolled. A storm always builds for minutes first, where you can watch it:
  the warning sign (D2). The readout names what's overhead and the nearest storm
  clouds by bearing and distance.
- **Why:** the user wants weather patterns, not one sky: clouds that build
  and sometimes break into a dark storm, sometimes fade, sometimes storm in
  another part of the map; regional, not hyper-local. It makes the sky
  something to read and route round, which is the game (docs/design/IDEAS.md, "Read
  the sea").
- **The air (phase 1 of `docs/design/reports/Realistic sky and weather.md`):** the sky
  is Earth's atmosphere (Hillaire 2020): blue by day, gold and pink at dusk,
  the sun coloured by the air for the scene and for each cloud at its own
  height, so a distant anvil glows after sunset. The time of day is a
  number on `Sky` for now (the test's 9 and 0 keys); it should come from the
  shared clock.
- **The clouds' own pass (phase 2):** traced at half resolution by a URP
  Render Graph feature with a moving start each frame, blended into a
  history reprojected by the camera's turning (a rocking boat is fine), so
  the grain is gone; detail and step size scale with distance (fine billows
  overhead, coarse steps at the horizon).
- **Not yet:** the swell from a distant storm arriving before its wind
  (IDEAS's warning sign), lightning and thunder, wind direction turning round a
  storm, the sea darker under it, a time of day.
- **Reopen if:** steps in the sea's wind level feel like jumps, or storms are
  too common or too rare to plan round. The numbers are in `WeatherCells`
  (period, the share that become storms, radius).
