# The two ways to the city in the cave, in the game (brief 372)

The way in on foot (brief 314, 332) and the black river (brief 333) stand round the city (brief 360), by the game's own code and shaders. Behind `-hollow-ways`, off, and on no map.
**Never seen in Unity:** it compiles as Unity would (68 assemblies, both new shaders for Windows and the Mac), and every picture here is the bench's. The page for whoever has Unity: [`unity/docs/dark-places.md`](../../../../unity/docs/dark-places.md), "The two ways in".

Left the page, right the game's shaders, the same eye:

![](pictures/on-foot-page-and-game.jpg)
![](pictures/river-page-and-game.jpg)

The ten alone, 1600 by 900, in [pictures/](pictures/). The last one stands twelve metres before the page's eye: where the page's stands, the city's own rock is already open overhead.

## What is lost, what is won

| Won | Lost |
|---|---|
| The rock is the pages' rock, to the bed and the seam, with the pages' own three patterns | **The green glimmer that tells one to dive** is hardly there; the sea cave is darker than the page's |
| Both ways and the city are one: one walks or drifts out of the dark into the town, with nothing loaded between | **The cove is grey-blue:** no green on its ledges, no rock mirrored in its water, no open sea past its mouth |
| Black water that shows the lamp and the lit walls again, and foam that goes round with the stream | The foam in the race is a net, not streaks |
| Light laid once from the real openings: nothing in the dark parts sees the sky | **The black hall's floor is darker than the page's:** the game's torch reaches 14.7 m |
| A passage costs what is in it: 39 thousand triangles at the middle eye | Soot and painted hands on the walls, the crab, the stone that comes loose, straws from the roof |

Not in the bench's pictures but in the game: the torch, the hands, the raft, a hand torch's shadow, and torchlight on what lies about (the cairn is black here for that reason).

## The three moments of dread, checked

| Moment | How it stands in the game |
|---|---|
| The torch leans before one sees the opening | The wind a torch asks for is the cave's own air in there: 0.86 m/s in the low arch, 0.61 in the breathing crack, always onward, and dead still in every wrong way. At the game's own lean that is a small tilt: **look whether it is enough** |
| The roof comes down over the raft | From 7.8 m to 0.44 m over the water in 16 m: 7.8, 6.2, 2.4, 1.3, 1.0, 0.7, 0.6, 0.5, 0.4, a step every two metres |
| The dark pipe before the lamps | On its rock the city's light is under one hundred-thousandth for 30 m, then 0.0001 at 301, 0.0006 at 314, 0.003 at 322, and there the arch full of lamps |

## Gone through

All on the triangles the game collides with, by the pages' own walker, pilot and rules (`core/Tests.Islandmaker/HollowWaysTests`, 17):

- **On foot** eleven legs, every one to its end and back: sea to ledge 344 s, ledge to sea 347 s, the three wrong ways, the ring, the rope at the balcony both ways, the way up from the pool under the fall and down again.
- **No hole:** of 900,000 looks from 600 eyes 43 go through a crack between two finenesses of rock, none as wide as a finger downward. 33 meet rock that would not be shown; there it is black, never sky.
- **The raft** is the game's (`BoatDesign.Raft`, her hull in the water). Cove to town in 285 s with the pilot, 26 of them touching rock, the hardest knock 2.7 m/s, in the race.
- **Nobody's hands:** the roof takes the mast after 42 s, she turns in the black glass, goes under the low roof, and over the fall after 475 s, as on the page.
- **Held fast nowhere:** set down in eight places, turned across or backward, she is 30 m on within 37 s.
- In the core the touch of rock is a stand-in for Unity's physics. That is the thing most worth trying.

## The numbers

| | The ways | The city |
|---|---|---|
| Rock, thousands of triangles | 1,828 near, 446 from far | 725 near, 180 from far |
| The rest | water 105, things 36 | houses 1,486, small things 814 |
| At the six dearest eyes | **231, 230, 228, 226, 223 and 221 thousand, 106 to 119 draws** (all round the black hall) | about 690 thousand, 600 draws, seen from the ways |
| At the middle eye | 39 thousand | |
| On the graphics card | 86 MB | 156 MB |
| Stood on, before cooking | 24 MB | 27 MB |
| File | 17.4 MB | |
| Read and made ready on the workers | 0.3 s the file, 1.4 s the patterns, 0.7 s the shapes | 0.5 s |
| Made with the build | 70 s | 9 min |

The city is drawn only while an eye in the ways can see out to it: 48 of 976 places. Times are .NET's on a server; Unity's runtime is slower, how much is not known.
**Whether every step stays under 4 ms is not known either:** each lays one cube at most (the largest 6,177 corners), all sums are done before; the log says the longest.

## What the game had none of

| Missing | What it takes | |
|---|---|---|
| Rock seen by a torch an arm away | `CaveRock.shader`: wet stone that shines, beds, hollows, mud, dripstone | **built** |
| Water that runs in the dark | `BlackWater.shader` | **built** |
| A body that crawls, squeezes and dives | the page's `PassageBody` as one more way of being for the sailor (`Play/SailorCave.cs`) | built |
| A river for a boat | the sea answers with it (`World/CavesHere.cs`): no second way | built |
| Hands on the roof and the wall | a free hand pressed on rock pushes the raft off (`RiverHands`) | built |
| A mast that is laid down | two free hands on it for 5 s; until it has a look of its own it leans as a broken one does | stand-in |
| A pole, a lamp that hangs, an ember | things to hold: the oars and a torch do for now | not built |
| Green seen under water, soot, painted hands | a glow in `BlackWater`, marks in `CaveStone` | not built |
| Two on one raft, a friend in the crawl | the cave's body is one's own only; a friend is drawn standing or swimming | not built |

## The two sounds

Nothing is wired. What the game has that serves, from the dark by ear (brief 320), all plain C# in `Sound/`:

- **One's own breath:** its rule is `Play/Cave/CaveFelt` (how close the walls are makes it fast and shallow). It asks for the room left and right, which `PassageShape` answers.
- **The city's murmur from far:** `CaveWays` carries a sound round corners through a net of passages, and `PassageNet` is one. The murmur itself is the city's (`Resources/TownSound/hollow`). It belongs at the two mouths, not in the hall, so that it comes along the passage.
- `CaveEcho` works out how a hollow answers from a distance to its rock: hand it `PassageRock.Air`. `CaveAir` gives the draught's note and the drops.
- `TownSound` and `PlacesSound` do not serve: they go by distance as the bird flies, and would be heard through the rock.

## Drawing them again

`tools/dark-bench/README.md`.
