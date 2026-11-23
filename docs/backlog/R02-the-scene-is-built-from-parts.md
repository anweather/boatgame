# R02. The scene is built from parts each module brings

**Size:** M · **Milestone:** M1 · **Needs:** nothing · **The user, 2026-11-22** (D22)

## Goal

`SailingTestBuilder.Build` is one function 56 commits have edited for 24 tasks: every new thing is registered there, and two builders meet in it on every merge. A module should add a file.

## Build

1. A scene part: a small class a module keeps in its own Editor folder, saying what it adds to the scene and in what order. The builder finds the parts itself and runs them; `Build` holds no module's things.
2. Every thing the builder lays today moved into its module's part, the order kept.

## Done when

- The scene file rebuilt is the same as the tip's but for ids the rebuild renumbers (the diff's count, and what differs).
- Nothing a player sees or does changes: both scripted runs' hashes the same to the bit, the golden views and the horizon set within their limits against the tip, two players agree.
- A new part added in a test (a marker object) appears in the scene without `SailingTestBuilder.cs` changing.
- The check layers the change touches.

## Not in this task

- A scene a module (R06).
