# The seventh play build on the PC

The night of 1 January 2027. The build lies in `unity/Builds/play-full-speed-7`, made at f512b8c97 with the cities' mend in. **Not ready: its memory grows too far, see 1 under what is wrong.** NVIDIA GeForce RTX 4080 SUPER, 2560 by 1440.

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
| Cliff city, 15 s after it stood: quay, stair, 300 m off | 74, 49, 94 | 80, 103, 100 |
| Giant city, the same: quay, 300 m | 169, 166 | 121, 163 |
| Chalk city, the same: quay, street, 300 m | 115, 133, 129 | 114, **115**, 129 |
| Ships' city, the same: ring, 300 m | 76, 121 | 114, 131 |
| Dam, from the sea | not there | 200 |

Under 120 where the sixth was over: only the chalk city's street, measured once and not again after a longer wait.

| Stops, waits and memory | Sixth | Seventh |
|---|---|---|
| Longest stops, arriving at the cliff city | 5.5 s and 4.5 s | 0.24 s |
| Longest stop, arriving at world 4's cone city | 0.34 s | 0.38 s |
| Dark at the start of the city above the clouds | 153 s | 97 s |
| First start until the island stands: great fall, valley, castle island, castle town | 99, 53, 51, 65 s | 101, 55, 56, 63 s |
| Click until one can move, home | 32 s | 32 s |
| **Whole game's memory, end of the cliff city visit** | 9.4 GB | **13.2 GB** |
| **The same, world 4's cone city** | 11.0 GB | **14.1 GB** |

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
- The warning that filled the log (68,000 lines in four minutes at the city above the clouds in the sixth) came mostly from the mesh of what people hold and from the crowd's mesh; what is left is under 10 below.
- The shaders' forms were recorded anew for this PC: 393 of 395 were ready behind the dark in the real build.

## What is wrong, worst first

1. **The game's memory grows too far. Not to be played before this is settled.** In their second minute the C# heap reached 10.3 GB at home and 10.2 GB at the dam, with 12 GB set aside, and the PC ran short of memory while the dam was measured.
   - It is not always there at the end: in the visits that end with a whole collection 2.3 to 2.7 GB is left, as in the sixth. What was set aside stays: 6.8 GB at the cliff city, sixth 3.0. None of those visits was one of the 10 GB ones.
   - It is older than the cities' mend: the first trial had it.
   - How high the sixth's heap stood at home is not known; its logs do not say.
   - **Held or not swept: most likely held for a while** (read in the collector's source that comes with this Unity, not proved by a run). The count printed is of finished sweeps, small and whole alike. A small one leaves what has lived through an earlier one; a whole one is forced when the heap has grown by a third at most, less when it is mostly plain arrays. From 2.8 to 10.2 GB in 32 sweeps several must have been whole. So a longer slice for the collector would probably not mend it.
   - Who holds it is not found. Run alone in plain C# with the play build's switches round home, these hold little: the far islands' maker and the reading of the sea for home's board (185 MB for four minutes), home raised and its rock looked over again (440 MB at most). The start's other long jobs, one after another, ask for some 14 GB in all, none for more than 3.4. What only the running game has (the drawing side, several jobs at once, cities and castles made ahead) was not tried so.
   - To find it: a walk's `memory` with `-bench-heap` now also writes who holds the C# heap, by holder, by kind and by both, into `<walk>.heap.txt`. Off in every start file. Its walk of the heap is tested in plain C#; it has not run in Unity, and needs a new build.
2. **World 4's cone city, beside the street at (228, 10, -505),** is ugly: black hollows, big flat red slabs. [Picture](pc-wrong-world-4-pit.jpg). It is no trap. [Without paving](pc-world-4-pit-without-paving.jpg) one looks through the ground at the sea there.
3. **Near rock stays coarse** for half a minute at home and over a minute and a half in the greatest cities.
4. **For its first 100 s a rough lump of rock leans against a house in the cliff city's Fowler Gallery,** then it is gone at one blow. [Picture](pc-wrong-rock-by-a-house.jpg).
5. **The foot of the cliff city's stair is under grit.** [Picture](pc-wrong-stair-foot-buried.jpg). A mend would change the ground under every city's streets, so it was left.
6. World 1's cliff city has a cave of some 440 m² (from the cities' write-up, not walked here).
7. Whales stop the game for 0.1 to 0.4 s now and then, in the sixth too.
8. The dam: a jagged edge on the lake's bed, shimmer, windows that look walled up. Some 46 s after the island stood one could still fall through the lake path at (70, -20).
9. A hard straight line in the shallows by rocks at sea, as in the sixth. [Picture](pc-wrong-line-in-the-shallows.jpg). Dark flat rock through the sand on the brook's beach. A brown strip at the great fall's gorge mouth. In world 4 a dark hollow with a light blue patch on a far hillside.
10. The log's warning "shares part of its index buffer" is rarer, not gone: none at home, the valley, the fall or the clouds (sixth, clouds: 219,952 in 6 minutes), 2,878 in the castle town (sixth 23,195), 19,404 in a round of four great cities (sixth 100,810).
11. The landing sand is packed anew for every set of switches (found by the Mac). No first start here was seen to wait for it: 0 to 4 s later than the sixth. Built without the Mac's mend.

## What was not done

At 10:03 the running batch was stopped because the PC was short of memory, and it was not begun again. Missing for that:

- **Two copies together,** at start 9 and at the dam's wheel.
- **The first five minutes beside the sixth** with `first-minutes.mjs`.
- The great cities settled, sixth beside seventh, which would say whether the chalk street's 115 is real.
- Frames at the dam, but for the one from the sea.

The triangles in the quay's shadows were not counted in the game; the 59% more is the bench's number, and the quay's frames did not fall.

`play-full-speed-7` itself was never started: the numbers are from copies, `seventh-trial-2` and for some walks the older `seventh-trial`. The dam, the plank walk, the great stair and the pass were walked only before the cities' mend was merged.

Of the quick tests the look's 265, the land's 390, the dam's 34 and the cities' 17 pass. The whole of `Tests.Landplan` did not end in 15 minutes and was cut off.
