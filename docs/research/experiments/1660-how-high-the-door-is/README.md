# #1660: how high the Evening Door is

Three strangers of three took its 285 m for 100. In every sheet **before is left, now right**, from the same eye at the same minute, 1600 by 900 as drawn. Made by the sea bench: the rock's paint is the game's own shader; the birds and the falls
are the game's own sums drawn by stand-ins, trees, ground and the light on the land too. **Nothing here was seen in Unity, and nothing was seen moving.**

1. [From a raft, 900 and 300 m](1-from-a-raft-900-and-300.jpg), [from 60 m, and from the arch's floor looking up](2-from-a-raft-60-and-the-arch-overhead.jpg).
2. [The bay's lowest wall, and the evening from the village](3-the-bays-wall-and-the-evening.jpg), [the crest where the way up runs, and a wind](4-the-crest-and-a-wind.jpg).
3. [Home at 600 m, by eye and through a glass](5-home-at-600-m.jpg).

## Which three did the most for the least

| told nothing, "how high?" | answer | by what |
|---|---|---|
| before (three strangers, the round before this) | 100 m, 100 m, 100 m | the trees on top |
| small trees and haze at the foot, 900 m | 150 m (80 to 400) | the trees; "the haze makes it feel large" |
| and birds, 300 m, second round | 200 m (100 to 350) | the trees; the birds as support |
| the last round, 900 m | **250 m** (120 to 400) | the trees, the birds, the threads, the haze |
| the last round, 300 m | **200 m** (100 to 350) | the trees, the birds, the threads |
| the last round, 60 m, the top out of the picture | 90 m (50 to 150) | the palms on the far beach, the flows |

1. **Smaller trees** (`WindClipped`: from 40 m up the wind clips them, to a quarter of their height at 130 m). Every stranger measured by them. It costs nothing.
2. **White birds** (`CliffBirds`): 3,800 of them, one mesh and one draw of 15,200 faces, moved by the shader alone; many low, few above 180 m; within 400 m at their true size of a metre.
3. **Haze on the lowest thirty metres**, and a grain that is never coarser than a column or two dots: within the paint's old cost.

The last three saw the bake before the final one, with the birds a fifth larger from afar; "snow, confetti", one said of them, so they were made smaller. A person, a boat or a hut at the foot was asked for by every stranger and was not tried.

## Real ones

- **Vestmanna, the Faroes:** cliffs [over 2,000 feet](https://guidetofaroeislands.fo/travel-faroe-islands/drive/vestmanna-bird-cliffs/), birds on the ledges (as a search gave it). How the kinds share the height: not found; "fewer upward" is by eye.
- **Mulafossur, the Faroes:** a fall of [some 30 m over a sea cliff](https://www.guidetofaroeislands.fo/travel-faroe-islands/drive/mulafossur); such falls are [blown back up in a wind](https://boingboing.net/2020/01/13/winds-blowing-waterfalls-upwar.html) (as a search gave them).
- **Kalaupapa, Molokai:** [1,101 m](https://home.nps.gov/kala/learn/nature/geology.htm), by the park's own page (its feet and metres do not agree). **Moher:** not found by the one search made.

## The rest of the list

- **The foot:** a deeper notch and more caves where the red soil lies at the sea's height, north of the arch (`DoorBig.SoftAtTheSea`); some forty old blocks, the largest 30 m long, in the shallows (`DoorBlocks`); a wet black band to 11 m; white water,
  because the surf now reads a bed with the blocks and the wall's shelf in it (`RockShoals`), and a swash on the rock.
- **Columns** stand upright on their flow (they leaned up to 27 degrees), are more even, so six sides show, break across, and one length in eleven is gone. More of the second and third flows is columns.
- **Falls** (`BlownFalls`) leave each lip, fall free, spray where they strike, and in a wind of some 7 m/s are gone before the sea.
- **The torn slab** by the way up was the ground's own grid hanging down the wall as flaps; those squares are left out where rock stands under them (`DoorCliffs.Flap`).
- **Home from 600 m:** beds and joints run on from one great block to the next (`RockGreat`). Paint only; the shape is as it was.

## Costs

Sums a dot in the compiled shader, every branch counted; no texture is read. **Milliseconds on a card: not measured.**

| a pixel is | the Door before | now | home before | now |
|---|---|---|---|---|
| 0.4 cm (4 m) | 6,895 | 6,896 | 6,027 | 5,506 |
| 3 cm | 6,014 | 6,015 | 5,330 | 4,809 |
| 10 cm (95 m) | 5,863 | 5,776 | 4,456 | 4,166 |
| 20 cm | 5,024 | 4,937 | 3,642 | 3,353 |
| 35 cm | 4,683 | 4,596 | 3,304 | 3,015 |
| 70 cm | 3,469 | 3,462 | 1,720 | 1,448 |
| 2 m (1 km and beyond) | 2,124 | 2,115 | 1,271 | 998 |

Faces of rock and loose stones together, curtains left out: 3 km 16,580 to 15,829; 1 km 20,335 to 19,945; 330 m 77,019 to 76,573; the arch at 150 m 109,234 to 108,431; under it 181,321 to 179,420; the bay 106,592 to 107,144; its
wall 120,055 to 121,924 (1.6% more, the worst); the way up 151,761 to 152,217. `rock.bin` 5.94 MB to 5.7.
New and on top of that: 15,200 faces of birds and some 1,000 of falls and spray, two draws, within 2.6 km. The spray is see-through and laid over itself; that is the one part that could cost on a weak card.

## Not right yet, worst first

- **The arch's sides overhead** are still jagged close by: columns that hang over the way in end in teeth, not in clean six-sided ends.
- **The foot** is still called ruler-straight from 300 m and more: the white line is thin in a calm.
- **The flows are too alike**, "a layer cake"; that is the shape of the round before.
- **The green slope** at the great gully's foot is a smooth hill with hard edges.
- **Seen in one frozen moment only:** whether the birds turn well and the falls run well, nobody has seen.
- The birds do not fall silent for the giant bird, nor flee: they are no colony.
- **The bird cliffs' ledges in relief: not begun.** Their painted face is on `look/1709-bird-cliffs`, not on this branch.

## Again

As `../1660-the-door-in-flows/README.md` says; the pictures: `node core/Experiments/E1625/pictures.mjs <out> --rock <folder> --only coming:nine,coming:three00,coming:sixty,coming:floor,coming:village,coming:wall,coming:crest,coming:blow`.
