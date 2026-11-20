# X03. Whirlpools and rogue waves: in the game or not?

**Size:** S · **Milestone:** M1

## Goal

From the storm sea study (`docs/studies/storm-sea-look.md`: the user's six reference pictures, the four-phase
plan, and the bench that measures and draws the game's sea without Unity, `core/SeaLook` and `tools/sealook/`). Phase 4 of the plan: whirlpools at fixed places with foam in spirals (references 3, 4), and rogue waves, a rare much higher wave in a set at times fixed by the seed (reference 6). Both change the water boats float on, so every machine must compute them alike: days each, with tests.

## Build

1. The user decides whether either belongs in the game, and if so where (a whirlpool as a danger between islands, read by its foam; a rogue wave warned of by the sets).

## Done when

- The user's answer recorded here and, if yes, specs written.

## Decided (the user, 2026-11-19)

"Yes, I do want whirlpools and rogue waves eventually." Both are in, later (M2), after the storm sea's ridges
and sets: B162 (whirlpools) and B163 (rogue waves). Each changes the water boats float on, so the game and the
graphics card compute it alike on every machine, with core tests, as B114 and B115 are built.
