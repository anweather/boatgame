# What gave the game away on the first two islands (#1700)

Eight things on the ground, seen in a player's build on 2026-12-23. Before and after, by the ashore bench: `cay-day.jpg`,
`cay-noon.jpg`, `near-isle-day.jpg`, `near-isle-noon.jpg`.

| | Why it looked so | The mend, at its root |
|---|---|---|
| the foil tree | The flora's stand never told its shader that leaves are lit alike from both sides, nor that it stands in the open: normals were turned inside out by the way a face was wound, and the sky's light cut to a dark forest's 0.35 (the height that brings it back was read from a shape one unit tall) | `FloraStand` sets `_LitAlike` and `_FootLight`; the shader takes the height in metres; limbs are one skin through their joints, leaves folded on twigs, bark furrowed |
| the weed line | A mat of one brown filled the line's whole core, frayed by sticks that all lay one way | `BeachWrack`: no mat; crumbs, stalks and leaves each on its own, their share by the heap, gone in long gaps |
| the coal stones | The palms' black lava stone, darkened again by the cliffs' streaks, a flat face at a time | `MadeGround.Weathered`; the streaks are for cliffs only; normals rounded, stone grained, grass up its foot |
| the planks | One look, one colour, laid flat on the sand | A painting of their own (`WreckPaint`), and each lies rolled and tipped, an edge under |
| the doormat | One tone, one height | Height by drifts, long beside stones, short by a path; greener and yellower ground; it grows up to a path again |
| the dots in rows | A blade seen low is cut by eight shells, and its lean from one to the next was wider than it is thick | The blade is followed through the shell, lean and all, and on sand it grows in tufts |
| the lime bushes | Leaves twice too bright, stars of eight round a faceted ball | Darker greens, leaves along a twig with the crown's own normals, the core small and dark |
| the paper stones | Flat facets, white | A painting of dead coral, round normals, sunk in the sand |

Draw them again: `node tools/ashore-bench/bench.mjs draw 1 cay <folder> --hour 7.6 --set _BeachLook=1,0,0,0 --eyes '1.7:21.6:1.7>1.5:23.9:0'`
and `draw 1 near <folder> --plants --eyes 'byTreeHeliotrope:0:11:60'`.
