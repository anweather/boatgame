# The bone city: its architecture

Describes: the theme's `house`, `roof`, `silhouette` and `buildings` in `CityThemes.cs` (the plan's building types by
name and plot size), `City/BoneKit.cs` (the kit's recipes: their parts, sizes and insides) and the `buildings bone`
tool's sheet. Every type of the plan is raised from a kit recipe of its own name (C36).

## How they build and why

The island is a heap of whale bones with kelp wrack on its low ground and a skull of a hill at its high end. There
is no tree on it. So the bone city builds with what the island is made of, and builds the way the bones lie: a rib
already has the curve of a roof, so it is stood on end in pairs; a vertebra already sits flat, so it is a footing; a
baleen plate is already a screen. Nothing is cut deep or raised high because nothing on the island is long or
straight but the ribs themselves. The houses are low and humped, close to the ground and out of the cold wind (the
whalefall's warmth is 0.4), and the kelp laid over them to the ground keeps it out.

## Roof, wall, footing and silhouette

- **The roof is the wall**: "arched to the ground" (`bone.roof`). Dried kelp is laid in courses over two or three rib
  arches all the way down to the earth, so a house has no walls standing apart from its roof.
- **The ends** are baleen screens: dark plates stood edge to edge either side of a narrow door (0.9 m wide, 1.9 m
  high in the kit's rib house), light coming through in strips.
- **The footing**: each arch stands on a vertebra at either side, 0.4 m high; nothing is dug in.
- **Coursed walls** away from the street are whole vertebrae laid on their sides end to
  end, bedded in shingle; a **baleen gable** over a rye mat has a rib rail across it at about 0.4 of its rise; plates
  stood in the open (the yard's stock) stand on a rib sill, of uneven height, leaning a little, one now and then taken.
- **The house** (`bone.house`): "a low house of two arches with its roof laid to the ground and screens at the ends";
  in the kit two arches, and sometimes a small back room under two low ribs. A street of them is built in four ways
  (the owner's choice, 2026-11-27), each laid either hand:
  - **Low, end-on to its street**: the house above, its door in the baleen end.
  - **The loft**: a house of a household that keeps its stores dry stands taller over a loft floor of rib slats, with
    a ladder to a door in its gable (three arches, 4.5 to 5.1 m high).
  - **Side-on**: where a plot is wide and shallow the house lies along its street, its door in the long side under the
    kelp lifted on a short rib; some have a second door so, or a smoke gap hooded with kelp on the ridge.
  - **The double**: two households build their two rows of ribs side by side and share the middle row, one roof humped
    twice, a door to each or one between them.
- **The silhouette** (`bone.silhouette`): white arches against the sky, a cloud of gulls, black smoke from the
  try-works, the rib hall lit at night like a lantern.

## Its building types

The plan's types (`CityThemes.cs`) and the kit's recipes (`BoneKit.cs`) are one list: each type is raised from the
recipe of its own name, sized to the type's plot (width along the street by depth back from it, in metres), and no two
are a sign swap of one shape (`CityBuildingsTests.NoTwoBuildingTypesOfACityAreAlikeInShape`: the likeliest two, the
baleen screen-house and the baleen maker, are 0.70 alike, the bound 0.80). An open one has an inside to walk into, the
rest are fronts. The footprint and height are the kit's at the plan's plot, on seed 1; the rib house's and the kelp hut's are their ranges over forty seeds as the core picture tool measures them (`KindPictureTests.TheBoneCitysHousesMeasureAsTheirGuideSays`).

| Recipe | Plot | Stands | What it is |
|---|---|---|---|
| rib house | 5 x 9, house (side-on 9 x 5, the double 7.6 x 9) | front; low end-on 3.5 to 4.2 x 5.8 to 6.8 (8.5 with its back room), 3.3 m high; the loft 4.1 to 4.4 x 8.8, 4.8 to 5.4 m; side-on 6.9 to 8.7 x 4.2 to 4.4, 3.2 to 3.8 m; the double 7 x 7 to 8.1, 3.3 to 3.7 m | rib arches on vertebra feet, kelp laid over them to the ground, baleen ends; low end-on (sometimes a back room under two low ribs), the loft, side-on or the double |
| kelp hut | 4 x 6, poor house (the pair 7.6 x 9 or 9 x 5) | front; the single fills its plot (C64, the owner: "grow the hut a little"): on a 4 x 6 plot 3.2 x 4.55 with its porch, 3.35 m high (3.7 the taller), no longer sized by the seed (C61: 2.6 to 3.2 across; 2.8 to 3.2 before it was entered) | a round hut: six short ribs leaning together on a ring of vertebrae, kelp heaped over them to a point, a low porch of two little rib arches under a kelp mat before its door; or, on a plot 7.2 m wide or more, a pair of huts side by side sharing one porch across both their doors (5.5 to 8.6 x 4 to 4.5, 3.3 to 3.7 m high), each hut its own size and height, either hand |
| rib hall | 20 x 60, the great building | open; 19 x 59, 19.1 m high | paired ribs 17 m high every 5 m, open sided, a spine of vertebrae along the top, a baleen screen at the far end, benches, the hearth and lamps inside; each pair two ribs side by side 0.7 to 1 m apart on one great vertebra a side, each rib 0.9 m across at its foot (C54: so a pair reads as one broad rib from the sea), the spine whole vertebrae of uneven size turned one way and the next, the far screen baleen plates over a rye mat filling the last arch to its crown |
| rib bay market | 16 x 12, the market | open; 15 x 11, 3.3 m high | the widest bay between two rib lanes: two rows of low rib arches with kelp awnings over the stalls, a bone bollard |
| spine slip | 16 x 40, the yard | front; 15.3 x 38.5, 11.7 m high | where the ship is built: a way of vertebrae from the street to the water, keel blocks and rib shores under her, tall rib frames over her, rib sheer legs at its head, the materials stacked beside her (below) |
| try-works | 10 x 12, works by the water | open; 9 x 11, 5.6 m high | two try-pot hearths under three rib arches roofed in kelp, a vertebra chimney 5.5 m tall smoking black, a stool between the pots, a baleen chest and a harpoon rack; its arches on vertebra feet, the middle one under the kelp, the kelp humped over them in courses by its age and open at both ends, low enough (3.3 to 3.7 m) that the chimney stands clear, the chimney a stack of whole vertebrae narrowing upward behind the back arch at its left or right, its top two drums and its lip sooted matt black |
| baleen screen-house | 8 x 12, works | open; 7.4 x 11.4, 4.7 m high | walls of standing baleen plates on a vertebra plinth, the light in strips, low rib arches under a curved kelp roof; inside, the splitting table and plates stood in racks to be made into screens; its plates over a rye mat inside, so the strips of light show pale from the street, a rib rail across, its gables plates within the end arches, the middle arches under the kelp, kelp courses by its age, its door framed in rib at the seed's place, five to eight raw plates leaning against its left or right wall |
| oil store | 8 x 10, works | front; 7.4 x 9.4, 3 m high | a half-sunk vault of vertebra walls 1.2 m high roofed with kelp and a whale's jaw: its two halves ride the roof from the front corners and meet at a tip along the ridge at the back; its walls two courses of whole vertebrae of uneven size, the kelp humped low over them in courses, baleen gables over a rye mat, its low door framed in rib at the seed's place, one to three oil pots beside it |
| kelp drying racks | 4 x 20, works by the water | front; 3.2 x 19.4, 2.3 m high | long trestles of rib arches every 2.8 m with a rib ridge, hung with kelp; the arches on vertebra feet, a rib rail along either side, the kelp hung over the rails and the ridge in fronds of uneven length with gaps where a frond is taken, as the seed gives |
| bone carver | 5 x 9, shop (a carved rib) | open; 4.4 x 8.6, 3.9 m high | a yard under a flat kelp awning on four rib posts, a vertebra kerb either side of its way in, the carver's shoulder-blade bench and stool in the open; behind it a low humped workroom of three ribs under kelp to the ground, a baleen back, ribs leaning ready, a chest; the workroom built as a house (its middle rib under the kelp, its front a baleen end with a rib-framed door onto the yard), the awning kelp laid in courses with ragged ends hanging, the kerb a row of whole vertebrae, the ribs leaning against the workroom's left or right side outside, three to five by the seed, a rib being carved on the bench |
| oil seller | 5 x 9, shop (a lamp) | open; 4.5 x 8.7, 3.1 m high | a cool narrow vault of coursed vertebrae 2.6 m high under a flat roof of shoulder blades with a vertebra parapet; at its side a kelp lean-to on two rib posts over a row of vertebra oil pots; inside a counter, a stool, pots, a chest and a lamp; its street front vertebrae laid with their round ends out, of uneven size, its street corners stacked whole vertebrae, a rib laid along the front and the side in the wall, the foot banked with shingle, its other walls long courses, the parapet whole vertebrae of uneven size with gaps, the roof's blades laid two across, its door framed in rib jambs under a shoulder-blade lintel; the lean-to's kelp laid in strips with ragged ends hanging, on two leaning ribs, at its left or right by the seed, its pots as many as the seed gives |
| baleen maker | 5 x 9, shop (a comb) | open; 4.4 x 8.6, 6.1 m high | the tallest shop: coursed vertebra walls 2.6 m high with slit windows down its sides, three rib arches across it under a kelp roof curved to the arches, its ridge along the street, baleen gables at its ends; a table, a stool, plates in a rack, a chest and a lamp inside; its street front vertebrae laid with their round ends out, its street corners stacked whole vertebrae, a rib laid in the wall, the foot banked with shingle, its other walls long courses, its end arches standing proud of the kelp and its middle one under it, the kelp humped to the arches' curve in courses by its age, its gables baleen plates over a rye mat within the end arches, its door framed in rib jambs and a lintel at the seed's place, four plates for sale stood on a vertebra sill beside it, the slits' spacing by the seed |
| fishmonger | 5 x 9, shop (a fish) | open; 4.8 x 8.8, 2.6 m high | no walls: three low rib arches on vertebrae (their six feet the posts) under a flat kelp awning over the front two thirds of a shingle floor, the kelp laid in overlapping courses with its ends hanging ragged over the front; a bone counter on vertebrae across most of its front; behind the awning, in the open, a drying frame of two rib arches with the catch hung split, silver-grey, on their rails; brine pots and a baleen screen at the back; the counter on stacked vertebrae with the way in at its left or right by the seed |
| inn | 10 x 14, shop (a tankard) | open; 9.7 x 13.8, 6.9 m high | a long low house of four arches over baleen walls on a vertebra plinth, a curved kelp roof with a vertebra smoke stack over the try-pot hearth in the middle, two jawbone benches by it, a table, two rye beds in rib cradles at the back, a rib porch under a kelp mat at its door; its walls baleen plates edge to edge over a rye mat with a rib rail across, as a house's ends, its gables plates within its end arches, the kelp laid over the middle arches so only the end arches show, its door framed in rib jambs and a lintel, left, middle or right by the seed, under a kelp mat humped on the porch's two arches, the hearth and its stack of six vertebrae along the ridge by the seed; the house the plot's width or a little less, at either side, with a baleen yard screen in the room left, or two thirds of it with a low store hump of two arches beside it; its length 0.8 to the whole of its plot |
| bone store | 10 x 16, store, two floors | front; 9.8 x 15.6, 8.5 m high | two floors of coursed vertebra walls 5.2 m high, a rib beam at the loft, a wide door with a loading door above it, slits for air, four rib arches under a kelp roof with baleen gables, a rib hoist out over the street with its rope; its street front great vertebrae laid with their round ends out, its street corners stacked whole vertebrae, a rib laid in the wall, the foot banked with shingle, its sides and back in long courses, both doors framed in rib (the loading door on a rib sill), the end arches proud of a kelp roof humped to their curve and the middle two under it, kelp courses by its age, its gables baleen plates over a rye mat, the hoist braced by a second rib with a bale of baleen on its rope |
| bone garden | 24 x 24, sacred | front; 23.8 x 23.8, 3.3 m high | the keepers' ground behind the jaw gate (below) |
| fish landing | 6 x 12, works, may wade | front; 3.2 x 11.4, 3.3 m high | a deck of rib slats 0.9 m up on paired vertebra piers walked out over the beach, vertebra steps up to it from the street, a gutting table, four bone bollards, a drying frame of a rib arch at its end and a brine pot; its piers paired vertebrae stacked two high, its steps up from the street at either side or the middle, the catch hung split on two rib rails across the drying arch (some landings two arches), and over some gutting tables a kelp mat humped on two little rib arches |
| vertebra stair | 3 x 10, street | 2.4 x 9.9, 5.4 m high | steps of single vertebrae up the skull hill |
| workshop | 5 x 9, works among the houses | open; 3.7 to 4.4 x 5 to 6.6, 2.8 to 3.1 m high | a workshop is a low hump of two or three arches under kelp, open at its street end where the work is done at a baleen bench, sometimes under a kelp awning on two ribs |

On seed 13 (`city 13 bone`): rib house 222, kelp hut 73, rib hall 1, spine slip 1, try-works 1, baleen screen-house 1,
oil store 1, kelp drying racks 1, bone store 2, bone garden 1, fish landing 1, and one each of the five shops.

## The core buildings

**The rib hall** (the great building; the mark only on it, no words). On the best ground in sight of the sea, at the
skull end: on seed 13 at 21 m up, the island's top, with open sea on 14 of 16 bearings. Pairs of ribs every 5 m
rise 17 m from vertebra footings a metre high, a row of vertebrae rides the ridge like a backbone, a baleen screen
closes the far end, and the front is open nearly its whole width (the kit's door is the hall's width less 4 m, 8 m
high). Inside on a floor of raked shingle: two rows of jawbone benches down its length, a try-pot hearth at the far
end, oil lamps along both sides every 5 m. This is where the city sits at night to listen. A visitor walks in out of
the wind, sits on a bench (it seats two astride), and waits for dark.

**The market** (the rib bay market). The widest bay between two rib lanes, roofed only by two rows of low rib arches
with kelp awnings laid over them, the stalls in two facing rows beneath, a bone bollard at one end. A shingle floor.
What a visitor does: walks the two rows, sells and buys at the kelp stalls.

**The yard** (the spine slip, where the ship is ordered). The city has no tree, so its ship is built the way it builds
everything: on bone, with the planks bought. From the street a way of flat vertebrae runs the slip's whole length
down to the water; on it, under her keel, a row of vertebra keel blocks 0.7 m high, and either side of her rib shores
standing outside her beam on vertebra pads, every 4 m. Over her, every 5 m from the street end, a frame of two great
ribs on vertebra feet 0.8 m high meets 11.7 m up, a rib ridge along their crowns: the yard is seen from the sea as a
row of white arches. At the slip's head, before her bow, two long ribs lean together as sheer legs 9 m high, lashed
at the top, a rope hanging. Beside her: on one side two layers of ribs laid on vertebra chocks (her frames to be),
on the other a stack of bought planks between rib sticks on vertebra pads, and at the street end two standing rows of
baleen plates and a heap of vertebrae. Her room on the theme's plot (16 x 40) is 7.1 m across her beam, 6.15 m from
her keel's foot to her rail and 28.1 m along her length (from 11.1 m to 39.2 m back from the street), centred across
the plot; nothing of the yard stands in it, and on a larger plot it grows with the plot 
(`EveryYardHoldsTheShipByHerLengthAndBeamWithNothingInHerRoom`).

**The inn**, within 160 m of the quay (the plan's rule), 10 x 14, its sign a tankard: a long low house of four arches
over baleen walls on a vertebra plinth, the try-pot hearth in the middle under a vertebra smoke stack, jawbone benches
either side of it, a table and stool, two rye beds in rib cradles at the back, a rib porch at the door.

**The shops**, each 5 x 9 and open, each with its sign and its owner's name ("Zehovak's bone shop", a carved rib), and
each its own shape from what is done in it: the bone carver works in the open under an awning before a low humped
workroom; the oil seller keeps the oil cool in a vault of thick vertebrae with a flat roof, the pots at its side; the
baleen maker's house stands tallest, its steep roof's ridge along the street; the fishmonger has no walls, only a flat
awning over a counter and a frame where the catch dries.

**The bone garden** (the sacred ground, 25 m clear of any house). Proposed for the owner, following from a people who
keep the dead: the keepers' ground. Its gate is the jaw gate at the street side, its way in; a low ring of vertebrae
edges the square; a raked shingle path runs from the gate to a whale's skull at its heart, two ribs stood beside it;
either side of the path, rows of graves, each a little pair of ribs stood as an arch over a cairn of shingle. the ring whole vertebrae of uneven size; the skull a low broad dome with its beak laid toward the gate and its two dark eyes, turned a little as it fell; the two ribs stood on vertebrae either side, curving in over it; each grave's arch its own height.

## Open plots and the play green (C50; proposed, not yet ruled)

Proposed for the owner, following from the owner's answer ("we shouldn't try to fill every single plot of land ...
open space like a park or something for the kids to play in, the bone people's kids"):

- **Open plots.** About one house plot in eight along a street is left unbuilt by the seed, more toward the city's edge,
  fewer on the major roads and fewest on the spine and the main street, never a whole street front (`CityOpen`). Each is used: a
  **yard** behind a rib house, a **kelp drying ground** by the water, a **boat hauled up** on the shore side, a **bone
  midden** downwind where the old bones are heaped for the hagfish and the crows, a **garden patch** of beach rye. A
  place where the rib house would stand side-on only because no deeper form fits stays open too, so side-on is about
  a quarter of the rib houses, not a third (25% on the four cities, 29% before).
- **The play green.** In each residential quarter (about sixty homes round the market) the children have one play green
  the size of three or four house plots, of beaten bone sand, its play things of the city's own bone and nothing
  bought (`BonePlay`):
  - **the sand ring**, a round of bone sand 3.2 m across edged by twelve vertebrae, for wrestling, racing round and
    digging;
  - **the rib swing**, one rib arch 2.6 m high on vertebra feet, a flat vertebra hung on two cords from its crown for the
    seat;
  - **the vertebra stepping stones**, seven vertebrae set in the sand in a bow, rising to the middle, crossed without
    touching the sand;
  - **the jaw-bone climbing arch**, two low jaw arches side by side, 1.5 m high, with five rib rungs across them, climbed
    hand over hand and sat astride at the top.
- On seed 13 Mawas has 6 play greens (22 to 35 m along their street, 7 to 12 m deep), every one holding all four, and
  92 open plots: 37 garden patches, 32 yards and 23 bone middens (47 of them where only side-on would have fitted).

## The rib wall and its gates (C52; proposed, not yet ruled)

Proposed for the owner, following from the owner's ask ("walls that can go around the land part of the city ... we
don't want walls at the waterfront") and from how the bone people build: the plan is the animal, so the city is
walled the way the whale is, by its ribs.

- **The rib wall** round the city's landward side only, from shore to shore (since C55 carried on down to the water at
  each flank and ended there in a coastal tower, below) (`CityPlan.wall`; the recipe
  `City/BoneWall.cs`): three courses of vertebrae 1.2 m high and 1 m thick; a rib stood in them every 2 m, rising to
  3.2 m and bowed outward 0.45 m like a ribcage round the city; baleen plates stood between the ribs to 2.4 m, so the
  cold wind that keeps the houses low breaks on it and the light comes through in strips. Nothing is dug in.
- **The great jaw gate** where a road leaves: whale jaws stood tip to tip as arches 5.6 m high over the road, a bay to
  every 6 m of road (one over a lane, two over an 8 or 12 m road, a vertebra pier 1 m wide between them), between two
  vertebra piers 1.6 m wide and 3.6 m high, each capped with a vertebra. A hand touches the jaw for the whalers' luck
  going out, as at the old jaw gate, which leaves the market's way in for the city's gates (the censer stays at the
  market). The jaws are drawn in the kit's rib look: the kit has no jaw look of its own.
- **The coastal tower** (C55, the owner: "run to the water and end in a coastal tower"; the recipe `BoneWall`'s
  "coastal tower", proposed): where the wall meets the sea at the city's flanks it is carried down to the high-water
  line and ends in a tower standing at the water. A drum of great vertebrae 3.5 m across, stacked 8 to 10 courses high
  (4.8 to 6 m) round a core of shingle, each course staggered half a bone on the last, the drum narrowing a little as
  it rises; on it a look-out's platform of shoulder blades, proud of the drum and ringed with leaning rib stakes; over
  the platform two great jaws stood crossed as its crown, 2.6 m high, and where they cross a whale-oil lamp in a
  vertebra's cup hung on a rope; a rib ladder up its landward side, where the wall comes to it. 7.8 to 9 m high,
  6,300 to 7,500 triangles. The guide's own stuff: the vertebra is already its tallest walls (the bone store), the jaw
  its gate, the vertebra-cup lamp its light. From it the look-outs watch for spouts and sails; the lamp is lit at dusk
  (a lit beacon is not yet in the game). `docs/design/studies/C55/`.
- **The turret** (C58, the owner: "small turrets"; the recipe `BoneWall`'s "turret", proposed): where an inner end of a
  wall in several runs meets the sea, between the city's two coastal towers, it ends in a turret at the water instead of
  a bare pier. The coastal tower's drum made short and plain: great vertebrae 2.5 m across stacked 6 or 7 courses (3.6
  to 4.2 m) round a core of shingle, capped with one round of shoulder blade and a coping of vertebrae stood on it in a
  broken ring; no look-out, no jaws, no lamp, no ladder. 4.4 to 5 m high, about half the tower, 2,400 to 2,800 triangles. People sit at its foot
  out of the wind and read the tide on its courses. `docs/design/studies/C58/`.
- **Bigger towers and the watchtower** (C87, the user playing Mawas: "the towers I think could be a bit bigger ... more
  towers watch towers on the wall itself"; approved by the user, 2026-11-30, and laid in the city). The coastal
  tower's drum 4.5 m across (3.5 before), 10 to 12 courses (6 to 7.2 m), its crown of jaws 3.2 m (2.6), so 9.6 to 11 m
  high (7.8 to 9): about a fifth taller and a quarter wider, 9,100 to 10,400 triangles. The turret kept about half of it:
  7 or 8 courses, 5 to 5.6 m. **The watchtower**, a look-out standing astride the rib wall on its landward line: a square
  pier 2.6 m of great vertebrae coursed crosswise, 3.6 m high as the gate's piers, the wall's courses running into it;
  from its corners four great ribs stood to a deck of shoulder blades 6.2 to 7.4 m up, braced crosswise with thin ribs;
  round the deck a breastwork of baleen plates to 1 m with a rib rail, open where the rib ladder comes up its inner side;
  over the deck either a hood of kelp on two rib arches (a house's roof in small, out of the wind) or one jaw stood over
  it with a whale-oil lamp in a vertebra's cup, as the coastal tower's. 8.9 to 9.7 m high, under the coastal tower,
  7,000 to 7,300 triangles. The guide's own stuff: the vertebra pier is the gate's, the deck and lamp the coastal
  tower's, the kelp hood the houses' roof. Laid one every 150 m or so along the landward line, counting the gates and
  towers, none within 40 m of a gate, a tower, a turret or a run's end, only where the line runs straight for 12 m and
  off the streets: Mawas 6 on its wall (4 gates, 2 coastal towers, 1,442 m of wall drawn in play). `unity/Builds/pictures/C87/` on the Mac.
- Nothing stands within 4 m of the wall inside or out; the play greens and open plots stay inside.

## Made to be entered (C59, the user: "let's do that now before we get too far on chalk buildings")

Every building is made to be entered or says why not (the rule: the `city-kind` skill, "A building is made to be
entered"). The guide is silent on insides but for the open buildings; where the recipe chose, it says so here.

- **The rib house:** its door a real opening in the baleen end, its leaf of baleen plates (below; a rye mat rolled up
  over its lintel before C62), a floor of trodden shingle and the kelp lining seen from inside; the end mats now reach the roof's
  underside, so no daylight shows round the arch from inside. Its back room under two low ribs (1.5 m) is a store, not
  entered. The loft has its "loft floor of rib slats" over the room, reached only by its outside ladder (not walked). The
  side-on house's door is under the kelp lifted on a short rib: the roof's lower courses are left out over the door and
  a short kelp hood with kelp cheeks closes the gap; its doors stand clear of its arches. **The double** always has a
  door to each household (the guide's "a door to each"): "one between them" is not drawn, as the shared middle row of
  ribs leaves no room under it.
- **The kelp hut:** kelp heaped in courses over six ribs, each bent once at head height, and then to a point (it was a
  solid cone: no one could stand in it; C59's heap stood upright to 2.3 m and then a low cap, and read as a barrel). C61:
  the heap leans in from its foot to the height of a head (1.95 m), where it is 1.27 m from its middle at most (a room a
  body can stand in, 0.83 m across), and from there runs as a steep cone to its point, 0.9 m over the old heap's top:
  3.3 m high (3.7 m the taller), a little higher than the guide's 2.8 to 3.2, as a point over a standing room needs; its rib tips
  cross above it. Its door at the heap's foot 1.9 m high, the heap's courses whole over the lintel; its porch's two
  little arches 2.15 m high so the door is walked under (1.4 m before), under a kelp mat humped over them to 1.6 m at
  its sides, so the porch reads low and its white legs are half hidden; a pair's porch two pairs of little arches under
  one flat mat with a ragged fringe hanging from its front. Since C64 every hut fills its plot (3.2 m across on a 4 m plot;
  2.6 to 3.2 by the seed before), its vertebra ring nearer its wall, so a household of three has a small hearth and two
  sleeping places; its houses differ by their form, height, hand and courses, not their size, and its rooms by their
  four layouts (C66: a fourth, the hearth by the door) and whether a couple rolls one mat or two laid apart. The
  owner has not ruled on the hut no longer varying in size. About 3,850 triangles a single hut
  (3,500 before C59, 5,300 after it): its ribs drawn as two straight bones each and its heap in two bands to the
  lintel and one over it.

- **The workshop:** entered from its open street end past its baleen bench (now 1.2 m long); a long workshop's room
  stops at its middle arch, which stands under the kelp too low to pass.
- **The bone carver:** its yard under the awning is open, its workroom entered from the yard by a real door; the
  workroom stands 2.8 to 3.1 m (2.5 to 2.9 before) and its middle rib 0.2 m under the kelp (0.45), so the room passes
  under it.
- **The oil seller, the baleen maker, the screen-house, the inn:** their doors real openings, the rib laid in a vault's
  front wall and the shingle banked at its foot left out across the door.
- **The screen-house and the inn (C61):** the rye mat behind the plates of their long walls runs up to the kelp roof's
  underside and that behind their end walls to the eave, and a rye mat fills each gable inside, from the eave up to the
  roof, so no sky shows from the room between the plates' ragged tops and the roof (strips of sky did before); from the
  street the mat shows over the shorter plates.
- **Dim inside (C61):** every face of a walled room's walls and roof turned into the room is drawn a shade darker (the
  floor's, 0.45 of its colour), as the sky does not light a room as it lights the street: the bone vaults' white walls
  read dim, and the room is lit by its door.
- **Open, with a room and no walls:** the rib hall, the market's aisle between its rows (entered from its open end),
  the try-works and the fishmonger (its sign moved over its counter, away from its way in).
- **Not entered:** the oil store and the bone store (stores, their doors kept shut), the kelp drying racks, the bone
  garden, the fish landing, the spine slip and the vertebra stair (in the open, no room).

## Its doors (C62, the owner: "We need doors on the houses that opens if you interact and it's unlocked"; proposed)

The guide is silent on doors; the leaves are made of what its walls are (`City/BoneDoors.cs`, `docs/design/studies/C62/`):

- **A house's, a shop's and the inn's leaf** is baleen plates edge to edge on a rib frame of two stiles and three
  rails, the plates' tops a little uneven as the ends' are, hung at one jamb and swinging in. In the rib house it hangs
  behind the end's rye mat and folds back flat against it; in a vault or a baleen wall at the wall's inner face. Where
  one leaf will not fold back clear (the side-on house under its hood, the carver's workroom, the oil seller's narrow
  vault) the doorway takes a pair, meeting in the middle or a little to one side.
- **The kelp hut's** is a rye mat lashed on a rib frame, as its porch's mat, a pair swinging **out** under its porch:
  the round hut has no room inside to swing one.
- **A store's** (the oil store, the bone store) is driftwood planks, bought as the yard's are, on two rib ledges and a
  brace, always barred.
- **Its signs:** a rope latch cord hung out on its street face by its free edge while it is unlocked, drawn in when its
  people sleep; a rib laid across the doorway outside in two rope loops when it is locked with nobody in.
- **When:** a home is unlocked while one of its people is in and awake, a shop while one works in it, the stores never
  (`Talk/CityDoors.cs`).

