# Black dashes in a far city's land (#1804, brief 664)

31 December 2026, no Unity here: the game's own land and shaders on the ashore bench. **Nothing of this was seen in the game yet.**

![Left before, right after: two streets of the giant's city, six times enlarged](close-before-after.png)

## The cause

A city's streets lie in a finer patch of ground (corners every half metre or metre) set into the island's wide grid (4 m). Along the patch's edge its small
corners lay **on** the wide grid's long edges. In the island's own metres they fit to a thousandth of a millimetre, so home is whole. A city lies up to 126 km out;
there a place is rounded to 8 mm and the camera's sums to a centimetre or more, the corner slips off the line, and one sees through the ground.

The picture out of the game of 28 December has it too: the black runs exactly along the patch's edge and nowhere inside it (`in-the-game-28-december.png`, cut from `cliff-sea-100m.jpg`).
That build already had both earlier mends of the sky's colour, so they did not cure it.

One thing taken away at a time, giant's city, world 1, its main street and a side street:

| | main | side |
|---|---|---|
| at its own place, 103 km out | 229 | 285 |
| the same land, laid at the world's middle | 14 | 9 |
| at its own place, the patch's edge joined corner to corner | 0 | 0 |

The few at the world's middle are the same joint: a thousandth of a millimetre is enough for a dot here and there.

## The mend

Along such an edge the finer ground reaches only to corners the ground beside it has too, so there is no corner left that could slip (`FineGroundOutline.cs`).
Two more places had the same joint and are joined the same way: a cave mouth's patch, and the far ground round broken rock.

**Price:** none in triangles for the near ground: 22,158 fewer in the giant's city, 15,456 fewer in the stilt city. The far ground round broken rock gets a few more
(each wide square beside the rock's hole is a fan of 7 to 16 triangles where it was 2). Milliseconds were not measured: no card here.

## Counted

`node tools/ashore-bench/bench.mjs draw ... --holes` is new: it draws only the land, with its backs left out as the game leaves them out (the bench drew both sides, so a crack showed the hill's
underside: that is why no bench had shown this), and counts the dots one sees through it. Each city from four places (landing, main street, side street, highest point), eight ways round, 2560 x 1440:

| City | before | after |
|---|---|---|
| giant's, world 1 | 3,058 dots in 21 of 32 pictures | 6 in 1 |
| stilt, world 5 | 984 in 14 of 32 | 9 in 5 |
| ships, world 5 | 0 | 0 |
| ships, land first, world 1 | 0 at its shore and top (the ground's mesh has no joint, before or after) | 2 in 1 |

What is left was looked at dot by dot: the giant's 6 and the stilt city's 8 are chinks a dot high where broken rock meets the turf on its top, far off; the stilt city's ninth and the ships' 2 are honest sky between boulders.
The stilt and ship cities were drawn at their right distance from the middle, not at their exact place.

## What is not right

1. **Broken rock and the turf on it still leave a dot-high chink** here and there (14 dots in 64 pictures): the rock's top is not cut from the grid's own corners. Not mended.
2. **The ship city's dashes were not found.** Its land has no finer patch today, neither as rolled nor land first. Either they were its far ground round broken rock (mended, but no bench draws that) or something else.
3. **Why the gap was black and not haze** after the sky's two mends is not known. It no longer matters along this edge; it would at the next hole.
4. **The black dots on the sea** in the same picture of 28 December (about 850) are another thing: the sea's grid has no such joint. In the picture taken that evening they are gone; what took them away is not known.
5. #1755, dark dashes on rock the low sun grazes: **not touched.** The bench's own coarse shadow draws dashes like them everywhere, so it cannot judge.

## Sums that go wrong on flat, straight or empty input

All 291 shader files were searched for roots, powers, logarithms, divisions, `normalize` and `atan2`; the suspects were read in place, not every line.

| Shader | Line | When | What one would see | |
|---|---|---|---|---|
| `Sea/SeaWhirlpools.hlsl` | the foam ring, `pow(x, 2.0)` | everywhere inside the ring, x is under nothing | the ring's inner half gone or black | mended |
| `Legend/GroundMarks.shader` | the rings of light, the same | inside each ring | half a ring | mended |
| `Sky/SkyCommon.hlsl` | the ring round the sun in thin high cloud, the same | everywhere nearer the sun than the ring | a black or empty disc round the sun | mended |
| `Land/BeachSand.hlsl` | the way the bed leans | level bed | black sand | was mended (`4463c8e54`) |
| `Land/Land.shader` | `faceN`, the face's own way | a face seen exactly from its edge | one dot | not sure, left |
| `Sea/UnderLine.hlsl` | division by how far ahead a place lies | a place exactly beside the eye | one dot | not sure, left |
| `atan2` in 18 more files | | only at one dot in a thing's very middle, or held already | nothing | listed with the reason in the test |

The three mended: the newer Windows compiler makes a plain product of such a power, so on Windows it was probably never seen; for Vulkan it stays a power, which has no answer under nothing. They cost nothing more.
**Materials never handed what they read:** only the broken rock's colours were followed by hand (`a6889b924` holds: whoever brings rock now brings both). A search over all materials was **not** done.

## Held by

`GroundWithoutGapsTests` (13; six of the first ten fail without the mend), `flat-sums.test.mjs` (2), `holes.test.mjs` (6).

## What the PC should look at

1. The giant's and the stilt city, one real walk down a main street and one look from the highest point, turning: no black dashes along a street's edge.
2. The ship city, land first, from the quay and its hill: are there still any? A picture from there, please.
3. A cliff city from 300 m out and from 2 km: the rock's foot in the far ground.
4. A cave's mouth on a far island: its rim whole.
5. The frame's time in the giant's main street: as before, or a hair less.
