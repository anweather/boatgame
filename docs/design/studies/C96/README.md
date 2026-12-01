# C96: a great city's hinterland drawn in play, the kinds first

C95 planned each great city's hinterland (`Hinterland.Plan`); C96 draws it. By the city-kind skill each new kind of thing
is pictured for the user before it is laid. This page sorts what Rik's and Mawas's hinterlands hold into what play
already draws and what is new, and asks the user about the new kinds before any is drawn.

The plans (C95's round 3, the island as play now lays it): `../C95/rik-round3.png`, `../C95/mawas-round3.png`
(the legend: `../C95/README.md`). The parts the new kinds would be made of, drawn from their recipes in the core
(`core/Islands kind bone "<type>"`): `unity/Builds/pictures/C96/parts/` (the rib house, the kelp hut, the kelp drying
racks, the fish landing, the workshop; each sheet with its four variations from the street, the corner and 100 m).

| | Rik (downs, 165 ha) | Mawas (whalefall, 169 ha) |
|---|---|---|
| gardens | 19.8 ha | 57.4 ha |
| fields | 36.2 ha | none (not farmed: gardens) |
| pasture | 24.7 ha | 42.2 ha |
| woods | 16.5 ha | none (no trees: pasture) |
| bone quarry | 4.9 ha | 5.1 ha |
| kelp wrack | 16.5 ha | 16.9 ha |
| wild | 46.1 ha | 47.3 ha |
| villages, farmsteads, fishing hamlets | 2, 5, 3 | 2, 7, 3 |
| roads and paths from the gates | 6.3 km | 6.8 km |

## Already drawn in play: no new look

- **Roads and paths:** the island maker's ways (`Way`), as the island's own paths are drawn. The old island's paths
  that now run in cuttings under the grown land (the user, on C96: "fine until this task") are re-laid with the
  hinterland's roads.
- **Fields:** D30's field patches (`IslandMaker.Farmland`), the ground's field looks; laid on the hinterland's
  farmland cells instead of their own places (the user's comment on C96).
- **Woods:** the biome's trees as the island maker grows them, kept to the woods' cells.
- **Pasture:** the biome's own grass ground, with nothing on it.

## New kinds: each needs the user's look

The guide (`docs/design/cities/bone/`) says nothing of the land outside the wall but its plants (beach rye, sea kale,
kelp), its materials (bone, kelp, baleen, rye; no wood) and the region's rule that a settlement under 0.35 takes the
bone city's plan, house and roof (`region.md`). So each new kind below is proposed from the city's own recipes:

1. **The farmstead** (5 on Rik, 7 on Mawas): one tall rib house with its back room, a kelp hut beside it as its store,
   a yard wall of the city's yard-wall front round a yard, and a garden patch of rye and kale at its side; its path to
   the road.
2. **The fishing hamlet** (3 each): three to five kelp huts above its beach, a fish landing walked out over the sand,
   a row of kelp drying racks and a boat or two hauled up (the city's open-plot "boat hauled up").
3. **The village** (2 each): eight to fifteen houses, rib houses and kelp huts, along a short spine with rib lanes
   off it as the city's own plan, round a small green with a midden downwind and drying racks; its road from the city.
4. **The gardens** (the nearest ring): the city's garden patch (`CityOpen`'s "a garden patch") laid in long beds of beach
   rye and sea kale on the ground, low rib-and-rye fences between holdings.
5. **The kelp wrack** (along the shore within 60 m of the sea): the kelp lying in dark heaps and windrows on the
   ground, and the city's kelp drying racks in rows near the paths (`parts/bone-kelp-drying-racks.png`).
6. **The bone quarry** (the highest hill): wholly new: an open cut in the hill where the old bones lie bedded, a face
   of grey-white bone and shingle 3 to 6 m high, spoil heaps below it, a rib sledge way down to the road.

## The questions, one at a time

1. **The farmstead first** (the commonest new kind): may it be made of the city's own pieces as above (a tall rib house,
   a kelp hut store, a yard wall, a garden patch), four layouts each either hand? Recommended: yes. Its pictures in the
   skill's way follow the answer, then the next kind.
2. Then the fishing hamlet, the village, the gardens, the wrack and the quarry, each in turn with its pictures.
