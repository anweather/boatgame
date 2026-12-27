# The town in the caps: its materials

Describes: `caps.own` in `CityThemes.cs` (walls and frames of giant cap, roofs of its skin, panels of puffball,
footings of soft tuff), the `cap.*` city looks in `City/CityLooks.cs` (each named for a `fungus` entry and painted as one of the kit's
looks), the colours in `Natures.cs` (`Tone`, `Good`, the stones' colours) and `Biomes.cs`. Colours are the code's linear
red, green, blue; the words beside them are a reading of those numbers. How each is worked, and what it lacks, is proposed.

## Its materials

| Material | Biome entry | Kit look it is painted as | Colour | Used for |
|---|---|---|---|---|
| cap flesh (`cap.capflesh`) | giant cap (plant) | Earth | 0.80, 0.70, 0.58: pale buff | walls and frames: carved house walls, stems, posts |
| cap skin (`cap.capskin`) | giant cap skin (made: the cap's rind) | Earth | 0.44, 0.275, 0.205: red-brown | roofs: the domes, the queen cap, the plain houses' roofs, the market stalls' caps |
| young skin (`cap.youngskin`) | young cap skin (made) | Earth | 0.38, 0.23, 0.17: dark red-brown | the same, one roof in four by its age |
| old skin (`cap.oldskin`) | old cap skin (made) | Earth | 0.49, 0.325, 0.25: faded red-brown | the same, one roof in four by its age |
| shelf fungus (`cap.shelf`) | shelf fungus (plant) | FreshPlank | 0.63, 0.45, 0.27: tan | boards: bridge decks, balconies, benches, counters, brackets |
| puffball (`cap.puffball`) | puffball (plant) | Cloth | 0.85, 0.79, 0.67: cream | panels, the pouffe, the down in a bed |
| glow moss (`cap.glowmoss`) | glow moss (plant) | Mat | 0.56, 0.86, 0.61: pale green | the light: strips by doors, up the hall's walls, in the glow posts' jars, the signs' letters |
| soft tuff (`cap.tuff`) | soft tuff (stone) | Stone | 0.62, 0.56, 0.50: grey-fawn | footings, stoves, basins, querns, niches, the queen cap's stem, the cellar's arch |
| lilac sand (`cap.lilac`) | lilac sand (stone, the beach) | Earth | 0.72, 0.64, 0.72: lilac | floors and paths near the shore |
| dye (`cap.dye`) | dye (a good) | Cloth | 0.47, 0.25, 0.53: purple | covers, the cloth hung in the dye house's yard and on the dyer's roof |
| lantern cap (`cap.lantern`) | lantern cap (a good) | Shell | 0.93, 0.71, 0.37: warm amber | the hung lamps |

The town's ground colours (`Biomes.cs`): cap forest 0.62, 0.30, 0.26 (the red-brown of the wood), spore moss
0.52, 0.46, 0.30, puffball hills 0.86, 0.80, 0.70, rotten rock 0.36, 0.30, 0.30, milky pool 0.70, 0.72, 0.66.

## How it is worked (proposed)

- **Cap flesh** is light as cork (the field guide's word): it is carved, not cut, with a blade or a scoop, and it is never
  burned near; stoves are tuff boxes set away from flesh walls (the kit's `tuff stove`: "away from the flesh walls").
- **Cap skin** is the cap's own red-brown rind, left on when a cap becomes a roof; the flesh under it is what the walls are carved
  from. It pales as it ages (`KitVariant.age`: four ages, three tones).
- **Shelf fungus** is grown, not felled: a shelf is coaxed out from a tuff block or a stem until it is a bench or a board,
  then cut free when it is wanted elsewhere. It is also the town's tinder, so it is kept dry.
- **Puffball** is picked ripe, its spore dust shaken out for flour, and its skin dried springy.
- **Glow moss** is scraped into jars and smeared up walls; it is alive and keeps its light only so long (glow moss as a
  good spoils after 270 minutes of play in `Goods.cs`).
- **Soft tuff** "crumbles in the hand, full of spore tunnels": it is cut from the cliffs and the low roots in blocks and
  shaped by rubbing; it is the only stone they have, and it is soft.

## What it lacks

- **Metal and hard stone:** there is no smithy in the plan and no hard stone on the island. Knives, quern spindles, hooks,
  nails: bought. (Proposed: from the chalk city's smithies or the cone's forges.)
- **Timber and rope fibre:** the giant cap is no timber, and rope bridges need rope. Timber is a good in the economy
  (`Goods.cs`, 12 a unit); the root slip builds from shelf-fungus boards and cut flesh, the rest bought. Rope (proposed): bought, or twisted from bought flax.
- **Salt and fish that keep:** its sea gives the blind eel; it has no salting house (the white grid salts the catch).
- **Grain:** spore flour is its bread; anything else is brought.
