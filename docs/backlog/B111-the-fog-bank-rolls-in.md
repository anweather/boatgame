# B111. The fog bank seen rolling in from clear water

**Size:** S · **Milestone:** M1 · **Needs:** B66

## Goal

The user, 2026-11-18, after B66's pictures: visibility in the fog is good; the fog bank coming in as a
grey wall on the water would be a nice effect. Today the wall (`FogWall.shader`, `SkyFog.cs`) shows only
once the fog's haze has reached you. It should be seen from clear water: a low grey bank standing on the
horizon, then closer, swallowing islands and the sea as it comes, before you are in it. A warning sign to
read (D2), like a storm on the horizon.

## Build

1. From clear air, a fog that is coming shows as a soft-topped grey bank on the water from a few
   kilometres off, its edge where the fog's edge is (\`Fog.cs\`), moving with it; islands and the sea behind
   it fade into it; it thins and blends into B66's look as you enter.

## Done when

- A short film or a series from the raft as a fog comes: 3 km, 1 km, 300 m, at its edge, inside.
- Frame rate on the sea and fog views (the 7% rule); the check layers the change touches.
