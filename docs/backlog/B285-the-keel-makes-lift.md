# B285. The keel holds a boat across the wind: keels and the rudder are foils with lift, so leeway is small at speed (the user's order: second)

**Size:** S · **Milestone:** M1 · **Needs:** B284 · **From the design session, the user's answers of 2026-11-23**

## Goal

The rudder is a foil (`Rudder`), but the keel is only a fin in the hull's mesh, resisting by pressure drag, which at
a few degrees of leeway is almost nothing. A real keel makes lift at a few degrees, growing with speed. The ship's
"not closer than about 40 degrees" should come out of this, not a tuned limit. Study: `docs/studies/boat-in-water-and-weather.md`, 2.

## Build

1. In the core. The keel (`keelDepth`, `keelLength`) is a foil at the middle of its area, chord along the boat:
   lift 2 pi alpha / (1 + 2 / AR) to the stall (15 to 20 degrees), a flat plate after; drag 0.01 + CL^2 / (pi AR 0.8),
   plus 1.2 sin^2 alpha stalled; counted only as far as it is under water. The hull's own lateral area counts as a
   low-aspect foil.
2. `Rudder` gets the same aspect-ratio slope and induced drag.
3. The kept sailing lines again, with leeway added.

## Done when

- Leeway on a close reach: the ship under 8 degrees at full speed; the raft over 20 degrees on any heading; the canoe between.
- The ship's closest course to the wind with way on: about 40 degrees, from the foils.
- Speeds within a tenth of the kept lines.
- `dotnet test core` and the boats' long tests.

## Not in this task

- Unity.
- Leeboards or a centreboard as new parts.
