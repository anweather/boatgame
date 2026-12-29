# The town in the caps: its furniture

Describes: the thirteen furniture pieces in `City/CapKit.cs` (the second list in `CapKit.City`: each piece's kind, plot
size, what it is, where it stands and what hands do at it, and where one sits or lies: the `buildings cap` tool's
table), the likeness audit (`furniture`, C33), and the street furniture in `CityLayouts.cs` (`plan.furniture`; the
counts from `city 4 caps`). Why the pieces have their shapes is proposed where the code says nothing.

## How they sit, sleep, eat, store, light, cook and trade

Everything they own is grown, carved or hollowed from the wood: soft, round and light. Nothing has a leg cut square,
because nothing is timber. They sit low on springy dried puffballs and on shelves grown out from tuff blocks; they sleep
in a pod, half a young cap hollowed into a bowl and laid on two tuff chocks, lined with puffball down under a dyed
cover; they eat off a mushroom cut flat; they keep things in tuff hollowed into shelves, stone so the damp and the
spores stay out; they light their rooms with living things, three lantern caps of different heights grown from one tuff
base, and their streets with moss lamps that must be fed. A flame in a house of cork-light flesh is the thing they fear
most, so the one fire, the stove, is a tuff bowl on three stubs under a tuff hood and flue that keeps the sparks off the
caps. They grind spore flour in a quern and sift it through a cloth on a sieve, and they trade under small caps of their
own (the reasons proposed, from the materials).

## Each piece

The size is the piece's plot from the kit, with its height from the audit for the common pieces; where is where the
kit's own buildings place it, or its own `stands`. A cap house is shut (it has no inside), so the bed stands in none
yet.

| Piece | Kind | Size (m) | Made of | Shape and use | Where | Sit or lie |
|---|---|---|---|---|---|---|
| puffball pouffe | seat | 0.6 x 0.6, 0.4 high | a dried puffball | a springy dome to sit on | in a ring of eight round the queen cap hall's stem; the dyer, the inn | sit 1, a seat at 0.42 m |
| shelf bench | seat | 1.6 x 0.6, 1.0 high | shelf fungus on a tuff block | a shelf grown out from a tuff block as a seat | along the queen cap hall's two side walls; the lantern seller, the eel seller, the inn | sit 2, a seat at 0.48 m |
| cap bed | bed | 2.0 x 1.2, 0.6 high | cap flesh, tuff chocks, puffball down, a dyed cover | a pod: half a young cap hollowed into a bowl on two tuff chocks | none yet | lie 1, at 0.62 m |
| mushroom table | table | 1.0 x 1.0, 0.8 high | a stem with its cap | the cap cut flat | the dyer, the flour seller, the eel seller, the inn | |
| tuff niche | store | 1.0 x 0.5, 1.6 high | soft tuff | a block hollowed into two shelves, a lantern cap's glow inside | the lantern seller, the dyer, the eel seller | |
| lantern cap | lamp | 0.6 x 0.6, 1.6 high | lantern caps on shelf-fungus stalks, a tuff base | three glowing caps of different heights grown from one base | the queen cap hall's back corners, the lantern seller's | |
| tuff stove | hearth | 1.2 x 1.0, 2.6 high | soft tuff | a tuff bowl brazier on three stubs under a tuff hood and flue | the queen cap hall, the inn, and the root slip's fire | |
| parasol stall | stall | 2.0 x 2.4, 2.6 high | shelf fungus on two tuff blocks, a small cap on its stalk | the market's counter under a cap | in a ring in the spore market | |
| lantern stalk | its own | 0.6 x 0.6 | a bent stalk with a lantern cap hung from its tip | the street's lamp: **amber leads at night, as in the town made by hand** (the user loves that one; #1794, 28 December 2026) | along the streets, round the market, at every bridge's head | |
| glow post | its own | 0.5 x 0.5 | a stalk, a shelf-fungus cage of glow moss, a cup of spore mash | the moss lamp that must be fed | along the rope bridges' heads and round the market, a lamp to a stair | |
| tuff basin | water | 1.0 x 1.0, 0.9 high | soft tuff | a basin on its stem under a cap's drip edge, where the drip is caught | the spore market; at the rot garden's gate, its marker | |
| quern | its own | 0.8 x 0.8 | two tuff stones on a stand, a shelf-fungus peg | for grinding spore flour | in the bakehouse and in every cap house's lower room (in the kit: outside the spore mill, in the flour seller) | |
| sign | sign | 0.7 x 0.5, 2.1 high | cap flesh, a shelf-fungus board, a puffball loaf | a little cap on its stalk, a round glow-lettered board ringing the stalk, a loaf hung under the cap's edge | | |
| spore sieve | its own | 1.2 x 1.0 | a dyed cloth on a shelf-fungus frame on four legs over a tuff basin | a cap's gills shaken over it, the spores sifting through for flour | in the bakehouse and under the great cap's gills in the market (in the kit: the spore mill, the flour seller) | |

Every common piece is the caps' own shape (C33): none of a kind reaches the likeness bound of 0.65 against another
city's piece of that kind. This city's closest is the tuff niche, 0.59 from the cliff city's cleit; the next the shelf
bench, 0.56 from the cliff city's basalt seat.

## The signature pieces

No other city has these (the code's own pieces, each with where it stands and what hands do there):

- **The glow post, the moss lamp that must be fed.** A stalk carrying a shelf-fungus cage of glow moss, with a cup of
  spore mash on a peg below it. Hands: pour a handful of spore mash into its cup. An unfed lamp dims over three nights:
  the sign of a street gone empty.
- **The quern.** Two tuff stones on a stand. Hands: turn the top stone by its peg with one hand and feed it spores with
  the other.
- **The spore sieve.** A dyed cloth stretched on a shelf-fungus frame on four legs over a tuff basin. Hands: hold a cut
  gill over it in both hands and shake; scoop the flour from the basin with a hand.

And the common pieces in shapes found nowhere else:

- **The puffball pouffe.** A seat that gives: you sit and it sinks. Proposed: a hand can pick one up (it weighs next to
  nothing) and carry it to where you want to sit, the one seat in the world you take with you.
- **The cap bed, the pod.** A bowl of cap flesh on two chocks, down in it, a purple cover over: you lie in it rather
  than on it. Proposed: lying in it passes the night (the owner's wish for sitting and sleeping to pass time, L16).
- **The lantern cap.** Three living lights grown from one base. Proposed: a hand picks one and carries it as a lamp; it
  fades over hours of play as the good spoils (180 minutes in `Goods.cs`), so a lamp from here is a lamp for a night or
  two, not for ever.
- **The mushroom table.** A small cap on its stem, cut flat: the table is the same shape as the town.

## The street's own things

At Vidukin (`city 4 caps`): 45 lamp posts and 19 benches along the major roads (a lamp every 25 m, a bench every 60 m),
12 market stalls, one well-head in the market, 3 troughs, 6 bollards at the quay, and the theme's own: **80 lanterns**,
one at each end of every rope bridge. Drawn from the kit (proposed match): the lamp posts and the bridge lanterns as
glow posts (the kit stands them at the bridges' heads and round the market), the benches as shelf benches, the stalls as
parasol stalls, the well-head and troughs as tuff basins under the drip.

## Signs

The city's sign piece is a little cap on its stalk with a round glow-lettered board ringing the stalk and a loaf hung
under the cap's edge. The shops' own hung signs in the building recipes still use the shared bracket
(`KitBuildings.Sign`, C33 left them as they were): a shelf-fungus bracket with the shop's thing hung from it (each
shop's picture is its trade's: a loaf for the flour seller, a cloth for the dyer, a glowing cap for the lantern seller,
an eel for the eel seller, a cup for the inn), over a board with its name. The lettering: letters painted in glow moss on a shelf-fungus board,
shining at night (`CapKit.City`). The quay carries the glowing cap and the town's name ("Vidukin"); a named street's two
ends carry its name only (Tawa Street, Rigo Ring, Zeli Road); the queen cap hall carries the mark only. Quarters are
named but carry no sign: people say them.
