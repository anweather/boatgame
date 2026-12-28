# The two ways to the city in the cave, in the game (brief 372)

The way in on foot (brief 314, 332) and the black river (brief 333) stand round the city (brief 360), by the game's own code and shaders. Behind `-hollow-ways`, off, and on no map.
**Never seen in Unity:** it compiles as Unity would (68 assemblies, both new shaders for Windows and the Mac), and every picture here is the bench's. The page for whoever has Unity: [`unity/docs/dark-places.md`](../../../../unity/docs/dark-places.md), "The two ways in".

Left the page, right the game's shaders, the same eye:

![](pictures/on-foot-page-and-game.jpg)
![](pictures/river-page-and-game.jpg)

The ten alone, 1600 by 900, in [pictures/](pictures/). The last one stands seven metres before the page's eye: where the page's stands, the city's own rock is already open overhead.

## What is lost, what is won

| Won | Lost |
|---|---|
| The rock is the pages' rock, to the bed and the seam, with the pages' own three patterns | The sea cave's walls are darker than the page's, their white stripes hardly seen |
| Both ways and the city are one: one walks or drifts out of the dark into the town, with nothing loaded between | The cove has fewer broad ledges, and no open sea past its mouth |
| Black water that shows the lamp and the lit walls again, and foam that goes round with the stream | The foam in the race is a net, not streaks |
| Light laid once from the real openings: nothing in the dark parts sees the sky | **The black hall's floor is darker than the page's,** and a little darker again since the torch falls off faster |
| A passage costs what is in it: 39 thousand triangles at the middle eye | Soot and painted hands on the walls, the crab, the stone that comes loose, straws from the roof |

Not in the bench's pictures but in the game: the torch, the hands, the raft, a hand torch's shadow, and torchlight on what lies about (the cairn is black here for that reason).

## Mended after the curator's judgement of the ten eyes

1. **The town behind the pillar.** The old picture stood five metres too far back, the lake was not drawn at all from the river, and the river's own water lay over the lamps' second picture. Now the lake and its second hall are drawn whenever the town is seen from the ways, the river's last water lets them through, and one's eyes go by the raft's own lamp there, so that near rock goes dark and the lamps stand out.
   **Not there: the long broken streaks.** The city's branch (brief 401) had none yet; the lake's own sheet is what one sees, so whatever breaks the lamps in it breaks them here. **The great pillar has torn dark red and black patches:** they are in the city's own rock, not mended here.
2. **The dive glows green from above the water**, in the page's colour, and the sea's water in there is clear. Day no longer burns white on the roof: the sun counts only where a good part of the sky is seen.
3. **Rock by the torch** keeps its colour: its light is capped near by, the gloss of wet stone halved.
4. **The cove** is a grey day with green ledges, and its cliff stands in the water upside down: its rock drawn once more under it, the lake's own way (`Cave rock mirrored`).
5. **The dark beyond the light** is nearly black in the canyon: a torch's light falls off faster over distance on this rock.

**The last eye on a weak card: 10 to 20 ms, a reckoning and no more.** 728 thousand triangles in 677 draws, half of them the second hall. Rock of the ways on about three quarters of the picture, water on a third, the city on a fifth, its second hall on as much again, 1600 by 900: some 13 thousand million sums, which a card of 1.2 million million a second (a Radeon RX 560) does in 10 ms at its best. Nothing was timed. The dearest pixel is the city's rock (22,570 cycles by Mesa's compiler); the ways' rock is 10,004, their water 7,772, and the water is the first to make cheaper: it reckons its noise and could read it.

## The three moments of dread, checked

| Moment | How it stands in the game |
|---|---|
| The torch leans before one sees the opening | The wind a torch asks for is the cave's own air in there: 0.86 m/s in the low arch, 0.61 in the breathing crack, always onward, and dead still in every wrong way. At the game's own lean that is a small tilt: **look whether it is enough** |
| The roof comes down over the raft | From 7.8 m to 0.44 m over the water in 16 m: 7.8, 6.2, 2.4, 1.3, 1.0, 0.7, 0.6, 0.5, 0.4, a step every two metres |
| The dark pipe before the lamps | On its rock the city's light is under one hundred-thousandth for 30 m, then 0.0001 at 301, 0.0006 at 314, 0.003 at 322, and there the arch full of lamps |

## Gone through

All on the triangles the game collides with, by the pages' own walker, pilot and rules (`core/Tests.Islandmaker/HollowWaysTests`, 18):

- **On foot** eleven legs, every one to its end and back: sea to ledge 344 s, ledge to sea 347 s, the three wrong ways, the ring, the rope at the balcony both ways, the way up from the pool under the fall and down again.
- **No hole:** of 900,000 looks from 600 eyes 43 go through a crack between two finenesses of rock, none as wide as a finger downward. 33 meet rock that would not be shown; there it is black, never sky.
- **The raft** is the game's (`BoatDesign.Raft`, her hull in the water). Cove to town in 285 s with the pilot, 26 of them touching rock, the hardest knock 2.7 m/s, in the race.
- **Nobody's hands:** the roof takes the mast after 42 s, she turns in the black glass, goes under the low roof, and over the fall after 475 s, as on the page.
- **Held fast nowhere:** set down in eight places, turned across or backward, she is 30 m on within 37 s.
- In the core the touch of rock is a stand-in for Unity's physics. That is the thing most worth trying.

## The numbers

| | The ways | The city |
|---|---|---|
| Rock, thousands of triangles | 1,807 near, 441 from far | 725 near, 180 from far |
| The rest | water 97, things 36 | houses 1,486, small things 814 |
| At the six dearest eyes | **231, 230, 228, 226, 223 and 221 thousand, 106 to 119 draws** (all round the black hall) | about 690 thousand, 600 draws, seen from the ways |
| At the middle eye | 39 thousand | |
| On the graphics card | 85 MB | 156 MB |
| Stood on, before cooking | 24 MB | 27 MB |
| File | 17.5 MB | |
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
| Rock in still water | the rock drawn again upside down, and water that lets it through | built |
| Soot, painted hands | marks in `CaveStone` | not built |
| Two on one raft, a friend in the crawl | the cave's body is one's own only; a friend is drawn standing or swimming | not built |

## The two sounds

Nothing is wired. What the game has that serves, from the dark by ear (brief 320), all plain C# in `Sound/`:

- **One's own breath:** its rule is `Play/Cave/CaveFelt` (how close the walls are makes it fast and shallow). It asks for the room left and right, which `PassageShape` answers.
- **The city's murmur from far:** `CaveWays` carries a sound round corners through a net of passages, and `PassageNet` is one. The murmur itself is the city's (`Resources/TownSound/hollow`). It belongs at the two mouths, not in the hall, so that it comes along the passage.
- `CaveEcho` works out how a hollow answers from a distance to its rock: hand it `PassageRock.Air`. `CaveAir` gives the draught's note and the drops.
- `TownSound` and `PlacesSound` do not serve: they go by distance as the bird flies, and would be heard through the rock.

## Drawing them again

`tools/dark-bench/README.md`.
