# The cloud with hard edges, as if cut out with scissors (476)

All pictures are the sky bench's (the game's own shaders and weather, no Unity, no sea under the horizon), 1920x1080.

![Before](before.jpg)
![Now](now.jpg)

Close, before at the left and now at the right:

![Close, before and now](close.jpg)

Moving, one second, the eye flying at it: [before](before.mp4), [now](now.mp4). A bigger storm 9 km off: [before](close-by-before.jpg), [now](close-by-now.jpg).

**Which cloud.** Not a near one: it is the first shower of every new world, 22 km from home's beach and 10 km high, at noon ten minutes in, seen through the game's narrow lens. The bench gives it with the same lobe, notch and patches as
in the game's picture. Taking the storms' own body out of the shader takes the cloud away; without the islands' clouds it stays.

**Why its edge was hard.** The body went from nothing to solid at its skin at once: a look along the rim was full some fifty metres in, by the sums, two or three dots at that distance. The white patches are the same thing inside the outline, a lit billow
before a shaded one, each with such a skin. Each suspect alone, by how wide the rim is (kept dots from clear to solid, two dots of the screen each; the fair clouds beside it 5.3):

| | rim |
|---|---|
| as it was | 4.7 |
| the skin's step made gentle | **7.4** |
| the body a tenth as thick | 7.2 |
| no light's steps; no storm's darkness; the fluff's edge softer; steps a quarter as long | 4.7 |
| no fine billows | 4.9 |

**The mend** (`StormBody.hlsl`). The body thickens slowly over the outer hundreds of metres, by the depth squared, wider with distance, and quickly behind that, where nobody sees in. In the test's view, the same sky with the eye tipped up, the rim went from 4.7 to 6.9. The sun comes through it
as through the others' rims; making it brighter than that was tried and drew a white web over the dark base. The crowns stay firm, and the base is kept firmer than the sides.

**The cost**, counted in sums of the whole sky a dot (the march alone beside it):

| | before | now |
|---|---|---|
| this view | 5,368 | 5,414 (+0.8 %; march 3,669 to 3,713, +1.2 %) |
| a storm 9 km off | 6,970 | 7,024 (+0.8 %; march 5,408 to 5,454, +0.9 %) |
| a storm 14 km off, 471's view | 4,417 | 4,437 (+0.4 %; march 3,205 to 3,220, +0.5 %) |

A soft rim asks for more lit looks. It is paid for by not reading the shelf's, the scraps' and the base's noise where they are nothing, and by a slice of the body that adds under 15 % to a dot taking the light of the slice before it. That last one moves a dot
by 0.1 to 0.2 of 255 on the mean, and one in a thousand by 8 to 14.

**Other skies** (fair, overcast, dusk, night, from 3 km up): the same to the byte. A view with a shower at its margin differs there alone.

**The other kinds near by**, at 9, 12, 16:30 and 18: [an island's own cloud among heaps, fair clouds, a small shower at 6 km](other-kinds.jpg). The first two do not have the fault and were not touched; the shower is drawn with the mend.

**The compilers.** The newer one takes all 264 variants of `CloudPass.shader` and `Sky.shader`, 2 s at most. The older one (Windows' own `d3dcompiler_47.dll`, under Wine, four at a time on this machine) takes the march in 18 forms and refuses `SKY_FLUFF` alone (X8000), as it did before and which a build leaves out;
`SKY_MIXED` was not asked. The march needs 106 s for 104 (`SKY_HEAPS`), 141 for 133 (`SKY_ALL`) and 96 for 84 (`SKY_HEAPS` with a flash). The other passes and the skybox compile too with those two looks. Only a build in Unity is the word.

**The test:** `tools/sky-bench/no-scissor.test.mjs`, half a minute: the rim's width, 4.7 on the old shader, which fails, and 6.9 now. The bench's others pass too; `flight.test.mjs`, made for a graphics card, was flown at 640x360 (its eight flights, no bad number) and its planted
bad number at 1280x720.

**What is left.** Close by, a lit billow before a dark one still has a readable outline, softer than before. No card has timed this: look at it on the PC at noon, ten minutes into a new world, from the beach toward the south-west.
