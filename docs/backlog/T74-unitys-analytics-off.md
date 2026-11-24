# T74. Unity's own analytics turned off, so a tool's run leaves the user's save folder alone

**Size:** S · **Milestone:** M1 · **Needs:** T73 · **The user, 2026-11-24: "Turn it off"**

## Goal

Our tools no longer touch the user's save folder (T73), but the engine writes its analytics files under `Unity/` there on
every start of any build. The user: turn it off.

## Build

1. Unity's analytics (and any other engine service that writes to the persistent data path on start) off in the project's
   settings, for the Editor and for builds.
2. The nightly's slow set and the two-player tool run with the folder's listing (names, sizes, times) taken before and
   after, by reading its listing only.

## Done when

- The folder's listing the same to the file before and after a two-player run and the nightly's slow set:
  `unity/Builds/T74/`.
- The scripted run's fingerprint unchanged.
- The check layers the change touches.

## Not in this task

- Putting the user's saves back (the user's). Changing the folder's permissions.
