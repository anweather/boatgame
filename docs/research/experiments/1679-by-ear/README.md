# #1679 and #1680: which way is the wind, and is the reef ahead or behind?

**The questions:** can a crew find the wind by ear on a black night, if each ear hears its own? Can it tell a reef ahead
from a reef astern, as the game sounds now, and would ears made from numbers mend it?

**Verdict: none yet.** A person's ears answer this, and nobody has listened. What is here is the page to answer it with, and
the proof that it plays what it says. **The folder to publish: `page/`** (5 MB, opens from any folder, fetches nothing).

## The game

Three rounds of ten goes on headphones, on a black page: *Turn until you face the wind. Is the reef ahead or behind?*
(keep still) *Turn until you face the bell.* A compass shows the truth after each answer. Then one question (#1680's):
which of the three bells is out on the water, not inside your head? The last screen says what the ears did and gives a
line to copy for the maker.

`index.html#night=214` is the same thirty goes for anyone. The night also picks two things, told only in the copied line:
an even night has the wind louder in the ear toward it, an odd one in the ear away from it; nights 2 and 3 of each four
(214, 215) have the bell with a brighter strike. *Another night* is the next number, so **four nights in a row cover
everything**. The page adds up the nights a browser has played, each once.

## What each ear gets (`page/ears.js`)

| Way | What it is | Measured in Chromium (`numbers.json`) |
|---|---|---|
| as now | the browser's plain pan, standing in for Unity's | ahead and astern the same to the last bit; 1.06 dB apart at 7 degrees |
| made from numbers | the far ear late as round a ball 17.5 cm across, its high notes shaded; astern duller, 10 dB over 3,000 Hz | 0.656 thousandths late at the side; shade 0.2 dB at 200 Hz, 7.0 at 1,000, 20.6 at 6,000 |
| measured | the browser's own (`HRTF`) | ahead and astern differ |

The lecture has 0.6 thousandths, and 0, 6 to 8 and 20 dB. The three ways are as loud as each other to 0.01 dB, averaged
all round, so loudness does not tell them apart (in Chromium; another browser's measured ears may differ). The wind is
3, 6 or 9 dB apart on the beam, alike faced or astern, and 2.5 dB softer and duller astern. Turning at 400 degrees a
second leaves whatever it adds over 3,000 Hz 73 dB down or lower.

## Found on the way

- **Our wind played twice, as it is, would drown the clue.** With the new wind (`-sound-2`), two places far apart in the
  loop differ by 3.1 dB from one second to the next, and by up to 6, by its puffs alone: as much as the smallest
  difference asked about. So the page gives both ears one gust and only the noise its own (0.2 dB apart a second). The
  game would need the same: the puffs taken out of the loop and put on both ears together.
- **The bell gives made ears nothing to work with.** Dulling it astern changes it by 0.03 dB: it has no high notes.
  Expect the bell as it is to fool people ahead and astern with made ears too, if they keep still.

## How to read the answers

Take the smallest wind difference that brings nine goes in ten within 20 degrees. Take the made ears if they bring the
still reef from half right to eight in ten. If turning finds the bell in two or three seconds as now, leave the ears
alone. One night has only three or four goes of each kind, so add several nights before believing a share.

## What it leaves out

- The voice calling (#1680's third sound). The surf and the bell are the game's; a voice would be a stand-in.
- The bell strikes each 3 s, not each 6 as in fog, so that a go is short.
- The surf is today's (not `-sound-2`), 9 per cent of it over 4,000 Hz; the newer surf has 2, and would tell less.
- That Unity's own pan folds astern on to ahead as the browser's does is by its manual, not measured.
- Tried only in Chromium, by a script; no iPhone, no Safari or Firefox.

## Run it

```sh
node tools/sound/sound.mjs render <new> -sound-2; node tools/sound/sound.mjs render <now>
node make-sounds.mjs <new> <now>                        # page/sounds.js
EARS_NUMBERS=numbers.json node --test ears.test.mjs     # the sums, with no ears (Playwright's Chromium)
node pictures.mjs                                       # plays a whole night twice, takes pictures/
```
