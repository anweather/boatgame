# The ground under one's feet (#1709, `-ground-underfoot`)

Four strangers of four named one thing first: "the bare painted ground under them". With this switch the ground near the eye is what lies on it: needles, rotting leaves, moss, earth, stones, mud, and
edges that ravel. **Off, and not on `-all-new`'s list,** for the curator to judge. In every sheet the left is as it is, the right with the switch; 1920 x 1080 each (home's wood, downs, moor, dry reef, pine landing and village two thirds of that); the noon sheets look down at the feet, 3 m ahead and 15 m ahead.

![the pine wood](pictures/pine-wood-noon.jpg)

**See first:** `mangrove-noon`, `pine-wood-noon`, `jungle-wood-noon`, `ash-garden-noon`. Then `cay-noon` and `moor-noon`, where little changed.

| | noon | morning, after rain |
|---|---|---|
| the first beach | `cay` | yes |
| the village street | `village` | yes |
| the path up home's hill, home's wood | `hill-path`, `home-wood` | the path |
| the pine wood and its landing | `pine-wood`, `pine-landing` | the wood |
| the jungle, its edge and inside | `jungle-edge`, `jungle-wood` | the edge |
| the mangrove's mud | `mangrove` | yes |
| moor, downs, ash garden, dry reef | by name | no |
| a town's lane | `town-lane` (kit bench) | wet only |

## What lies there

| Ground | What | Where it comes from |
|---|---|---|
| pine wood | needles in bundles that cross, moss on what is raised, roots, cones, twigs, few blades | crowns' shade |
| jungle | leaves in four sizes, some still green, wet earth, roots | crowns' shade |
| mangrove | dark mud, crab holes and their balls, a skin of water in the hollows, yellow leaves | the shore's height |
| moor, downs, home's meadows | today's blades a fifth wider, with short turf under them in place of a painted mat | as today |
| ash, dry reef | the same turf on slopes, stones, bare spots, broken coral | slope, colour |
| paths | a middle worn smooth, crumbs, stones and leaves kicked to the sides | the way's own map |
| towns | grit, stones, straw and leaves | the town's own picture |

Everything comes from what the ground already knows. **No new map is kept:** an island gets eight numbers and four colours by its kind (`Look/UnderfootFloor.cs`).

## How it is made

- `Look/Shaders/Underfoot.hlsl`: four noises give a height; out of it come the stuff that shows, the turned normal, the shade in the cracks and the edges. The two finest are left out where a pixel cannot show them. It fades from 27 m
  and is gone at 42 m. `Land.shader`, `Grass.shader` and the towns' `TestGround.shader` read it.
- Grass gives over to sand in single tufts; paths and litter ravel by the same height.
- Grass now grows up to a made island's way. It stopped some six metres short on the big islands, whose grid is coarse: that was half of the bare green.
- A dead straight seam across steep paths is gone: today a path's earth is darkened by the flat triangle it lies on, here by the slope.
- The loose things (`Look/UnderfootBits.cs`): six tried in each 2 m square within 14 m, by the seed, so they lie the same when one comes back. None on a way or on trodden ground. Fallen sprays are cut from the island's own sheet of leaves.
- Rain darkens it and fills its hollows by the trodden ground's own numbers (`_TroddenWet`), so only with `-trodden-ground` on, as in `-all-new`.

## What it costs

**No graphics card has timed it.** The Mac and the PC should, standing in the jungle at `by10-ButtressTree` (seed 1, island 536936432) and looking at one's feet: the dearest place found.

The ground's own pass alone on this machine's software renderer, 1920 x 1080, milliseconds (`cost.py`; compare the two only, they swing by about a tenth):

| | as it is | with it |
|---|---|---|
| jungle's leaves at the feet | 113 | 179 |
| ash garden, grass and path at the feet | 105 | 152 to 165 |
| mangrove at the feet | 179 | 197 to 211 |
| all of it past 42 m | 124 to 127 | 145 to 158 |

- **Past 42 m it should cost nothing and here it costs a sixth to a quarter more,** though its sums are skipped there. Why is not known. If a card shows it too, draw the far tiles without the word.
- Sums in the ground's pixel, every branch counted: 18,208, now 24,763; texture reads 29, now 33. The grass: 9,291, now 9,582.
- **Off, the counts are today's exactly:** its word is not compiled in. Low detail (#1647) leaves it out the same way.
- Loose things: 130 to 4,200 triangles round the eye (the pine wood most), two draws, laid on a worker. No texture. Each island keeps its way map and village map in memory while it stands (up to 4 MB); before, they were let go.
- Grass: no more shells. Where grass now reaches the way, more blades are seen.

## What strangers said

Two rounds of two, told nothing. Each round one saw only the new ground, the other both, unnamed and in mixed order, twelve places.

- **Shown both: the new ground at 11 of 12, both times; no difference on the moor.** Mangrove "a real swamp floor" against "blank speckled sand"; ash "real grass" against "bare green plastic"; jungle "a convincing forest floor" against "dark, featureless fur".
- **What are you standing on?** Named rightly nearly everywhere; the dry reef might be "algae on a seabed". Mangrove mud "cold, slick and sinking", needles "springy, dry and prickly", leaves "damp, soft and slippery, crackling a little".
- Round one named the seam, needles "like a basket-weave", flat turf on slopes and blotches "like camouflage". All were worked on; the last is still there on the dry reef.

## What still gives it away, worst first

1. **Grass grows through the white stones along the village street.** So today; not touched.
2. **The dry reef:** minty paint with brown blotches, few blades. The weakest place.
3. Tufts on the pine landing's sand are all one star, evenly spread.
4. The mud's green film is blurred close by; mud or water is hard to tell.
5. A puddle on a path is a dark stain: it mirrors only the sky's mean light.
6. The jungle path's black stones and the moor's paper flowers: older things, plainer now that the ground is better.

## Not proved

- Not seen in Unity. It compiles there: 67 assemblies, and the three shaders for D3D11 and Metal.
- **The town's lane is the bench's ground** with the game's own sums laid on it; `TestGround.shader` itself was compiled, never drawn. The change there is slight.
- Nothing of footprints, soft sand, trodden ways' snow or fire's scorch was pictured with it. By the code: prints and scorch are drawn after it, the village's trodden ground wins over it, and the open beach keeps its own wet sand but on the mangrove's mud. Snow was not looked at.
- The loose things pop in at 14 m. How that looks walking was not seen.
- Cliffs keep their own look; `look/1661-the-middle-size` is not merged here.
- **With brief 327's ten mends (`look/1709-ten-more-mends`), read but not merged:** it lets grass up to a made island's path too, by its own rule, thins grass into tufts on sand, cuts paths into slopes and fades steep ones. Its rules should win for where grass
  and paths are; this one only for what they are made of. Four files meet: `Land.shader` (the worn way, one block), `Grass.shader` (the mat: with this switch there is none), `GrassPlan.cs` (take theirs, drop `WayAllowed`) and `PathNear.cs`. The two were never drawn together.

## Draw them again

`node docs/design/studies/ground-underfoot/draw.mjs <folder>` (45 minutes for all; `--only pine-wood --times noon --size 960x540` about one), then `python3 docs/design/studies/ground-underfoot/sheets.py <folder> <out>`.
The town: `node tools/kit-bench/scenes.mjs docs/design/studies/trodden-ground/views.json <folder> --only 5-caps-street-noon [--underfoot]`.
