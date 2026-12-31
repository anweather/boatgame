# The rock without columns, in the fifth play build (656)

`-no-columns` is on in all ten start files of the fifth build, and still off in the game itself. Branch `stack/no-columns-on-five`: the finished fifth build (648) with 636's rock joined in.
Pictures are drawn by the ashore bench with the game's own shaders. **Nobody has opened this in Unity, and no frame rate is measured.**

## Look at these first

Today on the left, now on the right, the same place and hour.

![](1-sandstone.jpg)
![](3-granite.jpg)

The far shape on the left, the island itself on the right, both from 2.2 km:

![](7-from-2200-m.jpg)

The others: [the sandstone from the sea](2-sandstone-from-the-sea.jpg), [dolerite](4-dolerite.jpg), [lava](5-lava.jpg), [geode rock](6-geode-rock.jpg), and [the three islands about 500 m off the shore](8-from-500-m.jpg).

## What the brief asked, and where it stands

| | asked | now |
|---|---|---|
| 1 | both looks joined, none lost, the word in the start files | done; the valley's rock file is the same byte for byte |
| 2 | the places that hold somebody, the slit, the four islands not asked | nearly: seven of 636's eight islands and three of the four not asked hold nobody, and the slit is gone; two small places are left on those, and one was found elsewhere |
| 2 | paths stopped as few times as today | yes on every island walked, world 1 only |
| 3 | granite's torn teeth, geode's upright grooves | both mended; the sandstone's torn bed edges too |
| 4 | dolerite's extra time halved | yes against the build as it was; **no against today's rock, which became quicker too** |
| 5 | the far shape made from this rock | the steps and the outline agree; **thin bands and overhangs do not show from afar** |

## What is right

- **The torn teeth had two causes.** Under granite, the rock beside a steep path was let go at a different height for each piece of the path; it is now held by the ground there. On all beds, a guard pushed the skin outward wherever stone was thin, as 654 found; it is off for this rock. The test that shoots rays at the rock still passes, and a cliff has 2 to 5% fewer triangles for it.
- **Geode rock's grooves** were painted runs of water, dead straight. They bend now.
- **The far shape** has a finer net where the rock is broken, and its points move to the rock's rims as 657's do. From 2.2 km, beside the island itself:

| | outline off, before this rock was told to it | now | colour apart by noon, before | now |
|---|---|---|---|---|
| sandstone | 2.6 and 3.2 dots | 0.6 and 1.0 | 15.9 and 10.8 | 2.7 and 3.6 |
| dolerite | 0.6 | 0.4 | 5.6 and 6.6 | 1.2 and 1.5 |
| granite | 1.4 and 1.3 | 0.6 | 3.0 and 3.3 | 2.9 and 2.8 |
| lava | 2.2 and 2.1 | 1.7 and 1.5 | 3.0 and 2.9 | 2.7 and 3.0 |

  Two sides of each island. The limit for the outline is 1.5 dots. Some of the gain in the outline is 657's.
- It costs 9,000 to 36,000 triangles on the bird mountain, 8,300 to 18,700 on dolerite, 6,900 to 10,000 on granite, and 0.9 s in place of 0.7 to 0.8 on the worker for the greatest.
- **Fewer draws than today** near every cliff asked: sandstone's foot 250 to 234, granite 215 to 204, lava 538 to 521, dolerite 361 to 324, geode rock 687 to 636.
- **Quicker to make**, and the same to the bit after that work. Processor time for the pieces round the greatest wall, 1 m and half a metre:

| kind | the fifth build before this | now, without columns |
|---|---|---|
| lava | 870 and 2790 ms | 620 and 1800 |
| sandstone | 380 and 1410 | 300 and 920 |
| granite | 400 and 1290 | 350 and 1200 |
| geode rock | 1400 and 4010 | 1190 and 2970 |
| dolerite | 130 and 300 (pipes) | 190 and 480 |

- **A body walks the paths** (times stopped, today then now, world 1): bird mountain 6 and 5, geode 16 and 16, pines 2 and 0, cone 16 and 14; the same number on ash, moor, organ, palms, rust, thorn, bamboo and glowmoss.

## What is not right, worst first

1. **Three small places still hold a player**, on 3 of the 42 islands asked:

   | world/key | where | size |
   |---|---|---|
   | 6/539426912 | (-43.9, 46.7, -224.9), 3.7 m deep in rock | 0.6 m² |
   | 6/536281136 | (-465.9, 198.9, 299.4) | 0.4 m² |
   | 1/537591888 | (1053.6, 8.7, 324.6), on plain ground, not rock | 0.3 m² |

   The first turned up in the last hour and is not mended. Of the 42, 15 were asked on the very last build and 14 of those hold nobody; the other 27, the first two of this table among them, were asked just before the guard on thin stone was taken off, which moves the skin by some centimetres. Islands 636 asked and I did not are not known to be as they were.
2. **Dolerite is still slower than today's pipes.** The pipes became quicker by the same work (110 and 170 ms), so it is 73% and 182% over them. Against the pipes as they were it is 46% and 60%, from 92% and 143% at the join.
3. **From afar the thin bands of the sandstone are missing, and granite stacks by the shore look grooved** where they are round close by. A net of heights cannot hold an overhang.
4. **The lava's outline is still just over the limit**, 1.7 dots.
5. **With the word off, today's cliffs differ a little from the fourth build** at some cleft edges on sandstone, granite and geode rock. It is one line, 636's mend of an accident of 618; I kept it, and showed it is the only difference.
6. Some metres of shore lie over 40 m from a way out of the water: 1 to 4 single metres on eight of the 15 islands asked last.
7. A few small torn edges are left on granite.

## Three tests fail, and failed before

`AStartStandsWhereThePageSays("B")` (the slip lies elsewhere than the page says) and `AnIslandReadFromItsFilesIsTheSame` with both its values (four files kept where two are expected). They fail alike on 648's own last commit, so I left them; **they are 648's to settle.**

## Not done

- The tests over many seeds (`Long`) and the whole of `Tests.Integration.Islands` were not run; only its classes about the far shape, the starts and the raised cliffs.
- The paths of the jungle, and of worlds 2 to 6, were not walked.
- The times above and most walks are from before the guard was taken off; the bird mountain, geode and pines were walked again after it, with the same result.
- The pictures from 500 m are from before it too.
- No strangers were asked.

## What comes next

- Start the build in Unity once: the frame rate at a bird mountain, and the first sight of a cliff.
- If the bands should show from afar: draw the rock's own coarsest skin as the far shape in place of a net of heights. That also gives the overhangs.
- Ask the other islands with `noplaceholds ask <world>/<key>`, a night's work for a machine.
