# #1685: could a crew see a rip in our surf?

**Yes, at 15 m wide: from a rise at a glance, from the sand by watching a few waves. From a raft, not reliably.** The
surf needs no change: a deeper place in the bed leaves its line dark by the surf's own sums. Wider is not plainer: from
25 m the waves begin to come in through the gap, and at 40 m, in a fresh sea, it is whiter than the beach beside it.
**#1686 can be built on the bed alone**, as a reason to climb or to watch before launching. The issue's own bar (eight in
ten from the raft *and* the rise) is met from the rise only. The eyes were agents, not people, and few.

![three eyes](eyes.jpg)

*Red marks where the gap is; the pictures shown to the agents had no mark.*

## What was built

`core/Experiments/E1685`: a straight beach, 1 in 22, facing the wind, on a bed of 2 m cells through the game's own
`ShoreField`, drawn by the sea bench. Two beds: **a strip** 0.7 m deeper from the sand out, and **a sandbar** 36 m off,
1 m down, with a gap through it. The sand is scooped in 4 m behind either. Seas as the bench makes them: light 0.92 m,
fresh 1.24 m, strong 2.08 m. 126 views (three eyes, three seas, gaps of 0, 15, 25 and 40 m; noon for all, a low sun for
the bar's bed), and 45 more for three moments two seconds apart.

## What the surf's own sums say

Metres of white water on a line out from the sand, through the gap's middle and (in brackets) 70 m along the beach:

| gap | light | fresh | strong |
|---|---|---|---|
| strip, 15 m | 21 (36) | 21 (49) | 21 (83) |
| strip, 25 m | 21 (36) | 21 (49) | 37 (83) |
| strip, 40 m | 21 (36) | 34 (49) | 68 (83) |
| bar, 15 m | 15 (26) | 24 (34) | 59 (67) |
| bar, 25 m | 15 (26) | 29 (34) | 64 (67) |
| bar, 40 m | 30 (26) | **48 (34)** | **83 (67)** |

On the bar itself, the dark stretch along the beach is 15 m wide in every sea for the 15 m gap; 25, 13 and 13 m for the
25 m gap; 38, 7 and 7 m for the 40 m gap. That is `ShoreField.GapsNarrowerThan` (24 m) at work. The **strip** at 15 m is
never white past 21 m, in any of the three seas; through the **bar**, a fresh or strong sea breaks again outside it.

![widths from the rise](widths.jpg)

## What the eyes said

"Right" is within the gap or 40 columns of it (the picture has 1280). "Luck" is what the same answers score when swapped
between the pictures from that eye.

**Told nothing** (24 agents, one noon picture each: where do you launch? From the raft: where do you land?):

| | bed alone | with foam and sand drawn | luck, both |
|---|---|---|---|
| sand | 5 of 5 | 1 of 3 | 3.0 of 8 |
| rise | 4 of 5 | 3 of 3 | 3.6 of 8 |
| raft | 3 of 5 | 0 of 3 | 2.8 of 8 |

Why there: nearly always "a gap in the white, darker water, a deeper channel". Several named a rip and chose it to be
carried out. With the sand drawn, two of three on the sand went elsewhere, taking the plume for a shoal. All three on the
raft named it as the stretch to keep off, as a shallow bar: the right act, for the wrong reason.

**Told the signs** (11 agents, sets of nine pictures or five beaches, some with no gap):

| | noon, bed alone | luck | noon, drawn | luck | low sun, bar alone | luck | three moments, bar alone |
|---|---|---|---|---|---|---|---|
| sand | 5 of 7 | 1.3 | 7 of 7 | 2.4 | **2 of 8** | 0.6 | **3 of 3** |
| rise | **7 of 7** | 2.1 | 7 of 7 | 2.7 | **8 of 8** | 3.4 | not asked |
| raft | 3 of 7 | 1.3 | 4 of 7 | 1.8 | 3 of 8 | 3.6 | 2 of 3 |

A gap was claimed where there was none once in 19: from the raft, under a low sun.

- **One picture sells the sand and the raft short.** Our white line is a moving front with chance breaks of its own. At
  one instant the bar may not be breaking at all; over four seconds those breaks close and the real one stays.
- **Low sun, from the sand:** looking into the glare hides it. The noon misses there were both the bar in a light sea.
- **The raft:** the surf is seen from behind, a white thread under the sand. In a light sea the break in it shows for a
  moment; in a fresh one the swell hides it.

![three moments](moments.jpg)
![low sun](low-sun.jpg)

## Foam and sand going out: the least that does it, and its cost

`Rip.hlsl`, laid into a copy of `Sea.shader`: sand-coloured water and scraps of foam carried out at 0.75 m/s, where the
shore way's unread fourth number holds a strength. One texture read more (132 for 131) and 168 sums (1.6%), every branch
counted; no frame time was measured. The same texture is read twice already, so the read could go. In the game it would be
a keyword, not a number asked at every pixel. **It isn't needed to see the gap from the rise**; from the sand it turned
two launchers away; from the raft it shows a plume, but not where the gap is.

## What #1686 would build

1. **The gap in the bed, 15 m wide** (never over 24), by the strip: it is the plainer and simpler of the two. The scoop behind it.
2. **The flow through it**, as #1686 has it. No new drawing at first.
3. **A place to look from:** put it where a rise overlooks the beach. In a fresh sea a crew coming in by raft can't be
   expected to see it, so landing beside it must cost time only (D23).
4. **Before it is switched on:** a person, in play, for ten seconds on the sand. Moving water should help them, but no
   person has looked yet.

**Not tried:** seas under 0.9 m, a grey sky, beaches steeper than 1 in 22, rocks at the beach's end, beds of 3 and 4 m
cells (the bigger islands'), the new looks (`-beach`, `-foam-torn`). The sand's shading is the bench's stand-in.

## Doing it again

`dotnet run --project core/Experiments/E1685 -- numbers 0.92 1.24 2.08`; the pictures: `core/Experiments/E1685/pictures.mjs`,
whose first line says how. Every answer beside its gap: `answers.txt`. The bench did not build on `develop` (a method
written twice, an interface's new member missing); that is mended here, in a commit of its own.
