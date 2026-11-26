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
- Meeting the water: the city has no waterfront plots (0% on seed 1); the sea is met only by the floating pontoon quay on
  the lee flank, which moves with the giant (`IslandShape.floats`, `FloatingQuay`).
- Silhouette: a low grey hump fringed with glinting roofs, the brow house the one long shape on top.

## Its building types

Two lists hold the giant's buildings today: the plan's (`giant.buildings` in `CityThemes.cs`, what `CityLayouts` lays) and
the kit's (`GiantKit.cs`, what is drawn). Their names and sizes do not all agree yet ([open-questions.md](open-questions.md)).

The plan's, with the counts laid on seed 1's Per:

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
| fish landing | works (water) | 6 x 12 | front | 0 |

The kit's, as drawn (plot, footprint, height):

| Type | Role | Plot (m) | Footprint and height (m) | What it is |
|---|---|---|---|---|
| girth house | house | 4 x 7 | 3.9 x 5.9, 3.5 high | a frame of thicket poles on barnacle pads, weed walls, a scale roof curved like a shell, lashed to the girth at four points |
| brow house | great, open | 20 x 12 | 19.9 x 11.7, 5.8 high | a long lashed hall across the brow, its floor the giant's hide, a window of scales over the eye |
| barnacle market | market, open | 14 x 10 | 13.6 x 8.2, 3.2 high | stalls hung from a girth round the blowhole well, packed up before the giant turns |
| scale smith | shop, open | 6 x 8 | 5.7 x 7.8, 3.6 high | shed scales trimmed and drilled into armour for hulls: a hung bench, scales racked |
| well-house | shop, open | 8 x 8 | 7.4 x 7.5, 4.3 high | a ring of lashed frames round the blowhole pool, a spout-guard of scales overhead |
| pontoon quay | work | 6 x 16 | 5.4 x 15.6, 1.2 high | decking on lashed logs moored along the lee flank, moving with the giant |
| curing racks | work | 4 x 8 | 3.9 x 7.8, 2.2 high | scales hung to dry from lashed poles, flashing in the sun |
| goat pen | work | 6 x 6 | 5.8 x 5.8, 1.1 high | weed hurdles lashed to thicket stakes set in barnacle pads |

## The core buildings

**The brow house** (the great building). A long lashed hall across the giant's brow, its floor the hide itself, warm
underfoot, and over the eye a window of scales. On Per it stands 21 m up and sees the open sea on 12 of 16 bearings, more
than any other city's great building on seed 1. Its sign is the mark alone, the lashing knot. Proposed: here the riders
keep the watch on the eye; here the city's ropes are counted and its girths given out; a visitor comes to ask leave to
stay, sits on the hide with the elders and waits for the hour with them.

**The barnacle market.** Hung stalls round the blowhole well in the market quarter (Tosel Well on Per), 100 m from the
quay. Every stall is a board hung from a pole between two lashed tripods, "folded in a breath". A visitor buys and sells
across the board with two hands; at the giant's hour the whole market folds and is gone in a few breaths.

**The yard's stand-in: the scale smith and the rope maker.** The giant's city has no shipyard (`shipyard = false`): no
slip can be laid on a living back. In its place the scale smith trims and drills shed scale into armour for hulls and the
rope maker makes the girths' rope. Proposed: a crew brings its boat to the pontoon and has scale lashed along her
waterline here; a new ship is never ordered here.

**The inn** (sign: a cup; Zeli's inn on Per). An open girth building of 6 by 10 m. Proposed inside: hammocks slung in
rows, hanging tables, a fire basket, water skins, and a girth post at every hammock to hold to at the hour.

**The shops.** The scale seller, the pearl seller, the rope maker and the fishmonger, each 4 by 7 m with its front open
on the girth and a barnacle pearl hung over a knotted-cord board. Small, because every shop must ride a turn.

**The well-house.** The blowhole pool is the city's water: rain and spray held in the giant's blowhole, a ring of lashed
frames round it and a spout-guard of scales overhead for the dawn spout.
