# The terraced cone: its furniture

Describes: the cone's furniture recipes in `City/ConeKit.cs` (`ConeKit.City`'s second list: each piece's kind, size,
looks, `tells`, and for its own pieces `stands` and `use`; where one sits or lies is its `KitRest`, from the `buildings
cone` tool), the `furniture` tool's audit of likeness (C33, `KitLikeness`), the street furniture in `plan.furniture`
(`CityLayouts.cs`, counts from the `city 1 2` tool) and the signs' lettering in `ConeKit.City`. Why the pieces have
their shapes is proposed for the owner; where the code says what hands do at a piece (its `use`), that is the code's.

## How they sit, sleep, eat, store, light, cook and trade

They live on hot terraces on a live cone, where the ground is warm and ash falls, but the plume shows it first (C33's
way of living for this city). Nothing stands on legs that could rock on a sloping floor: what they use is cut in the
terrace or built of lava blocks, heavy and low. They sit on steps cut in the terrace's lava, the terrace wall behind
for a back, warm from the ground. They sleep on warm rock: a lava platform with a fire mouth in its end and a clinker
flue over it, a mattress of dry pioneer fern on it. They eat standing, at a counter of lava as high as a hip. They
keep their stores cool in the rock: a pumice jar sunk in a lava block, only its neck and lid showing. They light by
sulphur-tipped ohia torches leaned in cairns of clinker. They bake in an oven built into the terrace wall, its flue up
through the terrace above, and they cook in the cone's own steam where a vent breaks through. They trade from three
lava steps rising from the street, obsidian laid out on them under a fern lean-to. Wood is hard ohia and kept for what
must be carried, turned or hold water: the rakes, the vane's mast, the lever, the tubs.

## Each piece

Every piece in the kit, in its order. Sizes are across x deep x high: for the common kinds as the `furniture` audit
measures the piece's solids, for the city's own pieces the plot the kit gives it and the height of its tallest part.

| Piece | Made of | Shape | Size (m) | Where | Sit or lie |
|---|---|---|---|---|---|
| lava bench | ropy lava, pumice | a seat cut as steps in the terrace: a foot step, the seat, the terrace wall behind for a back | 1.8 x 0.9 x 1.1 | the fire temple, the bath house, the forge | sit 2 |
| pumice bed | ropy lava, pumice, pioneer fern, clinker | a warm-rock bed: a lava platform with a fire mouth in one end and a clinker flue over it, a pumice block at the other end, a mattress of dry fern | 2.0 x 1.0 x 1.2 | the pale upper storey | lie 1 |
| lava table | ropy lava, ohia | a standing counter: a lava block as high as a hip under an overhanging ohia board | 1.4 x 0.7 x 1.0 | the lower storey | |
| ohia chest | ropy lava, pumice | a pumice jar sunk in a lava block, only its neck and its lava lid showing | 0.8 x 0.8 x 0.7 | at the bed's foot | |
| pumice lamp | clinker, ohia, sulphur | a sulphur-tipped ohia torch leaned in a cairn of clinker | 0.5 x 0.5 x 1.5 | the fire temple, the bath house, along the terraces | |
| lava oven | ropy lava, clinker | an oven built into the terrace wall: a lava dome against the wall, its mouth on the room, its clinker flue up through the terrace | 1.4 x 1.4 x 2.1 | the fire temple, the forge, every house's back wall | |
| knapper's stall | ropy lava, obsidian, ohia, pioneer fern | obsidian laid out on three lava steps rising from the street, a fern lean-to on two ohia posts | 2.0 x 1.3 x 2.4 | the obsidian market | |
| anvil | ropy lava, tree fern | a lava block on a tree-fern stump | 0.6 x 0.4 x 0.8 | the forge | |
| quench tub | ohia | an ohia tub of water by the forge | 0.7 x 0.7 x 0.6 | the forge | |
| ohia trough | ropy lava, ohia | a lava trough by a door with a red-blossomed ohia growing in it | 1.2 x 0.6 | at every terrace house's door | |
| tether stone | ropy lava, rope | a lava block with a rope ring where the stair's goats wait | 0.4 x 0.4 x 0.7 | the obsidian market, along the Stair | |
| sign | ropy lava, ohia, obsidian | a burnt ohia board standing on a lava post at the stair's turn, an obsidian blade set on its top | 0.9 x 0.2 x 2.0 | at the stair's turns | |
| ash rake | ohia | three long-tined ohia rakes standing in a rack of two posts and a bar | 1.6 x 0.6 x 1.8 | the foot of every terrace stair, the terrace houses' flat roofs | |
| plume vane | ropy lava, ohia, pioneer fern, rope | a tall ohia mast on a lava plinth, a swinging yard flying a long fern streamer, its rope to a hand | 1.0 x 1.0 x 4.5 | the fire temple's court, the end of every terrace | |
| steam cooker | clinker, ropy lava, ohia | a clinker ring round a steaming vent, a lava lid on an ohia lever | 1.4 x 1.0 x 0.9 | the bath house's court, the terraces where a vent breaks through | |

The lava bench seats two at 0.5 m facing out from the terrace wall; the pumice bed's one lies at 0.47 m.

None of these is a reskin: no piece of a common kind is within 0.65 of another city's piece of its kind (the
`furniture` audit, with the looks taken away). The cone's closest is the pumice bed, 0.62 to the cliff city's feather
bed; then the lava oven, 0.61 to the chalk city's flint hearth, and the knapper's stall, 0.61 to the white grid's pink
stall. Before C33 the cone's bench, bed, chest, lamp, oven and stall were each a reskin of another city's piece.

## The signature pieces

The kit's own pieces for the cone (C33): of a kind no other city has, each saying where it stands and what a visitor's
two hands do there. What is quoted is the code's `use`.

- **The ash rake.** Long-tined ohia rakes in their rack, for the ash that falls on roofs and stairs. It stands at the
  foot of every terrace stair and on the terrace houses' flat roofs. Hands: "take a rake in both hands and pull the
  fallen ash off a roof or a stair into the gutter; stand it back in the rack".
- **The plume vane.** A tall ohia mast flying a long fern streamer on a swinging yard: it shows which way the plume and
  its ash will drift, the city's warning sign. It stands in the fire temple's court and at the end of every terrace.
  Hands: "look up at it: the streamer points where the ash will fall, the warning before a fall; a hand on its rope
  turns the yard to read a gust".
- **The steam cooker.** A clinker ring round a steaming vent with a lava lid on an ohia lever: food cooked in the cone's
  own steam. It stands in the bath house's court and on the terraces where a vent breaks through. Hands: "push the
  lever down with one hand to lift the lid, lower a bundle of food in with the other, let the lid fall".

Its other pieces of a kind no other city has, without a `use` in the code (what hands do there is proposed; a hand does
only what a hand already does: take, hold, put down):

- **The ohia trough.** A living red tree at every door, in a trough of lava: the red blossom of the city's colour and
  the thing a town far off keeps longest of the cone. A hand can take a blossom; it is given to a guest at the door.
- **The anvil** and **the quench tub.** The forge's: a lava block on a tree-fern stump, and an ohia tub of water.

The tether stone, where the Stair's goats wait, is a common kind now (a post a thing is tied to, which the bone and
stilt cities have too), in the cone's own shape: a lava block with a rope ring. A hand takes the rope off the ring or
puts it back.

## The street's own things

From Niras's plan (the `city 1 2` tool): 95 lamp posts (of 100 places since C46, none in a street's width; every 25 m along the major roads, the rings of light from the
sea), 40 benches (every 60 m), 12 market stalls, 6 bollards on the quay, 3 troughs and 1 well-head in the market. The
theme's own street pieces in the kit are the stair street's flights, the lava arch of the stair-street gate every tenth
terrace, and the plume watchtower at the rim. Proposed: the cone's lamp posts are its own sulphur torches in their
clinker cairns and its benches its own step seats, set along the terrace edges.

## Signs

The sign piece is a burnt ohia board standing on a lava post at the stair's turn, an obsidian blade set on its top; the
lettering is burnt into an ohia board with a hot iron (`ConeKit.City`). The shops' own signs in the building recipes
still hang from the shared ohia bracket (the forge an obsidian blade, the bath house a pumice ball). Each open shop's
sign carries its picture and its name ("Suho's blade shop", a blade; "Kes's sulphur shop", a flame). The quay carries
the plume and the city's name; the fire temple the plume alone; the street corners the street's name only; quarters
carry no sign, people say them.
