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

## The levels, by the rule and not by ear

RMS of both ears in dB, 30 s a spot (the basket 80 s). Not in it: the game's own echo of the room and the head's shade.

| Spot | Whole | Loudest second | Stillest | Peak | Held |
|---|---|---|---|---|---|
| basket | -33.3 | -17.7 | -53.2 | -5.8 | 18 MB |
| street | -26.6 | -21.0 | -28.4 | -8.3 | 18 MB |
| market | -25.8 | -22.2 | -28.3 | -10.5 | 21 MB |
| the Lip | -25.7 | -21.2 | -31.7 | -10.9 | 13 MB |
| goats' ledge | -29.0 | -22.9 | -33.6 | -6.6 | 18 MB |

The share of wind at each spot is the one measured on the page's quarter; in the game it is worked out there, by 25 rays when one has moved half a metre.

## Changed for every town

- A town's clips are cut on a worker and held only while they are heard. Before, a town unpacked all of them on the main thread when it was handed over. The town in the caps goes this way too: walk its market once.
- High over the sea, and in the rock, the sea's own sounds stop, and are let go (`TownHeard.Outside`).
- The page's clip list of this quarter had half of every call and drop silent; the mended one of brief 391 is used.

## What to watch

`TownSound.Hear`, `TownSound.Blows` and `BankReader.Update` in the frame costs, while walking from the street to the Lip.
