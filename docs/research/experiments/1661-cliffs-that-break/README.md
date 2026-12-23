# #1661: cliffs worn by a run of falling rock

**Verdict: take it, for the shape. Yes, it reads as real rock from a boat, at anchor and from its foot, and it is the falling that
does it, not the wear.** The best state is **D, centuries of falls**, in basalt. One bad winter (C), which is the friend's picture,
is right from the boat; from closer, the stone that has *not* fallen still looks like a slate roof.

The user should see two pictures: `1-now-beside-one-bad-winter.jpg` and `4-centuries.jpg`.

![As now beside one bad winter](1-now-beside-one-bad-winter.jpg)

## Which reads as what

By my eye; the user has not picked blind yet, which is what the issue asks for.

| state | from the boat | at anchor | at its foot |
|---|---|---|---|
| **A** as now | cloth | cloth | cloth |
| **B** worn, nothing fallen | bricks | bricks, or a tiled roof | planks |
| **C** one bad winter | rock | rock where it fell, a slate roof where it did not | the heap is rock, the old wall behind it planks |
| **D** centuries | **rock** | **rock** | **rock** |

| rock | |
|---|---|
| **basalt** | the best |
| **chalk** | good in C, its white scars plain from far off; a little too many ledges for chalk |
| **granite** | does not work in D: sharp boxes, like concrete. Real granite goes round at its edges and nothing here rounds an edge |

![The four states in a low sun](2-the-four-states-low-sun.jpg)
![Centuries](4-centuries.jpg)

The others: `3-the-four-states-grey.jpg` (shape alone), `5-home.jpg`, `6-three-rocks.jpg`.

## What was built

Plain C#, by the seed. What could live in the game is in `unity/Assets/Boat/Scripts/LandPlan/`; **nothing in the game calls it yet**.
What only the experiment needs (the two walls, the states, the measures, the pictures) is in `core/Experiments/E1661/`.

1. **The rock** (`RockKind`, `RockTree`): a tree of cuts. Great cracks through every bed first, the beds slipping a little across
   some of them, then each bed's own cracks, each stopping at an older one. Every block is convex with exactly flat sides, and any
   branch of the tree is a slab of many blocks. This is why scars are flat and one fall can be large or small.
2. **The wear** (`WornRock`): soft beds go back under hard ones, and each slab is drawn toward a flat of its own.
3. **The falls** (`RockFalls`): a block or slab goes when its weight, less what holds it up from below, is more than its cracks hold. Its
   neighbours are shaken and asked next, which gives the clusters. What is left leaning on nothing comes down too.
4. **The pieces** (`RockBreaking`, `RockSettling`): a slab breaks along its own cracks, then new ones. Each piece falls, slides and
   rolls against the wall and the pieces already lying, one after another.
5. **The skin** (`RockSkin`): dual contouring that takes the crack's own plane from the tree, so an edge is sharp and not stepped.

**Not the kit bench.** The pictures are drawn by a small ray tracer of the experiment's own (`Picture`, `Rays`), on the processor. The bench
needs a graphics driver and compilers this machine did not have. So the light, sea and stone colours are stand-ins, not the game's shaders.

The Door is its real height map with the arch's opening cut from it, read smoothly. The four eyes are the same in every state, except that
the two at the foot step back from the wall where a boulder would fill the picture, and stand on whatever lies there. The Door
has no beach at this wall, so its "foot" is the water's edge or the heap.

## The measures

Basalt on the Door's inner wall; B, C and D from the same seed.

| | A | C | D | real rock |
|---|---|---|---|---|
| the face in flat cracks | 0% | 26% | 78% | |
| falls: how fast many small gives way to few large (the line's slope) | | 0.64 | 0.64 | 0.5 ± 0.2 [1]; 0.3 to 1.0 [2] |
| pieces: the same | | 1.26 | 1.18 | a straight line too [3]; I found no figure I could check |
| the heap's slope | | 27° | 28° | the issue's 32 to 37°; near 35° on natural talus [4] |
| rock gone | | 27,555 m³ | 192,305 m³ | |
| pieces hanging in the air | | 0 | 0 | |
| pieces with a corner over 15 cm inside another | | 8.3% (deepest 1.3 m) | 5.4% (deepest 1.4 m) | |
| climbed on foot | | 30% of the heap | 46% | |

- **The falls' sizes are right without being told to be:** 0.36 to 0.64 over the three rocks and both walls.
- **The Door's heaps lie about 5° too flat.** On home's face they range from 13° to 34°. The measure is rough where a heap is
  low or pieces are strewn wide, so the low ones say as much about the measure as the heap.
- **Where the rock went (C):** of 27,555 m³, 72% lies as pieces, 13% is fine stuff packed as a wedge under them, 7% was pieces that
  never came to rest and were taken away, and 8% is lost in the rounding of pieces cut from a curved face. The wedge is laid a third
  bigger for its gaps; the gaps among the pieces were not measured.
- **In D, 88% of all but the last falls' rock is taken by the sea.** That share is my choice, not a sum.
- **On foot** is the game's own rule (a grade of 1.5) on a half metre grid from the water, without jumping: the big blocks stop a
  walker. The foot is reached; the heap needs a jump, or a way made up it.
- **The same to the bit** made twice on this machine. Not tried on another kind of processor, where sines could differ.
- **The arch:** falls are kept out of it by rule (held by a test) and the stone round it is left as it was.

`core/Experiments/E1661/Tests`: 12 tests: blocks fill the rock with no gap, are convex, scars flat, no hole in the skin, nothing
hanging, what lies is what fell (within a quarter), the same twice, the arch spared.

## What it would cost in the game

One bad winter on the Door's wall, 4 cores, a cloud machine:

| | |
|---|---|
| to make once | about 50 s: cutting 3, wear under 1, what leans on what 2, falls 7, breaking 1, **settling 32**, skin at 1 m 2 |
| memory while making | 1.6 GB at its peak, with the whole tree held and the pictures' own data |
| to keep | not built; by count about 0.3 MB: which of 260,000 blocks are gone, and where 10,400 pieces lie |

| the skin's grid | triangles | for |
|---|---|---|
| 0.4 m | 3,470,000 | what the pictures show |
| 1 m | 544,000 | near |
| 2 m | 139,000 | middle |
| 4 m | 36,000 | far |

These are for the whole box round the wall (310 by 260 m of ground), and the pieces come on top: 288,000 more. Only the 0.4 and
0.5 m skins were looked at; how the coarser ones look is not known.

It is too slow and too large to make as a player arrives. **Make it once while building the game and ship the result**; the Door is the same in
every world, so it suits. A made island, different by seed, would need settling many times faster, or a few faces made beforehand.

**Laying it over any cliff.** All it asks is how far a point is from the old stone, and what may not fall. A height map's steep
part works (home), and so does a height map with a hole through it (the Door). A made island's face is a height map too, but none was tried.
Landings, paths and homes would be spared as the arch is; only the arch has been. **Underfoot,** the 1 m skin could be the collider and the pieces are
already convex; neither has been tried in Unity.

## What is still wrong

- **The old face in C is planks and slates.** Every block shows its edge. The friend's picture leaves most of the face soft, so C wants
  most of its cracks hidden and only some stretches worn.
- **Rows of small teeth** along some upright cracks, seen at the foot: steps smaller than the skin's grid.
- **It ends suddenly** where the piece ends: cloth again beside it. The edge needs a fade, or the whole ring done.
- A few heaps cling too high on the wall, and a speck or two of stone still stands clear of the crest.
- Granite, as above. Grass is a flat green, and the old heap's surface is smooth sand.
- The heap comes down in one or two great cones; the friend's apron runs along the foot.

## The rounds

1. A 60 m grey face: flat scars at once, but triangles missing (my ray tree) and slabs far too large.
2. The Door in grey: beds like louvres, a scar the full height of the wall, heaps stuck to the face.
3. Bigger beds, grooves that come and go: rock from 300 m. Blocks left hanging in the air; pieces that never settle now go.
4. B and D: D's outline is the best yet. The old heap a plate over half the bay.
5. Colour: shingles, cracks like graph paper, orange beds.
6. Cross cracks, heaps measured from the wall's foot. Then chalk and granite: half the chalk never cut, granite like stacked concrete.
7. Beds that slip across great cracks; chalk no longer slate; heaps near 33° on home's face.
8. Pieces let go from the outside in (they had been trapped behind each other); the skin closed (slits of sky deep in D).
9. Weather kept off level and uncut stone: no more slit in the arch's shoulder. The pictures here.

## Next

1. **The user picks blind** from sheets 2 and 3: which reads as rock, and how much falling is right.
2. If D: do the whole ring of the Door, made beforehand, as the way into #1660. Before that, hide most of the cracks on the old face and
   try the 1 m skin with the edges painted on.
3. Leave granite until edges can be rounded.

## Again

```sh
dotnet build core/Experiments/E1661 -c Release
node core/Experiments/E1661/run.mjs face door basalt ABCD out --look stone --light noon,low --step 0.4 --wide 1600 --measure 1
python3 core/Experiments/E1661/sheets.py out sheets
```

## Sources

1. Dussauge, Grasso and Helmstetter 2003, rockfalls on steep cliffs: https://www.isterre.fr/IMG/pdf/DussaugeJGR-2003.pdf
2. A gathering of many inventories, 2026: https://nhess.copernicus.org/articles/26/6469/2026/
3. Ruiz-Carulla, Corominas and Mavrouli, the blocks of real rockfalls: https://core.ac.uk/download/41821957.pdf
4. Talus slopes measured in the French Alps: https://horizon.documentation.ird.fr/exl-doc/pleins_textes/divers19-08/010048761.pdf

These were read as a search's summaries, not whole. The making of the skin is dual contouring (Ju and others 2002); the blocks owe their idea to
Paris and others 2020, "Modeling rocky scenery using implicit blocks".
