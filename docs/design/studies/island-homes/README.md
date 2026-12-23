# Somebody lives here: the homes and people of the ordinary islands

A crew passes 136 of 600 minutes on or beside islands that have people by the plan and nobody in play. This is
those people: a farmstead, a hamlet and a small village laid by rule on the island's own ground, for all nine peoples.
Everything is behind `-island-homes`, off. **It is not yet drawn in the game**: these are the kit bench's pictures,
whose sea, sky and woods are stand-ins.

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
| cone | the house is built round its fire | a round cone with a smoke at the top | the kiln |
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
| `bone-farmstead-in-the-pines` | 1, Sal (Pine fells) | green | 1 | 3 | goose-fat candles | flax | flax for the ship's sails is grown on Ponol, 4 km east | the little skull |
| `bone-hamlet` | 3, Woloris (Whalefall) | knots | 5 | 11 | skin buckets | timber | Lokil lies 7 km west; you know it by a smell of pine offshore | the tally rib |
| `bone-village` | 3, Nimer (Smoking cone) | knots | 11 | 27 | skin buckets | wool | the wool sails are woven on Manemu, 18 km north | the boat that is a roof |
| `chalk-farmstead` | 2, Sas (Green downs) | green | 2 | 5 | flint knives | timber | Tadu lies 7 km north; you know it by a roar of birds | the promise stone |
| `chalk-hamlet` | 4, Sus (Thorn scrub) | lane | 6 | 22 | cheese | flax | flax for the ship's sails is grown on Ran, 6 km west | the promise stone |
| `chalk-hamlet-on-the-downs` | 4, Rath (Green downs) | knots | 5 | 17 | flint knives | coconut | never sleep ashore on Pepal, 12 km north: the wolf is there | the promise stone |
| `chalk-village` | 5, Nihon (Green downs) | lane | 11 | 28 | spun wool | timber | Maser lies 12 km north-west; you know it by every bird at sea flies here at dusk | the fog bell |
| `hulks-farmstead` | 1, Mame (Palm isle) | green | 2 | 5 | patched sailcloth | wool | the wool sails are woven on Suhol, 5 km north-west | the crow's nest |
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
| `grid-farmstead-in-the-palms` | 3, Tos (Palm isle) | green | 1 | 3 | blue tiles | timber | never sleep ashore on Rilon, 31 km west: the jaguar is there | the measuring stone, and the first corner on the brow |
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

WALK

## What a builder with Unity does next

1. Open the project so the new scripts and their `.meta` files import, and see that it compiles: no Unity has seen this.
2. Draw them: where a made island's site of these kinds is raised, with `-island-homes`, ask `IslandHomes.On(island)`
   and `HomesMaker.Lay`, and build the `SettlementPlan` the way a made town's is built; its pads and ways go into the
   island's ground before the grass, and `ground.kept` keeps trees and stones off it.
3. Set out `HomesFolk.At(laid, hour, sail)` as people, `sail` when a crew's boat is within some 300 m of the landing.
4. Hang `HomesReason` on the stall and the talk: what it sells, lacks and knows.
5. Look at it from the boat at noon, low sun and dusk beside these pictures, and time a frame at the worst sights.

For the user: is one lamp a night the rule even for a village? And do villages keep ten or more homes, so that the economy's count of
people goes up?

## Making the pictures again

`islands homes-laid views docs/design/studies/island-homes/views.json` finds the eyes; `node tools/kit-bench/scenes.mjs
docs/design/studies/island-homes/views.json <folder> --fine 1` takes them. `BENCH_CAST=<folder>` puts the people in the
clothes of branch `feature/149-nine-peoples`; without it they wear the plain ones.
