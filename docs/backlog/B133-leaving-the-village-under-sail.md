# B133. Leaving the village under sail works again

**Size:** S · **Milestone:** M1

## Goal

Found by the batch merge of 2026-11-19: in the full scripted run, leaving the village under sail now runs
aground for 45 s and ends 31 m backwards from the way meant (the last kept run, before the world began at
7:00 (B106), made 84 m). It is on the tip before the batch. Likely the new start hour puts that scene at a
different hour, so the land and sea breezes (B61) or the tide of the scene differ; or the swell (H02, B112).

## Build

1. Find which change moved it (bisect B106, B112, B102 on the scene) and make leaving the village under
   sail work as a player would expect at that hour: either the scene sails out as before, or, if the
   wind there really is onshore then, the scene waits for the land breeze or rows out first.

## Done when

- The full scripted run's "leaving the village under sail" line: no grounding, way made good the way
  meant (over 60 m); the cause stated.
- The check layers the change touches.
