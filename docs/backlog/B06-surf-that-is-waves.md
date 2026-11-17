# B06. Surf that is waves

**Size:** L · **Milestone:** M1 · **Needs:** nothing

## Goal

Along every shore the sea comes in as waves: they stand up as the water
shallows, crest a realistic distance out, break, and run in as white water
(the user, 2026-11-15: "make sure we have the waves breaking toward shore in
all cases. And see them cresting out off shore a realistic distance away";
earlier: "it's just like foam and not waves"; 2026-11-16: "the beach waves look a
lot better... the waves as they come in and crash, not just foam"). And a boat or a swimmer in
the surf is lifted by the wave that is drawn.

## Now

- A first pass exists: `Shaders/Sea.shader`, `Roller(xz, depth)`. Lines of
  waves spaced **by the depth** (so they lie along the shore and run in),
  rising from 2.6 times the breaking depth, breaking where the water is 1.3
  times as deep as the significant wave height (`_SeaHs`), white from there
  in. The vertex stage lifts the surface by it; the fragment stage paints
  the white and shades the face.
- Its faults, all from being spaced by depth and drawn only:
  - **Over a steep bed the waves bunch** to a metre or two apart: they are
    faded out there (`room`), so a steep beach on a calm day has almost none.
  - **Over a flat shelf they spread** very wide or stand still.
  - **The physics does not have them** (`Sea/SeaWaves.cs`, the one function
    of D3): a hull in the surf sits up to a metre off the water it is drawn in.
  - Beyond about 70 m the mesh is too coarse to lift (`spacing`): only white.
  - The clock is `_Time.y`, not the shared clock: two players see different
    waves arrive.
- The bed: each island's heights are a texture (`Sea/Islands.cs`: `map`,
  an RFloat grid; the nearest island's is `_SeaBed`, `_SeaBedRect`), read by
  `SeaDepth` (`Shaders/SeaWaves.hlsl`).

## Build

1. **Distance to the shore, not depth.** When an island is raised
   (`Islands.Make`, on its worker thread), also make a second grid: for each
   point in the water, **the distance to the nearest point where the bed is
   0.3 m under the sea** (the shoreline), and for a reef, to where the reef's
   top is; signed, out to 250 m. A two-pass distance transform over the
   heights grid is enough. Keep it as a second channel beside the depth (make
   the texture RGFloat), and keep the array on the CPU too.
2. **Breaking waves in metres:** phase = distance / wavelength + time / period,
   where the wavelength and period are the dominant wave's as it shoals:
   take the open sea's dominant period from the wave set (`SeaWaves`: the band
   with the most energy; there is `SeaLength` by wind level), and the shallow
   water speed sqrt(g * depth) for the wavelength there (period * speed),
   kept between 6 and 40 m. Height: the open sea's significant height times
   a shoaling factor that grows to the break (about 1.3 at the break), then
   the bore's decay to the shore.
   The break is where depth = 1.3 * height. Offshore of 2.5 times that depth
   there is no breaking wave: the open sea's own waves are what is there.
3. **One function, both places (D3).** The same breaking wave in
   `Sea/SeaWaves.cs` (or beside it, `SeaRollers`), reading the CPU's copy of
   the nearest island's grid by bilinear lookup. `Sea.Sample` and
   `SeaSampler` (the Burst job: pass it the grid as a `NativeArray`) add it
   to the height and give its water a shoreward speed (the bore carries
   things in). The shader's and the C#'s must agree: extend `tools/sea.cs` or
   add a test that samples both at twenty points in the surf and compares
   (there is `tools/float.cs`, which checks a boat floats on the drawn water).
4. **The shared clock:** `SeaClock.Now` goes to the shader as the sea's time
   already (find how `SeaWaves.hlsl` gets its time) and the breaking waves use it.
5. **The white** as now, but from the new phase: on the crest from the
   break, a trail behind it, a wash up the sand that runs up and draws back
   (the last few metres: a line that moves in and out with the period).
6. **A swimmer and the raft in it:** nothing to add if `Sea.Sample` has the
   breaking waves: `Flotsam`, `Hull` and `Sailor` all read it.

## Done when

- `tools/sea.cs` (or the new test): the drawn surface and the sampled one
  agree to 0.05 m at twenty points in the surf of the starting island.
- Pictures in `docs/backlog/pictures/B06/`, the same six views as
  `scratchpad surfshots` took (from the beach, low along the shore, from
  above; an ordinary day at 1 m and a strong wind at 3 m), plus the home
  island's reef from the lagoon and from outside, plus a steep rock islet.
  In every one there are lines of waves along the shore; in the strong wind
  the outer line is at least twice as far out as on the ordinary day.
- `tools/film.sh` over the starting island's beach for 10 s reports no jump (a flicker).
- The raft built in the shallows (`Castaway`: the site is in a metre of
  water) still gets away: the scripted run's line 2 is not worse by more than 10%.
- Two copies (`tools/net.sh`): the raft's "height over its own water" stays
  under 0.3 m apart with the raft held in the surf (put it there by a flag,
  or accept the standard test plus the sampling test and say so).
- `tools/bench.sh 2560 1440 "" -bench-views island,island-ashore`: within 5%
  of before.

## Not in this task

- Plunging barrels, spray off the lip (a little spray at the break through
  `Sea/Spray.cs` is welcome if it is cheap), sound (B05).
- Waves bending round headlands (refraction beyond what the distance field
  gives), rip currents.
- The reef's own white water in the open sea beyond what there is.

## Notes

- This touches D3 (the sea is one function on a shared clock) and D12. Add
  to D12's "As built" what the surf now is.
- The island's grid is a quarter of a million heights at its finest; the
  transform must run on the worker thread with the rest of `Make`, not on
  the main thread (islands are raised while the game runs).
- If the Burst job cannot take the grid cheaply, do the breaking waves on the main
  thread for the few samples that are in shallow water, and say so.
