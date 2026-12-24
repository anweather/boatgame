# The friends' walking page, a third time: home as the game has it now

The page a friend was sent (`pages/walk`) had fallen behind the game. This is what its places looked like and what they look like
on `pages/walk-third`, before on the left, now on the right, at a person's eyes, 1600 by 900 each. Taken in a browser with no graphics
card (SwiftShader), so nothing here says how it runs on a real one. The page is made by `tools/walk-page` (its README says how).

| Picture | What to look at |
|---|---|
| `01-dock` | cut leaves on the palms and the red tree; the breadfruit over the roofs; a wood where the hill was bare |
| `02-middle` | the red tree by the fire, its leaves and flowers with an edge of their own |
| `03-breadfruit` | the tall breadfruit with the picking stage and its pegs: it was not there |
| `04-from-the-stage` | what one sees from its boards, fourteen metres up (before: the same spot, in the air) |
| `05-from-the-raft` | home as one sails in |
| `06-kas` | Kas's tree and the ones round it |
| `07-the-way` | light through the leaves and on the way |
| `08-the-wood` | ferns that are ferns |
| `09-the-stream` | a stream with a bed; no flat grey ribbon |
| `10-the-fall` | the fall over its ledges, the rock, the pool's outflow (before: a sheet on a slope that nobody could walk to) |
| `11-first-landfall` | the near village's palms |
| `12-the-gorge` | pines, birches and heather with an edge |
| `13-evening-door` | the ring of rock by the game's own shader |
| `14-greylag`, `15-the-cay` | the ship's deck; the palms one wakes under |

## Two strangers, told nothing

Shown the new pictures alone and asked what the place is and what looks made by a machine. Both named every place rightly, and would walk in: one
by the dock (`01`), the other among the palms (`11`), the ship second. What they held against it, worst first, and what was done:

- **The pale wedge of water toward the arch** (`13`): the sky mirrored through the arch, with straight sides. It is on the page online too. Not mended.
- **The fall**: its rock ends sharply against the bare slope, the lowest water is a solid white cone. Both are the game's own shapes; worth a look there.
- **Tree trunks and the tree fern's stem** are smooth tubes, branches burst from one point. The game's own shapes too.
- **The mirrored village** has hard blotches (`01`, `05`). As online.
- **The picking stage's poles** were pink and green: mended, each is one wood now.

## What it costs

On a computer's screen (1280 by 720), triangles and draws a frame at the heaviest of the place's own eyes, and triangles at the middle one,
the page online before the new one (`count.mjs --wide`):

| Place | Heaviest before | Heaviest now | Middle before | Middle now |
|---|---|---|---|---|
| `the-cay` | 308,063 / 120 | 372,687 / 123 | 224,701 | 223,989 |
| `home-village` | 851,219 / 419 | 884,918 / 478 | 508,333 | 560,684 |
| `home-hill` | 810,640 / 619 | 815,399 / 693 | 687,877 | 700,120 |
| `home-fall` | - | 421,982 / 214 | - | 421,982 |
| `near-village` | 697,789 / 327 | 745,469 / 316 | 529,295 | 618,821 |
| `the-gorge` | 884,743 / 440 | 822,091 / 454 | 13,862 | 13,862 |
| `chalk-quarter` | 646,297 / 484 | 662,743 / 482 | 452,679 | 452,268 |
| `fjord-town` | 809,942 / 577 | 802,440 / 577 | 590,388 | 591,649 |
| `ash-garden` | 673,966 / 372 | 673,966 / 367 | 627,633 | 627,633 |
| `cone-landing` | 655,619 / 612 | 653,180 / 613 | 565,952 | 564,009 |
| `salt-quarter` | 531,250 / 675 | 531,116 / 675 | 248,782 | 249,230 |
| `whale-bones` | 614,288 / 300 | 614,288 / 300 | 611,080 | 611,080 |
| `bone-landing` | 1,019,170 / 386 | 1,004,973 / 383 | 393,711 | 392,148 |
| `giant-landing` | 1,035,932 / 376 | 1,035,531 / 376 | 726,604 | 724,430 |
| `stilt-quarter` | 1,068,813 / 343 | 1,070,869 / 343 | 993,698 | 987,479 |
| `cap-landing` | 1,186,330 / 569 | 1,170,654 / 561 | 876,671 | 881,733 |
| `cap-wood` | 689,565 / 317 | 667,729 / 315 | 648,576 | 648,576 |
| `rookery-landing` | 957,782 / 354 | 882,661 / 355 | 595,843 | 534,758 |
| `hulk-landing` | 1,134,048 / 351 | 1,133,302 / 352 | 895,405 | 894,884 |
| `greylag` | 545,881 / 351 | 657,323 / 418 | 257,185 | 264,766 |
| `evening-door` | 809,461 / 378 | 928,946 / 307 | 710,551 | 734,982 |

The whole page: 268 files and 110.3 MB before, 256 files and 109.1 MB now, none over 1 MB. On a phone's size every place was opened: all within
the page's limit of 250,000 triangles and 92 draws but the Chalk City, which asked for 93 in two runs and 92 or fewer in a third.

**Opening**, on a line of 10 Mbit a second, a browser without a graphics card, one run each, before and now: home village 4.0 and 5.8 s, hill 6.5
and 7.6, near village 3.6 and 4.3, Evening Door 4.7 and 5.8, the ship 3.9 and 5.6, the cay 3.3 and 4.4, the gorge 8.9 and 9.8, the Cliff of Birds
4.5 and 4.0; the fall, new, 6.2. **The hill, the fall and the gorge are over the six seconds asked for.** The same page gave 7.0 and 4.2 s for the
hill in two later runs, so these are rough.

**Windows**: Microsoft's compiler, run here, reads the slowest shader (the Door's rock) in 3.0 s, about 2.1 on the user's PC; a plain one stands
in until it is ready. The next took 1.8 s here with other work running, 0.4 alone.

## What only a real card showed

On the owner's PC (RTX 4080, Edge, Direct3D 11) twenty of the twenty-one places ran at 7.6 to 8 ms a frame; **the fall above home drew nothing** and
took the browser's graphics down. The rule for the page: **what a function that may `discard` gives stands in a variable of its own before it is handed on.**
`toned(Frag(...).rgb)`, where `Frag` may leave a pixel out and `toned` writes over what it is given, makes Microsoft's compiler lose the value ("invalid
access of unbound variable"). The mend is one line in `page/homefall.js`; the stream, the sheet and the spray were already written so.

- **The game does not have it:** `FallRock` under `_BED` compiles by Unity's older compiler, the same one, in every keyword set (3.8 s at most here).
  The game leaves the pixel out by `clip`, and hands nothing to `toned`.
- **Every shader of every place**, as a computer and as a phone makes it, was linked and drawn with once by Direct3D 11's way and that compiler, with no
  Windows (`tools/walk-page/windows.mjs`; Wine): about 62 programs, all draw. On the page as it was, the gravel alone fails, with the PC's own words.
  It says that a shader compiles and draws, not how fast, nor that its picture is right: an NVIDIA driver was not asked.
- **The slowest are the gorge's two rock shaders**, some 33 to 37 s each here under Wine with four at once; the next is the Evening Door's, 12 s. That may be why
  the gorge took 10 to 11 s to open on the PC; not looked into, as asked.

## What was left as it was, and what to know

- The Ash Garden, the Mushroom Wood and the whales' beach are the ones online: their islands have grown in the game, and the ways and eyes set by
  hand no longer fit. The first dawn is not in: what it shows is one of the three cities.
- Frames a second on a laptop were not measured.
- The counts in `tools/work` and `tools/crossing` that the lint holds the code to were written as they are after the merges, not worked down.
- Home and the towns each had a `KitGrain`; home's is `HomeGrain` now. `KitTogether` was not changed, so in Unity plain looks of home's that
  are drawn together may miss their grain: worth a look there.
- `IslandPlantsStep`'s plants laid alone miss most of the wood; the ashore bench (`Stands.Own`) lays them alone.
- Tests: `ALooksColourIsItsPaintingsMean` (island maker) fails, and fails the same on `stack/1224-after`. The project's
  other 1,461 passed but `APlaceIsOneLineInOneFile`, which this branch's merge had broken; it is mended and passes, and the project was not run whole
  again after that. Its 185 long tests are skipped by default and were not run. `WhileItWeighsGarbageEachPartSaysWhatItMade` failed in 2 of 24 runs; its files are not touched here. `arm.test.mjs` fails on its short
  count (2 of 660 step into water, 1.98 allowed) and passes on its whole one (`MANY=2000`). `opens.test.mjs` needs the page with the crossing for the cay.
- `cross.mjs` came home again in 2 of 4 runs on the new page and in none of 4 on the page online (four at once on a slow machine): the raft runs
  ashore by the dock. Not looked into further.
