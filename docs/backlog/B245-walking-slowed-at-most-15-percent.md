# B245. Grass and hills slow you at most 15%; the path clear of grass

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user's playtest of 0.0.10**

## Goal

The user: "Walking in the grass is awful. And the hill. We need to not slow down so much. It's just not fun.
Maybe at most 15%. Also the road sometimes has grass over it that slows us down."

## Build

1. Measure walking speed now on sand, path, grass, and up and down the hill.
2. The slowest any ground makes you is 85% of walking on the flat path, grass and slope together.
3. No grass on the path: the grass and its slowing both leave the path's width.

## Done when

- The speeds before and after on each ground; a picture of the path clear.
- The check layers the change touches.
