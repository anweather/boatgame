# P13: tell-tales on the sail

**Question:** would **tell-tales** (short wool yarns on both faces of the sail near its front edge) let a player find
the best trim by eye, where now only the shiver of a **flapping** sail and the boat's speed tell? (#1175, D7: read,
never worked)

## Why this one is mostly not paper

Reading a yarn is reading a thing that moves, on a sail that moves, from a boat that moves, while a hand works the
sheet: that is the game's. Paper can test one small part cheaply, though: whether a still picture of the yarns tells
a person which way to trim. If it can't, the moving yarns won't either. So this kit has two parts: a **picture sheet**
that needs no new code (about 10 minutes), then a **two-build play** once the yarns are built (about 25 minutes).

## Part 1: the picture sheet (no build)

**Make it:**

1. Take three pictures of today's canoe from her helm, sailing a reach, her sail at three trims: **eased** too far
   (just before it flaps), **set right** (her best speed on the boat speed table), **hauled in** too hard. Take them
   with `node tools/views/views.mjs <views file> <folder>` or by **playtest note** (F10) while sailing.
2. Print each on half an A4 page, and draw the yarns on each by hand as `print/P13-tell-tales.svg` shows: two or
   three pairs near the luff, the windward yarn solid, the lee yarn dashed. Eased: the windward lifts and twirls.
   Right: both stream aft. Hauled in: the lee lifts and curls.
3. Print `print/P13-tell-tales.svg` itself too, as the reference card. Beside it, a photograph of real tell-tales
   (any sailing book's) if one is to hand.
4. Make a second copy of the three pictures without yarns.

**Running it:** 2 to 4 people who don't sail, one at a time. Show the reference card for 30 seconds, then put it away.
Show the three pictures **without** yarns, in the order hauled, right, eased, and ask of each: "Should the sheet come
in, go out, or stay?" Then the three **with** yarns, in the order right, eased, hauled, the same question.

**Record sheet: the picture sheet**

| Viewer | Without: hauled | Without: right | Without: eased | With: right | With: eased | With: hauled | Seconds to answer, with (avg) | What they looked at (their words) |
|---|---|---|---|---|---|---|---|---|
| | in / out / stay | | | | | | | |
| | | | | | | | | |
| | | | | | | | | |
| | | | | | | | | |

Right answers: hauled → out; right → stay; eased → in.

- **Go on to part 2** if with yarns most viewers get all three right and without them most get one or two. **Stop** if
  they get them right without yarns too (the sail's own shape already tells) or wrong with them (the drawing can't
  be read; try fewer, brighter yarns before building).

## Part 2: the two-build play

Needs the experiment's small build: two or three pairs of yarns on the canoe's sail, each a short line drawn from the
sail's angle to the wind (`Sail.AngleOfAttack`) on the sail's own shape (`SailShape`), behind a switch. Best taken
with or after the stalling sail, so hauling in too hard costs something the yarns can warn of.

**Players:** 2 new to the canoe, one at a time, and the person running it with a watch.

**The runs:** each player sails a reach and then a beat, once without yarns and once with (player 1 without first,
player 2 with first), about 3 minutes each. Before each run the sheet is set wrong by the runner (hauled in hard on the
first, eased on the second). The player is told: "Find her best speed with the sheet alone." Her best speed on each
point of sail comes from `node tools/measure/boats/polar.mjs Canoe`.

**Record sheet: the play**

Player: ____________   Date: ______   Best speed, reach: ____ kn   beat: ____ kn

| Run | Yarns? | Seconds to within 0.5 kn of her best | Overshot? (flapped, or went past best and back) | Said they read the yarns? |
|---|---|---|---|---|
| Reach | without | | | |
| Reach | with | | | |
| Beat | without | | | |
| Beat | with | | | |

- After, ask: "What told you when it was right?" ______________________________________
- "Did you look at the yarns, the sail, or the water?" ______________________________________

## Take it, or don't

- **Take it** (build the yarns): with yarns, both players reach her best speed faster on both points of sail (a third
  faster or more), and they say they read the yarns.
- **Don't:** no faster with yarns, or faster but they say they watched the speed, the wake or the sail's shiver: then
  the yarns are only a look.
- If they are faster on the reach and not the beat, the yarns are drawn too small to see past the bow.

## What it can't tell us

- How the yarns read on other boats, at night, in rain or from a crew member not at the sheet.
- Whether a player learns to trim by them over hours of play, or stops looking once they know the boat.
