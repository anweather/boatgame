# The lane in the sand and the bare hill (637)

**In short.** Both are mended in the code. **The lane was no channel:** it was a fault of drawing, and it is gone. **The bare hill was the island's far
shape,** which had no trees until somebody had settled the island; it now has its trees from its own first shape on. What develop has since (357eb0bec) does not mend it.
No Unity was here: the PC has to look at both.

## 1. The lane

The brief asks for a winding channel. There is none to bend: the bottom there is as deep as beside it, and the way in for boats is the gap in the reef, a quarter turn
further round. The salt pans' trodden ground lay up to the very side of the map that draws the village's ground, over 28.5 m, and past a map's side the ground's shader goes on
with what lies on it. So the pans' trodden sand, and a hut's shade as the dark line, ran on over beach, lagoon and reef; where ground is trodden no coral is drawn.

- **Mended:** the map is as wide as all it draws, and the pans' ground ends in a ragged edge and not a ruled one.
- **The same at home:** in 16 of the first 40 worlds, bands of 0.5 to 22.5 m from the starting village. Mended the same way. The islands' own homes (11 looked at) had none.
- **Boats:** no height of any bottom, beach or reef was touched. The tests of landings, of the near isle in the sea and of its leading marks are green.
- **It cannot come back unseen:** `GroundMapsEndTests` asks the near isle, 11 islands' homes and home in 40 worlds.

The bottom without its water, before and after, from about where the PC looked. (The bench's own sea is laid too coarsely to look down through.)

![The lagoon's bottom before and after](pictures/lane-bed.jpg)

## 2. The bare hill

**What one saw.** An island is made in steps: a stand-in, its own shape once it can be seen (25 km at the most), a finer one from 12 km off its shore, the whole island from 5 km. Only the
whole one had trees and its ground's true colours. So every wooded island was bare from first sight until it was whole, inside 5 km; whoever comes there at once,
as the Debug page's ship does at 1 km, sees it for the six seconds the making takes.

**Does 357eb0bec mend it? No.** It holds the island itself back until its leaves are painted, 10 s at the most, so that its woods do not change shape before the eye. Until then
the far shape stands there, and that was the bare one: with it alone the bare hill would stand as long or longer. It is not in this branch. The two do not touch each other's lines.

**Mended:**

- The two early shapes get the same trees by the same rules, and the ground's colours. Fifteen kinds of island of world 1 were looked at. Five have tall trees: mangrove, thorn and pines have up to 11% more of them than at the end, the downs 963 for 680, the jungle 282 for 213. Fields, paths and landings take those out later.
- The far trees were thin parasols, far smaller than the real crowns. They are now as wide and as deep as the real ones, and round where the tree is.
- Where the island itself comes when one is near already, its far shape goes out over it in 1.5 s and not in one frame.
- **No longer wait:** laying the trees takes the worker 0.01 to 0.05 s, 0.11 s on the largest looked at. The island itself comes when it did.

The jungle island the PC sailed to, from 1 km, drawn larger: the island itself, its first shape before, its first shape now.

![The jungle island](pictures/hill-jungle.jpg)

At the PC's own eye: before, now, and the island itself.

![At the PC's eye](pictures/hill-at-the-pcs-eye.jpg)

The downs, in the same order as the jungle:

![The downs](pictures/hill-downs.jpg)

**Where the far shape gives way to the island (2.2 km), whole islands** (`far-near.mjs`, side 0; the outline in dots, 1.5 at the most allowed):

| | Outline before | now | Colour of the slopes before | now (4 allowed) |
|---|---|---|---|---|
| Jungle, noon | 2.1 | **1.03** | 8.2 | 5.9 |
| Jungle, low sun | 2.1 | **1.03** | 9.7 | **11.2** |
| Pines, noon | 0.65 | **0.47** | 4.7 | 4.5 |
| Pines, low sun | 0.65 | **0.47** | 5.1 | **5.8** |

## What is not right

1. **Neither was seen in Unity.** The going out in 1.5 s is held by a test of its rule only.
2. The colour of the slopes still drifts more than the check allows, as before, and by a low sun a little more than before: on the jungle island the far rock is darker than the near.
3. Worn cliffs carry far trees where the island itself has bare rock.
4. The far shape costs more triangles: the jungle island 12,000 for 5,000, the downs 21,000 for 7,000. Frames were not measured.
5. `RaisedTheSameTests` was red for 19 near isles and 20 cities before this work and still is. The 15 isles and three cities compared give the same digests with and without it. Home's 20 were green and are retaken: only its ground's look moved.

## What comes next

- The PC: the near village from above and from its beach; "Sail to the nearest worn island" from 1 km; then a wooded island from 6 km to 2 km without a jump, and the frames there.
- Then the colour of far rock.

## Checks

`Tests.Far` 60, `Tests.Landplan` 8 picked, `Tests.Islandmaker` 102 picked, `Tests.Look` 10 picked, `Tests.Integration.Sailing` 3 picked, and in `Tests.Integration.Islands` the 163 and 49 picked and home's 20: green.
The compile without Unity: all 88 assemblies. The lint: no errors. No shader was touched.
