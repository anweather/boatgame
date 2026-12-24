# Ninety seconds: three cities

A film of the city above the clouds, the city in the hollow and the city under the sea, out of their own walking pages (brief 347). One goes down all the way: grey, light, a leap,
white, sea, dark, a thousand lamps, green water, blue. All one sees is what a person there would see, at a person's eyes.

`ninety-seconds.mp4` is the film, `poster.jpg` its picture, `stills.jpg` twenty stills in order.

![](poster.jpg)

## The shots

`shots.json` holds the numbers of each eye. The story of it:

| | s | Where | What one sees | What one hears |
|---|---|---|---|---|
| 01 | 8.5 | the basket, rising | grey, pillars of rock, then the sea of cloud | the rope, a drip; far off, two hummed notes |
| 02 | 4.5 | the market on boards | somebody lives here | gutters, one's own steps on hollow boards, a child |
| 03 | 6.5 | the reader's bridge | the whole town; night falls and its lamps come on | gutters, a carrier's call |
| 04 | 8.5 | the Lip | somebody runs off the end, then so does one | the run; then next to nothing |
| 05 | 2 | in the cloud | white | drops |
| 06 | 5 | under it | the sea, far down | wind, surf |
| 07 | 4 | the sea cave, looking back | the day, smaller and smaller | the sea in a hall, wading, a breath in |
| 08 | 4 | the dive | black water, and under | it shuts; one's heart |
| 09 | 4.5 | the squeeze | rock on both sides, a flame that leans | breath, cloth, stone |
| 10 | 6.5 | the last bend, the ledge | a city with a thousand lamps | the hall opens; a hammer comes back; the two notes |
| 11 | 7 | the ledge | the sun falls through the roof | the murmur of the town |
| 12 | 5 | the water gate | green day, a boat | lapping, a bird |
| 13 | 4 | under the ship | a bell on a rope, let down | water shuts over one |
| 14 | 6 | in the bell | a round of water at one's feet, a town in it | wood, one's own breath |
| 15 | 5 | the market in the grotto, dusk | lamps | the two notes, near |
| 16 | 7 | the wall, dusk | somebody swims by with a hand up, and on, into the lamps | the two notes; on black, the third |

No shot is a fly-through: the wing is flown by the page's own pilot, the eyes under water swim.

## What two strangers said

Each saw twenty stills of the plain cut in order and was told nothing.

- **What is this?** Both: one way down through three hidden places, seen by one's own eyes; both took it for a game's trailer. **Would you go?** Both yes: the city in the cave and the town on the cliff. One would watch it once, then go back to the cave.
- **Changed after them:** the raft is out (both: the weakest picture, "a different, cheaper game"); the person who greeted at the end is out (both: a face like a skull), and the swimmer ends it; the sunbeam stops while it is soft (it was a solid white bar); the sea cave's mouth
  stands between the air and the dive, the bell from outside before the bell from within (they had lost the way there); one has the same light hands throughout; the grey is shorter.
- **Not changed:** between the dive and the torch one does not see oneself come up. The new cut has not been shown to anybody.

## What is weak in the pages

Seen while choosing shots, for whoever betters them:

- **The town above the clouds:** the far houses of the market lose their walls (seen from 105.2, 13.7, 89.2); a row of white dots along a seam in the pillars by the lift (basket 230 m down and higher); in the grey the pillars are flat shapes with a hard edge.
- **Its sound:** every length in `sound-peak-hanging.json` is twice what the clip has (creak: 34.6 s said, 17.3 s there), so takes begin in the wrong place and the last half are silent. `sound.py` halves them.
- **The raft** by the wing's sea: logs, sail and person are too plain to be seen from 10 m.
- **The green day:** the near leaves are flat diamonds; a white slab shows in the roof on the left.
- **The Light:** from a quarter of an hour before noon its shaft is one flat white, with a hard edge.
- **The people under the sea:** a face seen from the front, lit from below, frightens.

## To make it again

When a page is better, only its shots need be taken again: delete their folders in `<frames>`.

```sh
for c in peak wing hollow hollow-way-in deep; do mkdir -p <pages>/$c; git archive origin/pages/$c | tar x -C <pages>/$c; done
node film.mjs <pages> <frames>                      # about half an hour on four cores; --stills 3 for a look, --only 11-light for one, --half for a plain cut
python3 sound.py <repository> <clips> <sound.wav>   # fetches the three cities' clips from their branches; numpy, scipy, ffmpeg
python3 cut.py <frames> <sound.wav> ninety-seconds.mp4 --sheet stills.jpg
```

`film.mjs` stops each page's own clock and turns it a 24th of a second at a time, so a slow machine films as a quick one. An eye is keyed in `shots.json`; in the way in it is the page's own walker who goes, under the wing its own pilot who flies.

## The sound

All clips are the cities' own (`origin/pages/peak`, `origin/pages/dark-by-ear`, `origin/feature/the-deep-by-ear`; where they were recorded is said there). The hum is `ReefHum.cs`
in numbers, an octave up so that a phone can play it: 165 and 247.5 Hz, and the third, 412.5, only at the end. 
**Nobody has listened to it:** it was laid by times and levels, and checked by a picture of the sound.
