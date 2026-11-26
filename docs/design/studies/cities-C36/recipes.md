# Every city's building types and the recipes they are raised from

Written by `dotnet run --project core/Islands -c Release -- buildings all <folder>`. A type is raised from a recipe of its own name, or merged into another type of its city that is the same building. Likest: the type of its city's kit most alike in shape (`KitLikeness`, bound 0.80).

## the chalk city (kit `chalk`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| flint house | House | 7 x 12 | its own | 11 | 1372 | 20 | lean-to cottage 0.65 | two floors of flint on a sarsen plinth, chalk corners, steep straw thatch with its gable to the street |
| lean-to cottage | PoorHouse | 5 x 7 | its own | 9 | 688 | 20 | fishmonger 0.67 | one low room of flint with its thatch's eaves to the street and no chimney, a hurdle lean-to at its back for the fuel and the pig |
| wool hall | Great | 14 x 40 | its own | 205 | 12036 | 20 | tithe barn 0.70 | the great building: a long flint hall with chalk bands and a louvre on its thatch, the market's covered half |
| shipyard slip | Shipyard | 16 x 40 | its own | 139 | 6904 | 28 | wool hall 0.69 | the yard that holds the ship: a chalk slip with oak ground ways down to the water, keel blocks and bilge shores under her, an open oak frame thatched over her, oak baulks and plank stacked by the street, and ash sheer legs over the harbour, the tallest thing on the shore |
| tithe barn | Works | 10 x 30 | its own | 20 | 4016 | 20 | wool hall 0.70 | oak aisles under a thatch that comes down nearly to the ground; the grain store |
| loom hall | Works | 10 x 28 | its own | 95 | 5592 | 24 | wool hall 0.63 | a long low flint hall roofed as a row of thatched cross gables, tall windows down its north side for the weavers' even light |
| windmill | Works | 7 x 7 | its own | 16 | 700 | 32 | flint house 0.49 | a post mill: an oak body on a trestle and sarsen piers, four cloth sails |
| tannery | Works | 10 x 14 | its own | 107 | 1956 | 20 | inn 0.60 | a yard in a low flint wall: chalk-lined tan pits either side of the path, and at its back an open thatched shed of oak posts where the hides and fleeces hang from ash rails to dry |
| tar shed | Works | 8 x 12 | its own | 22 | 1370 | 40 | smithy 0.70 | a round flint kiln capped in chalk in the yard where tar is run from oak billets, tarred barrels by the way in, and a flint shed open at the front, roofed in oak boards not thatch, its copper under a tall chalk stack |
| bakery | Shop | 8 x 12 | its own | 44 | 2262 | 44 | inn 0.71 | a flint house of a floor and a half with its eaves to the street, a low flint bakehouse wing behind it ending in the domed chalk oven under its own stack, ash faggots stacked beside the wing |
| chandlery | Shop | 8 x 14 | its own | 59 | 3044 | 20 | bakery 0.67 | a tall flint store of three floors behind a forecourt of rope coils, tarred barrels and oars, its loft doors stacked over the door and an oak hoist beam out of its gable |
| smithy | Shop | 9 x 12 | its own | 39 | 1746 | 32 | tar shed 0.70 | open to the street on oak posts, its back half walled in flint, a chalk forge and hood under a tall stack, the anvil on an oak stump, low eaves of thatch |
| fishmonger | Shop | 7 x 10 | its own | 33 | 1336 | 32 | smithy 0.70 | one low flint room set back under a thatched pentice, its hatch's shutter let down onto brackets as the stall, a chalk slab inside to keep the fish cold |
| inn | Shop | 12 x 18 | its own | 65 | 3728 | 32 | bakery 0.71 | a two-floored flint range along the street with its eaves to it, a one-floored wing back along the yard with the beds, and the well in the yard |
| cider house | Shop | 8 x 12 | its own | 68 | 2572 | 32 | bakery 0.70 | a house with its whole front open as a shop: a press, cheese on shelves, a counter; behind it the casks of the year lying on oak racks in the yard |
| warehouse | Store | 10 x 16 | its own | 77 | 3524 | 20 | chandlery 0.65 | an oak-boarded store of two floors raised on sarsen staddle stones against the damp and the rats, sarsen steps up to its double door and a loft door over it, under a straw roof |
| burial ground | Sacred | 24 x 24 | its own | 110 | 4626 | 42 | tannery 0.48 | a square in a low flint wall entered under a lych-gate (the market house's frame, small), graves in rows either side of the path with chalk headstones, a sarsen-stepped chalk cross, and the old ones' barrow at the back |
| fish landing | Works | 6 x 12 | its own | 31 | 1228 | 24 | workshop 0.53 | an oak stage on posts from the street out over the beach to the water, steps up to it, the gutting table and straw baskets on it, a capstan and a net rack of ash poles on the shingle beside it |
| workshop | Works | 7 x 12 | its own | 17 | 3732 | 20 | smithy 0.70 | an open-fronted flint workshop under a deep straw awning on oak posts, an oak bench at the street edge, ash stock racked along its wall and a wool bale by the bench |

The kit's other types, not a theme type: market house (Market).

The whole city reckoned (`KitCityCost`): 188 houses; walking in the market 119,706 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 6,988 (bar 20,000); far 648 (bar 2,000); holds.

## the terraced cone (kit `cone`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| terrace house | House | 6 x 10 | its own | 18 | 598 | 24 | pumice store 0.71 | a lava floor and a pumice floor backed into the terrace, a flat roof walked on, a red ohia in a lava trough at the door |
| fern hut | PoorHouse | 4 x 6 | its own | 13 | 218 | 24 | inn 0.64 | one room of dry clinker walls against the terrace face, a pioneer-fern lean-to on tree-fern rafters rising to the face, a warm-rock bed under it |
| fire temple | Great | 24 x 24 | its own | 35 | 1086 | 6 | bath house 0.66 | the great building: three lava courses stepped up to a court open to the plume, a fire kept on it, pumice pillars round |
| black-sand slip | Shipyard | 16 x 40 | its own | 74 | 1636 | 32 | obsidian market 0.51 | the yard on the black sand: a lava slip on tree-fern rollers from the street down to the water, the ship on lava keel blocks and ohia shores, a fern shed at the street, ohia, plank and pumice floats stacked beside her, a steam box for bending plank over a vent, sheer legs at the water |
| forge | Works | 6 x 12 | its own | 19 | 686 | 24 | bakery 0.72 | a lava barrel vault into the terrace face, glowing at night, its clinker chimney up through the face; a yard before it under a fern awning, the anvil and the quench tub |
| bath house | Works | 14 x 18 | its own | 37 | 1208 | 12 | inn 0.67 | pumice walls and roof over a hot spring's pool, lava benches round it, a steam cooker in its court, a steam vent on top |
| plume watchtower | Works | 5 x 5 | its own | 6 | 216 | 12 | sulphur seller 0.46 | a slim pumice tower at the rim on a lava plinth, open at the top where the fire-keepers read the plume |
| obsidian works | Works | 12 x 16 | its own | 28 | 648 | 24 | knapper 0.59 | the knappers' yard: a low lava wall round heaps of obsidian cores, a clinker kiln where the cores are heated, pumice grinding slabs, and a fern lean-to along the face where they sit to knap |
| knapper | Shop | 6 x 10 | its own | 30 | 610 | 24 | workshop 0.77 | a low lava shop open across its front, a fern awning on ohia posts over the street and the knapper's stepped stall under it, blades laid on the steps |
| sulphur seller | Shop | 6 x 10 | its own | 22 | 688 | 32 | workshop 0.70 | a pumice shop raised on a lava vault where the sulphur is kept, up a lava stair from the street above the fumes that lie low, a lava parapet round its roof |
| bakery | Shop | 6 x 10 | its own | 30 | 1044 | 48 | forge 0.72 | a lava hall set back behind its great dome oven at the street, the oven's clinker flue standing tall, bread sold under a fern awning beside its mouth |
| fishmonger | Shop | 6 x 10 | its own | 30 | 760 | 24 | workshop 0.65 | an open hall on ohia posts against a lava back wall, a fern roof falling to the face, a lava counter across the street front, a steam cooker and a tuna tub within |
| inn | Shop | 10 x 14 | its own | 59 | 1648 | 36 | bath house 0.67 | a lava floor and a pumice floor, a lava stair up its side to the roof walk where crews sleep under a fern awning in the plume's glow |
| pumice store | Store | 10 x 16 | its own | 24 | 3876 | 18 | terrace house 0.71 | a lava storey with a wide door, and on it an open ohia drying loft under a fern roof where the pumice off the rafts dries in stacks |
| ash field | Sacred | 24 x 24 | its own | 53 | 4804 | 24 | fire temple 0.45 | the dead's ground behind a stair-street gate: rows of ash mounds each with its burnt ohia board, a clinker wall round, a lava path to the plume vane on its round platform |
| fish landing | Works | 6 x 12 | its own | 23 | 980 | 24 | workshop 0.62 | an ohia staging on tree-fern legs wading out from the beach, a lava stair up to it, a gutting counter under a fern shade, a gallows for the tuna at the water end |
| workshop | Works | 6 x 10 | its own | 17 | 502 | 24 | knapper 0.77 | a lava-walled workshop open to the terrace under a flat lava roof walked on, an ohia bench at its front, tree-fern stock racked inside and a block of obsidian by the bench |

The kit's other types, not a theme type: obsidian market (Market), stair-street gate (Street), stair street (Street).

The whole city reckoned (`KitCityCost`): 188 houses; walking in the market 46,691 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 7,226 (bar 20,000); far 606 (bar 2,000); holds.

## the white grid (kit `salt`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| courtyard house | House | 12 x 12 | its own | 12 | 1024 | 24 | dyer 0.66 | one floor of salt block round a court, a flat roof, a slatted windcatcher turned to the wind, gypsum windows |
| pan-worker's row house | PoorHouse | 6 x 8 | its own | 22 | 530 | 24 | workshop 0.72 | one low room of plain salt block in a row at the pans' edge, no court and no tower, a saltbush mat on palm poles shading the step where the family sits |
| salt store | Great | 30 x 30 | its own | 127 | 3956 | 6 | salting house 0.57 | the great building: a white mass stepped like a ziggurat for loading, the city's landmark, its hall of salt inside |
| salting house | Works | 10 x 30 | its own | 58 | 3276 | 12 | salter 0.67 | a long shed on the water where the catch is packed in salt: barrels, tables, a counter at the door |
| brine boiler | Works | 8 x 10 | its own | 10 | 364 | 24 | pan-worker's row house 0.63 | a fire under a shallow pan on salt-block walls, smoking under a palm frame |
| glass kiln | Works | 8 x 8 | its own | 19 | 518 | 36 | glassblower 0.66 | a dome of salt block burning glasswort, the glassblower's bench before it |
| mending slip | Shipyard | 16 x 40 | its own | 76 | 1760 | 24 | salting house 0.61 | the yard that holds the ship: a slip of salt sand and two plank ways from the street down to the water, salt-block keel blocks and palm shores under her, a saltbush shade on palm posts over her, palm logs and the plank and frames the wrecks give stacked beside, a salt-block tool store and a palm capstan to haul her up |
| salter | Shop | 10 x 10 | its own | 26 | 1232 | 20 | dyer 0.72 | the salt shop under a barrel vault of salt block, which wants no timber, behind a square front: a counter window, salt in heaps by grade on a ledge, a palm weighing beam with its two pans, barrels along the wall |
| dyer | Shop | 10 x 10 | its own | 44 | 1248 | 24 | glassblower 0.72 | a shop room at the street and behind it a walled yard open to the sun: dye vats of the pink, and pink cloth hung high over the walls to dry in the wind between tall palm poles |
| glassblower | Shop | 8 x 8 | its own | 30 | 1402 | 32 | dyer 0.72 | a small shop set back under a pink awning, its front a window of gypsum panes, shelves of glass inside, the lamp oven at the back under a tall round flue of salt clay |
| date seller | Shop | 8 x 8 | its own | 36 | 4456 | 18 | dyer 0.62 | a booth of low salt-block walls under a hipped roof of palm fronds on four palm posts, baskets of dates on mats |
| inn | Shop | 12 x 12 | its own | 71 | 2490 | 24 | dyer 0.71 | a courtyard house turned out to the street: a gate in a blank front, rooms of string beds round the open court, a meal at low tables by the well, a stair to the upper rooms and the roof |
| salt barn | Store | 10 x 16 | its own | 16 | 916 | 12 | salter 0.62 | two floors of salt block buttressed with salt pillars, a cart door below and a loading door above it under a palm hoist beam, vents high up |
| burial ground | Sacred | 24 x 24 | its own | 87 | 1712 | 24 | mending slip 0.52 | the dead laid in salt: a low white wall round straight rows of salt-crust cists each with its pillar, the washing platform with its brine trough in the middle, date palms for shade, the dike gatehouse its gate |
| fish landing | Works | 6 x 12 | its own | 30 | 1152 | 24 | workshop 0.54 | palm staging on posts from the beach into the shallows: a gutting board and a brine trough on its planks, mullet hung on a rack, a saltbush shade, mooring posts at the water end |
| workshop | Works | 12 x 12 | its own | 17 | 540 | 24 | pan-worker's row house 0.72 | a salt-block workshop open to the street under a flat roof of salt sand, a palm-wood bench along its front, saltbush stock racked inside and a pink salt crystal tub by the bench |

The kit's other types, not a theme type: dike market (Market), dike gatehouse (Street), windcatcher (Street).

The whole city reckoned (`KitCityCost`): 194 houses; walking in the market 69,619 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 6,898 (bar 20,000); far 606 (bar 2,000); holds.

## the bone city (kit `bone`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| rib house | House | 5 x 9 | its own | 11 | 964 | 8 | workshop 0.66 | rib arches on vertebra feet, kelp thatch laid over them to the ground, baleen ends |
| kelp hut | PoorHouse | 4 x 6 | its own | 11 | 530 | 10 | bone carver 0.52 | a round hut of short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low rib porch at its door |
| rib hall | Great | 20 x 60 | its own | 237 | 11068 | 8 | spine slip 0.70 | the great building: paired ribs 18 m high, open sided, a spine of vertebrae along the top, lit from inside at night |
| spine slip | Shipyard | 16 x 40 | its own | 103 | 2692 | 20 | rib hall 0.70 | the yard where the ship is built: a way of vertebrae from the street down to the water, keel blocks and rib shores under her, tall rib frames over her, rib sheer legs at its head, ribs, bought planks, baleen and vertebrae stacked beside her |
| try-works | Works | 10 x 12 | its own | 32 | 1162 | 8 | bone carver 0.66 | fire pits under a bone frame, the try-pots smoking black, a vertebra chimney and a harpoon rack |
| baleen screen-house | Works | 8 x 12 | its own | 32 | 2686 | 20 | baleen maker 0.70 | walls of standing baleen plates on a vertebra plinth, the light in strips; where the baleen is split and stood into screens |
| oil store | Works | 8 x 10 | its own | 6 | 744 | 20 | bone store 0.63 | a half-sunk vault of vertebra walls roofed with a jaw bone |
| kelp drying racks | Works | 4 x 20 | its own | 12 | 748 | 8 | bone store 0.58 | long bone trestles hung with kelp, everywhere |
| bone carver | Shop | 5 x 9 | its own | 38 | 1718 | 20 | baleen maker 0.70 | a yard under a kelp awning on four rib posts before a low humped workroom, the carver's bench in the open |
| oil seller | Shop | 5 x 9 | its own | 37 | 1532 | 24 | bone carver 0.68 | a cool narrow vault of coursed vertebrae under a flat roof of shoulder blades, its oil pots in a lean-to at its side |
| baleen maker | Shop | 5 x 9 | its own | 26 | 1642 | 20 | baleen screen-house 0.70 | a tall house of coursed vertebrae, slit windows down its sides, rib arches across it under a steep kelp roof whose ridge runs along the street, baleen gables at its ends; combs and screens made inside |
| fishmonger | Shop | 5 x 9 | its own | 31 | 822 | 12 | oil seller 0.65 | no walls: a flat kelp awning on six rib posts over a shingle floor, a bone counter at the front, a drying frame and brine pots behind, a baleen screen at the back |
| inn | Shop | 10 x 14 | its own | 55 | 4078 | 20 | baleen screen-house 0.70 | a long low house of four arches over baleen walls on a vertebra plinth, a try-pot hearth in the middle under a smoke stack, jawbone benches and rye beds, a rib porch at its door |
| bone store | Store | 10 x 16 | its own | 12 | 2140 | 20 | baleen screen-house 0.70 | two floors of coursed vertebra walls under a kelp roof with baleen gables, a loading door above the door and a rib hoist out over the street |
| bone garden | Sacred | 24 x 24 | its own | 121 | 6038 | 36 | rib bay market 0.50 | the keepers' ground behind its jaw gate: a ring of vertebrae, rows of rib graves over shingle cairns either side of a raked path, a whale's skull at its heart |
| fish landing | Works | 6 x 12 | its own | 28 | 1154 | 12 | bone carver 0.59 | a deck of rib slats on vertebra piers walked out over the beach, a gutting table, bollards and a drying frame at its end |
| workshop | Works | 5 x 9 | its own | 17 | 468 | 20 | bone carver 0.67 | a workshop walled with rib slabs on vertebra feet, open to the street under a kelp lean-to falling to the back, a baleen bench at its front, baleen stock racked inside and a vertebra block to work on |

The kit's other types, not a theme type: rib bay market (Market), vertebra stair (Street).

The whole city reckoned (`KitCityCost`): 196 houses; walking in the market 70,870 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 3,524 (bar 20,000); far 608 (bar 2,000); holds.

## the city on the giant's back (kit `giant`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| girth house | House | 4 x 7 | its own | 23 | 832 | 36 | flank hut 0.67 | a frame of thicket poles on barnacle pads, weed walls, a scale roof curved like a shell, lashed to the girth at four points |
| flank hut | PoorHouse | 4 x 5 | its own | 28 | 1034 | 20 | girth house 0.67 | a lean-to on the wet flank: two tall poles at the girth and two short ones downhill, a roof of weed mat sloping to the hide, a few old scales patched on |
| brow house | Great | 10 x 30 | its own | 350 | 16674 | 36 | inn 0.65 | the great building: a long lashed hall down the brow, its floor the giant's hide, hammocks in rows, the turning drum at its front and a window of scales over the eye |
| blowhole well-house | Works | 10 x 10 | its own | 42 | 5670 | 10 | rope maker 0.61 | a ring of lashed frames round the blowhole pool, a spout-guard of scales overhead |
| scale-curing racks | Works | 3 x 12 | its own | 50 | 2890 | 12 | fishmonger 0.63 | scales hung to dry from lashed poles, flashing in the sun |
| goat pen | Works | 8 x 8 | its own | 17 | 524 | 12 | girth house 0.60 | weed hurdles lashed to thicket stakes set in barnacle pads |
| floating pontoon | Shipyard | 16 x 40 | its own | 111 | 6260 | 36 | sea-burial stair 0.54 | the quay and the mending berth: two arms of log decking moored off the lee flank, joined at their head, moving with the giant; she lies between them under a lifting gantry, scale, rope, spars and weed for her seams stowed on the arms |
| scale seller | Shop | 4 x 7 | its own | 52 | 4572 | 32 | scale smith 0.71 | a yard before a low shed: two A-frame racks of shed scales leant either side of the walk in, the shed's shell roof ridged across the plot over the counter at the back |
| pearl seller | Shop | 4 x 7 | its own | 62 | 2352 | 44 | scale seller 0.68 | a round booth of six poles under a dome of scale, strings of pearls hung in its mouth, a cargo net of shell behind |
| rope maker | Shop | 4 x 7 | its own | 55 | 1992 | 24 | scale smith 0.66 | a short rope walk, all of it lower than a rider: strands stretched between a twisting frame and its posts, a weed cover sloping over the coils at the back |
| fishmonger | Shop | 4 x 7 | its own | 51 | 1932 | 24 | scale smith 0.69 | a high weed awning on four tall poles, open all round, fish hung from its front beam over a hung counter |
| inn | Shop | 6 x 10 | its own | 108 | 4494 | 32 | scale smith 0.68 | a lashed hall behind a porch under a weed lean-to, a shell roof ridged down its length; inside a row of hammocks slung across one side, a girth post at each to hold at the hour, and on the other a fire basket, a hanging table and a sling seat |
| pontoon store | Store | 10 x 16 | its own | 145 | 8156 | 8 | rope maker 0.55 | a long ridge tent of weed mat on thicket A-frames by the pontoon, its eaves near the hide, cargo nets heaped along both sides under a loft hung from the ridge, a lashing frame at its door |
| sea-burial stair | Sacred | 24 x 24 | its own | 285 | 10172 | 36 | floating pontoon 0.54 | girth posts at its head, a pole stair lashed flat down the flank to a giving-off platform and the frame the dead are lowered from, lines of knotted cords either side, a knot for each one given to the sea |
| workshop | Works | 4 x 7 | its own | 19 | 498 | 20 | girth house 0.66 | a woven weed workshop open to the girth on lashed thicket posts under a curved scale roof, a thicket bench at its front, rope coils racked inside and a pearl basket by the bench |

The kit's other types, not a theme type: barnacle market (Market), scale smith (Shop).

The whole city reckoned (`KitCityCost`): 206 houses; walking in the market 119,201 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 8,180 (bar 20,000); far 636 (bar 2,000); holds.

## the stilt city (kit `stilt`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| stilt house | House | 5 x 8 | its own | 30 | 1236 | 32 | inn 0.68 | a black mangrove deck on red mangrove stilts over the mud, mud-daubed walls limed with shell, a steep nipa roof, a ladder from the boat |
| raft hut | PoorHouse | 4 x 5 | its own | 25 | 682 | 20 | tanner 0.58 | the poor's house: a low nipa hut on a raft of lashed mangrove logs lying on the mud at the tide's edge, its roof down to the logs, floated when the water comes |
| tide temple | Great | 16 x 16 | its own | 92 | 8286 | 22 | smokehouse 0.65 | the great building: a high nipa roof over a deck on the tallest stilts, its sides open to the channels, the tide marks cut on its posts |
| canoe yards | Shipyard | 16 x 40 | its own | 110 | 2948 | 32 | water market 0.49 | the yard where the ship is built: a mud slip from the yard's gate down into the channel with two log ways, her keel on blocks and her bilge on mangrove shores, two tall sheer frames over her, mangrove logs and black planks stacked beside her, a canoe shed on stilts at her side |
| smokehouse | Works | 6 x 8 | its own | 44 | 4698 | 18 | tanner 0.69 | mud walls round racks of crab and fish over a slow fire, smoke through the louvre |
| bark tannery | Works | 8 x 10 | its own | 15 | 1032 | 20 | raft hut 0.55 | bark pits under a nipa roof on poles, cloth hung to dry red-brown |
| honey store | Works | 4 x 4 | its own | 25 | 814 | 30 | honey seller 0.59 | a little wax house on four tall legs out of the ants' and crabs' reach, a steep nipa hat, honey pots on its deck and a hive log hung beside |
| crab seller | Shop | 5 x 8 | its own | 63 | 2334 | 32 | inn 0.71 | a low open-fronted shed on short stilts, its roof's long side to the boardwalk, a pen of stakes behind it in the water where the crabs are kept alive in pots |
| tanner | Shop | 5 x 8 | its own | 49 | 1866 | 32 | smokehouse 0.69 | the bark shop: a roof on poles gable to the boardwalk, its sides hung with red-brown cloth, bark rolls stacked at the door and a high rail of cloth drying behind |
| honey seller | Shop | 5 x 8 | its own | 55 | 2034 | 30 | inn 0.68 | a tall mud house on stilts under a steep pyramid of nipa, a deck in front where the honey pots stand, wax candles burning inside |
| fishmonger | Shop | 5 x 8 | its own | 31 | 1086 | 20 | tanner 0.60 | on the mud by the landing: a tall mud back wall, a long nipa awning sloping down to the boardwalk on two poles, fish hung on a rail along the front, gutting boards under it |
| inn | Shop | 8 x 10 | its own | 71 | 2880 | 32 | crab seller 0.71 | the widest house on stilts: a verandah the width of its front, one long room under a nipa roof, sleeping platforms under nets along the back and a mud hearth in the middle |
| burial island | Sacred | 16 x 16 | its own | 73 | 1814 | 36 | smokehouse 0.55 | a low bank of white shell where the dead lie in their canoes on biers on short stilts, round a shell cairn on a mound of mud; the mooring post with its shell bell at the landing is its gate |
| stilt store | Store | 10 x 16 | its own | 78 | 3624 | 32 | inn 0.68 | two storeys of mud wall on tall stilts, each stilt collared in shell against the crabs, a steep roof gable to the water with a hoist beam out over it |
| fish landing | Works | 6 x 12 | its own | 39 | 1594 | 32 | crab seller 0.60 | a jetty on stilts wading out from the boardwalk to a broad head over the channel, a nipa shade, gutting boards and baskets on the head, a canoe tied alongside |
| workshop | Works | 5 x 8 | its own | 17 | 3708 | 20 | smokehouse 0.68 | a mud-daubed workshop on the boardwalk open to the street under a steep nipa awning, a blackwood bench at its front, mangrove poles racked inside and a tannin vat by the bench |

The kit's other types, not a theme type: water market (Market), walkway (Street).

The whole city reckoned (`KitCityCost`): 202 houses; walking in the market 100,935 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 7,830 (bar 20,000); far 814 (bar 2,000); holds.

## the town in the caps (kit `cap`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| cap house | House | 6 x 6 | its own | 8 | 238 | 36 | root hut 0.69 | round-cornered walls of carved cap flesh on a tuff footing under a domed cap roof that overhangs like a mushroom's, a shelf-fungus balcony |
| root hut | PoorHouse | 4 x 5 | its own | 7 | 180 | 24 | cap house 0.69 | a low hut of tuff rubble tucked under a root of a giant cap, its one shelf-fungus slab of a roof leaning on the root |
| queen cap hall | Great | 20 x 20 | its own | 50 | 2826 | 36 | spore store 0.65 | the great building: a hall under one vast domed cap on a stem of tuff, glow moss up its walls |
| spore mill | Works | 8 x 10 | its own | 18 | 794 | 30 | inn 0.65 | a low flesh mill house with a tall tuff hopper tower behind it, gills drying on a rack down its side and the quern turning outside |
| dye house | Works | 8 x 10 | its own | 18 | 554 | 48 | lantern works 0.60 | a yard walled in tuff with the dye vats open to the air, wet purple cloth hung high between stalks, the dye fire in a tuff shed and flue at the back |
| lantern works | Works | 6 x 8 | its own | 20 | 1382 | 24 | workshop 0.71 | a dark flesh house with lantern caps grown on its flat roof and glow-moss panes, trimmed caps hung on a rack by the door |
| root slip | Shipyard | 16 x 40 | its own | 47 | 1286 | 48 | lantern seller 0.50 | the yard among the low roots: a tuff slip from the street down to the water, the ship on her keel blocks propped by shelf-fungus shores, boards of shelf fungus and cut flesh stacked under a cap dome at the street end with the fire in a tuff hearth, sheer legs of two stems over her, a root arching over the gate |
| lantern seller | Shop | 6 x 6 | its own | 31 | 1478 | 36 | inn 0.71 | a low shop under a flat shelf roof with one tall stalk carrying a great glowing lantern cap over it, lantern caps and jars inside |
| dyer | Shop | 6 x 6 | its own | 21 | 908 | 24 | lantern works 0.71 | the dye shop: dyed cloth drying on frames on its flat roof, a cloth awning over the door, bolts inside |
| flour seller | Shop | 6 x 6 | its own | 22 | 924 | 48 | lantern seller 0.69 | a beehive of cap flesh with a tuff oven built out at its side and a tuff flue, the quern and sieve inside |
| eel seller | Shop | 6 x 6 | its own | 23 | 792 | 12 | workshop 0.67 | a low stall-fronted shop under a lean shelf-fungus roof, a tuff tank of live eels and smoked eels hung on a rail outside |
| inn | Shop | 8 x 8 | its own | 25 | 1394 | 60 | lantern seller 0.71 | a round-walled room about a tuff stem with the sleeping room up in a wide cap over it, a stair outside up to the cap |
| spore store | Store | 10 x 16 | its own | 14 | 882 | 36 | queen cap hall 0.65 | a long store of tuff under a tuff barrel vault, cool and dark so the spores keep, an arched door and a loft hatch with its hoist |
| rot garden | Sacred | 24 x 24 | its own | 45 | 3580 | 44 | inn 0.53 | the sacred ground: fallen caps laid on beds of lilac sand to rot back into the wood inside a ring of young caps, an old cap at its heart, a ring of tuff stones round it and the tuff basin at its gate |
| fish landing | Works | 6 x 12 | its own | 19 | 716 | 24 | eel seller 0.45 | a shelf-fungus jetty on tuff posts out into the water, eel traps and a gutting bench under a lean roof at its street end |
| workshop | Works | 6 x 6 | its own | 17 | 562 | 20 | lantern works 0.71 | a cap-flesh workshop open to the lane under a low domed cap that overhangs its front, a shelf-fungus bench, puffball stock racked inside and a dye vat by the bench |

The kit's other types, not a theme type: spore market (Market), cap tower (Works), rope bridge (Street).

The whole city reckoned (`KitCityCost`): 196 houses; walking in the market 36,923 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 9,236 (bar 20,000); far 852 (bar 2,000); holds.

## the cliff city of the birds (kit `rookery`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| gallery house | House | 6 x 4 | its own | 39 | 1432 | 24 | inn 0.72 | a two-floored front of guano-white blocks with basalt corners on the gallery, closing rooms cut back into the cliff, a basalt ledge at each floor, a nest ledge on its face, a tussock-thatched porch on some |
| nest-ledge hut | PoorHouse | 4 x 4 | its own | 31 | 572 | 36 | guano store 0.65 | the poor's hut among the nests: a low dry-stone basalt hut under a tussock turf dome, its door to one side and a nest ledge built into its face |
| gannet hall | Great | 18 x 12 | its own | 43 | 1368 | 24 | inn 0.70 | the great building: a hall cut deep into the cliff behind a tall white front and a gallery, where the guano traders meet |
| guano store | Works | 8 x 6 | its own | 6 | 298 | 12 | guano trader 0.69 | a cave closed with a basalt wall and a wide door behind a drying floor, a heap of guano and its sacks out front |
| rope lift house | Works | 4 x 4 | its own | 15 | 308 | 18 | net loft 0.51 | a tall frame of scrub poles over the drop with a basket on its rope, the windlass under a basalt hood against the cliff behind |
| egg cellar | Works | 6 x 4 | its own | 42 | 894 | 36 | feather seller 0.64 | eggs kept cool in the rock: a low white front under a tussock turf mound, a cleit either side of its door |
| net loft | Works | 6 x 4 | its own | 15 | 768 | 24 | inn 0.66 | a white front with the cave behind and, on the rock above it, an open loft of scrub poles under a tussock lean-to where the nets hang, a hoist beam out over the door |
| cave slip | Shipyard | 16 x 40 | its own | 60 | 1652 | 24 | gannet hall 0.58 | the yard: a sea cave at the cliff's foot, its mouth walled white on the street with a door, a basalt-paved slip running out of it down to the water, the ship on keel blocks with scrub shores at her sides, bought plank and tar beside her, windlasses in the cave to haul her up |
| egg seller | Shop | 6 x 4 | its own | 25 | 1594 | 24 | feather seller 0.70 | the egg shop: a court under a tussock shade on scrub poles before a white rock face with a dark door into its cave, the egg stall against the rock and baskets on the burrow floor |
| feather seller | Shop | 6 x 4 | its own | 29 | 1032 | 24 | inn 0.70 | where down is sorted and quilts sewn: a low white front under a flat basalt roof, two scrub frames of feathers drying in the wind on the roof, a quilt on the shelf bed within |
| guano trader | Shop | 6 x 4 | its own | 20 | 628 | 24 | workshop 0.73 | the guano shop: a narrow low hut of dark basalt with a whitened parapet and a wide door, beside it a scrub balance with its two baskets and a pile of sacks in the open |
| fishmonger | Shop | 6 x 4 | its own | 21 | 348 | 24 | feather seller 0.70 | the fish shop: a cave mouth open between two white piers under a basalt lintel, the cliff rising sheer behind, gutting slabs with their fish baskets either side of the way in, a cistern within |
| inn | Shop | 8 x 5 | its own | 35 | 1406 | 24 | gallery house 0.72 | a tall two-floored white front with a scrub balcony on brackets over its door and a basalt stair up to it, a hearth, a seat, a table and a feather bed in the rock behind |
| rock store | Store | 10 x 16 | its own | 27 | 746 | 24 | gannet hall 0.69 | the city's store: a deep cave behind a tall white front with a wide door below, a loading door above on a basalt ledge and a scrub hoist beam over it, a cleit by the door |
| sky burial ledge | Sacred | 24 x 24 | its own | 84 | 2208 | 12 | cave slip 0.56 | the sacred ground: a basalt-paved ledge entered between two ledge rails, rows of laying slabs for the dead with a cairn at each head and perching posts for the birds, a rail along the drop |
| fish landing | Works | 6 x 12 | its own | 24 | 628 | 24 | rope lift house 0.50 | a basalt-paved landing running down into the water, a windlass at its head to haul the boats up, a gutting slab, fish baskets and a scrub rack of drying lines |
| workshop | Works | 6 x 4 | its own | 17 | 616 | 20 | guano trader 0.73 | a guano-white front open to the gallery under a steep tussock gable, its room cut back into the rock, a basalt bench at the ledge edge, scrub racked inside and an egg basket by the bench |

The kit's other types, not a theme type: egg market (Market), nest gallery (Street), cliff stair (Street).

The whole city reckoned (`KitCityCost`): 188 houses; walking in the market 72,455 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 8,020 (bar 20,000); far 624 (bar 2,000); holds.

## the city of lashed hulks (kit `hulks`)

| Type | Role | Plot (m) | Recipe | Parts | Triangles near | As a block | Likest | What it is |
|---|---|---|---|---|---|---|---|---|
| middling hull | House | 8 x 26 | its own | 19 | 1896 | 32 | rope maker 0.71 | a longship's hull patched and lashed on two piles, a deckhouse of worn planks along her waist under a tarred roof, a plank from the street to her stern |
| half-sunk hull | PoorHouse | 7 x 20 | its own | 10 | 1240 | 20 | rope maker 0.63 | the poor's: a longship sunk to her deck in the shallows, her stern broken, a sail spread over a ridge rope on what is left |
| flagship | Great | 14 x 50 | its own | 111 | 5786 | 44 | great hull 0.62 | the great building: the moored flagship cut down to her deck, her great cabin aft the hall under a railed poop, the market's stalls in her waist under two stump masts of lanterns, her bowsprit and two hawsers out to piles |
| breaking yard | Shipyard | 16 x 50 | its own | 65 | 7388 | 36 | fish market 0.54 | the yard: a floating dock of four longship hulks moored two and two either side of the ship's room, her keel blocks on its sunk plank floor and her shores from their decks, a head deck at the street of salvaged plank, spars, rope and iron under sheer legs, a boom of baulks at the water end |
| great hull | Store | 12 x 36 | its own | 29 | 3460 | 32 | salvage seller 0.65 | the store: a great hull cut low and housed over its whole waist by a tarred shed, its cargo hatch and casks forward under a derrick, a lighter moored alongside |
| tar boiler | Works | 6 x 10 | its own | 20 | 1220 | 44 | smokehouse 0.67 | the fore half of a broken longship, bulkheaded at the cut: a tar copper on a firebox of stones with a tall stack, a swape to ladle it, barrels of tar, a raft of casks lashed alongside |
| smokehouse | Works | 6 x 10 | its own | 12 | 1292 | 24 | tar boiler 0.67 | the fore half of a broken longship under a tall tarred smoke tower with a slatted head, firewood aft and a rack of fish forward |
| net loft | Works | 6 x 10 | its own | 19 | 2532 | 20 | smokehouse 0.61 | a raft decked across two canoes, four posts carrying a loft floor and over it the fore half of a longship turned over as the roof, nets hung to dry along the loft's sides |
| drowned bell | Sacred | 10 x 10 | its own | 27 | 1002 | 32 | fish landing 0.48 | the sacred water: a gate of two tarred piles at the street with the ship's bell hung under its yard, a plank walk to a ring of piles roped together round a sunk bow, her broken mast leaning |
| chandler | Shop | 6 x 16 | its own | 42 | 2960 | 20 | inn 0.71 | the chandlery: a longship under a tent of old sail from mast to mast, wider than her sides, lanterns hung from its ridge, nets and chests beneath |
| salvage seller | Shop | 6 x 16 | its own | 46 | 2548 | 30 | inn 0.67 | the salvage hull: a longship with a low counter house aft, anchors and a heap of iron on her deck, sheer legs over her bow with an anchor in the tackle, a wreck's canoe sunk alongside |
| rope maker | Shop | 6 x 16 | its own | 43 | 2352 | 24 | middling hull 0.71 | the rope hull: a longship as a rope walk, spreader posts along her deck carrying the strands overhead from her stern to the twisting wheel at her bow and on to a tarred pile ahead, coils flaked on deck |
| fishmonger | Shop | 6 x 16 | its own | 41 | 4292 | 24 | chandler 0.67 | the fish hull: a longship with drying racks along her sides and poles run out over the water hung with split fish, a counter under an awning at her stern |
| inn | Shop | 8 x 26 | its own | 54 | 3112 | 44 | chandler 0.71 | the inn: a longship with a sterncastle of two storeys, its upper oversailing her sides on knees, a lantern mast amidships and a sail over the tables on her foredeck |
| fish landing | Works | 6 x 12 | its own | 26 | 2516 | 24 | chandler 0.60 | a low stage on piles at the street with a gutting table and baskets, a ramp of planks down to the shore and two canoes drawn up on it |
| workshop | Works | 8 x 26 | its own | 27 | 1840 | 20 | inn 0.64 | a longship's hull opened as a workshop: her deck cleared for the work, a canvas awning on worn-plank posts over its middle, a bench along her side, salvaged plank racked under the awning, a tar pot on a stone hearth and sheer legs over her bow to lift what is worked |

The kit's other types, not a theme type: small hull (House), fish market (Market), boardwalk (Street), gangway (Street), mooring pile (Street), lantern mast (Street).

The whole city reckoned (`KitCityCost`): 178 houses; walking in the market 131,540 triangles (bar 150,000) in 48 draws (bar 100); all as blocks 6,496 (bar 20,000); far 644 (bar 2,000); holds.
