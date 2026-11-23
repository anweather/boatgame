# R03. Two-player tests and debug rows register themselves

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22** (D22)

## Goal

`NetSession` lists every two-player test's switch (32 commits, 21 tasks, nothing ever removed) and `HelmHud.OnGUI` every debug row and skip point (37 commits). Each task that adds one edits the shared file.

## Build

1. A two-player test names its own switch (an attribute or a static registration in its own file); `NetSession` finds them. No list in `NetSession`.
2. A debug row or skip point is registered by the module that owns it; the panel draws what is registered, in a stated order.

## Done when

- Every `-net-test-*` switch still starts its test (`net.mjs` plain and two of the modes); the debug panel shows the same rows in the same order (a picture before and after).
- Nothing a player sees or does changes: both scripted runs' hashes the same to the bit, the golden views and the horizon set within their limits against the tip, two players agree.
- The lines in `NetSession.cs` and `HelmHud.cs` that name another module's thing: the count before, and 0 after.
- The check layers the change touches.

## Not in this task

- Moving the test players out of the shipped game.
