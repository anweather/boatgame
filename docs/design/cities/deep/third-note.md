# The city under the sea: the third note

The one thing to do here that is done nowhere else (brief 351). *Proposed*, played on the branch `pages/the-third-note`, five minutes, headphones; in the game behind `-the-third-note` ([how](../../studies/390-the-third-note-in-the-game/README.md)).
**Nobody has listened to it:** it was judged by measurement, by a test that hears nothing but the beat, and by two fresh agents, one with the pictures and one with the numbers.

![Nine moments](third-note.jpg)

## What one does

An empty hand, closed over one's own breastbone, hums for as long as it is closed: 13 seconds, one breath. One looks up for high and down for low. No new button.
Each family hums two notes and leaves the third free. Whoever sings close to it is met: they breathe the free note themselves, the louder the nearer one comes, and the two tones **beat**: fast, slower, slow, still.
Still for a second and a half and it is in; they let go of it, one carries it alone, and the chord rings in one's skull. The beat is the sound itself, not a sign laid over it.
For whoever cannot hear it: bands run over their skin fast, slow, stand still, and it lights. They never pass more than 2.6 times a second, so nothing flickers.

| Who | What is a little harder | How they answer |
|---|---|---|
| **a child**, in front of one when it begins | any place of its chord will do; looking straight at it is nearly right | the whole skin lights, it spins and laughs, swims ahead to the net and asks again with one place free |
| **somebody at a net** | two short notes, then the pull, every 3.4 s: put yours in *at the pull* | the net grows light; six good pulls bring it up, alone he would need more than sixty |
| **somebody before a shut door**, a hand on it | only the free note, the same that made the net light | nobody says what is right. The note: they turn, hands open, and hum all three. Staying beside, silent, for 12 s: the hand leaves the door and is held out |

**At the hour the lamps are fed** (about five minutes in) the whole town hums, and one's own note is in it: whoever is within 16 m lights when it fits. Then all fall silent for the house that lacks a note. It is the one from the door.
One can put it in before the neighbours do.

**With a friend** (`#friend`, two windows on one computer): each hears the other to some 14 m, and two of us beat against each other the same way. In the game this goes over the net as two numbers, how high and how loud.

## What was measured

| | |
|---|---|
| the beat in the finished sound, against the rule | the same within 0.4 a second from 13 down to 2 |
| how deep it swings | 12 to 20 dB, 9 at least among the whole town; an ear needs about 1 |
| when it stands still | 1 to 2.5 dB left at the door, up to 4 with the child, 6 with a friend, 7 to 10 in the town, from others who hum meanwhile |
| in the second partial, which small speakers carry | the same story twice as fast, 8 to 19 dB deep |
| one's hum over the water, in its best third of an octave | 20 to 45 dB; the highest peak -4.6 dB |
| one who knows only how fast it beats | finds the note in 8 s (the middle of twelve tries), 20 at worst, with a trembling hand |

What each round mended: all three people answered one hum, so the child's note filled the lonely one's too; everything was 6 dB too loud; the town's silence gave nothing to beat against. After the
judges: *still* could stand hollow, so within one hertz the throat now settles whole; two equal notes also stood still and meant nothing, so they fall quiet when one sings their own; the town answered
success with a drop; the voices' flutter was cut to a third; the two answers at the door looked the same, so now the body says it.

## Looking or the hand's height

Both are on the page (`#hand` for the second: while one hums, the mouse lifts the hand and the eyes stay). They are equally fine to steer. By looking, a high note takes one's eyes off whoever one sings to: the free
note at the door lies 25 degrees up, the highest 36. By the hand one always sees them, but it is one more thing to learn. **Recommended: looking,** and only the user can say which feels like singing.

## Three things to listen for

1. **Does the beat slow down as you come near, and do you know by ear alone when it stands still?** Shut your eyes before the child.
2. **When it is in, does the chord ring inside your head,** or only get louder?
3. **At the net and the door:** is that a warm throat or a motor? And is five minutes of it tiring?

## For the game

- The rule is `LandPlan/Deep/ThirdNote.cs` (sums) and `LandPlan/Deep/ThirdNoteLeft.cs` (one who waits), 19 tests in `core/Tests.Sound/ThirdNoteTests.cs`. The page runs on the same files, turned (`node tools/third-note/rules.mjs`).
- The game would need: a hand that closes near one's own chest and holds nothing; a voice made live, not a clip (`voices.js` says how); one breath that humming spends.
- On the page the breath comes back by itself, because the page's air never ends.

```sh
node tools/deep-page/make.mjs && node tools/third-note/make.mjs      # the page, in out/; --publish "<what changed>"
node --test tools/third-note/third.test.mjs                          # the three people, the lamps, open water
node tools/third-note/play.mjs                                       # a real mouse, a finger, two windows
node tools/third-note/see.mjs <folder>                               # twelve pictures
node tools/third-note/listen.mjs <folder> && python3 tools/third-note/measure.py <folder> docs/research/sound/third-note.json   # numpy, scipy
```

## What is weakest

1. No ear has heard it, and no real graphics card has drawn it.
2. Who answers is whoever is nearest, not whom one looks at.
3. The net man's face says nothing; his skin does it all.
4. The friend is a stand-in in a second window, tried only by a machine.
