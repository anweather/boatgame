# B274. Buoyancy acts where the water pushes on each face, not at its middle

**Size:** S · **Milestone:** M1 · **Needs:** B270 · **Found by B269 and B270**

## Goal

The shared hull code puts buoyancy at each face's middle, which turns a hull lying at rest by 1.1 to 1.9 kN m for
no reason. B270 tried the mend in a scratch copy: the raft's and canoes' kept sailing lines all move but stay
inside their limits (before the wind with the swell astern the raft ends 3 degrees off instead of 16).

## Build

1. The mend, in the core, on B270's branch or after it merges.
2. The raft's, canoes' and ship's sailing lines before and after, as a table; the kept lines made again in the same
   commit and named for the curator to accept.

## Done when

- The false turn at rest: under 0.1 kN m for the ship, the raft and each canoe.
- The table of every kept sailing line before and after, each inside its limit.
- `dotnet test core` and the boats' long tests.
- The check layers the change touches.

## Not in this task

- Unity.
