# T27. The picture tools draw the world players get, and leave the tree clean

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by B199**

## Goal

sky.mjs and its view files draw the old Earth-sized world (6,371 km) unless told otherwise, so horizon pictures
(B185's among them) did not show the 600 km world a new game gets. And a build rewrites the version in
ProjectSettings.asset and opening the Editor rewrites Sky.mat, which each builder throws away by hand.

## Build

1. Every picture and film tool takes the world's size a new game gets by default.
2. A build and an Editor opening leave no file changed in the tree.

## Done when

- A sky.mjs picture on the defaults matches the same view in a new game; `git status` clean after a build and an
  Editor opening.
- The tools' tests.
