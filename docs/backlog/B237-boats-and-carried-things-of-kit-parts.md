# B237. The boats, the wreck and the carried things made of kit parts

**Size:** M · **Milestone:** M1 · **Needs:** B232 · **Found by B232 (the user's audit)**

## Goal

B232 gave the boats, the wreck and the carried things the kit's materials, but 185 of their pieces are still
bare cubes, cylinders and spheres. B233 made the village of kit parts; the rest should match (D18).

## Build

1. Logs, planks, spars, oars, the rudder, the anchor, the wreck's parts, timber, resin, flax and rolled sails as
   kit parts (lashed logs, boards, poles with ends), adding parts to the kit where it lacks one.
2. `tools/measure/land/kit.mjs` fails on a bare shape in any of them, as it does in the village.
3. Physics and the hands' holds unchanged: the colliders and the grips stay where they are.

## Done when

- `tools/measure/land/kit.mjs` with no bare shapes; `tools/measure/land/kit-shots.mjs` before and after.
- The scripted runs as kept, or each moved line understood; the check layers.
