# Paving in the material library, with a dial for its age and one for its upkeep (#1769, brief 487)

Drawn without Unity by the test bench, with the game's own shaders, light, grass and plants. **Not seen in Unity, and no time on a graphics card was measured.**

- [standing.jpg](standing.jpg), [crouching.jpg](crouching.jpg): three ages by three upkeeps.
- [kept-to-forsaken.jpg](kept-to-forsaken.jpg): one road, well kept at its far end and forsaken at the near one.
- [open-sunlight.jpg](open-sunlight.jpg): the second setting, rounded cobbles on another island in open sunlight, grass either side.
- [other-layings.jpg](other-layings.jpg): flat flags of chalk, and rounded cobbles.
- [cave-before-now.jpg](cave-before-now.jpg): the city in the cave, before beside now.

## What to judge

- **Age:** newly laid is level and crisp, with fine joints. Worn has round rims, wider joints and darker tops. Old is sunk and tipped unevenly, with earth creeping over the lowest stones and moss where it is damp.
- **Upkeep:** kept is whole. Let go has grass in the joints at the sides and a stone or two loose or gone. Forsaken has hollows with the earth showing, weeds in them, and earth coming in from the edge. The middle stays clearest.
- They are two dials: an old road well kept is worn but whole, and a new one forsaken has crisp stones with gaps.

## How it is made

- **What one asks for:** a kind of stone and a way of laying it (`PavingSubstance`, `PavingLaying`: sunk stones, rounded cobbles, flat flags). Any of the library's stones will do; the cave's own is new, `SubstanceKind.CaveStone`.
- **Each stone is settled once, in plain C#** (`PavingLaid`), from the seed and its place. The shader only reads a small map of it, four bytes a stone, so the picture, the weeds and a foot speak of the same stones. A lower upkeep takes more stones and never brings one back; age takes none.
- **A foot:** `DropAt` says how deep the ground lies at a place, 7.5 cm at most. Nothing in play asks it yet.
- **Weeds:** `Growths` gives places, sizes and kinds (tuft, weed, flower). Whoever lays the road says which of the island's plants each is. Here: marram, meadow grass, bracken, scurvy grass, daisy, poppy.
- **The city in the cave** now takes its stones from the library's file. The compiled shader has the same instructions as before, and out of doors the cliffs' is the same to the byte. The pictures differ in under one dot in a thousand, as two runs of the same code also do. It has no dials yet: it asks for the plain worn, kept form, and pays nothing for them.

## What a dot costs

Instructions truly gone through, lighting and all, looking down at the stones from standing height. "Present" is the cave's paving drawn on the same road.

| | mean | 99 dots in 100 under |
|---|---|---|
| present stones | 3149 | 3745 |
| sunk stones, new and kept | 2760 | 3749 |
| worn and kept | 2953 | 3749 |
| old, let go | 3085 | 3749 |
| old and forsaken | 2834 | 3749 |
| rounded cobbles, dearest of the four | 3161 | 3749 |
| flat flags, dearest of the four | 2108 | 2526 |

- The dearest dot is 4 instructions over the present one, and cobbles are 12 over in the mean at one setting; otherwise it is under.
- **A missing stone costs no more than one that is there:** forsaken is cheaper than let go. It reads the map once or twice a dot, where the present stones read none.
- **Too far off for the stones to show:** some 1100, where the pattern is no longer worked out at all.
- **The near depth** is still a switch of its own (`_PAVING_DEEP`), not compiled in without it.
- **The plants are the real cost of a forsaken road:** 83 to 87 thousand triangles of them within 30 m in the sheet's pictures, against 18 to 27 thousand when let go and none when kept. They should be thinned or drawn near by only before a long road is laid forsaken.

## Where it could be used next

1. **The chalk city's streets:** flat flags of chalk, kept by the market and let go in the back lanes.
2. **The way to the forest island's old shrine:** old and forsaken, in the damp, so that one finds the road before the shrine.
3. **The rookery's slip and fish landing,** which its design already calls basalt-paved: sunk stones, worn, kept where the boats come up. Basalt would be one more kind of stone.

## What is not there

- Nothing in the game is laid with the dials yet; that needs a street's mesh with the distance to its edge at each corner (`Boat/Paving` says how).
- A loose stone tips; none lies thrown out beside its hole. There are no puddles.
- Cobbles lose their pattern some 18 m off, and the change can be seen if one looks for it, as in the cave.
- `BoneCobbles` (the bone city's street picture), the worn paths and `Overgrown` were looked at. The grass is brought to the road by the path kit. The other two do different jobs and are left alone.
- The two kept materials (`Paving found`, `Paving cut`) are there so a build has the forms; no scene names them yet.

## Checked

`Tests.Materials` 71 passed (35 are the paving's), `HollowCityTests` 21, `Tests.Kit` 195, `Tests.Paths` 38, `Tests.Look` 141, the bench's own 8. The other test projects were not run (`picked.mjs` asks for all 42, since the core's file list changed). Of the tools' own tests 8 fail, the same 8 as on the branch this was cut from. All 68 assemblies compile, and both shaders for Windows and Mac in every form. The lint ends "no errors".

The bench was broken on this branch (two of its parts used one name) and is mended: `node tools/ashore-bench/bench.mjs draw ... --paving <laying>:<stone>:<half width> --dials <age>/<upkeep>,...`.
