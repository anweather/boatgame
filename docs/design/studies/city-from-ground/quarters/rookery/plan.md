# The rookery landing: the landing quarter of the cliff city of the birds

The quarter a sailor arrives in, on one hand-shaped cliff: the quay and the shelf at the foot, the egg market along the rock, the narrow
Gut, the zigzag stair, the Low and High Galleries, the rope lifts, and the gannet hall under the prow's brow. 38 buildings (21 gallery
houses, 8 nest huts, 4 ledge shops, 3 rope lifts, the inn, the hall), 8 stalls, 12 boats, 4,160 birds on the ledges and 636 on the air. No
seed: every choice is written in `RookeryLanding.cs` and `RookeryCliff.cs` or is a fixed hash of a place.

`plan.png`: the plan from above, 0.2 m a pixel, north up; the galleries lie over one another, so `key-map.png` spreads them apart.

## The pictures

At a person's eye height, 1600 wide, drawn by the kit bench with no Unity. `from-the-sea` (300 m out), `up-the-cliff` (from a boat under it),
`landing`, `market`, `gut` (the narrowest lane), `family` (where families live, on the High Gallery), `hall`, `from-the-lookout` (the highest place one
can walk to), `down-on-the-landing` (straight down from the High Gallery), each `-noon` and `-low`; seven at `-dusk`; `green-noon`, `basin-noon`; and
eight from inside (`inside-...`). **Look first at `landing-low.jpg` and `family-noon.jpg`.**

## The five

- **Paths, in order.** The quay (4.6 m) and **Landing Street** (5.2 m, flagged in basalt, white stones along both edges, lit), 47 m from the quay's head
  to the market. **The zigzag**: Stairfoot (3.8 m), five flights of 2.2 m between white cheeks, up the bare rib to the hall's ledge. The galleries (2.3 to
  2.9 m of flags, a boarded edge on brackets, a rail). The Nest Stair in the west. **The Gut** (1.4 m), the one way with walls both sides. The Count Stair to the lookout.
- **Edges.** The drop, always railed. The change from basalt to pale sand, where the poor's beach begins. Each gallery's own height. The bare rock against
  the white: here people live, there the birds do.
- **Districts.** The landing (basalt columns, sacks, the weighing beam, the inn's fire). The Nest Ledges (sand, dark turf-domed huts, nets, boats). The galleries
  (bowed white fronts, quilts and feathers on the rails). The hall's ledge (nothing but it).
- **Nodes.** The quay's head, where three streets part beside the weighing ground; the market's deck; the two turns of the stair where a gallery crosses it; the rain
  basin; the hall's terrace.
- **Landmarks.** The prow, with the hall and its gannet under the brow; the white zigzag; the great stack with its wheel of birds. One of the three is seen from
  nearly every step of every way (`town.md`).

## The ground

`RookeryCliff`: the line of the cliff's foot (a bay between a low west head and a tall prow), a way into the rock at every place along it, and nine ledges cut in it one
above another, each with its height and width. `RookeryShelf` lays that as the height map with the shelf, the harbour, the turf and the white stacks;
`RookeryFace` draws the rock from the same numbers. So a ledge, a stair, a front and the hole behind it cannot part company. The quarter's face is 45 m
high at the west head and 107 m at the prow.

## What checks it

`core/Tests.Islandmaker/RookeryLandingTests.cs`: nothing overlaps or stands in a way; every door and way is walked to from the quay; no way in the sea or
steeper than a stair; every room entered by a real door and clear, with neither cliff nor ground standing in it; no two homes furnished alike, a stair to every
upper room; water within 100 m of every home; nothing left lying in a way or doorway; the same twice; triangles counted.

## Rounds

1. **First sight.** The outline was right at once. The rock was a stepped cake: every bed one height, unbroken. Two fins of rock stood either side of the stair.
2. **Rock.** Beds of many heights, plain bluffs between ledges, deep gullies, columns at the foot. Galleries were bare floors; the hall stood clear of its own rock.
3. **Streets.** Flags, yards, returns joining each front to the cliff. The stair still could not be seen from the quay: the rib was as white as its cheeks.
4. **The stair.** The rock round stairs and homes scraped bare: the white zigzag became the city's sign. Basalt columns, the weighing beam.
5. **Life.** Goods on the market's deck, birds and quilts hung, finer thatch, the lookout's rail to lean on.
6. **Inside, and as a town** (the curator's note, `docs/design/studies/CURATOR-rookery.md`). Every home its own furniture and a real stair; water, two greens, the inn's fire, the
   fish slip. The flow map found that no one could step from the Gut up to the market; the walks found the west cut off: the west steps and the Nest Stair.
7. **Faults seen at full size.** The lift's and the hall's door steps filled down the cliff to the shelf; sky beside the hall; a slit of light in the front walls; the stairs' lamps
   lit out at sea. All mended, and the whole set taken again.

## What is weak

- **From 300 m the homes are specks.** The prow, the stair and the bare bands carry it; the galleries' rows of lights are faint at dusk.
- **The rock is one idea repeated.** Beds, ledges and gullies hold at 300 m and at 30; within arm's reach it is flat facets of three greys.
- **The shelf between the quay and the market is still the emptiest ground,** and it is the first a sailor crosses.
- **The eight huts are nearly alike** but for size and turn; the guide gives them one form.
- The upper rooms are barer than the lower, and the middle of most floors is a mat and nothing else.
- The birds sit on the ledges as single shapes, few of them touching; a real colony is packed.
- The galleries' east ends stop at a rail beyond the last house: dead ends with a view, and no more.
