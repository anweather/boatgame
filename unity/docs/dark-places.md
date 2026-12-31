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
| How much sky | `Dark/LaidLight`, `RayTree` | one number a place, 0 to 1, from the triangles of the rock, the house or the hull, straight and after two bounces; worked out once on a worker, never by a ray while the game draws. Doors, windows and holes are named (`LaidHole`) and reckoned exactly |
| Lamps that stand still | the same | each with the shadows of rock and house, two bounces, in its group (1 to 127) |
| On a corner | `Dark/LaidCorner` | 16 bytes in TEXCOORD4 to 7: two lots of lamplight, each with its group, the sky's share, the way the light comes, and what the beam throws back at four moments. For rock and a town's houses. A mesh without them is lit from the box; on Windows such a mesh is given its first texture coordinates in their stead, not zeros (the green people, 2026-12-26), told apart by the fourth number of the way: a group is never over 127 |
| For what moves | `Dark/DarkBox` | a box of cells, 12 bytes a cell: people, things, hands, and today's small places whole |
| In the shaders | `Dark/Shaders/DarkPlaces.hlsl` | by the sky's share the sky's light, the sun and the haze go down to nothing |
| The eye | `Dark/EyeOpens`, `ToneCurve.shader` | opens over some 9 s, up to 8 times; closes in 1 s, so one is dazzled stepping out. Out of doors it is always 1, by day and by night. A place may hold it back and sink its darks (`DarkPlace.opensTo`, `lampsWeigh`, `blackness`; the city in the cave does) |
| Torches | `Dark/HandLamps` | by the square of the distance, eight at most; the nearest alone has a shadow, kept until another is a quarter nearer |
| The beam | `Dark/SunBeam`, `Dark/Shaders/DarkBeam.shader` | which places it lights, its soft edge, and the dust in it worked out at once along each line of sight, not marched |
| Handing over | `Dark/DarkPlaces`, `DarkPlacesShown` | the nearest place within 25 m of the eye; one at a time |

Four places give themselves: the city in the cave (`City/Game/Hollow/HollowInWorld`), the gorge's cave (`LandPlan/Gorge/GorgeDark`), the home village's rooms (`Dark/DarkRoom`, from each room's plan) and the ship made as a home (`Boats/ShipMadeDark`, in her own frame, so the dark sails with her).

### A new dark place

`DarkPlaces.Give(key, () => box, intoItsFrame, beam)` when it is raised, `DarkPlaces.Take(key)` when it goes. The first function runs on a worker.
A place that moves may have no lamps laid in it: the way their light comes is kept in the place's own frame. `place.Burns(group, 0 to 1)` dims a group.
A town's rock and houses take their corners from `LaidLight.OfSolid` or `Of`, packed by `LaidCorner.Of`, and handed over as the mesh's own second stream by `TownDrawn.Lit` (`City/Scene/`), in the struct's order; `LaidKept` keeps them in a file. `LaidPlace.softened` evens the light far from any lamp (`LaidSoft`): a hall needs it, a room does not.
A lamp too faint to matter at a place (`LaidLight.Dull`) is left out; counted as half seen, a thousand of them lit every cranny.
Group 0 is everybody's: where many lamps mix it holds their sum and is as bright as they are together. Never put a lamp in it.

## What it costs

Nothing out of doors: the word `DARK_PLACES` (`LooksCompiled.Dark`) is then off, and the rock's, the kit's and the tone curve's compiled shaders are the same to the byte as before this was written. The script asks one distance a place a frame.

The word is on wherever the eye is within some 25 m of a dark place: all of home's village, the castle's market (its inn), and the bay from the ship's own hold. Whether that costs more than is counted here only a PC can say (`docs/research/speed/four-slow-places/README.md`).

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

**No start works a room out twice (#647).** Counted on four cores by `core/Experiments/E0647`, `-- time 1`:

| | the first time | after |
|---|---|---|
| the home village's 8 rooms, different in every world | 1.6 s, 5.4 s of one core's work | read from the disk (`LandPlan/LightKept`), 2 to 4 KB each |
| the ship's inside, new: the same in every game | laid beforehand, `Resources/ShipLight/new.bytes`, 33 KB (was 5.4 s, 21 s of work, at every start) | the same |
| the ship's inside, once a city has given her something | 6 s, 23 s of work, once for each thing | read from the disk, 21 KB |

All nine from the disk: 0.08 s. A file on the disk is named by the game's code and by all the light is laid from, so a moved wall or another build lays its own; `-no-island-cache` keeps none.
**Moved a wall or a window of the ship?** `ShipMadeDarkTests` is red until `dotnet run --project core/Experiments/E0647 -c Release -- light unity/Assets/Resources/ShipLight` has run (10 s).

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

## The two ways in (`-hollow-ways`, off; brief 372)

The way in on foot and the black river, standing round the city in the cave, which this switch stands up too. **Never seen in Unity.** What they look like beside their pages, what they cost and how they were tried: `docs/design/studies/hollow-ways-in-the-game/README.md`.

| | Where |
|---|---|
| Made and lit once, with the build | `core/Islands/HollowWays/` (`hollow-ways-keep`, 70 s) into `Towns/hollow-ways.town` |
| Laid, a cube at a time | `City/Game/Hollow/WaysInWorld`, `WaysLaid`, `WaysKept`; the city's rock opened at the two mouths by `CityOpened` |
| What is drawn | only what the eye's place can see (`WaysSeen`); black behind it all, so nothing missing is ever sky |
| Rock and water | `City/Game/Shaders/CaveRock.shader`, `CaveStone.hlsl`, `BlackWater.shader`; patterns made by `CavePatterns` as the game starts |
| The body | `Play/SailorCave.cs`: the page's rules on the game's shapes |
| The raft | the sea answers with the river (`Faces/CavesHere`), the hull asks as ever |

### For the builder with Unity

After `node tools/make/build.mjs`, one command makes both files, the first time in some ten minutes, and a folder with a file to double-click:

```sh
node tools/make/hollow.mjs --ways play <folder>      # begins in the sea cave
node tools/make/hollow.mjs --river play <folder>     # begins on the raft in the cove
node tools/make/hollow.mjs --ways see <folder>       # a picture and the frame's time at the ten eyes
```

In play, the menu's Debug page goes to either beginning. The log's `HOLLOW WAYS` lines say how long the reading and the laying took and the longest step.

| Eye | Look for |
|---|---|
| 1 the sea cave | It is as light as a cave with the day behind one. Walk on into the water: one goes under by oneself and comes up behind the rock |
| 2 the canyon | The torch's one shadow: soft, no crawling. The wall by one's hand is not burnt white |
| 3 the squeeze | One gets through without turning the mouse. The camera never looks into the rock |
| 4 the crawl | One goes down on one's belly by oneself, and up again after |
| 5 the black hall | The roof is not to be seen. The dearest place: its frame time |
| 6 the glow | Is there a seam where the ways' rock meets the city's? A hitch as the city comes into sight? |
| 7 the cove | The raft floats still, 60 m over the sea, and does not jump. Two free hands on the mast take it down |
| 8 the low roof | One lies down on the raft. Press a hand on the roof: she goes on. Does her cabin or a post jam? |
| 9 the race | She knocks on rock and comes off it. Nobody is thrown through a wall |
| 10 the arch | The lamps, all at once, and the city mirrored |

**Stand-ins:** the sea past the cove's mouth is a flat sheet; a mast laid down looks broken; the raft has no pole and no lamp of its own, so carry a torch; a friend is not seen to crawl.
**Not tried anywhere:** a raft with a cabin or stores under the low roof, two players, a save made in there, and which of the game's sounds of wind and sea are still heard inside.
