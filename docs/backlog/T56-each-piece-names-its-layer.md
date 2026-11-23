# T56. Each folder and shader names its layer, and a tool says which a branch touches

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **From the audit of 2026-11-22** (`docs/studies/audit-2026-11-22/plan.md`)

## Goal

The user: "clear organization of code so we can clearly identify when something is going to change the far view versus the boat view versus other aspects; all these pieces independent and independently testable."

## Build

1. `tools/layers.txt`: every script folder, shader and include under `unity/Assets/Boat/` against one layer: near (hands, deck, body, the raft), middle (islands, boats, plants, huts, players), far (the far sea, far islands, storms, haze), sky, or shared. `Sea.shader` is listed as near and far until F07 splits it.
2. `node tools/layers.mjs [base]`: the layers the branch's changed files belong to, and the checks for each (far and sky: the horizon set and its rules; near: the body and hands guards; middle: the golden views of the islands). A file in no row fails it.
3. Lint: each shader global has one writing class (`Shader.SetGlobal*`); the three that fail today (`_CloudsFromPass`, `_CloudStepScale`, `_FlashColor`) are listed as warnings with their writers, not fixed here.

## Done when

- `layers.mjs` on the last ten merged tasks: the table of what each touched.
- Every file under `Scripts/` and `Shaders/` has a layer (the tool's count: none unlisted).
- The check layers the change touches.

## Not in this task

- Moving any code.
