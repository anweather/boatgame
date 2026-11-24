# I15. A generated island does not vanish at about 5 km when it is made in the background

**Size:** S · **Milestone:** M1 · **Needs:** I12 · **Found by I08**

## Goal

With the switch on, the gorge island and the pine fells are not drawn at all from 5 km, before and after I08
(`docs/backlog/pictures/I08/far-5km-pairs.jpg`); I11 saw both there before I12. The suspect is the far shape's swap
when the made island is handed over by the worker.

## Build

1. See it first: a check that fails on the tip, a generated island with nothing drawn of it from the deck while it is
   made or after, at any distance from 15 km to 0.5 km.
2. Mend it: from the first moment it is in sight an island is always drawn, by its outline until the made shape is ready.

## Done when

- The check: the six islands of I11's sheet, sailed toward from 15 km to 0.5 km, land drawn in every frame sampled
  each 250 m where I11 had it drawn.
- `far-5km-pairs.jpg` taken again, all six drawn: `docs/backlog/pictures/I15/`.
- Switch off: the scripted run's fingerprint and the golden views unchanged.
- The check layers the change touches.

## Not in this task

- Steps of detail (I14).
