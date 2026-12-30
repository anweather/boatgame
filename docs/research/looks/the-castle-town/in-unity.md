# The castle town, seen in Unity

On the PC (RTX 4080 SUPER, 2560x1440), 29 December 2026: a player built from this branch with `-castle-town`, in world 1, where the town stands 17 km from home. Its pictures are in `in-unity/`, taken at the page's own places.

**It stands, it is lived in, and it can be walked:** from the quay through the dock gate, the market and the High Street, over the castle's bridge, along the avenue and up the double stair to the roof, by a script that only walks. No error in the log.

## What it costs

The line is 120 frames a second. With its people:

| Place | Noon | Dusk |
|---|---|---|
| ocean | 189 | 178 |
| bay | 187 | |
| quay | 186 | 178 |
| dock gate | 157 | |
| market | 155 | 159 |
| High Street | 199 | |
| alley | **152** | |
| before the castle's gate | 166 | |
| castle's court | 192 | 190 |
| double stair | 227 | |
| castle's roof | 247 | |
| from above | 217 | |
| fields and mill | 182 | |
| foot of the cliff | 165 | |
| behind the houses | **149** | |

The dearest, behind the houses, the alley, the market and the dock gate, take 6.2 to 6.7 ms of the main thread and 6.0 to 6.1 ms of the card. The first build gave 118 frames before the castle's gate and 125 in the alley; the grass growing through the paving went, and the same places then gave 233 and 230 without people.

## Mended here

| What was seen | Why | Now |
|---|---|---|
| the town never came up in a new game | its making waited for "out of sight" work, which waits for the town | made as first work |
| the market a meadow, grass in every street | the grass did not know the paving | `CastlePaving.Bare` handed to the island as its kept ground: no grass, plant or loose stone; a test holds it |
| stones, weed and driftwood on the quay | the storm's leavings are laid by the shore | kept off by the same map |
| alleys paved in torn patches | the edges were asked every 2 m, an alley is narrower: 278 of 3063 places lay open | asked every metre at the edges: none open; a test holds it |
| setts and rubble of giants, broken at every seam | one size for every stuff; each face's own slope turned its painting | a size a stuff, and paving painted by the island's own axes |
| the castle blotched orange and blue with black joints | the painting of a rough tuff | pale squared courses |
| one fell through every lowered drawbridge into the moat, once the bridges could be turned | the leaf was given a rigid body, and feet in open country pass through those | no rigid body: walked over again, at the town's gate and the castle's |
| nobody could walk in at the castle's door | the flat walls that stand in for a front seen from far off were solid close by, with no door in them | solid is only what is drawn near by, as the page's walk has it |
| tower roofs hanging in the air from the sea | the open galleries had no far shape | posts, parapet and ceiling at every distance |

## Not right yet, worst first

1. **The parapet over the ocean cliff.** From the sea and from the cliff's foot a flat, bare band runs along the edge, over a gully with nothing under it, and the corner tower's skirt stands out past the rock. The wall follows the plan's line, the rock its own broken edge: the wall should be founded on the rock, or stand back from it.
2. **A single long frame in every view**, 70 to 166 ms, also before the people came. Its cause is not found; in the first run it grew from 44 ms to 160 ms as the run went on, so memory being collected is the first thing to look at.
3. **The avenue's trees up close** are big smooth green blocks with a few leaves round them: the game's oak, scaled up to an avenue tree. It needs its own crown at that size.
4. **The corn** is one upright wall at each strip's edge and thin behind; from above every strip's edge is a saw of 2 m teeth.
5. **The High Street has almost nobody in it** at noon where the picture stands, and its shops nobody behind the counter, while the market and the castle's road are full.
6. **The rubble's dark stones repeat** as rows of spots on the town's long walls.
7. Between a wall and the setts a bare strip of ground shows; a grass bank in an alley ends in a sharp edge.
8. A few loose stones lie half sunk in the setts.
9. The double stair's hall is dim and bare at noon, its lamps unlit.
10. The town comes up 30 s after the world asks for it (on a worker): coming by sea nobody sees it, a game loaded in the town waits.

The README's four questions: ground through the paving in the middle distance, none seen; grass on the paving, mended; scale and colour, mended; the frame while squares are hung was not measured by itself (see 2).

Its lamps are lit at dusk and warm the stalls and the ground just under them.
