# B110. The scripted run does not hang on the order things are made

**Size:** S · **Milestone:** M1

## Goal

Found by B66: rebuilding the scene with no change at all can shift the full scripted run: the first
crossing arrives a second later and ties at post 1 instead of post 0, and then the new mast is carried
back but not stepped. Something in play depends on the order objects are made or loaded, and the
scripted mast scene fails whenever the raft is tied at post 1.

## Build

1. Find what reads object order (a `Find`, a list filled in load order, a first-found post) and make it
   follow something fixed (a name, a place, the seed).
2. Make the scripted mast scene step the mast from post 1 as from post 0.

## Done when

- Three scene rebuilds with no change: the full run's hash the same each time; the mast scene from each
  post steps the mast.
- The check layers the change touches.
