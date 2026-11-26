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

The plan (`CityThemes.cs`, plot sizes in metres) and the kit (`CapKit.cs`, plot and footprint) do not yet use the same
names for all of them (an open question). Both lists, side by side:

| In the plan | Plot | In the kit | Plot, footprint | What it is for and its shape | Open or a front |
|---|---|---|---|---|---|
| cap house (House, 2 floors) | 6 x 6 | cap house | 6 x 8; 5.8 x 7.4, 4.8 high | home: carved flesh walls on tuff under a domed cap, a shelf-fungus balcony on some | front |
| root hut (PoorHouse) | 4 x 5 | (none yet) | | the poor's home in the low roots | front |
| queen cap hall (Great, 3 floors) | 20 x 20 | queen cap hall | 20 x 20; 19.8 x 19.8, 10.5 high | the great building: one vast domed cap on a stem of tuff, glow moss up its walls | open |
| (the market is a place) | | spore market | 16 x 16; 15 x 15, 7 high | stalls round a ring under a canopy of caps on stalks | open |
| spore mill (Works) | 8 x 10 | spore mill (a shop) | 7 x 8; 6.8 x 7.4, 4.6 high | spore flour ground between tuff stones and baked: quern, stove, counter | open in the kit |
| dye house (Works, smoky) | 8 x 10 | dye works (a shop) | 7 x 9; 6.8 x 8.3, 4.6 high | vats of purple dye under a cap roof, cloth hung across the front | open in the kit |
| lantern works (Works) | 6 x 8 | (none yet) | | where lantern caps are trimmed and hung | front |
| lantern seller (Shop; sign a glowing cap) | 6 x 6 | (none yet) | | lantern caps sold | open |
| dyer (Shop; sign a cloth) | 6 x 6 | dye works | | dyed cloth sold | open |
| flour seller (Shop; sign a loaf) | 6 x 6 | spore mill | | spore flour and its bread | open |
| eel seller (Shop; sign an eel) | 6 x 6 | (none yet) | | the blind eel, the sea's one fish | open |
| inn (Shop, 2 floors; sign a cup) | 8 x 8 | (none yet) | | beds and food by the quay | open |
| spore store (Store, 2 floors, added) | 10 x 16 | root cellar (Work) | 5 x 6; 4.2 x 5.2, 2.7 high | a tuff arch into the low roots, the store cool and dark | front |
| rot garden (Sacred, added) | 24 x 24 | (none yet) | | the sacred ground | open ground |
| fish landing (Works, added to every city) | 6 x 12 | (none yet) | | where eels come ashore | front |
| (none) | | cap tower (Work) | 5 x 5; 4.5 x 4.5, 12.8 high | a tall stem of tuff and flesh to a cap high in the canopy, where the bridges start | front |
| (a street) | | rope bridge (Street) | 14 x 2; 13.6 x 1.4, 7.2 high | a rope bridge of shelf-fungus boards between two caps | a way |

At Vidukin (`city 4 caps`): 117 cap houses, 41 root huts, one each of the queen cap hall, spore mill, lantern works,
lantern seller, dyer, flour seller, eel seller, inn and rot garden; 167 buildings, 6 with insides. No shipyard: the
theme has none (`caps.shipyard = false`).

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

**The yard's stand-in: the cap tower.** The town builds no ships. Its tall work is the cap tower, a 12.8 m stem of tuff
and flesh up to a cap where the bridges start; proposed: it is where bridges are mended and new bridges begun, and where
a crew climbs to reach the high town.

**The inn.** Two floors by the quay (`Polith's inn` at Vidukin, a cup on its sign). Proposed: beds are cap beds, hollows
in flesh blocks lined with puffball down; the room upstairs is in the cap itself, round and windowless but for the glow.

**The shops.** The dyer (a cloth on the sign), the flour seller (a loaf), the lantern seller (a glowing cap), the eel
seller (an eel). The dye works' front is hung with wet purple cloth; the mill's front shows the quern turning and the
stove's flue. Each has an inside a visitor can walk into.
