# The islands and the village

Islands: D13, `docs/adr/0013-islands-come-from-the-seed-far-apart.md`. The
village: D6, `docs/adr/0006-the-village-works-while-you-sail.md`.

## The islands (`Scripts/Sea/`)

- `IslandPlan`: one island as numbers, its kind, place and shape from the
  seed, 6 km apart. It builds without Unity (`../../tools/CLAUDE.md`). Named
  places on it: `IslandPlan.Home` (the home island's village, below),
  `IslandPlan.Wreck` (the starting island), `IslandPlan.Tunnels` (the tunnels
  under the reef), `IslandPlan.BreezeStrength` (the starting wind,
  `../Assets/Boat/Scripts/Land/CLAUDE.md`).
- `Islands`: builds the ones near the view on other threads, coarser far off,
  and drops them when the view has gone. In a scripted run an island's ground
  and collider are made in the frame they are asked for (D17), so the ground is
  there at the same step every run. It raises the flax stands with the ground
  (`../Assets/Boat/Scripts/Land/CLAUDE.md`).
- `Land.shader`: the ground coloured by height and slope: sand, grass, rock,
  reef.
- What grows on the sea bed (`Reef`), and the birds and fish round an island:
  `../Assets/Boat/Scripts/Life/CLAUDE.md`. The surf on the shores: `sea-and-waves.md`.

## The village (`Scripts/Land/`, D6)

`Village` builds the home village as it looks:

- huts round a clearing, a shelter, a fire, and a dock into the lagoon, solid
  below its boards for a hull to lie against, with four dock posts a boat's
  mooring rope is tied to (`Bollard`, B03);
- sited by `IslandPlan.Home`, which levels its ground (`village`, `dockFrom`,
  `dockLength`);
- the fire and the dock's torches are lit from dusk to dawn by the shared
  hour (the torches are loose things a hand takes, with four spares on a rack
  by the fire: B83, `Assets/Boat/Scripts/Land/CLAUDE.md`); the fire's smoke stands some 100 m over it day and night and leans with
  the wind, seen from about a kilometre (`Smoke.shader`); the fires show on the
  water (`Sea.shader`'s `_FireAt`);
- solid to walk on and into; nobody lives there yet;
- also by `Village`: the flax rack by the dock's foot and the loom under the
  shelter (`../Assets/Boat/Scripts/Land/CLAUDE.md`), and the new mast by the dock's landward end
  (`Land/VillageMast`, `../Assets/Boat/Scripts/Land/CLAUDE.md`).

How a game begins (the start, the starting wind, the gust, the skip points,
washing up): `../Assets/Boat/Scripts/Land/CLAUDE.md`.
