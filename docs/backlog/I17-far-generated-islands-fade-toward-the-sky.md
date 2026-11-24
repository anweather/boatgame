# I17. Far generated islands are duller, fading toward the sky's colour with distance

**Size:** S · **Milestone:** M1 · **Needs:** I16 · **The user, 2026-11-24**

## Goal

The user on the biome colours (`docs/backlog/pictures/I08/`): close up is fine; "far ones duller only". No haze was
asked for ("No haze for now"): this is the island's own colour by distance, as the eye sees far land.

## Build

1. See it first: the colour of the six islands' land at 0.5, 1.5, 5 and 15 km in a clear sky, against the sky's colour at
   the horizon beside them, as numbers (how saturated, how far from the sky's colour).
2. A generated island's far shape loses colour with distance toward the sky's at the horizon, by one curve with two
   parameters (where it starts, how far it goes), in every weather and hour; nothing changes within 1.5 km, and the
   hand-over I16 matched stays matched.

## Done when

- The table before beside after: saturation and distance from the sky's colour at the four distances.
- I16's hand-over measure (`tools/handover.py`) no worse.
- The six islands at 5 and 15 km at noon, dusk and under cloud, before beside after: `docs/backlog/pictures/I17/`, for
  the user.
- Switch off: the scripted run's fingerprint and the golden views unchanged.
- The check layers the change touches.

## Not in this task

- The hand-made islands. A haze or fog.
