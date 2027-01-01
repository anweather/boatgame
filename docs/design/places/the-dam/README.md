# An island with a dam, and the lake behind it (701)

2026-12-31, round one. **The place stands and can be walked** on the page `the-dam`: https://claude.ai/artifact/9Scxg83zUzrX2jrvZXeXT1 (private).
Its land, wall, water and rules are plain C# with tests. **Nothing of it is drawn in Unity yet and no frame rate is measured.**

![](01-from-its-foot.jpg)

The red figure on the stair is a grown person. The sluice open:

![](02-the-sluice-open.jpg)

The lake full, and let down (the same eye):

![](03-the-lake-full-and-down.jpg)

More: [from a boat, the crest, the stair, the wheel](04-boat-crest-stair-wheel.jpg), [the overflow, the landing, the street, the jet](05-overflow-landing-street-jet.jpg), [evening and mist](06-evening-and-mist.jpg), [from above](08-from-above.jpg).

## Where: an island of its own

1. A dam wants a narrow mouth between two rock walls, a wide basin behind it, and high ground all round, or the lake runs out elsewhere.
2. **The Valley Island** has the river, but it is a file made elsewhere and fixed (D55). A lake there would drown the meadow and move its river, fire and paths.
3. **The great fall's gorge** has walls and water but no basin: the river comes off an open moor. The fall is also the reason to go there.
4. **The made islands' gorges** (D35) are cut so that water always finds the sea and never stands in a hollow. A dam would work against that rule.
5. **Hill lakes** are held by their banks and are small. A wall of 25 m on one would be bolted on.
6. **The great cities' islands** are full, and a city below a sluice is another story.
7. So the curator's guess is right: a ring of hills 89 to 119 m high, one gap to the south, the basin inside.
8. From a boat one sees a wall across a cleft with white water beside it, and not what is behind.
9. **Where on the map:** `DamPlaces` asks for 52 to 78 km from home and takes the nearest free square. Over 20 worlds it lies 55 to 127 km off, 77 in the mean, at least 38 km from every other new kind.
10. Adding it moves none of the others.

## What is there

- **The wall:** 25 m from its foot to its crest, 14 m thick at the foot and 4 at the top, bowed against the lake. Fitted blocks, each course set back from the one below, the largest at the bottom. A patch in small red stone, a breach shut with timber. It weeps in eight places, and moss and ferns grow there.
- **The stair** hangs on the dry face in three flights. **The crest** has the lake 2 m below one hand and the drop at the other.
- **The overflow** goes down eleven great steps by the wall's east end, under a timber bridge.
- **The gatehouse** holds the wheel, a peg wheel and a toothed beam that rises through the floor as the gate opens. A horn stands on its gable.
- **The lake:** green-black and still, with dead trees in it, a pale ring where it once stood higher, a small boat to row.
- **Under it:** a street of eight houses, five with their slab roofs on, garden walls, a well, and a tower whose last course just breaks the surface. A road goes down into the water at the landing. A second road leads on into the deep part and never comes dry.

## What one does

Nobody says anything about it. One finds a wheel, and tries it.

| | |
|---|---|
| The gate up, alone / two together | 60 s / 30 s; it stays where one lets go |
| The horn, then the stream strong enough to lift somebody | at 0.5 s / at 22.7 s |
| The first roofs dry | after 3.9 minutes |
| The street dry | after 13.8 minutes |
| Full again, the gate shut | after 81 minutes, four of the game's days |

- **The water let out is the water that is gone.** The lake is a store in cubic metres (99,000 from full to the street). A spring brings 24 a second; the overflow and the two mouths take what their height gives. Once the lake is under the overflow's sill, that runs dry.
- **Below,** the stream rises 1.7 m. Whoever stands in it is carried to the beach at a brisk walk's pace, head above water. The horn blows and birds go up first. The dam cannot burst: there is no such state in the code.
- **What lay dry and floats:** an old stone barge by the stream. It goes down to the beach and lies there afterwards.

Against the decisions: no chance anywhere (D2); hands on a wheel and no new button (D7; the page has keys only because it has no hands); no killing and a danger with a sign one can learn (D24); no text (D50). The water steps on a fixed tick, so a host can tell the level and the gate alone and every copy goes on alike.

## Beside photographs

![](07-beside-photographs.jpg)

The dam of Tibi in Spain (finished 1594, also bowed), from Wikimedia Commons. From the top left: *Pantano tibi* by Fernan79, CC BY-SA 2.5; *Pantano de Tibi (8405616489)* by Jesús Alenda, CC BY 2.0; *Presa del pantano de Tibi*, public domain; *Pantano tibi 2* by Pgml13, CC BY-SA 4.0. Scaled only; this sheet is under CC BY-SA 4.0.

What they taught in the last round: a narrower, stonier path, more scrub, plants on the wall. What is still better in them: the wall is drier and stained in level bands, and the rock is broken all through. Photographs of Almansa, Elche, Relleu and Vyrnwy were wanted too. Wikimedia let few questions through in the time, and geograph.org.uk asks Claude's programs to stay out, so it was not read.

## Six strangers

They saw seven pictures and no word. This was before the last two rounds. They were language models asked to play people, not people.

- **All six:** an old stone dam in a gorge with a drowned village behind it. Five would climb the stair, see to the wheel or gate and look at what lies under the water; the painter would paint it. Two foretold that the wheel lets the lake down and the village comes up.
- **The size:** the three who judged the wall in metres said about 25, by the figure on the stair. It is 25.
- **What they called false, and what was done:** the wheel drove nothing (now the peg wheel and beam); boulders like domes (now angular blocks); the overflow's sides like loose cubes (now coursed with a coping); the stream a pale flat strip (darker, mirrors the walls); the empty lake too clean (mud, weed, wet ground); slits in the roof (closed); a causeway like plastic (kerbstones).
- **Nobody new has looked since.**

## Walked

16 tests in `core/Tests.Damisle/`, a minute. A body walks every way both ways, climbs the stair, reaches the wheel, enters all eight houses when the lake is down. From the beach it tries every step it can take, with the lake full, half way and down: **185,000 to 190,000 places, none of them holds it.** 120 places are listed in the code where a ledge of rock would have held somebody and is left out.

## What it costs

Counted, not timed.

| | |
|---|---|
| Built: wall 25,600, overflow 6,700, gatehouse 1,400, drowned street 9,300, dead trees 13,500, ledges 32,300 | 88,800 triangles |
| Plants and loose stones | 6,816, in the castle island's five distances |
| On the page, with ground and plants, shades and mirror not counted | 167,000 to 296,000 triangles, 90 to 178 draws |
| The lake seen from beside it | draws the place a second time at half the size, for the mirror |
| Made from numbers | about a second |

**The line of 120 frames is not tested.** The page has shaders of its own, so sums for each dot would say nothing about the game. The mirror and the two seen-through waters will be the dearest.

## What is not right, worst first

1. Not in Unity: no drawing, no switch, no colliders, no far shape, no sound in the game.
2. The cliffs near the eye are still smooth between their ledges, as if melted, and some ledges look stuck on.
3. From the sea the wall is small between its hills, a twentieth of the picture. The white overflow is what one sees first.
4. The ground close to the feet is plain, on the beach most of all.
5. In the evening the wall lies in its hills' shade and the lamp nobody hung is missed.
6. The people only stand. The friend at the wheel does not turn it.
7. The spring is a wonder: no island this small gathers 24 cubic metres a second. Nothing shows where it rises but rings on the water.
8. The sound was listened to by nobody. The falls are the game's own river recipes; the horn and the ratchet are made on the page.
9. A place in the farthest world lies 127 km off, which may be too far.

## What comes next

- The game's side, as the castle island has it (`CastleIsle/Shown/`): raise the ground, lay the pieces, `DamWater` on the host's `GameClock`, level and gate in the save, two hands on the wheel, a switch, the far shape.
- Give the ledges five distances like the plants; they are the largest part of what is built.
- The rock by the great outcrops' way (684), then six new strangers.

## Checks

The 16 tests above, the map's test over 20 worlds and the page's 3 pass. All 89 assemblies compile for Unity. All 18 shaders of the page draw by Windows' own compiler. All 17 plain files run in a browser. **The lint does not end "no errors": five lines too long in the sky's shaders (`Afterglow`, `BrokenOvercast`, `OvercastEvening`) came with the branch this one starts from.** None is in what this branch adds. Two of the tools' tests (paths named in documents) fail for the same reason, on files the starting branch names and does not have.

## To do it again

    node tools/castle-page/make.mjs --sheet     (once: the leaves)
    node tools/dam-page/make.mjs                (--look: the page alone)
    node tools/dam-page/look.mjs <folder> foot,crest '{"key":"lookout","level":24.3}' --sharp 2
    dotnet test core/Tests.Damisle -c Release

The falls' sounds: `ashorelaid.dll river-sounds tools/dam-page/build/sounds`, then `loop1`, `loop3` and `loop4` to mp3; without them the page makes its own.
