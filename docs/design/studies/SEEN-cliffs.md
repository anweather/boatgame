# The broken cliffs, seen in play (2026-12-23)

The PC's round over home's cliffs and the jungle's (`-broken-cliffs`), at 2560x1440. Pictures: `unity/Builds/pictures/in-play-seen/round3/`
on the PC; the same views before the mend are in `round2/`.

**The one that mattered: the rock looked like camouflage cloth.** A broken wall was a patchwork of flat pieces, each lit or dark by
itself. Cause: a corner of the mesh (`CliffPiece.Corner`) kept `at`, then the way the face looks, then its paint; the mesh is told place,
colour, first texture coordinate, and Unity lays a mesh's streams in that order whatever the shader asks. So the shader
read the paint as the face's way and the way as its paint. The order is `at, look, way` now, and a test holds it
(`CliffPieceTests.ACornerLiesInMemoryAsTheMeshReadsIt`). Ruled out before it was found, so that nobody looks there again: the light and
its shadow, the sky's light, the grain and its bump, the stones' own shader, the chunks' fineness.

**Mended with it:** on stones before one's feet the grain was soft dark blots as large as a hand; near the eye there are two finer
grains now (27 and 9 mm) and the coarse one bends the light a third as much (`BrokenRock.hlsl`, `RockFine`).

**Right now:** the walls from the raft, from 45 m and from their foot, at 9, 12 and 15 o'clock; the trees on the rim; the gold sand against them.

**Left:**

1. **From two and three kilometres home is another island** (`home-2km.png`, `home-3km.png`, 12:00): a bald pale yellow hill, where from one
   kilometre it is dark broken rock under trees. The far shape has neither the rock's colour nor its trees. The rock's own
   `CliffLook.old` where the ground is steep, and a green where the trees stand, would do most of it.
2. **The jungle's rock is nearly black** at noon (`jungle-45-noon.png`), with pale lichen on it like splashed paint; from the sea it is
   a black slab. Its look is made from its biome's cliff colour. Half as light again and it would still be the darkest rock about.
3. **The sea does not touch the foot** (`film/f-cliff-a.png`, 45 m off, 12:00, and ten seconds of film there): the water ends on the
   stones in a straight line, no wash runs up them. The wet band over it is dark with short white strokes, all of a size, like strewn rice.
4. **The start.** With the broken cliffs on, home's ground takes 31 to 44 s to make before the first picture (12 to 27 s without them),
   `GroundStep` in the `ISLAND RAISED` line: a player looks at a dark screen for a minute. The Door's rock costs nothing there
   (it is read from its file in 0.3 to 0.4 s). Home is the same for every seed but its kept ground, so its walls could be read too.
5. Already with a cloud worker: two blocks at home's foot that hover over their own shadow (`home-foot-noon.png`).
