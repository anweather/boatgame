# The hanging side (the city above the clouds, the quarter where one arrives)

The guide is `docs/design/cities/peak/`; the crown is another quarter of the same city (brief 310). `plan.md`: the quarter, its rounds, what is weak. `kinds.md`: its kinds of
house and what each costs. Pictures stand here, all from the walking page at a person's eyes.

![](whole.jpg) ![](the-readers-bench.jpg) ![](town-at-night.jpg) ![](lip-dusk.jpg)

- **Code**, all in `unity/Assets/Boat/Scripts/IslandMaker/City/`: the rock as a solid `Grounds/PeakRock.cs`, the ways `Grounds/PeakWays.cs`, the place `Grounds/PeakHangingGround.cs`, the houses' places and
  what runs, hangs and flies `Villages/PeakHanging.cs`, the kinds `PeakHangingKit.cs` from `PeakParts.cs`, what stands between them `PeakHangingWorks.cs`. Place key `peak-hanging`.
- **The page:** `tools/walk-page/Maker/Peak.cs` skins the rock by the worn gorge's `GorgeSkin`; `page/gorge.js` paints it with the gorge's own shader, beds and joints added; `page/peak.js` has the cloud, the
  lift, the water, the nets and the kites. People in `cast/peak-hanging.json`, in the Tied's own clothes and
  voice (brief 321, `docs/design/cities/peak/people.md`). Its sound is the peak by ear (`docs/design/cities/peak/sound.md`): gutters, ropes, the wind by where one stands.
- **To make it:** `node tools/walk-page/make.mjs --only peak-hanging --again --out <folder>` (a minute), then `node tools/walk-page/alone.mjs peak-hanging <folder> <new folder> --push pages/peak "..."`.
- **The pictures:** `node tools/walk-page/see.mjs peak-hanging sheet.jpg <the lines under seen in views.json> --out <folder> --shared 3398.28` (that second is a lightning flash).
- **Proof:** `PeakHangingTests` (what holds each house ends in rock, nothing under the lift, the street and the Lip), and `OUT=<folder> node --test tools/walk-page/peak.test.mjs`: the page's body walks every way
  both ways, enters all 35 rooms, rides the lift, falls.

## The clean place for the game's clouds (brief 311)

`Clouds` in `page/peak.js` is the one class to change: `high(x, z, clock, swells)` says how high the cloud's top is, so that the eye knows when it is in the grey; `draw(all, screen, counted, peak)` lays it behind
all that stands. Its top lies 665 m under the lift's head, its towers reach over the eye far off, a storm stands to the south-west.

## What a builder with Unity does next

1. Picture place `peak-hanging`; nothing here has been seen in Unity. The rock must be handed over as an `IBrokenRock` (as `GorgeRock` is): `PeakRock.Rock`, `Out` and `Look` are what it asks.
2. The lift, the nets, the kites and the water are the page's; the game has none of them yet.
3. A fall: the page sets one back at the lift's head. What the game does is question 3 of the guide.

## For the user to decide

The guide's four questions (`docs/design/cities/peak/open-questions.md`), and: **the clothes, the voices and the sound** are proposed (briefs 321 and the peak by ear): are they right? **Their letters** are the fjord town's.

**Not merged yet, on purpose (2026-12-24):** `look/clouds-in-the-browser` says READY at af703c09d, but the curator's note after it (6bfe70244) says its shaders may take 9 to 12 minutes to compile in a browser on Windows, and asks for them again. It took 203 s on the owner's PC. This page keeps its own light cloud until `look/clouds-that-open-at-once` and `look/the-sea-of-cloud-from-above` say READY (the curator). To lay the game's: merge the branch (it clashes in `make.mjs`, `page/main.js` and `core/GameModules.props`), give the place `"heaven": {"weather": "whole", "moon": "full", "lift": 2225}` in `places.json`, and leave out `Clouds` in `page/peak.js`.
