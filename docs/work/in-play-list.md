# Everything new, in one round: what to look at (branch stack/1223-in-play)

One builder with Unity, about two hours. Nothing here has been seen in Unity by the people who made it, unless it says so.
The parts that are on and off are said in one line of the log at the start: `NEW PARTS on: ...; off: ...`.

## Before the round

```sh
node tools/make/compile.mjs build      # the scene is laid again: the village's letters, the cliff's and the words' materials
node tools/make/build.mjs
Boat.exe -all-new -aboard -start-hour 9
```

- Leave a part out: `-all-new -not beach`, several: `-not beach talk`. A look too: `-not cloud-gold`. One part alone: its own switch, as before.
- With nothing switched on the game is develop's. If anything differs then, that is a fault of the joining: say so first.
- Two players: both must start with the same switches. The planted trees, the rock and the islands are solid.
- Find a fault's part by leaving parts out one at a time (the last column names them).

## The round, in the order a crew would sail it

| Place and hour | Do | Look for | Part |
|---|---|---|---|
| The log, first minute | read it | `NEW PARTS on`; `EVENING DOOR handed in`, its seconds, BEFORE `ISLANDS made`; one `ISLAND RAISED` for home and not two; no error | the joining |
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
| An ordinary island: the jungle, `ground:30237,-5659` | land, follow the footpath to its view | plants of its own, cairns and cut steps, the wood heard in the wind; at its cliffs no tree in the air and none inside a stone | `-island-plants` with `-broken-cliffs` |
| Alongside the ship at her pier, noon | Debug page, "A ship by the dock"; go aboard, down, aft; then full sail | the goose on the sail; no sea through a door; the anchor at the windlass; the stone leaves the bow | `-ship-made` |
| The ship, 18:12 and 22:00 | from astern, then in each room | four windows and three lanterns; rooms neither black nor glaring. Her 6 lights, the village's 6 and the raft's 1 burn at once here: does any go out | `-ship-made`, the lamps |
| A great city's quay, any hour | Debug page, sail in; lie still within 150 m | the city's gift hangs aboard, once; save, load, still there | `-ship-made`, the save |
| Two or three great cities, 21:00, from 8, 4 and 1 km | Debug page, sail in, or by the chart | each city's own night, and no two alike; the lamps doubled in calm water stand under their lamps; the change at about 2 km | `-town-nights` |
| Home's beach and the ship's pier, 9:00 | Debug page, "The village on the beach, the ship at her pier"; walk down the pier to the beach, raise an empty hand to a family; then two players to two families | they get up, take what is theirs, walk down the pier and up the gangway, sit; the old one on an arm; a boy runs back; the rest wait. Nobody through a rail or in the pier; the village empty behind | `-everybody-aboard` with `-people`, `-home-village-made`, `-ship-made` |
| The ship at sea, noon, dusk, 23:00, then a gale | Debug page, "Everybody aboard the ship"; sail; walk every deck; go below | they lean a beat after her; a pot of fire always in somebody's hands; a bowl at noon; one sings at 19:00, others hum the second evening; children asleep on a sail; below in a gale and up again after; they step aside for you | `-everybody-aboard` |
| The Evening Door's bay, any hour | Debug page, "Everybody aboard, off the new home"; lie still, raise a hand to somebody on deck | the fire first, down her side, along to the beach, the old one on a back; she sits down in the sand | `-everybody-aboard`, `-evening-door-rock` |
| The Evening Door, 15:36 | from `xyz:39000,6,0` sail to the bay; middle at 42000, 300 | the arch open from the horizon; no other island near; under the arch the ship floats | `-evening-door-rock` |
| The Evening Door, 17:46 | walk the way up from the camp to `ground:42331,276` | the sun in the arch, ground meeting rock, no fall through | `-evening-door-rock`, `-slow-sun` |
| The Evening Door's bay, from about 14:00, then on to the next morning | Debug page, "Everybody aboard, off the new home"; raise a hand to each family; when the last is ashore stand on the sand, then walk up with them | nobody goes out or comes in as they set off: whoever you look at walks on from where they stood; the pot of fire is carried up and the fire lit by it; four wade back for her sails and her yards are bare, five sails up by about 22:00; all asleep, all up in the morning. Watch the 20 s after the last is ashore: a pause longer than that in making the new home's people would show as nobody there | `-everybody-aboard`, `-new-home`, `-evening-door-rock`, `-people`, `-home-village-made`, `-ship-made` |
| The same, saved and loaded while they walk up; and a friend who joins then | | the same people in the same places, handed over once ("NEW HOME households" once in the log) | the same |
| The rope to the shore, by day and by the ship's own swinging | the same, in the water beside it | it runs from her bow over the water to the stake, moves with her, their hands are on it; gone a few minutes after | the same |
| At sea, 19:00, with a singer living at home | bring one of the old song's singers home first, then "Everybody aboard the ship" | the singer sits with them and sings the piece they brought; the lore keeper hums | `-everybody-aboard`, `-song-in-pieces` |
| Any village's far people by day | stand 15 m from people who talk, `-people` | their heads turn to the one who speaks, wherever in the world the village is | `-people` |
| The new home, any hour | Debug page: "The new home, day 0" to "day 40"; land from the raft | nobody through a sail or a wall; a post more every few seconds on day 1 and 3; the fire burns at the camp, then between the homes; smoke over the island from outside the arch | `-evening-door-rock`, `-new-home`, `-people` |
| The new home, 19:50 | day 14, stand by the fire between the homes | one line sung by all, and once more | `-new-home`, `-people`, `-song-in-pieces`, `-slow-sun` |
| The new home, two players | the host on day 3, both at the half-raised home | the same posts in the same places; saved and loaded, it goes on | the same |

Pictures without walking: `node tools/views/views.mjs <list> <folder> --game -all-new`, the lists in `tools/views/near/`:
`ship-made-views.txt`, `e1660-broken-cliffs-views.txt`, `e1660-door-rock-views.txt`, `1571-near-isle-views.txt`, and `tools/sea-bench/beach-views.txt` for the beach's places.

The lashed ships were made light with painted hulls, seen whole only so: `-all-new -town hulk-landing -town-start`: closed planked sides, no slits between boards, the
figureheads' hall; about twice the draws, 270 at the worst place.

A town by itself: `-all-new -town stilt-quarter -town-start`. Up a ladder out of the water, a door from both sides, a stool, a hammock, a cup taken and
put back (`-town-hands`). The town's file has to be made first: `dotnet run --project core/Islands -c Release -- town-keep all Towns stilt-quarter hulk-landing` (into `unity/Towns`, or `Towns` beside the build's data
folder; the log says the path it looked for). A town is asked for by name; without `-town` this part shows nothing.

## What it costs

Read the cost lines with the debug panel open, at each place, with `-all-new` and without.

| Line | Where | Hold it under |
|---|---|---|
| `BrokenCliffsStep.EveryFrame`, `.Stones`, `.Collide` | along home's foot; into the Door's bay | 2 ms |
| `ShipMadeShown.Step`, `ShipAtCities.Lay` | aboard; at 60 m; a keepsake given | 2 ms |
| `FarShapes.Make`, `Islands.Update` | the sail from home to the jungle | 2 ms, but for one island raised |
| `VillagePeople.Update` | the village's middle at noon, and with a talk open | as `-people` alone |
| `AboardShown.Update` (as `VillagePeople.Update`), `AboardInPlay.Update` | on deck among them; below; from the pier | `VillagePeople.Update`'s own, and 0.3 ms |
| `NearVillageShown.Update`, `NearIsleInWorld.Update` | coming in to the near isle, then walking it | 2 ms |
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

The rock, the ship, her slip, the near isle's village, the islands raised and the far islands share ONE budget of 2 ms a frame (`FrameShare`), and nobody waits more than a few
frames. One piece of work can still be longer than that by itself. If islands come in too slowly, `FrameShare.BudgetMs` is the number.

## Two players

`node tools/make/net.mjs <folder> 400 local ship`, then by hand, both with `-all-new`:

1. Four metres apart in the village: the same person turns to the one who raised a hand; the other hears a hum and reads nothing.
2. The joiner sees the same ship: her name, her keepsakes, her sail; and the same trees and stones underfoot at the jungle's cliffs.
3. Two boats an hour apart, each with the chart: two lines, a picture at each end.
4. The voice: the one talked to hears the surf go softer, the other does not.
5. Save with two, load with two. The save is version 37 (36 keeps what the villagers have said, 37 the ship's story): an older Boat refuses it.

## In the branch, but nothing to look at yet

- The ordinary islands' farmsteads, hamlets and villages (`-island-homes`): laid and tested, drawn by nothing in the game.
- The beach fire, the voice along a deck, the passage hurried from ashore (`-beach-fire`, `-deck-voice`, `-hurry-ashore`): rules only.
- The clothes of the nine cities' people (78 outfits): in the files, worn by nobody yet. The near isle's twelve have lines written, and no talk yet.
- The four switches above are not in `-all-new`, so its line in the log does not claim them.
