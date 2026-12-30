# The valley's rock without columns, broken as rock breaks (#1770)

Behind `-river-to-follow -worn-valley` together, off by default. Worker 604, 2026-12-30.
Drawn by the ashore bench with the game's own shaders, from the rock a player's game would make. **Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these

The same eye in the three drawn pictures of a sheet. Now is at the bottom right.

![](3-at-the-fall.jpg)
![](7-the-crag.jpg)
![](8-the-fall-close.jpg)
![](9-the-river-above-the-fall.jpg)
![](10-three-ways-for-the-falls-wall.jpg)
![](1-from-the-lake.jpg)
![](2-from-the-boat.jpg)
![](4-over-the-bends.jpg)
![](5-at-5-m-from-a-wall.jpg)
![](6-the-great-cliff.jpg)

## What real rock does

From nine photographs (addresses below), by `tools/ashore-bench/edges.py` where a number is given, else by eye.

- **The great cracks lean.** At the two views of Linville Falls from its pool, half the steep edges are over 22 and 25 degrees off plumb; at Joshua Tree 27. The sea cliff has the most upright rock: 12.
- **The beds lie 6 to 16 degrees off level** (the middle value of each photograph), all the same way in one wall.
- **The gaps are very unlike.** In one picture the wide gaps between steep edges are 10 to 40 times the narrow ones.
- **The wall bulges and is undercut on one side only.** At Linville the right side hangs over the water, the left leans back. A great block juts out half way down; the water strikes it and leaves it.
- **The top edge** goes down in slanting steps of unlike length, with one high place. The water runs in a slanting notch, worn round.
- **At the foot** lie a few great blocks, tipped, and hardly anything of middle size.

## What was made

- **The fall's wall** is one mass split by a few great slanting cracks, then again by lesser ones: 40 blocks at the great fall, from 6 m to under half a metre. The left leans back and the right hangs over. A slab half way down is struck by the water. Three fallen blocks lie in the pool, moss grows below and near the water, ferns on ledges.
- **The crag** is one mass leaning west, over a low shoulder, going down to the east in uneven steps. Its cracks run aslant and meet.
- **Low rock by the river** is the same rock in rounded lumps in the turf.
- **The dark pit and the square hollow are gone.** Both came from short steep banks before the crag, cut as if they were cliffs. They are turf now.
- **The mountains** are the rock without layers, unchanged: a test compares the two place by place.

**Three ways for the fall's wall** (sheet 10). *Great masses, split by beds* is chosen: it has the large, middling and small shapes of the photograph. *Slabs* is busy with small pieces again. *Cracks* makes one round lump. The two others were drawn a little earlier and without the mountains' rock, and are not in the code.

## What the user saw, measured

The share of long edges within 5 degrees of plumb, by length:

| | without layers | the mix | now |
|---|---|---|---|
| the fall | 19% | 70% | **10%** |
| the crag | 19% | 75% | **4%** |
| the fall close by | 5% | 13% | 7% |
| the river above the fall | 17% | 28% | 3% |
| over the bends | 0% | 17% | 6% |
| from the lake | 14% | 15% | 13% |
| from the boat | 11% | 10% | 10% |
| the great cliff | 10% | 9% | 9% |
| at 5 m from a wall | 2% | 1% | 1% |

**The photographs: 0 to 13%.** Linville 1%, 6% and 0% (three views), Grotto Falls 0%, Joshua Tree 4%, the sea cliff 13%, Shenandoah, Acadia and the dark crag 0%. The last three have only 3 to 9 long edges each, so they say little.

**How even the spacing is** (0 a fence, 1 chance): the photographs 0.6 to 1.0, now 0.95 at the fall and 0.90 at the crag. **This number does not show the mix's fault:** the mix has 1.2 and 1.1. What sets the mix apart is that nearly all its edges are plumb.

The boxes measured hold rock alone as near as could be drawn by hand. Grassy Creek Falls was left out, because its threads of water were counted as edges.

## What it costs

| | the mix | now |
|---|---|---|
| the walls by all the rivers, triangles near / middle / far | 157 / 67 / 34 thousand | **62 / 26 / 8 thousand** |
| mountain rock always held, triangles | 54 thousand | 53 thousand |
| cliffs seen at the fall, triangles / draws | 401 thousand / 570 | 402 thousand / **572** |
| cliffs seen under the crag, triangles / draws | 477 thousand / 661 | 470 thousand / 658 |

- **Two to three more draws of the cliffs from five of the nine eyes** (one more from a sixth), under 1%. The brief asked for none. Triangles are fewer overall.
- The wait at the start is the same within what one run differs from the next (4.4 to 5.3 s once warm, both).
- No new form of a shader: the mix's paint for columns is gone, and the mended close paint kept its form as `_ROCK_CALM`.

## What is not right, worst first

1. No frame rate, and never seen in Unity.
2. The slab the water strikes is mostly hidden by the water. One sees the water thrown out, and a little rock at its side.
3. Close to the fall, on the left under the rim, is one flat dark recess with a straight edge.
4. On the left bank strips of bare earth show between the blocks, where the ground is steeper than the rock before it.
5. From the west the crag is a tall thin fin with a rather smooth face.
6. A dark hollow remains at the foot of the steep wall by about 183 east, 210 north. It was there before; its floor is filled so that nobody is stuck.
7. The fall's water is still a plain sheet: another worker has it. Here only where the slab throws it was changed.
8. No stranger ranked the pictures.

## What comes next

- The user says whether this is the valley's rock. Then `-valley-rock-plain` and `-valley-rock-flows` can go, with `ValleyChokesOfFlows`, the flows' page and `_ROCK_FLOWS`.
- The PC: `-river-to-follow -worn-valley`, the frame rate at the fall and under the crag, and two starts in a row.
- `RiverRock` could serve every island's falls. It is kept to this valley now.

## Checks

- Nobody stuck: the filling program was run again (583 small fills) and the test finds none.
- **The river walked by a body from its mouth to its spring and back, now with this rock too.** That test had only ever walked the river without the worn valley.
- The water keeps its full width; no block in any fall's way; none hanging in the air. The rock read back from its file is the rock that was made (the second start).
- Passed: the new rock 11, the valley 26, the worn mountains 12, rivers 44, broken cliffs 20, stone's layers 97, cliffs raised 20, island rivers 18, near river and walk 12. After the last change to the wall's shape only the new rock, near river and walk were run again.
- All assemblies compile as Unity would; both changed shaders compile for Windows and the Mac; lint, no errors.
- Not run: the long tests over many seeds; Unity's older compiler alone.

## The photographs

All from the US National Park Service and marked public domain or NPS photo there. Wikimedia Commons refused this machine ("too many requests"); geograph's picture host shuts out AI programs, so it was not read.

| | address | by |
|---|---|---|
| Linville Falls, the pool | https://www.nps.gov/npgallery/GetAsset/f7dcd8d4-c49c-45f3-886c-f5c65d60dc9e | NPS/A. Armstrong, public domain |
| Linville Falls, below | https://www.nps.gov/npgallery/GetAsset/d4163cdf-77e1-4427-b104-defe28e33e40 | NPS/A. Armstrong, public domain |
| Linville Falls, the overlook | https://www.nps.gov/blri/planyourvisit/images/LF_bill_bake_09.jpg | Bill Bake by its file name; licence not stated on the picture |
| Grotto Falls | https://www.nps.gov/places/grotto-falls.htm | NPS photo |
| Joshua Tree granite | https://www.nps.gov/npgallery/GetAsset/86f19645-88c4-496f-9950-e9f1afa1ab9b | public domain |
| Sea cliff, Wai'ale'ia | https://www.nps.gov/npgallery/GetAsset/1d1dc096-c0db-4612-ac46-1e46867cb599 | NPS/Hailey Shchepanik, public domain |
| Cliffs at Waikolu | https://www.nps.gov/npgallery/GetAsset/146c6f28-20ab-4d0f-9364-82b6da8560d8 | NPS/Hailey Shchepanik, public domain |
| Shenandoah greenstone | https://www.nps.gov/shen/learn/nature/greenstone.htm | NPS photo |
| Precipice, Acadia | https://www.nps.gov/npgallery/GetAsset/f70c257a-155d-451f-67dc-d9ee26a89bd2 | public domain |
| A dark crag (falcon) | https://www.nps.gov/npgallery/GetAsset/f919b695-155d-451f-6766-d50ee1f81a82 | public domain |
| Chimney Tops | https://www.nps.gov/npgallery/GetAsset/88a823d6-1dd8-b71c-0791-b5bfe54305cd | NPS, public domain |

Waikolu and Chimney Tops stand on the sheets only; they were not measured. Eight of the eleven are on the sheets.

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 valley <folder> --size 1920x1080 --hour 11 --plants --underfoot --river --worn --cliffs --layers --played --eyes "r0:104:4:1.7>0:83:0:2.4,@128:48:200>122:66:262,@104:22:147>112:19:158,@96:40:176>104:33:206"
    python3 tools/ashore-bench/edges.py <picture>@0.21,0.44,0.46,0.8+0.55,0.5,0.66,0.76

The mix is commit dc199ec9c. After a change to this rock: `worn-chokes`, then `worn-rock` (`core/Experiments/E1770`).
