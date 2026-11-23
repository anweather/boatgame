# B129. Clouds move smoothly, never jump

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-18, watching the filmed clips (the sunset from the hilltop at 10x, the storm on the
horizon at 1x; the curator's scratchpad, stills in `docs/backlog/pictures/clips-2026-11-18/`): "the
clouds kinda jump". Suspects, to find which: the weather maps the clouds read are baked every 0.5 s of
game time (row by row, `Sky.cs`) and used without blending between bakes, so cover and shape step at each
bake (worse when the clock is hurried); the clouds' history (a quarter of the pixels traced a frame,
blended over frames) lagging or snapping when the view or the clouds move fast; the cloud-shadow map's
own update.

## Build

1. Find the cause by filming a still view of clouds at 1x and 10x and measuring frame-to-frame change
   (steps at the bake's period mean the maps). Fix it: e.g. keep two bakes and blend between them by the
   clock, or bake in smaller steps; settle the history so motion is smooth at both speeds.

## Done when

- Short films at 1x and 10x before and after; the largest frame-to-frame change in the cloud area against
  the typical one (no periodic steps).
- Frame rate on the sky views (the 7% rule); the check layers the change touches.
