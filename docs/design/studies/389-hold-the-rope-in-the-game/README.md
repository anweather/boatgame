# Hold the rope, in the game (brief 389)

The one thing to do in the city above the clouds (`../hold-the-rope/`, its page `pages/hold-the-rope`), in the game itself behind **`-hold-the-rope`** beside `-town peak-hanging`, off. **Nobody has seen it in Unity.** Its code compiles
as Unity would (`tools/check/unity-compile.mjs`), its rules are played whole in plain C#, and the pictures are drawn by the game's own shaders on the kit bench, from those same rules.

## For the builder with Unity: one command

Build (`node tools/make/compile.mjs build`, `node tools/make/build.mjs`), then

```sh
node tools/make/town.mjs rope <folder>     # writes the town's file again, copies the build; double-click "Hold the rope.cmd"
node tools/make/net.mjs <folder> 240 --game -town --game peak-hanging --game -town-start --game -hold-the-rope --game -people --game -talk --game -start-hour --game 14.5     # two on one machine
```

One begins beside her, half past two in the afternoon. Debug menu: "The rope: to the one who ties herself on", "The rope: on to the next noon". Lines beginning `ROPE` in the log say each stage and what each hand did.

**What to do:** wait till she holds out the end; look at it, close both hands. She pulls twice for more: open one hand, close it again. Walk back or sit (C) when it pulls. When the beam creaks, hold. Then again, and open both hands as she falls; and on the next noon. With two: when she
holds the loop open, whoever has free hands closes one there; out there one walks, crouches with C, closes a hand to tug, and both to fish.

| Look at | It should | If not |
|---|---|---|
| your two hands on the rope | fists round it, the left ahead, elbows bent; the rope goes through both and down to the coil | `RopeLines.Grip`; how the fingers close is `FingerSums.OnBar`, as on a boat's sheet |
| the second and a half before she falls | a groan from the beam, your hands go out a little with her | `RopeFelt` |
| the fall | the pull is gone for a blink and the hands come back; then they are torn out, the eyes after them, a knock; only then rope runs and feet slide | `RopeFelt.SnapSpeed`, `HandsLead`, `Slack` |
| your feet when it pulls | slide to the kerb; there you sit by yourself | `RopeKeeping.Walks`, `CarriedElse.sitsDown` |
| C while holding | sits, never lies down, never on the edge with legs over it | `SailorResting.SitAshore`, `LieAshore` |
| the rope | no flicker, as thick as a boat's; it turns to the eye, so look at it from close by | `RopeInPlay.Line` |
| the thread | on the left wrist, on the skin, on yours and on a friend's | `RobotBodyThread` |
| the palm held up while she ties it | open, before you, let go again after | `RopeInPlay.ShowsTheWrist` |
| hanging, as the friend | the rope before your face, both hands on it, the beam above | `RopeGround.OutFeet`, `RopeLines.OutGrip` |
| coming in again, as the friend | on the boards beside the other, no fall | `RopeInPlay.Out` |
| the nets far off, as a gust comes | belly one after another, the kite drops, and seconds later the wind | `RopeShapes.Nets`, `KiteAt` |
| a friend's hands over a real network | what they do is there in a tenth of a second, no jerks as she falls | `RopeInPlay.TellsOut` |
| the first frame they are drawn | no hitch over 16 ms | `DeedFolk.Ready` |
| the chair in the other city (`hollow.mjs chair`) | as before: its people are drawn by the same new file | `DeedFolk` |
| the cost, `RopeInPlay.Update` | not measured. About 12 lines, four near bodies, one net mesh of 1,920 corners laid each frame within 160 m | |

## What the game had, and what was missing

| | Serves as it is | Was missing | Size |
|---|---|---|---|
| the rule | `HeldRope`, `RidgeGust`, `RopeRound` | who is who in a crew, going away, the next days, one's own feet without waiting for the host | `RopeKeeping`, 316 lines; 20 in `RopeRound` |
| the rope | a boat's sheet: a line renderer in the kit's rope | where it hangs, winds, lies and coils | `RopeLines`, 349 lines |
| hands that close on it | the grips, one's own and a friend's (`CarriedElse`, from the chair) | one hand at a time, being pulled, being where no ground is | `CarriedElse` 20 lines, `SailorOnARope`, 43 |
| her | living bodies, acts (`LiveBody`) | walking a line, leaning out, falling, hanging, tying; two near figures | `RopeBody` 118, `RopeFolk` and `RopeSpeaks` 425 |
| drawing the few people of a deed | written inside the chair | the same for two deeds | `DeedFolk`, 154; the chair is 88 lines shorter |
| the fall in the arms | a landing's dip | all of it | `RopeFelt`, 109, no Unity in it |
| the signs of a gust | nets' lines, a rule | cloth that fills, a kite that drops | `RopeShapes`, 107 |
| the water | nothing runs in this town's gutters yet | | white threads and a strip in the kit's looks: a stand-in |
| a second computer | the shared world's asking and telling | two messages: one's hands when they change; the whole as 43 numbers with one holding, ten times a second while she is out | 10 lines |
| sounds | groan, knock, scrape, cable, wind | nothing made anew | |

## How it is kept right

The host decides. A friend's machine tells its hands; its own feet and a fall under way do not wait. `core/Tests.Games/RopePlayedTests` plays two machines a tenth of a second apart: held; let go; asked and not asked for tomorrow; two on the rope; a friend out in her stead; whoever holds goes away as she
walks out, falls, climbs or rests; somebody else picks the rope up; whoever is out goes away; somebody comes half way; nobody comes; night; a day that begins in the middle. **After every one the next day is right.** `core/Tests.Islandmaker/RopeFolkTests` holds the bodies (nothing of her moves faster than
9 m/s from frame to frame, 13 in the fall), the rope in the hands, and that the hands come back before they are torn out.

What was decided for that, and is not on the page:

- **Held, the gutter stays in its hook and the water runs for three days;** then it has slipped again and she ties herself on anew. On the page every round is the first.
- **She is there from half past six to half past six.** What is begun is ended by night too.
- **Nobody holding for 45 seconds, she comes in by herself.** If whoever is out leaves the game, she is on the boards in their place: nobody is put out on the beam.
- **Tomorrow is a real day.**

## The moments, beside the page's

| The page | The game's shaders |
|---|---|
| ![](../hold-the-rope/1-the-end-of-the-rope.jpg) | ![](1-the-end-of-the-rope.jpg) |
| ![](../hold-the-rope/2-her-back.jpg) | ![](2-her-back.jpg) |
| ![](../hold-the-rope/3-the-nets-fill.jpg) | ![](3-the-nets-fill.jpg) |
| ![](../hold-the-rope/4-she-slips.jpg) | ![](4-she-slips.jpg) |
| ![](../hold-the-rope/5-the-thread.jpg) | ![](5-the-thread.jpg) |
| ![](../hold-the-rope/6-or-you.jpg) | ![](6-or-you.jpg) |
| ![](../hold-the-rope/7-the-friend-hangs.jpg) | ![](7-the-friend-hangs.jpg) |

Besides: ![](a-the-hands.jpg) ![](b-it-goes-taut.jpg) ![](c-the-water.jpg)

`node tools/kit-bench/scenes.mjs docs/design/studies/389-hold-the-rope-in-the-game/views.json out/` draws them again (some four minutes). **What they do not show:** the sky and the empty air below are the bench's, the game has its clouds there; one's own arms are hers, in her wide sleeves, and close
their fingers by the crowd's plain rule: the game's are the player's own, whose fingers close on what they hold.

## Weak still

- **The water** is thin white lines and a dark strip. The gorge's water shader on the same course would be about two hours.
- **The rope is flat** from very near: no strands. The page's is round and twisted. A line renderer has no more.
- **Nobody's look is turned:** the page turns one's eyes to her as she comes with the thread, and down to the gutter as the friend. Here one must look oneself.
- **The thread is not saved,** and nor is a gutter hung: a game loaded begins with her on the boards and bare wrists. It wants a line in the save.
- People who see the thread do not nod yet. No rags of cloud come over the edge.
- The place's own people within 3.4 m of the beam are left out while the switch is on, or one of them stands in her.
- Friends' bodies do not lean back with the rope; their hands are on it.

The lint's six errors are counts that came with the merged branches (landplan, islandmaker, city, sound over `tools/work/inside-known.txt`); none is this branch's own. The page's own rope test (`tools/walk-page/rope.test.mjs`) skips itself here: it wants the place made for the page first, so the page was
merged and its rules turned again, but not played.

**For the user:** the three days are new and are ours; the rest of the questions are the page's (`../hold-the-rope/open-questions.md`).
