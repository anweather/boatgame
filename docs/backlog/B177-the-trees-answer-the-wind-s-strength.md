# B177. The trees answer the wind's strength, from a breeze to a great storm

**Size:** S · **Milestone:** M1 · **Needs:** B165

## Goal

The user, 2026-11-20, on B165's films: "It should vary based on the strength of the wind. It's hard to tell if
that's what's happening." In a light breeze the leaves move a little and the trunks may sway; in a gale the
trunks move a lot more and the palm fronds are all blown to one side of the tree, dancing there. Today the
sway does not read as changing enough with the wind.

## Build

1. `SwayPlan` (core) reshaped so the response climbs clearly with the wind, level by level: calm still; a
   light breeze a little leaf movement and a slight trunk sway; a fresh breeze more; a gale the trunks bending
   well over and swinging, every frond swept to the leeward side and streaming and thrashing there, not
   swinging back over the crown; a great storm more again, gusts bending the trunks hard. The forest's crowns
   the same ladder. From the shared wind, gust and clock as now (the same on every machine).
2. The fronds' streaming is a lean to leeward that grows with the wind (they gather on one side), with the
   flutter riding on top, not a swing about the still shape.

## Done when

- `SwayPlanTests` prints the trunk's lean and swing and the frond's lean and flutter at each wind level.
- One film, the same view of the home grove and the forest's edge, stepping through calm, light breeze,
  fresh breeze, gale and great storm (a few seconds each, the level written in the file name or caption, not
  on screen), before and after.
- Frame rate on the island views (the 7% rule).
