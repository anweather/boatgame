# Ninety seconds: three cities

A film of the city above the clouds, the city in the hollow and the city under the sea, out of their own walking pages (brief 347). One goes down all the way: grey, light, a leap,
white, sea, dark, a thousand lamps, black water, blue. No shot is a fly-through: the wing is flown by the page's own pilot, the eyes under water swim.

`ninety-seconds.mp4` is the film (89 s, 1280 by 720, 24 a second, under 15 MB), `ninety-seconds-small.mp4` the same at half the size, `poster.jpg` its picture, `stills.jpg` twenty stills in order.

![](poster.jpg)

## The shots

`shots.json` holds the numbers of each eye.

| | s | Where | What one sees | What one hears |
|---|---|---|---|---|
| 01 | 6 | the basket, rising | grey, pillars of rock, then the sea of cloud | the rope, a drip; far off, two hummed notes |
| 02 | 6.5 | the reader's bridge | the whole town; night falls and its lamps come on | gutters, a carrier's call, a child |
| 03 | 5 | the crown | a cloud that pours over a saddle, past lit windows | wind, water |
| 04 | 8.5 | the Lip | somebody runs off the end, then so does one | the run; then next to nothing |
| 05 | 2 | in the cloud | white | drops |
| 06 | 5 | under it | the sea, far down | wind, surf |
| 07 | 4 | the sea cave, looking back | the day, smaller and smaller | the sea in a hall, wading, a breath in |
| 08 | 4.5 | the dive | a cord that leads on, green light under the rock | water shuts over one; one's heart |
| 09 | 4.5 | the squeeze | rock on both sides, a flame that leans | breath, cloth, stone |
| 10 | 6.5 | the last bend, the ledge | a city with a thousand lamps | the hall opens; a hammer comes back; the two notes |
| 11 | 7 | the ledge | the sun falls through the roof | the murmur of the town |
| 12 | 4.5 | the lake | the city from the black water | lapping, an oar, the murmur |
| 13 | 3.5 | under the ship | a bell on a rope, let down | water shuts over one |
| 14 | 6 | in the bell | a round of water at one's feet, a town in it | wood, one's own breath |
| 15 | 5 | the market in the grotto, dusk | lamps | the two notes, near |
| 16 | 7 | the wall, dusk | somebody swims by with a hand up, and on, into the lamps | the two notes; on black, the third |

## To make it again

When a page is better, only its shots need be taken again: delete their folders in `<frames>`.

```sh
for c in peak peak-crown wing hollow hollow-way-in deep; do mkdir -p <pages>/$c; git archive origin/pages/$c | tar x -C <pages>/$c; done
node film.mjs <pages> <frames>                      # about 45 minutes on four cores; --stills 3 for a look, --only 11-light for one, --half for a plain cut
python3 sound.py <repository> <clips> <sound.wav>   # fetches the three cities' clips from their branches; numpy, scipy, ffmpeg
python3 cut.py <frames> <sound.wav> ninety-seconds.mp4 --sheet stills.jpg
```

`film.mjs` stops each page's own clock and turns it a 24th of a second at a time, so a slow machine films as a quick one. An eye is keyed in `shots.json`; in the way in it is the page's own walker who goes, under the wing its own pilot who flies.
Shots 01, 02, 04 to 07 and 09 to 11 were taken from the pages as they were at 10:55 UTC on 2026-12-24, the others as they were at 12:00. Take a shot in one go: pictures of two runs side by side can differ.

## The sound

All clips are the cities' own (`origin/pages/peak`, `origin/pages/dark-by-ear`, `origin/feature/the-deep-by-ear`; where they were recorded is said there). The hum is `ReefHum.cs`
in numbers, an octave up so that a phone can play it: 165 and 247.5 Hz, and the third, 412.5, only at the end. -16 LUFS, true peak under -1.5 dB, every shot held below the leap's wind.
**Nobody has listened to it:** it was laid by times and levels, and checked by a picture of the sound.

## What strangers said

Twice two of them saw twenty stills in order and were told nothing: the plain cut, then a second one. All four: three hidden places, one way down, seen by one's own eyes, a game's trailer. All four would go; the city in the cave first.
Two would watch it once and then again from the cave on. "That's a route, not a story: nobody wants anything."

**Changed after them and the curator's note:** out are the raft ("a different, cheaper game"), the person who greeted at the end (a face like a skull), the market on boards (mannequins on planks) and the green day (leaves like cut paper). The sunbeam stops while it is soft.
The sea cave's mouth stands between the air and the dive, the bell from outside before the bell from within. The grey is a third shorter. In are the pouring cloud, the new dive, the black lake and the undersea city's third round.
**No stranger has seen this last cut.** Not mended: between the dive and the torch one does not see oneself come up; the friend from the leap does not come back.

**The game's own clouds** (`page: great`) were tried under the leap at three hours and left out: in a headless browser they came out blurred, with a hard white disc for the sun and tiles along the horizon. On a real card they may be the better sky.

## What is weak in the pages

Seen while choosing shots, for whoever betters them:

- **The town above the clouds:** the far houses of the market lose their walls (seen from 105.2, 13.7, 89.2); white dots along a seam in the pillars by the lift (basket 230 m down and higher); in the grey the pillars are flat shapes with a hard edge.
- **Its sound:** nearly every length in `sound-peak-hanging.json` is twice what the clip has (creak: 34.6 s said, 17.3 s there), so takes would begin in the wrong place and the last half be silent. `sound.py` halves them. Worth a look before anybody judges that town by ear.
- **The raft** by the wing's sea: logs, sail and person are too plain to be seen from 10 m.
- **The green day:** the near leaves are flat diamonds; a white slab shows in the roof on the left.
- **The Light:** some seventeen minutes before noon its shaft is one flat white, with a hard edge.
- **The city under the sea, third round: a house can vanish.** In `draw.js` a house's near mesh is drawn under 5.6 m and its middle one from 5.6 m on, but each distance is taken to that mesh's own box. Where the boxes differ there is a step at which neither is drawn: at the eye 27.2, -11.6
  by the wall the near mesh is 5.63 m off and the middle one 5.56, and the whole house is gone. One distance a house would mend it. The film keeps its eye out of that step.
- **Its grotto** grows lighter or darker all at once as one swims (the eye of shot 15 from -9, -29.3, -27); it looks like the light being read a cell at a time.
- **The bell under the sea:** nine seconds down the stirred water in it goes off at once, not slowly (seen in the page's second round).
