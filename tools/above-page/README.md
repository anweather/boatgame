NOT READY YET: a day above the clouds goes by, but thirty strangers name too few different moments, and no real card has run it.

# A day above the clouds (brief 405)

Page: branch `pages/a-day-above-the-clouds`. Work: `feature/a-day-above-the-clouds`. 144 files, 39.2 MB, no request to another host.

One click, and one sits on a bench at the crown beside somebody of the town. The day takes 5 min 36 s. Moving the mouse turns the head, and it comes back 1.5 s after the mouse is still. A walking key gets one up
and stops the clock: one is in the mountain's own walk at that hour. C at the bench sits one down again. Words can be switched off before and during. `#day=12&at=105` begins day 12 at its 105th second.

## The day, and what makes it

| Second | What | Made by |
|---|---|---|
| 0 to 34 | stars, a setting moon, last lamps | the game's sky and light by the hour |
| 34 to 66 | first light, the mountain's shadow as a blue wedge | the clouds' own peak shadow, made bluer here |
| 56 to 116 | fog over the saddle | the crown's own pour, told to run in the morning too |
| 84 to 146 | a hole, the sea, one sail with its wake | laid into the clouds' last pass (`parting`); the sea is the game's |
| 120 to 147 | two shadows on near cloud, a ring round one's own head | own (`day.js`, `near`) |
| 146 to 180 | quiet; a heap pushes up | the game's storm body, kept small |
| 181 to 200 | the white | the mountain's own fog (`banks`), with wisps over it |
| 206 to 264 | a storm grows to an anvil | the game's storm body, its width by the second |
| 264 to 290 | gold, red, ash | the game's |
| 280 to 326 | the storm flickers without a sound, lamps, then the moon and silver | the game's flashes, fewer and softer |

Two days differ by their number alone: where the hole, the storm and the heap stand, when the white comes, who sits there, what they say. `dayplan.js` holds it all; `dayplan.test.mjs` holds that to the brief.

## What could not be had

- **The storm stands 15 to 17 km away, not sixty.** Seen from over the cloud, the game stops drawing a storm between 17 and 22 km.
- **Its grey foot of rain is not seen:** the sea of cloud hides it. **Its shadow going over the cloud** is not made.
- **The lamps come on together over some seconds**, not one by one.
- **The hole is not the game's clouds opening.** Clearing them by the storm's own rule drew a phantom tower there.
- **Crows are heard, not seen**, and are worked out in numbers: there is no crow among the game's sounds. Nobody has listened to them yet.
- **Beside real pictures:** not done. Wikimedia Commons refused the program (429) and it was not tried another way. The search went out before its rules for programs had been read; it should have been the other way round.
  Looked for: a glory with a shadow in it, a mountain's shadow at sunrise, an anvil from an aeroplane, a sea of cloud by moonlight.

## The strangers

Three rounds of ten, each told nothing, twelve stills in order and the sounds as text (written by hand from the sound plan, not recorded). They were asked for one picture, and a second if there was one. They are models playing people, not people.

| Round | First choice | Second choices | Different ones | What was mended after |
|---|---|---|---|---|
| 1 | the ring 9, sunset 1 | hole, sunset, pink evening, wedge, ring | 5 | black wedge, band through the storm's foot, glaring flash, empty white |
| 2 | the ring 10 | wedge, sunset, storm by night | 4 | stairs on the clouds' edges, flat sun |
| 3 | the ring 10 | sunset 7, wedge 2, storm by day 1 | 4 | the sitter too crisp in the white, ruled wedge, hard rim of the hole |

Nobody said "screensaver". Six different ones in one round were not reached: the ring takes nearly every first choice. What was mended after round 3 has been seen by nobody but its maker.

## Not known

- **Milliseconds a frame, and how soon it opens on a real card.** This machine has no graphics card. In its software renderer one sits after 17 to 22 s.
- Whether the shadows' redrawing, about twice a second as the sun moves, is felt as a hitch.
- How it sounds: nothing was listened to.

Two faults of the mountain's page were mended on the way, in the shared code: the harbour's windows shone up through the cloud, and the moon's disc vanished between two hours of the sky's book.

```sh
pip install zopfli                                     # once, packs the page under 40 MB
node tools/above-page/make.mjs                         # the page, in tools/above-page/out; --publish "what changed"
node --test tools/walk-page/dayplan.test.mjs
node tools/above-page/live.mjs                         # opened, sat, turned, up, down again, in a real browser
node tools/above-page/stills.mjs <folder> 52 112 130 --day 12
```
