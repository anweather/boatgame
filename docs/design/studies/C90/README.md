# Lanes that turn back by a gate (C90, #832)

`gates-before-after.png`, the island tool's own pictures from above, 120 m across:

    dotnet core/Islands/bin/Release/net8.0/islands.dll above 13:bone --png <folder> <tag> --at -308,132
    dotnet core/Islands/bin/Release/net8.0/islands.dll above 25:chalk --png <folder> <tag> --at 231,188

- **Mawas (seed 13, bone):** before is the plan at `d8f78a21` (2026-11-30, `--at 533,-135`): Nene and Rahok Streets meet
  in a V outside the wall. C90 (`c5436519`) and C98 (`4de65241`) mended it. The city's plan has moved since, so its left
  gate stands elsewhere today: the main road runs straight through it.
- **Porili (seed 25, chalk):** before is `develop` at `570c5117`: Rith Lane leaves the main road's end by the gate, climbs
  the bank and comes back to where it began. After, it is off the plan.

Held by `CityWallTests.NoStreetTurnsBackByAGate`. Left: Nel Road, the main road of seed 30's chalk Peloth, turns 115
degrees back at (380, -201) from its market, listed in that test.
