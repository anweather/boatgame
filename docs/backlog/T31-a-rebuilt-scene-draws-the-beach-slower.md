# T31. A rebuilt scene draws the beach view as fast as the old one

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Left by T19**

## Goal

T19 made rebuilds keep their ids (byte for byte across rebuilds), but every rebuild draws island-ashore at 301 to
302 fps against the old scene's 311, all of it on the graphics card (2.08 against 2.00 ms). Find what in the old
order drew faster (the draw order of the ground, the trees and the sea; batching; the render queue) and give the
rebuilt scene that order.

## Done when

- island-ashore within 1% of the old scene's, three runs each.
- The check layers the change touches.
