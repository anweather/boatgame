# B286. Breaking crests come aboard: where the foam is, the sea pours in and knocks a small boat down (the user's order: third)

**Size:** M · **Milestone:** M1 · **Needs:** B285 · **From the design session, the user's answers of 2026-11-23**

## Goal

`Bilge` takes water over the gunwale only where it's under the sea's smooth surface, and `Bilge.Pour` (a wave
breaking aboard) is never called. So a canoe lying beam-on to a gale is as safe as in a swell. The foam
(`SeaFoam.FoldAt`) already finds breaking crests, for the look only. Study: `docs/studies/boat-in-water-and-weather.md`, 1.

## Build

1. In the core. Breaking at a point is (fold - J) / fold, 0 to 1, with J the surface's Jacobian and fold
   `SeaFoam.FoldAt` for the wind strength: the number the foam is laid from.
2. Each stretch of gunwale (and each open oar port) within 0.4 m above a breaking crest, on the side the sea comes
   from, takes 0.3 m3/s per metre times breaking times how square it faces the sea (`Bilge.Pour`).
3. The breaking water surges: 0.6 of the crest's speed times breaking, fading as exp(-depth / 0.4 m), added to the
   water's velocity HullWater and Rudder use, so the knock-down comes from the drag already there.

## Done when

- Three minutes beam-on, sails down, bailing: the canoe lives a fresh sea and fills in a strong one; head to sea in the strong one it lives.
- The raft never fills; the ship in a gale with her ports shut takes under 1 m3.
- Where water comes aboard is where the foam is: a test on one sea, the two sampled at the same points.
- `dotnet test core` and the boats' long tests.

## Not in this task

- Unity's look of green water on deck.
- The freak wave (B292).
