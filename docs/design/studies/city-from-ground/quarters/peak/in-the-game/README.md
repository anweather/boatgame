# The city above the clouds stands in the game (brief 359)

Behind a switch, off, and on no voyage: `-town peak-hanging`. **Nothing here has been seen in Unity.** What is below was raised, walked and counted by the game's own C# without it, and drawn by the
game's own shaders on the benches.

![](the-town-over-the-cloud.jpg)

## One command

```sh
node tools/make/town.mjs play peak-hanging <folder>     # after a build: writes the town's file (5 s) and a folder to double-click
```

By hand, with the file written (`town.mjs file peak-hanging`): start the build with `-town peak-hanging -town-start -new-game -aboard`. Add `-town-try <folder>` and it stands at the ten eyes by itself, turns about at
each, writes the frame times and takes the pictures. `-start-hour 12` for noon, `21` for the lamps.

One wakes in the basket, 742 m down in the grey, and rises for 74 s.

## Ten eyes, and what to look for

Metres are the town's own: x along the face to the east, up from the lift's floor (2,225 m over the sea), z into the rock.

| | Eye (x, up, z) | Look for |
|---|---|---|
| 1 | the lift's head: 153.9, 4, 87.6 | **On the way up:** no shake in the basket, the rope reaches the wheel, one can walk and look about, no jolt at the top. The step from the basket to the boards |
| 2 | the plank street: 141.5, 4, 92.4 | Air between the treads, no rock through them |
| 3 | the market: 105.2, 12, 89.2 | People sit on the boards, not in them. By night the rock over the stone houses is lit by their lamps |
| 4 | the goats' ledge: 75, 24, 92.6 | Slabs with dusty joints underfoot, close to and at a low sun |
| 5 | the hollow: 78, 14, 98.4 | How dark it is: the sky's light under the brow is the rock's own number, not measured against Unity |
| 6 | the dark stair: 48.4, 18.4, 107.6 | It is 0.96 m wide: does the body pass, does the camera stay out of the rock |
| 7 | the Lip: 26, 20, 111.2 | Walk off its end. Grey in under a second, set back at the lift's head after 2.7 s |
| 8 | the reader's bridge: 66.5, 24.8, 81 | The whole town. Does the rock change its fineness without a jump as one walks |
| 9 | the reader's bench: 61.4, 27, 70.6 | The picture above. The cloud against the foot of the pinnacles |
| 10 | the hung row: 155, 17, 94 | Look down between the houses: cloud, and no grey plain |

Then from a boat, 8 km off: a mountain of 3,230 m with a belt of cloud and some forty spires ([from the sea](../from-the-sea/README.md)).

## Is it fast enough

Not measured: no graphics card was here. Counted at each eye, the town the dearest of sixteen ways one can look, the rock the way the eye's name says, against the quarters of the great cities:

| Eye | Town, triangles | draws | Rock, triangles | draws |
|---|---:|---:|---:|---:|
| the reader's bench | 397 k | 162 | 424 k | 156 |
| the reader's bridge | 405 k | 163 | 413 k | 154 |
| the kite maker's rock | 405 k | 164 | 375 k | 139 |
| the Lip, looking back | 323 k | 122 | 380 k | 140 |
| the goats' ledge | 392 k | 168 | 296 k | 112 |
| the lift's head | 403 k | 187 | 226 k | 86 |
| *giants' landing, its dearest* | *1,725 k* | *269* | | |
| *fjord town, its dearest* | *1,240 k* | *377* | | |

So at most 821 k triangles, half the giants', and 318 draws, fewer than the fjord town's. The rock's draws are chunks before the game joins its coarse ones. The people's shapes are in neither column, 112 k at most.

- **To raise it:** the town's file is 3.5 MB and read in 0.1 s. The rock is not kept in a file, because it need not be: 3 s of work on four workers before the mountain stands, 9 s more behind one's back while
  it streams. `dotnet run --project core/Islands -c Release -- peak-rock` says all this again.
- **Memory:** 37 MB of the town as meshes (the giants' landing 106, the fjord town 213) and 16 MB of rock if every chunk were held at once, by corners counted. What the solids take once cooked is not in that.
- **No frame over 4 ms** is a promise nobody has checked: laying stops after 3.5 ms (5 before, for every town) and the rock after 1.2, but one step is never cut short. Look for the longest frame in `-town-try`'s file.

## Walked

On the very shapes the game collides with: 35 of 35 doors, 35 of 35 rooms, 34 of 34 ways, all from the lift's head (`PeakInPlayTests`). Where people walk, the town's file holds the finest rock, the one that is drawn. Walking there
in Unity's own body is yours to try.

## What broke at 2,250 m, and what was done

| | |
|---|---|
| The mountain one stands on counted as far away, and its far shape would have been laid half over it | Mended: height is measured over the island (`FarGrown.Over`) |
| An overcast under one still dimmed the sun, laid the clouds' shade on the town and rained on it | Mended: `AboveTheClouds`. Under the clouds nothing changes, field by field |
| The sea of cloud was slate by day and flat red after sunset | Mended, see below |
| The game's own fall: at most 14 m a second, so 160 s to the sea, unhurt | Here one is set back. What the voyage should do is question 3 of the guide |
| Far islands: 103 are kept from up there, 47 from a mast, mostly under the cloud | Left: the cost is not known |
| The sea far below, through a hole in the cloud | Not looked at |
| Shadows, voices | Go by the distance from the eye: nothing found by reading |
| Floating numbers | A quarter of a millimetre up there, a millimetre sideways, as at the other towns |

## The clouds

`feature/clouds-before-land` and `look/stand-over-a-storm` are merged (brief 379), **on the march this stack kept:** the one that does not wait stays out, for Unity's compiler gave up on it. Their own parts were laid into the older march by hand.

- The town raises its mountain in the sky (`TownInWorld`, `Sky.Raise`): the belt, the banner, the rain, and the lid that holds the fair clouds under it.
- **Build with `node tools/make/build.mjs --mountain`.** Without it a player's build has no shaders for this, as nobody else needs them, and says so in the log.
- **Who has no mountain pays nothing, but for one thing:** the clouds' and the sky's programs are the same byte for byte as before the two merges (`tools/peak-bench/off.mjs`). The cloud on home's own peak (`PeakCap.shader`) now asks at each step whether the eye is over the clouds, for everybody; read, not measured, and its picture from the sea should be the same.
- `-town-storm 15@212:0.9` with `-town-start`: a storm 15 km off, bearing 212, that size, over the town's sea of cloud. By night it flashes from within.
- On a Mac the clouds near this mountain, and a storm seen from above, are drawn and not computed, which was the slower way there. Look at the frame time.
- **On Windows first:** `node tools/check/unity-compile.mjs --shaders CloudPass,CloudsBefore`. The older compiler does not run here.

What it looks like: [from the sea, the market, home](../from-the-sea/README.md). What the way up and the crown would take: [the rest of the mountain](../the-rest-of-the-mountain.md).

## What is lost and won beside the page

![](beside-the-page.jpg)

Left the game's shaders on the bench, right the page. The sky of the first two is the bench's own, of the third the game's.

More: [the lift](lift.jpg), [the Lip](lip.jpg), [the ledge](ledge.jpg), [dusk](dusk.jpg), [night](night.jpg).

**Won:** the kit's own boards and stone, the game's sky, lamps that light the rock, slabs underfoot. **Lost, and what each would take** (hours are my guess):

| Missing | Would take |
|---|---|
| Cloth of nets, and the five kites with their strings | A cloth that moves in the wind: a shader and a component, 3 to 4 h, some 10 k triangles, 2 draws |
| Water in the gutters | The strips are plain numbers already; the gorge's water shader on them, 2 h, 3 k triangles, 1 draw |
| Harness, cap and its strip of cloth on the people | They wear the game's plain coat in the Tied's colours. The outfits exist (`People/Cities`), but no kept town uses them yet: 4 h, for every town at once |
| The grey round one's eyes in the basket | The game's clouds are thin where one is inside them: look first |
| Sound: gutters, ropes, the wind by where one stands | The recipes are in the core (`WindByShape`): 3 h |
| A wheel that turns, a lift one can ride down | 2 h |

Built because they mattered most: the lift, the fall, the lamps on the rock.

**Hardly looked at:** the mountain lower than 1,700 m below the town (`PeakMountain`), slopes made by sums and seen only from the sea. The people's movements are poses and walks, the page's hundred acts are not in the game.

## A stranger, told nothing

An agent, not a person, shown six pictures. Would walk there for the view from the bridge and for the night. First thing to mend, it said, was the ledge, "a blurry, blotchy smear like camouflage": since then it is slabs, and it was
not asked again. Not mended: ropes like poles, the awnings flat, the bean plants bare sticks, the near bridge unlit by night.

## Found on the way

- **The town in the caps cannot be kept by `town-keep`:** `kit.gillskin` is missing from a table (`CapLandingDrawn.Bodied`). No file of it was changed here.
- **The lint does not end with "no errors": three remain**, all counts of the island maker (files over 400 lines 57 for 56, long methods 370 for 364, statics 59 for 57). They came with `feature/peak-hanging-side`; the
  numbers are the curator's.
- **`TownKeptTests`, the long set:** 36 small places (farmsteads, hamlets, the near village) fail at once because nobody hands them over in that project. Every place with an isle of its own passes.
