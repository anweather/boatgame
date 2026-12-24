READY for a look on a real card: the needles stand by the bench, people pass, the hole is a tear in the cloud, and nobody waits for the clouds. Every shader draws by Direct3D 11 (`on-windows.mjs`, all 68). **No real card has run this round, and nobody has listened to it.**

# A day above the clouds (briefs 405 and 424)

Page: branch `pages/a-day-above-the-clouds`. Work: `feature/a-day-above-the-clouds`. 147 files, 39.4 MB, no request to another host.

One click, and one sits on a bench at the crown beside somebody of the town. The day takes 5 min 36 s. Moving the mouse turns the head, and it comes back 1.5 s after the mouse is still. A walking key gets one up
and stops the clock: one is in the mountain's own walk at that hour. C at the bench sits one down again. Words can be switched off before and during. `#day=12&at=105` begins day 12 at its 105th second.

## The second round (brief 424)

| Asked | Now |
|---|---|
| The first twenty seconds | One sits as soon as the crown is there: stars, the last lamps, the page's own light sea of cloud, all still. The clock stands until the game's clouds are made; they then come up over nine seconds. If they never come, the day begins after 40 s without them |
| The hole over the sea | A torn rim that goes down through the cloud, its far wall lit by the low sun; it is larger and nearer, and the sail in it is 2.6 times as big |
| The grey pane at second 288 | It was the fog over the saddle: its top was flat and its end was cut by its own box. It now rolls, and fades before the box ends |
| The storm at 60 km | **Not done.** Seen from above, the game stops drawing a storm by 22 km; its other drawing is made for an eye under the cloud |
| The ring once more, late and golden | A golden ring round the low sun itself (second 247 to 268). One's own shadow cannot have a second one: the evening sun is in front, and the shadow falls behind the bench |
| The needles | The game's own: `Spires` and `Blade` of `PeakMountain.cs`, the same to 5 cm at twelve places (`needles.test.mjs`). At sunset the great blade (2,640 m) and its neighbour stand to the right of the sun, a third (2,290 m) under it. Mist runs between them in the morning and evening and stops at the rock; their shadows lie on the cloud |
| People | Second 66 to 115 a boy and four to six goats go up the street below; 207 to 272 somebody flies a kite; from 205 on two come and sit on the edge to one's left; 284 on one goes round with a lantern and lights three lamps |
| Sound | Choughs, a loom, a hammer, hooves, the boy, evening voices; the wind falls from the sunset on, and at night little but the cloud is left. `heard.mjs` prints what is how loud when |

Also mended: the morning's heap came as a box and now fades in; at night a pale spot stood in the cloud opposite the moon; one heard to where one had last walked, and now to where one looks; for some seconds after dusk the clouds shone gold and wine-red under a dark sky, and are blue now.

**What to look at first on the card:** the frame rate at second 50 and 260 (the mist between the needles) and at 105 (the hole); whether anything stops when the clouds come up; and the sound of the evening.

## The day, and what makes it

| Second | What | Made by |
|---|---|---|
| 0 to 34 | stars, a setting moon, last lamps | the game's sky and light by the hour |
| 34 to 74 | first light, the mountain's shadow, cloud between the needles | the clouds' own peak shadow with the needles' added (`day.js`); `needles.js` |
| 56 to 116 | fog over the saddle, the goats | the crown's own pour, told to run in the morning too; `company.js` |
| 84 to 146 | a hole, the sea, one sail with its wake | laid into the clouds' last pass (`parting`); the sea is the game's |
| 120 to 147 | two shadows on near cloud, a ring round one's own head | own (`day.js`, `near`) |
| 146 to 180 | quiet; a heap pushes up | the game's storm body, kept small |
| 181 to 200 | the white | the mountain's own fog (`banks`), with wisps over it |
| 206 to 264 | a storm grows to an anvil; the kite; the two who sit down | the game's storm body, its width by the second |
| 247 to 290 | the golden ring, the needles beside the sun, red, ash | the game's light |
| 280 to 326 | the storm flickers without a sound, the lamplighter, then the moon and silver | the game's flashes, fewer and softer |

Two days differ by their number alone. `dayplan.js` holds it all; `dayplan.test.mjs` holds that to the briefs.

## What is weak or not known

- **Milliseconds a frame, how soon it opens, and any stop, on a real card.** This machine has none. A program that draws without a card takes 1.1 to 1.7 times the first round's time for a picture (at second 10, 50, 105, 165, 262, 310: 420, 514, 606, 408, 483, 461 ms against 357, 358, 571, 300, 286, 381). The first round took 7.6 ms on an RTX 4080. Dearest is the sunset: the needles' triangles, then the mist. If the pictures come too slowly the page draws fewer dots by itself, as before.
- **The goats are small:** 11 dots high at 900 lines. The street is 60 m below; nearer, they would stand before the view.
- **The two who sit down are seen when the head turns to them** (second 222) and then only if one looks left.
- **Its shadow going over the cloud** and the storm's grey foot of rain are still not made.
- **The needles past the crown's edge are drawn only from the bench's side.** Whoever walks far round the crown may see one open at the back.
- **The town's windows light together;** only the lantern's three lamps come one by one.
- **The choughs are made from numbers.** No recording was looked for here; the game's own were taken (brief 414). The hammer is an adze: "Snezne, Vysocina, chopping wood in the shed" by martinpufin and "Violin Builder Carving A Viola" by kathrin grenzdoerffer, archive.org, both Public Domain Mark 1.0.
- **Beside real pictures:** not done; Wikimedia Commons refused the program in the first round.
- **No strangers were asked this time.** In the first round 29 of 30 chose the ring first.
- **The lint does not end "no errors":** 20 errors, all in files under `unity/` that this branch had before (the crown's and the sky's), none in a file touched here. Two of the tools' tests (paths named in the docs) fail for the same reason.
- **`walk-page/windows.mjs` was mended:** it handed no numbers to shaders that read them from a buffer, and so failed eleven of the clouds' that are fine. It comes from `feature/walk-page-third`; whoever merges both keeps this one.

```sh
pip install zopfli                                     # once, packs the page under 40 MB
node tools/above-page/make.mjs                         # the page, in tools/above-page/out; --publish "what changed"
node --test tools/walk-page/dayplan.test.mjs tools/walk-page/needles.test.mjs
node tools/above-page/live.mjs                         # opened, sat, turned, up, down again, in a real browser
node tools/above-page/on-windows.mjs                   # every shader drawn once by Direct3D 11, under Wine
node tools/above-page/heard.mjs                        # what is how loud, stretch by stretch
node tools/above-page/stills.mjs <folder> 52 112 130 --day 12
```
