# #1272: islands coming into sight

**Verdict: level; no layout task.** Every island's summit shows another island to sail for, on all three seeds,
in clear air and in damp: 0 dead ends of 1,639 islands. Sailing the scattered seas, something new comes over the
horizon every 2 to 3 minutes of play (the raft, seated and hurried), with a median of 5 islands that stand out in
sight at once (from 1 to 18). That is the "steady chain of what's that?" the issue asks for. The open ocean's blanks
are long, as D33 means them to be.

Two things to know before reading "level":

- **By the census's own rule (anything over 0.1 degree wide, about 3 pixels), the scattered seas are a crowd, not
  two to five:** a median of 14 in sight, 4 to 47. Most of those are slivers: far islands only just showing their
  tops over the curve. Count only the ones a player would pick out without looking for them (over 0.5 degree wide,
  about 15 pixels, and over 0.2 degree of them above the curve, about 6 pixels), and it is 5. Which of the two the
  eye counts waits for Unity: a look from the deck in a scattered sea at the 2,000 km world.
- **The hurry is what makes the pace.** At the helm, unhurried (a minute of the world's own time), the raft goes 9
  minutes between new islands in the scattered seas (15 for one that stands out), and a third of an hour or more
  of blank in the longest tenth. A crew that sits gets the chain; a crew that stands does not.

Nothing was built in the game: the question proposed a change only if the measure came out short (the layout's
spacing, or D36's "an islet's summit shows the next island" spread to every island), and it did not. No switch, no
core test.

## The question

Issue #1272, after Game Maker's Toolkit's "How Nintendo Solved Zelda's Open World Problem": as a crew travels toward
one island, do two or three new ones come into view before they arrive? D33's horizon census counts what is in sight
from points spread over the sea; nobody had measured it moving. How often does a new island come into sight at a
raft's and a ship's pace, how long are the blanks, and does every island's landing and summit show a next island?

## What was built

`core/Experiments/E1272/`, a console program on the game's core; it changes nothing. Run:
`dotnet run --project core/Experiments/E1272 -c Release -- docs/research/experiments/1272-islands-in-sight [1,2,3]`
(about 15 s on 4 cores). It writes `numbers.md` (every table) and `chart-seed1.png`.

- **The world:** the made world's layout, `IslandLayout.All` for seeds 1, 2 and 3 (547, 550 and 542 islands; 61 in
  the open ocean, 357 in scattered seas, 1,221 in archipelagos together), each island the census's spot
  (`Horizon.Spots`: its top the peak, plus 16 m of trees where its biome grows them; its width from its radius and
  stretch). The four hand-made islands (home, the wreck, the forest island, the valley isle) are left out, as the
  census leaves them.
- **Seen:** the census's rules (`Horizon`), on the 2,000 km world: the island's top over the curve from the eye,
  inside the air's reach (clear 60 km, so seen to 97 km; damp 18 km, seen to 29 km), over 0.1 degree wide. And a
  third, stricter reading, **standing out**, in clear air: over 0.5 degree wide and over 0.2 degree of it above the
  curve.
- **The paces:** from W16's in-play passage to the first city. Hurried, a minute of play with the crew seated: the
  raft 373 m a minute (22 km in 59 minutes), the ship 592 m. At the helm, a minute of the world's time: the raft
  55 m, the ship 89 m.
- **The lines:** from each island's landing (its first beach's bearing, at the shore) toward the six nearest islands
  its summit shows, until 300 m off it or aground on another island (9,782 lines in clear air), and 300 random
  headings a seed from random points at sea, 30 km or till aground or within 2 km of the world's north or south
  edge. A minute at a time, the deck's eye (2.5 m) notes what is in sight, and what is new to the line: not in sight
  at its first minute, nor since.
- **From each island:** the other islands in sight from the landing's deck, and from the summit (the top plus 1.7 m
  of a standing crew, at the island's middle).

## What was measured

### Sailing random headings, the three seeds together, hurried (minutes of play)

| boat | seen | seascape | new islands an hour | minutes between new islands, median | longest tenth from | in sight at once, median (tenth to ninth tenth) | none in sight | time in blanks of 30+ min | longest blank on a 30 km line, median |
|---|---|---|---|---|---|---|---|---|---|
| raft | census | open ocean | 3.7 | 6 | 29 | 3 (1 to 9) | 5% | 48% | 36 |
| raft | census | scattered seas | 17.2 | 2 | 9 | 14 (4 to 47) | 0% | 18% | 18 |
| raft | census | archipelago | 40.2 | 1 | 4 | 57 (31 to 88) | 0% | 1% | 8 |
| raft | standing out | open ocean | 1.9 | 11 | 44 | 1 (0 to 3) | 28% | 63% | 44 |
| raft | standing out | scattered seas | 9.9 | 3 | 14 | **5 (1 to 18)** | 3% | 28% | 24 |
| raft | standing out | archipelago | 26.8 | 2 | 5 | 23 (13 to 36) | 0% | 5% | 9 |
| ship | census | scattered seas | 27.2 | 1 | 6 | 14 (4 to 47) | 0% | 8% | 11 |
| ship | standing out | open ocean | 3.0 | 7 | 28 | 1 (0 to 3) | 28% | 41% | 28 |
| ship | standing out | scattered seas | 15.7 | 2 | 9 | 5 (1 to 18) | 3% | 12% | 15 |

Damp air changes almost nothing from the deck: at 2.5 m the curve hides an island before the damp air's 29 km does
(a 40 m top clears the deck's horizon to 16 km, a 200 m peak to 31 km).

### Sailing island to island

Leaving an island for one its summit shows, the scattered seas are the same: the raft hurried sees a new island
every 2 minutes (the longest tenth 7 or more; standing out 2 and 9), 13 in sight (7 standing out, 2 to 19). From
the open ocean's lone islands, a new one every 4 minutes, the longest tenth 17 to 18; the ship spends 98% of its
time there in blanks under 30 minutes. In archipelagos a new one every minute.

### At the helm, unhurried (minutes of the world's time)

| boat | seen | seascape | minutes between new islands, median | longest tenth from | longest blank on a 30 km line, median |
|---|---|---|---|---|---|
| raft | census | open ocean | 34 | 186 | 245 |
| raft | census | scattered seas | 9 | 51 | 122 |
| raft | standing out | scattered seas | 15 | 84 | 166 |
| ship | census | scattered seas | 6 | 32 | 76 |
| ship | standing out | scattered seas | 10 | 53 | 102 |

### From each island

| seascape | islands | summit shows none, clear | damp | standing out | summit's median, clear / standing out | landing shows none, clear | standing out | landing's median, clear / standing out |
|---|---|---|---|---|---|---|---|---|
| open ocean | 61 | **0** | **0** | 15 (25%) | 8 / 2 | 9 (15%) | 27 (44%) | 2 / 1 |
| scattered seas | 357 | **0** | **0** | 5 (1%) | 46 / 10 | 1 (0.3%) | 20 (6%) | 16 / 6 |
| archipelago | 1,221 | **0** | **0** | 0 | 124 / 35 | 0 | 0 | 58 / 23 |

Every summit shows at least one other island by the census's rule, in both airs, at every scale (islets included).
The 10 islands whose landing shows nothing (9 in the open ocean, one large dome in a scattered sea on seed 3) have
their next island 11 to 26 km off, hidden from the deck by the curve, and their summits show 2 to 9: climb, and the
next island is there. Five scattered-sea islands (of 357) have nothing that stands out from the summit, only far or
low slivers: the nearest island 8 to 16 km off and 21 to 34 m high. Every case is listed in `numbers.md`.

Seed by seed (the raft hurried, random headings, census): the scattered seas give a new island every 2 minutes on
all three, with 20, 15 and 8 in sight at the median; seed 3's scattered seas are the sparsest (24% of the time in
blanks of 30 minutes or more, against 13% and 16%).

## The chart

`chart-seed1.png`: seed 1's whole world, 100 m a pixel, north up; the open ocean dark blue, scattered seas blue,
archipelagos teal, the islands sand, the hand-made islands grey. A red ring would mark an island whose summit shows
nothing in clear air and an orange one nothing in damp air: there are none. Magenta rings mark a summit that shows
nothing that stands out (6 on seed 1: 3 in the open ocean west of home, 3 in scattered seas), yellow a landing that
shows nothing in clear air (2, both in the open ocean).

## What waits for Unity or players

- Whether the eye counts the census's slivers or only what stands out: a look from the deck (and the crow's nest)
  in a scattered sea, at the 2,000 km world, in clear air. If players do see 14, the scattered seas are a crowd and
  the remedy would be the census's own dials (D33's "everyday haze", or lower islands), not more spacing.
- Whether a crew sits: the chain comes every 2 to 3 minutes only hurried. At the helm the raft's blanks in a
  scattered sea run 15 minutes and more. Watch what crews do on a first passage.
- The open ocean, standing-out reading: from a lone island's landing 44% show nothing that stands out, and a raft
  there spends 63% of its time in blanks of half an hour or more. D33 means this; its "reopen if the open ocean is too
  long a crossing for a raft" is a playtest's call.
- Trees on a summit may block the view; here a summit sees all round, as a crew would from a clearing or a climbed
  tree (D36's vantages).
