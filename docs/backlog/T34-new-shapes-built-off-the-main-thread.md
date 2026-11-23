# T34. New plant and roof shapes are built before they are first seen

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B212 and B213**

## Goal

New shapes (plants, the new tree kinds, roofs) are built on the main thread the first time they are drawn, a one-off
slow frame of up to 76 ms. Build them in the background with the island, or while the screen is dark at the start.

## Done when

- The slowest frame coming into view of the home island and the forest island, before and after.
- The check layers the change touches.
