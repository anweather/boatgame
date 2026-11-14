# D11. Weather is systems, fronts and cells, and every cloud has its place (2026-11-14)

**Status:** Accepted (not built; the plan below is in order)

- **Decision:** the weather is three things at three sizes, each a pure
  function of the seed and the shared clock (D2, D3), and each cloud type
  appears where real weather puts it. This takes over from D10, which
  keeps its weather cells as the smallest of the three.
  - **Pressure systems:** a few **lows** and **highs**, far bigger than
    a weather cell, drifting over the map. The wind
    blows round them (its direction from where the systems are, its strength
    from how close together they are), so the wind turns as a system passes.
  - **Fronts:** each low drags a **warm front** and a **cold front**. What
    the sky is depends on how far ahead of or behind the front you are.
  - **Weather cells** (D10): showers and storms, now born where the air is
    unstable: along a cold front, in warm damp air, by islands in the
    afternoon. Never everywhere at once: one or two towers in view.
- **Every cloud type, and where it lives:**

  | Cloud | Looks like | Where | What it tells a sailor |
  |---|---|---|---|
  | Cumulus | Small heaps, flat bases | Fair weather, in a high, behind a cold front | Settled |
  | Towers (towering cumulus) | A piled mass kilometres tall | A building cell | A shower or a storm in minutes |
  | Cumulonimbus | A mountain with an anvil, rain under it, lightning | A cell that became a storm; a line of them on a cold front | Gale, rain, a high sea: go round |
  | Stratocumulus | A deck of cells with cracks of blue | Damp air, the edges of a high | Dull, steady |
  | Stratus | A low grey sheet without features; fog when it touches the sea | Warm damp air over the sea | Poor sight; land and reefs hidden |
  | Nimbostratus | A thick dark sheet, steady rain | At a warm front | Steady rain, wind rising |
  | Altocumulus | Small puffs in patches, high | Ahead of a front, or after one | Change coming |
  | Altostratus | A grey veil; the sun a dim disc | A few minutes ahead of a warm front | Rain soon |
  | Cirrus | Thin streaks, very high | Far ahead of a warm front; blown off an anvil | The first sign, about ten minutes out |
  | Cirrostratus | A milky veil, a halo round the sun | Ahead of a warm front, after the cirrus | A front is coming |
  | Cirrocumulus | Fine ripples, very high (a mackerel sky) | Ahead of a front | Change coming |

- **A warm front passing**, in order: cirrus, then cirrostratus (the halo),
  altostratus (the dim sun), nimbostratus and steady rain with a rising
  wind, then the wind turns and it's warm, damp and dull (stratus,
  stratocumulus). **A cold front passing:** a wall of towers and
  cumulonimbus, a squall and a sudden turn of the wind, then cold clear air
  with small cumulus and far sight. Both are sequences a crew can learn and
  act on: the signs (D2).
- **Storms are more than a cloud:** lightning seen before thunder is heard
  (the gap is the distance), a gust front running out ahead of the rain, the
  sea darker under it, and **swell** from a far storm arriving before its
  wind (the sign D10 left for later).
- **The time of day** comes from the shared clock, so towers by islands in
  the afternoon is a rule to learn.
- **Why:** the user wants every kind of cloud and realistic weather patterns
  and storms. One sky made thicker or thinner can't do that: a stratocumulus
  deck, a warm front's veil and a thunderstorm are different weather, and
  what makes them worth having in this game is that each one means something
  about the next hours (docs/IDEAS.md, "Read the sea";
  `reports/Realistic sky and weather.md`).
- **Quick, not hyper-real** (the user): weather rolls in about **ten
  minutes** of play after its first sign, a front's cirrus or a cell's first
  towers. Sizes and speeds are the game's, not the Earth's (real systems are
  a thousand kilometres across and take days): whatever makes ten minutes
  from sign to arrival at sailing speeds. The exact numbers are guesses
  until played.
- **The wind comes from the weather** (the user): its direction and strength
  are the pressure systems', so it turns and rises as they pass. The test's
  wind keys still take it over by hand.
- **Test first on paper:** whether a crew can read a front's sequence in
  time to act belongs in P2 (the crossing): a forecast strip with a front on
  it. Worth doing before much tuning in Unity.
- **Build order** (each step leaves the sailing test better):
  1. The missing clouds in the shader, each seen in `tools/sky.sh`: stratus
     and fog, nimbostratus, altostratus and cirrostratus (veils that dim the
     sun, with a halo), cirrocumulus, a better anvil; a second regional
     texture for the high and middle sheets.
  2. `WeatherCells` grows into the systems: lows, highs and fronts from the
     seed and the clock, writing the regional textures; cells born where the
     air is unstable; the wind from the pressure.
  3. The storm's other signs: lightning and thunder, the gust front, swell.
  4. The time of day from the shared clock.
- **Reopen if:** ten minutes is too short to plan round or too long to wait
  for; the wind turning with a system makes sailing a chore; the sky is
  grey too much of the time to be a pleasure.
