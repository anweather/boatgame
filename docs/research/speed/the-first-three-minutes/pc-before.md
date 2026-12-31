# The first minutes after a start, on the PC, before anything is changed

31 December 2026, 12:23 to 12:55, on the finished fifth play build (`unity/Builds/play-full-speed-5`, code a788f8978), run from a copy so that nothing in it changed. Ryzen 7 7700X (16 threads), RTX 4080 SUPER, 2560x1440, no limit on the frames, nothing else running. One run a place, so differences under some 5% mean little.

**In short.** The place itself is quick from the first minute it stands: 105 to 149 frames a second in the worst minute (the slowest five seconds: 71, castle town), and steady after the second (home, the river's mouth) or third (castle town, great fall). What one feels are stops, and they have five causes:

1. **One stop of 4.0 to 4.4 s at 18 to 23 s**, at every start, behind the dark. The sky's cells and the birds' first look are in it.
2. **A second and third stop of 0.6 to 1.3 s at 22 to 26 s where a start puts the ship to sea** (all but home): the boats' stand-ins, the sea's sound (1.2 s once), what the ears hear (0.9 s once), whales (0.4 s once).
3. **Every two seconds, for ever, one frame of 35 ms at the river's mouth**: `Birds.Look`, 26 ms at the river's mouth and 13 ms in the castle town. It does not end with the first minutes. At home and at the great fall it is not over 25 ms.
4. **The island's own plants and grass while it is raised**: `Islands.Update`, up to 0.4 s in one frame at the great fall.
5. **The castle town's people in minute 2**: 49 frames over 25 ms, 2.2 s together, most in `VillagePeople.Update` and `BeastsDrawn.Ask`.

The processor is busy all this time: 10 to 13 of its 16 threads in minute 1, 7 to 9 in minute 2, 4 to 6 in minute 3, 2 to 3 from minute 5. So the slower second minute goes together with work in the background; that the one causes the other is likely but not shown.

**56 to 77 at the river's mouth, as the fifth build's write-up says, was not seen again:** the slowest five seconds there were 96. Under which conditions it was read then is not written down.

## Minute by minute

A minute counts from the start of the program, minute 1 being its first 60 seconds. Frames and the three times are means over stretches of 5 s, each frame counted once. "Not asked" is while the island is not there yet; the stops are counted in those minutes too.

### Home, the village (start file 1)

Stands after 33 s.

| Minute | Frames a second (slowest and quickest 5 s) | Main thread ms | Render thread ms | Card ms | Longest stop | Frames over 25 ms, and what they took together | GB at its end: private, working set, the whole card |
|---|---|---|---|---|---|---|---|
| 1 | 116 (114 to 118) | 7.8 | 2.5 | 7.9 | 4128 ms at 19 s | 79, 8.2 s | 5.3, 6.4, 3.0 |
| 2 | 135 (113 to 145) | 6.2 | 2.2 | 6.1 | 76 ms at 71 s | 25, 0.9 s | 6.8, 7.8, 3.1 |
| 3 | 147 (143 to 150) | 5.3 | 2.0 | 5.2 | 0 ms at 0 s | 0, 0.0 s | 6.8, 7.8, 3.1 |
| 4 | 147 (142 to 151) | 5.3 | 2.1 | 5.5 | 0 ms at 0 s | 0, 0.0 s | 6.8, 7.8, 3.1 |
| 5 | 148 (143 to 154) | 5.1 | 2.0 | 5.2 | 0 ms at 0 s | 0, 0.0 s | 6.9, 7.9, 3.1 |
| 6 | 143 (132 to 147) | 5.4 | 2.1 | 5.6 | 67 ms at 325 s | 8, 0.3 s | 6.9, 7.8, 3.1 |

The same with nothing kept on the disk, as on somebody's very first start (the folder `IslandCache` taken away). Stands after 38 s, five seconds later; the rest is the same.

| Minute | Frames a second (slowest and quickest 5 s) | Main thread ms | Render thread ms | Card ms | Longest stop | Frames over 25 ms, and what they took together | GB at its end: private, working set, the whole card |
|---|---|---|---|---|---|---|---|
| 1 | 126 (126 to 126) | 7.1 | 2.4 | 7.5 | 4431 ms at 23 s | 66, 7.5 s | 5.1, 6.2, 3.0 |
| 2 | 134 (108 to 148) | 6.1 | 2.2 | 6.2 | 110 ms at 60 s | 29, 1.1 s | 6.9, 7.9, 3.1 |
| 3 | 147 (140 to 153) | 5.2 | 2.1 | 5.5 | 0 ms at 0 s | 0, 0.0 s | 7.0, 8.0, 3.1 |
| 4 | 147 (140 to 153) | 5.2 | 2.1 | 5.4 | 0 ms at 0 s | 0, 0.0 s | 7.1, 8.1, 3.1 |
| 5 | 149 (144 to 156) | 5.0 | 2.0 | 5.2 | 0 ms at 0 s | 0, 0.0 s | 7.0, 7.9, 3.1 |
| 6 | 143 (129 to 149) | 5.4 | 2.1 | 5.6 | 96 ms at 329 s | 10, 0.4 s | 7.0, 8.0, 3.1 |

### The Valley Island, the river's mouth (start file 4)

Stands after 39 s. The most memory of the four: 9.6 GB.

| Minute | Frames a second (slowest and quickest 5 s) | Main thread ms | Render thread ms | Card ms | Longest stop | Frames over 25 ms, and what they took together | GB at its end: private, working set, the whole card |
|---|---|---|---|---|---|---|---|
| 1 | 116 (116 to 116) | 7.6 | 1.2 | 6.0 | 4341 ms at 19 s | 98, 11.0 s | 5.3, 6.7, 2.8 |
| 2 | 136 (96 to 156) | 6.2 | 1.1 | 5.3 | 147 ms at 91 s | 69, 2.9 s | 9.5, 10.3, 2.9 |
| 3 | 154 (146 to 157) | 5.2 | 1.0 | 4.8 | 48 ms at 167 s | 30, 1.1 s | 9.5, 10.3, 2.9 |
| 4 | 156 (153 to 161) | 5.0 | 1.0 | 4.8 | 37 ms at 183 s | 30, 1.0 s | 9.5, 10.3, 2.9 |
| 5 | 156 (150 to 161) | 5.0 | 1.0 | 4.8 | 36 ms at 297 s | 30, 1.0 s | 9.5, 10.3, 2.9 |
| 6 | 149 (142 to 156) | 5.2 | 1.1 | 5.1 | 60 ms at 330 s | 24, 0.9 s | 9.5, 10.4, 2.9 |

### The castle town, the market (start file 2)

Stands after 42 s. The slowest of the four, and the only one that never comes near 150: `VillagePeople.Update` is 2.5 to 3 ms of every frame there.

| Minute | Frames a second (slowest and quickest 5 s) | Main thread ms | Render thread ms | Card ms | Longest stop | Frames over 25 ms, and what they took together | GB at its end: private, working set, the whole card |
|---|---|---|---|---|---|---|---|
| 1 | not asked: the place does not stand yet | | | | 4019 ms at 18 s | 145, 11.8 s | 5.8, 7.2, 2.8 |
| 2 | 105 (71 to 130) | 9.5 | 1.5 | 8.4 | 141 ms at 85 s | 140, 5.6 s | 8.0, 9.0, 3.1 |
| 3 | 126 (111 to 138) | 7.9 | 1.4 | 7.3 | 36 ms at 152 s | 43, 1.3 s | 8.0, 9.0, 3.1 |
| 4 | 119 (114 to 124) | 8.4 | 1.4 | 7.6 | 51 ms at 180 s | 43, 1.4 s | 8.0, 9.0, 3.1 |
| 5 | 128 (119 to 131) | 7.8 | 1.3 | 7.2 | 34 ms at 262 s | 31, 1.0 s | 8.0, 9.0, 3.1 |
| 6 | 128 (125 to 129) | 7.8 | 1.3 | 7.3 | 114 ms at 326 s | 25, 1.0 s | 4.5, 6.6, 1.7 |

### The great fall, in the gorge (start file 10)

Stands after 97 s: over half a minute longer than the others.

| Minute | Frames a second (slowest and quickest 5 s) | Main thread ms | Render thread ms | Card ms | Longest stop | Frames over 25 ms, and what they took together | GB at its end: private, working set, the whole card |
|---|---|---|---|---|---|---|---|
| 1 | not asked: the place does not stand yet | | | | 4074 ms at 19 s | 36, 7.3 s | 4.6, 6.1, 2.7 |
| 2 | 149 (149 to 149) | 6.0 | 1.3 | 4.1 | 389 ms at 97 s | 113, 4.4 s | 5.4, 6.7, 2.9 |
| 3 | 165 (148 to 178) | 5.1 | 1.2 | 3.8 | 42 ms at 122 s | 11, 0.3 s | 5.4, 6.7, 3.0 |
| 4 | 176 (170 to 179) | 4.6 | 1.2 | 3.5 | 27 ms at 194 s | 2, 0.1 s | 5.4, 6.7, 3.0 |
| 5 | 183 (179 to 186) | 4.3 | 1.1 | 3.4 | 0 ms at 0 s | 0, 0.0 s | 5.4, 6.7, 3.0 |
| 6 | 183 (179 to 186) | 4.3 | 1.1 | 3.3 | 0 ms at 0 s | 0, 0.0 s | 5.4, 6.7, 3.0 |
| 7 | 179 (170 to 184) | 4.5 | 1.1 | 3.5 | 78 ms at 389 s | 7, 0.3 s | 5.5, 6.7, 3.0 |

The last minute of each table has the picture taken at the end and the game closing in it: leave it out when comparing.

## How it was asked

From the root of the repository in Git Bash, `B` a build's folder, once a place, one after the other:

```
D=docs/research/speed/the-first-three-minutes/pc
node $D/first-minutes.mjs $B 1 $D/home.isle.txt out/home 420
node $D/first-minutes.mjs $B 4 $D/mouth.isle.txt out/mouth 420
node $D/first-minutes.mjs $B 2 $D/town.isle.txt out/town 420
node $D/first-minutes.mjs $B 10 $D/great-fall.isle.txt out/great-fall 440
```

- The program takes the switches out of the start file with that number and adds: `-new-game` where it is missing, `-home-try <place>.isle.txt -frame-watch 0.025 -save-folder <out>/save -logFile <out>/game.log -screen-width 2560 -screen-height 1440 -screen-fullscreen 0`. More switches go after `--`, for example a new one to compare.
- **What the player does:** the start file begins as always; as soon as the scripted player is there (18 to 23 s) it flies to the place, waits till the island stands, and stands still looking one way. `fair` holds the weather, so the numbers can be compared. It is not somebody walking about: whoever turns and walks sees more stops than these.
- `frames.csv` (every 5 s), `stops.csv` (each frame over 25 ms: when, how long, and what of ours cost most in it, in ms) and `memory.csv` (every 5 s, with the processor's seconds and the card's load) of each run lie in [`pc/`](pc/).
- **Reading `stops.csv`:** a name in the brackets can be work of several frames or of several threads added up: `Sky.Cells: 9178` stands in a frame of 4128 ms.
- `node $D/first-minutes.mjs read <number> <place>.isle.txt <out folder> 420` reads a finished run again.

## Not done

- No second run of any place, so the spread from run to run is not known.
- A start with a shader store of the graphics driver emptied: the driver had seen this build before.
- Nobody walked; the weather was held.
