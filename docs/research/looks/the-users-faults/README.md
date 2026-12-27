# The user's faults of 24 December, seen mended in the built game

Pictures out of the build of `batch/the-users-faults`, 2560x1440, taken on 25 December by the scripted player at home
(`tools/measure/land/home-try.mjs`), everything new on.

| Picture | What it shows |
|---|---|
| `1-half-past-nine-by-the-fire.jpg` | three late ones; the logs lie across, one sits facing the fire |
| `2-two-at-the-end-of-the-dock.jpg` | the two who stay out at the dock's head |
| `3-eleven-in-the-walk-in-hut.jpg` | asleep under blankets, one mat free for the crew |
| `4-the-canoe-shed.jpg` | the building left of the dock: its canoes have hulls again |
| `5-ones-own-raised-hand.jpg` | one's own hand, seen as one waves |
| `6-the-great-wave-comes-ashore.jpg` | the great wave off the home beach, the sea drawn back before it |
| `7-the-valley-islands-beach-in-one-piece.jpg` | the wash runs up the Valley Island's west beach as one line, wet sand behind it |
| `8-the-shallows-from-40-metres.jpg` | the bed from above: no grid of dots |
| `9-a-torch-in-a-closed-hand.jpg` | the hand closes round what it carries |
| `still-wrong-a-tan-band-in-the-sea.jpg` | a flat tan band off the first island's beach at 9:00; in `play-mended`'s build too; the cause is not found |
| `still-wrong-homes-peak-like-glass.jpg` | home's mountain stands round itself like glass at 1.8 km; in 0.0.14 too. da9c1e6bf should put the peak back behind its cloud (not yet seen in a build); the rim, where the far shape is a little wider than the mountain, stays |
| `small-islands-cloud-1` to `3` | over small islands, from 3 and 5 km: lumpy grey-brown ovals, low; the cut sides are on other clouds. 0.0.14 has the ovals too |

Pictures 7 on, and the times below, are out of the build of f58f6c703.

## Frame times against 0.0.14

3840x2160, RTX 4080 SUPER, full clouds, the middle of the rounds in milliseconds, 0.0.14 then this build, both with their
islands' sums already kept. Whole: 4 samples, three rounds. Two thirds: the edge filter, two rounds of 0.0.14 and one or two
of this build, so a weaker answer.

| Place | Whole | Two thirds |
|---|---|---|
| fair sea | 11.92, 12.46 | 7.74, 7.25 |
| storm far off | 10.26, 10.43 | 6.14, 6.41 |
| storm near | 16.42, 16.09 | 9.42, 9.35 |
| sunset | 13.90, 13.66 | 8.11, 7.86 |
| village, 23:00 | 7.55, 7.66 | 6.05, 6.58 |
| village, noon | 12.32, 12.50 | 7.70, 8.01 |

The rounds of the fair sea lay 1.1 to 2.1 ms apart, so its 0.54 says nothing. The village by night costs the main thread
about half a millisecond more: its people now lie there asleep.
