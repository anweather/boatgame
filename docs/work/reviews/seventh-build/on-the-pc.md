# The seventh play build on the PC

The night of 1 January 2027. The build lies in `unity/Builds/play-full-speed-7`, made at 6c12b41d6: the cities' mend, the memory's mend, and the Mac's two (the landing sand's file name, the warning lines in packed pieces) are in. NVIDIA GeForce RTX 4080 SUPER, 2560 by 1440.

**Measured by turns, sixth and seventh, the same walk.** One run each, so a small difference says nothing. The line is 120.

| Frames a second | Sixth | Seventh |
|---|---|---|
| Home's village, settled / looking back | 136 / 148 | 131 / 145 |
| The same, just after the start | 95 / 89 | 96 / 99 |
| Castle town: bay, quay, market, hall, night | 123, 139, 113, 107, 159 | 129, 152, 119, 124, 167 |
| Castle island: gate, village, red gates, shrine, court | 140, 158, 173, 163, 246 | 122, 161, 181, 172, 254 |
| Valley: cliff at 3 m and 15 m, mouth, lake, falls, above | 107, 114, 131, 140, 133, 137 | 103, 122, 136, 144, 143, 149 |
| Great fall: shore, gorge, close, behind, old fire, rim, above | 141, 144, 175, 152, 205, 161, 124 | 148, 153, 174, 156, 213, 176, 126 |
| The city above the clouds | 176 | 183 |
| Giant city settled: quay | 162 | 167 |
| Chalk city settled: street | 149 | 147 |
| Cliff city settled: quay, stair | 126, 119 | 134, 139 |
| Cliff city, 15 s after it stood: quay, stair, 300 m off | 74, 49, 94 | 80, 103, 100 |
| Giant city, the same: quay, 300 m | 169, 166 | 121, 163 |
| Chalk city, the same: quay, street, 300 m | 115, 133, 129 | 114, 115, 129 |
| Ships' city, the same: ring, 300 m | 76, 121 | 114, 131 |
| Dam: from the sea, its foot, its crest | not there | 191, 181, 185 |
| Plank walk: from the sea, its landing | not measured | 151, 149 |
| From the raft off home: to the island, out to sea | stopped for memory | 147, 204 |

Settled, every place measured is over 120 but the castle town's market and the valley's cliff close by, as in the sixth.

**At 3840 by 2160 it is less.** The start files set no picture size, so on this PC the game fills the screen at 4K. In the first five minutes there the seventh makes 51 to 107 frames a second on the raft off home (two runs), 86 to 119 in the castle town, 91 to 104 in the valley, 91 to 123 before the great fall. At home the card was at its limit. The sixth's log has no such lines, so the two can't be set side by side there.

| Stops, waits and memory | Sixth | Seventh |
|---|---|---|
| Longest stops, arriving at the cliff city | 5.5 s and 4.5 s | 0.24 s |
| Longest stop, arriving at world 4's cone city | 0.34 s | 0.38 s |
| Dark at the start of the city above the clouds | 153 s | 97 s |
| First start until the island stands: great fall, valley, castle island, castle town | 99, 53, 51, 65 s | 101, 55, 56, 63 s |
| Click until one can move, home | 32 s | 32 s |
| **The program's own memory at home, 160 s after the start** | **14.3 GB, stopped** | 5.7 GB |
| Whole game's memory, end of the cliff city visit, before the mend | 9.4 GB | 13.2 GB |
| The same, world 4's cone city, before the mend | 11.0 GB | 14.1 GB |
| The same after three great cities, with the mend | 11.8 GB (without it) | 12.6 GB |

The short stop at the cliff city comes from the recorded shader forms or from a driver that knows them by now. The driver's cache was not to be touched, so which of the two was not told apart.

**The pass that lays the fallen stones (#1827)** takes, by the clock, 104 s at the cliff city, 101 s at world 4's cone city and 60 s at world 1's. Frames during it: cliff city 74 to 129 (sixth 57 to 123), then 140 (sixth 121); world 4 92 to 114, then 141 to 151 (sixth 72 to 118, then 124 to 138). No stop over 0.4 s, so it was not capped.

**Near rock on a first visit (#1827)** is fine after 27 to 34 s at home, 4.6 s on the jungle island 536936432, 7 s at the castle town, 4 s on the castle island, 2 s in the valley. On the pass's island 537591808 it was not done after 60 s.

**`-paved-streets` stays on.** World 1's cliff and cone cities show no gap and no hanging edge at the ten places where the ground is laid lowest. Without it the streets are bare grey strips and a brown stepped slab stands in one: [with](pc-cliff-city-street.jpg), [without](pc-cliff-city-street-without-paving.jpg), [the cone city's stair](pc-cone-city-stair.jpg).

## Walked and looked at

| Start | What was done | What was seen |
|---|---|---|
| 13, the dam | beach, stair, crest, wheel, the lake let down, the dry street, a house, the whole path round the lake | works. One player has the gate up in about a minute, and the street is dry some eight minutes later. [The wheel](pc-the-wheel.jpg), [the street](pc-the-dry-street.jpg) |
| 12, the plank walk | from the sea up the boards and the stair and back, 198 places | works, nowhere stuck. [The boards](pc-the-plank-walk.jpg) |
| 11, the cliff city | the great stair to its top at 52 m, Fowlers' Way to its end and back, 305 places | works. The sixth's walk stuck at the top of this stair |
| 1, home | the steps of the hill path, 158 places | work, nowhere stuck. [The steps](pc-homes-steps.jpg) |
| 1, the pass | island 537591808, 118 places | works, nowhere stuck. [The pass](pc-the-pass.jpg) |
| 1, a brook | island 536936432, up from the beach | runs from the bare rock down to the sea, no bank hangs. [The brook](pc-a-brook.jpg) |
| 4, the valley | the cliffs close by | real blocks at their feet. [The cliff](pc-the-valley-cliff.jpg) |
| 10, the great fall | gorge, close, behind, rim, above | good. [The gorge](pc-the-great-fall.jpg) |
| 2, 3, 5, 6, 7, 8, 9 | started, looked at on all sides | each begins where it should |

## Mended here

- Seven stones hung in the sky before the plank walk. Loose pebbles near the eye were laid on the ground as planned, where the rock had opened below it. A test holds it.
- The warning that filled the log (68,000 lines in four minutes at the city above the clouds in the sixth) came mostly from the mesh of what people hold and from the crowd's mesh; with the Mac's mend it does not come at all in a walk through three great cities, where the sixth writes 171,088 lines.
- The shaders' forms were recorded anew for this PC: 393 of 395 were ready behind the dark in the real build.
- **The game's memory no longer runs away.** In the second minute at home the C# heap had grown to 10 GB and the PC ran short. The fault: to throw only the shade the sun meets, the home village is looked at from every direction of the sun's path, on working sheets that are kept for the next look. A sheet too small for the next direction was laid back under the larger ones and never used again: 221 of them, 5.4 GB. Now it is let go. Every shade stays as it was. Three tests hold it, two of which fail on the old rule.
  - **The sixth has this fault too:** 14.3 GB at home, 161 s after the start, where it was stopped.
  - `play-full-speed-7` itself, started from its folder and left standing for almost eleven minutes each: at home 5.8 GB from the third minute on (6.2 while it was weighed at the end), at the dam 5.2 to 5.5. The C# heap ends at 0.8 GB in both. No exception in either log.
  - A walk's `memory` with `-bench-heap` writes who holds the C# heap into `<walk>.heap.txt`; that found it. It is in no start file.

## What is wrong, worst first

1. **The picture stands still for 0.8 to 1.6 s now and then:** before the great fall once (1.6 s), in the valley three times in five minutes (1.1, 0.9 and 0.8 s). The sixth has the same (1.6; 0.9, 0.9 and 0.8 s). Most of these are waits for the card, not the game's own work; why is not looked into.
2. **World 4's cone city, beside the street at (228, 10, -505),** is ugly: black hollows, big flat red slabs. [Picture](pc-wrong-world-4-pit.jpg). It is no trap. [Without paving](pc-world-4-pit-without-paving.jpg) one looks through the ground at the sea there.
3. **Near rock stays coarse** for half a minute at home and over a minute and a half in the greatest cities.
4. **For its first 100 s a rough lump of rock leans against a house in the cliff city's Fowler Gallery,** then it is gone at one blow. [Picture](pc-wrong-rock-by-a-house.jpg).
5. **The foot of the cliff city's stair is under grit.** [Picture](pc-wrong-stair-foot-buried.jpg). A mend would change the ground under every city's streets, so it was left.
6. World 1's cliff city has a cave of some 440 m² (from the cities' write-up, not walked here).
7. Whales stop the game for 0.1 to 0.4 s now and then, in the sixth too.
8. The dam: a jagged edge on the lake's bed, shimmer, windows that look walled up. Some 46 s after the island stood one could still fall through the lake path at (70, -20).
9. A hard straight line in the shallows by rocks at sea, as in the sixth. [Picture](pc-wrong-line-in-the-shallows.jpg). Dark flat rock through the sand on the brook's beach. A brown strip at the great fall's gorge mouth. In world 4 a dark hollow with a light blue patch on a far hillside.

## What was not done

- **Two copies together,** at start 9 and at the dam's wheel: that needs 24 GB free, and 19 to 22 were. Nobody has turned the wheel with two yet.
- **The first five minutes beside the sixth.** The seventh's are above; the sixth of that day writes no such lines.
- The triangles in the quay's shadows were not counted in the game; the 59% more is the bench's number, and the quay's frames did not fall.
- The dam, the plank walk, the great stair and the pass were walked on foot only before the cities' mend was merged; after it they were only looked at, or not at all.
- The whole of `Tests.Landplan` did not end in 15 minutes and was cut off. Of the quick tests the look's 266, the land's 390, the measures' 119, the dam's 34, the cities' 17 and the sun's and shades' 23 pass.

The numbers are from copies of the builds of that night (`seventh-trial`, `-2`, `-3`); the last of them is the same build as `play-full-speed-7`.
