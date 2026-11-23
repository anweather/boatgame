# T19. Why a rebuilt scene draws 5% slower

**Size:** S · **Milestone:** process

## Goal

Found by B98: when the scene builder rebuilds the scene, every object's id is renumbered (about 2,000
lines), and that scene drew the island views about 5% slower than the committed scene with the same code
(three runs each: ashore 336 against 350, flax 338 against 358). B93 committed a rebuilt scene; it may
already cost the same. Builders now avoid committing rebuilds, which leaves the scene stale (B110, the
stale `share: 0.35`).

## Build

1. Find what differs in a rebuilt scene that costs frame time (object order, batching, a setting the
   builder writes differently, lighting data) and make a rebuild draw as fast; make the builder's ids
   stable so a rebuild changes only what changed (with B110's object-order fix if the same cause).

Also (found by B89, 2026-11-19): after the Mac's merges, rebuilding the scene on the PC changes about 1277 lines of `SailingTest.unity` and adds `_GrassSlab: 0.125` to `Grass.mat`: the committed scene and grass material no longer match what the builder makes; bring them back in step.

## Done when

- Bench of the committed scene and a fresh rebuild, three runs each, within 1%; a rebuild with no code
  change gives a scene file diff of a few lines at most.
