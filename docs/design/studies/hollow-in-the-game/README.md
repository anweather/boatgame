# The city in the cave, raised by the game

Brief 360, 24 December 2026. The city of `docs/design/cities/hollow/`, so far a web page, now laid by the game's own code from a kept file, drawn by the game's own shaders, and walked on the shapes a body meets in the game. Behind `-hollow`, off. **Nobody has seen it in Unity;** opening it, the ten eyes and the stand-ins are in `unity/docs/hollow.md`.

In every picture **the web page is on the left, the game's shaders on the right**, drawn on a bench at the same eye (`tools/dark-bench/hollow.mjs`). The bench draws no shadow of the sun and nobody who walks.

| | |
|---|---|
| ![](1-the-first-sight.jpg) The first sight | ![](10-from-a-boat.jpg) From a boat |
| ![](2-the-first-street.jpg) The first street | ![](6-the-narrowest-lane.jpg) The narrowest lane |
| ![](4-market-in-the-light.jpg) The market in the Light | ![](21-the-lamp-house.jpg) The lamp house |
| ![](7-a-home-from-its-door.jpg) A home | ![](9-a-hung-house.jpg) Under a hung house |
| ![](22-the-hung-row.jpg) The hung row | ![](23-the-highest-row.jpg) The highest row |
| ![](15-the-school.jpg) The school | ![](12-the-water-gate.jpg) The water gate |
| ![](13-the-green-day.jpg) The cove outside: **not there yet** | |

## Lost and won

**Two strangers, told nothing, looked at the pictures.** One saw the game's alone: "grand, cosy and mysterious, but too brown and murky. Yes, I'd walk in it; up close it feels half built." The other saw the pairs and **took the page's side in all five.**

- **Lost:** the warm mist over the town, which gives the hall its depth; the ripples that break the lamps in the lake; the paving's fine flags, and the steps drawn on the broad stairs, which here are ramps; people in their many clothes, and going about; crates and pots on the first street; the red and wood of near things, paler here.
- **Won:** rock with ledges, cracks and grain near by; every lamp sharp to the far end; the hall whole and exact in the lake; a body that stands on it all.
- **Mended after the strangers and before them:** black blotches on the far rock (one line of sight answered for a street of lamps), black dabs on the pillars and a black strip beside one (light begun inside the stone), a hole through the wall over the highest row with the sky in it (the page has it too, painted black; mended there as well), a figure in glaring green, now paler. The strangers saw them unmended; nobody has looked since but the builder.
- **Said and left:** the beam's edge is hard; lamps burn out to white; many houses have no roof (they need none, by the plan) and walls that stop short of the ceiling; a man's height of plain brown wall in some rooms.

## What it costs

Counted, not timed: a view 60 degrees high, with the ground, its own small things and the second hall under the lake; without its people.

| Eye | Thousand triangles | Draws | of them under the lake |
|---|---|---|---|
| The highest row | 1,335 | 763 | 400 and 307 |
| A roof on the first street | 1,154 | 691 | 411 and 296 |
| Down the year stair | 1,093 | 512 | 297 and 216 |
| The hung row | 1,062 | 415 | 110 and 112 |
| The first street | 1,052 | 624 | 380 and 262 |
| A lane by the school | 752 | 336 | 206 and 125 |
| *The town in the caps, its eight eyes (kept-towns)* | *2,102 to 2,585* | *289 to 462* | |

**Half the triangles of the dearest great city, and up to two thirds more draws.** The draws are the thing to watch in Unity: they are few materials, so the engine batches their setting up, but that is not timed. Cheapest cure: what glows is a draw a look a cell, and could be one a cell.

| | |
|---|---|
| File | 35 MB: about 16 of shapes, the rest light |
| Making it | 6 to 11 minutes on four cores, by what else runs on them, nearly all of it light |
| Reading it | 0.3 to 0.8 s, on workers |
| On the graphics card | 156 MB, and the lake's second hall adds none: it is the same meshes |
| For standing on | 27 MB before Unity cooks it |
| Laying it | up to 3 ms a frame. No mesh is over 90,000 corners (a test); **whether a step stays under 4 ms only Unity can say,** and the log says it |

Without Unity the game's half cannot be run at all, so the seconds until one may walk are not known; the reading above is the only part measured.

A pixel, by Mesa's compiler for AMD's cards: its rock 22,570 cycles where the same rock out of doors is 19,356; a house or a person 23,574 against 23,513; the lake's sheet 1,566; the beam 983. Without the switch every shader is the same to the byte as before.

## Walking

A body 0.36 m wide on the kept solid parts, from the dark way: 2,444 of 2,444 metres of way, 112 of 112 houses by their doors, 32 of 32 hung houses, 3 of 3 ladders, 100 of 100 steps to the lamp house, 24,374 of 24,374 spots with something under them; 37,600 square metres. **People's places: 393 of 420.** The 27 are in upper rooms where the rock comes into the stair. The page's own walk passes too.

## The lake: what the sea's shader has for it

Almost nothing. The sea's shader is waves, foam, spray, depth and the sky's mirror, and every one of them is nought here; still paid for at each pixel. What serves is **one sum: how much water throws back at each slant (Fresnel's)**. So the lake is its own small sheet, `StillWater.shader`, over the hall drawn a second time upside down from the meshes that are there. It costs 1,566 cycles a pixel of lake, and the second hall: 110,000 to 411,000 triangles in 112 to 307 draws at the dearest eyes, drawn only from where the lake is in sight, which is worked out when the city is kept.

## What the game has none of

Guesses but where a number is measured above.

| | Hours | Triangles, draws | |
|---|---|---|---|
| **Light laid once and kept in a file** | done | none | what makes 911 lamps cost nothing |
| **Black still water with the lamps in it** | done | the second hall | |
| **Rock of a hall, with nothing green where no sky is seen** | done | 725,000 in 133 cubes | |
| Mist in the light: ten looks into the box of light a pixel, as the page does; or a few soft sheets | 6 | none; the sheets 200, 1 | matters most for the first sight |
| Steps on the broad stairs, cut as shapes | 4 | 15,000, 0 | |
| Flags as the page paints them, irregular, a hand to a foot across | 4 | none | |
| Ripples where a boat or a drop goes | 5 | none | breaks the mirror: the second hall must then be a picture |
| People who walk, the crowd in baked bodies, their own clothes | 12 | as the caps' | `People/Cities/` has the others' |
| Sledges, chairs, boats that move; lids that wink | 10 | 20, 40 | |
| Swimming and rowing on a lake above the sea | 12 | none | the sea's level is one number today |
| The cove, its sea, the mountain from outside | 20 | an island's | |
| What is heard: its echo, its town | 8 | none | `the-dark-by-ear` has the score |
| Rock that gleams wet by a lamp | 4 | none | a bright line toward each lamp's way, already laid |

## Not clean

- `node tools/work/lint.mjs` ends with one error: two long functions in `Sound/CaveEcho.cs` and `CaveAnswer.cs` over the curator's number. It came with `feature/hollow-town`.
- Failing here and on the branch before it alike: 36 of `TownKeptTests`' long places (they are asked for before they are handed in), `one-air.test.mjs`, seven lines of `crossing.test.mjs`; and `golden.test.mjs`, which wants Windows or a Mac.
