# The great fall as it stands in the game (688)

Built on the sixth play build with the PC's last mends of the fifth. 31 December 2026.
**Nobody has opened this in Unity, and no frame rate is measured.** The pictures are the test bench's, with the game's own shaders, from the same nine places as the fifth build's list. Left the fifth build, right now.

![](1-sea-gorge-close.jpg)
![](2-behind-nook-rim.jpg)
![](3-above-low-sun-night.jpg)

The way out on the far side, from below and from across the gorge:

![](4-the-way-out.jpg)

The Valley Island's falls, before on the left:

![](5-valley-falls.jpg)

## What was asked, and how it stands

| Asked | Now |
|---|---|
| 1. No posts, no ribs | None from the nine places. The posts went with 656's rock, which the sixth build has on. The ribs were the island's coarse grid showing in every steep cut: the hills round the gorge are now laid even first, and the gorge's walls turn into the hillsides |
| 2. The blue oval | Gone. The pool's bed lay lower than the sea, so the sea's own water showed through. The bed now stays above it |
| 3. The way out | Broken ledges up the outside of the wall onto the heath. The player's body, by program, walks the whole path both ways in worlds 1, 2 and 8. No step needs a second person; two can still help each other |
| 4. The fire | Whoever keeps the world works it out and tells the others; a friend can light it alone while the keeper is far away; whoever joins later sees it; a save holds it burning or burnt down. The burnt sticks then lie no longer in the ring. Tested without a network, not between two games |
| 4. The page under the stone | **Not done.** The game has nothing yet that is taken up and read, so it is not small |
| 5. The smooth green hill | By the start file and the Debug page's row, the island's own far shape is made before the ship is put there, for 1.2 to 1.3 s more waiting here. Its cliffs are asked for with it. Whoever sails there meets it as any island |
| 6. The Valley Island | The gravel on the rock behind the falls is gone, and the grey patch: it was mist where no water falls |

## What it costs

**Not "no dearer" everywhere.** The gorge's wall is longer and the cliffs' own rock now stands nearer.

| | The fifth build | The sixth, before this | Now |
|---|---|---|---|
| Stones and rock by the river, triangles | 223,753 | 223,753 | 237,366 (+6%) |
| Cliffs, draws, from the seven places by day | 143 to 156 | 123 to 136 | 128 to 152 |
| Cliffs, thousand triangles | 28 to 42 | 29 to 35 | 33 to 43 |
| Plants, thousand triangles | 33 to 181 | 33 to 181 | 44 to 193 |

Share of the picture that each kind of rock is drawn on, the sixth build and now. The sums for each dot are nearly the same, but for the cliffs seen up the gorge (8,049 and 9,494):

| | The gorge's rock | The cliffs' rock |
|---|---|---|
| up the gorge | 40% and 49% | **10% and 25%** |
| close by | 71% and 70% | 15% and 15% |
| behind the water | 51% and 50% | **18% and 40%** |

The cliffs' rock is the dear one, about 9,000 sums a dot. These shares count dots before the nearer rock hides them, so the true cost is less; the PC must say how much. The fifth build ran at 153 frames a second up the gorge and 166 behind the water.

## What four strangers said

Three saw it first, with a level rim, courses of one height and a row of like scoops for the way out. "A dry-stone wall", "a castle bastion", "melted egg cartons". After that the beds dip one way through the whole gorge, differ more in height, and the ledges differ in height and are flatter. A fourth then saw six of the nine places: **still masonry**, with a kerb round the rim. After that the rim was broken by notches; nobody has seen that one. All four praised the view out through the falling water.

## What is not right, worst first

1. **The gorge's walls can still be taken for laid stone,** and little fallen rock lies at their feet. The rim's last change is unseen by strangers.
2. **The cost above:** behind the water and up the gorge more of the dear rock is in the picture.
3. **From inside the gorge nobody sees that there is a way up.** One stranger said so.
4. The ledges still look a little like a stair, brown and smooth, where broken rock was asked for.
5. The page cannot be taken up.
6. Two short thin slivers of rock stand where the cliffs' rock meets the gorge's end, on the sea side.
7. The slope below the way out is bare brown earth.
8. The island's far shape shows flat cliffs without beds until the island itself stands: see [first sight](6-first-sight.jpg), far shape on the left.
9. The white strips on the sea cliff look pasted on. They are the cliffs' own and not touched.

## Proved

| | |
|---|---|
| The path walked by the body, there and back, worlds 1, 2, 8 | whole, on the last code; a new long test, `GreatFallWalkTests` |
| Places that hold a player, the fall's whole island in world 1 | none, on the last code |
| The falls, the rivers, the made islands, the fire | 102 of 102, on the last code |
| The land's plan: rivers, falls, gravel, ground, the valley | 324 passed and none failed when the time ran out; not the whole of them |
| Homes, near islands and cities of twenty worlds, the same to the bit | 59 of 59, before the last changes to the gorge's rock |
| Everything together 29, the land 380 | green, before the rim was broken; the fall's own two of them again after |
| All 88 assemblies as Unity compiles them; the lint | compile; no errors |

**The whole of the islands' tests did not end** in 25 minutes and says nothing. No shader was changed.

Two tests ask less than before. The path's test in `GreatFallTests` allows a step of 0.95 m on the far side, where it allowed 0.45, and no longer asks there for rock at head height: the walk by the body asks both, and on the real island. The test of the beds' edges asked one column for no edge over 0.35 m; it now asks nine columns for 80% of theirs. The old rock had 82% by that measure.

## What comes next

- The PC: start file 10, the frames behind the water and up the gorge, a friend lighting the fire.
- If the frames fall: let the cliffs' rock begin farther from the gorge again (`CloseTo`, `RockOffTheWay` in `GreatFall`).
- Fallen rock at the walls' feet, and two or three great faces without beds.
- Something to take up and read, for the page.

## To do it again

    node tools/ashore-bench/bench.mjs draw 1 537591904 <folder> --river --worn --plants --underfoot --torn-falls --great-fall --cliffs --layers --old-land --gravel-streams --life-first --land-first --no-columns --hour 8.5 --eyes "w-6:33:14>-34:27:13"
    dotnet <build>/ashorelaid.dll great-near 1 <file.ppm> 60 -old-land -worn-valley -river-to-follow -land-first -torn-falls -great-fall     (the gorge from above, a band a metre)
    dotnet test core/Tests.Integration.Holds --settings core/Tests/long.runsettings --filter GreatFallWalkTests
