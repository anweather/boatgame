# B132. One storm worth watching, not a crowd of small ones

**Size:** S · **Milestone:** M1 · **Needs:** B122

## Goal

Found by B122: from home, 50 to 90 storms stand within 60 km at most moments (they come together near home
by B101's `homeSightKm`), mostly light (size 0.04 to 0.3), so the horizon is crowded with small ones rather
than one clear tower now and then. The user asked for fewer storms in sight (a third of the time, B101) and
loves watching one roll in. B101 measured "in sight" by towers within 30 km, which the hilltop does not
bear out at 60 km.

## Build

1. Light storms (under about 0.3) draw as showers (a grey patch of rain under a modest cloud), not towers;
   only middling and great ones raise a tower. Near home, at most one or two towers stand in sight at a
   time, and none most of the time (B101's third), counted out to the 40 km a tower is now seen.

## Done when

- A core table over 3 game days from the village and the hilltop: towers in sight (within 40 km) by count,
  the share of time with none, one, two or more; a hilltop picture series over a day.
- The check layers the change touches.
