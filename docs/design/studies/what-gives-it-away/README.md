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

The towns, the same way: `towns/README.md` (#1709).

## What a stranger called them (an agent told nothing, before and after)

| | Before | After |
|---|---|---|
| the tree | charcoal beams; paper or sheet-metal stars | the trunk reads as wood; the leaves are cut paper up close |
| the weed line | spilled soil, a flat printed stain, bark mulch | dried seaweed, twigs and bark chips, with white shell specks |
| the standing stones | coal, chocolate | real lichened rock, the best objects here; a blur within two metres |
| the planks | cardboard, chocolate, plastic | old split driftwood with nail holes |
| the grass by the stones | fur, carpet, doormat | reads as grass, convincing close by; a brown carpet further off |
| the grass on the sand | puddles, camouflage paint, floating fir trees | tufts, still seen as little triangles |
| the bushes | paper stars over green tents | cut leaves on sticks, a dark core still seen under some |
| the stones under the plank | crumpled paper, crystal, a glass jar | granite, pitted limestone or coral; straight edges seen |

# Home's village and its beach (#1709)

Seventeen of a player's pictures of home, shown three times to three agents told nothing. Before beside after, morning, noon and evening:
`home-dock.jpg`, `home-lane.jpg`, `home-boats.jpg`, `home-close.jpg`, `home-grove.jpg`, `home-gardens.jpg`.

| | Why it looked so | The mend, at its root |
|---|---|---|
| wood, stone and cloth of one flat colour | A kit look with no painting of its own said nowhere of its paint it lay, so one texel coloured all of it | `KitGrain`: each substance's own small drawing (timber, bark, straw, stone, coral, weave, plait, rope, leaf), laid by the metre; rings on a round end; the look's mean colour kept |
| posts and stones in facets | A round solid's sides had one normal each | `KitMesh.RoundNormal`: the same triangles, lit round |
| washing like boards | `StiltParts.Hung` and `Canopy` were rows of thin boxes | One sheet with folds and an uneven hem, in fewer triangles; a narrow one tapers and turns as a leaf does |
| leaves of four corners | `PlantBrush.Kite`, the taro's leaf, the kit's cards, the garden's far lumps and cards | Near, a big leaf has shoulders, a point and a fold; far bushes are ragged, not diamonds; undersides differ leaf by leaf |
| smooth grey trunks | Only the flora's trunks were barked | `_Barked` on the ordinary islands' trees; `PalmPlan.RingShade` rings a palm |
| the paper fire | Tongues of one flat orange, lit by the sun | `FlamePaint`: a painted flame that burns by itself and reflects next to nothing |
| black beds, torn cloth | The two faces of a sheet lay on each other, and which was seen was chance | `Grown.Leaf` holds them 4 mm apart |
| turquoise vinyl in the spring, foil between the taro | One bright flat colour | A bed of pebbles, a falling thread of water; the rows' water dark, with a muddy bank |

Draw them again: `node tools/kit-bench/scenes.mjs docs/design/studies/what-gives-it-away/home-views.json <folder>` with
`BENCH_PEOPLE=unity/Assets/Boat/People/Whole`, and `node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --hour 9 --eyes path20,grove,gardens,behind,shore`.

## What a stranger called them

| | Before | After three rounds |
|---|---|---|
| logs, posts, beams | concrete pipes, plastic, cardboard tubes | wood; the logs' bark and rings still "printed" |
| stones | clay eggs, bread rolls, polystyrene | speckled granite to some, polystyrene to others |
| washing and awnings | foam slabs, painted planks | cloth with a visible weave, stiff at its folds |
| tree crowns, crops, bushes | origami, card squares, kites | folded paper still, the leaves too big; "fairly pleasing" from the path |
| trunks | plastic pipe | grey tubes with streaks |
| the fire | orange card, traffic cones | paper or plastic shards still |
| the beds | tar, bin liners | mended after the last round, not shown again |
| the spring | turquoise vinyl and a stick | mottled stone; the water a white thread |

Still named and not mended here: sand, sea and clouds (the bench's own stand-ins, or another's work), the old man's skin under his net's shadow, people's
folded clothes, the lamps' ringed halos (the bench's), the walls' weave read as tiles.
