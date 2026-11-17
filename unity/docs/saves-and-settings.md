# Saves, settings and playtest notes

Code in `Assets/Boat/Scripts/Play/` (`PauseMenu`, `Settings`, `HelmHud`).

## Saves (B16)

- `save.json`, from the menu's save and load; written on quitting; a backup
  kept. It holds the anchor and the crew's places among the rest.
- Versioned. What each version added:
  - 4: the pace (`weather-and-storms.md`);
  - 5: the broken mast, the spare, the gust and the new mast (B39,
    `the-start.md`);
  - 6: loose things and pulled flax (`Save.loose`, `Save.pulls`; held things as
    lying where they are; `flax-and-the-loom.md`);
  - 7: the woven sail (`raftCloth`, `loomSince`, `loomWoven`, a rolled sail's
    `moved`; an older save's rack begins weaving when loaded).
- The starting wind is saved as `Saved.breeze`.
- `pace.json` beside the save holds the host's pace (`keep` on the debug
  panel).
- The save folder and the build's settings are per machine
  (`tools/lib/machine.mjs`): the registry on the PC, the `defaults` domain of
  the project's bundle identifier on the Mac. `net.mjs` and the other tools
  that set them aside take the graphics lock (`tools-and-checks.md`).

## Settings (B14)

`Settings`, kept in PlayerPrefs. The sound level is 0.7 by default (the sound
meter mixes at it, `sound.md`).

## Playtest notes

In a build, F10 saves a picture of the view and a line of where it was and
what was going on (`HelmHud.Note`): `notes.txt` and a png each, in
`%USERPROFILE%/AppData/LocalLow/DefaultCompany/Boat/notes` on the PC and
`~/Library/Application Support/DefaultCompany/Boat/notes` on the Mac. Read the
lines first; open a picture only where a line doesn't say enough.

## Checks

- `node tools/net.mjs <folder> 50 local save`: the host saves with the joiner
  ashore, skips to the open sea and loads, and prints where the joiner is on
  each machine (B16; the joiner is held still with `-net-test-still`: an
  unscripted one ran down the beach by itself).
- `node tools/landing.mjs save`, `tools/flax.mjs`, `tools/loom.mjs` and
  `tools/pace.mjs save` each save and load what they made.
