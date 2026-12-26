# An ice cave a raft can row into (#1761)

The page is on `pages/ice-cave`: 1 to 6 the views (1 km off, the milky line, the mouth, the bend looking in, the bend looking back out, the innermost room), T light, W A S D rows, Shift faster. Made by `core/Experiments/E1761`; drawn on a software renderer, not in Unity. Nothing in the game changed. Pictures 1 to 6 are the views at noon, with the first round beside them for 1 to 3 (`-before-`); 7 is all six in a low sun (left) and under an overcast sky (right).

**The mouth, second round.** The first round's mouth sat in a flat blue panel with straight borders and a square ledge before it. Now the ice from 20 m west to 27 m east of the mouth and some 20 m up is one worn skin: an uneven brow hangs over the mouth with 27 icicles, the foot is undercut at the water, and the scoops and the blue fade out in patches into the wall's own ice. Where the worn ice ends it lies on the game's wall to the hair, so nothing shows a seam; a test holds that. The mouth flares outward and is darker inside its edge. The milky water has clouds and streaks and mirrors the wall and the sky near by. Inside, the walls, their light's sums, the drips and the water are as they were; only the first 16 m are up to 0.9 m higher and a little wider, to meet the larger mouth.

**It is the game's own ice wall.** The page draws `IceStrip`'s face for seed 1 with the game's own shaders (`IceFace.hlsl`, `IceDrift.shader`) and the drifting ice `IceDrift` lays there. The cave is cut in the foot of a real place in it, 30 m east of a crevasse 103 m deep; `e1761 sites` lists the other crevasses that would do. Only the ice inside the cave, and round its mouth, is painted anew.

**Where the light comes from.** Daylight comes in at the mouth and is thrown from wall to wall, and it comes through the ice from the open air and from the crevasse, losing red first, then green, with every metre. Under a black sky the cave is black; a test holds that. So it darkens from the mouth to the bend, then brightens again, blue, where the crevasse is a few metres off behind the ice. White ice is full of air, clear ice is deep blue, dark lines are dirt.

**The sign.** From 1 km it is a dark mouth under a white brow, and a band of milky water nearly twice as tall as before. The water runs from the mouth, wider than before and thinning in streaks, to a sharp, wandering line some 910 m off, set west as the drifting ice is. The meltwater keeps a way open through the brash.

| Seed 1 | |
|---|---|
| Cave | 102 m of water; mouth about 10 m wide, 7 high, flared to some 15 at its lip; 6 to 8 m wide past the bend; room 16 to 20 m wide, 10 high; water 4.5 m deep |
| Rowed by a script on the page | in and out again in 3 1/2 minutes, never stuck |
| Cave's ice | 81,600 triangles (81,000 before), 3.1 MB with one light (4.1), 3.8 with the page's three (5.0): the floor under 2.6 m of milky water, which nobody can see, is left out |
| The wall, 18 km, and the drifting ice | 74,000 triangles, 2.4 MB; 265,000 triangles, fewer than before since the milky water is wider |
| Milky water's map | 1024 x 1024: 2.1 MB |
| Time to make, four cores | 14 to 19 s for all: 5 to cut the cave, 8 to 13 for its light |
| Time to draw here | 1.7 to 7 s a frame, several pictures at once, on a software renderer; no graphics card has timed it |

**To know when judging**

- From 1 km, at a raft's eye height, the band is still thin, since one looks along the water: clear at noon, fair under cloud, all but gone in a low sun. Part of its gain from there is that the line lies 30 m nearer the eye. From a masthead it would show better; that was not pictured.
- The eye gets used to the dark: inside, the page brightens the picture up to some 7 times. The game has no such thing; without it the room is nearly black.
- The three lights are worked out beforehand. The game's sun moves, so it would need a few such sets to go between, or cheaper sums.
- The milk's colour, the drips and the still water in the cave are the page's own. The ice wall's mirror image in the sea is stronger than a windy sea would give.
- Beyond the worn ice the game's wall is as it was: smooth great planes with straight edges, a painted crack, and the low shelf at its foot, which begins again, ragged, some 15 m to each side. A bigger change there is a change to the whole wall.
- No sound: the ice's creak before it calves is not here. No photograph was opened; the traits are from knowledge.

Again: `e1761 tell <folder>`, then `make.mjs`, `see.mjs --time`, `windows.mjs` (each file's first line says how).
