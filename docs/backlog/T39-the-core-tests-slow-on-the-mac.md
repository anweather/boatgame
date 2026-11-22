# T39. The core tests slow on the Mac

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch**

## Goal

`dotnet test core` takes about 7 minutes on the Mac; the docs (tools/CLAUDE.md, docs/backlog/README.md) say
under a minute, with the long ones about 7. Either the Mac runs the long set by default
(`core/Tests/default.runsettings` not picked up) or one test is slow there.

## Build

1. Time the default set on the Mac with each test's time listed; check which settings file it used.
2. Fix the cause, or write the Mac's real times in the docs.

## Done when

- The default set's time on the Mac, before and after, and the docs true.
