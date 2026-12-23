# Somebody lives here: the homes and people of the ordinary islands

A crew passes 136 of 600 minutes on or beside islands that have people by the plan and nobody in play. This is
those people: a farmstead, a hamlet and a small village laid by rule on the island's own ground, for all nine peoples.
Everything is behind `-island-homes`, off. **It is in the game now** (2026-12-23: `unity/docs/islands-and-land.md`, "The ordinary islands' homes in
play"), compiled but not yet seen in Unity: these are the kit bench's pictures, whose sea, sky and woods are stand-ins. In the game a place is
laid on the grid that is drawn, so a house may stand a few metres from where these show it.

![nine peoples' smallest places at low sun, beside the home village and the city in the caps](pictures/nine-peoples-low-sun.jpg)

## Nine peoples away from their cities

A farmstead is not a small city. It is what one family took along when it left, and what it did when it had none of the
city's stuff. Each people has one idea, and the house, the well, the landing, the odd thing and the inside all say it.

| people | the idea | known from a boat by | on the brow of an inland farm's hill |
|---|---|---|---|
| bone | a whale is a house | two ribs crossing over a turf hump | the tally rib |
| chalk | white corners, black flint | a long thatch with a white end | the little mill |
| lashed ships | the ship is only turned over | an upturned keel, bow to the weather | the crow's nest |
| giant | they grew up on a back that turns over, so everything is tied down | low shells under girth ropes | the plumb stone |
| cone | the house is built round its fire | a flat box with a stair up its side, its kiln smoking beside it | the kiln |
| cliff of birds | there was no cliff here, so they built one | a stack of white ledges with birds on it | the stack they built |
| caps | one grandmother carried one spore | a cap on a stem | the cap |
| white grid | everything is measured with one cord | white boxes and one square tower each | the first corner of a store for a thousand |
| stilts | the tide will come back | a steep saddle roof with horns, on legs | the great canoe |

The grid's houses stand square to the sea and to each other (`HomesHand.Squared`), and the pegs and cords of the
houses not built yet stand round them. The stilt people have a boat tied to a leg of every house, on dry land.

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

The bone, chalk and lashed ships' people were made first (118 of the 286), then the other six (168). There is no stilt
farmstead on worlds 1 to 5, so that one is written but has never been seen.

## How one is laid

`HomesMaker` lays all three kinds for every people; a people's **hand** (`HomesHand`: `CountryBone`, `CountryChalk`,
`CountryHulks`, and over the shared yard of `CountryHand` the giant's, the cone's, the cliff's, the caps', the grid's and the stilts') says what its houses, beds, odd things and wares are. In order: the landing on the shore; the middle on dry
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
| `hulks-hamlet` | 1, Tanoth (Thorn scrub) | knots | 5 | 14 | mended blocks | flax | Tota lies 2 km south-east; you know it by dust on the wind | the lady of the shore |
| `hulks-village` | 1, Ras (Mangrove maze) | lane | 12 | 30 | caulking tar | timber | never sleep ashore on Ken, 2 km north: the salt-water crocodile is there | the lady of the shore |
| `giant-farmstead` | 1, Zesegor (Green downs) | green | 2 | 5 | lashing cord | coconut | Raran lies 2 km south-west; you know it by green hills on the horizon | the turning drum, and the plumb stone on the brow |
| `giant-farmstead-in-the-thorn` | 2, Magoth (Thorn scrub) | green | 2 | 5 | woven mats | resin | Tar lies 2 km north-east; you know it by every bird at sea flies here at dusk | the last knot |
| `giant-hamlet` | 2, Lomul (Risen reef) | knots | 4 | 12 | lashing cord | resin | the ship's timber is felled on Mali, 83 km north-east | the ear of the hill |
| `giant-village` | 1, Falon (Sleeping giant) | lane | 11 | 30 | lidded baskets | coconut | never sleep ashore on Ris, 2 km east: the giant itself, if woken is there | the ear of the hill |
| `cone-farmstead` | 1, Mali (Singing bamboo) | green | 2 | 4 | blown bottles | flax | never sleep ashore on Risehor, 7 km west: the tiger is there | the glass tree, and the kiln on the brow |
| `cone-farmstead-in-the-palms` | 2, Nehoth (Palm isle) | green | 2 | 5 | fired pots | timber | the ship's timber is felled on Mosen, 66 km north-east | the warm stone, and the kiln on the brow |
| `cone-hamlet` | 4, Samu (Ash garden) | lane | 6 | 18 | smoked tuna | flax | Tagol lies 6 km south; you know it by a plume over the horizon | the pot the fire came in |
| `cone-village` | 2, Hagon (Palm isle) | green | 11 | 30 | black glass blades | wool | the wool sails are woven on Zepath, 19 km north | the stone that looks home |
| `cliff-farmstead` | 1, Tak (Wind moor) | green | 2 | 5 | eggs in ash | resin | Ridur lies 5 km west; you know it by puffins carrying fish | the lift that goes nowhere, and the stack they built on the brow |
| `cliff-farmstead-in-the-pines` | 1, Fapali (Pine fells) | green | 1 | 3 | split herring | wool | never sleep ashore on Wowar, 1 km north-east: the wolf is there | the gannet that points home, and the stack they built on the brow |
| `cliff-hamlet` | 1, Wonol (Ash garden) | lane | 4 | 12 | down for pillows | wool | Kemes lies 1 km north-west; you know it by steam on the horizon | the gannet that points home, and the stack they built on the brow |
| `cliff-village` | 1, Sumur (Bird mountain) | lane | 12 | 30 | split herring | wool | Kagos lies 1 km north-west; you know it by every bird at sea flies here at dusk | the gannet that points home |
| `caps-farmstead` | 3, Nilil (Singing bamboo) | green | 2 | 5 | lantern caps | resin | flax for the ship's sails is grown on Tonel, 43 km south | the shelf stair |
| `caps-farmstead-on-the-moor` | 3, Suth (Wind moor) | green | 2 | 5 | purple cloth | salt | the ship's timber is felled on Pone, 83 km west | the puffball field, and the cap on the brow |
| `caps-hamlet` | 3, Sarunol (Bird mountain) | knots | 4 | 10 | spore flour | coconut | Fase lies 1 km south; you know it by every bird at sea flies here at dusk | the puffball field |
| `caps-village` | 3, Vik (Singing bamboo) | lane | 10 | 30 | purple cloth | coconut | never sleep ashore on Kas, 2 km north-east: the tiger is there | the snail that will not move |
| `grid-farmstead` | 3, Mol (Green downs) | green | 1 | 4 | salt stamped by the cell | timber | the ship's timber is felled on Pone, 17 km north-east | the measuring stone |
| `grid-farmstead-in-the-bamboo` | 3, Tos (Palm isle) | green | 1 | 3 | blue tiles | timber | never sleep ashore on Rilon, 31 km west: the jaguar is there | the measuring stone, and the first corner on the brow |
| `grid-hamlet` | 3, Kasek (Green downs) | lane | 5 | 17 | salt stamped by the cell | coconut | never sleep ashore on Pone, 30 km north-west: the wolf is there | the measuring stone |
| `grid-village` | 3, Viduse (Whalefall) | lane | 10 | 30 | knotted cord | timber | the resin for the ship's seams is boiled on Pone, 40 km south-west | the empty cell |
| `stilt-hamlet` | 5, Riruk (Risen reef) | lane | 6 | 15 | nets | resin | never sleep ashore on Fane, 12 km west: the salt-water crocodile is there | the bridge over the grass |
| `stilt-hamlet-in-the-mangroves` | 5, Tololol (Mangrove maze) | lane | 6 | 18 | crab pots | salt | the wool sails are woven on Lohok, 75 km north-west | the canoe for everybody |
| `stilt-village` | 5, Raril (Risen reef) | knots | 11 | 23 | crab pots | wool | never sleep ashore on Mose, 9 km south-east: the spore stalker is there | the canoe for everybody |
| `stilt-village-in-the-jungle` | 5, Rakidur (Cloud jungle) | knots | 10 | 27 | crab pots | resin | the resin for the ship's seams is boiled on Porili, 78 km north-west | the tide pole |

Plans from above are in `plans/` (red a home, grey a shed, green a bed, blue the well, pink the odd thing, red dot the
landing). What each knows is true of its world: the parts, dangers and bearings are read from it.

**Two of a kind.** The two bone farmsteads: Tas is 320 m up a path on open downs, behind the hill, its odd thing a great
notched rib; Sal is on the beach under a cliff, with a fenced rye field between the boat house and the home, and a
young whale's skull the children sit in. The two chalk hamlets: Sus is a lane of six cottages climbing from the boats,
in thorn scrub, built in the brown island's own stone; Rath is spread along the foot of green downs with its sheep
fold, black flint and white corners, its stone on the hill above.

## The walker and the light

The walker finds 0 wrong at all 35 places. Triangles at the worst sight (the bars: farmstead 20,000, hamlet 60,000,
small village 110,000):

| | farmstead | hamlet | small village |
|---|---|---|---|
| bone | 13,856 and 16,430 | 36,023 | 51,224 |
| chalk | 9,785 | 14,386 and 22,620 | 19,821 |
| lashed ships | 15,948 | 25,673 | 44,191 |
| giant | 16,917 and 16,881 | 50,506 | 95,956 |
| cone | 12,455 and 15,084 | 27,503 | 43,290 |
| cliff | 11,755 and 6,439 | 34,789 | 78,396 |
| caps | 5,903 and 18,149 | 53,415 | 73,388 |
| grid | 14,440 and 13,659 | 28,479 | 34,244 |
| stilt | none on these worlds | 55,082 and 53,113 | 85,545 and 82,998 |

`islands home-cost <place>` says what weighs: each kind of house, its heaviest skins, the heaviest things in the yard and the worst sight from every door.

**All of them laid**, worlds 1 to 5: 278 of 286 come out clean.

| people | clean | what is wrong with the rest |
|---|---|---|
| giant | 80 of 82 | two farmsteads (world 4, bamboo and pines) have no room for a home |
| lashed ships | 76 of 77 | a jungle village on world 1 has room for three homes |
| cone | 45 of 48 | a palms farmstead and a birdmount hamlet on world 2, a glass village on world 3: no room |
| chalk | 30 of 31 | a pines farmstead on world 2 cannot be walked to |
| cliff | 18 of 19 | a pines farmstead on world 1 has no path up from its shore |
| caps | 11 of 11 | |
| bone | 10 of 10 | |
| grid | 4 of 4 | |
| stilts | 4 of 4 | |

## The rounds of the last six

1. Giant. The huts' linings and furniture poked through walls until each took the city's own sizes.
2. Cone. Every building is now laid round a fire one can see from the door.
3. Cliff. Stairs nobody could climb, dark rooms, a gap beside the front; the city's own rooms were mended with them.
4. Caps. A path ran over a gorge: `Road()` refuses ground nobody can walk.
5. Grid. Its houses stood every which way, which one cord would never allow: they are square to the sea now.
6. Stilts. The stair was caught by its own rail; the village had room for six homes until its houses were cut shorter.
7. The hull house's inside: ribs, strakes, a keel overhead, rowing benches for shelves, bunks, a galley stove.
8. All nine at low sun, side by side. **The lashed ships' were the weakest**: two humps on bare earth, and from the sea only
   a pole. They have their mast standing in the yard now, her sail spread for a roof.

## What is weak

- The lashed ships' farmstead still can't be told from the sea but by the mast on its hill: its houses are behind it.
- The giant's houses are low and brown; on thorn or moor they are hard to see from a boat at low sun.
- An inland farm's thing on the brow shows, but in palms and pines it stands among the crowns and is small from the shore.
- The grid's hamlet and village are nearly a small city: white and close. The farmstead tells its story better.
- The stilt farmstead has never been laid: these five worlds have none.
- The chalk and bone insides are as they were.
- Yards are plain worn earth between things; the ground is another branch's (`feature/trodden-ground`).
- Homes are ten to thirteen in most villages where the plan says seven to ten; the economy still counts seven to twelve people there.
- Whose people an island's are is the nearest city's, not the sea lanes' (`CityRegions`).

## What changed under the first three

`HomesMaker` and `HomesHand` keep their faces; these are new:

- `HomesHand.Brow`: one more thing for a farmstead whose landing is not by its door, laid where a boat sees the skyline
  (`HomesLaid.browAt`), trees kept off it.
- `HomesHand.Dark`: every lamp out of doors but the landing's (`HomesHand.SeaLamp`) goes out, so a place shows **one light** from a kilometre.
- `HomesHand.Squared`: true for the grid, whose houses turn by right angles from the sea.
- `HomesMaker.Road` refuses a way up nobody can walk.
- A hull house's rooms are `CountryHulks.Below`, no longer `BoneHomes`; `BoneHouses.Make` takes who furnishes it.
- `KitRecipe.Shifted` moves a city's building inside a lot, its rooms, leaves and lights with it.
- `HomesReason` no longer has a place lack what it sells.
- Beside the home village the middles are bare: big yards of plain worn earth, and no great thing overhead like its flame tree.
- The pictures were taken before the mark on the brow, and show the door lamps that the game now lights only within 300 m.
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

For the user: do villages keep ten or more homes, so that the economy's count of
people goes up?

## Making the pictures again

`islands homes-laid views docs/design/studies/island-homes/views.json` finds the eyes; `node tools/kit-bench/scenes.mjs
docs/design/studies/island-homes/views.json <folder> --fine 1` takes them. `BENCH_CAST=<folder>` puts the people in the
clothes of branch `feature/149-nine-peoples`; without it they wear the plain ones.
