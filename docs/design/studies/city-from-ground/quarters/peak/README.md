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

## Under the game's great clouds (brief 357, 2026-12-24)

The page stands under the game's own clouds, lit from above at every hour, with a storm to the south-west by day and beside the sun when it sets. `#own` in the address (`#peak-hanging&own`) keeps the page's
own cloud, which also stands until the great ones are ready (a storm's ray takes Windows about 11 s to compile, by the bench). Left the page's own cloud, right the great ones, from the same eyes at noon, low sun, dusk and night:
[the lip](skies-lip.jpg), [the bench](skies-bench.jpg), [the market](skies-market.jpg); [the lift's head and down between the boards](skies-head-and-boards.jpg). [Out of the cloud in the basket](skies-lift.jpg), and [over the edge](skies-over-the-edge.jpg).

**Which is more beautiful?** One builder's eye, not the user's. The lip, the market: the great clouds at every hour. The bench: by day and at sunset the great ones; an hour after sunset
they are violet where the page's own are amber, and hold their own beside the best picture of that night. **At night it is a draw:** the page's own has more stars and a neutral grey moonlight that suits the rock; the great ones are a strong blue. The lift's head sees rock, and nothing changes there.

- **The hours:** up to a low sun the clouds' sun stands where the city's does; then the evening goes by `Evening` in `page/heaven.js` (the city's dusk is ten minutes before sunset, its night the moon an hour or two up).
  As the city's sun goes round 56 degrees in its afternoon and the clouds' only 14, the storm moves with the day, from south-west to west.
- **In the basket** the page's own grey stands in the cloud and thins into the great ones over 60 m (`Peak.greys`): no sea, no line. It is the one place where both are drawn.
- **The rock** goes into the cloud by its depth, softly. `feature/clouds-before-land` was not READY and is not in it: the clouds do not yet lap against the rock.
- **Not seen on a real graphics card.** All pictures are a software one's. After dusk the city's light swings over to its moon while the clouds' sun is still setting, so for that while the shadows do not point away from it (as they did not under the page's own sky).
