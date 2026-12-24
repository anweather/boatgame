# What gave the game away aboard (#1709)

The raft made a home (`-raft-made`) and the ship made a home (`-ship-made`), on the game's own sea. Before left, after right, morning, noon and
evening: `raft-lights.jpg`, `deck-lights.jpg`; at noon and in a breeze: `raft-close.jpg`, `ship-more.jpg`. Four strangers, each told nothing: one before, three after a round each.

| | What a stranger called it before | What the last ones called it | The mend, at its root |
|---|---|---|---|
| the ship's deck | (strangers saw it only once its steps were gone: "laminate, flooring samples") | "real wood, the most convincing solid surface here" | A board's tone was picked every 1.5 m, on one line across the ship. Now a whole plank has one tone and its own end, and is painted wood (`DeckWood`) |
| logs, posts, boxes | "wood-print plastic", "grey foam block" | "closest to real wood"; some still "printed plank", dark in shade | One painting of wood in the round, checks, knots, sawn ends with rings (`AboardPaint.Wood`), laid by the metre |
| cord and lashings | "bent plastic pipe or macaroni" | "reads as rope at a distance"; close up "a kinked tube with stripes" | Rope had no picture of its own twist: `LaidLine`, laid by its own thickness; lashings end inside the log |
| the mat | "printed vinyl, a checkerboard" | "woven matting", flat; "snakeskin" at 0.7 m | Eighty tiles, each starting the weave again: now one sheet, one weave, worn in the middle |
| the thatch | "cut yellow card triangles" | still "cut cardboard strips" | Leaves with ribs and browned edges, bent, narrower. **Not done** |
| the hanging fish | "flat card lozenges" | "leather pouches", probably fish. **Not done** | A split fish's outline, tail up, no two alike, painted |
| casks, jars, sacks | "plaster", "blank plastic" | cask "passable wood", jar "terracotta"; sacks "stained card". **Sacks not done** | Paintings of staves, thrown clay, sackcloth |
| the ship's coils and the nest's rim | "a wicker ring", "stone with black stripes" | "one solid ring", "knitting or rubber". **Not done** | Twisted line and a loose end; the turns want to be real turns |

**The sails and the seated sailor are the bench's stand-ins,** not the game's (`Sail.shader`, the people's own bodies), so what was said of them is
not counted. The mark on the raft's sail is drawn six times finer in the game.

Draw them again: `node tools/sea-bench/bench.mjs draw --craft docs/design/studies/what-gives-it-away/aboard/views.json#tiller-noon --out a.png`
(about 15 s; the first in each weather some minutes).

## Left, worst first

1. Thatch: strips still. It wants straw as fine as the home village's (`HomeStrands`), or a cut-out picture.
2. The nest's rim and the coils: real turns, which cost triangles she has not got (59,997 of 60,000 on the last night).
3. Lashings within a metre: three-sided, stiff in the bend, and some loops stand off the beam.
4. Hanging fish and sacks: shape before paint. A fin, an eye socket; folds and a slumped side.
5. The ship's mast still reads as reeds to some; her balusters, white bulwark and furled sail are untouched.
6. Foam between the logs is brighter than all round it.
7. A gale's breaking crest has a straight top. It is the wave's own shape, the same sums in `SeaWaves.cs` and `SeaWaves.hlsl` that the boats ride, not the foam's.
8. Foam ending at the hull in a line did not show in these pictures; one's own hands and the game's sail cannot be drawn by the bench.

# The second time: thatch, coils, the nest, fish, sacks

Before left, after right: `second-raft-lights.jpg` and `second-ship-lights.jpg` (morning, noon, evening; the nest morning and evening), `second-raft-close.jpg`,
`second-ship-close.jpg`. Three strangers, each told nothing, after rounds 2, 3 (its thatch and fish drawn again) and 4; "before" is what the first time's last stranger said.

| | Before | What the last stranger called it | The mend |
|---|---|---|---|
| thatch from below | "cardboard strips" | "convincing reeds, the best view of the thatch" | Its own painting (`AboardPaint.Under`): leaflets over battens, tied |
| thatch from outside | "cardboard strips" | "reads as thatch from its outline"; close up "printed raffia ribbon", its fringe "paper triangles". **Half done** | Six courses a side of leaflets painted four deep (`Thatch`), leaflets out from under each hem, a thick ridge, a fringe that sways (`RaftHem`) |
| the ship's coils | "one solid ring", "knitting" | "good twist, but too few turns, a neat wreath" | Real turns with a loose end (`SoftShapes.Coil`) |
| the crow's nest | "knitting or rubber" | "good weathered wood" | Staves, two hoops, a wooden rail to lean on, bound with rope |
| the hanging fish | "leather pouches" | "recognisable at once", but "stitched leather" with a drawn face. **Half done** | Split down the back, head and all, tail tied to the line |
| sacks and bundles | "stained card" | "burlap weave is good", bundles "clearly cloth", "evenly puffed"; the dark ones "crumpled lumps" | One sagging shape gathered at the neck (`SoftShapes.Sack`), woven cloth, one lying in the hollow of two |

## Left, worst first

1. The fish's flesh: brown and matt, one design at nine sizes. It wants light through it, which the kit's shader does not give this look.
2. Thatch at arm's length: flat bands with clean edges. A cut-out picture for the hem would end it. The fine ribs across the straw are probably the bench's own
   shadow (the sails show the same): look in Unity before mending.
3. The net heap on the ship's deck ("folded card, a crab"), the basket's lumps and smooth inside, the rolled blind ("snakeskin"): not in this brief.
4. The rope bands round the ship's mast have angular ends (eight sides); she has 31 triangles left on her last night.
5. Not begun: the mast's cracks, the furled sail, the foam between the logs. Lashings are half round now, for fewer triangles, and were not judged close up.
