# B100. The path is the quick way: the ground sets your pace

**Size:** S · **Milestone:** M1 · **Needs:** B81

## Goal

The user, 2026-11-18: in games it is often faster to cut through the terrain than to follow the road;
here the path should be worth staying on, and its switchbacks should make sense (on a steep climb, never
on flat ground). No words, no markers: the player feels it in their legs.

## Build

1. Walking pace follows the ground underfoot: quickest on the path, a little slower on grass, slower in
   dense plants and on loose rock, and slowing steeply with the climb uphill (a gentle grade costs
   little, a steep one a lot), so on the hill the switchbacks beat the straight line. Downhill steep
   ground slows too (footing), less.
2. Plants added later (B95, B96, B98) slow by how dense they are, through the same rule.

Split it (the user, 2026-11-18): the placing or the rule in plain C# the core builds, with its counts or
numbers proved by `dotnet test core` (a cloud builder can do that part); the drawing in Unity after.

## Done when

- By script on seed 1: from the village to the shrine by the path and by the straight line up; the
  path at least 20% quicker. On flat ground, path and grass within 10% of each other.
- The quick scripted run's lines, explained if they moved; the check layers the change touches.
