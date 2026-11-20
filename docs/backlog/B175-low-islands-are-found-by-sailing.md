# B175. The world's radius as one dial, behind one world-shape port

**Size:** S-M · **Milestone:** M1 · **Needs:** B168

## Goal

The user, 2026-11-20, after B168 let every island be seen from far off in clear air (a small sand island to
about 18 km, a high one to about 30 km): "only low ones hidden", and "treat it as a dial so we can tune". Then,
thinking of the world as a sphere: rather than several dials that need not make sense together, one dial with
a meaning, the planet's radius. The map already is a sphere's (40 squares around by 20 pole to pole, the poles
walled by the ice and the sand, W03, W04), but the drawing bends the world by the earth's radius (6,371 km),
far larger than a world 240 km around. How far an island is seen is geometry, the horizon from the eye plus
the horizon from its top, sqrt(2 R h) each, then the air: at about 600 km a 10 m island from the raft is seen
to about 5 km and a 100 m one to about 12.5 km, which is the user's "low ones hidden"; at the honest 38 km a
raft is hull-down within a kilometre. The user tries radii in play and picks.

## Build

1. **A world-shape port** (plain, core-built, the user's ports and adapters): one place that answers how far a
   point at a distance and height drops (or rises) in the drawing, the horizon from a height, and the map's
   wrap (`World`). A sphere adapter of any radius (today's bend, d^2 / 2R around the eye) and a flat one
   (no bend). `Reach.EarthRadius`, `Reach.Horizon` and every distance that follows from the radius read it;
   the shaders' copies (`Air.hlsl`, `Sea.shader`, `SkyCommon.hlsl`) read one shader value it sets, not a
   constant of their own. The boats, waves and physics stay flat: the bend is in the drawing only.
2. **The radius dial** in the pace (`PaceSettings`), as the swell dial is (B119,
   `unity/docs/sea-and-waves.md`): `pace.json`, a command-line flag, a row in the debug panel that moves it
   live in play, kept in a save; the default the earth's radius, so nothing changes until it is turned, and a
   pace or save from before reads the default. Flat is a choice on the same row. The far shapes' reach (B168)
   follows the radius with no other dial; if 0.5 to 1 km radii make islands pop as they are built or dropped,
   the building distances follow the horizon too.
3. No warning sign is lost (D2): an island hidden by the curve still shows its signs farther off where the
   game has them (birds, a cloud cap, the swell's lee, B114).

## Done when

- Core tests of the port: the sphere at 6,371 km gives today's bend and horizons to the bit, flat none; the
  reach of a 3 m, 10 m, 30 m and 100 m island from the raft (2 m) and from the home hill, in clear, damp and
  foggy air, at 6,371, 600 and 38 km and flat, printed; a pace without the dial reads the default.
- The quick scripted run's hash unchanged at the default; frame rate on the sea views (the 7% rule).
- Pictures from the raft and the home hill at 6,371, 600 and 38 km and flat, looking at a low and a high
  island; the dial and its flag in `unity/docs/islands-and-land.md`.

## Later (not this task)

Other shapes behind the same port, noted for the user: a ring world (the band 240 km around seen from inside,
the sea rising into an arch east and west, the ice and the sand as its rims; the land overhead drawn by the far
shapes, and a sky that is not a dome), the inside of a sphere with a sun at the middle, a flat world with an
edge. Each keeps the sea flat where the boats are.
