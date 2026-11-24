# T46. footing.mjs's running line reads 0.84 on open ground

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B245**

## Goal

`tools/measure/play/footing.mjs`'s "running on open village ground" reads 0.84 of full speed with the footing at 1.0: the run
hits something (a post, a plant's collider, a step in the ground), or the measure is wrong.

## Build

1. Film the run; find what it hits. If it's in the way in play, move it or its collider; if the measure, fix it.

## Done when

- The line at 0.98 or more, or what it hits named and left on purpose.
