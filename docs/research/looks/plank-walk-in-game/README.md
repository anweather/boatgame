# The plank walk in the game (brief 703)

Behind `-plank-walks` (off) fourteen islands, one or two in each of the eight worlds, have a rickety walk of boards along a sheer sea cliff, 62 or 78 m long and 22 to 31 m up. A stair hewn into the same cliff leads up to it from the water, halfway is a niche with a bench, at the end a hollow and a fog bell. It lies on the game's own broken rock, cracks aslant and no columns.

**Look first at** `pictures/from-the-boat.jpg`, `pictures/bird-mountain-from-the-boat.jpg` and `pictures/the-bell.jpg`.

**Try it:** `folder/The plank walk.cmd` beside a play build's `Boat.exe`. It stands you on the landing at the stair's foot in world 1, the ship lying 95 m off. The Debug page has "Sail to the plank walk".

**No Unity was here.** All of it compiles as Unity would and the rules are tested, but nobody has walked it with the player's own body, heard it, or measured a frame. That comes first.

## What happens there

- **The boards** sink a finger's breadth under everybody who stands on them, the beams with them, so one feels the other's step. They creak by their age; a pebble rolls off and is long in falling.
- **The edge** holds whoever only strays and lets go of one who walks straight at it for half a second.
- **The chain:** close an empty hand near it and it slides along with you for as long as it stays closed. Holding it, nobody goes over, and the wind does not press. In a storm nobody goes a step without it.
- **The red cloths** lie in the wind that blows there, and so say how it is before one sets a foot on the boards.
- **The bell:** an empty hand pulls its rope. It swings on for three strokes, by the clock everybody shares, and sounds later the farther off one is. It is set to carry 1.8 km in clear air and 2.8 km in fog, where at the thickest one sees 40 m. A boat hears it from there even though the island is not raised for her.

## The rock can be cut

`RockCuts` (`LandPlan/`): hand the broken rock a shape and it is gone from what is drawn, from what one stands on, and from what still holds. The niche, the hollow and the stair are three such shapes; a cave or a tomb would be a fourth. An island that hands in none asks nothing.

The stair is new. A walk can lie on many cliffs with no path near, so each brings its own way up, with the steps of 699's kit, hewn, and two places to rest.

## Which islands

| World | Islands (km from home) |
|---|---|
| 1 | 537067584 pines (25), 537591856 pines (34) |
| 2 | 537591872 organ (39), 537853968 bird mountain (43) |
| 3 | 538247184 bird mountain (60), 538771568 moor (95) |
| 4 | 537591872 pines (38), 537591728 bird mountain (42) |
| 5 | 536281024 bird mountain (38), 536150048 organ (38) |
| 6 | 536281104 bird mountain (31), 536281120 bird mountain (32) |
| 7 | 537853840 bird mountain (61) |
| 8 | 537460720 bird mountain (24) |

They are the nearest to home that hold one, not chosen by where courses pass. Neither island the brief named for a start holds one together with its stair: in world 2's jungle (537198560) the rock under the stair is too cracked everywhere tried, and on world 8's nearest bird mountain (536674304) the boards or the falls fail. So the start file goes to world 1's pines. `pictures/the-niche.jpg` was taken on that bird mountain before it was dropped.

On each of them a test raises the island as a player has it, walks from the landing to the bell and back, steps off every two metres (every fall clears the rock by 0.8 m or more), swims back to the landing (at most 109 s) and looks for rock where one walks, sits or rings. That is 700's own walker, not the game's player. All fourteen were also tried with the start file's switches for the land on (`plank-places -held`).

## What it costs

- 0.6 s more on a worker when such an island is raised; read from its file the second time, with the very same walk.
- Triangles: 86,000 if every stretch were near at once, 7,400 farther off, 498 from the sea in one draw.
- On every other island, and with the switch off, nothing is laid, cut or drawn.

## What is not right, worst first

1. Not seen in Unity: the player's feet on the stair, the hand's pose on the chain, sound levels, frames a second.
2. It stands only with `-old-land` and `-no-columns`, as every start file has them. On other land there is none.
3. A mate's hand on the chain is not shown to the others.
4. On the granite of world 1 the lowest steps go through a dark slot between two blocks.
5. In places the boards stand a metre off the rock, over bare beams.
6. `pictures/fog.jpg`: the bench fogs the walk and the rock but leaves its sky clear and tints the fog too blue. It shows only that both fade alike.
7. The bell's sound is made from numbers, and nobody has heard it.
8. The dust under the boards is not drawn, and the pebble is only heard.

## What comes next

1. The PC or the Mac walks it from the start file, two together: one rings, one steers by it in fog.
2. Choose the islands by the courses between places.
3. A stair that turns, for the two islands the brief named.

## The checks

`PlankOnIslandsTests` (17), `PlankInGameTests` (5), `PlankWalkTests` (23), `PlankRecipesTests` (2) and the older rock tests pass. All 88 assemblies and the new shader compile. **The lint does not end "no errors":** its five errors are shader lines over 200 characters in `Sky/Shaders/` (`Afterglow`, `BrokenOvercast`, `OvercastEvening`), which came with 700's branch and are not touched here.

Pictures: `tools/ashore-bench`, with `--planks`. Places: `dotnet run --project core/Islands -c Release -- plank-places 7 -broken-cliffs -cliffs-in-layers -no-columns -old-land`.
