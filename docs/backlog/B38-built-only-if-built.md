# B38. The scripted run marks the game built only when the build worked

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: the scripted run records the game as built even when the build failed, so the next run skips building and runs an old build.

## Build

1. `tools/tour.mjs` (and any tool that builds first) records a build only when it succeeded.

## Done when

- A failed build (made to fail on purpose, not committed) leaves the next run building again; `node --test "tools/**/*.test.mjs"` with a test of it; lint clean.
