# The city on the giant's back: its architecture

Describes: `giant.buildings`, `house`, `roof`, `colour`, `mark`, `silhouette`, `levels`, `floats`, `uncut` and `shipyard`
in `CityThemes.cs`; the kit's recipes in `City/GiantKit.cs` and the `buildings giant` tool; the `city 1 1` counts for Per.

## How they build and why

Nothing may be cut, dug or driven into the giant, so nothing is built *on* it in the ordinary way: everything is lashed.
A house is "a small house of poles and woven panels lashed to a rope at four points" (the theme's house). The ropes are
the girths, great ropes laid across the back from flank to flank every 20 m; a house hangs its weight on the girth and
stands its posts on barnacle pads, so when the back moves the house moves with the rope instead of tearing. Houses are
small and light because they must ride a turn. No building has a second floor.

Proposed reason for the rest: the riders build to be taken down. A whole house can be unlashed, carried and lashed again
along another girth in a day, and the riders say a city that cannot move is a city that will be thrown off.

## Roof, wall, footing and silhouette

- Roof: "curved shell-shingle", shed scales laid like the giant's own, curved so rain and spout-water run off to the
  flanks.
- Wall: woven weed panels in a frame of thicket poles.
- Footing: a barnacle pad under every post. Nothing touches the bare hide but a pad and a rope.
- Meeting the water: the city has no waterfront plots (0% on seed 1); the sea is met only by the floating pontoon on
  the lee flank, which moves with the giant (`IslandShape.floats`, `FloatingQuay`; the kit's `floating pontoon`).
- Silhouette: a low grey hump fringed with glinting roofs, the brow house the one long shape on top with its watch mast over it.

## Its building types

The plan's types (`giant.buildings` in `CityThemes.cs`, what `CityLayouts` lays), with the counts laid on seed 1's Per:

| Type | Role | Size (m) | Open or a front | On Per |
|---|---|---|---|---|
| girth house | house | 4 x 7 | front | 214 |
| flank hut | the poor's house | 3.5 x 5 | front | 73 |
| brow house | the great building | 10 x 30 | open | 1 |
| blowhole well-house | works | 10 x 10 | front | 1 |
| scale-curing racks | works (smoky) | 3 x 12 | front | 0 |
| goat pen | works (smoky) | 8 x 8 | front | 0 |
| scale seller | shop (sign: a scale) | 4 x 7 | open | 1 |
| pearl seller | shop (sign: a pearl) | 4 x 7 | open | 1 |
| rope maker | shop (sign: a knot) | 4 x 7 | open | 1 |
| fishmonger | shop (sign: a fish) | 4 x 7 | open | 1 |
| inn | shop (sign: a cup) | 6 x 10 | open | 1 |
| pontoon store | the store | 10 x 16, two floors | front | 0 |
| sea-burial stair | sacred ground | 24 x 24 | | 0 |

None by design but the fish landing (the catch is landed on the pontoon). The yard is the floating pontoon (C37), laid by
the plan on the floating quay.

### The kit recipes

Every plan type is raised from a recipe of its own name in `GiantKit.cs` (C36), none borrowed and none merged; the kit
has three more of its own, the barnacle market, the scale smith and the floating pontoon. Each recipe's own size is its
plot; the footprint and height are as drawn (`buildings giant`). No two are alike in shape past 0.71 (the scale smith and
the scale seller; `KitLikeness`, bound 0.8).

| Recipe | Plot (m) | Stands | What it is |
|---|---|---|---|
| girth house | 4 x 7 | 3.9 x 5.9, 3.5 high | a frame of thicket poles on barnacle pads, weed walls, a scale roof curved like a shell, lashed to the girth at four points |
| flank hut | 3.5 x 5 | 3.5 x 4.8, 2.2 high | a lean-to on the wet flank: two tall poles at the girth and two short ones downhill, a roof of weed mat sloping to the hide, a few old scales patched on |
| brow house | 10 x 30 | 9.8 x 29.7, 6.0 high, its watch mast 15.2 (C122) | the great building: a long lashed hall down the brow, its floor the hide, hammocks in rows along both walls, the hearth and tables at the front, the turning drum and a lashing frame outside its door, a window of scales over the eye |
| barnacle market | 14 x 10 | 13.6 x 8.2, 3.2 high | stalls hung from a girth round the blowhole well, packed up before the giant turns |
| scale smith | 6 x 8 | 5.7 x 7.8, 3.6 high | where shed scales are trimmed and drilled into armour for hulls: a hung bench, scales racked |
| scale seller | 4 x 7 | 3.8 x 6.8, 3.1 high | a yard before a low shed: two A-frame racks of shed scales leant either side of the walk in, the shell roof ridged across the plot over the counter |
| pearl seller | 4 x 7 | 3.9 x 5.5, 3.4 high | a round booth of six poles under a dome of scale, strings of pearls hung in its mouth, a cargo net of shell behind |
| rope maker | 4 x 7 | 3.8 x 6.8, 1.9 high | a short rope walk lower than a rider: strands stretched between a twisting frame and its posts, a weed cover sloping over the coils at the back |
| fishmonger | 4 x 7 | 3.9 x 5.9, 3.1 high | a high weed awning on four tall poles, open all round, fish hung from its front beam over a hung counter |
| inn | 6 x 10 | 5.9 x 9.7, 4.7 high | a lashed hall behind a porch under a weed lean-to; inside a row of hammocks across one side with a girth post at each, a fire basket, a hanging table and a sling seat on the other |
| blowhole well-house | 10 x 10 | 9.4 x 9.4, 4.3 high | a ring of lashed frames round the blowhole pool, a spout-guard of scales overhead |
| scale-curing racks | 3 x 12 | 2.8 x 10.2, 2.2 high | scales hung to dry from lashed poles, flashing in the sun |
| goat pen | 8 x 8 | 7.8 x 7.8, 1.1 high | weed hurdles lashed to thicket stakes set in barnacle pads |
| pontoon store | 10 x 16 | 9.0 x 15.6, 4.2 high | a long ridge tent of weed mat on thicket A-frames, its eaves near the hide, cargo nets along both sides under a loft hung from the ridge (its second floor), a lashing frame at its door |
| sea-burial stair | 24 x 24 | 15.6 x 23.5, 4.2 high | two girth posts at its head (its gate), a pole stair lashed flat down the flank to a giving-off platform and the frame the dead are lowered from, lines of knotted cords either side, a knot for each one given to the sea, pearl lamps along it |
| floating pontoon | 16 x 40 | 15.4 x 39.6, 7.5 high | the quay and the mending berth: two arms of log decking moored off the lee flank, joined at their head, she lying between them under a lifting gantry; scale, rope, spars and weed for her seams stowed on the arms |

## The core buildings

**The brow house** (the great building). Over its roof stands the watch mast (C122, proposed): four thicket poles lashed to
the posts of its side walls, never to the hide, leaning together under a hood of scales 15 m up, with a weed-walled nest
for the one who watches the eye; it is what a visitor steers by along the girths, and it is unlashed before a turn. A long lashed hall across the giant's brow, its floor the hide itself, warm
underfoot, and over the eye a window of scales. On Per it stands 21 m up and sees the open sea on 12 of 16 bearings, more
than any other city's great building on seed 1. Its sign is the mark alone, the lashing knot. Proposed: here the riders
keep the watch on the eye; here the city's ropes are counted and its girths given out; a visitor comes to ask leave to
stay, sits on the hide with the elders and waits for the hour with them.

**The barnacle market.** Hung stalls round the blowhole well in the market quarter (Tosel Well on Per), 100 m from the
quay. Every stall is a board hung from a pole between two lashed tripods, "folded in a breath". A visitor buys and sells
across the board with two hands; at the giant's hour the whole market folds and is gone in a few breaths.

**The floating pontoon: the giant's yard** (the kit's `BuildingRole.Shipyard` recipe, a type of the plan since C37,
laid on the floating quay). Nothing is built or cut on the giant, so the ship is laid down, built and mended alongside
the pontoon off the lee flank, never on the giant (the user's answer of 2026-11-26: the giant is one of the seven
shipbuilding cities). Two arms of thicket-log decking, each a raft of lashed logs under planks, run out from a
head deck at the street end (its door), and she lies on the water between them in her room: 7.4 m across, 6.4 m from her
keel's foot up, 35.3 m long on the 16 x 40 m plot (more on a bigger plot), centred across it, with nothing in it. A gantry of
two tall poles on the arms carries a beam 1 m over her rail. On the arms: bundles of spars lashed down, coils of rope, cargo
nets of weed for her seams, a stack of shed scales and a rack of drilled scales for armouring her waterline, a lashing
frame on the head deck, fenders of barnacle baskets along the inner edges and mooring posts along the outer. The scale
smith trims the scale and the rope maker makes the rope. Proposed: a crew brings its boat here and has scale lashed
along her waterline; a new ship is never ordered here.

**The inn** (sign: a cup; Zeli's inn on Per). An open girth building of 6 by 10 m behind a porch. Inside: hammocks slung in
a row across one side and a girth post at every hammock to hold to at the hour; a fire basket, a hanging table, a sling
seat and a pearl lamp on the other.

**The shops.** The scale seller, the pearl seller, the rope maker and the fishmonger, each 4 by 7 m and open on the
girth, each its own shape for its trade: the scale seller's racked yard and low shed, the pearl seller's round booth under
a dome of scale, the rope maker's low walk, the fishmonger's high awning. Each hangs its thing (a scale, a pearl, a knot, a
fish) over a knotted-cord board. Small, because every shop must ride a turn.

**The blowhole well-house.** The blowhole pool is the city's water: rain and spray held in the giant's blowhole, a ring of lashed
frames round it and a spout-guard of scales overhead for the dawn spout.

**The pontoon store.** A long ridge tent of weed mat on thicket A-frames by the pontoon, its eaves near the hide so a turn
cannot lift it; the riders' goods heaped in cargo nets along both sides and more on a loft of poles hung from the ridge
(the store's second floor), and a lashing frame at its door.

**The sea-burial stair** (the sacred ground). The riders give their dead to the sea, never to the hide, and nothing is cut
into the giant, so the stair is poles lashed flat on pads down the flank, its head marked by two girth posts (its gate,
the street side), pearl lamps along it, and at its foot a giving-off platform with the frame the dead are lowered from on a
rope. Either side run lines of knotted cords on posts, a knot tied for each one given to the sea.

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
weed meadows, goat tethers, net-mending grounds and lashing grounds for loose gear; its play green is bare (the guide
names no play things: proposed, a slung net to bounce in and a lashed tripod swing that swings level with the back).
