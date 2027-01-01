# The islands' rock without columns, made ready (636)

`-no-columns`, still **off** by default. It goes on 618 (the look, judged yes) with 619 (nobody is held) joined in. Worker 636, 2026-12-31.
Drawn by the ashore bench with the game's own shaders. **Nobody has opened this in Unity, no frame rate is measured.**

## Look at these

![](1-sandstone.jpg)
![](2-three-rocks-in-shade.jpg)
![](3-beside-a-worn-gorge.jpg)
![](4-all-switched-on.jpg)

## What the brief asked, and where it stands

| | asked | now |
|---|---|---|
| 1 | the fine pieces near a player quicker to make than today's | yes for lava, sandstone, granite and geode rock; **no for dolerite** |
| 2 | nobody is held | nearly: 66 of 74 islands hold nobody, 8 have places of a few square metres; **paths on steep rock are worse than today on two islands** |
| 3 | lump on a neck, straight grooves, grey faces alike, cliffs beside a gorge | all four mended |
| 4 | sandstone in thin beds, with shelves and sea caves | made, and kept: both strangers preferred it |
| 5 | no more draws than today | fewer at all ten eyes asked |
| 5 | with worn land, the worn valley and the second look | drawn together; two things found, one mended |

## 1. The time a fine piece takes

Processor time for the pieces round each island's greatest wall, today's build beside this one.

| kind | 1 m pieces: today, now | half-metre pieces: today, now |
|---|---|---|
| lava | 1285 to 1020 ms, **-21%** | 4310 to 3030, **-30%** |
| sandstone | 570 to 530, **-7%** | 2065 to 1610, **-22%** |
| granite | 585 to 590, +1% | 2095 to 1880, **-10%** |
| geode rock | 1910 to 1870, -2% | 5535 to 4960, **-10%** |
| dolerite (was organ pipes) | 215 to 350, **+63%** | 525 to 940, **+79%** |

- **Dolerite is slower because today's pipes never overhang**, so nothing in them is ever asked whether it hangs. Leaning rock must be asked. It is still the cheapest of the five: a tenth of a second a half-metre piece.
- What was slow was not the new rock's sums: a long record was filled for each of millions of places asked only "rock or air". They are asked in short now, a mass is found once a stretch going up, and what hangs is asked with half the memory.
- **None of this quickening changes the shape:** it was held to the bit after each step, and tests hold the short way to the long one.
- Part of it speeds up today's rock too: 7 to 26% when the switch is off.

## 2. Nobody is held

The greatest island of each of 13 kinds in worlds 1 to 6, asked by 619's program with the whole game's words and `-no-columns`.

**66 of the 74 islands asked hold nobody.** The other 8 have 10 small places between them, 10.4 m² in all:

| world/key | kind | places | area |
|---|---|---|---|
| 2/537853856 | bird mountain, sandstone | 3 | 4.0 m² |
| 1/538509248 | cone, lava | 1 | 2.3 m² |
| 3/538247184 | bird mountain, sandstone | 1 | 1.6 m² |
| 2/537591872 | dolerite (organ pipes) | 1 | 1.1 m² |
| 3/539295696 | rust, sandstone | 1 | 0.4 m² |
| 5/537460592 | jungle, lava | 1 | 0.4 m² |
| 1/537591888 | dolerite (organ pipes) | 1 | 0.3 m² |
| 1/537722720 | jungle, lava | 1 | 0.3 m² |

- **Not asked: 2/536674176 (jungle), 3/539295760 (cone), 4/539033648 (pines), 6/536281136 (cone).** They ran out of time on a machine with other work on it.
- On 19 islands a few single metres of shore (6 at most) lie over 40 m from a way out of the water. Today's rock was asked on two islands only and had none; the new rock has one on one of those two.

- **The fault underneath:** when a great piece of rock falls, its room is kept as "fallen". Stone laid there afterwards, to let a player out, was taken away again as fallen too. Leaning rock drops many such pieces, today's hardly any. The bird mountain of world 1 held a player in 18 places (58 m²) before this mend, and in none now.
- The second look also takes each pocket once and goes on until it finds no more. **It takes longer for it:** 21 s on the bird mountain, 86 s on the greatest jungle island where today's rock takes 47 (four cores, .NET). It runs once an island, after the island stands, and is kept in its file.
- On two islands of world 4 the program says one could fall through at one spot, where today's rock has none. At (-126.6, 156.9, 931.6) on 535232608 I looked closely: it is the narrow end of a low cave with rock behind it, a false alarm as far as I can see. At (71.9, 21.6, -143.9) on 536018896 there is a slit where rock and turf meet, a quarter of a metre at most, narrower than a player. **It is not mended.**

**A body walks the ways** (new: `noplaceholds ways <world>/<key>`): from every landing to the nearest way, then along every way and back, with no jump.

| world 1 | legs of 12 m | stopped, today | stopped, now |
|---|---|---|---|
| birdmount 539164656 | 437 | 6 | **11** |
| cone 538509248 | 569 | 16 | 14 |
| ashgarden 537853968 | 264 | 1 | 1 |
| moor 538247280 | 855 | 1 | 1 |
| organ 537591888 | 723 | 4 | 4 |
| pines 537329776 | 705 | 2 | **3** |
| palms 537984912 | 475 | 7 | 7 |
| rust 539164688 | 1472 | 4 | 4 |
| thorn 538378160 | 577 | 1 | 1 |
| bamboo 534314976 | 695 | 3 | 3 |
| glowmoss 534839408 | 911 | 1 | 1 |
| geode 535494768 | 1205 | 16 | **35** |

Twelve of the thirteen kinds, in world 1 only; the jungle's and the other five worlds were not walked.

- Today's rock stops it too, where a way climbs steeply or runs under the sea. What counts is the difference.
- **Worse on the geode island (35 against 16) and the bird mountain (11 against 6).** The path itself is untouched wherever I measured it, but the ledge beside it is narrower, so a body steps off or finds no way round. All of it is on ways along or up steep cliffs.
- **The mend is found and not put in:** held 16 m down under a path instead of 7 (`WayHoldsDown` in `BrokenCliffs.cs`), the geode island stops the body 22 times and not 35. It came in the last minutes and changes the shape everywhere a path runs over rock, so pictures, times and the asking above would have to be done again.

## 3 and 4. The look

- **Sandstone:** beds of very unlike thickness that run on along the wall; soft ones scooped out, deeper here and there; hard ones stand. Caves up to 11 m deep at the waterline on about a third of the steep shore, none on the wall in the pictures. Two agents who knew nothing chose between 618's and this, unmarked, in opposite order, beside the photograph: **this one, clearly** and **this one, slightly**.
- **The lump on a thin neck** went with the blocks.
- **What hangs under a path** narrows toward its foot; the straight grooves came from a rule that held rock in steps, which is even now.
- **In shade:** granite is warm and speckled, lava brown with rust and moss, geode rock blue-green.
- **Beside a worn gorge** the cliffs have the new paint (`_ROCK_GORGE_MASSES`, one form more for the shader).

## 5. Draws, and everything on together

| cliffs: triangles in thousands / draws | from the foot: today, now | from the sea at 80 m: today, now |
|---|---|---|
| sandstone | 187/250, 162/**234** | 156/218, 135/**205** |
| granite | 172/215, 163/**204** | 104/153, 95/**143** |
| lava | 464/538, 386/**520** | 276/359, 217/**314** |
| geode rock | 577/687, 525/**638** | 262/405, 236/**355** |
| dolerite | 219/361, 200/**324** | 144/267, 128/**235** |

- Fewer, because a few square metres of turf on a piece of rock are drawn with that rock, whose paint grows grass itself.
- **On together** (`-old-land` is the worn land's switch): a lone sharp point of worn ground held up a square pier of rock from the sea to the top. Mended for the new rock; **today's rock has it too**. A needle on the moor's shore is a spike in the worn ground itself and is left.
- **Nothing twice in one place:** one jungle island was asked at 2 m, with worn land and without: about one triangle in a thousand has its middle within a centimetre of another's. Today's rock was not asked the same, so I cannot say if that is more. Nothing doubled is seen in the pictures.
- The worn valley keeps its own older rock, as 618 left it; the switch does not touch it.

## Found on the way

- 618 changed today's granite and sandstone with the switch **off**: at the edge of a cleft, some 800 corners on one island. It is as it was again, to the bit.

## What is not right, worst first

1. No frame rate, never seen in Unity.
2. Dolerite's fine pieces take 63 to 79% longer than the pipes' did.
3. On steep cliffs the ledges beside paths are too narrow on two islands of the twelve walked (above), and one slit between rock and turf is open.
4. The second look takes up to twice as long as today's.
5. Small saw teeth on the sandstone's upper ledges, seen from the foot; both strangers named them. Rounder ledges did not cure it and looked duller.
6. One granite overhang has a ragged lower edge, as if it dripped, and one crown on the gorge's island a zigzag rim.
7. The geode's crystals still look like stickers.
8. 618's measure of how upright the edges are was not taken again after these changes.

## What comes next

- **First: `WayHoldsDown` to 16**, then the walks, the asking and the pictures once more; the four islands and the five worlds not reached.
- The PC: `-no-columns`, the frame rate at a jungle's cliffs from a boat and from their foot.
- If it goes on for everybody: the pages of columns can go, and dolerite with them stops being compared.
- The pier under a lone point of worn land, mended for today's rock too if that stays.

## For the curator

- **619 is merged into this branch**, not copied: the mends build on it. Merge 619 first, or this alone brings it.
- 618's told chokes of the valley are `ChokedRounds` now; 619's are `ChokedClefts`. `RockKept` is version 8 and the valley's `rock.bin` was made anew, so every island works its rock out once more.
- `core/Tests/Tests.csproj` does not build: it takes in 619's `HeldTowns.cs` without the files that needs. I did not look whether it built before 619; the tests were run from their own projects.

## Checks

- Passed: the new rock 59, cliffs and pieces 61, the older layers, scars, the Door and the ground 127 (4 of the long ones skipped), the valley and no way into the rock 67, forms never met 10. After the last tidying of the code the rock's prints were the same for granite; 19 of the new rock's tests were run again before it.
- All assemblies compile as Unity would; the cliffs' shader for Windows and the Mac, 142 forms. Lint: no errors.
- Not run: the long tests over many seeds; the tests that raise whole islands (`Tests.Integration.Islands`), among them the recorded prints: begun, stopped after eight minutes on a busy machine with nothing said yet; 619's own list of places, the cities among them, with this switch.

## To do it again

    node tools/ashore-bench/bench.mjs draw 5 535756800 <folder> --size 1280x720 --hour 11 --plants --underfoot --cliffs --layers --played --no-columns --eyes "crag0:20,cliff0:80"
    dotnet run --project core/Experiments/RockCosts -c Release -- 5:535756800
    HELD_WITH=-no-columns dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ask 1/539164656
    HELD_WITH=-no-columns dotnet run --project core/Experiments/NoPlaceHolds -c Release -- ways 1/539164656

`--again` draws with the second look done, `--old-land --river --gravel-streams` with worn land. The other islands: granite `1 537460768`, lava `1 537460720`, dolerite `1 538378352`, geode `4 534577232` (`crag2:20`), the gorge's `1 537460770 --gorge`.
The photograph is the National Park Service's, from the page named in `../no-columns/README.md`; who took it and its licence were not found.
