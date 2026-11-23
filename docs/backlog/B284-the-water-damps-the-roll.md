# B284. The water damps a boat's roll: eddies off the hull, not one fixed damping for every boat (the user's order: first)

**Size:** S · **Milestone:** M1 · **Needs:** none · **From the design session, the user's answers of 2026-11-23**

## Goal

Every boat is damped in turning by one figure (`CoreBody.angularDamping` 0.05/s, as PhysX), the same for a canoe
and the 143 t ship, and HullWater barely feels a round hull rolling in its own section. In the design session's
sea core boats rode a beam sea well until a big set came through, then rolled from 30 to 88 degrees in one go;
eddy damping kept the roll bounded until the sea was truly too much. Study: `docs/studies/boat-in-water-and-weather.md`, 3.

## Build

1. In the core. In `HullWater`, on each submerged piece, the part of its motion square to the face that comes from
   the hull turning, v_r = (omega x r) . n, gets a push rho A c |v_r| v_r against it, c = 0.5 a setting. It adds
   nothing going ahead.
2. `angularDamping` down to 0.005 (or what the kept lines need), so the water does the damping.
3. The boats' kept sailing lines made again beside the old ones (B274's way).

## Done when

- Each boat heeled 15 degrees in a calm and let go is back within 5 degrees in 15 s; its roll period (raft, canoe, ship) beside the old.
- Beam-on to a strong sea for three minutes, the canoe's and the ship's largest roll beside the old, and no boat rolls past 60 degrees in a fresh sea.
- Speeds within a tenth of the kept lines; the ship's turning circle 140 m or less.
- `dotnet test core` and the boats' long tests.

## Not in this task

- Unity.
- The keel's lift (B285).
