# B141. The biggest great storms raise 10 m seas, in the open too

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-19: asked whether the biggest storms should reach 8 m in the open sea (B107 left them at 6.7
to 6.8 m, 8 m in the stormy seas), answered "bigger still", then chose 10 m significant height: a real
hurricane sea, single waves near 20 m, a raft surviving only by holding on. The stormy seas' numbers stay
(25 km, 12 km, 80%), their seas rising with the new top.

## Build

1. The biggest great storm's sea reaches 10 m significant height in the open sea and in the stormy seas, by
   the storm's size and the dial, as B107's tables do now (the cap and `SeaHs`'s top end).
2. The waves stay drawable and floatable at that height: crests not folding through themselves, the raft
   riding them (holding on keeps you aboard).

## Done when

- `weather.mjs` / the core's tables: the biggest storm's significant height in the open and in the stormy seas,
  before and after; a light storm's unchanged.
- The full scripted run's storm scenes and a held 10 m sea from the raft (pictures and a short film).
- The check layers the change touches.

## Not in this task

The storm sea's look (crest length, sets, foam: the sea bench's findings); the green in the water (B144).
