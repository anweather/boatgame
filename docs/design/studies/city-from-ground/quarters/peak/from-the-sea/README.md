# The city above the clouds, from a raft

Brief 379. **Is this mountain worth a place in the voyage?** The real peak, not the stand-in: the slopes, the rock and the town the game itself raises (`-town peak-hanging`), under the game's own sea, sky and clouds before land. Drawn on the benches, 1600 by 900; nobody has seen it in Unity.

![Twelve looks](all-twelve.jpg)

| | morning (7:24) | noon | evening (17:06) | a grey day |
|---|---|---|---|---|
| 25 km | [picture](sea-25-morning.jpg) | [picture](sea-25-noon.jpg) | [picture](sea-25-evening.jpg) | [picture](sea-25-grey.jpg) |
| 8 km | [picture](sea-8-morning.jpg) | [picture](sea-8-noon.jpg) | [picture](sea-8-evening.jpg) | [picture](sea-8-grey.jpg) |
| 2 km | [picture](sea-2-morning.jpg) | [picture](sea-2-noon.jpg) | [picture](sea-2-evening.jpg) | [picture](sea-2-grey.jpg) |

The look is narrower the farther off it is taken: 30 degrees high at 25 km, 46 at 8, 74 at 2.

## From the market over the edge, at noon, a storm behind it

![The market](market-noon-storm.jpg)

Two benches in one picture: the town by the kit's shader, laid before the mountain, the cloud and the storm (15.5 km off) by the sky's. The eye is some two metres over a standing person's.
The light on the town is set by hand to match the sky's. The cloud close under the market is burnt nearly flat white, with none of the folds it has farther off. It is not the belt: with the belt off it is the same.

## From home's beach

World 4, the only one of worlds 1 to 6 whose landing beach looks the peak's way (45 degrees off straight out to sea). In the others the peak lies 76 to 171 degrees round from it, so over the island or along its side: **on those a crew
has to walk to see it.** 32.9 km off, the look 36 degrees high.

| [First dawn](home-first-dawn.jpg) | [Night](home-night.jpg) | [A fair day](home-fair-day.jpg) | [A damp day](home-damp-day.jpg) |
|---|---|---|---|
| ![](home-first-dawn.jpg) | ![](home-night.jpg) | ![](home-fair-day.jpg) | ![](home-damp-day.jpg) |

What the paper on the three cities hoped for, and what is there:

- **"A top that floats": no.** At 33 km the foot stands on the sea's edge and the whole mountain is plain, with its belt. It is lovely, and no riddle. Farther worlds (51 to 54 km) hide some 600 m of the foot; not drawn.
- **"A star too low": only a speck,** and the light is a stand-in of mine, 110 m wide; the game draws none. The mountain's dark shape shows against the night sky and gives it away.
- **"On the days between, nothing": not on a fair day.** Under a damp, covered sky it is nearly gone, but the rain under its belt leaves a dark smudge on the sea's edge.

So if it is to be half believed, the game must hide it: the air's thickness toward it, or a rule that keeps it out of sight. That is a decision, not taken here.

## What was changed to get here

- **The slopes** (`PeakMountain`) were a bare cone. They have ribs, gullies, an uneven shore and a green foot, and the wall goes 630 m further down. At the ten eyes of the town it costs no triangle and no draw.
- **The clouds are handed the rock's own outline** (`PeakMountain.OverTheSea`). Handed the slopes alone, they left a strip of bare rock standing in front of the cloud.

## What is weak

- The town is not seen from the sea in any of the twelve: the belt hides it. At 25 and 8 km the summit stands out of it, at 2 km nothing.
- Under a grey sky the head should be gone; at 2 km some of it still shows.
- The east end of the rock is a straight upright cut, plain at 8 and 25 km.
- The shading of the slopes is the sea bench's stand-in; the rock is painted by the game's own functions, lit by the bench.

```sh
node tools/peak-bench/real.mjs <folder> [--only sea-8,market.noon,home.first-dawn]
```
