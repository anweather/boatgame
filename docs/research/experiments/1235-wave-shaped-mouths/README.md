# #1235: a stream's mouth shaped by the waves

**Verdict: don't.** At the size the issue asks, on our 5 m rivers, the bar and the pond are too low and small to say anything
from a boat at 300 m. A metre is 2.1 pixels there. The bar stands **1.4 pixels tall from the raft and 1.6 from the
ship's main deck** (yes asked for 3; under 2 is a no), sand against the sand of the beach behind it. The water
behind it, which would part the two, is **half a pixel tall** (0.48 and 0.53), and 0.15 from the raft over waves 0.4 m high.
Only 61 to 118 pixels of the 921,600 plainly change. What says "a stream comes out here" from the boat is there
already: the valley's notch and the river's line down the land.

From above it is right: a spit, a pond, the river turned behind them. A crew would see that only from close in: the bar is 3.7
pixels tall from the ship at 150 m and 9.5 at 75 m, past the point where it could guide them.

There is **no game half**, no switch and no views file for it: a no stops at the verdict. This branch adds the views
file #1234 lacked, `tools/views/far/e1234-reef-passes-views.txt`.

## The question

On an open, wave-beaten coast a small river's mouth is pushed along the shore behind a sand spit, with a bar almost
closing it and a still pond behind; in sheltered water it builds a fan. A made island's river cuts straight through its
beach on whichever coast. If the waves shaped it, would the bar and the pond say "a stream comes out here" and "the surf
is from that side" from a boat at 300 m, or are they too low and small to see?

## The bar, written before the run

Seen from 300 m straight off the mouth, 1280 by 720, the game's 60 degree view, over the wave-beaten mouths of ten seeds:

- **Yes** if, from the raft's eye (1.9 m) or the ship's main deck (3.9 m), at the middle mouth of the row, the bar's sand
  stands 3 pixels or more tall and 20 or more long, and the water behind it 1 pixel or more, so the bar is parted from
  the beach behind it; and no island loses its last landing, no way moves, every river reaches the sea and none floods.
- **No** if, from both eyes, the bar is under 2 pixels tall at the middle mouth or the water behind it under half a pixel.
- **Unity must tell** if it falls between.

The ship's wheel deck (6.7 m) and crow's nest (14.9 m) are measured too, and so are 150 m and 75 m and a spit made
larger than the issue asks; they can say what would work, but they don't change the answer to the question asked.

## What was built

`core/Experiments/E1235/`, its own console program; it reads the core and changes nothing.

- `core/Experiments/E1235/MouthTrial.cs` lays the mouth over a settled island's own ground.
  - **How beaten the mouth is:** how squarely its shore faces the belt's wind (`WindBelts.Wind`, 1 straight on, 0 along the
    shore), times the waves' share there: 1 with no reef in front, 0.2 behind a whole reef (the city shore's own
    `LagoonShare`). 0.35 or more is beaten.
  - **Beaten:** a crest of sand leaves the beach on the upwind side, crosses the mouth and runs 1 to 3 river widths past
    it, 0.3 to 0.8 m up, 0.12 steep to the sea. The river turns behind it and comes out at its tip. Behind the bar lies a flat pond
    0.2 m above the sea.
  - **Sheltered:** a lobe as `GrownHome.Deltas`, 4 to 7 river widths out, never over half-way to the reef.
  - **Cliffs at the mouth:** nothing is laid.
- `core/Experiments/E1235/BoatEye.cs` works out the 1280 by 720 picture a boat's eye gets: every column marched over the
  ground, near ground hiding far, a strip under a pixel tall counted as the part of a pixel it is. Flat colours, no haze,
  no foam, no light, so it is kinder to the bar than the game would be, but for the surf breaking on it, which it can't show.
- Run: `dotnet run --project core/Experiments/E1235 -c Release` (about 3 minutes). Everything it says is in
  `docs/research/experiments/1235-wave-shaped-mouths/run.txt`.

## What was measured

Worlds 1 to 10, five islands a world whose recipe wants a river (49 in all, each given one, no grown land, no great site).

**Which mouths:** 12 beaten, 36 sheltered, 1 left straight (cliffs). The shore faces the wind at 16; 4 of those lie behind a
whole reef. Seven of the ten worlds have a beaten mouth among their five.

**Seen from 300 m, the middle mouth of the 12 beaten ones** (the least and the most in brackets):

| from | bar, pixels tall | pixels long | water behind it, pixels tall | pixels plainly changed |
|---|---|---|---|---|
| the raft's eye, 1.9 m | 1.4 (1.1 to 1.8) | 67 | 0.48 | 61 |
| the same over waves 0.4 m high | 1.0 (0.7 to 1.4) | 59 | 0.15 | 15 |
| the ship's main deck, 3.9 m | 1.6 (1.2 to 1.9) | 68 | 0.53 | 118 |
| the ship's wheel deck, 6.7 m | 1.8 (1.3 to 2.1) | 68 | 0.65 | 147 |
| the crow's nest, 14.9 m | 2.2 (1.7 to 2.6) | 70 | 1.00 | 177 |
| the main deck at 150 m | 3.7 (2.7 to 4.5) | 143 | 1.42 | 408 |
| the main deck at 75 m | 9.5 (6.8 to 11.5) | 297 | 3.79 | 2,259 |

No mouth of the 12 reaches 2 pixels from either eye the bar names. The fans do no better: 1.5 pixels of sand from the raft, 1.7 from the main deck.

**How big it would have to be:** from the main deck at 300 m, twice the size (a 10 m river, a bar 0.6 to 1.6 m high) gives 3.4 pixels
of bar and 0.87 of water; four times (a 20 m river, a bar 1.2 to 3.2 m high) 7.3 and 1.65. So it needs rivers three
or four times as wide as ours.

**The island's own rules, with the mouths laid:**

- No island loses its last landing: 47 to 48 on the beaten ones, 218 to 221 on the sheltered; the landable shore grows a little.
- Every river that reaches the sea today still does. On 4 of the 48 it is cut off from the sea today too (below).
- 7 points of the ways on 3 islands move, because the trial is laid after the ways. A game rule would be laid with the river,
  before them.
- 24 square metres in all of dry ground by the ponds lie under the ponds' level, along the cut banks; nothing floods further in.
- Time: planning a mouth takes 0.27 ms; a grid of an island's heights 64.4 ms against 53.5, a fifth more, since each point asks how
  near the mouth it is and near it reads the shore again. That could be made less.

## Where #1234's passes meet this

A pass lets some of the sea in, so the coast behind it is partly beaten. The waves' share behind it is 0.2 and the other 0.8 times
the square root of the gap's width (28 m) over the width and the distance to it together: 0.72 at 38 m, 0.50 at 170 m. Of the 12 mouths with
a pass, none is beaten without it and 3 become beaten with it, those that face the wind nearly straight on. The other 9 keep
their fan. A fan stops half-way to the reef, so it never fills the pass. The rules agree, but since neither shape is seen from 300 m, #1234 needs nothing from here.

## Beside the real ones

The real shape is common: Hawaii has a word for the pond, *muliwai*, where a slow stream meets the sea behind its sand
([Images of Old Hawaii](https://imagesofoldhawaii.com/muliwai/)), and California calls them
[bar-built estuaries](https://mlml.sjsu.edu/ccwg/estuary-map/), waves piling a sand barrier that all but shuts the creek in. The Big Sur
River has a sand berm and a lagoon in the dry season
([California's spill plan](https://filelib.wildlife.ca.gov/Public/OSPR/WebMapping/ACP/dfg_ospr_acp3/pdfs/sensitive_sites/3-530-A.pdf)).
I found nothing written on the shape or size of the mouths at Waipio or Pololu, and what I found on the Marquesas tells of river-mouth
beaches at the heads of bays, not of ponds. **No photographs were looked at:** the picture library refused this machine, so whether
ours look like them from above is not checked, and the row beside aerial photos the issue asks for is missing.

## The pictures

`pictures.txt` names each. In the pictures from above, today is the top row and shaped the bottom, 100 m across, north up, the wind blowing
toward the arrow's thick end. In the boat's pictures today is on the left and shaped on the right, a 240 by 60 cut of the 1280 by 720 picture
drawn four times as large.

- `docs/research/experiments/1235-wave-shaped-mouths/above-spits-1.png` and
  `docs/research/experiments/1235-wave-shaped-mouths/above-spits-2.png`: a beaten mouth from each of the seven worlds that have one.
- `docs/research/experiments/1235-wave-shaped-mouths/above-fans.png`: five sheltered ones, the other three worlds among them. The fans are ragged, two ears of sand either side of the river.
- `docs/research/experiments/1235-wave-shaped-mouths/eye-300m-raft.png`,
  `docs/research/experiments/1235-wave-shaped-mouths/eye-300m-ship.png` and
  `docs/research/experiments/1235-wave-shaped-mouths/eye-300m-nest.png`: the answer. Left and right are all but the same picture.
- `docs/research/experiments/1235-wave-shaped-mouths/eye-150m-ship.png` and
  `docs/research/experiments/1235-wave-shaped-mouths/eye-75m-ship.png`: where it begins to show.

## How it went

1. The first spit floated off the beach like a raft; its root now lies on the shore.
2. The next gave a bar 3.9 pixels tall, more than 0.6 m of sand can be: low ground behind the bar was being raised to the
   bank's height, up to 2 m, not to the pond's. Mended, it is 1.6.
3. On steep ground the channel's bank cut far into the hill; it is now kept to 3 m and a steep wall.

The sizes, the 0.35 and the yes and no were set before the runs and not moved. The faults were in the trial's ground.

## What is not checked

- The surf: waves breaking white on the bar might draw the eye where the sand does not. Only Unity shows that. It would mark
  the bar as surf, not as a stream, and the beach on either side breaks too, so it is not held to change the answer.
- The ground is drawn in play on a 2 to 4 m grid; a crest 2.4 m across would be one or two of its cells, blunter than here.

## Found on the way

- On 4 of the 49 islands (world 3 (-18, -5), world 5 (-6, -10), world 6 (-20, -6), world 9 (-9, -10)) the river does not join the
  sea today: its water is cut off within 25 m of the shore. In the pictures of worlds 5 and 9 a footpath or a cliff's foot crosses it there.
- `-reef-passes` came to this branch by its merge, from before prototype mode, and the lint fails on it: it needs a
  tidy-up issue of its own named in `tools/work/prototypes.txt`. There is none, and making one is the curator's.
