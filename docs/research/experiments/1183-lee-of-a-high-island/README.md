# The lee of a high island (#1183)

**The question:** if a tall island cast a wind shadow, would a crew read the lee on the water, shelter in it, and be
caught by it?

**Verdict: take it, once a builder has looked at it in play.** It reads at a glance from any hill or from half a mile; it is the best
answer there is to a great storm, and not a sure one. Two things to judge first: from a raft's deck a mile off it is only a
hairline, and one city's quay in ten lies in its own hill's lee.

Behind `-wind-shadow`, off by default. Off, the wind, the waves and the pictures are the same as before, to the bit.

## What was built

- `Sky/WindShadow.cs`: the sums (`unity/docs/weather-and-storms.md`, "The wind shadow"). `Sea/SeaWindShadow.cs` lays them
  on the sea; `Sea/Shaders/SeaLee.hlsl` is the same sums for the water, the grass and the trees (40,000 places compared:
  apart by 0.000004 at most).
- Beyond the brief: the waves the wind raises lie lower in the lee too (a third as high at its heart). Without that the
  water was not smooth, and a great storm's sea stood as high behind a hill as in the open.
- The start's scripted breeze has no shadow in it, so the first trip is as it was.

## Pictures

Six rounds on the sea bench, then the pale water and the gusts' dark fans retouched (`rounds.jpg`).

1. `from-the-hill-off-and-on.jpg`: from home's summit, the wind from the west: a pale lane, dark cat's paws down both sides.
2. `gust-down-the-cliff.jpg`: in the lee, a falling gust's dark band coming out from under the cliff; and from above.
3. `from-the-deck-three-times.jpg`: the horizon three times larger, from the deck: a mile off, off then on; half a mile off, off then on.

`beside-the-canaries.jpg` sets the lane beside [NASA's photograph of the Canaries](https://earthobservatory.nasa.gov/images/81421/trailing-the-canaries)
(public domain). No free photograph of a lee taken from a boat was found. The smoke is laid over the bench's picture by `smoke.py`
from the game's own numbers for it; there is no village or palm in these pictures.

**Not reached:** "from a raft a mile off one can say: there is the lee". The eye is 2.6 m up, so at a mile the lane is one row
of a 720-row picture, close to the sky's own colour. At half a mile it is three or four rows, plain. The village's smoke stands
steeper but not straight: with the wind from the west the village still has half of it.

## What a crew does with it (the core's own raft; `crew.txt`, `past.txt`, `sides.txt`)

| | in the open | in the lee, 5 to 8 heights |
|---|---|---|
| resting, a fresh wind (8 m/s): the wind | 8.1 m/s | 2.3 |
| rocking | 3.9 degrees | 1.7 |
| drift in 15 minutes | about 870 m | about 155 m |
| at anchor in a gale: dragged in 90 s | 5.5 m | none |
| at anchor in a great storm: dragged in 90 s | 38 m | under 1 m |
| a squall, the sail left up: the mast | broke in 3 of 3, within 3 s | stood in 6 of 6 |
| a great storm's wind held steady, the sail left up | broke in 3 of 3, at once | stood in 6 of 6 |

The lee's edge breaks a mast as the open sea does (6 of 6), and 16 heights out it broke in the storm (3 of 3).

- **Past home's hill, 3 km across the wind** (`past.txt`), a fresh wind on the side: 38 minutes under sail in place of 27,
  14 of them with under half the wind, the raft down from 1.8 m/s to 0.45; 29 minutes if they take to the oars. In a strong wind 21 min 37 s in place of 16.
- **Choosing the side** (`sides.txt`), a fresh wind: round by the windward side 31 min 20 s (2 minutes quicker than
  today); by the lee side 45 min 34 s (7 minutes slower), or 40 min 14 s taking to the oars.
- **Caught with the evening coming:** see the way out below: three or four minutes at the oars, straight across the wind.
- **Real storms** (`storms.txt`; four seeds, a day of play each, every storm over a hill of 60 m and more):

| | the open sea | lying in the lee read for the storm's first wind | rowing after the lee as it turns |
|---|---|---|---|
| great, 60: a sail left up stands in | 0 | 6 | 20 |
| middling, 284 | 64 | 48 | 83 |
| light, 817 | 795 | 687 | 699 |

  A great storm's wind turns 43 degrees as it goes over, and the lee swings with it. Rowing after it a crew meets a third of
  the open wind over the whole storm. In a light storm, where the open sea does no harm, a hill's squeezed sides do a little.
  With her sail down the raft never loses her mast anywhere; the lee then saves her drift and her anchor.

## Nobody is stuck (`out.txt`, `starts.txt`)

- The wind is never under a quarter of what blows outside. Of 2,832 lees round ten seeds' hills, the slowest way out at the oars, to half
  the wind, is 3 min 44 s; the middle one 68 s; home's about 3 minutes. For this no lee is wider than 600 m: the first try,
  as wide as the island, took over six minutes behind the broadest.
- With the wind the game begins with, on ten seeds: home's dock, the village, the wreck's cay and the first crossing lie in no
  lee; the forest island's cove has 0.86 of the wind or more; the near isle all of it.
- **One city's quay in ten does:** seed 5's nearest hilly city, 23 km off, its quay on its own hill's lee side, 0.30 of the wind
  (a crew cannot be there while that wind lasts). Only each seed's nearest hilly city was laid and checked.
- Home's dock has half the wind when it blows from the west. **When the weather's own wind blows past the hill's side, the
  village stands in the squeezed wind, up to 1.3 of it.** If that is too much, `WindShadow.Squeeze` is the number.

## What it costs

- A wind asked for: 0.13 microseconds before; 0.08 to 0.16 more with it on. A boat's sail asks once a physics step, as before;
  the pennant, the smokes, the spray and the wind's lines ask as often as they did.
- The shadow is laid once a frame (0.1 microseconds) and the hills looked for every two seconds (15 to 20 microseconds, 200 the
  first time). The waves' share is worked out once a hull's batch.
- The sea's shader does the hills' sums once a pixel and up to four times a vertex, for at most six hills. What that costs a graphics card was not
  measured here. More than six hills can lie within reach: the sails feel up to 24, the water draws the six nearest.

## For a builder with Unity

1. `-wind-shadow`, sail past home's hill in a fresh wind: is the lee seen before the sail goes slack?
2. The frame time with it on and off (`tools/measure/bench.mjs`), over open sea and near home.
3. Smoke, pennant, palms, grass and the wind's sound all falling and rising together at the lee's edge.
4. The far water's edge where the waves drop, and a great storm behind the forest island.
5. Two players a kilometre apart, one in the lee: each has their own wind.
6. The switch owes a tidy-up: none is made for it yet, so its line in `tools/work/prototypes.txt` names #1550 until the curator makes one.
