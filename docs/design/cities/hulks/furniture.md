# The city of lashed hulks: its furniture

Describes: the thirteen furniture pieces in `City/HulkKit.cs` (the second list in `HulkKit.City`: each piece's kind,
plot size, what it is, where it stands and what hands do at it, and where one sits or lies: `buildings hulks`), the
likeness audit (`furniture`, C33), and the street furniture of an afloat plan in `CityLayouts.cs` (`plan.furniture`:
mooring piles every 20 m, `MooringEvery`, along the major walkways; a ladder down every hull; the counts from `city 1
hulks`). Why the pieces have their shapes, and what hands do at them, is proposed for the owner where the code says
nothing.

## How they sit, sleep, eat, store, light, cook and trade

Everything here was a ship's thing first and must stay put when the deck moves. They sleep in berths, two plank bunks
one over the other between four posts, each with its lee board so a sleeper stays in when the hulk works. They sit on
what also stores and on what a ship has to spare: a sea chest, a rope coil flaked down flat, a thwart on kegs. They eat
at a capstan, the one round thing on a ship too heavy to slide, its bars still in their holes. They light with a lantern
swung from a short yard on a post, never an open flame on the deck, and the glass is oiled sailcloth, which does not
break when a lantern swings into a frame. They cook in a ship's caboose: a fire on hearthstones in a tarred box of sand,
under a tarred hood on four posts, its pipe up through the deck above. They trade off hatch covers laid on kegs under a
scrap of sail. They catch rain in a funnel of sail over a cask lying in chocks. They pump the bilges by hand, two to a
pump, and hang fenders where two hulks grind together.

## Each piece

The size is the piece's plot from the kit, with its height from the audit for the common pieces; where is where the
kit's own buildings place it, or its own `stands`. The houses (the middling hull, the half-sunk hull) are shut, so the
berths and the rope coil stand in none yet.

| Piece | Kind | Made of | Size (m) | Where it stands | Sit or lie |
|---|---|---|---|---|---|
| hammock (the berths) | bed | four worn posts, two plank bunks, fresh lee boards, sailcloth mattresses | 2.2 x 0.9, 2.0 high | none yet | lie 2, the lower at 0.49 m, the upper at 1.44 m |
| sea chest | store | tarred plank, wider at its foot than its lid, a worn lid, rope beckets | 1.0 x 0.6, 0.5 high | the flagship, the inn, the chandlery, the salvage hull | sit 2, at 0.46 m |
| rope coil | seat | a hawser flaked down in a flat coil | 0.7 x 0.7, 0.3 high | none yet | sit 1, on the floor at 0.28 m |
| capstan table | table | a worn capstan drum, a round of planks, its fresh bars | 1.4 x 1.4, 0.8 high | the flagship, the inn | |
| lantern hook | lamp | a worn post, a short fresh yard, rope, an oiled sailcloth lantern | 1.0 x 0.4, 2.2 high | the flagship, the inn, the shop hulls | |
| net rack | its own | two worn posts and a bar, hung with rope net | 2.4 x 0.6 | along every hulk's rail and on the flagship's deck by the fish market (in the kit: the chandlery, the fish landing, the fish market, the small hull) | |
| hatch stall | stall | a worn hatch cover on two kegs, a fresh boom on one post, a scrap of sail | 2.0 x 1.2, 2.4 high | the flagship's deck, the great hull | |
| galley stove | hearth | a tarred box of sand, stone hearthstones, four worn posts, a tarred hood and pipe | 1.2 x 0.9, 2.4 high | the flagship | |
| thwart bench | seat | a fresh thwart on two worn kegs | 1.8 x 0.5, 0.5 high | the flagship | sit 2, at 0.45 m |
| water cask | water | a worn cask lying in chocks, two posts, a funnel of sail | 0.9 x 0.9, 1.9 high | the flagship, the great hull | |
| sign | sign | a tarred bitt, a fresh spar, a carved figurehead, rope, a tarred board with white letters | 1.4 x 0.6, 2.0 high | | |
| bilge pump | its own | a tarred barrel up through a worn deck plank, a worn rocking beam with a handle at each end | 2.4 x 0.6 | by every hulk's main hatch and amidships on the flagship | |
| fender bitts | its own | two tarred bitts, two rope lines, a great rope fender | 1.6 x 0.6 | at both ends of every boardwalk and along the flagship's sides | |

Every common piece is the hulks' own shape (C33): none of a kind reaches the likeness bound of 0.65 against another
city's piece of that kind. This city's closest is the sea chest, 0.61 from the cliff city's cleit; then the capstan
table, 0.60 from the white grid's palm table, and the hatch stall, 0.60 from the cliff city's egg stall.

## The signature pieces

No other city has these (the code's own pieces, each with where it stands and what hands do there):

- **The bilge pump.** A pump's barrel up through the deck with a long rocking beam across its head and a handle at each
  end: two must work it. Hands: take a handle with both hands while someone takes the other, and rock it. A hulk lying
  low with water at her scuppers is the sign she needs it.
- **The fender bitts.** Two bitts at a hull's edge with a great rope fender hung between them on two lines, where two
  hulks grind together. Hands: haul a line with both hands to raise or lower the fender to where the hulls touch, and
  make it fast on its bitt.
- **The net rack.** Two posts and a bar hung with net. Hands: pull a net down with both hands to mend or to take out;
  hang a wet one up to dry.

And the common pieces in shapes found nowhere else:

- **The capstan table.** A capstan that once hauled an anchor, a round of planks on it, its bars left in. Proposed: two
  hands turn the top (it still turns) to bring a dish round to the far side, and a game of the hulks is played on it,
  the board turned between players.
- **The hatch stall.** Proposed: by day a stall; at night, or when a storm's signs show, the hatch goes back on its hold
  and the kegs below. Two hands lift the cover; the stall is gone.
- **The berths.** Two high, each with its lee board: the sleeper stays in when the hulk rolls. (The kit still calls the
  piece "hammock"; the only hammock now is the giant's.)
- **The rope coil.** A seat on the floor, at 0.28 m, as the salt city sits on its cushions.
- **The water cask under its sail funnel.** Proposed: one hand takes the dipper.
- **The figurehead sign.** A carved figurehead from a wreck at the end of a slanting spar, so every sign is a ship's
  face.

## The street's own things

From the plan (Magoth, seed 1, `city 1 hulks`): 195 ladders (one down into each hull from its street, the flagship alone
without one), 12 mooring piles (tarred, driven in the shallows, lashed with rope; the only things in the city that do
not move), 15 lamp posts and the lantern masts (a stump mast with a yard of lanterns), 6 bollards on the quay, 6
benches, 12 stalls, 3 troughs and 1 well-head. The boardwalk spans and gangways are the streets themselves: hinged at
one end, resting free on the other.

## Signs

The city's mark is the knotted hawser: on the quay over the words of its name, and on the flagship alone. The city's
sign piece is a carved figurehead at the end of a spar run out slanting from a bitt, a tarred board with white letters
hung under the spar. The shop hulls' own hung signs still use the shared bracket (`KitBuildings.Sign`, C33 left the
shops' signs as they were): a carved figurehead on a fresh bracket. A shop's picture is its trade's (a sail, an anchor,
a knot, a fish, a lantern) and its words are the shop's name. The lettering (`HulkKit.City`): letters painted white on a
tarred board; the flagship's name carved across her stern. Street names are words alone at the street's ends (Nime
Street, Nerir Hakirur Gangway, Kakil Ring in Magoth); quarters are named but carry no sign: people say them.
