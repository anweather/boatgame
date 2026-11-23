# B58. The Editor's view looks like the game when it is not playing

**Size:** S · **Milestone:** M1

## Goal

The user, 2026-11-17 night: "I'm seeing some spiky textures in the editor
and it looks kinda washed out? Something looks weird in the editor right
now." The curator's screen grab of the Game view in the Editor, not
playing (`EditorApplication.isPlaying` false), shows: the sea pale and
milky, a mirror-like reflection of the island; tall triangular spikes in
the near water; the clouds in coarse blocks. The builds' pictures of the
same night (B06, B55) look right, so a player does not see it; the user
works in that view.

Likely (the curator's reading, not proved): something added on 2026-11-17
runs only in play: B44's ambient light from the sky's probe and its map
of where clouds can stand; B06's surf data that the islands' worker
threads build; B07's storm clouds; B50 and B55's storms.

## Build

1. Find which commit made each of the three faults: a picture of the
   Game view in edit mode (same camera, same hour) at the tip and at the
   commits before B44, B06, B07 and B55 merged (close the Editor before
   each checkout; `tools/shots.mjs` or a screen grab).
2. Make the edit-mode view draw as play does at that hour and weather:
   whatever was play-only is also set up in edit mode, or given a sane
   default there. No cost added to play.
3. Nothing changes in play: the scripted run's numbers and a picture in
   play the same as before.

## Done when

- Edit-mode pictures before and after, and a play picture of the same
  view, in `docs/backlog/pictures/B58/`, with which commit caused which
  fault in the log.
- In edit mode: no spike in the sea (the highest point of the drawn sea
  within the view under the wave set's own highest crest, a number); the
  clouds' mean difference per pixel against play under what the same tool
  gives twice in play (B44's `numbers.txt` method); the sea's mean colour
  within that same margin of play's.
- The scripted run unchanged; the always-checks; lint clean.
