# B13. Smoke means a village (and perhaps a volcano)

**Size:** M · **Milestone:** M3 · **Status:** Later. The first version of this spec (a beacon the crew lights on each island it reaches) was **not chosen**.

## What the user decided (2026-11-15)

> "Islands shouldn't smoke except if there is a village. Except maybe a
> volcano with a large plume of smoke / eruption."

So:

- **Smoke over an island means people live there.** It is a warning sign
  with one meaning (D2: every warning sign can be learned). The crew does
  not light beacons.
- **An island with no village is found by the other warning signs** (D16,
  step 2): birds going home at dusk, the cloud that stands over land, the stars and
  the sun to hold a course by. Then by a mark and a chart (B12, B23).
- **A volcano, perhaps:** one island whose plume stands far higher and is
  seen from much further than a village's smoke, a landmark for a whole
  region of the sea. "Maybe": not to be built until the user says.

## What is left to build, when its time comes

1. **Seen-from-afar as its own thing** (worth doing when a second village
   exists, not before). Take the smoke and the glow out of `Land/Village.cs`
   into `Land/Beacon.cs`: a fire at a place with a size, that smokes by day,
   glows by night, lays its light on near water (`Sea.shader`, `_FireAt`:
   the nearest four), and is seen to a distance. The home village's fire is
   one. Every village has one.
2. **Other villages** are their own task (not written): which islands have
   one is the seed's; what is there; who lives there (the roadmap's Q5).
3. **The volcano** (if the user says yes): an island kind (`IslandKind`),
   high and steep, one in a region; a plume a kilometre and more high, dark,
   bent by the high wind, seen from 15 km by day; a red glow under it by
   night; now and then, on fixed dates of the world's clock (D2), an
   eruption seen and heard from far off. Its own spec then.

## Not wanted

- Beacons lit by the crew. Brands, fire pots, carrying fire. (All in this
  spec's first version; see git.)
