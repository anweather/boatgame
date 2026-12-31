# The second one on the raft sees the sea, in the web game (brief 695)

**Whoever sails along sits at the bow with the whole sea before them, and has things to do that the one at the oar cannot.** Asked "What did you do on the way?", they now tell of a reef, a rope, a friend's "look!", a squall. The dull part fell from minutes to stretches of 15 to 50 seconds; it is not gone.
**No person, no real phone and no sound has been tried:** the twelve strangers were programs with a phone's picture and touches.

![What the second one sees, every twenty seconds of one crossing, before and now](minutes.jpg)

![White water from the bow; its gap pointed to, seen at the oar; over the reef; a gust; at the mast; tending the sail; asked to row](what-one-does.jpg)

## What is right

| Asked | Now |
|---|---|
| **1. A good place by itself** | Whoever comes aboard second, or has the oar taken by the other, is set down at the bow on the windward side, sitting, looking ahead. One touch leads to the mast (standing, one sees further), to the sail's rope beside the oar, and back |
| **The sail** | It goes thin before one's own eye when one stands close behind it, half so at the rope. At the oar it is as it was, and nobody else sees it |
| **2. What the bow sees** | **A reef** across every way out from home, white water with one dark gap; over it she drags for about ten seconds, and nothing breaks. **Gusts:** dark patches that drift; in one she runs. **What floats by.** A resting finger puts the mark at the oar |
| **Two at the sail** | Over 24 hours of the sea she makes 3.4 m/s with one and 4.2 with two: **a fifth faster** on the whole (from nothing to 39% in one half minute, for the waves alone move her as much). Only with the dot in the green, which moves with the wind. **Alone she sails exactly as before** |
| **3. The mast falls** | Both read "The mast is gone. Take the oars: two row faster than one", and both have the oars to take. One touch asks the other: "Ben: you row!". Two at the oars are about a third faster than one (one sum of 45 seconds). Whoever sits at the bow or stands at the mast holds on: before, the squall threw whoever sailed along into the sea just then, which is why 677's scene `land` failed now and then "and I do not know why" |
| **Changing places** | "Let go of the oar" stands there when the thumbs rest; both read who has the oar now, or that nobody has |

Nothing here is left to luck: the reefs are always where they are, the gusts follow the sea's clock and are the same for both. No button was added for good; the signs are the ring's own.

## "What did you do on the way?"

One crossing takes about three minutes. Before is what my script saw on the site as it was; now is what the strangers told.

| | Before | Now |
|---|---|---|
| Minute 1 | Stood behind the mast, sail before them. One sign: the wheel | Looked about from the bow, stood at the mast, pointed; saw the white water, pointed beside it for the gap; hauled in driftwood |
| Minute 2 | The same picture. Something floated by once | Set the sail into the green. Over the reef or past it. Took the oar when it was let go |
| Minute 3 | The same, with land growing | The squall: one touch, the sail came down; rowed; the friend's "look!" when off course |

**The strangers, eight in four pairs, each to play both parts** (C, D, E and F; the brief asked for four):

- "Mostly not" dull: two of the four who sailed along first. The other two: from about 50 s on, and in the second half.
- What helped: "I looked and saw the danger" (the friend's mark at the reef). "Reef's 'look!' showed me I was off course." Best moment of one: "seeing my own mark get a tick".
- Who sailed along second was dull for 15 to 25 seconds, but for the pair that missed the island and sailed on to the volcano: three minutes.
- Four before them (A and B) found the faults below; A never got onto one raft.

| What they met | Now |
|---|---|
| No way to be seen of letting go of the oar | A sign, when the thumbs rest |
| The view stuck looking down for 40 s at the rope | It comes back up by itself |
| **"Nothing told me":** on the first crossing the page is silent, and none of my lines was ever shown to the first ten | Said there too. Only the last pair had them: "helpful and in time" |
| The mast's sign jumped from edge to edge | Each place's sign has its side |
| "The sail came down. Who did it?" | "Reef took the sail down: a squall comes" |
| A sign for driftwood where the oars should be, the mast gone | The oars come first |

## What is not right, worst first

1. **It is still thin between the reef and the squall,** and on a long way past them: the sail once set asks for little.
2. **No stranger sailed into a gust on purpose.** One read the line and "never really saw which water was dark". From a metre above the sea a dark patch is a narrow band.
3. **"Look!" does not say whether to go there or keep away.** At the reef that is the very question.
4. **Nobody's mast fell:** all who met the squall took the sail down in time. The falling mast and the asking are tried by my scene alone.
5. **The one at the oar sees some of the reef too,** under the sail's foot. The bow sees it whole.
6. **Which way the oar turns her,** the sail before the one who steers, a view easily lost by swiping: said by nearly all. That is 689's part.
7. **A pair can still sail apart at the beach** (pair A): one leaves while the other is walking, and each ends on a raft of their own. Older than this.
8. Holding on at the bow in the squall, and the last wording (when nobody has the oar, the rope's line once, why the sail came down) came after the last stranger: no stranger has met them.
9. The reefs are the web game's own; the game's map does not have them.

## Where it meets 689

This branch joined 685 (`feature/web-game-signs`), because pointing is what the bow tells by. 689 has it too. A trial merge with its newest stops in eight files:

- `mates.js`, `voyage.js`: 689 calls "help!" and "you row!" by a finger rested on the raft. I took its very names (`Cries`, `cry`), so what is sent is the same; keep its version and add `asksToRow`.
- `voyage.js`: its `Gaze` eases the view while nobody works; mine brings the view back up only at the oar and the rope.
- `morning.js`: its line for whoever sits idle under a fallen mast can go: both read what to do now.
- `index.html`, `site.css`, `start.js`, the site's `README.md`: 685 joined to 690, by both of us; take 689's. `strangers.mjs`: both added a flag. `morning.css`: both added at the end.

## What was run

| | |
|---|---|
| Tests | crossing 76 (10 of them new, `along.test.mjs`), site and phone 69, server, room and people 161, pipeline 14, walk 144: all pass. 206 of the walk's leave themselves out here, as before, and one of the server's |
| Scenes | `try-along` six parts and `try` ten: all yes. `land`, which had failed two times in six, passed six in six once the cause was found. Two parts of mine that judged the pace by eleven seconds said no now and then; they ask for the pull now, and the sums say how much |
| The rest of the game | the caps, the mountain, the salt city, the people, the kept worlds, pointing, what stands on the screen: all yes on the last code; seven screens and a notch on the code an hour before |
| Windows | the seven shaders touched or beside them draw by Direct3D 11 |
| A dot's sums at most | plain sea 935; with a gust near 969; with a reef near 1,216. The thin sail costs what the sail does. None is used when there is nothing near |
| A slow line, 3 Mbit/s | one can move after 4.1 s, as before; 10 KB more |
| Lint | no errors; nothing under `unity/` was touched |

Not done: triangles and draws on a phone were not counted anew (the reef adds one draw).

## What comes next

1. **An evening for two on two real phones:** is the bow a place one likes to be?
2. A second kind of "look!": go there, or keep away.
3. Something for the bow between the reef and the land, on the long ways: a whale, a sail far off, a second reef.
4. Gusts easier to see: catspaws of white on them, or seen from the mast alone.
5. The two at the beach who sail apart.
