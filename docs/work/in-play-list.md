# Everything new, in one round: what to look at (branch stack/1223-story-gate)

One builder with Unity, about two hours. Nothing here has been seen in Unity by the people who made it, unless it says so.
The parts that are on and off are said in one line of the log at the start: `NEW PARTS on: ...; off: ...`.

## Before the round

```sh
node tools/make/compile.mjs build      # the scene is laid again: the village's letters, the cliff's, the words' and the animals' (`Ashore.mat`) materials; the new part is "Animals ashore"
node tools/make/build.mjs
Boat.exe -all-new -aboard -start-hour 9
```

- Leave a part out: `-all-new -not beach`, several: `-not beach talk`. A look too: `-not cloud-gold`. One part alone: its own switch, as before.
- A player's build draws every mix of the looks (`-not` one of them, a look by itself, the slow sun alone); the log's line `LOOKS drawn by SKY_MIXED` or
  `SEA_ALL` says when that costs more than it need. To time one look by itself, build with `--single-looks`.
- With nothing switched on everything is DRAWN as develop draws it, but the story's rules are always on ("The story's rules", below): other weather, other
  sizes of islands, empty sea round the Evening Door. Anything else that differs then is a fault of the joining: say so first.
- Two players: both must start with the same switches. The planted trees, the rock and the islands are solid.
- Find a fault's part by leaving parts out one at a time (the last column names them).

## First, what the last joins changed

Nobody has seen these in Unity; the rest of the round comes after them.

1. A player's build, not the Editor: the console's line `looks: none, all or mixed`, how long the sky's shaders took (the slowest one should be about a minute, not twelve), then the game's log with no switch, with `-all-new`, with `-all-new -not cloud-fluff` and with `-slow-sun` alone. No pink, no missing sky.
2. With no switch: the frame's time at noon and at sunset beside develop's. It should be no dearer.
3. A low sun, `-all-looks`: the rays between the clouds, as the sun goes down through 20 to 6 degrees and as one turns. They are a pass of their own now.
4. The lee behind home's hill, then a squall and the great storm in it (`-wind-shadow`).
5. A keel paid for on the Debug page at the city the log names, with `-trade` on; the friend sees it; save, load.
6. The white grid's hamlet (world 8) and the cliff's farmstead (world 4): new places since the islands grew.
7. A save made by develop's Boat, loaded in this one, then saved: the log has no refusal, the raft and the chart are where they were. The save is version 39 now, so the old Boat refuses the new one and says so. Not a save from develop at 7b213f84b or later: that is a 39 too, with other numbers for the same fields.
8. A new game with no switch: one home island, one `ISLAND RAISED` for it; the first step, the dock and the village's flat stones (the Mac's small batch, below).
9. A great storm coming in from 30 to 12 km, then the sea from the Evening Door's height in a fresh wind (`-all-looks`; "Sail to the Evening Door" on the Debug page): no hitch as it goes over, no jump between 9 and 20 m up.
10. Under home's reef (`-all-looks`): light beneath the plates, and no shimmer in the skin as one swims; then the frame's time with no switch again.

## The round, in the order a crew would sail it

| Place and hour | Do | Look for | Part |
|---|---|---|---|
| The log, first minute | read it | `NEW PARTS on`; `EVENING DOOR handed in`, its seconds, BEFORE `ISLANDS made`; one `ISLAND RAISED` for home and not two; no error | the joining |
| The island you wake on: a new game WITHOUT `-aboard` | lie still, look, get up; walk the beach, the top, the hollow behind the fallen palm; build the raft from the logs and the mast; walk at the terns | you wake on your back with a crab in sight and the first step gets you up; the frame's two gaps, each log and the mast can be taken up, carried and laid; you walk into the hull and over the stumps without catching; the rag swings; the wreck still there from half way home | `-cay-made`, `-beach` |
| The near isle's stall, any hour | stand by its corner post toward the beach | the old coconut on three cords, and over it the same knot, three loops and one saffron tail, as on the waking island's palm, its cup and its bed. Nobody says anything about it | `-cay-made` with `-near-isle` |
| Off home, 9:00 | look round, then toward the sun and away from it | clouds with their real light away from a low sun, no cream patches with brown holes; blue water near you, not brown; torn streaks of spray, no pale discs | `-all-looks` |
| Home's dock, 9:00, the first job: the raft lies bare | close a hand on the coconut slip of the board by the way up; lay six nuts on the mat from under the palms, two a trip; take the coins and the rolled mat; let the roll go over the raft; then fish, and buy the sail at Viri's stall | a ribbon on the slip; the nuts stay where they fall and notches fill; coins in the dish; the mat and box aboard in one frame (time it); with too few coins the hand closes on nothing; a gull takes a fish left alone. The Debug page lends fifty bronze. Every step: `docs/design/studies/1560-first-coin/README.md` | `-trade`, `-home-village-made`, `-raft-made` |
| The raft with all her things: `-all-new -not trade` | walk her, look at the sail and the rack | her dressing is there at once and the start was not held up by it | `-raft-made` |
| The waking island's six coconuts | take one, carry it aboard, lay it on home's mat | the same nut as home's; none left drawn where it was taken | `-cay-made` with `-trade` |
| Home's beach beside the dock, 12:00 | jump in to the knees, walk up it, look down | the bottom coming up turquoise, nets of light, the wash's lace, the weed line, your footprints near and past 12 m; frames a second looking down | `-beach` |
| The beach where it meets the cliff, 12:00 and 17:00 | home's south face, `ground:-978,-381` | gold sand against chalk: do the two colours belong together; does the wet sand stop at the stones; no sand hanging where the rock took the ground | `-beach` with `-broken-cliffs` |
| Home's south face from the sea, 12:00 | come in from 1 km to its foot, then walk the foot | stones, leaning trees (too many?), no gap of sky, no pop as the rock gets finer; you are not caught, lifted or dropped | `-broken-cliffs` |
| Under the palms at home's beach, 17:30, walking toward the sun; the flame tree in the village; then a jungle and the ash garden | look toward the sun, then away from it; at noon look at the ground under a big tree | fronds green-gold toward the sun, trunks and stones left alone; not one stone, coral, mushroom or crystal of the strange islands glows; away from the sun nothing changes; spots of sun under a tree sway with it and do not shimmer; no line in the meadow where the blades end | `-leaf-light` (in `-all-looks`) |
| The roost, 17:30 to 20:00 | wait by it | birds come in and sit on ledges, one to a place, none in the air or in the hill | the terns with `-broken-cliffs` |
| Home's hill, noon: from the red tree up the hill path to the top, sit on the flat stone, then down the small path behind to the stream | walk it slowly, look back at every bend | the tall breadfruit with its pegs and pole at the first bend; the village, the sea and the way out seen from the bends and the top; no tree or fern jumps; none in the air at the broken south face; the taro in its rows; then from 2 km off, the hill keeps its greens | `-home-planted`, with `-broken-cliffs`, `-home-village-made` |
| The village, 12:00 | walk every way from the dock to each door | houses whole, no broken rock across a way, people at their work | `-home-village-made`, `-people` |
| The village, 17:30 to 21:00 | raise an empty hand to somebody within 5 m, lower it; then to somebody walking | they turn, hum and say a line of their own (Sugon says no; Moralik is wrong about the weather; nothing twice in an evening), the voice clear over the surf at 2.5 m and the surf a little softer while they talk to you, the words stand by the head and are not mirrored or black; they walk on; at dusk they go home at their own pace; lamps | `-talk`, `-people`, `-slow-sun` |
| Famer the net-mender, by day, on his stool | look | an old man, at the stool's height, his hands on the net | `-people` |
| The same evening, looking west | stand still ten minutes | a slow sunset with no jump and no stripe; the far clouds paler than the near | `-slow-sun`, `-all-looks` |
| The near isle, 7.4 km from home at 335 degrees, noon | sail in by the marks: the fish kept under the wooden tern; the gap at -3009, 6753, heading 335 | the isle's shape from 12 km; any jump at 2 km; the fish readable at 800 m; a calm lagoon; Maru walks down to meet you; tie to a landing post, walk into every home | `-near-isle` |
| Its fire, 19:00 to 21:00 | stand by it | all twelve round it, lamps, one flame and not two; they come home by the slow sun's hours as home's people do. They do not talk: a raised hand gets nothing here | `-near-isle`, `-slow-sun` |
| An ordinary island: the jungle, now bigger: its beach `ground:29328,-6257`, its cliffs' foot `ground:30490,-6232` | land, follow the footpath to its view | plants of its own, cairns and cut steps, the wood heard in the wind; at its cliffs no tree in the air and none inside a stone | `-island-plants` with `-broken-cliffs` |
| An island somebody lives on, 3 km off, noon: Tas, then Ras (`tools/views/near/island-homes-views.txt` stands there) | sail in to the landing, land, wait by the grown one who comes down | one thin smoke and two whale's ribs on the brow at Tas; children running to the landing inside 300 m; the hand goes up; once a visit one true thing is said, hummed, and written by the head for whoever stands within 9 m; no gap under a wall, no tree or tall grass in a yard | `-island-homes`, `-made-islands`; the words `-talk` |
| The same village, from dusk to 21:00 | from 3 km, 400 m, 200 m, then its middle | one light first, the doors' lamps at 300 m without a pop; people on the benches and round the fire by the slow sun's hours, children in first | `-island-homes`, `-slow-sun` |
| One village of each new people: the giant's (world 1, island 534314996), the cone's (world 2, 536936352), the caps' (world 3, 534315014), the grid's hamlet (world 8, 537722800), the cliff's farmstead (world 4, 535625856) | walk into every house and up every stair; stand on the landing at night | every door lets you in and nothing unseen stops you in a room; the caps' winding stair can be climbed; the giants' porches hold you; one lamp at the landing. The stilt people are not in play yet: their floors stand up to five metres high and have no deck a body can stand on | `-island-homes` |
| Nimer in world 3, or any lived-on island with cliffs | walk from the houses to the cliff's foot | the island keeps its broken rock, and none of it is in a yard or across a way | `-island-homes` with `-broken-cliffs`, `-island-plants` |
| The ground underfoot: home's square, the near isle's green, Ras and Sus (world 4), 12:00 and 17:00 | look down at the well, the fire, a door, the landing | each told by the ground alone: soot and a black stick, mud and planks at the well, chips and rollers at the landing; no grass standing in a lane; the loose things do not pop at 18 m. No puddles: nothing tells the ground of rain yet | `-trodden-ground` |
| The green downs, 10:00; a lived-on island; a jungle's landing, 18:00; then 19:00 to 22:00 | walk at each animal, then creep; lift a crab from behind; lead the roped goat; take an egg, put it back; leave a fish for the gulls | the log says `ASHORE` and who lives there; lit and shaded as the trees are, no feet sliding, no jump as a body changes at 22 m or as the slow sun begins; goats go round the houses; none in a rock or over the broken cliff's old line; bats leave at dusk; fireflies bright enough and not too bright | `-animals-ashore` (wants `-island-plants`, `-made-islands`), with `-broken-cliffs`, `-slow-sun` |
| Three strange islands: the ash garden (world 5, island 536543184), whalefall (world 4, 536674384), the mushroom wood (world 2, 537591744), noon and a low sun | land, follow the path to its view, walk the beach | the hitch as the ash garden is raised (83,000 things) and frames a second from the landing to the top; the whales' ribs are not solid; caps change without a pop; the glass does not flicker; the beach's solid shells and the painted weed line of `-beach` belong together. No animals live on these twelve kinds yet | `-island-plants`, `-beach` |
| Home's hill from the sea, a wind of 8 m/s or more, any hour but a still afternoon | sail past down the wind of it, half a mile to a mile off, with the sail up; then `-not wind-shadow` | a pale flat lane behind the hill with dark patches down its edges, seen BEFORE the sail goes slack; smoke, pennant, palms, grass and the wind's sound change together at the edge; frame time on and off | `-wind-shadow` |
| The raft, Debug page, `-trade` and `-raft-made` on | "The raft has the cargo rack", then the shelter | each comes onto her at once with no long frame, and not before; save, load, still there | `-raft-made`, `-trade` |
| Alongside the ship at her pier, noon | Debug page, "A ship by the dock"; go aboard, down, aft; then full sail | the goose on the sail; no sea through a door; the anchor at the windlass; the stone leaves the bow | `-ship-made` |
| The ship, 18:12 and 22:00 | from astern, then in each room | four windows and three lanterns; rooms neither black nor glaring. Her 6 lights, the village's 6 and the raft's 1 burn at once here: does any go out | `-ship-made`, the lamps |
| A great city's quay, any hour | Debug page, sail in; lie still within 150 m | the city's gift hangs aboard, once; save, load, still there | `-ship-made`, the save |
| The slip of the nearest great city whose yard builds ships (the log's line `BOOK the ship's yard stands in the ... city`) | Debug page, sail in; "Pay for her keel at ...'s yard", then on | each piece on the slip some seconds after it is paid; no row for it at any other city; save, load, still there | `-ship-made`; one book with the coins (`-trade`) |
| Two or three great cities, 21:00, from 8, 4 and 1 km | Debug page, sail in, or by the chart | each city's own night, and no two alike; the lamps doubled in calm water stand under their lamps; the change at about 2 km | `-town-nights` |
| The Evening Door, 15:36 | from `xyz:39000,6,0` sail to the bay; middle at 42000, 300 | the arch open from the horizon; no other island near; under the arch the ship floats | `-evening-door-rock` |
| The top of the Evening Door, a fresh wind, noon and 17:30 | climb from the shore to the top, looking out all the way | the sea comes in as broken, crossed crests between 9 and 20 m up with no jump; no stripes from the top; gusts lie dark | `-sea-blue`, `-all-looks` |
| A great storm coming in, any hour of the day | watch it from 30 to 12 km, from the ship and from a hill | cloud all the way, its ice a sheet over it; no moment at which it changes, and no hitch (it goes over between 22 and 15 km) | `-cloud-fluff`, `-all-looks` |
| Home's reef, 90 m out, noon | swim under a plate and look up; put your face to a boulder; then look from the raft | dim warm green under the plates, knobs and folds in the skin, no shimmer in them as one moves; from the raft as before | `-under-clear`, `-all-looks` |
| The Evening Door, 17:46 | walk the way up from the camp to `ground:42331,276` | the sun in the arch, ground meeting rock, no fall through | `-evening-door-rock`, `-slow-sun` |

Pictures without walking: `node tools/views/views.mjs <list> <folder> --game -all-new`, the lists in `tools/views/near/`:
`ship-made-views.txt`, `e1660-broken-cliffs-views.txt`, `e1660-door-rock-views.txt`, `1571-near-isle-views.txt`, and `tools/sea-bench/beach-views.txt` for the beach's places.

The lashed ships were made light with painted hulls, seen whole only so: `-all-new -town hulk-landing -town-start`: closed planked sides, no slits between boards, the
figureheads' hall; about twice the draws, 270 at the worst place.

A town by itself: `-all-new -town stilt-quarter -town-start`. Up a ladder out of the water, a door from both sides, a stool, a hammock, a cup taken and
put back (`-town-hands`). The town's file has to be made first: `dotnet run --project core/Islands -c Release -- town-keep all Towns stilt-quarter hulk-landing` (into `unity/Towns`, or `Towns` beside the build's data
folder; the log says the path it looked for). A town is asked for by name; without `-town` this part shows nothing.

## The story's rules (always on, no switch unless one is named)

| Place and hour | Do | Look for | To have it as it was |
|---|---|---|---|
| A new world, the first half hour | wake on the wreck cay, sail to the village | blue sky with heaped clouds, one storm far off, a dark band down the wind, the village's smoke; then the seed's own weather by 45 minutes | `-fair-minutes 0 -fog-days 1` |
| The open sea, 12:30 to 17:30, after the first 45 minutes | look for one tall heap with a grey veil; sail under it | rain only where that cloud stands, a dark base over it, dry sea beside it; with `-all-new` and without | `-showers 0` |
| A cold front, by day and by night | wait for it on the raft | the wind gets up in two steps five to eight minutes before | |
| A vast island: `node core/Islands` `sizes chart 1 <picture>` shows where | come in from 12 km, land, walk | no pop as it is made whole at 5 km, frames a second, memory; with `-made-islands` | |
| The home stall and the first city's yard | look at the board and the yard's quote | the rules say 8 gold for the ship, 60 bronze for the rack, 90 and six flax for the shelter. With `-trade` the stall sells the rack and the shelter and the raft begins bare; without it `-raft-made` shows her whole. The ship's pieces are in the same book: nobody sells them at the yard yet but the Debug page. Save and load, still there | |
| The great storm (S06), brought on by hand | stay through it | a wall, three pushes, a still eye, the second wind from the other side | |

## The Mac's small batch (always on, no switch unless one is named)

| Place and hour | Do | Look for | To have it as it was |
|---|---|---|---|
| The log, first minute | read the line `CLOUDS light` or `CLOUDS full` | full clouds on this card, light ones on a weak card at the middle detail; moving Detail in the menu changes it and says so | `-detail`, or `-clouds-light` for the light ones on any card |
| The village's fire, and the beach by the dock | sit on the flat stones | level, dry, out of every way, one where a sitter sees the sea | |
| Home and its peak, 21:00 to 23:00, from the sea | look for pale ovals over the island | none: they were the peak's cloud cap | |
| Straight above an island, by the free camera | go up through the height where it hands over to its far shape | no pop, no two shapes at once | |
| Any stream of the sea, the sail down | let go a loose thing and float beside the raft | the three go together | |

`-song` lets the old song and the storm's sounds be made, but nothing in play asks for them yet; their 24 sound files are not in the branch.

## What it costs

Read the cost lines with the debug panel open, at each place, with `-all-new` and without.

| Line | Where | Hold it under |
|---|---|---|
| `BrokenCliffsStep.EveryFrame`, `.Stones`, `.Collide` | along home's foot; into the Door's bay | 2 ms |
| `ShipMadeShown.Step`, `ShipAtCities.Lay` | aboard; at 60 m; a keepsake given | 2 ms |
| `FarShapes.Make`, `Islands.Update` | the sail from home to the jungle | 2 ms, but for one island raised |
| `Sea.WindShadow` | the sail past home's hill; one look for hills each two seconds | 1 ms; and the graphics card's frame time there with `-not wind-shadow` beside it, never measured |
| `VillagePeople.Update` | the village's middle at noon, and with a talk open | as `-people` alone |
| `NearVillageShown.Update`, `NearIsleInWorld.Update` | coming in to the near isle, then walking it | 2 ms |
| `TradeInPlay.Update`, `CoconutsLying.Update` | by the board with nuts on the mat, and while the gull flies | 0.5 ms |
| `SmallPlaceShown.Update`, `HomesInWorld.Update` | coming in to Ras, then its middle at dusk | 2 ms, but for one piece of up to 10,000 points |
| frames a second looking down | the middle of Sus in world 4, the most laid underfoot of the places tried: 18,008 triangles in sight (home 11,432, the near isle 9,360) | as without `-trodden-ground`, less a tenth |
| `IslandPlantsStep.Stand`, `.Trunks` | coming in to the green downs, 69,000 things | one long frame at most |
| `AshoreAnimals.Put`, `.Ask`, `.Update` | the thorn scrub, all its animals in sight | 1 ms |
| the start, from the click to the first frame | with and without `-all-new`, and `-all-new -not broken-cliffs` | say all three |

The start is where it costs most. Worked out without Unity on a busy four-core cloud machine, on the worker threads, develop's beside it:

| What | Seconds, all new | Seconds, develop | Megabytes held, all new and develop |
|---|---|---|---|
| Home made | 34 (62 of one core) | 7 (11) | 266, 216 |
| The jungle island made | 5.7 (10) | 0.9 (1) | 113, 69 |
| The Evening Door read, at the start | 0.3 | none | 33 |
| The Evening Door made, when near | 0.8 | none | 60 |
| The ship laid out and her sails painted | 1.3 | none | 26 |
| The raft dressed | 0.7 | none | 1 |

Home's 27 seconds more are the broken rock alone: 15 in working out the ground with its hole, 8 in the first chunks. The made village adds nothing. If the
game waits for home at the start, that is the first number to bring down, or to keep in a file as the Door's rock is.

The rock, the ship, her slip, the near isle's village, the islands' homes, the islands raised and the far islands share ONE budget of 2 ms a frame (`FrameShare`), and nobody waits more than a few
frames. One piece of work can still be longer than that by itself. If islands come in too slowly, `FrameShare.BudgetMs` is the number.

## Two players

`node tools/make/net.mjs <folder> 400 local ship`, then by hand, both with `-all-new`:

1. Four metres apart in the village: the same person turns to the one who raised a hand; the other hears a hum and reads nothing.
2. The joiner sees the same ship: her name, her keepsakes, her sail; and the same trees and stones underfoot at the jungle's cliffs.
3. Two boats an hour apart, each with the chart: two lines, a picture at each end.
4. The voice: the one talked to hears the surf go softer, the other does not.
5. Save with two, load with two. The save is version 39 (36 keeps what the villagers have said, 37 is kept for the hands a player has learnt, 38 the ship's story, 39 the asks, the coins, what is earned and the ship's pieces paid for): an older Boat refuses it. Pay for a piece on the host's Debug page first: the other sees it on the slip within some seconds.
6. One takes a slip, the other lays the nuts, either is paid; both close a hand on the stall at once, ten times: ten sales. A purse is one player's.
7. In an online session (voices need it), both with `-deck-voice` typed too: one at the ship's wheel, one in her bow. A call is heard on a
   still and a fair day and lost in a great storm; from the cabin it is as it was.

## Coins (`-trade`, in `-all-new`; with it the raft begins bare and earns its steps)

The board, the stall and the first coin: the list step by step is in `docs/design/studies/1560-first-coin/README.md`.

## In the branch, but nothing to look at yet

- The beach fire, the passage hurried from ashore (`-beach-fire`, `-hurry-ashore`): rules only.
- The clothes of the nine cities' people (78 outfits): in the files, worn by nobody yet. The near isle's twelve have lines written, and no talk yet.
- The two switches above and `-deck-voice` are not in `-all-new`, so its line in the log does not claim them.
- `-song` is in `-all-new` and heard nowhere yet (above).
