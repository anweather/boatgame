# T23. The batch bisect closes the Editor before each step

**Size:** S · **Milestone:** M1 · **Needs:** T21 · **Found by B182**

## Goal

`tools/stack.mjs` switched commits under an open Editor, so its answer was wrong (the Editor hangs on a dialog or
reads the old code). Each step closes the Editor, checks out, opens it and waits for it to answer, as the
gotcha in `docs/HANDOFF.md` says.

## Done when

- A bisect over three stacked commits with a known bad one in the middle lands on it (its log).
- The check layers the change touches.
