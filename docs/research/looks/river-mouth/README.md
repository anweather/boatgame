# Where a river meets the sea (brief 628)

On the Valley Island the river's water ended in a sawtooth on the beach, right where one lands. It does not any more, there or at any other river or
brook of worlds 1 to 6. With `-river-to-follow` (rivers) and `-gravel-streams` (brooks), as before; nothing new to switch on.

**Look first at** `1-the-mouth-today-and-mended.jpg`.

| Picture | What it shows |
|---|---|
| `1-the-mouth-today-and-mended.jpg` | the mouth from 2, 10 and 40 m up, today left, mended right |
| `2-sea-low-and-high.jpg` | the same with the sea 35 cm lower and higher |
| `3-an-ordinary-island.jpg` | a pine island's river and brook (world 1, 538116144) |
| `4-the-games-own-sea-runs-up.jpg` | the game's own sea in this mouth: a light wind left, a strong one right; the river is only painted dark on the sand here |

## What it was

The bench showed it at once. Three faults lay on one another:

1. **The sheet was cut by the river's level.** Where that fell under 2 cm the water stopped, in half-metre squares, though the wet sand beside it stood higher and was drawn dark. That is the sawtooth.
2. **The water stood in the air.** Beside its channel the sheet lay at the river's height over beach that is lower: the dark slabs left and right of the river.
3. **It was gone before the sea.** It faded between 34 and 3 cm above the sea, so dry sand lay between the river and the water.

Brooks had the second fault too: past the shore their ribbon went on over deep water.

## What a real mouth looks like

One photograph, at eye height: a creek over Myrtle Beach at low tide, on the page of a University of Kentucky geomorphologist,
<https://www.as.uky.edu/node/245018>. The water is a hand deep and clear, the sand's own colour shows through, it wrinkles in small braids, and there is no edge anywhere: it
thins until it is wet sand. The page says why it braids: loose sand with no plants holds no bank. It names no licence, so the picture is **not in this
folder**; open the link beside picture 1, top right. No second photograph was had: Wikimedia Commons' robots file shuts its search to programs, and the other pages
found refused a program or set terms on it.

## What was done

- Over its last sand a river grows up to twice as wide and thins to 17 cm, parted by bars that lie along it (`LandPlan/Rivers/RiverMouth.cs`).
- Where the beach is lower than the river, the water lies on the beach and goes down with it. Beside the channel it never stands over lower sand.
- The sheet goes on under the sea's edge and fades there, and wherever a sheet has to stop, its last half metre fades.
- No tree grows on the sand of a mouth.
- The valley's kept rock (`rock.bin`) is made anew for the changed ground.

**Tide:** the game has none; the sea stands at one height. The bench can now raise and lower it (`BENCH_SEA_HIGH`), as a check. If tides ever come, a low one would leave some metres of dry
sand between the river's end and the sea, for the fade goes by a fixed height.

**Waves:** the game's own waves already run up over the river's thin water, in tongues, and stop. Nothing was painted for it. The bench cannot draw that sea and the river's sheet in one picture.

**The plume was tried and left out.** The sea has a brown stain for streams after rain. Used faintly here it costs 6 in 100 more at every dot of the sea (6,737 sums for
6,351) and only dulled the green. This river is clear, so there is little to see.

## Counted

Metres of water's edge that show at a mouth or on sand (`ashorelaid.dll sheet-edges valley 1 2 3 4 5 6`, both by the same measure):

| | today | mended |
|---|---|---|
| Valley Island | 403 m | 0 |
| worlds 1 to 6, 558 rivers and islands' brooks | 30,700 m, at 461 of them | 6 m, at 5; the longest 1.5 m |

What it costs, at the three eyes of picture 1:

| | today | mended |
|---|---|---|
| sums at a dot of river water, 2 / 10 / 40 m | 3,612 / 3,674 / 2,980 | 3,546 / 3,840 / 3,075 |
| share of the picture that is river water | 43 / 11 / 9 % | 46 / 17 / 10 % |
| triangles of all the valley's river water | 222,270 | 224,452 |
| laying all of it | 110 ms | 105 ms |

So the shader costs the same a dot; there is more river to draw, most from 10 m up. These are counts, not frames.

## What is not right yet

1. **Not seen in Unity.** This is the bench's word; its sea is a stand-in.
2. A few tufts of beach grass stand in the wet sand (picture 1, top right). They come from the islands' beach planting, which does not know the river is wider.
3. On the pine island, where two bends of a river lie close, the beach has a fold of about 35 cm. It was there before.
4. The brook in picture 3 was not at fault and looks much the same. The bench's sea still fills its last pool in cornered patches.
5. Inland, 505 m of the valley's wet bank still end in a faint edge (1,602 m before). On sand there is none.

## Checked

`RiverMouthTests` and every river, brook, valley, isle file, gravel and torn fall test beside it (146), and `IslandMouthsTests`, `IslandRiversTests`, `RiverNearTests`, `RiverWalkedByABodyTests` with
the brooks' (35) pass. `IslandMouthsTests` looks at one island in six of each world and forgives 2 m; the bench looks at all. `RaisedTheSameTests` (60) pass: with the switches off every island, home and city is what it was.
The older compiler Unity uses takes the shader too. All 87 assemblies compile as Unity does it; the lint ends "no errors".
The curator's commit 486653d99 is taken in, and its rule (a shader's word declared once in a pass) finds nothing here.
`TornFall*` and the fall's part of `RiverWater.shader` are untouched.

## Next

1. On the PC, `4 The Valley Island river.cmd`: land at the mouth, look down at 2 m, and wait for a few waves. Look for a line where the river meets the sea.
2. Beach grass kept off the wet sand.
