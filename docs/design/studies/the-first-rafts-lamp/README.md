# The first raft has a lamp (brief 365)

**Not ready: three of four new strangers would not go on for an hour, one would, "but only just".** So neither `-dark-nights` nor `-first-lamp` is put up for the list `-all-new` turns on. Both are off.
The lamp did what it was for: the first crossing, too dark for all four last time, is fine for all four now. What they miss is somebody to arrive to, and one picture by day.

![with and without](with-and-without.jpg)

The moon is the same on both sides, and it helped too: a new game's moon now lights the first crossing (`MoonStart` 6.5). The last four strangers saw a crossing with neither moon nor lamp.

**For the user:** may the first raft have this lamp? No costs nothing: leave `-first-lamp` out.

## What is there, behind `-first-lamp`

![the camp by day](the-camp-by-day.jpg)

1. **It hangs at Maru's old camp**, cold, on a stick with the clover knot, by the dead fire. Nobody has been there for long, so it does not burn. It is seen from where one wakes, in worlds 1 to 12 (tested).
2. **A hand takes it** as it takes a torch. From then on it burns by night, in a hand, on the sand or on a deck, and nothing counts how long. Nobody is seen to light it: like every lamp in the game it lights itself at dusk.
3. **A bare pole stands at the finished raft's stern.** Let go while looking at it, or anywhere on her deck, the lamp hangs there. Forgotten, it stays where it lies. Not taken, the crossing is as dark as it was.
4. **The old woman**, in the evening: "Whose was that lamp? I filled it and cut the wick, and now I count you by it." A crew without one gets hers, and her old line. Maru, once: "Turn the glass a little. That one smokes on the left."
   The brief asked for one line; the talk's own rule wants two people for whatever the crew has done.
5. **Two people:** the host keeps it. Each machine lights it by itself from where it is; with `-dark-nights` the other sees it as a point from afar. Who joins later is told where it lies, or that it hangs. A save keeps that it was found.

It needs `-cay-made`, `-raft-made` and `-trade`, all in the normal game. Its stick is 1,330 triangles. Low detail: one light, no shade.

![the walk by night](walk-by-night.jpg)

A pair comes home at six in the morning, not by night; the last two are for a crew that comes later.

## The four strangers

Agents, not people. Told nothing; the twelve [pictures](pictures/) in order.

- **Would you go on?** No, no, no, yes "but only just". The three would play ten or fifteen minutes more to reach the village: "If that place was alive, I'd change my answer."
- **Works for all four:** the crossing, steering for the red light under the sail (10); the village (12); the raft that has grown (32): "the first sign I have been getting somewhere".
- **What they lack, all four:** something that happens when one arrives, people close by; and daylight, "not one of the twelve is in proper day". The twelve are the night's pictures, so they could not have seen either.
- **Worst, all four:** the wood by night (21): still far too dark, and it looks broken.
- **Two things a maker could mend:** ashore is cruder than at sea (21, 37), "so the reward for sailing is worse than the sailing"; and the high island has no light, so there is no reason to go (18).
- **Faults they saw:** the moon a squashed egg (10: the wide view stretches it at the edge; not looked at in the game); torn holes in dark clouds (8, 9, 34); the green band on the horizon (20); the friend's face black beside the lamp (11); the stakes over the path (37). None of these is mended.

## Mended on the way

- **A torch at night blinded more than it lit:** it lit 5 m of ground and took most of the eye's sight. With `-dark-nights` it lights 18 m and takes little.
- **The bright green squares** were ginger and heliconia from some way off, drawn as flat cards. They are fans of leaves now, **for everybody, with no switch**.
- **The flat fall and stream** were the bench's; it draws the game's own water now. The friend's gap at the shoulder is closed, and they look ahead.

## Proved, and not

- **Nothing was seen in Unity.** To look at first: taking the lamp and hanging it; its light in the hand; a friend's lamp from afar; a hitch the first time it is lit; what the torch's longer reach costs.
- All 68 assemblies compile, and the tests of what was touched pass; the lint ends "no errors". The ground's, the sea's and the sky's shaders compile for Windows and the Mac. `stack/1224-after` is merged in up to b16b6d7f0. The whole core was not run.
- **Picture 21 was moved** from the black beach into the wood, by a resin tree with a torch, so it is not the same view as the last strangers'. In 8 and 9 the people and the raft are the bench's plain ones.
- `-a-lamp-with-a-lid` is a second lamp for a hand; the two were not tried together. **Its numbers begin at 70, which are the timber logs' too** (`LidLamps.FirstId`, `Haul.FirstTimber`): not mended here.

## Again

`BENCH_MOON_START=6.5 node docs/design/studies/first-three-hours/draw.mjs <folder> --only 8,9,10 --night-at-sea --first-lamp --hours <hours.json>`; the hours by `NightsCounted hours 6.5 1 <picture:second> ...`.
