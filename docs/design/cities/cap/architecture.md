# The town in the caps: its architecture

Describes: the theme's `buildings`, `house`, `roof`, `colour`, `silhouette` in `CityThemes.cs` (the plan's types, by
name and plot size), `City/CapKit.cs` (the kit's types, as recipes, and the `buildings cap` tool's table), and
`city 4 caps` (the counts at Vidukin). The reasons and what visitors do are proposed.

## How they build and why

They do not build so much as move in. The giant cap already gives a roof 15 to 40 m up and a stem to lean on; the town
rings the stems with round houses and climbs up into the caps with a room (`caps.house`: "a round house ringed round a
stem under a cap, a room up in the cap"). Nothing is levelled (`caps.levels = false`): the caps stand where they grew, so
the town takes the ground as it is. Cap flesh is soft and light and catches fire, so walls are thick, round-cornered and
carved, the footing is tuff, and fire is kept in tuff (proposed reasons).

## Roof, wall, footing and silhouette

- **Roof:** the cap itself, a dome (`caps.roof`). Each house carries its own small dome of cap flesh overhanging like a
  mushroom's (the kit's `cap house`); the great building one vast dome.
- **Wall:** round-cornered carved cap flesh, a glow-moss strip by the door.
- **Footing:** a 0.4 m slab of soft tuff; the town meets the ground on stone, never on flesh.
- **Silhouette:** domes of red caps over the wood, rope bridges strung between them, the whole town glowing at dusk.
- **Colour:** red-brown caps, pale stems, a glow at dusk. **Mark:** the glowing cap.

## Its building types

Every building type of the plan (`CityThemes.cs`, plot sizes in metres) is raised from a kit recipe of its own name
(C36), each sized by default to the plan's plot; the kit adds the spore market (the market place), the cap tower and the
rope bridge, which the plan lays as places and streets.

| Recipe | Plot | Stands | What it is |
|---|---|---|---|
| cap house (House, 2 floors) | 6 x 6 | front; 5.8 x 5.8, 4.8 high | home: carved flesh walls on a tuff footing under a domed cap, a shelf-fungus balcony on some |
| root hut (PoorHouse) | 4 x 5 | front; 3.5 x 4.7, 3.9 high | the poor's home in the low roots: low walls of tuff rubble, one shelf-fungus slab of a roof leaning on a cap's root that arches over it |
| queen cap hall (Great, 3 floors) | 20 x 20 | open; 19.8 x 19.8, 15.5 high | the great building: a hall whose broad stem of tuff rises through its shelf roof to one vast domed cap over the town, glow moss up its walls (C122) |
| spore market (Market) | 16 x 16 | open; 15 x 15, 7 high | stalls round a ring under a canopy of caps on stalks |
| root slip (Shipyard) | 16 x 40 | the yard; 15.6 x 39.8, 9.6 high | where the ship is built: a tuff slip from the street to the water, her cradle, the boards and the fire under a cap dome, sheer legs of two stems (below) |
| spore mill (Works, noisy) | 8 x 10 | front; 7.5 x 9.3, 7.6 high | a low flesh mill house with a flat shelf roof, a tall tuff hopper tower behind with its hoist, gills drying on a rack down its side, the quern and a sieve outside |
| dye house (Works, smoky) | 8 x 10 | front; 7.6 x 9.4, 5.6 high | a yard walled in tuff with the vats open to the air, wet cloth hung high between two stalks, the dye fire in a tuff shed under a low cap at the back and its tuff flue |
| lantern works (Works) | 6 x 8 | front; 5.2 x 7.2, 4.6 high | a dark flesh house with lantern caps grown on its flat roof, glow-moss panes down its sides, trimmed caps hung on a rack by the door |
| lantern seller (Shop; a glowing cap) | 6 x 6 | open; 5.5 x 5.6, 6.3 high | a low shop under a flat shelf roof, one tall stalk carrying a great glowing lantern cap over it; lantern caps and a niche inside |
| dyer (Shop; a cloth) | 6 x 6 | open; 5.2 x 5.5, 5.3 high | dyed cloth drying on two tall frames on its flat tuff roof, a cloth awning on two poles over the door; a counter and niches inside |
| flour seller (Shop; a loaf) | 6 x 6 | open; 5.5 x 5.6, 5 high | a beehive of puffball-pale flesh with a tuff oven built out at its side and a tuff flue; the quern, the sieve and a table inside |
| eel seller (Shop; an eel) | 6 x 6 | open; 5.5 x 5.5, 3.5 high | a low stall-fronted shop under a lean shelf-fungus roof, a tuff tank of live eels and smoked eels on a rail outside |
| inn (Shop, 2 floors; a cup) | 8 x 8 | open; 7.7 x 7.8, 9 high | a room about a tuff stem with the sleeping room up in a wide cap over it, the stem going on up to a small cap of its own, a stair outside to the cap; tables, a pouffe, a bench and the tuff stove inside |
| spore store (Store, 2 floors) | 10 x 16 | front; 9.5 x 15.4, 6.8 high | a long store of tuff under a tuff barrel vault on three ribs, cool and dark so the spores keep; an arched door, a loft hatch and its hoist, sacks by the door |
| rot garden (Sacred) | 24 x 24 | ground; 21.9 x 22.8, 2.5 high | the sacred ground (below) |
| fish landing (Works) | 6 x 12 | front, wading; 5.8 x 11.9, 2.7 high | a shelf-fungus jetty on tuff posts out into the water, eel traps and a gutting bench under a lean roof at its street end |
| cap tower (Works) | 5 x 5 | front; 4.5 x 4.5, 12.8 high | a tall stem of tuff and flesh to a cap high in the canopy, where the bridges start |
| rope bridge (Street) | 14 x 2 | a way; 13.6 x 1.4, 7.2 high | a rope bridge of shelf-fungus boards between two caps |

No two of them are alike in shape past 0.71 (`KitLikeness`; the likeliest, the lantern works and the dyer, both a flat
roof with something standing on it).

At Vidukin (`city 4 caps`): 117 cap houses, 41 root huts, one each of the queen cap hall, spore mill, lantern works,
lantern seller, dyer, flour seller, eel seller, inn and rot garden; 167 buildings, 6 with insides (counted before C32 gave
the town its root slip, spore store and fish landing).

## The core buildings

**The queen cap hall (the great building).** One vast domed cap on a stem of tuff, glow moss up its walls, on the best
ground in sight of the sea (at Vidukin 29 m up, seeing open sea on all 16 bearings). Proposed: it is the oldest cap in
the wood and the people say it was the first; under it they meet, settle quarrels and keep the count of the rings. Its
inside is lit by its own walls. A visitor stands under the dome and looks up; at dusk the walls brighten from the floor
upwards before the street does.

**The spore market.** Stalls in a ring under a canopy of caps on stalks, each a parasol stall (a shelf-fungus counter
under a small cap). It lies where the major roads meet, 122 m from the quay at Vidukin, inside the Ring. Here a crew sells
and buys lantern caps, dye and spore flour (the biome's goods). The market's well-head is a tuff basin catching the drip
from the caps (proposed: the plan's well-head drawn as the kit's basin).

**The root slip (the yard).** Where the ship is ordered and built, among the low roots by the water. A slip of tuff slabs
runs from the street (the gate, under a cap root arching over it) to the water at the far end, two shelf-fungus ways on
it. She lies on it on her keel blocks of tuff, bow to the water, propped by five shelf-fungus shores a side standing
outside her beam, in a room of 7 m by 6.1 m by 28 m kept clear for her (`KitRecipe.ShipOn`) and centred across the plot.
Over her stand sheer legs of two cap stems, 9.6 m high, a beam across them above her rail and a tackle down. At the
street end, under a cap dome on four stems, are the yard's stores: boards of shelf fungus stacked, cut blocks of cap flesh
and coiled rope; and the fire, kept in stone because the flesh burns: a tuff stove behind a tuff wall. Proposed: the
boards are the shelf fungus's own (the giant cap is no timber), the rest bought.

**The cap tower.** Laid by the plan where many streets see no landmark (C122). The town's tall work, a 12.8 m stem of tuff and flesh up to a cap where the bridges start; proposed:
it is where bridges are mended and new bridges begun, and where a crew climbs to reach the high town.

**The rot garden (the sacred ground).** The tuff basin stands at its gate on the street side, the drip of the caps caught in
it. Inside, a ring of tuff stones; within it a ring of twelve young caps of different heights; within that four beds of
lilac sand, each with a fallen cap laid on it to rot, and at the heart an old cap on its stump, with four glow posts.
Proposed: the town lays its fallen caps here to rot back into the wood, and the ring keepers count the new caps that
come up round them; it is where the night of a new ring is kept.

**The inn.** Two floors by the quay (`Polith's inn` at Vidukin, a cup on its sign). Proposed: beds are cap beds, hollows
in flesh blocks lined with puffball down; the room upstairs is in the cap itself, round and windowless but for the glow.

**The shops.** The dyer (a cloth on the sign), the flour seller (a loaf), the lantern seller (a glowing cap), the eel
seller (an eel). Each is its own shape: the lantern seller's one tall glowing cap over a flat roof, the dyer's cloth
drying on its roof, the flour seller's beehive and its oven, the eel seller's lean roof and tank. Each has an inside a
visitor can walk into.

## Open plots and the play green (C50; proposed, not yet ruled)

Where a city has room for more houses than it needs, up to about one house plot in eight along a street is left unbuilt
(more toward the edge, fewest on the main street, never a whole street front), and each residential quarter of about
sixty homes has one play green of three or four house plots (`CityOpen`, `docs/design/studies/C50/`): its open plots are
spawn beds, spore drying floors, puffball patches, stone fire pits clear of the flesh and boats drawn up; its play green
is bare (the guide names no play things: proposed, puffball seats to bounce on and a ring of shelf fungus steps).
