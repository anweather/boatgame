# B109. Every storm has its own id

**Size:** S · **Milestone:** M1 · **Needs:** B105

## Goal

Found by B105: a storm's id (`Storms.Key`) can be the same for two different storm sites (seen near
(0, 0): two storms a third of a period apart with identical sizes). Anything that tells storms apart by
id (sounds, lightning, saves, the tools) can mix them up.

## Build

1. Make a storm's id unique by its site and its period (from the seed, D2); check the callers.

## Done when

- A core test over 60 days and the 25 map squares round home: no two storms share an id.
- `dotnet test core`; the check layers the change touches.
