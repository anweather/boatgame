# Everything new, in one round: what to look at (branch stack/1223-story-on-play)

One builder with Unity, about two hours. Nothing here has been seen in Unity by the people who made it, unless it says so.
The parts that are on and off are said in one line of the log at the start: `NEW PARTS on: ...; off: ...`.

## Before the round

```sh
node tools/make/compile.mjs build      # the scene is laid again: the village's letters, the cliff's and the words' materials
node tools/make/build.mjs
Boat.exe -all-new -aboard -start-hour 9
```

- Leave a part out: `-all-new -not beach`, several: `-not beach talk`. A look too: `-not cloud-gold`. One part alone: its own switch, as before.
- With nothing switched on everything is DRAWN as develop draws it, but the story's rules are always on ("The story's rules", below): other weather, other
  sizes of islands, empty sea round the Evening Door. Anything else that differs then is a fault of the joining: say so first.
- Two players: both must start with the same switches. The planted trees, the rock and the islands are solid.
- Find a fault's part by leaving parts out one at a time (the last column names them).

## The round, in the order a crew would sail it

| Place and hour | Do | Look for | Part |
|---|---|---|---|
| The log, first minute | read it | `NEW PARTS on`; `EVENING DOOR handed in`, its seconds, BEFORE `ISLANDS made`; one `ISLAND RAISED` for home and not two; no error | the joining |
| The island you wake on: a new game WITHOUT `-aboard` | lie still, look, get up; walk the beach, the top, the hollow behind the fallen palm; build the raft from the logs and the mast; walk at the terns | you wake on your back with a crab in sight and the first step gets you up; the frame's two gaps, each log and the mast can be taken up, carried and laid; you walk into the hull and over the stumps without catching; the rag swings; the wreck still there from half way home | `-cay-made`, `-beach` |
| The near isle's stall, any hour | stand by its corner post toward the beach | the old coconut on three cords, and over it the same knot, three loops and one saffron tail, as on the waking island's palm, its cup and its bed. Nobody says anything about it | `-cay-made` with `-near-isle` |
| Off home, 9:00 | look round, then toward the sun and away from it | clouds with their real light away from a low sun, no cream patches with brown holes; blue water near you, not brown; torn streaks of spray, no pale discs | `-all-looks` |
| The raft, 9:00 | walk her, look at the sail and the rack | her dressing is there at once and the start was not held up by it | `-raft-made` |
| Home's beach beside the dock, 12:00 | jump in to the knees, walk up it, look down | the bottom coming up turquoise, nets of light, the wash's lace, the weed line, your footprints near and past 12 m; frames a second looking down | `-beach` |
| The beach where it meets the cliff, 12:00 and 17:00 | home's south face, `ground:-978,-381` | gold sand against chalk: do the two colours belong together; does the wet sand stop at the stones; no sand hanging where the rock took the ground | `-beach` with `-broken-cliffs` |
| Home's south face from the sea, 12:00 | come in from 1 km to its foot, then walk the foot | stones, leaning trees (too many?), no gap of sky, no pop as the rock gets finer; you are not caught, lifted or dropped | `-broken-cliffs` |
| The roost, 17:30 to 20:00 | wait by it | birds come in and sit on ledges, one to a place, none in the air or in the hill | the terns with `-broken-cliffs` |
| The village, 12:00 | walk every way from the dock to each door | houses whole, no broken rock across a way, people at their work | `-home-village-made`, `-people` |
| The village, 17:30 to 21:00 | raise an empty hand to somebody within 5 m, lower it; then to somebody walking | they turn, hum and say a line of their own (Sugon says no; Moralik is wrong about the weather; nothing twice in an evening), the voice clear over the surf at 2.5 m and the surf a little softer while they talk to you, the words stand by the head and are not mirrored or black; they walk on; at dusk they go home at their own pace; lamps | `-talk`, `-people`, `-slow-sun` |
| Famer the net-mender, by day, on his stool | look | an old man, at the stool's height, his hands on the net | `-people` |
| The same evening, looking west | stand still ten minutes | a slow sunset with no jump and no stripe; the far clouds paler than the near | `-slow-sun`, `-all-looks` |
| The near isle, 7.4 km from home at 335 degrees, noon | sail in by the marks: the fish kept under the wooden tern; the gap at -3009, 6753, heading 335 | the isle's shape from 12 km; any jump at 2 km; the fish readable at 800 m; a calm lagoon; Maru walks down to meet you; tie to a landing post, walk into every home | `-near-isle` |
| Its fire, 19:00 to 21:00 | stand by it | all twelve round it, lamps, one flame and not two; they come home by the slow sun's hours as home's people do. They do not talk: a raised hand gets nothing here | `-near-isle`, `-slow-sun` |
| An island somebody lives on, 3 km off, noon: Tas, then Ras (`tools/views/near/island-homes-views.txt` stands there) | sail in to the landing, land, wait by the grown one who comes down | one thin smoke and two whale's ribs on the brow at Tas; children running to the landing inside 300 m; the hand goes up; once a visit one true thing is said, hummed, and written by the head for whoever stands within 9 m; no gap under a wall, no tree or tall grass in a yard | `-island-homes`, `-made-islands`; the words `-talk` |
| The same village, from dusk to 21:00 | from 3 km, 400 m, 200 m, then its middle | one light first, the doors' lamps at 300 m without a pop; people on the benches and round the fire by the slow sun's hours, children in first | `-island-homes`, `-slow-sun` |
| Nimer in world 3, or any lived-on island with cliffs | walk from the houses to the cliff's foot | the island keeps its broken rock, and none of it is in a yard or across a way | `-island-homes` with `-broken-cliffs`, `-island-plants` |
| An ordinary island: the jungle, now bigger: its beach `ground:29328,-6257`, its cliffs' foot `ground:30490,-6232` | land, follow the footpath to its view | plants of its own, cairns and cut steps, the wood heard in the wind; at its cliffs no tree in the air and none inside a stone | `-island-plants` with `-broken-cliffs` |
| Home, 12:00, then the fire at 18:00 | raise a hand to a grown one and keep it up; then stand within 8 m of the fire, saying nothing | the second or third line tells of a shore: they turn, the arm lies along the way, their eyes go to the horizon. At the fire, once an evening, one tells another and is answered; you read both | `-somebody-knows` with `-talk` |
| The way they said | sail it, in hands from the sun | the sign they named, from the distance in `ShoreSigns`: a thin smoke, a low white cloud, dust to one side, a plume, birds overtaking you at dusk; none of it popping, none through the land | `-somebody-knows` |
| Half way there (the log: `SHORES told: ... Half way ...`) | look for a few birds over nothing; go to them | seals that look up and slide off one by one; a mast with its hull under it, a thing on the hatch at 7 m; a cask that opens to a hand; a canoe that a hand takes in tow; gulls, and a fish for a quick hand | `-somebody-knows` |
| Home's ask board, by the way up from the dock, 18:00 to 22:00: Debug page, "The village gives, now" (by itself only after 45 days without a keel, or 12 without the next piece) | look low on the board, under the slips; close an empty hand on it; then sit by the fire; before taking it, land on another shore and raise a hand | a saffron cloth tied up, bronze in its gaps, on a peg; it goes, and the log says `GIFT taken`; whoever sits nearest says six words, once; elsewhere, before it is taken, each people says in its own way that a cloth hangs at home | `-trade`, `-somebody-knows`, `-home-village-made`, the words `-talk` |
| Half way there, the cask | open it with a hand | a short thin roll: a length of cloth, a third of a sail, that is carried and laid aboard as a sail is | `-somebody-knows` |
| Home's dock with the canoe in tow | come within 90 m, then raise a hand | she lies there after; somebody says whose she is | `-somebody-knows` |
| An island nobody lives on, with a footpath | walk to its view, sit on the log | it faces the next shore; no log floats or sinks | `-somebody-knows` with `-island-plants` |
| Alongside the ship at her pier, noon | Debug page, "A ship by the dock"; go aboard, down, aft; then full sail | the goose on the sail; no sea through a door; the anchor at the windlass; the stone leaves the bow | `-ship-made` |
| The ship, 18:12 and 22:00 | from astern, then in each room | four windows and three lanterns; rooms neither black nor glaring. Her 6 lights, the village's 6 and the raft's 1 burn at once here: does any go out | `-ship-made`, the lamps |
| A great city's quay, any hour | Debug page, sail in; lie still within 150 m | the city's gift hangs aboard, once; save, load, still there | `-ship-made`, the save |
| Two or three great cities, 21:00, from 8, 4 and 1 km | Debug page, sail in, or by the chart | each city's own night, and no two alike; the lamps doubled in calm water stand under their lamps; the change at about 2 km | `-town-nights` |
| Home's hill from the sea, a wind of 8 m/s or more, any hour but a still afternoon | sail past down the wind of it, half a mile to a mile off, with the sail up; then `-not wind-shadow` | a pale flat lane behind the hill with dark patches down its edges, seen BEFORE the sail goes slack; smoke, pennant, palms, grass and the wind's sound change together at the edge; frame time on and off | `-wind-shadow` |
| The Evening Door, 15:36 | from `xyz:39000,6,0` sail to the bay; middle at 42000, 300 | the arch open from the horizon; no other island near; under the arch the ship floats | `-evening-door-rock` |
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
| The home stall and the first city's yard | look at the board and the yard's quote | the rules say 8 gold for the ship, 60 bronze for the rack, 90 and six flax for the shelter. One book counts what is paid, and the drawing asks it: `-raft-made` draws rack and shelter only once bought, `-ship-made` her pieces on the slip of the nearest city whose yard builds ships, no other. Until the stall and the yard are in play, buy and pay on the Debug page, which writes the same book; save and load, still there | |
| The great storm (S06), brought on by hand | stay through it | a wall, three pushes, a still eye, the second wind from the other side | |

`-song` lets the old song and the storm's sounds be made, but nothing in play asks for them yet; their 24 sound files are not in the branch.

## What it costs

Read the cost lines with the debug panel open, at each place, with `-all-new` and without.

| Line | Where | Hold it under |
|---|---|---|
| `BrokenCliffsStep.EveryFrame`, `.Stones`, `.Collide` | along home's foot; into the Door's bay | 2 ms |
| `ShipMadeShown.Step`, `ShipAtCities.Lay` | aboard; at 60 m; a keepsake given | 2 ms |
| `ShoreSignsShown.LateUpdate`, `HalfWayShown.LateUpdate`, `SomebodyKnows.Update` | half way to a shore told of, birds at dusk | 0.5 ms each |
| `FarShapes.Make`, `Islands.Update` | the sail from home to the jungle | 2 ms, but for one island raised |
| `VillagePeople.Update` | the village's middle at noon, and with a talk open | as `-people` alone |
| `NearVillageShown.Update`, `NearIsleInWorld.Update` | coming in to the near isle, then walking it | 2 ms |
| `SmallPlaceShown.Update`, `HomesInWorld.Update` | coming in to Ras, then its middle at dusk | 2 ms, but for one piece of up to 10,000 points |
| `IslandPlantsStep.Stand`, `.Trunks` | coming in to the green downs, 69,000 things | one long frame at most |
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
5. Save with two, load with two. The save is version 39 (36 keeps what the villagers have said and the ship's story, 38 what is paid for, 39 the shores told of): an older Boat refuses it. Pay for a piece and buy the rack on the host's Debug page first: the other sees both within some seconds, and both are there after the load.

## In the branch, but nothing to look at yet

- The beach fire, the voice along a deck, the passage hurried from ashore (`-beach-fire`, `-deck-voice`, `-hurry-ashore`): rules only.
- The clothes of the nine cities' people (78 outfits): in the files, worn by nobody yet. The near isle's twelve have lines written, and no talk yet.
- The switches above are not in `-all-new`, so its line in the log does not claim them.
- `-song` is in `-all-new` and heard nowhere yet (above).
