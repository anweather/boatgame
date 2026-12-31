# The second play build, seen in Unity (30 December 2026, the PC)

**It can be played.** It lies in `unity/Builds/play-full-speed-2` of the PC's main clone, stamp f7794cbbe. No error in any log I read. The player's own
saves are untouched. Full-size pictures are in its folder `pictures`.

How it was looked at: files 1, 2, 3, 4 and 8 walked by script, 1, 5, 6 and 7 also started as by a double click, two copies joined with file 1.
Nobody played it by hand.

## Mended before the build

The scene could not be laid: a town's own list asked for the list of all towns before that one existed. The loop is cut (`PlacePeopled`), and
`PlacesBegunFirstTests` forbids it.

## The ten minutes

| What | Seen |
|---|---|
| Worn island near home, on foot | whole: no hole, no trench, no grey sheet. Sea-level eyes put at 250 m stood inside the hill and saw sky; that was the eye, not the island |
| Valley's river mouth and meadow | groves, reeds, flowers, 120 frames in the meadow |
| Valley's lake, and a second start | blue; the same rock both times |
| Somebody of a great city from 3 m | **not tried.** In the market's test scene somebody 4 m off is drawn |
| Raft, rope and nut after quitting and loading | **not tried**: the scripted game wrote no world to its save folder |
| Home's evening | trees dark under the sky, ground lit by the fire, somebody at the lookout for the hens at 20:00. The creak was not heard for sure |
| Clouds in a quick turn | whole in the first frame |
| Rocks at sea (file 8) | stone with grain, white water that comes with the swell, seals, mast, fisher with the lamp. No pink, no black |
| Two copies joined, 4 minutes | same hour, wind, raft and people in both, no error. They only stood there; no deed was done together |

![Meadow](pictures/valley-meadow.jpg) ![Fall](pictures/valley-fall.jpg) ![Lake](pictures/valley-lake.jpg) ![River mouth](pictures/valley-mouth.jpg)
![A rock at sea](pictures/rock-15-m-c.jpg) ![The fisher](pictures/fisher-near.jpg) ![Evening at home](pictures/evening-fire.jpg)
![A city street in rain](pictures/city-street-rain.jpg) ![On foot on a worn island](pictures/worn-island-on-foot.jpg)

## Frames a second, 2560x1440 (the line is 120)

| Place | First build | This build |
|---|---|---|
| Home's village, the same spot | 55 to 62 | 82, 86 |
| The same, both builds on this afternoon under the same set skies | 74, 78 | **94, 88** |
| Home's fire, 18:50 | - | 148 |
| Castle town: bay, quay | 113, 144 | 79, 145 |
| Castle town: market, after dark | 78, 103 | **65**, 93 |
| Castle town: great hall | 66 | 79 |
| Castle island: gate, village, red gates, shrine | 124, 209, 121, 128 | 98, 214, 135, 136 |
| Valley: mouth, lake, fall (two starts) | - | **92 and 84, 97 and 90, 104 and 95** |
| Valley: meadow, ledges, cliff, from above | - | 119 and 120, 122 and 123, 114 and 126, 109 |
| Four worn and jungle islands from the sea | - | 131 to 140 (one of the four from inside its hill) |
| A rock at sea at 30 m | - | 129 |
| A street of the chalk city, dry, first cloaks, rain | - | 165 to 193, 207, 204 |

- One reading each but where two stand. Firefox used about two processor cores when I looked, at 14:51, so the castle town's lower numbers may be partly that:
  its parts cost the same as in the first build, name by name.
- The village's old 55 was not found again even with the first build. Trust the row under the same skies: about a fifth faster.
- The city's market square with its full crowd was not reached in the real game. The test scene (`-city`) gives 275 to 360 there with the new clothes, but
  it has no world round it.
- Memory 60 to 95 s after the click: file 1 4.7 GB private, 3.7 GB working; 5: 4.2, 3.3; 6: 5.2, 4.3; 7: 4.2, 3.6.

## What is not right, worst first

1. **Hangs of 0.1 to 0.35 s** go on after the start, in the valley and the castle town. The log names `Fog.Plan` (60 to 280 ms at a time) and `Calm.Plan`
   (25 to 45 ms) again and again, on the main thread. The first build has them too. `BeastsDrawn.Ask` once took 170 ms.
2. **The river's water ends in a sawtooth** where it meets the sea on the Valley Island, right where one lands.
3. The castle town's market and the valley's mouth and lake are under the line.
4. The Valley Island's waterfall is one flat, noisy sheet.
5. The Valley Island's walls show upright ribs, which the user has said no to. The new rock is to replace them.
6. The castle island has surf and wind, and next to no voices or birds, in the village street too.
7. In the chalk city small pointed mounds of turf stand against the foot of a high wall.
8. The build took 98 minutes, most of it for a few shaders, the clouds and the land among them.
