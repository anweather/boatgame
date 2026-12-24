# A mountain above the clouds: from the sea, the way up, the lift

Brief 312, 2026-12-24. The mountain the city on the peak stands on (`docs/design/cities/peak/`, briefs 309 and 310) and the way to it, in the game's own world. Nothing is raised in play.
The rules are plain C# with tests (`Scripts/IslandMaker/CloudPeak/`), the numbers printed by `core/Experiments/CloudPeak`, the pictures drawn by `tools/peak-bench`.

![From the sea](from-the-sea.jpg)
![The way up and the top](the-way-up.jpg)

## The answer

**Yes, our world can hold it, with eight mends, two of which decide whether it is worth doing.**

1. **Clouds must pass in front of land.** Today every cloud is drawn on the sky behind all land. A mountain in cloud would stand cut out in front of it.
2. **The fair clouds round it must be held down.** Their floor is at 1,500 m, but on a fair day half of them reach over 3,700 m: at the town's height (2,250 m) cloud stands over 30% of the sea.
   Only under a broken or closed deck does the cloud end under the town (nine tenths of it below 1,910 and 2,090 m). So "above the clouds" is not true today; with a **lid** it is.

## What the brief assumed that is otherwise here

| | the brief | the game |
|---|---|---|
| The horizon from 2,400 m | 175 km | **98 km.** 175 is the earth's; our world is a ball of 2,000 km radius |
| Seen from 150 km | the top floats | **Nothing.** From a deck its top comes over the curve at 105 km. At 100 km it is two pixels high |
| When a crew first believes it | | **60 km:** 1.7 degrees over the line, three fingers' breadth at arm's length, on a clear dawn |
| The cloud under the town | 700 m under | 100 to 350 m under. Nearer, and better to look at |
| A sea of cloud | most days | World 1's own weather there: broken 42% of the time, open sky with heaps 48%, a storm 10%, a **closed one never** (over 60 days) |
| Weather a day ahead | | A day is 20 minutes. A storm's tower can be watched for **6.5 hours of the day (5½ minutes)** before it reaches an island, in the middle case |

## 1. Can our world hold it?

2,600 m on land that reaches 2,670 m from its middle: 38 degrees at the foot, 50 to 60 above 400 m, 72 on the wall. 18 km² of land. It keeps inside the 6 km square with 180 m to spare.

| Part | What it does with such a height today | The smallest mend |
|---|---|---|
| The island maker | A big island's hills are held to 240 m, and it makes many hills, never one | None to it: a hand-shaped ground of its own, as the Evening Door has (`CloudPeakGround`) |
| Clouds and land | All clouds lie behind all land | The march asks the depth and stops there; laid over land as `Over` already is over the sea. **Only while the mountain is drawn:** a keyword, or it costs everybody. The blind first stride must be off, or the march jumps past the rock |
| Fair heaps | Tops to 3,100 to 4,900 m | The lid: a trade wind's, true of real islands. Whole within 22 km, gone at 55, so the great towers still stand all round, far off |
| The cloud over an island by day | Up to 7,300 m over its middle: 5,000 m over the town | None for this island; its belt in its place (1,500 to 2,100 m, thick on the weather side) and a banner from the top |
| The lee | Counted as 1,500 m high, 40 km long and at most 600 m wide, and it **ends at a step 12 km out**, where hills are no longer looked for (0.46 to 0.58 of the wind) | Look for this one hill from 42 km |
| The far view | Tall islands to 60 km, islands gathered within 40 | This one listed always, as the forest island is, and drawn to 110 km. Its shape at 160 points a side (36 m, 51,000 triangles) will do past 8 km |
| Near and far shape | The island itself is shown within 1,500 m of its middle at the sea's height: on its own shore, and in the town, one would stand on the **far** shape | Hand over by the distance to its ground, in pieces of 500 m |
| Collider | One of 2 m cells: 9 million heights, 34 MB, and 5.8 m a cell on the wall | A strip along the way and the landings; the town brings its own |

**Where it stands.** One a world, an empty square of the open sea out of sight of home (over 105 km), clear of cities, great sites, the ice and the Evening Door (`CloudPeakPlace`). All of worlds 1 to 12
have a place; **world 3 has only one square**. In world 1: 112 km from home toward the west-south-west (254°).

**This differs from D67's proposal,** which puts it 30 to 60 km from home on a way home with a singer. The mountain can be held and drawn there too. But then home sees it on the first
evening: at 40 km it stands 3.2 degrees high and the air leaves 0.41 to 0.46 of it (0.2 is noticed), at 60 km 1.7 degrees and 0.27 to 0.31. The user decides (below).

**Who tells of it.** From home's own top (about 300 m) its tip would just clear the curve at 112 km, and even in the clearest air hardly 0.15 of it is left. So: one old woman, who has seen it twice.
"There is a tooth in the sky, that way. Twice I saw it."

## 2. From the sea

| From | Over the line | High | What the air leaves, dry / fair / damp | What one sees |
|---|---|---|---|---|
| 150 km | 0 m | 0° | | nothing |
| 100 km | 256 m | 0.1° | 0.19 / 0.10 / 0.01 | two pixels, at a dry dawn; nobody would swear to it |
| 60 km | 1,792 m | 1.7° | 0.37 / 0.25 / 0.05 | a shape at dawn, a pale one at noon, a stain under a grey sky |
| 25 km | 2,481 m | 5.7° | 0.66 / 0.56 / 0.29 | the belt, and the top over it; under a grey sky a foot with no head |
| 8 km | 2,594 m | 18° | 0.88 / 0.83 / 0.67 | the wall, the banner from its lee |
| 2 km | 2,600 m | 52° | 0.97 / 0.96 / 0.91 | a foot that goes up into cloud and does not come out |

(The nearest sea picture is drawn from 3.4 km off the middle, 1.9 km off the bay.)

## 3. The harbour

In a bay on the north-north-west, at the wall's foot: shade nearly all day, a shelf 170 m deep, a plank quay, five falls down the wall, ferns, nine roofs. Two pairs of ropes go up from the back of the shelf.
The pictures have no rain; it belongs there most afternoons.

## 4. The way up

4,300 m on the map, three loops, each beginning and ending at a landing of the lift, so that one may change from feet to basket at 750 and 1,500 m. **23½ minutes** at the walking pace of today;
never more than 80 seconds without something to see (`CloudPeakWay.Sights` lists them). Two walk it as fast as one.

| Stage | Height | Minutes | Its light | Why one looks back |
|---|---|---|---|---|
| The wood | 5 to 1,100 m | 12.2 | green shade, the sun in coins | one's own ship, smaller at each turn |
| The mossy wood | to 1,500 | 3.9 | grey-green, no shadow; the drip is heard first | the sea goes out like a lamp |
| The grey hour | to 1,850 | 3.5 | one's own hands and the next post | nothing, and a bell below |
| The bare ridge | to 2,060 | 2.1 | white, brighter overhead than ahead | one's own shadow on the cloud, a ring round its head |
| Out | to 2,250 | 1.8 | gold, from the side and from below | the hole one came out of is already shut |

It is a stair nearly all the way (a grade of 0.53 to 0.56). What I would play: walk to the second landing (16 minutes), ride the last pitch out of the grey.

## 5. The lift

A basket and a barrel on one rope over a wheel, and a second rope below them so that the rope's own weight is always even. Three pitches of 780 m at 71 degrees. **One barrel works all three:** each pitch
empties it into the next one's cistern below.

| Riders | Water | Up, a pitch | Down, a pitch | Let go going up | Let go going down | The rope is |
|---|---|---|---|---|---|---|
| 1 | 208 l | 6.5 min | 5.5 min | 2.2 m/s, lands | 6.7 m/s, breaks the barrel | 7.7 times strong enough |
| 2 | 291 l | 6.2 min | 5.5 min | 2.3 m/s, lands | 8.5 m/s, breaks the barrel | 7.1 |
| 4 (the most) | 456 l | 5.9 min | 5.5 min | 2.4 m/s, lands | 11.2 m/s, breaks the barrel | 6.0 |

- **Up, the water is measured so that it cannot run away.** Nobody need brake, so all may sit, and time runs by. A fifth too little water and it does not move.
- **Down, you are the weight.** One hand holds one rider; two or more want both hands. Let go, and the wheel's wooden fan howls for over a minute before the foot: time enough to take hold again
  (from full speed it stops within 200 m). The worst is a broken barrel and a crew in a heap; nobody is thrown out.
- **Its water:** nets of 1,100 m² on the crown give about 1,650 l an hour in thick cloud and wind, in the evening when the cloud rises over them. The town drinks first. At six rides a day it rests after
  **2.9 dry days**. In world 1's own weather that is seldom: 2% of the time.
- Rope sag and the slack of a jerk are not reckoned.

## 6. From the top

282 of world 1's 317 islands stand over the curve from 2,400 m; 223 can be made out in the clearest air, 118 in fair. The far view must be let draw them (today: 40 to 60 km).

| | Off | Bearing | The clearest air leaves |
|---|---|---|---|
| Risehor, bamboo | 6 km | 183° S | 0.91 |
| Mali, a great site | 9 km | 138° SE | 0.86 |
| Niras, the cone city | 37 km | 100° E | 0.54 |
| Per, the giant's city | 42 km | 8° N | 0.50 |
| Kar, Lodestone red | 60 km | 323° NW | 0.37 |
| Fan, the cliff city | 76 km | 321° NW | 0.28 |
| Magoth, the hulks' city | 90 km | 270° W | 0.22 |
| The Evening Door | 95 km | 289° WNW | 0.21 |
| The dinosaurs' island | 100 km | 252° WSW | 0.19 |
| Rik, the bone city | 108 km | 63° ENE | 0.16 |
| Home | 112 km | 74° ENE | 0.15 |

**Tomorrow's weather, honestly.** Of 183 storms on the 14 nearest islands in 40 days, half could be watched for 6.5 hours of the day before they came, one in ten for under 2.8, one in ten for 19 or more; none
for a whole day. "As it is now" is right about an island's cloud 96% of the time an hour on, 84% at six hours, 73% a day on. So the watchers can truly say **"this evening"**, not "tomorrow". Tomorrow's kite
(D67) knows more than an eye can: it is the game's own weather asked ahead, and should be told as the kite's gift, not the watchers' skill.

## What is weak

- The pictures' ground, plants, houses and people are plain stand-ins; the wood is the weakest: on this line its trees stand too thin beside the way, and there is no moss to see in the mossy wood. The wall wants the worn rock's sums (brief 309 has them).
- From close under it on a fair day the belt towers over the top (the picture from 2 km), and its underside is flat. The ring of light round one's shadow, rain, and islands in the view from the top are not drawn.
- `CloudPeakGround`'s wall at the town (a shoulder at 2,250 m) and brief 309's ledges are two shapes: they must be joined. 309's page says the cloud's top is 1,550 m by day; measured it is 1,740 to 2,090.
- No short film: brief 311's clouds are not READY.
- The cost of clouds in front of land in a real frame is not known. Only a built game says it.

## What the user decides

1. **Far or near?** *Far, over 105 km: a thing one has heard of and does not believe. But if it is to be played in a 25-hour voyage, D67's 30 to 60 km is the practical one, and then it is a sight from home from the
   first evening, and the tale changes: everybody sees it, nobody has been.*
2. **The lid on the fair clouds of its waters?** *Yes. Without it the city is among the clouds and not above them.*
3. **Should its nights and mornings have a closed sea of cloud more often than the weather gives?** *Yes, from midnight to mid-morning, by the clock and not by chance.*
4. **May the Evening Door be seen from the top?** *Yes, on the clearest dawn, and nobody says what it is.*
5. **May the lift break a barrel when one lets go?** *Yes: it is mended by the town, and the crew carries the next one's staves up.*

## For the builder with Unity

(The first two are in the game since brief 346: `../clouds-before-land/README.md`; the bench draws them from there and its patched copy is gone.) First the clouds in front of land, behind a keyword, on the home island's own peak where it can be seen today; `tools/peak-bench/patched.mjs` is the list of changes, about a dozen small ones. Then the lid. Then the
ground in pieces. Judge the cost on a build after the first.
