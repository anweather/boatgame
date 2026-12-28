# The crown (the city above the clouds, its top)

The guide is `docs/design/cities/peak/`; the hanging side below is the city's other quarter (`../peak/`). `plan.md`: the quarter, its rounds, what is weak. `kinds.md`: its
buildings against the guide, and their cost. Every picture here is from the walking page at a person's eyes.

![](pour.jpg) ![](bowl-dawn.jpg) ![](whole-crown.jpg)

To walk it: the branch `pages/peak-crown`, one page of this place alone. One begins on the lowest pinnacle; every bridge, stair and door can be walked, and the chair rides.

- **Code**, all in `unity/Assets/Boat/Scripts/IslandMaker/City/Peak/`: the plan `PeakCrown.cs`, the rock by sums `CrownRock.cs`, the buildings `PeakKit.cs` and their rooms `PeakHome.cs`, what
  stands between them `PeakWorks.cs`, goats and washing `PeakLife.cs`, who is out of doors `PeakFolk.cs`, the place `PeakDrawn.cs`. Place key `peak-crown`. Nought is 2,504 m over the sea.
- **What stirs** (`City/Grounds/PlaceStir.cs`): a bridge, net, cloth, kite or chair is a piece with two ends and a measure; the page's `crownshaders.js` (`stirredBy`) moves it.
- **The page:** `page/crown.js` has the sea of cloud, the pour over the saddle, the water that mirrors, the chair, the fall. Sound: `tools/peak-by-ear/spots-crown.json`.
- **To make it:** `node tools/walk-page/make.mjs --only peak-crown --again` (20 s), then `node tools/walk-page/alone.mjs peak-crown tools/walk-page/out <new folder> --push pages/peak-crown "..."`.
- **The pictures:** `node tools/walk-page/look.mjs peak-crown <folder> --plain`, by `views.json`.
- **Proof:** `PeakCrownTests`; `node --test tools/walk-page/crown.test.mjs`: the page's body walks every way there and back, crosses every bridge, enters all 37 houses, rides the chair, falls.

## What a builder with Unity does next

1. Picture place `peak-crown`: nothing here has been seen in Unity. The rock is drawn as ordinary pieces with the look `CliffBare`; hand it over as the gorge's rock is.
2. Give the game what stirs: `PlaceStir` is plain, and the sums are short. A bridge must carry whoever stands on it (`Crown.carries` has the same sums on the page).
3. The game's own pour (`Sky/CloudPour.cs`, on `look/the-sea-of-cloud-from-above`) over this saddle: at (318, 57, 277), from west to east.
4. The chair, hauled by hand (question 7 of the guide), and where a fall ends (question 3).

## The game's own clouds: tried, and not merged

`look/clouds-that-open-at-once` (5e9f9fb44) was merged on trial on 2026-12-24 and walked in: it runs. It is left out because, over this place, its floor is slate-dark by day, the pour is
not seen over it, and the water at dawn mirrors another sky than the one over it; and because the merge brings some 18 of the lint's errors on new files, 5 in the clouds' own
shaders and 6 counts that are the curator's to write down. The way there:

1. `look/the-sea-of-cloud-from-above` makes the floor white. Both branches made `page/clouds` anew, so after merging both it is made again: `node tools/walk-page/clouds.mjs`.
2. The merge clashes in `core/GameModules.props`, `core/Tests.props`, `GLOSSARY.md`, `Sound/CLAUDE.md`, `make.mjs`, `page/draw.js`, `page/main.js` (keep both sides in each) and `page/rules.js` (take theirs, then
   `node tools/walk-code/make.mjs`). With their new body in it all of `crown.test.mjs` passed.
3. In `places.json`: `"heaven": {"weather": "whole", "moon": "full", "lift": 2504, "mountain": {"at": [300, 290], "top": 96, "slope": 1.15}}`.
4. `Crown.sea` is then the light cloud for weak machines; `Crown.pours` is laid after `heaven.veils`; `bowled` in `page/draw.js` draws the clouds' sky, not the painted one.

## For the user to decide

Questions 5 to 9 of `docs/design/cities/peak/open-questions.md`, each with our answer.
