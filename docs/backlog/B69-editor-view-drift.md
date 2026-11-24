# B69. The Editor's view out of Play mode matches the game again

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: B68 found the Editor's stopped view has drifted from the game's (sky 2.7 a pixel, the sea's colour 10 to 14, against 0.5 and 1.5 when B58 finished), and the console shows a Render Graph error and a null reference in the reflection probe round entering and leaving Play mode. The builds list the same errors (0.0.6's release).

## Build

1. Find what moved the stopped view since B58 (`tools/views/editview.mjs`), and put it right without cost in play.
2. Find and fix the console errors round Play mode and in builds.

## Done when

- `tools/views/editview.mjs`: the sky and the sea's colour within B58's margins (two runs).
- Entering and leaving Play mode three times and a build: no errors in the console or the build's log.
- The check layers the change touches.
