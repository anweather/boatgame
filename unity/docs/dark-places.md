# Dark places: caves, holds and shut rooms (`-dark-places`, off)

How the game gets dark indoors, how lamps that stand still light a hall, what a torch does, and how the sun falls through a hole in a roof.
**Never seen in Unity.** The pictures are the benches', drawn by the game's own shaders: `docs/design/studies/dark-places/README.md`. What to look at first in Unity is the list at the end.

## What there was before

- **No sea cave was raised in the game** (the city in the cave is now, behind `-hollow`: `hollow.md`). `HomeCave` and the island maker's caves are plans and names. The one cave a player can stand in is behind the falls of a worn gorge, lit as an open rock face.
- **Rooms** had a shade by how far the doorway is (`KitIndoors.hlsl`; a town's rooms down to a fortieth of the sky), worked out from the doorway alone, with walls that throw no shade; the haze and the sun knew nothing of it.
- **A torch** gave no light by day, and at night had no shadow; the ground took three of them at most.

## How it works

| | Where | What it does |
|---|---|---|
| How much sky | `World/LaidLight`, `RayTree` | one number a place, 0 to 1, from the triangles of the rock, the house or the hull, straight and after two bounces; worked out once on a worker, never by a ray while the game draws. Doors, windows and holes are named (`LaidHole`) and reckoned exactly |
| Lamps that stand still | the same | each with the shadows of rock and house, two bounces, in its group (1 to 127) |
| On a corner | `World/LaidCorner` | 16 bytes in TEXCOORD4 to 7: two lots of lamplight, each with its group, the sky's share, the way the light comes, and what the beam throws back at four moments. For rock and a town's houses |
| For what moves | `World/DarkBox` | a box of cells, 12 bytes a cell: people, things, hands, and today's small places whole |
| In the shaders | `Air/Shaders/DarkPlaces.hlsl` | by the sky's share the sky's light, the sun and the haze go down to nothing |
| The eye | `World/EyeOpens`, `ToneCurve.shader` | opens over some 9 s, up to 8 times; closes in 1 s, so one is dazzled stepping out. Out of doors it is always 1, by day and by night. A place may hold it back and sink its darks (`DarkPlace.opensTo`, `lampsWeigh`, `blackness`; the city in the cave does) |
| Torches | `World/HandLamps` | by the square of the distance, eight at most; the nearest alone has a shadow, kept until another is a quarter nearer |
| The beam | `World/SunBeam`, `Air/Shaders/DarkBeam.shader` | which places it lights, its soft edge, and the dust in it worked out at once along each line of sight, not marched |
| Handing over | `World/DarkPlaces`, `DarkPlacesShown` | the nearest place within 25 m of the eye; one at a time |

Four places give themselves: the city in the cave (`City/Game/Hollow/HollowInWorld`), the gorge's cave (`LandPlan/Gorge/GorgeDark`), the home village's rooms (`World/DarkRoom`, from each room's plan) and the ship made as a home (`Boats/ShipMadeDark`, in her own frame, so the dark sails with her).

### A new dark place

`DarkPlaces.Give(key, () => box, intoItsFrame, beam)` when it is raised, `DarkPlaces.Take(key)` when it goes. The first function runs on a worker.
A place that moves may have no lamps laid in it: the way their light comes is kept in the place's own frame. `place.Burns(group, 0 to 1)` dims a group.
A town's rock and houses take their corners from `LaidLight.OfSolid` or `Of`, packed by `LaidCorner.Of`, and handed over as the mesh's own second stream by `TownDrawn.Lit` (`City/Scene/`), in the struct's order; `LaidKept` keeps them in a file. `LaidPlace.softened` evens the light far from any lamp (`LaidSoft`): a hall needs it, a room does not.
A lamp too faint to matter at a place (`LaidLight.Dull`) is left out; counted as half seen, a thousand of them lit every cranny.
Group 0 is everybody's: where many lamps mix it holds their sum and is as bright as they are together. Never put a lamp in it.

## What it costs

Nothing out of doors: the word `DARK_PLACES` (`LooksCompiled.Dark`) is then off, and the rock's, the kit's and the tone curve's compiled shaders are the same to the byte as before this was written. The script asks one distance a place a frame.

`node tools/dark-bench/cost.mjs --before <a checkout from before>`, by Mesa's compiler for AMD's cards (estimates, no frame was timed):

| A pixel of | instructions | texture reads | cycles |
|---|---|---|---|
| rock, out of doors | 18,769 | 9 | 14,875 |
| rock, in a dark place | 19,092 | 12 | 18,087 |
| a built thing or a person, out of doors | 6,430 | 58 | 23,513 |
| a built thing or a person, in a dark place | 6,706 | 61 | 23,574 |
| the beam, its own pixels alone | 408 | 1 | 983 |

The one torch with a shadow adds Unity's point light shadow on top: six small pictures a frame. That is not in the table.

| Laying the light | seconds | bytes |
|---|---|---|
| the hollow: 408 lamps, 1.27 million corners, 1.5 million triangles, 32 rays a corner | 61 on 3 threads | 20.4 MB on its corners, 1.0 MB its box |
| the gorge's cave | 1.2 | 320 KB |
| the ship's inside | 9 | under 1.6 MB |
| a home's room | about 1 | under 500 KB |

Measured with .NET on a server's processor. **Unity's own runtime is slower at such sums; how much is not known.** A town's light should be laid once and kept in a file.

## Gotchas

- **Each shader word doubles its shader.** `Land.shader` was left out on purpose, for its forms take over a minute each: a cave's floor is rock and a room's is the kit's. Grass, trees, water, spray and smoke are left out too, so mist inside a cave is as bright as outside.
- **Thin walls.** A cell is wider than a plank, so of a house or a ship the box counts within alone, and a pixel asks a little toward the eye, where the space is surely open.
- **The beam moves by the main light.** At night that is the moon, and a moon in the same place throws one too.
- Far rock keeps some patches when single streets go dark (picture 14).

## For the builder with Unity, in this order

Start with `node tools/make/compile.mjs`, then a build by `node tools/make/build.mjs`, started with `-aboard -dark-places`.

1. **It starts, and out of doors nothing changed.** `node tools/check/golden.mjs take`, then `compare`, once with `--game -dark-places` and once without. No view may move between the two.
2. **What it costs.** `node tools/measure/bench.mjs 2560 1440 "" --rounds 3` with and without `-dark-places`.
3. **The ship's lower deck by day** (menu, Debug, "A ship by the dock"). Go down the hatch: black at first, then seen into. Come up: dazzled for a moment. Look for daylight at the edges of planks, and for a jump as one passes the hatch.
4. **At sea in a swell:** the dark must sail with her.
5. **A home by day and at night.** Its hearth must light it as before. Go from one home to the next: only the nearest is dark, so watch for the change as one leaves.
6. **The cave behind the falls** (seed 1, the pine island nearest home). Then with a torch: one shadow, soft, steady, no crawling on the rock. Its strength beside the flame.
7. **Two and more friends with torches:** `node tools/make/net.mjs <folder> 60 --game -dark-places`. The shadow must not leap from one to the next.
8. **A person's hands and face indoors,** beside the wall they stand at: equally dark?
9. **The shaders' first use:** a hitch the first time one nears a dark place?
10. **The beam** stands in the city in the cave at noon: `hollow.md`.

Numbers to set by eye: `EyeOpens.Most`, `OpensIn` and `ClosesIn`; `DarkPlacesShown.DustThick` and `DustDrifts`.
