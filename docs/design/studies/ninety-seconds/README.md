# Ninety seconds: three cities

A film of the city above the clouds, the city in the hollow and the city under the sea, out of their own walking pages (brief 347). One goes down all the way: grey, light, a leap,
white, sea, dark, a thousand lamps, green water, blue. All one sees is what a person there would see, at a person's eyes.

`ninety-seconds.mp4` is the film, `poster.jpg` its picture, `stills.jpg` twenty stills in order.

![](poster.jpg)

## The shots

`shots.json` holds the numbers of each eye. The story of it:

| | s | Where | What one sees | What one hears |
|---|---|---|---|---|
| 01 | 9.5 | the basket, rising | grey, pillars of rock, then the sea of cloud | the rope, a drip; far off, two hummed notes |
| 02 | 4.5 | the market on boards | somebody lives here | gutters, one's own steps on hollow boards, a child |
| 03 | 6 | the reader's bridge | the whole town, its lamps lit | gutters, a carrier's call |
| 04 | 9 | the Lip | she runs off the end, then so does one | the run; then next to nothing |
| 05 | 2.5 | in the cloud | white | drops |
| 06 | 4.5 | under it | the sea, far down | wind, surf |
| 07 | 3 | in the water | a raft with a blue pennant, somebody on it | water at one's ears, a breath in |
| 08 | 4 | the sea cave | black water, and under | it shuts; one's heart |
| 09 | 4.5 | the squeeze | rock on both sides, a flame that leans | breath, cloth, stone |
| 10 | 7 | the last bend, the ledge | a city with a thousand lamps | the hall opens; a hammer comes back; the two notes |
| 11 | 6.5 | the ledge | the sun falls through the roof | the murmur of the town |
| 12 | 5 | the water gate | green day, a boat | lapping, a bird |
| 13 | 6 | the bell | a round of water at one's feet, a town in it | wood, one's own breath |
| 14 | 4.5 | the wall | one of them swims past | water shuts over one, the reef crackles |
| 15 | 6 | the market in the grotto, dusk | lamps | the two notes, near |
| 16 | 6 | the lamp line, dusk | somebody lifts both hands | the two notes; on black, the third |

## To make it again

When a page is better, only its shots need be taken again: delete their folders in `<frames>`.

```sh
for c in peak wing hollow hollow-way-in deep; do mkdir -p <pages>/$c; git archive origin/pages/$c | tar x -C <pages>/$c; done
node film.mjs <pages> <frames>                      # about 45 minutes on four cores; --stills 3 for a look, --only 11-light for one, --half for a plain cut
python3 sound.py <repository> <clips> <sound.wav>   # fetches the three cities' clips from their branches; numpy, scipy, ffmpeg
python3 cut.py <frames> <sound.wav> ninety-seconds.mp4 --sheet stills.jpg
```

`film.mjs` stops each page's own clock and turns it a 24th of a second at a time, so a slow machine films as a quick one. An eye is keyed in `shots.json`; in the way in it is the page's own walker who goes, under the wing its own pilot who flies.

## The sound

All clips are the cities' own (`origin/pages/peak`, `origin/pages/dark-by-ear`, `origin/feature/the-deep-by-ear`; where they were recorded is said there). The hum is `ReefHum.cs`
in numbers, an octave up so that a phone can play it: 165 and 247.5 Hz, and the third, 412.5, only at the end. **Nobody has listened to it:** it was laid by times and levels.
