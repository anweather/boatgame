# The evening's round on the Mac (24 December 2026)

The branch `batch/mac-2026-12-24-evening`, its scene laid by the builder, on a quick build (every shader by the newer compiler, `unity/docs/shader-compilers.md`).
[golden-mac.jpg](golden-mac.jpg): the 24 fixed views, left as approved, right as the round draws them. **15 of them moved; none is approved yet.** What one sees:

| what | where |
|---|---|
| the thin cloud high up lies in torn streaks and wisps, where round soft blobs lay | noon, sunset, overhead, dock, village hill, wreck island and more |
| a night has a moon: the sky and the sea are blue, the moon lies on the water, fewer stars show | dock night, night north |

Both look meant and better; somebody whose word it is must say so before the pictures are taken again.

**The horizon:** two views are over their limits, hz-2000-storm (the sea 5.6 times brighter than the sky over it by a storm at 20:00, limit 4) and under-3m (a flat
block on the line under water, 0.48 degrees, limit 0.2). under-10m is mended and can leave `tools/check/guards/horizon-known.txt`.

## Two tests left red, each with a way to mend it that somebody has to choose

- **`TheEveningDoorStandsAndItsStonesLie`**: a shelf 113 m long at the foot of the arch's south side hangs over an 11 m hollow under the sea.
  [door-shelf.patch](door-shelf.patch) takes the foot down under the sea; the rock must be baked again after it (17 minutes), and then 11,869 of 16,088 loose
  stones lie elsewhere and a great block stands by the arch: [door-shelf-before-after.jpg](door-shelf-before-after.jpg), above as it is, below with the patch, seen
  from a raft. Or it goes into `look/1660-every-cliff-in-flows`, which bakes the rock anew anyway; or the bake drops hanging pieces over 500 m3 as it drops smaller ones.
- **`WithinAMinuteOfRealRainEverybodyIsUnderARoof...("home 2", 18.4)`**: Ramuth takes shelter, and the pass that keeps people from walking through one another then
  moves him 0.86 m, to 6 cm outside the roof. [rain-under-the-roof.patch](rain-under-the-roof.patch): a nudge may not take a sheltering person out from under
  the roof; all 71 weather tests pass with it. Or the places for shelter lie nearer the roof's middle; or whoever shelters is never moved.
