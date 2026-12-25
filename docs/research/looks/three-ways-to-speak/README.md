# Three ways to show what people say, beside today's (2026-12-25)

One page: the home village at evening, the fire, three talks (the whale, the fish, the boats) in the game's own lines, and Zenogok who sits alone. The switch at the foot
(or the keys 1 to 4) changes the way at once while the same talk goes on; N is night. It is on the branch `pages/three-ways-to-speak`; the source is `tools/three-ways-to-speak/`.
Pictures: [near and far](near-and-far.jpg) (1.5, 4 and 9 m, and by night), [several talks at once](several-at-once.jpg), [a raised hand, one's back turned, walking past](hand-back-and-passing.jpg).

| Way | Good at | Bad at |
|---|---|---|
| **1 as it is today** | every word is there to read | words hang at the picture's edge with nobody under them, up to 5% of its height a letter, up to seven lines at once |
| **2 by the mouth**: a small pane over the head, its tail at the mouth; letters never above 2.2% of the picture's height, gone by 8 m | one always knows who speaks | looks like a comic; two or three panes when several talk |
| **3 at the foot**: only whom one looks at, or who speaks to one; the speaker stands in a little more light | the easiest to read, the least in the way | the eyes leave the face; one overhears nothing by chance |
| **4 overheard**: the voice is a line out of the mouth. Far off it only ripples; passing by, a few words stand on it; stand still or look and one has them all. One talk at a time has words | quiet, tied to who speaks, and coming nearer is worth it | a few words at a time, so a slow reader misses some; long lines are never seen whole |

| | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| Lines a minute with words, sitting by the fire and looking about (10.3 are said) | 10.3 | 4.5 | 2.6 | 4.0 |
| Words in the picture, share of the time | 58% | 18% | 11% | 15% |
| Lines a minute with words, walking past | 8.2 | 2.7 | 0.6 | 2.6, in part |
| Three talk at once | all of it | a pane each; those off to the side pale | the one looked at | the one looked at, else the nearest; the others ripple |
| In the dark | readable | readable; the face is not | readable, the speaker lit | readable; the face is not |
| One's back turned | words at the edge | only who speaks to one, at the edge on their side | the same, with an arrow | the same |

**How often people speak.** By today's rules alone (`tools/three-ways-to-speak/Count`, 20 minutes at the evening fire) the village says 0.7 lines a minute near one, 0.2 of them with words, and neighbours
hardly ever talk with each other. That leaves out what needs the whole game (asks, tales, the first greeting), so the user will have met more. The talks to overhear are therefore new in all four ways: each
circle says two to four lines and rests 30 to 55 s. Fewer or more is one number (`Rests` in `round.js`).

**Talking to somebody** is the same in all four. Look at one within 4 m and they turn their head and lift their chin. Raise a hand (F, or the mouse button held) and they stop, raise theirs, say hello and one thing of
their own; raise it again for another; walk off and they say good-bye. In the game today the talk lasts only as long as the hand stays up. One's own hand rises into the picture, so one sees that it is up.

**I would take 4**, with 3 as a setting for whoever wants to read in peace, and the hand as it is here.

Not known: how it runs on a real graphics card. It was only seen in a software renderer; the page draws itself coarser when it falls under 50 pictures a second. All its 17 shaders draw by Windows' own compiler (Wine).
How the voices sound was not judged by ear.
