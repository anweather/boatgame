# A body in a cave: to squeeze, crawl, climb, hold a rope, carry a light

Brief 315 of 24 December 2026. The rules are the game's plain C# (`unity/Assets/Boat/Scripts/Play/Cave/`); the test ground is a page of its
own (`tools/cave-page/`, made page on the branch `pages/body`). Nothing in the game uses the rules yet.

![Six moments of the test ground](the-test-ground.jpg)

## How a place marks what can be gripped

1. A list of lines, each a kind (`Ledge`, `Rung`, `Root`; a friend's `Palm` is made by the friend), its two ends a hand's width out of the rock, and which way the climber's side is: `CaveGrip(kind, a, b, side)`. Nothing that is not listed can be held.
2. Lines no more than 0.9 m apart on the way up, and the last one is the lip itself: at a lip one is over it if there is floor within 0.9 m behind it. A lip that has a line can also be lowered over.
3. A rope is its knot, the edge it goes over (or none), its length, and whether it is knotted: `CaveRope(tied, over, bends, length, knotted)`; `holder` says a friend has the end.

What `place()` in `tools/cave-page/hall.mjs` gives back is an example with all of it; `tools/cave-page/page/hall.js` sets it up.

## What the body does

| | Rule | Numbers |
|---|---|---|
| Low | bends at once; kneels, then lies down, after pushing on for a moment | upright 1.7 m, bent to 1.15, knees to 0.62, belly to 0.34 |
| Narrow | shoulders turn as the walls come nearer than 0.56 m; slower | gets through 0.27 m |
| Pace | by how tall one is | 1.4 m/s upright, 1 bent, 0.62 on the knees, 0.32 on the belly |
| Up and down by itself | gets up on what is waist high; never walks over an edge it could not get back up | 1.1 m |
| Before the walls do | breath from 12 to 27 a minute, view in by 7 degrees, head turned, from what is 0.8 and 1.6 m ahead | `CaveFelt` |
| Hands | both closed: one goes where one looks, a hand at a time. One closed: one hangs and looks about. None: one falls | four metres of ledges in 3.8 s |
| Over an edge | look down on it, close both: 1.86 m less to fall | |
| Rope | plain, 10 s for four metres; knotted, 6 s; two on it swing together; a friend's hands hold one and let two run at 0.35 m/s | |
| Torch | lights 3.2 to 5 m, burns 11 minutes, dims over the last 75 s, out in water, lit from another | `CaveTorch` |

**Why it cannot stick or pass through.** A place counts only if a column as thick as a chest from the side is clear of every triangle, and
one step is shorter than that column is thick. The body also keeps the trail of places it has been in, so when it is stopped and one turns
round, it can always go back along it.

**The torch, one hand or the teeth.** Both, and which hand closes decides: with the free hand alone one climbs a hold at a time, 6.3 s
where two hands take 3.8, and not up a rope. Close the torch's own hand on a hold and the torch goes between the teeth until one stands.

## For the user to decide

**Should hands tire?** Both are built (`CaveBodyNumbers.tires`) and the page asks at its door. In numbers: holding still on ledges one trembles after about a
minute and a hand slips 43 s later; on a rope it is about four times as fast; four and a half seconds on one's feet and one is
fresh. The sign is a shaking view and hands and a quicker breath; no bar.
My answer, by reasoning and not from ten players: **let them last for ever in the game, and ask for a rest only on long climbs of the peak.** In the cave the dread should come from the
dark and the rock; a clock on the hands makes one hurry, stop looking about, and leave a friend behind. On a wall 60 m high it does the opposite: it makes a ledge a
place worth reaching. So: off, and a place can turn it on.

## Proved

- `core/Tests.Player/Cave*Tests.cs`, 25 tests: 200 passages of every width, height and shape gone into and back out of; pushed against what stops it, still; an hour of
  senseless play; two friends on one rope.
- `tools/cave-page/hall.test.mjs`: the whole test ground gone round in Node by the rules the page runs on.

## What is weak

- **How fast it draws on a real laptop is not known.** It was only drawn here without a graphics card. The rules take about 1 ms a step; a picture is 0.5 to 1.3 million
  triangles, the shadow's among them. It draws coarser by itself when it is slow.
- Friends are two that the page plays. Two real people in it at once (the walking page's rooms) is not done; the rules take any number.
- One cannot let a rope down oneself or hold it for somebody on the page, though `CaveRope.Lets` and `holder` are there for it.
- Diving is not here: one does not go where there is no air (0.2 m). It is `OwnDive` on `feature/one-body`; brief 314's dive needs the two joined.
- The rock's corners are 12 cm apart, so an edge near one's face looks cut from sheet. A stranger took an earlier rock for fur; it has been made harder since and not shown again. The friends still look like dolls.
- A torch cannot be put down or handed over.

## Use

```sh
node tools/cave-page/rules.mjs     # after a change to the C#: page/rules.js (--check: is it the same?)
node tools/cave-page/hall.mjs      # the rock and what can be held, 20 s
node tools/cave-page/shapes.mjs    # hands, friends, torch
node --test tools/cave-page/hall.test.mjs
node tools/cave-page/see.mjs <folder> [belly,rope,hand]   # pictures from the eyes
```
