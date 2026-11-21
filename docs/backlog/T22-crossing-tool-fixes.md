# T22. The crossing tool's fixes

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B155 (the Mac)**

## Goal

Two faults in `tools/crossing.mjs` found by B155 (`docs/backlog/LOG.md`): it lays the raft afresh for each leg
but keeps a mast broken on the way out, so the way home is no fair try; and its film looks through haze at an
hour the island does not show, with the raft's mast standing in the view.

## Build

1. Each leg starts with a whole mast and sail.
2. The film at a clear hour (picked from the weather, `weather.mjs`), from a view past the mast.

## Done when

- A run out and home, the home leg starting with a whole mast (its log line).
- The film's first frame: the forest island in sight, no mast in the way.
- The check layers the change touches.
