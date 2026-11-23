# B203. No Render Graph errors in a Play run

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac in B155**

## Goal

Every Play run logs 6 to 16 "Render Graph Execution error" lines, and crossing.mjs's error check fails on them. Find
the pass that errs and mend it.

## Done when

- A Play run and a crossing.mjs run with no such line, and the count before.
- The check layers the change touches.
