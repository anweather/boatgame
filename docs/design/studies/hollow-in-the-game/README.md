# The city in the cave, raised by the game

**The lake, for whoever ends a dark way at it:** the hall is drawn a second time upside down under the sheet, and `Dark/Shaders/StillWater.shader` reads that from the picture and depth URP has already copied; every dot is bent by six slow sines of a few millimetres (`StillRipple.hlsl`), by how far what it mirrors stands beyond the water.
Ripples finer than a dot are not drawn but spread it along the line of sight in eight readings, so a lamp runs down in a longer streak the farther it is; use `Resources/Still water.mat` on any flat sheet, with what it should mirror drawn at a scale of -1 in height under it.

Briefs 360 and 401, 24 December 2026. The city of `docs/design/cities/hollow/`, so far a web page, now laid by the game's own code from a kept file, drawn by the game's own shaders, and walked on the shapes a body meets in the game. Behind `-hollow`, off. **Nobody has seen it in Unity;** opening it, the ten eyes and the stand-ins are in `unity/docs/hollow.md`.

In every picture **the web page is on the left, the game's shaders on the right**, drawn on a bench at the same eye (`tools/dark-bench/hollow.mjs`). The bench draws no shadow of the sun.

| | |
|---|---|
| ![](1-the-first-sight.jpg) The first sight | ![](10-from-a-boat.jpg) From a boat |
| ![](2-the-first-street.jpg) The first street | ![](6-the-narrowest-lane.jpg) The narrowest lane |
| ![](4-market-in-the-light.jpg) The market in the Light | ![](21-the-lamp-house.jpg) The lamp house |
| ![](7-a-home-from-its-door.jpg) A home | ![](9-a-hung-house.jpg) Under a hung house |
| ![](22-the-hung-row.jpg) The hung row | ![](23-the-highest-row.jpg) The highest row |
| ![](15-the-school.jpg) The school | ![](12-the-water-gate.jpg) The water gate |
| ![](13-the-green-day.jpg) The cove outside: **not there yet** | |

## The dark, found (brief 401)

The one even brown had three causes, and the fog was not among them:

| | It was | It is |
|---|---|---|
| **The eye** | opened up to 8 times by the dark at one's own feet, whatever stood in sight | 3.6 at most, as the page's; lamps near one weigh 0.6 |
| **The darks** | drawn as they are; the page's film curve sinks them | sunk the same way (0.02 becomes 0.008, 0.5 stays): in the tone curve, in this place alone |
| **A floor of light** | a lamp too faint to ask a line of sight for counted as half seen, through any rock, and 911 of them made a glow everywhere | left out, as the page leaves it. This goes for every dark place |

**Can the lanes still be walked?** Counted at every metre of every way: the ground shows (over 20 of 255) on **1,672 of 1,708 metres**. Dark: 19 m of the gate quay, 15 m of the long stair, a metre each of the back lane and the lane nobody lights.

Also new: the people wear the hollow's own twelve outfits and nobody holds their arms up; the walls are smooth lime; the lanes and the market lie in flags with sharp joints.

## Lost and won

*The strangers' words are of the pictures before brief 401; nobody but the builder has looked at these.*

**Two strangers, told nothing, looked at the pictures.** One saw the game's alone: "grand, cosy and mysterious, but too brown and murky. Yes, I'd walk in it; up close it feels half built." The other saw the pairs and **took the page's side in all five.**

- **Lost:** the warm mist over the town, which gives the hall its depth; the blue the page puts in its darks; the steps drawn on the broad stairs, which here are ramps; flags on floors indoors, still the kit's speckled stone; plaster worn at the corners (it is worn in patches, for the painting does not know where a corner is); the lamp on a shoulder, which is pale and gives no light; crates and pots on the first street; the red and wood of near things, paler here.
- **Won:** rock with ledges, cracks and grain near by; every lamp sharp to the far end; the hall whole and exact in the lake; a body that stands on it all.
- **Mended after the strangers and before them:** black blotches on the far rock (one line of sight answered for a street of lamps), black dabs on the pillars and a black strip beside one (light begun inside the stone), a hole through the wall over the highest row with the sky in it (the page has it too, painted black; mended there as well), a figure in glaring green, now paler. The strangers saw them unmended; nobody has looked since but the builder.
- **Said and left:** the beam's edge is hard; lamps burn out to white; many houses have no roof (they need none, by the plan) and walls that stop short of the ceiling; a man's height of plain brown wall in some rooms.

## What it costs

Counted, not timed: a view 60 degrees high, with the ground, its own small things and the second hall under the lake; without its people, who are at the busiest hour 325 and 552,000 triangles (960,000 in the bodies they had), in 40 parts of which only those in sight and within 130 m are drawn.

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
| On the graphics card | 156 MB, and the lake's second hall adds none: it is the same meshes; the people 72 MB (82 before: three hours lay there at once, now the one that is shown) |
| For standing on | 27 MB before Unity cooks it |
| Laying it | up to 3 ms a frame. No mesh is over 90,000 corners (a test); **whether a step stays under 4 ms only Unity can say,** and the log says it |

Without Unity the game's half cannot be run at all, so the seconds until one may walk are not known; the reading above is the only part measured.

**A dot, by the branches truly taken** (`hollow.mjs --count`: a counter in every block of the compiled shaders; no frame was timed):

| | Before | Now |
|---|---|---|
| The first sight | 6,049 instructions, 0.8 texture reads | 6,357 and 6.2 |
| The first street | 4,614 and 0.5 | **4,158** and 1.2 |
| The lake, on each of its own dots | 259 | 1,380 |

What the lake costs more, the flags give back: they are cheaper than the rubble they replace. The two rows of whole programs that follow were taken before brief 401, when the lake's was 1,566; its longest path now is about four times that.

A pixel, by Mesa's compiler for AMD's cards: its rock 22,570 cycles where the same rock out of doors is 19,356; a house or a person 23,574 against 23,513; the lake's sheet 1,566; the beam 983. Without the switch every shader is the same to the byte as before.

## Walking

A body 0.36 m wide on the kept solid parts, from the dark way: 2,444 of 2,444 metres of way, 112 of 112 houses by their doors, 32 of 32 hung houses, 3 of 3 ladders, 100 of 100 steps to the lamp house, 24,374 of 24,374 spots with something under them; 37,600 square metres. **People's places: 393 of 420.** The 27 are in upper rooms where the rock comes into the stair. The page's own walk passes too.

## The lake: what the sea's shader has for it

Almost nothing. The sea's shader is waves, foam, spray, depth and the sky's mirror, and every one of them is nought here; still paid for at each pixel. What serves is **one sum: how much water throws back at each slant (Fresnel's)**. So the lake is its own small sheet, `StillWater.shader`, over the hall drawn a second time upside down from the meshes that are there. It costs the sums below, and the second hall: 110,000 to 411,000 triangles in 112 to 307 draws at the dearest eyes, drawn only from where the lake is in sight, which is worked out when the city is kept.

## What the game has none of

Guesses but where a number is measured above.

| | Hours | Triangles, draws | |
|---|---|---|---|
| **Light laid once and kept in a file** | done | none | what makes 911 lamps cost nothing |
| **Black still water with the lamps in it** | done | the second hall | |
| **Rock of a hall, with nothing green where no sky is seen** | done | 725,000 in 133 cubes | |
| Mist in the light: ten looks into the box of light a pixel, as the page does; or a few soft sheets | 6 | none; the sheets 200, 1 | matters most for the first sight |
| Steps on the broad stairs, cut as shapes | 4 | 15,000, 0 | |
| Rings where a boat or a drop goes | 3 | none | one more tilt in `StillRipple.hlsl` |
| The crowd in baked bodies, moving at their work | 10 | as the caps' | `People/Cities/` has the others' |
| Sledges, chairs, boats that move; lids that wink | 10 | 20, 40 | |
| Swimming and rowing on a lake above the sea | 12 | none | the sea's level is one number today |
| The cove, its sea, the mountain from outside | 20 | an island's | |
| What is heard: its echo, its town | 8 | none | `the-dark-by-ear` has the score |
| Rock that gleams wet by a lamp | 4 | none | a bright line toward each lamp's way, already laid |

## Not clean

- `node tools/work/lint.mjs` ends with one error: two long functions in `Sound/CaveEcho.cs` and `CaveAnswer.cs` over the curator's number. It came with `feature/hollow-town`.
- Failing here and on the branch before it alike: 36 of `TownKeptTests`' long places (they are asked for before they are handed in), `one-air.test.mjs`, seven lines of `crossing.test.mjs`; and `golden.test.mjs`, which wants Windows or a Mac.
