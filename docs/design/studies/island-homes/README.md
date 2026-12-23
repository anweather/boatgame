# Somebody lives here: the homes and people of the ordinary islands

A crew passes 136 of 600 minutes on or beside islands that have people by the plan and nobody in play. This is
those people: a farmstead, a hamlet and a small village laid by rule on the island's own ground, for three peoples.
Everything is behind `-island-homes`, off. **It is in the game now** (2026-12-23: `unity/docs/islands-and-land.md`, "The ordinary islands' homes in
play"), compiled but not yet seen in Unity: these are the kit bench's pictures, whose sea, sky and woods are stand-ins. In the game a place is
laid on the grid that is drawn, so a house may stand a few metres from where these show it.

![beside the home village and the city in the caps](pictures/beside-the-home-village-and-the-caps.jpg)

Left the home village, middle the caps, right these.

## What is there by the plan

Worlds 1 to 5, islands with no great city (`islands island-homes 1 5 <csv>`): 286 settlements.

| world | farmsteads | hamlets | small villages |
|---|---|---|---|
| 1 | 37 | 6 | 16 |
| 2 | 39 | 11 | 22 |
| 3 | 9 | 14 | 22 |
| 4 | 10 | 12 | 24 |
| 5 | 40 | 9 | 15 |
| **all** | **135** | **52** | **99** |

| | farmstead | hamlet | small village |
|---|---|---|---|
| rooms the plan gives it | 3 to 6 | 5 or 6 | 7 to 10 |
| from the shore | 34 to 528 m, half within 155 m | 1 to 73 m | 0 to 84 m |
| height of its ground | 1 to 89 m | 0.25 to 1 m | 0.25 to 1.4 m |
| ground | thorn 35, palms 31, downs 22, bamboo 22, pines 17, moor 8 | thorn 7, mangrove 7, birdmount 5, rust 5, eleven others 28 | salt 14, mangrove 10, glass 10, ashgarden 7, giant 7, fifteen others 51 |

| people of the nearest city | farmsteads | hamlets | small villages | all |
|---|---|---|---|---|
| giant | 30 | 16 | 36 | 82 |
| lashed ships | 51 | 10 | 16 | 77 |
| cone | 20 | 10 | 18 | 48 |
| chalk | 18 | 4 | 9 | 31 |
| cliff | 4 | 4 | 11 | 19 |
| caps | 2 | 4 | 5 | 11 |
| bone | 8 | 1 | 1 | 10 |
| grid | 2 | 1 | 1 | 4 |
| stilt | 0 | 2 | 2 | 4 |

![world 1](map-of-world-1.png)

The bone people were made first: on world 1, the game's own, the five nearest settled islands are theirs, 24 to 27 km
from home. The chalk people are the nearest on worlds 2, 4 and 5. The people of the lashed ships hold the most
islands on world 1. The three together are 118 of the 286.

## How one is laid

`HomesMaker` lays all three kinds for every people; a people's **hand** (`HomesHand`: `CountryBone`, `CountryChalk`,
`CountryHulks`) says what its houses, beds, odd things and wares are. In order: the landing on the shore; the middle on dry
gentle ground out of the weather; a way up from the shore if it stands inland; the houses, round a green, along a
lane or in knots of two and three; the boat house at the landing; the well; the garden beds; the one odd thing, where
the sea can see it; then the ways worn between them. No home stands more than 7 m above or below a farmstead's well (13 m
in a village). If a door can't be reached, that house is struck out and it is laid again.

| place | world, island | shape | homes | people | sells | lacks | knows | the odd thing |
|---|---|---|---|---|---|---|---|---|
| `bone-farmstead` | 1, Tas (Green downs) | green | 1 | 4 | baleen combs | salt | the resin for the ship's seams is boiled on Sal, 7 km south-east | the tally rib |
| `bone-farmstead-in-the-pines` | 1, Sal (Pine fells) | green | 1 | 3 | goose-fat candles | flax | flax for the ship's sails is grown on Kano, 4 km east | the little skull |
| `bone-hamlet` | 3, Woloris (Whalefall) | knots | 5 | 11 | skin buckets | timber | Lokil lies 7 km west; you know it by a smell of pine offshore | the tally rib |
| `bone-village` | 3, Nimer (Smoking cone) | knots | 12 | 30 | skin buckets | wool | the wool sails are woven on Manemu, 18 km north | the boat that is a roof |
| `chalk-farmstead` | 2, Zerimek (Green downs) | green | 2 | 5 | cheese | salt | the wool sails are woven on Zepath, 8 km south-east | the little mill |
| `chalk-hamlet` | 4, Sus (Thorn scrub) | lane | 6 | 22 | cheese | flax | flax for the ship's sails is grown on Ran, 6 km west | the promise stone |
| `chalk-hamlet-on-the-downs` | 3, Kasek (Green downs) | lane | 5 | 17 | cheese | resin | never sleep ashore on Pone, 30 km north-west: the wolf is there | the bee wall |
| `chalk-village` | 5, Sugos (Cloud jungle) | lane | 11 | 30 | tallow candles | flax | the wool sails are woven on Hagoth, 17 km north | the promise stone |
| `hulks-farmstead` | 1, Mame (Palm isle) | green | 2 | 5 | patched sailcloth | wool | the wool sails are woven on Suhol, 5 km north-west | the crow's nest |
| `hulks-hamlet` | 1, Tanoth (Thorn scrub) | knots | 5 | 14 | mended blocks | flax | Niri lies 5 km north; you know it by pink light under the clouds | the lady of the shore |
| `hulks-village` | 1, Ras (Mangrove maze) | lane | 12 | 30 | caulking tar | timber | never sleep ashore on Worun, 8 km south-east: the sand viper is there | the lady of the shore |

The mix of island sizes (D63) gave three of the chalk places other islands (2026-12-23): `chalk-farmstead`, `chalk-hamlet-on-the-downs`
and `chalk-village` are now others of their kind; their pictures and plans here are still of the first ones.

Plans from above are in `plans/` (red a home, grey a shed, green a bed, blue the well, pink the odd thing, red dot the
landing). What each knows is true of its world: the parts, dangers and bearings are read from it.

**Two of a kind.** The two bone farmsteads: Tas is 320 m up a path on open downs, behind the hill, its odd thing a great
notched rib; Sal is on the beach under a cliff, with a fenced rye field between the boat house and the home, and a
young whale's skull the children sit in. The two chalk hamlets: Sus is a lane of six cottages climbing from the boats,
in thorn scrub, built in the brown island's own stone; Rath is spread along the foot of green downs with its sheep
fold, black flint and white corners, its stone on the hill above.

## The walker and the light

The walker finds 0 wrong at all eleven. Triangles at the worst sight (the brief's bars: farmstead 20,000, hamlet 60,000; a
village had none, and I set 110,000):

| | farmstead | hamlet | small village |
|---|---|---|---|
| bone | 16,981 and 18,210 | 35,930 | 49,460 |
| chalk | 11,188 | 22,620 and 17,434 | 21,331 |
| lashed ships | 11,742 | 17,973 | 36,466 |

Laid on every settled island of these three peoples on worlds 1 to 5, all but two come out clean: a jungle village on world 1 has
room for three homes, and a pines farmstead on world 2 has no room at all.

## The rounds

1. Bone, all kinds. Huts had a blocked window (the city's own huts have the same fault, left as it was); worn paths
   on sand glared white, a fault in `WorkedGround` (two earths summed past one), mended for every place.
2. Bone again. Candles for sale lit up at dusk like lamps; skin boats had open ends.
3. Chalk. Trades whose loft could not be reached were taken out.
4. The lashed ships. The hull's keel floated; the straw was too yellow.
5. All eleven, side by side. One farmstead had its well on a hilltop and its home 26 m below; the greeter stood behind the boat;
   some views faced a wall.
6. All eleven, inside, by low sun, at dusk and from a kilometre. A lamp keeper's table of lit lamps burned the walls white;
   it holds oil casks now. The pictures here are this round's.

## What is weak

- Three of nine peoples. The giant's (82 settlements) and the cone's (48) are the next two, then the cliff's.
- Beside the home village the middles are bare: big yards of plain worn earth, and no great thing overhead like its flame tree.
- The pictures were taken before the mark on the brow, and show the door lamps that the game now lights only within 300 m.
- Inside, a hull house is a bone house with other wares: the same painted walls. It wants its own inside.
- The lashed ships' hamlet stands 100 m from its boats, and its farmstead across a hill from them.
- Homes are ten to thirteen in most villages where the plan says seven to ten; a few on tight ground get fewer, one only five. The
  economy still counts seven to twelve people there.
- Whose people an island's are is the nearest city's, not the sea lanes' (`CityRegions`).
- Low shores at 0.25 m show the bench's sea through them as pale patches.

## What a builder with Unity does next

`tools/views/near/island-homes-views.txt` has the views, and its head the start line. Five places to stand, and the picture to hold each beside:

1. **3 km off Tas by day** (`tas-3km-noon`): one thin smoke over the hill and, on its brow, two tall ribs with a red hide between them. No picture.
2. **Off Ras by night at 3 km and at 200 m** (`ras-3km-night`, `ras-200m-night`): one light, then the doors' too. `bone-village-7-a-kilometre-off-dusk.jpg` (which has the doors lit too soon).
3. **On the water off Ras's landing at noon** (`ras-landing-noon`): children running down, a hand up. `hulks-village-3-landing-noon.jpg`.
4. **In the middle of Ras at dusk** (`ras-middle-dusk`): the fire, people on the benches, smoke, no gap under a wall. `hulks-village-4-middle-low.jpg`.
5. **Before the door at Tas** (`tas-door-low`), then walk in: `bone-farmstead-4-middle-low.jpg`, `bone-farmstead-8-inside-door.jpg`.

Then a chalk cottage on another world (world 4, Sus): up its stair and under its loft. Time a frame at Ras.

For the user: is one lamp a night the rule even for a village? And do villages keep ten or more homes, so that the economy's count of
people goes up?

## Making the pictures again

`islands homes-laid views docs/design/studies/island-homes/views.json` finds the eyes; `node tools/kit-bench/scenes.mjs
docs/design/studies/island-homes/views.json <folder> --fine 1` takes them. `BENCH_CAST=<folder>` puts the people in the
clothes of branch `feature/149-nine-peoples`; without it they wear the plain ones.
