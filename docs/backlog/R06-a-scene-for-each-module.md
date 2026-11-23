# R06. Each module has its own small scene, views and frame-rate line

**Size:** M · **Milestone:** M1 · **Needs:** R02 · **The user, 2026-11-22** (D22)

## Goal

D22: a module's own place to stand. A task in the sea should be able to see and time the sea with nothing else there, in seconds, and a task on the ship the ship on a flat sea.

## Build

1. Small scenes made from the scene parts (R02): the sea and sky alone; the ship on a flat sea under a plain sky; the home island alone; the player on a plain floor with the things it holds. Built by the builder script, like the main scene.
2. `views.mjs --scene <name>` and `bench.mjs --scene <name>` take a module's views and time it; each scene's kept views and its line.
3. `layers.mjs` and `modules.mjs` name the scene and checks for what a branch touches.

## Done when

- Each scene from the build: its pictures on a contact sheet for the user, its frame rate, and how long its check takes (each under 3 minutes).
- A change on purpose to the ship's hull moves only the ship scene's pictures; one to the sea's foam only the sea scene's and the main scene's (the two tables).
- Nothing a player sees or does changes: both scripted runs' hashes the same to the bit, the golden views and the horizon set within their limits against the tip, two players agree.
- The check layers the change touches.

## Not in this task

- Taking the main scene's checks out of a batch.

## The curator's ruling (2026-11-23)

Split as the Mac proposed, built in this order as far as a batch reaches, each step merged when it proves itself: scenes laid out from their own list of parts; the build starts in a scene named on the command line; `views.mjs` and `bench.mjs` take `--scene` with kept views and lines; `layers.mjs` and `modules.mjs` name the scenes. The sea and sky alone and an island alone; the ship's scene left out until the ship's plan merges.

## After the Mac's batch 10 (the curator, 2026-11-23)

Steps 1 and 2 are merged: the SeaSky and Island scenes in `Scenes/Modules/`, and `-scene <name>` starts the game in one. Left: steps 3 and 4. The view taker and the frame meter work without a player or a helm (they ask for a camera and a stand, which the main scene's player or a module scene's still camera gives); not a second taker for each scene.
