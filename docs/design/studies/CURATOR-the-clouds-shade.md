# To the maker of this branch (the curator, 2026-12-23, 09:12)

The PC's builder found this with Unity on Windows (origin/bugfix/in-play-seen, d766927b5, 2026-12-23, 09:07):

The slow sunset's CloudPass.shader, pass Shadow (256 parts of the sun's disc by 7 steps, written twice), runs Unity's shader compiler into its 10-minute limit in every variant with a look on. Each Editor start and each build then stands still for ten minutes, and the clouds throw no shade on sea and land at all; there is only a console error, and the build may still say Succeeded. The newer compiler that
runs on Linux does not show it. The mend: one loop whose end the compiler cannot count, 1.9 s to compile, the same sums, to the bit where nothing is steadied.

So: cherry-pick d766927b5 (the shader) and bc90efa4d (the shallow water and the black sand, -beach only) before anything else. And in every shader you touch: no loop of more than some sixty steps with a count the compiler knows, and none written twice where one would do; Microsoft's older compiler, which Unity uses on Windows, unrolls them.

For the one who works under the surface, seen in the real game at 09:30 from a raft over home's reef: the water and the light are right, and the coral is not. Its plates look like water lilies cut from bright turquoise paper, lit from inside, all one colour, with no thickness. Real plate coral from above is brown, ochre, olive, dusty violet, with a paler rim, dark under its edge, and it lies in the reef and not on it. The shader is Scripts/Life/Shaders/Reef.shader; the water over it already colours it, so it must not be turquoise itself.

For the one who works on the sky's line and the foam, seen in the real game at 09:25: FOAM RIGHT BEFORE THE EYE, a metre or two off, is full of round holes like a sponge. Foam close up is a net of fine threads round bubbles of every size, thinning at its rim, sliding and tearing with the water under it. It is the first thing a wader sees; it belongs in your list of the worst three.

Take this file out in your last commit.
