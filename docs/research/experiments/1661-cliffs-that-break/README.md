# #1661: cliffs worn by a run of falling rock

**Verdict: take it, for the shape. Yes, it reads as real rock from a boat, at anchor and from its foot, and it is the falling that
does it, not the wear.** The best state is **D, centuries of falls**, in basalt. **One bad winter (C) reads as rock too**, and is
the one closest to the friend's picture as the issue describes it: old soft stone, pale flat scars in clusters, a heap along the foot.

The user should see two pictures: `1-now-beside-one-bad-winter.jpg` and `4-centuries.jpg`.

![As now beside one bad winter](1-now-beside-one-bad-winter.jpg)

## Which reads as what

By my eye; the user has not picked blind yet, which is what the issue asks for.

| state | from the boat | at anchor | at its foot |
|---|---|---|---|
| **A** as now | cloth | cloth | cloth |
| **B** worn, nothing fallen | bricks | bricks, or a tiled roof | planks |
| **C** one bad winter | **rock** | rock; the old stone a little like fingers of clay | rock |
| **D** centuries | **rock** | **rock** | **rock** |

| rock | |
|---|---|
| **basalt** | the best |
| **chalk** | good in both, its white scars plain from far off |
| **granite** | fair in C; does not work in D: sharp boxes, like concrete. Real granite goes round at its edges and nothing here rounds an edge |

![The four states in a low sun](2-the-four-states-low-sun.jpg)
![Centuries](4-centuries.jpg)

The others: `3-the-four-states-grey.jpg` (shape alone), `5-home.jpg`, `6-three-rocks.jpg`.

## What was built

Plain C#, by the seed. What could live in the game is in `unity/Assets/Boat/Scripts/LandPlan/`; **nothing in the game calls it yet**.
What only the experiment needs (the two walls, the states, the measures, the pictures) is in `core/Experiments/E1661/`.

0. **The big shapes** (`RockPlace.Shaped`, in the experiment): gullies up to 9 m deep and broad hollows, 30 to 50 m apart, before any block is cut
   (C and D only). They and the breakage die away over 28 m at the ends of the piece and by the arch.
1. **The rock** (`RockKind`, `RockTree`): a tree of cuts. Great cracks through every bed first, the beds slipping a little across
   some of them, then each bed's own cracks, each stopping at an older one. Every block is convex with exactly flat sides, and any
   branch of the tree is a slab of many blocks. This is why scars are flat and one fall can be large or small.
2. **The wear** (`WornRock`): soft beds go back under hard ones, and each slab is drawn toward a flat of its own, more in some stretches than others.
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
| the face in flat cracks | 0% | 27% | 70% | |
| falls: how fast many small gives way to few large (the line's slope) | | 0.83 | 0.66 | 0.5 ± 0.2 [1]; 0.3 to 1.0 [2] |
| pieces: the same | | 1.39 | 1.23 | a straight line too [3]; I found no figure I could check |
| the heap's slope | | 34° | 33° | the issue's 32 to 37°; near 35° on natural talus [4] |
| rock that fell | | 22,346 m³ | 152,948 m³ | |
| pieces hanging in the air | | 0 | 0 | |
| pieces with a corner over 15 cm inside another | | **19.9%** (deepest 1.4 m) | 0.7% (deepest 0.5 m) | |
| climbed on foot | | 91% of the heap | 39% | |

- **The falls' sizes come out near real ones without being told to:** 0.39 to 0.83 over the three rocks and both walls. C on the Door is
  steeper than the first source gives, inside the second's range: a few too many small falls.
- **The Door's heaps stand as steep as asked.** On home's face they range from 25° to 40°; the measure is rough where pieces are strewn wide.
- **One piece in five in C lies partly inside another.** I did not see it in the pictures, but it is too many. A likely cause, not checked: the wall is
  settled in strips side by side to save time, and pieces of two strips can roll into one place.
- **Where the rock went (C):** of 22,346 m³, 80% lies as pieces, 15% is fine stuff packed as a wedge under them and 8% was pieces that never
  came to rest and were taken away. That is 3% more than fell, from rounding pieces cut out of a curved face. The wedge is laid a third
  bigger for its gaps; the gaps among the pieces were not measured. The rock the gullies took is not in any heap: they are taken as old.
- **In D, 88% of all but the last falls' rock is taken by the sea.** That share is my choice, not a sum.
- **On foot** is the game's own rule (a grade of 1.5) on a half metre grid from the water, without jumping. The foot is
  reached in both. C's heap can be climbed; in D the big blocks stop a walker, so it needs a jump, or a way made up it.
- **The same to the bit** made twice on this machine. Not tried on another kind of processor, where sines could differ.
- **The arch:** falls are kept out of it by rule (held by a test) and the stone round it is left as it was.

`core/Experiments/E1661/Tests`: 12 tests: blocks fill the rock with no gap, are convex, scars flat, no hole in the skin, nothing
hanging, what lies is what fell (within a quarter), the same twice, the arch spared.

## What it would cost in the game

One bad winter on the Door's wall, 4 cores, a cloud machine:

| | |
|---|---|
| to make once | about 95 s, on 4 cores: cutting up to 11 (with the island itself), what leans on what 8, falls 11, breaking 1, **settling 56**, skin at 1 m 7. Before the big shapes were added it was about 50 |
| memory while making | 1.6 GB at its peak, with the whole tree held and the pictures' own data |
| to keep | not built; by count about 0.3 MB: which of 245,000 blocks are gone, and where 9,300 pieces lie |

| the skin's grid | triangles | for |
|---|---|---|
| 0.4 m | 3,730,000 | what the pictures show |
| 1 m | 589,000 | near |
| 2 m | 151,000 | middle |
| 4 m | 38,000 | far |

These are for the whole box round the wall (310 by 260 m of ground), and the pieces come on top: 259,000 more. Only the 0.4 and
0.5 m skins were looked at; how the coarser ones look is not known.

Most of a scar is flat, so far fewer triangles could draw it; merging flat faces was not tried.

It is too slow and too large to make as a player arrives. **Make it once while building the game and ship the result**; the Door is the same in
every world, so it suits. A made island, different by seed, would need settling many times faster, or a few faces made beforehand.

**Laying it over any cliff.** All it asks is how far a point is from the old stone, and what may not fall. A height map's steep
part works (home), and so does a height map with a hole through it (the Door). A made island's face is a height map too, but none was tried.
Landings, paths and homes would be spared as the arch is; only the arch has been. **Underfoot,** the 1 m skin could be the collider and the pieces are
already convex; neither has been tried in Unity.

## What is still wrong

- **The old stone between the gullies in C is too smooth and round**, like fingers of clay, where the falls have not reached.
- **Pieces inside each other in C**, as above.
- **Rows of small teeth** along some upright cracks, seen at the foot: steps smaller than the skin's grid.
- A few heaps cling too high on the wall. One tall cut by the arch in D stands in a dead straight line.
- The breakage dies away at its ends, but what it dies into is still cloth: the whole ring must be done.
- Granite, as above. Grass is a flat green, and the old heap's surface is smooth sand.

## The rounds

1. A 60 m grey face: flat scars at once, but triangles missing (my ray tree) and slabs far too large.
2. The Door in grey: beds like louvres, a scar the full height of the wall, heaps stuck to the face.
3. Bigger beds, grooves that come and go: rock from 300 m. Blocks left hanging in the air; pieces that never settle now go.
4. B and D: D's outline is the best yet. The old heap a plate over half the bay.
5. Colour: shingles, cracks like graph paper, orange beds.
6. Cross cracks, heaps measured from the wall's foot. Then chalk and granite: half the chalk never cut, granite like stacked concrete.
7. Beds that slip across great cracks; chalk no longer slate; heaps near 33° on home's face.
8. Pieces let go from the outside in (they had been trapped behind each other); the skin closed (slits of sky deep in D).
9. Weather kept off level and uncut stone: no more slit in the arch's shoulder.
10. Big shapes first, uneven breakage, ends that die away: the slate roof is gone and C reads as rock close by. The pictures here. (A note the
    curator left on this branch, `docs/design/studies/CURATOR-cliffs.md`, asked for these three.)

## Next

1. **The user picks blind** from sheets 2 and 3: which reads as rock, and how much falling is right.
2. Then the whole ring of the Door in that state, made beforehand, as the way into #1660, with flat faces merged.
3. From the curator's note, not done: edges worn round, a notch and a wet band at the water, the heap's biggest stones farthest out, how few
   triangles merged faces would take, and basalt in standing columns for the arch.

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
