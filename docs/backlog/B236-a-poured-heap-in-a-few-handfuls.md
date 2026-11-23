# B236. A poured heap ready for a mould in 5 to 8 handfuls

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user, on B224**

## Goal

B224: a heap poured by hand needs about 40 handfuls to reach the 0.18 m a mould needs. The user: "Yes need to be
less than 40 handfuls. Maybe more like 5-8."

## Build

1. A poured heap is ready for a mould after 5 to 8 handfuls: a bigger handful, a lower bar for a poured heap, or
   both, whichever looks right; the sand's volume still kept (B224).
2. A heap of fewer handfuls still makes no castle, and a mould on it says so as now.

## Done when

- `tools/poured-castle.mjs` with the count of handfuls before and after, and the total still 0.0 cm3 changed.
- A short film of pouring and stamping, for the user.
- The check layers the change touches.
