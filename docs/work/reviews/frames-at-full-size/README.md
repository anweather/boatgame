# Frames at full size (3840x2160), and the stops of a second

2027-01-01, `bugfix/frames-at-full-size` from `stack/play-full-speed-7-unity`, on the user's PC (RTX 4080 SUPER, Ryzen 7 7700X, a screen of
3840x2160 at 143 Hz). The build to play is `unity/Builds/frames-trial` in the main clone; the one before it is `play-full-speed-7`.

## What is not right

1. **The line of 120 is not held everywhere.** Home's village stands at 114, and the first two minutes at home and in the valley at 93 to 114, home's third and fourth at 101 and 106.
2. **The raft at sea from the afternoon on is the dearest view.** The sea's own shader takes 3.6 to 4.3 ms, and all clear things together up to 7.4, of the 8.3 a picture may take; the trial was not walked there after four in the afternoon. Six parts of it were left
   out by turns: none is waste. The dearest, the torn foam, is some 1 ms (give or take 0.3) at midday and is wanted. Less than that needs a sea worked out another way.
3. **The smaller picture can be seen on water.** Where 120 is not held the picture is drawn at 85 in the hundred and sharpened, and the
   sharpening puts grit and hard dark lines on the sea and in far trees (`rung-plain-*.jpg`, `rung-water.jpg`). Spread without sharpening it is close to the
   whole picture and saves the same. **To be judged**; it is one line (`PictureRungs.Sharpened`), and it is left as it was.
4. **Once at 85 the picture did not come back to whole** in any walk, not even in the castle town at 137 frames: the rule for going back asks for more room than is needed.
5. **The first start of a new version is not proved.** The driver already knew these forms from the test builds, and its cache is not ours to empty.
6. **One picture of 0.8 to 4 s still stands as the start lets go** (4.0 s at the first start of a new build's folder, some 1 s later; 1.4 s in the seventh). The
   log counts it and does not name it; whether the black still covers it was not looked at. The very first valley start of the trial also stood still twice for 4.9 s, 60 s
   in, with the card idle; it did not come back in four more valley starts, and its cause is not known.
7. **Small stops of 100 to 335 ms remain** in the first two minutes: the sky's region at arrival (`Sky.StartRegion`), plants and ground brought in
   (`Islands.Update`), the storms looked up ahead. Some fall on whatever happens to run, which looks like C#'s own memory being swept; that was not shown.
8. **The gain in the tables is not all from the mends:** it has the 85 in it everywhere but at the castle's bay.
9. **Found and not touched:** a development build throws `get_isPlaying can only be called from the main thread` thousands of times
   (`Sky.Shift` asked by `SeaPastsAtOnce`). No play build's log has it.

10. **Windows' firewall prompt stood open on the desktop while this was measured**: seven of them, one at the first start of each test build (14:55 to 21:42); neither play build
    opened one. They were left alone. The game counts a minute's pictures only while it has the keyboard, so a lost focus shows as fewer pictures than their usual time allows: in
    every run of the tables the two agree, so it was in front, and each log says 3840x2160 full screen. Whether an open prompt costs something was not measured; the same six
    stood open for the seventh and the trial, and a seventh for the last build's two valley runs. The first try at the sea's parts (19:33) began with a prompt and its
    count is doubtful; the numbers here are from its repeat at 20:01. The last run ended at 22:11, with the prompts open;
    they were gone at 23:07, and nothing was measured again after that, since the PC was another project's by then.

## Before and after, 3840x2160, play builds, frames a second

One run each, the same walk, turning a quarter round every 15 s.

| place | build | minute 1 | 2 | 3 | 4 | 5 | the longest named stops, ms |
|---|---|---|---|---|---|---|---|
| home, off on the raft | seventh | 80 | 73 | 76 | 82 | | 109, 108, 107 |
| | trial | 93 | 94 | 101 | 106 | | 106, 104, 101 |
| the valley | seventh | 91 | 85 | 99 | 101 | 101 | 845, 257, 157 |
| | trial, last build, first start | 114 | 95 | 118 | 124 | 123 | 251, 162, 142 |
| | trial, last build, again | 101 | 94 | 117 | 123 | 123 | 159, 143, 126 |
| the castle town | seventh | 89 | 88 | 108 | 109 | 107 | 158, 119, 115 |
| | trial | 110 | 106 | 134 | 137 | 132 | 164, 152, 131 |
| the great fall | seventh | 110 | 84 | 98 | 91 | 88 | 337, 147, 136 |
| | trial | 136 | 106 | 128 | 119 | 117 | 335, 257, 242 |

Home, the castle town, the great fall and the standing looks were walked on the build before the last, which lacks only the valley's mend (0.8 s). That build's own
first valley start was the worst run of all: 78, 103, 85, 110, 112, with stops of 4931, 4877 and 1067 ms.

Standing still, mean of three looks:

| place | seventh | trial | the card, ms, seventh | trial |
|---|---|---|---|---|
| valley, under the cliff | 115 | 123 | 7.6 | 6.6 |
| valley, by the lake | 106 | 125 | 9.0 | 6.7 |
| home's village | 105 | 114 | 8.3 | 6.8 |
| the raft off home, 10:40 | 125 | 126 | 7.0 | 6.1 |
| the castle's bay (whole picture) | 118 | 150 | 7.6 | 5.1 |

Pictures: `before-after-cliff|lake|village|raft|bay.jpg`, crops at full size.

## What the card spends at 3840x2160 (development build, settled, ms)

| place | all | solid things | water and other clear things | clouds |
|---|---|---|---|---|
| valley, cliff | 8.3 | 6.2 | 0.4 | 1.0 |
| valley, lake | 7.9 | 4.4 | 1.7 | 1.1 |
| home's village (before the mends) | 9.5 | 5.8 | 1.6 | 1.4 |
| raft, 13:00 | 9.2 | 1.0 | 4.7 to 5.6 | 2.2 |
| raft, 16:00 | 12.5 | 2.0 | 7.4 | 2.4 |
| raft, 20:00 | 10.6 | 0.5 | 7.4 | 2.0 |

- **Grows with the dots:** nearly all of it. With a side halved the cliff's solid things fall from 6.5 to 2.7 ms, the sea from 4.6 to 2.8, the clouds from 2.3 to 0.6.
- **Does not:** some 1 to 2 ms in the village (triangles). In the castle town's market and hall the processor is what holds the picture.
- **No waste found in:** things drawn behind others (drawing the depth first did not pay), the four samples a dot (0 to 1 ms), any single shader.
- **The card's own memory** stands at 3.5 to 3.8 GB of 16. It is not the cause of any stop.

## Mended

| what | saves | the picture |
|---|---|---|
| clouds worked out on at most 720 rows (as at 2560x1440) | 0.4 ms in the valley, 0.7 off home | `lake-clouds.jpg`, `raft-clouds.jpg`: the same to the eye |
| the noises of rock, ground and paving with fewer sums | 0.6 ms in the village (give or take 0.2), 0.7 at the bay (0.4), 0.3 at the cliff (0.3, so perhaps none) | `noise-*.jpg`: only wind and animals differ |
| a strong card begins with the whole picture and its samples | not for speed | it had settled on the edge filter for good |

**The ladder** aims at the screen's rate up to 120. Steps of 96, 92 and 88 were built, measured and taken out: they save nothing that can be measured, probably because
spreading the picture costs what the fewer dots save. 85 saves 0.4 ms on land and 0.7 to 1.3 at sea. 75 saves 0.8 to 1.7 and is not used. It changes only while the view turns, and what somebody set in the
menu stands. Beside each other: `rung-cliff.jpg`, `rung-village.jpg`, `rung-bay.jpg`.

## The stops: what each waited for

| stop | waited for | now |
|---|---|---|
| 0.8 s on arriving in the valley | a worker laying the line where the sand ends held the lock that every height asked needs | mended, with a test that fails without it |
| (none seen) the sleeping hills | the first height asked before such a ground is made would wait for all of it | answers "no ground yet"; made while looking for the stop above, which it did not mend |
| 0.1 to 0.4 s by whales | the bends of their roads, made on the main thread | made ahead on a worker |
| 1 to 2.6 s at the first sight of a place | shader forms with the dark places' word missing from the lists | made ready behind the dark |
| the same at a new version's first start | some 430 forms the driver has never seen | the dark holds up to 30 s, once, and says why; see 5 above |

## Tests, and when they ran (2027-01-01)

- In the afternoon, before the last two changes: the other core projects, all passed but for the two named below.
- 22:12 to 22:59: Landplan (1234 passed, with the valley's new test), Integration.Islands (1966 of 1967).
- 22:59 to 23:12: Islandmaker (1282 passed), and beside it Sky (851 of 852), People (374) and Patches (38). **This was side by side and took up to 11 GB**, which left
  the PC 2.7 GB and stopped another project's job.
- From 23:12, one after the other with the memory capped at 6 GB, all passed: World (125), Player (859), Sound (368), Valleychem (48), Sea (335), Life (201), Land (391).
- The tests that are kept apart as long ones were not run.
- **Two fail, and neither is from here:** `PlacedSplitIsPlacedOnOneThread(False)` (the rocks of an island placed on many threads differ from those placed on one, every time) fails the
  same on the commit this began from; `NothingInTheGameAsksForTheLeeTwice` is about `PlankWalkStep.cs`, which is not touched here.
