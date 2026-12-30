# The castle island in the real game

29 December 2026, on the user's PC at 2560 x 1440. Build: `unity/Builds/castle-island-1` in the main clone; start it with `-castle-isle` (the island is in world 1, 72 km from home). Five rounds of pictures, and a last build that only put the steps' edges back and took the earth off the bridges.
The small pictures in [in-unity/](in-unity/) have the page on the left and the game on the right; the whole ones lie in the build's `pictures/`.

## What is right

- The castle, gates, village, shrine, temple, hall, terraces and red gates stand as on the page, with its tiles, plaster, coursed stone, boards and paper windows.
- The ways and courts are pale trodden earth with petals on them; the pond mirrors trees and bridge, with koi in it; the bamboo stands by the red gates; the cherries are in flower.
- The 32 people, the deer and the herons are there; at dusk lanterns and windows light.
- From far out at sea the island has its woods, its cherries, the castle and the sea gate.

## What is wrong, worst first

1. **Darker than the page.** The game's own light makes shade and leaves darker and browner, and the sky a deeper blue. The cherries are a stronger pink than the page's near white, and on their shaded side grey.
2. **At dusk the woods stay too green and the cherries too bright**, and the sky is grey where the page has violet. The leaves' light is the game's own, shared by every island.
3. **People close by are coarse**, their faces most of all, and they walk up to you and stand in your way: one spoils the lantern picture of the street (a clear one from the fourth round is beside it).
4. **Steps are thinner than on the page**: the earth laid over the ground hides about 4 cm of them.
5. **Small faults on the ground:** a mossy slab across the way by the rice bridge, a dark stone through the steps of the red gates, a dark crack on the bridge's boards there.
6. **The change from far to near can be seen**: the far trees are plain eight-sided crowns, and the island takes about 15 s to be made when one comes near.
7. No sound of its own, and nobody talks.

The smoke in the rice picture is another island's.

## Frames a second, with everybody there

| Place | Frames | One in a hundred slower than |
|---|---|---|
| From the sea | 225 | 16.9 ms |
| Sea gate | 184 | 10.3 ms |
| Low way under the cherries | 156 | 10.6 ms |
| Rice | 139 | 37.2 ms |
| Red gates | 166 | 13.7 ms |
| Shrine | 225 | 6.0 ms |
| Pond | 194 | 12.8 ms |
| Castle from its court | 209 | 7.8 ms |
| Top storey | 176 | 16.5 ms |
| Village street | 233 | 11.6 ms |
| Landing | 187 | 11.9 ms |
| Rice planters | 216 | 9.0 ms |
| Gate | 202 | 8.4 ms |
| Hall in the castle | 316 | 5.0 ms |
| Pond, lanterns | 167 | 11.5 ms |
| Street, lanterns | 252 | 5.5 ms |
| Castle, lanterns | 207 | 8.9 ms |

All are above the line of 120. Each place was timed for 5 s, about 10 s after the camera was put there, and each had single long frames of 31 to 99 ms; what makes them was not looked into. The rice has the most of them.

## Walked by script

From the landing up the village street, through the gate, up all the stairs to the top storey: every place reached, nothing invisible in the way, no falling through. In the build before, also down again and back to the square, and the cherry way.
The way through the red gates stopped at a bridge whose edge was 40 cm high; the bridge now reaches further and the whole way was walked to the shrine. The walk was in the fifth round's build; the last one changed nothing that is solid.

## Not tried

- `-castle-start` (a voyage that begins before the sea gate) and sailing there with a boat: the pictures were taken by flying there.
- A second player, and the Mac.
- The tea path, the temple's and the mountain's ways on foot. The pond's shore was walked, but the script could not cut across to its beginning from the cherry way.
