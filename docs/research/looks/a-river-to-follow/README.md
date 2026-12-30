# A river to follow (#1756, briefs 531 and 542)

The Valley Island's river from a spring under a crag to a mouth behind a sand spit, and now, by the same rules and the same switch, rivers on
the ordinary islands. Behind `-river-to-follow`, off. Every picture here is the bench's (the game's own shaders) or the page's,
nobody has seen or heard it in the game, and no frame has been measured.

**Walk it:** the page *A river to follow* (`node tools/river-page/make.mjs` makes it): the valley's river, and a stream on a pine island beside it.
"Sound on" lets one hear them.

| Picture | What one meets |
|---|---|
| `1-lagoon-and-wet-sand.jpg` | slack water behind the spit: wet sand, ripple marks, a tide line |
| `2-cut-bank-in-the-gap.jpg` | a cut bank: turf over the edge, roots, a line of stones, sand, old gravel |
| `3-bend-with-birches.jpg`, `4-riffle.jpg`, `5-trunk-across.jpg` | the meadow |
| `6-fall.jpg` | the fall, its rock running on into the hillside |
| `7-steps.jpg`, `8-spring.jpg` | the climb, and the spring under the crag |
| `9-` to `12-pine-island-*.jpg` | an ordinary island of world 1 (538116144): its falls, its stream, a bar, its mouth |
| `13-who-lives-there.jpg` | heron, kingfisher, frog, trout (the page) |

## What was asked, and how it stands

1. **The fall:** its rock runs 15 to 23 m into the slope to both sides, broken into ledges and fallen blocks, with a gap to climb through; moss,
   ferns and a dark wet band in the spray; the pool heaves and boils.
2. **The cut banks** have layers, hanging roots, a line of stones, turf over the edge and slumped turves: 944 m of them. At the steps the brown
   earth is rock and grass now. What had made it brown was the fine ground, which paints every steep place as earth.
3. **Lagoon and beach:** a wet edge that dries upward, ripple marks above and under the water, a tide line; gravel goes over into sand in patches.
4. **White water** is bubbles close by; foam gathers behind each stone and trails off, and quick water sends threads into the pool below.
5. **The crag** closes the valley from hillside to hillside.
6. **Sound:** riffle, fall, slack water and spring each have their own, made from numbers as the game's are. A bank or a hill between dulls them,
   so quick water is heard before it is seen. Checked by measure only: nobody has listened yet.
7. **Alive:** trout that dart, a kingfisher that dives and flies on ahead of the walker, a heron that lifts off, frogs that croak and jump in;
   heron and deer tracks. All new and small: the game had only a frog, and none for this island.

The walk is as it was: 703 m, 7.7 minutes, nothing to climb.

## Rivers for every island: twenty worlds

`IslandRivers` hands each island's three longest streams (2.6 km at most, unless the first alone is longer) to `RiverRules`. Every stream of worlds
1 to 20 was given them, on every island over 90 m that is no great city's:

| Over 20 worlds | |
|---|---|
| lines of water looked at | 5,139 |
| made rivers | 1,616, on 760 islands |
| of these, a walk from the sea (or the river it joins) to the head | **1,467, nine in ten**, on 728 islands: 52 to 96 a world |
| the walk | half of them over 7.7 minutes; 1,018 of five minutes or more; the longest 46 |
| left as they were | 1,910 past the island's share, 479 too short, 402 over a cliff with too little below it, 388 gorges, 191 too flat, 94 through a place people live, 59 along the edge of a drop |

A stream that comes over a cliff is made a river from the cliff's foot on, where enough is left below it.

**The wait** (15 islands picked at random in three worlds, the better of two runs each, on this container): about 1.7 s more for each kilometre of
river. Under 600 m, 0.2 to 0.8 s; an island with some 3 km, 3 to 8 s. The valley isle: 1.3 and 2.5 s more in two runs, where the brief for the first
round allowed 2.

**What breaks**

- 149 rivers cannot be walked to their head: somewhere the way is too steep or the water too deep. Most are on the moor, the jungle and the pine
  islands. Each was tried within 16 m of the water only, so some may have a way farther off. 58 cut more than 15 m deep into a ridge.
- 32 let more than one bank in fifty stand lower than the water
- 56 have a bank heaped more than 3 m high, the worst 16 m, where a stream runs beside lower ground.
- On the strange islands (fungus, rust, glass and the like) a river has water, stones and banks, but nothing grows or lives at it.
- The far view of an island still shows its old streams, and a great city's island keeps its old ones.
- With `-worn-gorges` the gorge keeps its own water; both switches at once were not tried.

## The one water

`RiverWater` (the sheet) and `RiverWater.shader` are the one place for a stream's water. Brief 540 can take both by handing in a `RiverLand`: the
stream on the pine island runs over wet sand into the waves with them (`12-pine-island-mouth.jpg`), which is what 540 is asked to mend. Its branch
was not there yet, so nothing of it is in here.

## In the game (the PC, 29 December 2026)

Opened in a Windows build in world 538116144, seen from above and at eye height with the switch and without. Mended on this branch for it:

- The fine ground round a river and round every village was never told that the island has the made look, so it lay in dark green squares. This
  shows in today's game too, and the mend holds with the switch off (`GroundStep`, `GroundLookStep`).
- The gentler beach dug a trench behind the Valley Island's coast cliff; it now spares hills (`IsleFileBeaches`, with a test).
- The water is drawn to 2600 m, not 1600: from 600 m up the rivers and lakes were dry beds (`RiverNear.WaterWithin`).
- From above, clear water over gravel read as a dirt road; it now hides more of its bed the farther the eye is (`RiverWater.shader`).
- The squares are laid ahead of the work that can wait: beside a river at the start of the game it lay dry for the first minute (`RiverNear`).

## The worst faults now

1. **At the first cut bank** (place 2) it runs at 114 frames a second in a build at 2560x1440, under the line of 120, and some stones hang out of
   the bank in the air. Dark three-cornered scraps lie round the pine island's spring. See "In the game" below.
2. **The wait on islands with long rivers.**
3. **The steep rock beside the steps** stands in smooth columns, and the page's ground is plainer than the game's.
4. The jagged cliff behind the spit is the isle file's own. The tide does not move the mouth. Each player sees their own birds and fish.
5. The page is 28 MB; its first load takes a while.

## What it changes on the isle

D55 says the valley plays as its file has it. With the switch on it does not, near the river: the valley floor is filled by up to about 9 m, the
lake stands at 2.7 m, and the rock at the valley's head is a crag 116 m wide. That is for the user to say yes or no to before it is on for all.

## What was read

By search, in words: no photograph was looked at, so the pictures are judged against what these say a river looks like.

- Pools five to seven widths apart, step pools one to four, and which bed goes with which slope: Montgomery and Buffington,
  <https://fs.usda.gov/rm/pubs_journals/1995/rmrs_1995_montgomery_d001.pdf>; Buffington and Montgomery,
  <https://www.fs.usda.gov/rm/pubs_other/rmrs_2013_buffington_j001.pdf>; the Forest Service's stream simulation guide, appendix A,
  <https://www.fs.usda.gov/biology/nsaec/fishxing/publications/PDFs/AOP_PDFs/AppendixA.pdf>.
- A mouth turned along the beach behind a spit, with a lagoon: a Canterbury thesis,
  <https://ir.canterbury.ac.nz/server/api/core/bitstreams/23f4631e-3293-4881-9682-dc179600be69/content>, and Coastal Wiki, "Morphology of estuaries".
- Plants in bands by height above the water: Hoag,
  <https://www.riversedgewest.org/sites/default/files/resource-center-documents/Riparian_Planting_Zones_Intermountain_West.pdf>.
- Not found, so made by judgement: how far apart log jams lie, which plants take a gravel bar, where ferns stand.

This round looked nothing up: the banks' layers, the foam and the animals' ways are by judgement.

## Checked

`RiverToFollowTests` (16), `IslandRiversTests` (6), `RiverRecipesTests` (3), the fine ground's and the isle file's; `RaisedTheSame` with its long
ones (60): with the switch off every island, home and city is what it was, to the bit. All assemblies and both river shaders compile as Unity
compiles them (D3D11 and Metal); the page's ten programs draw on Windows' Direct3D 11; lint, "no errors".

## Next

1. The PC: `-river-to-follow`, walk the valley's river and the pine island's (world 1), listen, measure the frame at the fall and the wait.
2. Then choose how much river an island may have: two lines and 1.5 km would about halve the longest wait.
3. Lay a long river in parts as one comes near it, as the broken cliffs are.
