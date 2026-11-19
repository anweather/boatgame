# B136. The broad white smears and ice-like patches in a gale

**Size:** S · **Milestone:** M1 · **Needs:** B124

## Goal

The user, 2026-11-19, on a frame of B124's gale film (`docs/backlog/pictures/B136/user-frame-gale.jpg`;
wind level 5, open sea 700 m off the village, the camera behind and above the raft): "What are the white
streaks near the bottom?" Broad, soft, bright smears cross the lower frame, nearest the camera, not
following the wave faces: most likely the spray torn off crests and blown down the wind (`Spray.cs`,
`Spray.shader`, from level 4) drawn as big soft sheets close to the lens; possibly B124's new foam streaks
(`FoamStreaks.hlsl`). Also in the frame: pale flat white patches on the far waves that read like ice
floes, and the raft heeled right over with its sail nearly on the water.

## Build

1. Find which effect draws the smears (switch each off in turn on the same frame) and make it read as
   real gale spray: fine, fleeting, mostly low over the crests, thin near the camera, never a broad sheet.
2. The far white patches: make far foam read as foam (broken, streaky, soft-edged), not flat floes.
3. Say whether the raft heeling that far under sail at level 5 is the raft's stability working as meant
   (a sail too big for a gale) or a fault; file it if a fault.

## Done when

- The same frame and view before and after (B124's film setup), and a 15 s film; which effect it was.
- Frame rate on the storm views (the 7% rule); the check layers the change touches.
