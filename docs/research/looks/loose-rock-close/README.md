# The loose rock one walks past (brief 667)

**No Unity was here.** Every picture is the game's own shaders on the ashore bench. Nobody has seen this branch in the game, and no graphics card has timed it.

## In short

1. **The bench was not at fault.** Players see those discs: they were in the shader every island is drawn with.
2. **Loose rocks are now of four shapes, with new stone, lichen, moss and cracks.** It is on for everybody. There is no switch, as it mends what was there.
3. **It costs less:** about half the sums a dot, and 3% fewer triangles at home.
4. **Six strangers in two rounds put every new stone above every old one.** They were told nothing.
5. **No rock has moved.** With the rocks left out, worlds 1 to 20 are the same to the bit.

**Look first at** `1-one-metre.jpg`, `2-three-metres.jpg`, `6-the-four-shapes.jpg`. Today is left, new is right (in `4`, today is above).

## What there was (point 1)

- **On for everybody:** lumps of rings round a leaning middle, each its own. The discs were `Rosettes` in `Land.shader`, the worms a line where noise crosses its middle.
- **Behind a word:** nothing.
- **"The one good rock"** and its family of four (#1759; branches `look/one-good-rock` and `-foot`) is a page only. It was never merged, and it cost more to draw than today's rocks.
- **The user's words on it** (25 December): moss and shade at the foot, measured from where stone meets ground, moss on the north side; not all jagged, a few kinds. I did not find "moss near the bottom" word for word. Those rules are kept here.
- **The bench draws** the game's own rocks with the game's own shader. `rock-at-home.jpg` is so dark because it looks into the sun.

## What was done

| | |
|---|---|
| **Shape** | Round, split along a joint, in slabs, crumbled with its pieces at its foot. The island's own stone says which is common. Water rolls stones round. |
| **In the ground** | Sides go straight down past the grass, 10 to 24 cm deep. The old hidden bottom is gone and its triangles went into edges. |
| **Edges** | Knocked off unevenly. Cracks run in from an edge along the stone's joints and end. |
| **Lichen** | Three ages, torn rims, where rain and light come; dimmer on black stone. |
| **Moss** | Low, on the side away from the sun, none by the salt, little on dry ground. |
| **Foot** | Soil or sand banked against it, shade, dark where water stands. By the sea it is bleached, with a few small shells. |
| **Near sand** | Brief 642 had made the grains round. From about 0.7 m off they were one dot of the screen each, so they looked square. Each of the two sizes now fades before that. |

**Also mended:** the twigs of the beach were printed on the stones standing on it (`5-on-the-beach.jpg`, left).

## What it costs

| Eye | Sums a dot, today | Now | Reads, today | Now |
|---|---|---|---|---|
| 1 m | 4,553 | **2,408** | 14.0 | 11.6 |
| 3 m (three stones) | 4,656 to 4,855 | **2,282 to 2,520** | 12.3 to 12.5 | 11.6 to 12.0 |
| 10 m | 4,361 | **2,159** | 9.1 | 8.8 |
| 40 m | 4,375 | **2,119** | 9.8 | 9.1 |
| a stone on the beach | 5,929 | **2,289** | 22.6 | 11.8 |
| sand from 0.35, 1, 1.7 m | 2,797, 2,652, 2,397 | 2,802, 2,636, 2,395 | 22.2, 21.1, 19.2 | 21.8, 20.2, 18.6 |

- These count work, not time. The saving is that a stone no longer works out the sand and grass it does not show. Sand from 0.35 m is 5 sums over.
- **Corners of triangles:** home 886,992 for 921,840; the forest island 300,093 for 311,022. No rock has more than its kind had.
- **The 28 bytes of 660** have room: moss, edge and water go into three colour bytes a rock did not use, shape and number into the lichen's third number. 660 is not merged here, so that is worked out and not run.

## What strangers said

Three fresh readers a round, today's and new mixed without names.

- **Round 1.** Best: a round mossy stone, a split one, two at 10 m. Today's: "spotted egg", "chocolate egg", "folded cardboard". Of the new: the beach stone a bare lump, soft at 1 m, flat faces, straight feet.
- **Round 2,** after mending those. The new ones were named basalt or andesite by the geologist. Still named: sand like a painted band, speckle too even, stones set on a steep slope and not in it.
- **After round 2** I lowered the sand, broke up the speckle, softened the shells, and dimmed lichen on black stone. **No stranger has seen that.** None was asked about the near sand either.

## What is not right

1. **The foot is still the weakest part.** The ground does not know a stone is there: no hollow below, no soil banked uphill, little shade. The game's own corner shade, which the bench lacks, may help.
2. Outlines are straight close by: that is what 64 triangles give.
3. A split or crumbled stone's second half looks melted in deep shade (`2-three-metres.jpg`, bottom right).
4. Great outcrops on the forest island can be plain wedges. Its basalt columns have the new lichen but the old shape.
5. Crusts lie flat; a real one has thickness, and real stone is covered more evenly and finely (`8-beside-photographs.jpg`).
6. A rock's shape is new for feet too. Nobody has walked round one.

## Proved

- `RockFormTests`: no shape dearer than it was, none open over the ground, every foot under it, the same for the same seed.
- The classes that touch rocks, islands and landing sand pass. All assemblies compile, and the 24 shaders that share this file, for Windows and the Mac. The lint has no errors.
- **Kept numbers taken anew:** `IslandRocksTests` and `IslandSeedsTests`, for the rocks' own points. The proof that nothing else moved was run on the first form of the shapes; after it only the shapes' own file changed.
- **Not run:** the other long tests, and the whole of every project.

## What comes next

1. The PC: walk home's slope and beach, and time a frame with rocks near.
2. The ground's answer to a stone: shade, longer grass, soil uphill.
3. Join 660. A trial merge meets in seven files, the same seven as the fifth play build without this branch; this one adds none. Run `IslandSeedsTests` after it: both sides touch how a world's print is taken.

## The photographs

Wikimedia Commons turned this machine away (429), so I stopped there. Both are from the US National Park Service, credited as below; neither page states a licence beside the picture.

- "Glacial Erratic on the Forest Loop Trail", NPS Photo: https://www.nps.gov/places/glacial-erratic-forest-loop-trail.htm
- "Different colors of lichens growing on a rock", NPS / Avery Locklear: https://www.nps.gov/deto/learn/nature/lichens.htm

I would still set these beside it by hand: a split basalt boulder in grass, and a basalt stone on a pale beach.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --underfoot --size 1600x900 --hour 10 --eyes "stoneBoulder67:1:150,stoneBoulder147:3:130,stoneBoulder149:3:20,stoneBoulder762:10:110,stoneBoulder67:40:200,stoneStone2:1.5:200"

For the cost: `BENCH_ONLY_ROCKS=1` and `--count land`.
