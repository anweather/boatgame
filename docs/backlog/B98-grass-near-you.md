# B98. Grass in a shader, moving with the wind

**Size:** S · **Milestone:** M1 · **Needs:** B93

## Goal

The user, 2026-11-18: the island is a flat green; grass that fits the sky and sea, as dense as the 7%
rule allows. And: "a shader for grass, not each individual blade; on the GPU; doesn't need to be
perfect; noise based on the wind." No per-blade objects, no blade meshes from the CPU.

## Build

1. **Everywhere (the ground's own shader):** the grass's colour moves with the wind: soft bands of lighter
   and darker green (the blades bending to show their pale side) scrolling downwind, from noise driven by
   the wind's speed and direction where it is (the same wind the sail feels, passed to the shader with the
   game's clock, never Unity's time). A gust shows as a stronger band running across the hillside, the
   same warning sign as on the water (B39, B103). Seen from the sea too.
2. **Near the camera (shell grass):** within a few dozen metres, a handful of thin copies of the ground's
   mesh stacked just above it, each cut by noise into blade tips, coloured from the ground's layers (B93),
   their tips leaning and swaying with the same wind noise, fading out with distance and height. None on
   paths, sand, rock or under the village.

## Done when

- Pictures and a short film ashore in a breeze and as a gust comes; from the sea at 300 m, the bands.
- Frame rate on the island views (the 7% rule; fewer shells if needed); the check layers the change touches.
