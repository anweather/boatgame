# The city in the cave (`-hollow`, off)

The thousand people's city in a cavern (`docs/design/cities/hollow/`), raised by the game's own code from one kept file. It stands by itself in the open sea, 31 km north of home; nothing of it is on the voyage's map, and without the switch nothing of it is read, drawn or compiled in.
**Never seen in Unity.** The pictures are a bench's, by the game's own shaders: `docs/design/studies/hollow-in-the-game/README.md`, with every number.

## Opening it

```sh
node tools/make/build.mjs                    # a build, as always
node tools/make/hollow.mjs see <folder>      # the one command: a scripted player at ten eyes, a picture and the frame's time at each, no hand on it
node tools/make/hollow.mjs play <folder>     # a folder with "Walk in the city in the cave.cmd" to double-click, on Windows
node tools/make/hollow.mjs flags             # the game's flags alone, for the Mac or the Editor's command line
```

The first of the last three also writes `Towns/hollow.town` beside the build: 6 to 11 minutes on four cores, once, for all its light is laid then. It is never committed. **After any change to the town, the rock or the light: `--again`,** or the build shows the old city. A changed layout of the file: raise `HollowKept.Format`.

The game begins in the dark, at the end of the way in. **Walk ahead, a few steps to the left: the rock opens and you stand on the ledge.** The menu's Debug, "Go to the city in the cave", brings one back there.

## What to look at first, in this order

1. **The log.** `HOLLOW read:` (0.3 to 0.8 s here, on workers). `HOLLOW laid in … s, … solids, the longest step … ms`: **the longest step must be under 4 ms.** If it is not, the biggest meshes are the ones to cut (`HollowMade.Cell`, `HollowRock.Cube`).
2. **The same without the switch.** `node tools/check/golden.mjs compare`: no view may move.
3. **Frames.** `see` prints them. The bench can count triangles and draws, not time them.
4. **The ten eyes**, in the hall's own metres (add 3300, 60, 31300 for the world's). `see` stands at the first nine by the morning and at the last at noon.

| | Eye | Stand at (feet) | Look for |
|---|---|---|---|
| 1 | The first sight, from the ledge | -105.4, 30.0, -57.4 | The whole town across black water, every lamp twice. The upside-down town must end at the water's edge, not hang under the quay. The eye opens over some 9 s, to 3.6 at most: the near pillars should end as black shapes. The lamps run down the lake in slow broken streaks; no lit thing over the water may show in it |
| 2 | The first street | -89, 1.6, 42.2 | Lamplight on walls with the shadows of posts. No step in brightness where one 32 m piece of town meets the next |
| 3 | The narrowest lane | -8.2, 7.0, 59.6 | The paving's straight edges and a barrel or two a hand off the ground |
| 4 | A home, from its door | -89.8, 1.7, 47.2 | Lit by its own lamp; the wall behind the shelf not black |
| 5 | Under a hung house | 86.5, 18.0, 61 | Climb the ladder: hands take it by themselves |
| 6 | The school and its steps | 45.6, 7.0, 35.4 | People in their places, none sunk in the floor |
| 7 | The lamp house, from the market | 0, 3.0, 18 | The ring of light 41 m up; climb it, 100 steps |
| 8 | On the hung row | 31, 33.1, 87.2 | The bridge carries you; an unseen guard stands along its ropes |
| 9 | The highest row | -20, 39.8, 128.4 | The dearest view: 1.3 million triangles, 763 draws |
| 10 | The market in the Light, just before noon | 14.6, 3.0, 11.9 | The beam through the roof, its foot white on the stones, the people come to it. Is its shadow under their feet? |

5. **Fall in the lake.** You are set back where you last stood. That is a stand-in for swimming.
6. **Look straight up and at every far wall** for daylight through the rock. A test looks in 200,000 directions and finds only the hole; Unity's own eye may find more.
7. **A friend beside you** with a torch: one shadow, no crawling.

## Stand-ins, and what is not there

- **The way in** is only its last crack and the ledge; the long dark way is `feature/hollow-way-in-second`'s.
- **The green cove outside the water gate is dark and has no sea.** Do not judge it: eyes 12 and 13 of the study show it failing. Nothing of the mountain's outside is raised either.
- **The lake cannot be swum or rowed**; its boats lie still; it ripples by itself, but not where a boat or a foot goes.
- **Its people stand, sit and work in their places by the hour, but nobody walks from one to another**, no sledge moves and no lamp winks. They hold one pose of their work; the lamp on a shoulder is pale and gives no light.
- **Nothing is heard of it**: no echo, no town.
- Floors indoors are the kit's one stone drawing; the rock has no wet gleam.
- 27 people of 420 have a place in upper rooms that a body cannot get to, for the rock comes into the stair there.

## How it is made

| | Where |
|---|---|
| What stands where: the only source of its shapes, the web page's too | `core/Islands/Hollow/HollowTown`, `HollowHouse`, `HollowThings`; the rock `LandPlan/Hollow/` |
| Gathered into cells, rock into cubes, people, lamps | `HollowMade`, `HollowRockMade`, `HollowFolk` |
| Its light, laid once | `HollowLit` over `Dark/LaidLight`; far from any lamp evened by `Dark/LaidSoft` |
| The file: read on workers | `City/Game/Hollow/HollowKept`, over `City/Scene/TownFile`, `LaidKept` |
| Laid a few ms a frame | `HollowLaid`, over `TownDrawn`, which hands the light as a mesh's second stream |
| The switch, the hour, where one begins | `HollowInWorld`, `HollowLaying` |
| The lake | `HollowLaid.Lake`, `Dark/Shaders/StillWater.shader`; from where it is seen, `LakeSeen` |
| What it wears | `Kit/HollowLook`, `HollowLookPaint`; the flags the material library's (`Materials/Shaders/Paving.hlsl`, by `Land/Shaders/PavedRock.hlsl`), asked for by `Resources/Hollow rock.mat` alone |
| Who throws a shade | `HollowLaying.SunShades` (houses) and `FolkShade` (people): near the sun's spot; people also in reach of the one torch with a shadow |
| What its people wear and do | `HollowWardrobe`: the cities' figures and moves, carried in the kept file; `HollowFolk` says who does which act |
| How dark it is | `HollowLaying.EyeOpensTo`, `LampsWeigh`, `Blackness`, handed on by `DarkPlace` |

Proving a change: `HollowCityTests` (half a minute), `dotnet … islands.dll hollow-walk <file>` (every way, door, ladder and place on what a body meets), `tools/dark-bench/README.md` for the pictures.

A change to the people, their clothes or a painting needs no new light: `islands.dll hollow-keep <new file> --light-from <old file>` (20 s; refused if a corner of rock or town has moved).

## Gotchas

- **A kept file from before 29 December 2026 shows black from the ledge:** the way in's rock stood like a lid 6 m before it (`HollowWays.Laid`). Make `hollow-ways.town` again (`--again`); `hollow.town` need not be.
- **"Rubble" is laid stone** (`GrainPaint.Laid`), as on the page; it was bare lime, and the wall by the lamp house a white slab.
- **The sun in the hall is not the sun outside:** it weighs `HollowLaying.SunWeighs` times as much while the eye is in there, and the bench takes its sun from the same two numbers. Turn it there, not in the shaders.
- **A mesh without laid light:** Windows hands it its first texture coordinates instead of nothing. `DarkNoneLaid` tells them apart; without it people shine green and white.
- **Never `Shader.Find` here.** A build holds only the forms of a shader that a material kept as a file asks for, and the Editor shows all; `HollowCityTests` holds the rock, the lake and the beam to their files. Nothing of the city is drawn many at once (instanced), so nothing else can go missing that way.
- **Where the paving ends** is a distance kept at the rock's corners (`HollowStone.Edge`, the fourth byte of `CliffPiece.Corner.way`), never a yes or no: a flag is laid whole or not at all by where its middle lies (`Paving.hlsl`). A kept file of format 2 has none: make it again.
- **The joints' depth** (`_ROCK_PAVED_DEEP`) is a second word in `Hollow rock.mat`, not compiled in without it. A change to a joint's width or colour moves the far mean: set `JointShare` again, or a line shows where the pattern ends.
- **The lake reads the opaque and the depth texture,** both on in the two pipeline assets. Turn either off and it goes black.

- **The lake is the hall drawn twice**, not a reflection probe: a new thing by the shore needs a far shape, or it has no reflection.
- **Its noon sun is the game's own at that latitude.** Move `HollowLaying.Middle` north or south and the Light misses the market; a test holds it.
- **The far shapes of a cube reach 3.2 m over its edge**, or a crack shows where near rock meets far.
