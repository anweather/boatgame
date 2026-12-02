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

## The farmstead (the user: "Yes, city pieces")

Built as proposed: `BoneFarmstead` (the island maker's kit) lays a loft rib house (`BoneKit.Loft`, 5 x 9 m), a single kelp
hut as its store (4 x 6 m), a yard wall of whole vertebrae round its yard with a 3 m gate to the road, and a garden patch
of beach rye with every third row sea kale (a new front piece, `sea kale`: broad leaves knee high in the kelp's look, the
guide giving the kale no look of its own), on a 26 x 28 m holding, in four layouts, each laid either hand:

1. the house and the store side by side behind the yard, the garden beside it;
2. the house end-on to the yard's side, the store at its back, the garden behind the house;
3. a walled court, the house at its back, the store by the gate, the garden off its corner;
4. the garden by the road either side of the way in, the yard behind it, the house end-on to it, the store at its back.

The guide's lines it keeps: bone, kelp and rye only, no wood (`materials.md`); the rib house and the kelp hut as the
city's own (`architecture.md`); the yard wall as the city's fronts. Where the guide is silent (how a holding is laid out,
what a garden's kale looks like) the recipe chooses. In play (`CityFarmsteads`) each of the hinterland's farmsteads gets
a layout and hand from the seed of its place, its front to its road; its house and store are the city's plots (entered),
its wall and garden the city's front pieces. Mawas: 7 of 7 laid (7 houses, 7 stores, 91 pieces of wall, 606 plants), the
hinterland's plan 4.6 s of the city's 10.5 s of sums on the worker. Its roads are not drawn yet.

Pictures: `farmstead-core.jpg` (the core's sheet of the four layouts); the workbench's in
`unity/Builds/pictures/C96/farmstead/after/` (`sheet.png`, `bone-farmstead-blueprints.png`, a street of twenty).

## The land round them (the curator: "the farmsteads stand on bare grey ground")

The island maker now lays the hinterland when it settles a great city's island (`Hinterland.Lay`), so the island cache
keeps it and the city's lay no longer plans it (the farmsteads' share of the city's sums 4.9 s to 0.45 s, the sums 10.7 s
to 6.5 s on Mawas). Drawn by what play has: D30's field patches on the farmland only, each plot its crop (Rik 120
patches); the gardens as holdings of beds in two close tones (beach rye and sea kale on a bone island) with now and then
one dug; the pasture the biome's grass, or rye pasture where the biome's ground is not green (Mawas); the woods grown
with the biome's trees, its lone tree where it has no forest (Rik: 3,774 trees over 8 m in its 16.8 ha), and no tree,
bush or (in the tilled uses) grass in the farmland, gardens or pasture. The wrack, the quarry and the gardens' beds as
things are still the user's to see. Pictures before and after: `unity/Builds/pictures/C96/uses/` (`before-mawas`,
`after-mawas`, `before-rik`, `after-rik`: from 300 m up landward and from the side, from 7 m over the landward gate,
over three farmsteads; `after-rik/woods`).

## The fishing hamlet (the user: "Yes, with a dugout")

Built as proposed: `BoneHamlet` lays three to five kelp huts (by the seed) above its beach facing the sea, the fish
landing walked out over the sand from the top of the beach, kelp racks and a drying line, a harpoon rack and a baleen
chest by the landing's head, and the village's dugout canoe hauled up on two vertebra rollers with its outrigger's float
on two booms (`BoneHamlet.DugoutKind`, in the kit's tarred look: the guide gives the bone city no boat and no wood, so
the canoe is the village's, as the user said), on a 40 x 34 m beach front, in four layouts each laid either hand:

1. the huts in a row along the top of the beach, the landing below their middle;
2. the huts in a ring round the landing's head;
3. the huts either side of a lane up from the landing, the racks beside them;
4. the huts stepped up the slope, the landing at one end and the racks at the other.

The guide's lines it keeps: bone, kelp, baleen and rye only (`materials.md`), the kelp hut and the fish landing as the
city's own (`architecture.md`), the racks and the drying line as its fronts, the harpoon rack "on the beach where the
boats come in" (`furniture.md`). Where the guide is silent (how a hamlet is laid out, what boat lies on its beach) the
recipe and the user's answer choose. In play (`CityHamlets`) each hamlet is turned to the lowest ground round its place,
its water's edge laid where the ground meets the sea and moved inland while its landing's end would stand deeper than
1.2 m; its huts and landing are the city's plots (entered), the rest its front pieces. Mawas: 3 of 3 laid (10 huts, 3
landings, 18 pieces). Pictures: `hamlet-core.jpg` (the core's sheet of the four layouts), the core's `unity/Builds/pictures/C96/hamlet/core/`, the workbench's
`unity/Builds/pictures/C96/hamlet/after/`, in play `unity/Builds/pictures/C96/uses/hamlet-before-mawas/` and
`hamlet-after-mawas/`.

## The fields smoothed (the user: "Smooth them first")

The fields were D30's plots cut by the hinterland's 8 m cells, so their edges ran in steps. Now the hinterland lays only
whole plots in straight rows (`Hinterland.plots`: a plot's middle and corners all on the farmland, none over another, a
half plot where a whole will not go) and walls every plot's edge with the bone city's field wall (`BoneFieldWall`:
grey shingle knee high capped with whole vertebrae; the guide gives the city bone and shingle and no wood, and is silent
on fields). What a plot does not fill is a grass margin. The open land's edge (pasture, gardens, the villages) is the
cells smoothed over 1.6 cells, not their steps, and a garden is drawn as beds only in whole holdings. The ground is still
coloured on its 4 m grid, so any colour edge keeps small teeth; the walls draw the fields' edges over them. Rik: 137 to
some 160 plots, 48% of the farmland as fields, 867 edges, 22.9 km of wall; Mawas has no fields (its gardens' fences are
the gardens' kind). Before and after from 300 m and 70 m: `fields-smooth.jpg`
(`unity/Builds/pictures/C96/smooth/`).

## The village (the user: "Yes, city pieces")

Built as proposed: `BoneVillage` lays eight to fifteen homes (rib houses of the city's four forms, and about three in
ten kelp huts at its downwind end, as the city's poor live) along a short spine street with rib lanes off it every 24 m
bending back toward its tail, round a small play green with the city's play things and a rib fence, a bone midden
downwind of its last home and kelp racks beside it, in four layouts (ribs both sides with the green at the middle; ribs
on one side and a row of houses on the other with the green at the head; the green by the road where it comes in; ribs
off alternate sides), each either hand. The homes are laid round the green first. The island maker lays it at each of
the hinterland's village places, turned to its road's last bearing, or the layout, hand and turn among ten that puts
most of it on firm ground and off the other roads; its streets are the island's ways. Play lays the homes as the
city's plots and the rest as its fronts. The hinterland's roads to every farmstead, hamlet and village are drawn too, a
road leaving a village from its nearest street. Mawas: 2 villages, 15 and 6 homes in play (the core lays 15 and 10;
the Editor's and the core's islands differ a little); Rik: 12 and 3 (the second on rough ground by the city). The
core's sheet: `village-core.jpg`; in play `unity/Builds/pictures/C96/smooth/village-sheet.jpg`.
