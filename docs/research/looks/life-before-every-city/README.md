# What grows before the city, for every city (#1807, brief 528)

Every city made land first now has its own growth, old things and beasts' tracks before its first house, and is planned round them. Behind `-life-first`, off, with `-land-first`. **No Unity was here:** all pictures are the ashore bench's, and no frame was measured.

| Look at | |
|---|---|
| `cone.jpg`, `stilt.jpg`, `salt.jpg`, `bone.jpg`, `cliff.jpg`, `giant.jpg`, `caps.jpg` | three places of each city, before on the left, now on the right, from the same eyes at 1600x900 |
| `lands.jpg` | the seven islands before anybody came |
| `plans.jpg` | each city over that map, today's plan beside the new one |
| `sheet-<city>.jpg` | the sheet of each city, and of the six towns, by `make-city.mjs ... --life-first` |

## 1. "This lies here because of that"

Each city is the game's own island under the game's wind. A place counts only if the same planner, with no life, lays it at least 8 m elsewhere or not at all. `LifeEverywhereTests` holds three for each city.

| City | Places | Which |
|---|---|---|
| volcano | 5 | Goat Road, Forge Road and Ohia Street on goats' tracks; a square under an old ohia; an ohia left at the roadside by the fields |
| stilt | 5 | the Long Walk and the Shore Walk where roots hold the mud; a deck round the first mangrove; the fields in the first dry clearing (171 m); a mangrove left where the mud ends |
| salt | 3 | a square at the old palms' well; the fields on grass over sweet water (280 m); the boilers beside the glasswort (112 m) |
| bone | 3 | Jaw Street on the sea lions' track; a square under the next whale's jaw; the fields in the rye the bones feed (54 m) |
| cliff | 4 | three gaps in the galleries where gannets sit; the fields on turf without burrows (29 m) |
| giant | 5 | Rope Walk and Rack Way on goats' tracks; a square at the old thicket; the racks by the thickets (35 m); a thicket left in a fold |
| mushrooms | 4 | Picking Way on a boars' track; a square round the old ring; the fields on open moss (47 m); the vats by the little caps (13 m) |

Whether an island is one of these three was also tried elsewhere: most have three or more, but mushroom islands 9 and 21 and cliff island 7 have one each.

**The towns:** Glassface 3, Blacksand, Rootend and Withyford 2 each. **Crabwater and Whitepit have none**: a channel and a rock face decide them, and near neither stands anything old.

Homes with life first: 214, 140, 124, 159, 188, 233 and 140; without: 214, 140, 124, 157, 198, 238 and 140. The cliff city gives ten homes to the birds. No promise is broken that people cannot do without.

## 2. What grows, and what each line rests on

| Ground | Grows | Rests on |
|---|---|---|
| volcano | bare young lava, then fern, then ohia with tree ferns; grass on old ash; woods the lava went round | plant succession on Hawaii's lava, and its kipuka [1, 2] |
| | breadfruit below, low stone walls between plots | the Kona fields [3] |
| mud | mangroves on the creeks' banks, young ones on broken water, nipa where creeks are sweet, hibiscus and fern on dry ground | belts by salt and tide [4] |
| salt | glasswort on the wet flats, crust, saltbush a hand higher, palms only at wells | belts by height over the tide [5]. **Not looked up:** palms on sweet water under dunes |
| whale shore | kale, marram, rye, wet slacks; the greenest round old bones | whale bones feed the ground round them for centuries [6]. The air kelp is the game's own |
| bird cliff | bare white rock, tussock over burrows, mallow in the lee, short turf inland | mallow on ground fed by seabirds, and never in one patch with burrows, for it chokes them [7] |
| hide | barnacles at the water, weed, thickets in folds, bare where it is warm | what settles on turtles, by flow and rubbing [8]; the rest is invented |
| mushroom wood | moss and shelves in shade, rings of little caps, puffballs in the open | fairy rings some hundreds of years old [9] |

**Not looked up or not found:** that goats keep young trees down, that breathing roots hold mud, what monkeys, boars and sea lions tread. These are from general knowledge.

**The caps and the whales** come from this step now, with the switch or without. Each stands where it stood, to the bit.

**What people did:** woods thinner toward the doors; stone rows, kelp banks, saltbush and mallow round plots; breadfruit, palms, nipa and little caps planted in rows.

**The ground's colour** follows what grows there, but for the green downs, which keep theirs.

## 3. The wait

The whole wait in plain sums, second run on 4 cores. All of these find their island in `chosen.txt`, with no city planned for it.

| s | without life | with |
|---|---|---|
| volcano, world 1 | 9.7 | 10.2 |
| cliff, 1 | 8.0 | 7.2 |
| giant, 1 | 1.5 | 1.5 |
| bone, 26 | 6.2 | 6.2 |
| salt, 12 | 4.4 | 4.6 |
| stilt, 26 | 5.9 | 5.4 |
| mushrooms, 12 | 6.9 | 5.7 |
| chalk, 1 | 9.0 | 8.4 |

What grows takes 0.2 to 0.6 s, what people change 0.1 to 0.4 s. Two faults were mended on the way: the fine ground asked for the same colour many times over (5 s on the volcano), and islands under 400 m planted all their grass at once (4 s). The chalk city gains by the first too.

## 4. Off, and the chalk city

- Off, every city is the one it was: `LifeFirstOffTests`, and the kept choices of the islands.
- With life, the chalk city's plan is the same as before this round, to the bit (islands 21, 18, 23 and 7). Its towns may move.
- The mushroom city has a second list of islands, `standsAlive`, for that switch: 0, 11 and 12 are too tight with life.

## 5. Not right yet, worst first

1. **Nothing was opened in Unity.** Plants went from some 12,000 to 480,000 to 910,000 an island. Of the sheets' count of triangles in a view (900 thousand allowed), the mushroom city (1,065), Rootend (1,001) and the bone city (933) are over. Rootend was counted before the mangroves were thinned by a third.
2. **The cliff's gaps do not explain themselves.** There are white stones and no birds. Broken ends of rock wall stand beside some.
3. The cliff city's fields lie at the foot of the face, not over the brow as its road says. So they did before.
4. Stand-ins: the ohia is the ash garden's brush tree; the old thicket is a big ordinary one and looks thin.
5. Of the cliff city's 27 corners two promise a bench and have none.
6. No beast walks these tracks in play.

## 6. Next

- On the PC: one start a city with `-land-first -life-first -island-plants`, and the frame in the mushroom city and on the stilt city's walks.
- Gannets on the kept ledges, and an ohia of its own.

## Tests

Green: `Tests.Freshcity`, `Look`, `Landplan`, `World`, `Crossing`, `Citykind`, `Hulkcity`, and of `Integration.Islands` the plants, the looks, two worlds made alike and life in the world.

In `Tests.Islandmaker` two are red, as they were before this round: the bone city's ground that looks like sea in one place, and `cap-landing`'s size. The rest of it that ran is green (over 1,000), but its one full run ended early for want of memory. `Integration.Islands` was not run whole.

## Again

```sh
dotnet run --project core/Experiments/E1792 -c Release -- life-kind <folder> <city>[+dirt] [seed ...]
python3 core/Experiments/E1792/lifepair.py <folder>/<city>-<seed> plan.jpg 330 marked
python3 core/Experiments/E1792/living.py <folder>/<city>-<seed>/was land.jpg
BENCH_GAME_WIND=1 node tools/cities/make-city.mjs <city> --life-first [--town <word>]
dotnet tools/ashore-bench/build/laid/ashorelaid.dll life-wait cone:1 -land-first
dotnet run --project core/Experiments/E1794 -c Release -- stands caps 40 -life-first
```

## Sources

Read as search summaries, not in full.

1. [Pioneer lichens, mosses and algae on Hawaiian lava](https://scholarspace.manoa.hawaii.edu/handle/10125/6105?mode=full)
2. [Mueller-Dombois and Boehmer, Hawaiian rainforest succession](https://bg.copernicus.org/articles/10/5171/2013/bg-10-5171-2013.pdf)
3. [Kona's fields](https://nps.gov/parkhistory/online_books/kona/history6b.htm), [kuaiwi walls](https://imagesofoldhawaii.com/kuaiwi/)
4. [Mangrove zones, Florida Museum](https://www.floridamuseum.ufl.edu/southflorida/habitats/mangroves/zonation/), [Cijulang River](https://journal.ipb.ac.id/index.php/jmht/article/download/33333/22506)
5. [Pioneer salt marsh, MarLIN](https://marlin.ac.uk/habitats/detail/25), [Noe and Zedler 2001](https://water.usgs.gov/nrp/jharvey/pdf/Noe%20&%20Zedler%20JVS%202001.pdf)
6. [Ancient whalers altered arctic lakes](https://www.sciencenews.org/article/ancient-whalers-altered-arctic-lakes)
7. [Tree mallow and puffins on Craigleith](https://nora.nerc.ac.uk/3398/1/VanderWalTreemallow1stP.pdf)
8. [Epibionts on loggerhead turtles](https://accstr.ufl.edu/wp-content/uploads/sites/419/Pfaller_et_al_Biodiversity_Notes_2006.pdf)
9. [Fairy rings, Utah State University](https://www.usu.edu/herbarium/education/fun-facts-about-fungi/fairy-rings)
