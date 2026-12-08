# The chalk city: its furniture

Describes: the furniture recipes in `City/ChalkKit.cs` (`ChalkKit.City`'s second list: each piece's kind, size, looks,
`tells`, and for its own pieces `stands` and `use`; where one sits or lies is its `KitRest`), the `furniture` tool's
audit of likeness (C33, `KitLikeness`), the `buildings chalk` tool's table, and `plan.furniture` and the signs in
`CityLayouts.cs` as the `city 1 3` tool prints them for Rik. Why each piece has its shape is proposed; where the code
says what hands do at a piece (its `use`), that is the code's.

## How they sit, sleep, eat, store, light, cook and trade

The chalk people farm sheep and apples on cold, wet downs, and they live indoors round one hearth through long damp
winters (C33's way of living for this city). So everything gathers at the hearth: a high-backed settle keeps the
draught off the sitters' backs, and they sleep shut in a box bed, an oak cupboard in the wall with its doors drawn to.
Oak is the city's good timber and the shipwrights' trade, so furniture is joined oak, heavy and square, made to outlast
its owner. Ash is light and springy, so it is the legs and poles of anything that moves: trestles, stall poles, loom
rails, hurdles. Damp rises from the ground, so what is kept is raised off it: the chest is a hutch on four tall oak
stiles at knee height, clear of the damp and the mice. Chalk is soft and carves with a knife, so the lamp is a
waist-high chalk pillar with four cups of tallow cut in its top. The hearth is a sarsen stone and a flint fireback with
an ash spit on sarsen firedogs. They trade standing at trestle stalls under wool awnings, the city's own good for a
roof, and they press their wool and their apples: the wool press, the cider screw and the hurdle fold are theirs alone.

## Each piece

Every piece in the kit, in its order. Sizes are across x deep x high: for the common kinds as the `furniture` audit
measures the piece's solids, for the city's own pieces the plot the kit gives it and the height of its tallest part.

| Piece | Size (m) | Made of | Shape | Where | Sit or lie |
|---|---|---|---|---|---|
| oak settle | 1.6 x 0.5 x 1.4 | oak | a high-backed seat for two, its sides and back against the draught | by the hearth (the wool hall, the cider house) | sit 2 |
| box bed | 2.1 x 1.3 x 1.9 | oak, straw, wool | a bed shut in an oak cupboard against the winter, straw under wool, its doors drawn to | upstairs, the inn | lie 1 |
| trestle table | 2.0 x 0.8 x 0.8 | oak, ash | an oak board on two splayed ash trestles, taken down after the meal | the market house, the cider house | |
| oak chest | 1.0 x 0.5 x 0.9 | oak, sarsen | an oak hutch: a chest on four tall stiles at knee height | the wool hall, the loom hall | |
| chalk cresset | 0.4 x 0.4 x 1.0 | chalk, sarsen | a waist-high chalk pillar on a sarsen foot, four tallow cups cut in its top: the lamp | the wool hall | |
| flint hearth | 1.8 x 1.0 x 1.8 | sarsen, flint, oak, ash | a sarsen hearthstone, a flint fireback, an oak bressummer over it, an ash spit on two sarsen firedogs | every house | |
| wool stall | 2.4 x 1.3 x 2.2 | oak, ash, wool | a trestle counter under a wool awning on four ash poles | the market house, the wool hall | |
| well-head | 1.8 x 1.8 x 1.6 | sarsen, oak, rope | a sarsen ring with an oak windlass and its rope | the market | |
| mounting block | 1.4 x 0.6 x 0.8 | sarsen | two sarsen steps by a door, a seat for the street | the street | sit 1 |
| sign | 1.1 x 0.2 x 1.2 | oak, chalk, wool | a fleece hung from an oak bracket on the wall over a chalk name board | shop fronts | |
| oak loom | 1.8 x 1.6 x 1.9 | oak, ash, cloth | an upright loom on ash rails, its warp and cloth, the weaver's bench before it | the loom hall | sit 1 |
| cider press | 1.4 x 1.2 x 2.0 | sarsen, oak, ash, straw | the cider screw: an oak frame, a great oak screw through its head turned by an ash bar, a cheese of apples on a sarsen bed, a tub | the cider house, the orchards' yards | |
| cheese shelves | 1.6 x 0.5 x 1.8 | chalk, oak | four oak shelves of wheels between chalk-block ends | the cider house | |
| wool press | 2.6 x 0.9 x 1.5 | oak, wool, sarsen | a slatted oak box a fleece is trodden into, a long oak lever on a post over it, a sarsen on the lever's end | the wool hall's back aisle, the tithe barn, the shipyard slip | |
| hurdle fold | 2.2 x 2.2 x 1.2 | ash, oak | a square fold of four woven ash hurdles on oak posts, one hurdle the gate | the market square on market days, by the wool hall, the town's edge on the downs | |
| cresset post | 0.8 x 0.6 x 2.1 | chalk, sarsen, oak, straw | a chalk cresset on its sarsen foot under a little straw hood on two oak posts | the major roads (the lamp posts), the inn's door | |
| sarsen bench | 1.6 x 0.45 x 0.45 | sarsen, oak | an oak board on two sarsen blocks | the streets and squares (the benches) | sit 2 |
| oak form | 1.6 x 0.4 x 0.47 | oak, ash | a plain oak bench on splayed ash legs | the inn's tables outside | sit 2 |
| fire ring | 1.0 x 1.0 x 0.2 | sarsen, flint, ash | a ring of flint nodules round a sarsen hearthstone, ash logs crossed in it | the inn's door (the inn's fire) | |
| sarsen trough | 1.6 x 0.6 x 0.6 | sarsen | a sarsen hollowed into a trough, the water dark in it | the market | |
| oak bollard | 0.4 x 0.4 x 0.8 | oak, tar, rope | an oak post with a tarred head and a rope's turn worn into it | the quay | |
| standing sarsen | 1.4 x 0.9 x 3.5 | sarsen, chalk | a great grey sarsen stood on end, packed at its foot with chalk | each square's stone | |
| flint yard wall | 2.0 x 0.5 x 1.6 (a piece; a farmstead's to its length) | sarsen, flint, chalk | knapped flint on a sarsen course, chalk piers every 2 m, a chalk coping | between quarters (C126: the quay's and the works'), a farmstead's yard | |
| quickset hedge | 2.0 x 0.9 x 1.5 | hawthorn (the downs' meadow green), ash | a laid hawthorn hedge on ash stakes | between quarters (C126: the poor quarter's and the hill's) | |
| chalk step | 2.0 x 0.6 x 0.4 | sarsen, chalk, flint | squared chalk blocks on a sarsen course with a flint edge, facing down | the market's edge, and where the ground steps across a quarter's divide (C126) | |
| wheat tuft | 0.6 x 0.6 x 0.9 | straw | a stand of wheat | the farmsteads' crops | |
| cabbages | 0.9 x 0.9 x 0.4 | greens (the downs' green crop) | cabbage leaves round a head | the farmsteads' gardens | |
| hurdle fence | 4.0 x 0.4 x 1.1 | ash, oak | woven ash hurdles between oak stakes | a village's green and yards | |
| dung heap | 2.6 x 1.8 x 0.7 | straw, chalk, ash | old straw and dung, chalk lumps, a fork stuck in it | a village's midden | |
| oak seesaw | 3.0 x 0.6 x 0.8 | sarsen, oak, ash | an oak plank over a sarsen, ash handles at its ends | a village's green | sit 1 |

The settle seats two at 0.47 m facing out from its back; the box bed's one lies at 0.5 m; the mounting block's seat is
0.45 m, the loom's bench 0.47 m, facing the loom.

None of these is a reskin: no piece of a common kind is within 0.65 of another city's piece of its kind (the
`furniture` audit, with the looks taken away). The chalk city's closest is the wool stall, 0.63 to the bone city's kelp
stall; the wool stall is the counter under an awning the other cities' stalls were made to differ from. The rest are
0.61 or under (the box bed 0.61 to the cliff city's feather bed, the flint hearth 0.61 to the cone's lava oven).

## The signature pieces

The kit's own pieces for the chalk city (C33): of a kind no other city has, each saying where it stands and what a
visitor's two hands do there. What is quoted is the code's `use`; anything a hand cannot do yet is a question in
[open-questions.md](open-questions.md).

- **The cider screw** (the cider press). An oak frame with a great oak screw through its head, pressing a cheese of
  apples on a sarsen bed into a tub. It stands in the cider house and in the orchards' yards at the town's
  edge. Hands: "push the bar round with both hands to drive the screw down; the juice runs into the tub, a cup dipped
  in it with a hand".
- **The wool press.** A slatted oak box, a long oak lever on a post, a sarsen weighting the lever: it makes the bale
  for the ships. It stands in the wool hall's back aisle, the tithe barn and the shipyard slip where bales are loaded.
  Hands: "drop a fleece in with both hands, then pull the lever down and hang on it; a pressed bale lifts out to be
  carried".
- **The hurdle fold.** Four woven ash hurdles in a square, one left as the gate, where sheep wait to be sold or shorn.
  It stands in the market square on market days, by the wool hall's doors and on the downs' edge of the town. Hands:
  "lift the gate hurdle with both hands to let the sheep in or out, and stand it back".

Its other pieces of a kind no other city has, without a `use` in the code (what hands do there is proposed):

- **The oak loom.** A weaver sits at its bench (sit 1) and works the cloth with two hands.
- **The cheese shelves.** Wheels between chalk ends; a hand takes a wheel down to buy it.
- **The mounting block.** Two sarsen steps by a door: a street seat and a step up. A sailor sits on it to wait.

Its common pieces are its own shape too: the settle's high back for two by the fire, the box bed a small oak room, the
hutch on its stiles, the chalk pillar lamp.

## The street's own things

From the `city 1 3` tool, Rik's street furniture: 60 lamp posts (every 25 m along the major roads), 26 benches (every
60 m), 12 stalls, 6 bollards along the quay, 3 troughs and 1 well-head in the market. Drawn as (C139a, chalk's
`streetPieces`): the lamp posts are cresset posts, a chalk cresset under a little thatched hood on oak posts; the
benches are sarsen benches; the stalls are wool stalls; the troughs are hollowed sarsens; the bollards are oak; the
square's stone a standing sarsen; the inn's tables trestle tables, its benches oak forms and its fire a fire ring. The
country settlements' pieces by role (`settlementPieces`): the farmstead's yard wall the flint yard wall to its length,
its crops wheat tufts and its greens cabbages, the village's fence hurdles, its midden a dung heap and its green an oak
seesaw, the hamlet's rack, line, tools, chest and boat the fish rack, washing line, net poles, oak chest and boat drawn
up; the fields' walls low flint walls with a chalk coping; the door lamp a chalk cresset; the people in undyed, grey and
dark wool. Nothing in Tonos is drawn in the missing look (CityKindsTests.EveryPieceTonosLaysIsChalksOwnNoneTheChecker).

## Signs

The kit's lettering: "letters cut into a chalk block, the cuts filled with flint so they read black". The sign piece: a
fleece hung from an oak bracket over a chalk name board; the loom hall and the cider house hang their own
from the same oak bracket (a cloth, a cheese). Rik's signs (the `city` tool): the quay's and the four gates' carry the
white horse and the words "Rik"; eight street corners carry only a street's name ("Pomu Riwak Street"); each shop
carries its picture and its name (a hammer, "Fal's smithy"; an apple, "Neme's cider house"; a sail, "Kalinol's
chandlery"; a fish, "Fak's fish shop"; a loaf, "Tagol's bakery"; a tankard, "Ker's inn"); the wool hall carries the
white horse only. The quarters are named but carry no sign: people say them.
