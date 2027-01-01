# Great outcrops one would stop at (brief 684)

**No Unity was here.** Every picture is the game's own shaders on the ashore bench. Nobody has seen this in the game, and no graphics card has timed it.

## In short

1. **The gables, tents and pyramids are gone.** A great rock (4.7 m wide and more) is now three to six squat blocks in tilted beds. One block hangs a little over the bed below, the next leaves a mossy ledge. Where triangles allow, one block has slid off below the mass, with rubble round it.
2. **Strangers chose the new rock 17 times of 27,** and all three would walk up to a new one. **That is better, not a triumph:** two of the nine views still lose to the old rock with every one of them.
3. **No island is dearer than before 667.** I counted 123 islands of world 1 and the forest islands of worlds 1 to 8. The forest island as it stands has 53,556 triangles of rock, exactly what it had before 667.
4. **A player can get off every one** of the 384 great rocks on those eight forest islands, by a check that climbs and jumps on a fine grid. A rock that would hold somebody is piled again as it is made.
5. **No stone has moved.** All 1,342 rocks of the forest island keep place, size and turn. Home and worlds 1 to 20 keep their prints.

**Look first at** `2-before-and-now.jpg`, `6-another-island.jpg`, `1-beside-three-photographs.jpg`.

## Beside the photographs: what ours lacked

| In the photographs | Now |
|---|---|
| Beds and joints through all blocks of a mass | yes, along the very lines the shader paints its cracks on |
| A block slid off and lying below | yes, on islands with triangles for it |
| An overhang, bare earth and dry leaves under it | small ones; the ground's own bare earth and leaves (676) lie there, nothing was added |
| Moss as a thick cushion on every ledge | moss on every ledge, with a shaded rim, hanging over some edges; **it is paint, not a cushion** |
| Rubble at the downhill foot | up to four stones; none where an island is short of triangles |
| A tree with its roots over the rock | **not done** |
| Rounded, chipped edges | **the largest thing still missing** |

## Made by the cliffs' rule? Tried

The rule that breaks 656's cliffs, shrunk to a rock of 6 m and skinned on a grid (`7-the-cliffs-rule-tried.jpg`):

| Grid | Triangles (lava, sandstone, granite) |
|---|---|
| 1 m | 170, 175, 142: a plain lump, no beds |
| 0.5 m | 638, 582, 545 |
| 0.25 m | 1,845, 1,670, 1,608: beds and hollows show |

A great rock may have about 118. So the skin is out of reach. What is taken from the rule is how it breaks: shared leaning joints, tilted beds, and each block standing back, turning and tipping by a little of its own. The blocks are cut by planes, and faces hidden between two blocks are left out.

## What it costs

- **Triangles:** great rocks are laid last and share what the island's other rocks left over. The forest island was thought to have 1,870 to spare; with its trees standing it has 1,101. To make more room, the broken basalt columns have about three triangles fewer each.
- 683 had not pushed its counting, so I took nothing beyond that.
- **On other islands great rocks are plainer:** half of them have 86 triangles or fewer, the poorest 65. They lose their rubble first, then corners, then a block. My first version was up to 30% too dear on 77 of the 123 islands; a test on 14 of them now holds this.
- **Sums a dot,** ground and rocks: 4,471, 4,649 and 4,904 at three places, where it was 4,563, 4,678 and 4,904. Reads are the same.
- **From afar** the forest island's rocks of 2 m and more have 12% more triangles than after 676.
- **Making them takes longer,** on the worker: 460 ms in place of 330 for the forest island, about 300 in place of 130 for an island with 135 great rocks. The game's Mono may take two to four times that. The memory asked for is as before (410 MB, was 407, for the island that is measured).

## What strangers said

Three fresh readers a round, sides mixed, told nothing.

- **Round 1: 12 of 24.** "Stacked crates", "an armchair", "a blank square wall". I wore the tops down, bulged the walls and shortened the overhangs.
- **Round 2: 18 of 27.** But the count of triangles on other islands then forced a rebuild, which gave every rock another shape.
- **Round 3, on those shapes: 17 of 27.** All three chose the new at outcrops 9, 14, 3 and 4 (from one side); all three chose the old at 4 from the other side and at 10. Favourites: outcrop 14 twice, outcrop 9 once.
- **After round 3** I gave the forest's stone its lighter tone and dark creases (until then they were never drawn there), and laid rocks on level ground lower. **No stranger has seen that.**

## What is not right, worst first

1. **Edges are too straight and faces too flat.** Every stranger said so, of old and new alike. Rounding needs triangles or a new trick in the shader.
2. **Some masses still look stacked, not broken:** outcrop 0 from its front (the slid block is a cut-off pyramid), outcrop 4 from below, and the last rock in `6-another-island.jpg`, a big block on a small one, no better than what stood there.
3. **The foot.** Soil is painted a little way up the stone, but a dark hard line often remains uphill, and under some blocks a black gap.
4. **Shaded basalt is still very dark,** though less than it was.
5. Lichen lies as evenly as before and does not follow ledges.
6. One pocket between two rocks can hold a player on the forest island of world 6; it was there before.

## Proved, and not

- New: `CragBlocksTests` (nobody looks into a hollow rock, broad and within its place, plainer where poor, no island dearer, nobody kept). `RockFormTests`, `FootMapTests`, `ForestIslandTests`, `FarWoodsMatchTests`, `BigIslandTests`, `StandsSoonerTests` and `WhatGivesItAwayTests` pass, and the twenty worlds.
- All 88 assemblies compile, and the 24 shaders that share these files, for Windows and the Mac. The lint has no errors.
- **Kept table taken anew:** the forest line of `IslandRocksTests`. The home and wreck lines are untouched.
- **Fail here and on 676's branch alike:** both forms of `AnIslandReadFromItsFilesIsTheSameAndACutFileIsNone`, and all 60 prints of `RaisedTheSameTests` (I ran 40 of the 60 on 676's branch: all failed there too). The 20 prints of the home island are the same on both branches; the near isles' and great cities' prints have rocks in them and want taking anew once 667, 676 and this are merged. I left them.
- **Not run:** the whole of every project, and the other long tests. 
- The check for places that hold somebody is my own, on two grids of 12 cm. It is not the game's walker, and I ran it on forest islands only.

## What comes next

1. The PC: walk up to outcrops 9, 14 and 4 on the forest island and climb them; time a frame and the making of an island.
2. Rounded edges in the shader for great rocks, from what a corner already knows of its nearest edge.
3. If 683 finds room: 20 triangles more a rock would chip the corners.

## The photographs

Wikimedia Commons turned this machine away (429) and Geograph shuts out this kind of reader in its robots file, so I read neither. All three are from the US National Park Service, credited as its pages do; the pages state no licence beside the picture.

- "Hike the Ledges Trail", NPS / Tim Fenner: https://www.nps.gov/thingstodo/hike-the-ledges-trail.htm
- "8-Mile Loop Trail", NPS Photo / John Zuke: https://www.nps.gov/thingstodo/8-mile-loop-trail.htm
- "Glacial Erratic on the Forest Loop Trail", NPS Photo: https://www.nps.gov/places/glacial-erratic-forest-loop-trail.htm

## To draw it again

    node tools/ashore-bench/bench.mjs draw 1 forest <folder> --plants --underfoot --size 1000x562 --hour 10 --eyes "stoneOutcrop9:4:110,stoneOutcrop14:3:180,stoneOutcrop4:7:180"
    node tools/ashore-bench/bench.mjs draw 1 537460720 <folder> --plants --underfoot --hour 10 --eyes "stoneOutcrop12:7:200"
