# An ice cave a raft can row into (#1761)

The page is on `pages/ice-cave`: 1 to 6 the views (1 km off, the milky line, the mouth, the bend looking in, the bend looking back out, the innermost room), T light, W A S D rows, Shift faster. Made by `core/Experiments/E1761`; drawn on a software renderer, not in Unity. Nothing in the game changed. Pictures 1 to 6 are the views at noon, 7 all six in a low sun (left) and under an overcast sky (right).

**It is the game's own ice wall.** The page draws `IceStrip`'s face for seed 1 with the game's own shaders (`IceFace.hlsl`, `IceDrift.shader`) and the drifting ice `IceDrift` lays there. The cave is cut in the foot of a real place in it, 30 m east of a crevasse 103 m deep; `e1761 sites` lists the other crevasses that would do. Only the ice inside the cave, and round its mouth, is painted anew.

**Where the light comes from.** Daylight comes in at the mouth and is thrown from wall to wall, and it comes through the ice from the open air and from the crevasse, losing red first, then green, with every metre. Under a black sky the cave is black; a test holds that. So it darkens from the mouth to the bend, then brightens again, blue, where the crevasse is a few metres off behind the ice. White ice is full of air, clear ice is deep blue, dark lines are dirt.

**The sign.** Milky turquoise water runs from the mouth to a sharp, wandering line some 880 m off, set west as the drifting ice is. The meltwater keeps a way open through the brash.

| Seed 1 | |
|---|---|
| Cave | 102 m of water; mouth about 10 m wide, 6 high; 6 to 8 m wide past the bend; room 16 to 20 m wide, 10 high; water 4.5 m deep |
| Rowed by a script on the page | in and out again in 3 minutes, never stuck |
| Cave's ice | 81,000 triangles, 4.1 MB with one light, 5.0 with the page's three |
| The wall, 18 km, and the drifting ice | 74,000 triangles, 2.4 MB; 276,000 triangles, 7.5 MB |
| Milky water's map | 1024 x 1024: 2.1 MB |
| Time to make, four cores | 14 to 19 s for all: 5 to cut the cave, 8 to 13 for its light |
| Time to draw here | 1.7 to 7 s a frame, several pictures at once, on a software renderer; no graphics card has timed it |

**To know when judging**

- From 1 km, at a raft's eye height, the sign is a thin turquoise strip at the wall's foot: clear at noon, faint under cloud, all but gone in a low sun. From a masthead it would show better; that was not pictured.
- The eye gets used to the dark: inside, the page brightens the picture up to some 7 times. The game has no such thing; without it the room is nearly black.
- The three lights are worked out beforehand. The game's sun moves, so it would need a few such sets to go between, or cheaper sums.
- The milk's colour, the drips and the still water in the cave are the page's own. The ice wall's mirror image in the sea is stronger than a windy sea would give.
- Close to, the game's wall beside the mouth is smooth great planes, plainer than the cave's ice, and a thin seam shows over the mouth.
- No sound: the ice's creak before it calves is not here. No photograph was opened; the traits are from knowledge.

Again: `e1761 tell <folder>`, then `make.mjs`, `see.mjs --time`, `windows.mjs` (each file's first line says how).
