# What one hears in the three cities, in the running game

Brief 414. The user walked the web pages of three cities on 24 December and wants them in the game; there they were silent. **No Unity has played any of this and nobody has heard it.** It compiles as Unity
compiles it, and is held by numbers made from the game's own rules (`node tools/sound/in-play/hear.mjs`).

Nothing here has a switch of its own: a city is heard when it stands and `-town-sound` is on, which it is for everybody (`-ears` too). Without the city nothing is read, made or asked.

## The city above the clouds

Start: `-city-above-the-clouds -new-game -aboard` (or `-town peak-hanging -town-start`). Stand with shut eyes, headphones on.

| Where (the town's own metres) | Hour | One must hear | What is wrong if not |
|---|---|---|---|
| The basket, from the start to the boards | 9 | in the grey: the rope and drops on you, nothing far. Then the cloud is under you and it is nearly still. A call from above, water falling past, and in the last 17 s the drum's wood groaning, louder and louder, until the brake knocks as the basket stands | the brake late or early: `when` in `tools/sound/in-play/peak-hanging.json` |
| The plank street, 143.5, 4, 92.3 | 17 | the gutter at the wall's side, somebody's hollow steps, voices, ropes creaking over you; the wind only over the roofs | hissing wind here: the rays hit nothing (`TownInEarshot.Reach`) |
| The market, 95, 12, 86 | 11 | the crowd's murmur, single voices, cloth, the loom's shuttle to one side | |
| The Lip, 23.2, 20, 111.2 | 18 | the wind full in the ears, the low breath of the drop, a big kite's line. Ten steps back by the wall it must fall to about a fifth | the same wind in both places |
| The goats' ledge, 104, 24, 93.4 | 7 | drops off the nets, the runnel, hooves on the roofs, choughs a long way out; almost no wind | |

Then walk from rock to planks and back: the planks answer hollow, the rock dry. Go into a house: the street goes dull, and comes back at the door.

What was added to the page's list: the drum and brake tied to the ride, the nets' drops on the ledge, a hammer that mends boards, and choughs. **The choughs are made from numbers,** for no recording of one is
in this repository; they may sound like it.

What was left out: the harbour's water, wood, birds and rain (nobody can stand there in the game), and **the harbour's bell**, which rings; the user has not said yet whether it may.

**A cloud through the town:** when one lies round you, nothing over 38 m off is heard and what is near stays as it was. In the game's sky the belt lies at 1,500 to 1,840 m and the town at 2,225, so it is
heard in the basket, and in the town only when a great storm goes through it. The page can send a cloud through the street; the game's sky does not draw one there yet. Once it does, `Sky.GreyAt` is the one place to say so.

## The city in the cave, and the two ways to it

Start: `-city-in-the-cave -new-game` (on foot in the sea cave); the Debug page has "Go to the city in the cave" and "Go to the black river on the raft".

| Where (the hall's own metres) | Hour | One must hear | What is wrong if not |
|---|---|---|---|
| The breathing crack, on foot, before the ledge | 11 | nearly nothing: one's own breath in and out, a draught that hums low, a drop. Under it, from in front, the town, long before one sees it, a little more with every bend | the town at one's side, through the rock, or from the first step: `WaysHeard` |
| The ledge, -105, 30, -57 | 11 | the breath is gone; the whole town far below, a drop that rings nothing, the smith to the right, each blow back from the far wall after about half a second | no answer: the rock's colliders (`EarsHeard.Face`) |
| The market, 16, 3, 28 | 12 | when the Light comes the crowd and the children go where it lies, and with it as it moves; the smith and the mallet rest. When it has gone they begin again | the crowd stays where it was |
| The quay, -64, 1.6, 34 | 0:30 | the lake at its stones, now and then a drop far out; of the town a breath | voices by night |
| The raft, from the fork down the quiet arm | any | a low roar to the left, over the fall, that one leaves; then the race in front, from a good forty metres off, well before the raft is taken | one is in it before one hears it |

**How a sound comes to one:** never through the rock. The passages are points, and which see each other is asked of the rock once, on a worker, as the game starts; until that is done (about half a second here) the
city is silent. Then each sound comes by its shortest open way, from the last corner before one, duller by its bends. One telling takes 3 ms on a worker, when one has gone 0.7 m; the game's own thread reads a table.

**The great roof** answers through the game's own echo off rock (`EchoBack`), which now takes the smith, the mallet and the children too. It looks level, to the walls; a blow straight up is not asked.
Worn from the same rock without Unity: the smith's blow comes back to the market after 0.40 to 0.50 s, the mallet's after 0.28 and 0.46.

From the dark by ear's recordings (public domain or CC0): breath, lapping, the stream, the sea, the town's murmur. From numbers: a drop into deep water, the smith's blow (as on the page), the draught, the river's mouth, race and fall.
**Not there:** the page's cloth on rock and torch, for the game has those of its own; a sound that is quick where one squeezes through.

## The city under the sea

Start: `-city-under-the-sea -new-game` (in the diving bell). **Before this nothing of it was played but the third note:** the recipes and the rules of its hearing were there (`DeepRecipes`, `DeepHearing`), and nobody asked them.

| Where (the town's own metres) | Hour | One must hear | What is wrong if not |
|---|---|---|---|
| The bell on its rope, going down | any | drops, one's own breath; the chain and planks overhead, faintly, through the water | |
| Out of the bell, and up into the next, 13.2, -40, 0.6 | any | going in: the water shuts over one. Coming up: it runs off one's head, **one ear clears at once and the other after two seconds**, one breathes out, then in | both ears at once: `UnderEar`'s second channel |
| Over the edge, 20, -9, 4 | 18 | the reef's crackle along the edge, snaps, the swell going over; half as strong at noon | |
| The pens, 56, -11, -36 | 11 | fish that bite coral, in bouts | |
| The deep street by the net mender, -20, -22, 8 | 11 | one's own heart, slower the deeper; within a minute somebody hums and is answered. Turn round: left and right are drawn in to a third, one hardly knows from where | clear sides, or a hum as bright as in air |

Also: rain from below, the current as it takes one, one's heart hurrying as the breath ends, one's bubbles higher the deeper.

- **All sounds go duller by their metres** and hardly enter a bell (29 dB less), as `DeepHearing` says. In that city the game's plain dulling under water (12 dB, 450 Hz) is only a third as strong: its sounds are made as an ear has
  them there, and would be dulled twice. **So a friend's voice is clearer under water there than elsewhere in the sea;** `DeepEars.InTheWater` is the number.
- From 18:18 to 19:12 the houses do not hum by themselves: the whole town's one hum is then the third note's (`-the-third-note`, which the city's switch brings). Without that switch nobody hums in that hour.
- **Not there from the page:** the first hum by somebody unseen at 19 m, the grotto's own answer, the heart growing softer after a minute, a whale.

## The levels, by the rule and not by ear

RMS of both ears in dB, 30 s a spot (the basket 80 s). Not in it: the game's own echo of the room and the head's shade.

| Spot | Whole | Loudest second | Stillest | Peak | Held |
|---|---|---|---|---|---|
| basket | -33.3 | -17.7 | -53.2 | -5.8 | 18 MB |
| street | -26.6 | -21.0 | -28.4 | -8.3 | 18 MB |
| market | -25.8 | -22.2 | -28.3 | -10.5 | 21 MB |
| the Lip | -25.7 | -21.2 | -31.7 | -10.9 | 13 MB |
| goats' ledge | -29.0 | -22.9 | -33.6 | -6.6 | 18 MB |
| the crack | -38.2 | -34.5 | -42.7 | -22.6 | 8 MB |
| the cave's ledge | -36.1 | -35.1 | -37.3 | -20.1 | 6 MB |
| the market in the Light | -22.3 | -20.6 | -24.2 | -5.1 | 7 MB |
| the quay at night | -36.8 | -34.4 | -38.8 | -20.6 | 7 MB |
| the river, fork to race | -28.7 | -22.8 | -35.7 | -11.9 | 6 MB |
| over the edge at dusk | -26.0 | -19.9 | -32.5 | -5.4 | 10 MB |
| the pens | -22.2 | -19.3 | -26.3 | -4.2 | 8 MB |
| the deep street | -23.7 | -17.2 | -41.8 | -5.4 | 10 MB |
| in the current | -22.2 | -19.6 | -24.5 | -10.5 | 10 MB |
| up into a bell | -33.5 | -22.7 | -45.8 | -11.0 | 3 MB |

The share of wind at each spot is the one measured on the page's quarter; in the game it is worked out there, by 25 rays when one has moved half a metre.

## Changed for every town

- A town's clips are cut on a worker and held only while they are heard. Before, a town unpacked all of them on the main thread when it was handed over. The town in the caps goes this way too: walk its market once.
- High over the sea, and in the rock, the sea's own sounds stop, and are let go (`TownHeard.Outside`).
- The page's clip list of this quarter had half of every call and drop silent; the mended one of brief 391 is used.

## What to watch

`TownSound.Hear`, `TownSound.Blows`, `HollowInWorld.Update` and `BankReader.Update` in the frame costs, while walking from the street to the Lip.
