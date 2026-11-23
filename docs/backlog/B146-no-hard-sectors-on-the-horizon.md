# B146. No hard-sided sectors along the horizon

**Size:** S · **Milestone:** M1

## Goal

Found checking B139 (2026-11-19): along the horizon the haze's colour changes in steps with hard vertical sides:
at noon from the raft a paler grey sector about 10 degrees wide at the right, at sunset several sectors across
the orange band (`docs/backlog/pictures/B139/noon-sea-horizon-after.jpg`, `sunset-sea-horizon-after.jpg`; the
before pictures have them too). B139's builder inferred, not proved, that it is B127's grey under cloud taken
from a coarse patch of the weather map along each bearing.

## Build

1. Find what makes the steps, then make the horizon's colour change smoothly with bearing: no hard vertical
   edge anywhere along it, by day, at sunset and under a storm. B127's dim storm horizon and B139's clean far
   strip stay.

## Done when

- B139's four horizon crops (and B127's storm views), before and after: the largest colour step between
  neighbouring columns along the horizon, before and after, and the pictures.
- Frame rate on the views it touches (the 7% rule); the check layers the change touches.

## Not in this task

The sun breaking through (B138).
