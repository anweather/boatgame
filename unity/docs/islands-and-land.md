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
- `IslandRocks` (B82): the rocks on the land, built with the ground on the
  same thread. Outcrops on the high ground, boulders on steep slopes (and a
  few lone ones on the grass), scree at the foot of steep ground, stones on
  the beaches; none on a cay, few on an atoll's islets, many on an islet's
  crag; none in the village, on its way to the dock, by a palm or a flax
  stand, nor on the line where a swimmer washes up (`WashUp.AboveSea`). Each
  is a faceted lump made from numbers (the 5e game's `RockSpire`, reworked),
  its foot set just under the drawn ground (`IslandRocks.GroundAt`, the
  ground mesh's own triangles): its lowest point within 0.28 m of it. All
  of an island's rocks are one mesh drawn with the land's material (its
  colour's g says rock, a little less on tops so grass or sand shows), with
  one mesh collider baked beside the ground's; far off only those 2 m across
  or more (`FarFrom`). The counts by island kind:
  `unity command eval "return RockTests.Table(1);" --result-only`;
  `RockTests` checks each one sits on the ground. `-no-rocks` leaves them out (to
  compare a bench or a run without them).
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
