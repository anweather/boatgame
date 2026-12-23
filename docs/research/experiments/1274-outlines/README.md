# #1274: can you tell the islands apart from the sea?

**Verdict: from 5 km partly, from 10 km hardly, from 20 km not at all. One mark on the skyline helps, and is worth a
task.** Today three islands in five of medium size or more have nothing to know them by from most sides, even from 1 km:
they are low humps. With a mark each, half of them have something to know them by out to 7 km, and a quarter of
them out to 10 km.

What the marks do **not** do:

- From a quarter of the way round, a crew picks its island out no more often than before, by a sum that reads outlines.
- Along the sea lanes, two islands that look alike are in sight about as often as before.
- 20 km stays empty. That is the world's curve, not the islands' shape.

Everything here is off in the game: `IslandShape.mark` is empty and nothing fills it.

## 1. Drawn

`core/Experiments/E1274/` draws any island of any seed from the raft's deck (eye 2 m, 60 degrees over 1080 rows, the
2,000 km world), in about 0.2 s a picture:

`dotnet run --project core/Experiments/E1274 -c Release -- draw <folder> <seed> [keys]`

- The shape is the game's own far shape (`IslandFar`): the coarse island within 12 km, the recipe's stand-in past it.
- The colours are the far island shader's sums said again in C#: sun, sky, dulling, haze, curve, tone curve.
- The sky and the haze are the game's `Atmosphere`, in dry air. The sea is a flat stand-in. There are no clouds, no
  waves and no plants but the palms the far shape has.
- It has not been held against a Unity picture.

`drawn-pine-fells.png` is one island from 20, 10, 5, 2.5 and 1 km, at noon and against a low sun.

## 2. Asked by numbers

300 islands, 60 from each of seeds 1 to 5, the great cities' left out, from eight sides. Every table is in
`numbers-before.md` and `numbers-after.md`.

| from | in sight | tall, pixels (median) | wide, pixels | something to know it by, before | after |
|---|---|---|---|---|---|
| 1 km | 100% | 25 | 519 | 28% | 46% |
| 2.5 km | 98% | 9 | 200 | 20% | 46% |
| 5 km | 89% | 5 | 103 | 13% | 40% |
| 10 km | 51% | 4 | 73 | 7% | 24% |
| 20 km | 12% | 3 | 32 | 0% | 0% |

- **"Something to know it by"** is a peak, a notch, a cliff at one end or a flat top, by plain rules in pixels
  (`Tells.cs`). It counts every island, the small unmarked ones too.
- **Why 20 km is empty:** the curve hides the lowest 74 m of an island there, and 13 m at 10 km.
- **Colour** tells more than shape close in, and fades: half the islands have a colour of their own from 5 km, a quarter
  from 7 km.
- **White islands vanish** against the pale noon horizon: salt pans, and much of the risen reef.
- **A lone tree, smoke, birds:** the far shape draws no trees but the palm isle's palms, and no made island's smoke. The
  smoking cone's plume is planned as a sight and drawn by nothing yet. I did not measure the birds.
- **Past 12 km the island changes shape.** The game then draws a stand-in with its own few hills, not the island's.

### How alike two outlines are

Two outlines are slid over each other and one is let grow or shrink by a quarter. The score is the share of area they have
in common, times how close their skylines run in the worst tenth. 1 is the same. Differences under 0.7 of a pixel are not
counted.

I marked forty pairs by eye before I saw their scores. The first twenty showed a simpler measure was too kind to broken
skylines, so I changed it. On the twenty fresh pairs (`twenty-pairs.png`) all five I called alike score 0.78 or more; of the
eight pairs that high, five were alike, two near and one plainly different. So **0.78 and over is "alike"**. One pair of
eyes did this, mine, and I am not a person at sea.

From 5 km, 2.4% of all pairs are alike before, 1.2% after. **The kinds that make the same shape again and again** are the
crescent (11% of pairs of two), the dome (8%), the ridge (7%) and the mesa (6%). The first three are all one low hump from
the sea. After, they are 7%, 4%, 3% and 2%.

### Picked out among four

A sum in place of a crew: it has seen the island from close by, and picks it among four of about its width. Chance is 25%.
It reads single pixels, so a person will do worse. Medium islands and larger:

| from | same side, before | after | a quarter round, before | after |
|---|---|---|---|---|
| 2.5 km | 88% | 90% | 76% | 71% |
| 5 km | 86% | 89% | 71% | 68% |
| 7 km | 79% | 85% | 66% | 65% |
| 10 km | 62% | 71% | 53% | 55% |
| 14 km | 36% | 37% | 36% | 37% |
| 20 km | 29% | 30% | 29% | 30% |

A second measure, half of it only what stands out of the skyline, says the same (69% from 10 km on the same side, 51% a
quarter round). This is #1300's warning again: a mark changes the outline, and also makes it change more from side to side.
Marks that hold best a quarter round, from 5 km: the tooth, the broken hill, the great tree and the fingers (74 to 77%).
Worst: the row of stacks (36%, only 6 islands), the stand of trees (48%) and the arch (58%).

### Two alike in sight, under way

Along every sea lane's way, and from home to the nearest great city, a look round every 4 km (163 looks on five seeds;
`ways-before.md`, `ways-after.md`):

| | before | after |
|---|---|---|
| islands standing out at once, median | 3 | 4 |
| looks with two alike in outline | 20% | 25% |
| two alike in outline and colour | 9% | 10% |
| two alike in what stands out too | 19% | 18% |

So one look in five has a pair alike, and the marks do not mend it. More islands stand up out of the sea to be compared, and
the measure of whole outlines hardly notices a tree on a hill. Seeds 1, 4 and 5 have the pairs; seeds 2 and 3 almost none.
Most are a dome with a dome, or a dome with a mesa or a low big island.

## 3. Asked of people

`page/index.html`, with its pictures beside it: a near picture, four far outlines, "which is it?". Round one is the islands
as they are, round two other islands with a mark each; twelve questions a round, four each from 2.5, 5 and 10 km, twenty
degrees round from the near picture. It ends with how many were right at each distance. It keeps and sends nothing. It asks
nothing from 20 km, where there is nothing to see. The far pictures are up to three times the size they have in the game.

Nobody has played it yet. The curator puts it online.

## 4. Mended

`IslandMark` and `IslandMarks` in the island maker, called by nothing but this experiment and its tests. An experiment
usually keeps its own copies; this brief asked for the makers' own rules behind a switch, so the switch is that field.

- **Which islands:** medium or larger (150 m in radius and up), but the great cities' and the sleeping giants.
- **Ten marks:** a leaning tooth of rock, three uneven fingers, two horns with a saddle between, a table top, a hill broken
  off to a cliff on its weather side, a stack off the weather shore, a row of stacks, an arch, a stand of tall trees, one
  great tree.
- **Which one:** by the rock (a new line in each biome: fire, beds, old hard rock, soft), the age from the seed (the sea
  cuts stacks and arches out of old islands, a young one is broken off), and the weather side. Never the same within 15 km.
- **Where:** near the middle for those on land, so a mark does not slide along the skyline; on ground that no site, way,
  field, stream, lake, view or landing uses. A mark that would still move something is taken away and a smaller one tried.

Five rounds, 24 outlines from 5 km, before on the left and after on the right: `sheet-round-1.png` to
`sheet-round-5.png`.

1. The first shapes. Stacks found no room, wide islands ran off the sheet, some marks were absurd (273 m).
2. Sizes held, summits found, sea marks kept to low cliffy islands. Trees read as boxes.
3. Fingers in a triangle, trees rounded, nothing thinner than the far shape's own grid can hold.
4. An arch with sky through it, a great tree with a crown on a trunk.
5. Marks nearer the middle; anything that moves something refused; the wood one lumpy mass.

### Twelve real islands sailors know by their outline

From general knowledge; I looked nothing up.

| Island | What tells it | Mark here |
|---|---|---|
| Ball's Pyramid, off Lord Howe | a blade of rock straight out of the sea, a volcano's core | tooth |
| Eigg, Scotland | the Sgurr, a prow of hard lava left standing on a low island | tooth |
| Tindholmur, Faroes | a slope up to a row of five jagged points, sheer behind | fingers |
| Skellig Michael, Ireland | two peaks with a saddle between | horns |
| Dutchman's Cap (Bac Mor), Treshnish Isles | a crown on a flat brim, a hat from every side | table |
| Bora Bora | the square block of Otemanu over a flat reef | table |
| Hoy, Orkney | the Old Man, one stack off a cliff | stack |
| The Needles, Isle of Wight | a row of chalk teeth running out from the point | row of stacks |
| Perce Rock, Quebec | a long slab with an arch through its end | arch |
| Torghatten, Norway | a hat of a hill with a hole right through it | arch |
| Ailsa Craig, Firth of Clyde | one steep round dome alone in the middle of the way | none: its place tells it |
| Stromboli | a plain cone, known by its smoke by day and its glow by night | none: smoke is missing here |

The last two are the lesson. A plain hump is known if it stands alone, and a plain cone if it smokes.

## 5. Proved again

- **Numbers:** the tables above.
- **Room:** on seeds 1 to 5, 953 islands are of medium size or more; 880 are given a kind (the rest have every kind that
  suits them within 15 km) and **773 get their mark (81%)**. Sea marks fail most: the row of stacks fits about half the time.
- **Nothing moved** on those 773: every landing, site, way, view, sight, bird roost and shoal is where it was. The first try
  did move something on an island of seed 2, so the maker now checks each mark itself.
- **One thing does move: the hawk.** It roosts on the highest ground, so on 423 islands, more than half, it now sits on the
  mark.
- **The count of islands** and the layout are untouched; seed 1's kept print is byte for byte the same.
- **The far view's weight:** I found no written budget but the grid of 160 by 160 points an island. A marked island stays
  inside it, with at most a tenth more points, plus up to 64 for an arch, a tree or a wood (`IslandMarksTests`).
- **What it would cost:** a mark needs the island's sites known. The far island is made today in 0.05 to 0.15 s without
  them; settling them takes 0.05 to 2 s more, on the worker.

## Found on the way: #935 and develop do not quite fit together yet

Four plain tests fail on this branch, and fail the same at the bare merge of `origin/feature/935-island-sizes` into
`develop`, before any of this work. They are #935's merger's to settle, and are left as they are:

- `RaisedTheSameTests.SeedOnesNearIsleIsMadeTheSame`: the kept print is of the old sizes. The merge and this branch both
  give `6251f5a81581f095`. Its long siblings (the isles and cities of 20 seeds) were not run.
- `LaneMeetingsTests.ARaftSailingHomesCalmLaneMeetsShips`: on seed 5 a raft on home's calm lane now meets no ship.
- `IslandSizesTests.AVastIslandIsManyHillsAndValleysNotASmallOneStretched`, for `pines` and `bamboo`: it holds a settled
  island's ground against a fresh one's, and `develop` now fills hill lakes as an island is settled.

The merge conflicted in eight files, settled by hand. The kept prints of seeds 1, 4, 5, 12 and 13 in `IslandSeedsTests` are
retaken: the five #1593 had moved on `develop`. The other fifteen are #935's own.

## What is not done

- No Unity: near looks, climbing, the collider, real trees in the wood, the arch and the great tree near by. `Span` gives
  their far triangles and nothing in the game draws them.
- A wood over the pale top of an island seems to float from 5 km (21 and 22 on the last sheet).
- The hill path to the best view (`Growth`) may choose the mark as its highest place. Not checked.
- Small islands and islets have no mark: 71% of them still have nothing to know them by.

## What the user decides

1. **Marks: yes or no**, after the page and `sheet-round-5.png`. If yes, I would leave out the row of stacks and keep the
   arch as a rare one.
2. **May the hawk move** onto the mark? I would let it.
3. **Past 12 km, the island's own shape** in place of the stand-in. Tried here with the marks on
   (`numbers-after-true-far.md`): from 14 km the island is picked out 49% of the time in place of 37%, from 20 km 37% in
   place of 30%, and twice as many are in sight from 20 km (22% for 12%). It means making far islands sooner.
4. **Smoke over the smoking cones and birds over the bird mountains**, seen from afar, and something dark on the white
   islands. By these numbers and Stromboli's example that is the next thing to try, more than another shape of rock.
