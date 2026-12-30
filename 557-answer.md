# The worn land in the real game, 30 December, 01:10

`docs/research/looks/old-land/in-unity.md` on `origin/feature/1770-old-land` (9d360e211) has the pictures and numbers: merge that push first (tablelands stay as today, green ground is never worn to sand, no lake spills, cliffs leave the path alone).
**Judged:** jungle and pines clearly better than today, moor and rust better, **the palm island's rock no**. For your round, worst first:
1. **Holes in the pine island's new hillside; the sea shows through** (`pines-holes`). The rock as first made has no gaps: pieces are lost later, when the game cuts, joins or shows them. The PC looks for it until about 02:30 with the Editor open and pushes if it finds it; you look in plain code: count the edges with one face, after each step, on every worn cliff of worlds 1 to 3, and hold it by a test. Beside the holes, flat square sheets of turf lie on the rock with straight edges: broken edges, or none.
2. **Palm islands: rock like bites out of the grass,** dark ovals with a jagged hem, no reason for being there. Rock comes out along one line, a bed or a spur, with loose stones and thin turf at its hem, or not at all on these low green islands.
3. **Streams** are the old painted ones: worn land must bring its brooks (`feature/1756-one-kind-of-stream`, `-river-to-follow`); without that switch no new stream. A pale smear lies on the moor's beach, pale blocks from above.
4. **The high views cost a quarter of the frames** (moor 163 to 123, jungle 159 to 122, pines 148 to 120; the line is 120): cheaper rock behind the brow and far off, never fewer plants.
5. An island stands 2 to 7 s later than today.
6. From the beach one often sees no difference: the worn shape should show there too (a spur that comes down to the shore, a valley's mouth with its brook).
