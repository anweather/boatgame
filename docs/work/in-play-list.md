# Everything new, in one round: what to look at (branch stack/1224-next, and what joined it after in stack/1224-after: "What came after", below)

For one builder with Unity. **Nobody has seen any of this in Unity.** First lay the scene, then the twelve things, in order: they are what a friend meets
in the first hour. What stands under them is for afterwards, and is not a gate.
The parts that are on and off are said in one line of the log at the start: `NEW PARTS on: ...; off: ...`.

## Before the round

```sh
node tools/make/compile.mjs build      # the scene is laid again: the village's letters, the cliff's, the words' and the animals' (`Ashore.mat`) materials; the new parts are "Animals ashore", "Whales", "Dinosaurs" (`Beast.mat`) and "Legends"
node tools/make/build.mjs
Boat.exe -aboard -start-hour 9         # everything new is on by itself (D66)
```

- Leave a part out: `-not beach`, several: `-not beach talk`. One part alone: `-nothing-new -beach`. `-all-new` below may still be typed and changes nothing in a build; the Editor needs it.
- **The looks of the sky and the sea need no switch** (D65). To see one against the old: `-not cloud-gold`; all of them: `-not all-looks`.
- A player's build draws every mix of the looks (`-not` one of them, a look by itself, the slow sun alone); the log's line `LOOKS drawn by SKY_MIXED` or
  `SEA_ALL` says when that costs more than it need. To time one look by itself, build with `--single-looks`.
- With `-nothing-new` everything is DRAWN as develop draws it but for those looks, and the story's rules are always on ("The story's rules", below): other weather, other
  sizes of islands, empty sea round the Evening Door. Anything else that differs then is a fault of the joining: say so first.
- Two players: both must start with the same switches. The planted trees, the rock and the islands are solid.
- A player's build draws every mix of the looks (`-not` one of them, a look by itself, the slow sun alone); the log's line `LOOKS drawn by SKY_MIXED` or
  `SEA_ALL` says when that costs more than it need. To time one look by itself, build with `--single-looks`.
- Find a fault's part by leaving parts out one at a time (the last column names them).

## The story, chapter by chapter: begin here

A program played it all by its rules (`docs/design/studies/the-whole-voyage.md`); nobody has seen it played. `Boat.exe` without `-aboard`, then the
Debug page, top to bottom: one row a chapter, some twenty minutes in all. Note for each: does it begin, does it look like what is said, does the next one follow.

| Chapter | The Debug page's row (or the start) | Its switch | Look at first |
|---|---|---|---|
| 1 The morning on the beach | a new game, no row | `-cay-made` | you wake on your back; the raft can be built and sails |
| 2 The village and its asks | "Go to the village" | `-home-village-made`, `-trade`, `-people`, `-talk` | the tokens on the board; after two jobs somebody says where ships are built (`They build ships at ...`) |
| 3 A shore somebody knows | "Go to the village" first (a shore is told as you come near), then "Sail to what lies half way: ..." | `-somebody-knows` | the thing ahead of the bow, 600 m off, on the sea and not in it or over it |
| 4 The ship on the slip | sail in to the city in the log's line `BOOK the ship's yard`, then "Pay for her keel at ...'s yard" five times | `-ship-made` | each piece on the slip; by hand once: lay coins at the bench, and once more with too few after the village gave |
| 5 The song in pieces | "The old song: line ... of 4 comes home", once a line | `-song-in-pieces` | the singer lives in the village at once; the fire that evening sings what is known and stops |
| 6 The Evening Door | "Sail to the Evening Door" | `-evening-door-rock` | the arch open ahead; nobody lives there |
| 7 The great storm | "The great storm: strikes in 5 minutes", then "The great storm: the morning after" | `-storm-over-home` | each household goes up from where it stands and in file, nobody leaps; the singers go too; no token hangs on a board from then on |
| 8 Everybody aboard | "The village on the beach, the ship at her pier", then "Everybody aboard the ship" | `-everybody-aboard` | after the storm by itself they WALK down from the hill to the beach; nobody in two places |
| 9 They land | "Everybody aboard, off the new home" | `-everybody-aboard` | the fire first, the old one on a back; her yards are bare after her sails go ashore |
| 10 The new home | "The new home, day 0" to "day 40" | `-new-home` | the palm-leaf roofs under her sails; Moralik and Kas carry a sail to the water's edge, a hand takes it, and only then has her yard one again (a halyard refuses before); the board hangs here and takes a job |

Known to be missing: the sail is not carried out to the ship by anybody you can see, a hand on it at the water's edge puts it on her yard. In world 2 the way up home's hill
has a step of 3.7 m: look whether they climb it or jump.

## To lay and to make first

`node tools/make/compile.mjs build` lays the scene again; it must be done once for this branch. Then look that these are there, for nothing is drawn without them:

| In the scene or the build | What stands on it |
|---|---|
| the parts "Whales", "Dinosaurs", "Legends", "Animals ashore" and "Shores' signs" | the whale, the dinosaurs, the giant bird, the animals, the signs of shores people tell of |
| `IslandsPart`: the gorge's three materials (water, falls, the bridge and what lies about) | the gorge and its rope bridge, else pink or nothing |
| `Beast.mat`, made by its part (the animals of the legends) | the dinosaurs and the hoofprints |
| `Resources/Falling water.mat`, committed, its shader `Boat/Falling Water` | the fall at the Evening Door |
| the village's letters, `Ashore.mat` | the words people say, the animals |

## The twelve, in the order a friend meets them

| | Where | Do | What is right |
|---|---|---|---|
| 1 | The start: a build with nothing typed, a new game, on the PC and the Mac | time it, from the click to the first step | everything on (`off: none`), one `ISLAND RAISED` for home, no error, nothing pink. The Mac took 93 to 102 s before; one part of the mend is in. Write the seconds down: over a minute is a fault to say so |
| 2 | The waking island | lie, look, get up; carry the logs and the mast; one frame picture in the raft's frame | you wake on your back with a crab in sight, the first step gets you up, with a log in the hand the four empty places are ringed, then the mast's foot; 60 frames a second or the number |
| 3 | Home's beach (on the waking island the sea never takes a raft): step off the raft, both buttons on her, walk backwards; then leave her half in the water and go | pull her up in tugs, hear the thud, let go | she stays where the hands came off; left half in, she knocks, goes, and her sail is seen from where you left her. One button still climbs aboard |
| 4 | On the raft by day: stand a lit torch by the mast and wait; then throw water with the jar (W) | sail alight at some 10 s | flames sit on the cloth as the boom swings, holes with ragged edges, the logs only blacken, the jar is not in the way |
| 5 | The crossing on the raft: sail it, lose the mast in the squall, row the last stretch | hold the tiller; let go; look about for something to row with | the rail under the tiller's mark shows how far it is over; with the mast gone the ring finds an oar by itself; oars bring you in. (The chart without an arrow is the ship's: a raft carries none. `-no-arrow-at-sea 2`, home behind you at dusk) |
| 6 | Home's dock and beach, noon, facing the hill | look at the peak, the cliffs, the grass, the palms' shade; turn quickly | a thin cloud on the peak, no brown lumps; no palm, rock or shadow missing or popping (half the draws are gone: this is where it would show); the frame's time against `-nothing-new` |
| 7 | The village, 12:00, then dusk by the fire | raise an empty hand; sit down; let a friend sit too | words read at once; people step aside and none stand in each other; time runs by when all sit, and stops for a landfall or a storm |
| 8 | Debug page, "An ordinary storm: its first wisps", then "the gong", with flax and a fish on the low sand | go in with Kas and sit under the lamps | wisps, a swell, the birds come in and sit, the wall over the sea, the striped sail in the tree, six to eight minutes of wind; at dawn no house lost, the fish gone, the flax farther along |
| 9 | Off home, the sun going down, then midnight, on a flat sea | watch it set, find the evening star, look up, look at the water | some 70 s for the sun; one steady light in the west before any star; a few brilliant stars and ever fainter ones, no glow like cotton; the frame's time looking up |
| 9b | A new game's first evening and night (`MoonStart`, `NightClouds`): on the raft at 21:00 under a clear sky, then under a closed one; ashore at home when the lamps are lit | look for the shore; stand half a minute with no fire near, then light a torch; look at the raft's pole | a moon near full lights the first crossing; under cloud the sky is grey and land stands dark against it, plainer after half a minute, and the torch takes that away; one of the flame tree's lamps hangs on the raft. The fifth and sixth nights have no moon: say whether one can still play |
| 9c | **Off until somebody has held one:** `-a-lamp-with-a-lid`, the dock at 21:00, then two players at 1 km | take a lamp off the pile, close the empty hand looking out, then looking down at the lamp; wink three times; raise a hand to Isako on the near isle of an evening | it sits in the hand and the lid clears it, no greeting is raised; the friend sees three winks and the hills hide it; Isako speaks of such lamps, once. The whole list: `docs/design/studies/lamp-with-a-lid/README.md` |
| 10 | The near isle, 11:00: past the tern, between the two white stones, to the bench | sit three seconds, open the chart, then go there | no raft seen before the last bends, then one whole in the reef's gap; a mast with a flag on the chart; one stands on her deck |
| 11 | The gorge, the pine island 24.5 km from home (537460770) | walk in from the sea, stand at the pool, go behind the falls, up, over the bridge | no step too steep; the bridge sags and creeps under you, two planks gone; time a frame at the pool first (206 soft puffs of spray); the stream is the weakest thing |
| 12 | Two players, both builds with nothing typed: 3, 4, 7 and 11 again, then save, load, and join late | one does, the other watches | the same raft on the sand, the same fire, the same time running, the same sway of the bridge |

The great storm over home, the ship on the slip, the Evening Door with its fall, the fresh scars on the cliffs, the whale and the rest: below, after these.

## What came after (stack/1224-after), a line each

- **The first squall tells of itself, the sail tucked up, a stick at the oars** (`-first-squall-warns`, `-sail-tucked`, `-oars-where-to`): on the raft, 240 m off home's dock at noon. A small gust snatches the red ribbon on the mast, the water goes black with white crests and runs on ahead, the light goes; before the blow the ribbon hangs. Is the smoke seen under the sail, and does the tuck's line hang from the yard to the foot? With a gamepad at the oars push the left stick at the dock. The friend must see the same small gust.

- **A new game waits for the cay alone** (#1708): three new games on the Mac with no files kept; the log's line `START one can move ... s after the click`. Then stand up on the cay and look at home (734 m) till it changes: bare land for some seconds, then all of it at once. If that is ugly, `StartHold.Step` is the one place. `node tools/make/island-files.mjs` after `build.mjs` puts the first start's files into the build.
- **Old scars, the cliffs' middle size** (#1661, behind `-broken-cliffs`): `tools/views/near/1661-scars-views.txt`; time a frame at home's foot before and after (its rock asks half as many sums again within 100 m), look for shimmer in the joints at 50 to 200 m, stand on a fallen block, and at the Door see that the fall still has its pool and its wall: `rock.bin` was made again from the scars and the fall together, and nobody has seen it.
- **The bird cliffs, one grey rock** (#1709): sail in from 2 km at noon and at a low sun; see the far shape come in at 130 m, and whether the cliff's square ends meet the island. A town kept in a file (`-town`) must be kept again: the old files name looks that are gone. Its paintings take some 3 s to draw once, where they took 1.5.
- **The gorge mended** (#203, `-worn-gorges`): the steep stream by the beach at 10:00 and 18:00 (torn foam over a dark bed, not snow, not concrete), the rock close up, the cave's walls, the grass thinning out beside bare rock on every island.
- **An icon, and smaller** (#1726): the taskbar's icon on the PC (Unity takes no 24 dots); the four fires close up, their motion sheets are half the size now.
- **Leaves with a drawn edge at home** (#1709, `-cut-leaves`; low detail keeps the old plants): **the first thing to time, on the Mac and the PC**: inside the old wood at noon, then 300 m off the dock looking at the hill, each against `-not cut-leaves`. A third of the triangles, up to twice the pixel work inside a wood. Then stand still in a wind: a bough moves, then a spray, then a leaf, and no edge crawls. Pictures: `docs/design/studies/leaves-at-home/`.
- **The other islands' leaves** (`-cut-leaves` too; #1709): **time a frame inside the pine wood** (world 1, 537067584) and the jungle against `-not cut-leaves`; up to twice the pixel work there. See the change from the plain plants to the cut ones when an island's sheet arrives (two sheets are held at most), the edges while walking, and a big island's low plants coming round you leafed. Pictures: `docs/design/studies/leaves-elsewhere/`.
- **What lies on the ground near the eye** (#1709, `-ground-underfoot`; not at low detail): look at your feet in the pine wood, the mangroves, on a path, in home's square and in a great city's street; the dearest place is by a buttress tree in the jungle: time it there against `-not ground-underfoot`. No card has timed it. Pictures: `docs/design/studies/ground-underfoot/`.
- **Ten mends of the first three hours** (#1709, no switch but `-sail-tucked`): the forest island's hill from its landing (no white W on it, scrub on the steep side), a bush to its foot, a driftwood log, the grass's edge at a path and on the sand, the surf's glow by night, rain far off by night, the clouds' high sheets at noon and before a storm. Pictures: `docs/design/studies/first-three-hours/`.
- **The Evening Door in lava flows** (#1660; `-evening-door-rock`): `tools/views/near/e1660-door-rock-views.txt`, from the boat, under the arch and on the way up; the threads of water moving; a frame at the landing and under the arch before and after; then low detail and back in the menu (the rock's middle size is left out there). `rock.bin` was made here from the joined code (flows, scars, the fall). Known: it looks a third of its 285 m. Pictures: `docs/research/experiments/1660-the-door-in-flows/`.
- **Stops told in the log** (`unity/docs/first-met.md`): every stop over 100 ms is a STOP line with what was new in that frame; read them after each round. `-warm-ahead` is on where the build has its machine's own recording: the Mac (#1771, `unity/docs/first-visits.md`), not the PC until it has recorded the forms (`node tools/measure/play/forms.mjs record`, a development build) and tried it.
- **The last things on the ground** (#1709, no switch of their own): the dry reef's coral rubble, far cliffs grey where steepest, a landing's tracks up from the shore, no grass through home's white stones, the surf's glow by night without a dark line. What lies near the eye is now drawn by a material of its own for the ground within some 46 m: walk and see no seam where the pieces change. Pictures: `docs/design/studies/ground-underfoot/last-things/`.
- **The seven great cities' streets furnished** (#1709): walk a market street and the quay of the stilts, the cone, the hulks, the cliffs, the salt, the caps and the giant: nothing magenta, each city's own lamps, stalls and seats. Known: the hulks' street pieces lie on the sea bed. Pictures and counts: `docs/design/studies/streets-furnished/`.
- **What every frame pays for** (`docs/research/what-every-frame-pays-for/README.md`): a bank of fog within 4.5 km took up to 19 ms of a frame by the core's clock and takes 1.1 now, to the bit; ten smaller. Time a frame at sea with a bank near, before and after; the raft on the sand asks how high she floats by the Mac's own way.
- **The far storm at noon** (#1518, no switch): from the raft with a storm 80, 43 and 12 km off by day: a white tower, no grey stain, its foot and rain dark near by; the flash seen by day. Pictures: `docs/research/looks/the-far-storm-at-noon/`.
- **Home's fall and palms** (`-home-fall`): walk up to the pool, swim, cross by the stones, follow the stream to the beach; look at it from 300 m and 3 km at sea. No torn water at the pool's lip but the one known corner. Pictures: `docs/design/studies/homes-fall-and-palms/`.
- **Home from afar** (#1709): come in from 3 km by day to the dock: trees and roofs from the first, no khaki hill, no jump where the far shape hands over. The golden view's khaki hill is the game of before. Its files are new names: run `node tools/make/island-files.mjs` for each build. Pictures: `docs/design/studies/home-from-afar/`.
- **Soft flames** (`-soft-flames`): the huts' hearths of an evening from 3 m and from the doorway: flames without paper edges, their light with them.
- **Dry sand that runs** (#1731, `-running-sand`): stand on home's beach beside the village in 10 to 15 m/s of wind, then look down at your own prints for two minutes. Snakes of pale sand some 5 m/s with the wind, none on wet sand or behind a rock; a gust is seen coming; the prints are gone in a minute or two; a low hiss. Time a frame there against `-not running-sand` (never timed on a card), and see that nothing stops as the wind first gets up (the land's shader changes form then; a build holds that form only with the trodden ground on).
- **The sea before and under a storm** (#1725, `-storm-on-the-sea`): sail at an ordinary storm by day. The wind's dark line runs some 600 m before the rain and is plain only from some 100 m: a line of wind, or a seam? Rain hides the line of the sea; under a great one a grey-green light lies toward the way out. The sky's forms double while a storm is about (`SKY_STORM`): time the first frame of a storm. The squall's crests now ride on the sea's word `SEA_MET`, so the sea has no more forms than before.
- **An island after rain** (#1748, `-after-the-rain`, on for everybody): after a storm over a high island, white threads in its cliffs, a brown rill over home's beach, a broad brown river elsewhere, brown water off each mouth that thins over an hour or two. Walk through the rill, sail through the stain's front; is it seen for what it is from the mast? Pictures: `docs/research/looks/brown-water/`.
- **The first day waits** (`-first-day-waits`, on for everybody since the friends' last batch): a new game; the sun hangs a little past noon until the raft is under way, an hour at most. So the first crossing is by daylight now, and the lamp below is for the nights after it: is it still worth taking on the first shore?
- **Where two makers' sums meet** (the friends' last batch and the round of 24 December): a storm 40 to 80 km off at noon, its rain and its foot; a storm near by; the clouds straight overhead at noon with light clouds; the surf at home's beach by day and by night; a wall in the sun by the dock; the wood's floor under the grass. Each was joined by hand and seen by nobody.
- **The first raft's lamp and the dark nights** (#1632, `-first-lamp`, `-dark-nights`, on for everybody since the user's yes, 2026-12-24): a new game; take the cold lamp at the old camp, carry it by night, hang it on the bare pole at the finished raft's stern, let go of it elsewhere, sail the first crossing by it; with two players the friend's lamp from afar and one who joins later. Then a moonless midnight from the deck, the beach, the village and the wood (the darkest of all). A hitch the first time it is lit? What does the torch's longer reach (18 m) cost? The nine lines of #1539 in `horizon-known.txt` can go once a horizon run has been made with it. Pictures: `docs/design/studies/the-first-rafts-lamp/`.
- **The big islands by the eye** (#1727): land on the vastest near home, world 1's jungle (537591792), and walk a kilometre inland: ferns, grass and path stones come round you within some 560 m and none pops close by; look back at the shore: you stand on the ground and not on its far shape. `FRAME SLOW` lines that name `IslandPlantsStep` or `PathStonesStep`.
- **The animals' second look and their voices** (#99, `-village-animals`): lay the scene again first (`VillagePeople.beastLook`). Two metres from the dog on the dock at 10:00: is he asleep, and not dead? One hand on him, then both, then a friend's. One cock at dawn at home and not two. Nobody has heard the bark, the hens, the goat, the pig's grunt or the cat's one mew: listen for each.
- **The story's own line**: the ship paid for a piece at a time and launched, the new home over forty days, the cloth on the board. `docs/design/studies/the-voyage-played/README.md` says which hour each comes at; the Debug page has a button for the song's lines.

## Then, what the joins before these changed


1. A player's build, not the Editor: the console's line `looks: none, all or mixed`, how long the sky's shaders took (the slowest one should be about a minute, not twelve), then the game's log with no switch, with `-nothing-new`, with `-not cloud-fluff`, with `-not all-looks` and with `-not all-looks -slow-sun`. No pink, no missing sky.
2. With `-nothing-new`: the frame's time at noon and at sunset beside develop's. It should be no dearer.
3. A low sun: the rays between the clouds, as the sun goes down through 20 to 6 degrees and as one turns. They are a pass of their own now.
4. The lee behind home's hill, then a squall and the great storm in it (`-wind-shadow`).
5. A keel paid for on the Debug page at the city the log names, with `-trade` on; the friend sees it; save, load.
6. The white grid's hamlet (world 8) and the cliff's farmstead (world 4): new places since the islands grew.
7. **Which game starts (D66), four starts of a build, each read in the log's first line of `NEW PARTS`:** nothing typed (all on, `off: none`); `-not people` (all but one); `-nothing-new` (`NEW PARTS none`);
   then **New game** from the menu in each: the same line again.
8. Two builds, one with nothing typed and one with `-nothing-new`: the joiner is told what differs; "Start again like your friend's" on it, both ways round, and they stand in one world.
9. A save of 0.0.13 loaded with nothing typed: it is what every friend will do.
10. **The lighter smoothing (#1647), on the Mac:** start a build with nothing typed. The log says `EDGES smoothed by the edge filter`, and Settings says "by itself: lighter" with a line why when the row is chosen. Set it to on, off and by itself in turn: does the picture change at once, and do ropes, masts and rigging crawl with the filter while the boat rolls? On the PC the same start says `with 4 samples a pixel`, and no `PICTURE` line comes in ten minutes.
11. **Low detail (#1647):** set it in a build, in the village at noon: nothing pink or black (the shaders without the soft shade are not in a build), corners lighter, grass ending nearer, shadows whole. Back to middle: all as before.
12. **The clouds drawn first (#1647):** dawn, noon, a storm and above the clouds with `-cloud-sea`: the same clouds as before, none a frame behind while the view turns.
13. **No stalls (#1647):** `-frame-watch 0.02`, sail an hour round home and out 10 km: which `FRAME SLOW` lines are left, and do any name `Calm.Plan`, `Fog.Plan`, `Sky.Cells` or `Sky.Region`? A whale's song and a dinosaur's call heard the first time: no hitch.
14. **No stalls at a shore (#1647):** `-frame-watch 0.02`, at full speed: to home's village, a hamlet of an ordinary island, a great city, the valley isle and along the ice wall. Which lines name `VillagePeople`, `Islands`, `CityScene.Lay`, `ValleyChemShown` or `IceWallDrawn`?
    Walk up to the village's people as they come near: nobody may be missing, plain past 45 m or half made for longer than a blink. The isle's fire (Debug page) as before. Quit: the log's last lines say `LONGEST FRAME`.
15. **The sea near first (#1647):** the same sea from a deck in a gale, looking south and west: time it beside the build before (the PC and the Mac, four samples).
    Then the same with the sea hidden: only that says how much of the samples' cost the sea is; by the count it cannot be all of the Mac's 35 ms.
16. **The second start (#1708):** the same build started twice, with nothing typed, on the PC and the Mac: from the click to the first step, both times. The rock and the woods are read from files the second time; without Unity home takes 13 s and then 7 on four cores. Take the files away: the third start is as the first, and the same stones stand.
17. **A storm as one sails up to it (#1518):** make a storm (Debug page) and sail from 26 km to under it: one body all the way, no jump where the far one becomes the near one (about 14 km), a veil of rain, a torn base with folds. Time a frame at 26, 14, 5 km and under it.
18. A save made by develop's Boat, loaded in this one, then saved: the log has no refusal, the raft and the chart are where they were. The save is version 45 now, so the old Boat refuses the new one and says so.
19. A new game with no switch: one home island, one `ISLAND RAISED` for it; the first step, the dock and the village's flat stones (the Mac's small batch, below).
20. A great storm coming in from 30 to 12 km, then the sea from the Evening Door's height in a fresh wind (`-all-looks`; "Sail to the Evening Door" on the Debug page): no hitch as it goes over, no jump between 9 and 20 m up.
21. Under home's reef (`-all-looks`): light beneath the plates, and no shimmer in the skin as one swims; then the frame's time with no switch again.

## The round, in the order a crew would sail it

| Place and hour | Do | Look for | Part |
|---|---|---|---|
| The log, first minute | read it | `NEW PARTS on`; `EVENING DOOR handed in`, its seconds, BEFORE `ISLANDS made`; one `ISLAND RAISED` for home and not two; no error | the joining |
| The island you wake on: a new game WITHOUT `-aboard` | lie still, look, get up; walk the beach, the top, the hollow behind the fallen palm; build the raft from the logs and the mast; walk at the terns | you wake on your back with a crab in sight and the first step gets you up; the frame's two gaps, each log and the mast can be taken up, carried and laid; you walk into the hull and over the stumps without catching; the rag swings; the wreck still there from half way home | `-cay-made`, `-beach` |
| The near isle's stall, any hour | stand by its corner post toward the beach | the old coconut on three cords, and over it the same knot, three loops and one saffron tail, as on the waking island's palm, its cup and its bed. Nobody says anything about it | `-cay-made` with `-near-isle` |
| Home's board, a new game, the first two hours | do one job of home's own and close on the coins; look at the board again; raise a hand to a grown one near; then take a job from somebody's own hand and lay the thing in it | at that pay a slip for something over the water is hung at once and somebody says a shore they know of; the next day's jobs lie on another shore than the last; the hand pays | `-trade` |
| The near isle's board, 10:00 | from home's board take the slip with the wrapped bundle; sail it over, dry; lay it on the mat before the other board | the bundle is in the hand that closed; at the other board coins lie in the dish, the slips hang straight on their pegs before the slats, and whoever it is for says so when you raise a hand | `-near-isle` with `-trade` |
| The same, a friend there and the host at home | the friend lays two coconuts on the stall's mat and closes on the coins; lets one go beside the mat | coins answer within a second; nothing falls through the ground or hangs in the air | the same |
| The ship, out of sight of all land you have charted (a hazy or dark hour; `-no-arrow-at-sea 2` makes it soon) | hold the chart, sail on, come back in sight | the arrow gone, the ship small and pale where you last knew, a sun on an arc for the hour; sailing on changes nothing; then the whole way inked in at once, a loop round the island that told you, and the brush heard | `-no-arrow-at-sea` |
| Off home, 9:00 | look round, then toward the sun and away from it | clouds with their real light away from a low sun, no cream patches with brown holes; blue water near you, not brown; torn streaks of spray, no pale discs | on by themselves |
| Home's dock, 9:00, the first job: the raft lies bare | close a hand on the coconut slip of the board by the way up; lay six nuts on the mat from under the palms, two a trip; take the coins and the rolled mat; let the roll go over the raft; then fish, and buy the sail at Viri's stall | a ribbon on the slip; the nuts stay where they fall and notches fill; coins in the dish; the mat and box aboard in one frame (time it); with too few coins the hand closes on nothing; a gull takes a fish left alone. The Debug page lends fifty bronze. Every step: `docs/design/studies/1560-first-coin/README.md` | `-trade`, `-home-village-made`, `-raft-made` |
| The raft with all her things: `-all-new -not trade` | walk her, look at the sail and the rack | her dressing is there at once and the start was not held up by it | `-raft-made` |
| The waking island's six coconuts | take one, carry it aboard, lay it on home's mat | the same nut as home's; none left drawn where it was taken | `-cay-made` with `-trade` |
| Home's beach beside the dock, 12:00 | jump in to the knees, walk up it, look down | the bottom coming up turquoise, nets of light, the wash's lace, the weed line, your footprints near and past 12 m; frames a second looking down | `-beach` |
| The beach where it meets the cliff, 12:00 and 17:00 | home's south face, `ground:-978,-381` | gold sand against chalk: do the two colours belong together; does the wet sand stop at the stones; no sand hanging where the rock took the ground | `-beach` with `-broken-cliffs` |
| Home's south face from the sea, 12:00 | come in from 1 km to its foot, then walk the foot | stones, leaning trees (too many?), no gap of sky, no pop as the rock gets finer; you are not caught, lifted or dropped | `-broken-cliffs` |
| Under the palms at home's beach, 17:30, walking toward the sun; the flame tree in the village; then a jungle and the ash garden | look toward the sun, then away from it; at noon look at the ground under a big tree | fronds green-gold toward the sun, trunks and stones left alone; not one stone, coral, mushroom or crystal of the strange islands glows; away from the sun nothing changes; spots of sun under a tree sway with it and do not shimmer; no line in the meadow where the blades end | on by itself |
| The roost, 17:30 to 20:00 | wait by it | birds come in and sit on ledges, one to a place, none in the air or in the hill | the terns with `-broken-cliffs` |
| Home's hill, noon: from the red tree up the hill path to the top, sit on the flat stone, then down the small path behind to the stream | walk it slowly, look back at every bend | the tall breadfruit with its pegs and pole at the first bend; the village, the sea and the way out seen from the bends and the top; no tree or fern jumps; none in the air at the broken south face; the taro in its rows; then from 2 km off, the hill keeps its greens | `-home-planted`, with `-broken-cliffs`, `-home-village-made` |
| The village, 12:00 | walk every way from the dock to each door | houses whole, no broken rock across a way, people at their work | `-home-village-made`, `-people` |
| Home's dock or fire, a new crew that has talked to nobody | come within six metres of somebody grown with free hands, and look; do nothing, then do it again in a new game with a second player | they raise an open hand to the nearest of you and say in their own words that logs and resin for a canoe are under the cloud that stays; they wait six seconds; raise yours and the talk goes on. Once in a save. The other player sees the hand and hears a hum | `-people`, `-talk` |
| The village, 17:30 to 21:00 | raise an empty hand to somebody within 5 m, lower it; then to somebody walking | they turn, hum and say a line of their own (Sugon says no; Moralik is wrong about the weather; nothing twice in an evening), the voice clear over the surf at 2.5 m and the surf a little softer while they talk to you, the words stand by the head and are not mirrored or black; they walk on; at dusk they go home at their own pace; lamps | `-talk`, `-people`, `-slow-sun` |
| The village in a shower: world 1, a new game with no `-start-hour`, the first drops at 19:47 (some ten minutes in), or the eighth day at 09:30 | stand by the fire, then walk to the dock | faces go up, the lid goes on the fire, the mats, washing, fish and flax come in, everybody but one child under a roof within a minute; after it drips, puddles on the ways, the mats down again; nobody through you and nobody through each other; the houses go dark with wet and do not glow | `-village-weather` with `-home-planted`, `-trodden-ground` |
| The village in fog, a morning hour, `-fog-in 60` | walk to the dock's end | lamps lit by day, somebody with one in the hand, the bell now and then; fire, loom, mallet, crickets and talk behind a wall quieter than the sea | `-village-weather` |
| The village before a storm, `-storm-in 720` | from the square, from a boat 1 km out, then take a rope of a boat being hauled with an empty hand | the gong, the banded sail over the flame tree, boats up the beach, shutters, every door barred by the first gust, the stall's goods in (with `-trade` the board and its asks stay). Some 690 draws from eleven minutes before until it is mended, 182 on a dry day: time both | `-village-weather`, `-trade` |
| The great storm over home: Debug page, "The great storm: strikes in 5 minutes", then "The great storm: the morning after" (`-storm-over-home 5` begins with it) | go up the hill with them and sit in the lee, or stay; when it is light walk down from the hill to the fire and to each door | twenty-four sit on the grass, each with their basket; the flash shows the village, then posts; in the morning floors and sticks, things lying on the ground and none in the air, she lights the fire first; no shutters, lids or second canoes left standing in what is ruined | `-storm-over-home` with `-village-weather` |
| Home, a crew with some coins: hold a hand on the hip; then raise a hand to whoever holds a token out | look into your palm, let a friend take a handful, lay it over a price; take the token, do the job, hold the thing out | the coins can be counted by day and by the moon; the purse is heard when one runs; the asker says what they lack in their own words and pays from their own hand; the chest under the shelter holds what is put in (the nine steps in `docs/design/studies/1563-coins-and-a-hand/README.md`) | `-trade`, `-talk` |
| Anybody who speaks, at noon with the sun behind them, at night, and with three speaking at once; then the settings "Size of words" and "Words under the picture" | walk up to them until you stop | the words read at once, on no face and none hidden, each people in its own letters; you stop at an arm's length and slide round | `-talk` |
| Famer the net-mender, by day, on his stool | look | an old man, at the stool's height, his hands on the net | `-people` |
| The same evening, looking west | stand still ten minutes | a slow sunset with no jump and no stripe; the far clouds paler than the near | `-slow-sun` |
| The village's fire, the first evening, 18:36 to 19:57, dry, eight people there | stand within 90 m and wait; the next evening walk off in the middle | they stop chatting, turn to the fire and sing one line, about the sail; then nobody sings for the length of the next, heads go down, and old Neth looks up at you. Half a minute in all, once an evening; walk off and it breaks off. The log says `SONG` | `-song-in-pieces` |
| The quay of a city with a line, 17:30 to 19:00: `-all-new -town <one of the five in the log's line SONG the five cities> -town-start -start-hour 17.3` | follow the singing, stay for the line, carry the bundle aboard, sail home; at home `-song-in-pieces 34`, then `1234` | the singer sits on the quay's ground by the berth; they walk after their bundle; a next city is named by the sun and the days; at home they sing it alone the first night; their hens, bees or bell stand in no wall, tree or water | `-song-in-pieces` with `-town-hands`, `-home-planted` |
| Half way from home to the near isle, by day, on the raft | sail straight; look round every half minute; when a tuft stands up off the sea, hold your course | a spout far off, then nearer; a back beside you, an eye that turns to look; she goes under and the raft lifts a hand's breadth; the tail; smooth water after. No hole or line in the sea round her; two players see the same whale | `-whales` |
| The near isle, 7.4 km from home at 335 degrees, noon | sail in by the marks: the fish kept under the wooden tern; the gap at -3009, 6753, heading 335 | the isle's shape from 12 km; any jump at 2 km; the fish readable at 800 m; a calm lagoon; Maru walks down to meet you; tie to a landing post, walk into every home | `-near-isle` |
| Its fire, 19:00 to 21:00 | stand by it | all twelve round it, lamps, one flame and not two; they come home by the slow sun's hours as home's people do. Raise a hand to each: they answer as home's do, in a murmur that leans the other way | `-near-isle`, `-slow-sun` |
| The near isle, 10:00, by raft, the first time; then again two evenings on, once with the mast gone | wait at the landing, raise a hand to each of the twelve, also to a gleaner as their raft leaves; in rain look at the pans and the flax racks; with a friend, one at home and one here, both talking | somebody raises their own hand first, once; the second time Maru speaks first; a word of the mast; nobody floats behind a raft that has left; the white pans under plaited covers, the racks bare; the host at home, and the friend here is answered all the same (`NEAR ISLE a friend is by it` in the host's log) | `-near-isle` with `-talk`, `-village-weather` |
| An ordinary island: the jungle, now bigger: its beach `ground:29328,-6257`, its cliffs' foot `ground:30490,-6232` | land, follow the footpath to its view | plants of its own, cairns and cut steps, the wood heard in the wind; at its cliffs no tree in the air and none inside a stone | `-island-plants` with `-broken-cliffs` |
| The near isle, 11:00: up the hill path to the tern, then on between the two white stones | walk to the bench, sit three seconds, open the chart; then go to what you saw | no raft to be seen before the last bends; from the bench a raft on the far reef, whole, in a gap in the palms; a mast with a flag on the chart; one stands on her deck | `-trails-to-views` with `-near-isle` |
| Maru's raft on the near isle's far reef, noon | step up on her deck, look at the board, the bowl, the frayed line; close a hand on the rolled sail in the hut; carry it to Maru, then let it go at your raft's mast | the sail lies on the deck and not in or over it, and is gone from the hut once taken, for a friend too; Maru says two sentences, once, and you keep it; it fits the mast as a woven sail does | `-trails-to-views` with `-near-isle` |
| Any ordinary island with a landing, by day: world 1, island 536543248 | look by the landing for a flat stone with a rag on a stick; take what lies there; take the bone fid from the canoe over the hill and carry it to Isako | nothing floats over its stone or thwart; it stays taken after a save and a load; a warning stick, a bark, a name board or tied sticks put a mark on the chart within seconds | `-trails-to-views` |
| A seat after dark: world 1, island 537591840, 22:00 | sit; look west | four lamps on the sea's edge, each a small warm point and not a blob; sailing toward one, no jump or double at 4.4 to 3.9 km | `-trails-to-views`, `-island-homes` |
| An island somebody lives on, 3 km off, noon: Tas, then Ras (`tools/views/near/island-homes-views.txt` stands there) | sail in to the landing, land, wait by the grown one who comes down | one thin smoke and two whale's ribs on the brow at Tas; children running to the landing inside 300 m; the hand goes up; once a visit one true thing is said, hummed, and written by the head for whoever stands within 9 m; no gap under a wall, no tree or tall grass in a yard | `-island-homes`, `-made-islands`; the words `-talk` |
| The same village, from dusk to 21:00 | from 3 km, 400 m, 200 m, then its middle | one light first, the doors' lamps at 300 m without a pop; people on the benches and round the fire by the slow sun's hours, children in first | `-island-homes`, `-slow-sun` |
| One village of each new people: the giant's (world 1, island 534314996), the cone's (world 2, 536936352), the caps' (world 3, 534315014), the grid's hamlet (world 3, 537460704), the cliff's farmstead (world 1, 537854096) | walk into every house and up every stair; stand on the landing at night | every door lets you in and nothing unseen stops you in a room; the caps' winding stair can be climbed; the giants' porches hold you; one lamp at the landing (the cliff's farmstead has none: its shore is too steep). The stilt people are not in play yet: their floors stand up to five metres high and have no deck a body can stand on | `-island-homes` |
| Nimer in world 3, or any lived-on island with cliffs | walk from the houses to the cliff's foot | the island keeps its broken rock, and none of it is in a yard or across a way | `-island-homes` with `-broken-cliffs`, `-island-plants` |
| Home's ask board, by the way up from the dock, 18:00 to 22:00: Debug page, "The village gives, now" (by itself only after 45 days without a keel, or 12 without the next piece) | look low on the board, under the slips; close an empty hand on it; then sit by the fire; before taking it, land on another shore and raise a hand | a saffron cloth tied up, bronze in its gaps, on a peg; it goes, and the log says `GIFT taken`; whoever sits nearest says six words, once; elsewhere, before it is taken, each people says in its own way that a cloth hangs at home | `-trade`, `-somebody-knows`, `-home-village-made`, the words `-talk` |
| Half way there, the cask | open it with a hand | a short thin roll: a length of cloth, a third of a sail, that is carried and laid aboard as a sail is | `-somebody-knows` |
| The ground underfoot: home's square, the near isle's green, Ras and Sus (world 4), 12:00 and 17:00 | look down at the well, the fire, a door, the landing | each told by the ground alone: soot and a black stick, mud and planks at the well, chips and rollers at the landing; no grass standing in a lane; the loose things do not pop at 18 m. No puddles: nothing tells the ground of rain yet | `-trodden-ground` |
| The home village's animals: the dock 10:00, Net Lane 9:10, the weaver's flowers 10:00, the fire 18:30, then a farm | step over the dog; sail off and come back and see where he is; come on four visits; lift a hen; take the goat's rope and let go; lay a fish by the dog, the cat, the pig; put one hand on the dog, then two, then a friend's; look at Net Lane at 19:30 and at the old folk's bench at 12:45 | he lies across the dock and is at its end while you are still a speck; he gets up on the fourth visit and not before; hens under a house by day: rain follows; nothing slides, leaps or stands in a wall |
| The hen pole behind the boatwrights' house at home, first evening, from 19:00, two players, a torch or the camp's lamp | stand by the fire till it creaks; go at the hen by the fire from the front, then from behind; find the other two: one holds the lamp still, one goes round; bring the lamp close to the hen in a friend's arms; let go of her by the pole; save and load with one still out; let a third friend join | the pole drops at one end, three hens pass you with a noise; a hen's head follows the lamp; the friend sees her where you do; Loth or Sukir ties the pole up and stands looking out; in the arms she flaps when the lamp is near; the reach of the light on the grass is about where she begins to stare (6.5 m) | `-first-evening` with `-first-lamp` |
| Home and the near village with `-three-hours -first-hour -trails-to-views`, once the near village has been called at, two players | each talk to a different one of home's people: two shores, each with a question; overhear two by the fire; sail to one, come home and stand by somebody: the question again, six seconds, the answer; bring a string of shells, a carved tern, a bone fid or a knotted cord home in a hand, then to the near isle: it lies on a board by that one's door; save and load | does it feel like being asked, are six seconds enough, does the friend see and hear the same, does the board stand clear | 581 |
| The crew's wall at home, by the way from the dock to the fire, day 1 from 9:00, two players | sail towards the near isle and take the hat out of the sea; take the stone by a far landing; put one down by the dock at home and wait beside it; put others on the wall, looking at a board, at the pegs, at a post with a torch; stand by it at 11:00, 13:00 and 14:00; sit by the fire at 18:00 with the friend, and the evening after; save and load; put up more than forty | old Neth fetches the first and hangs it up, once; each lies where you looked, turned as you stood; one is taken down and goes back askew, the hat goes on a child's head and sits there; the dog lies before it; the friend who did not carry it is asked; the friend sees the same things in the same places and in the same hands; the torch burns on in the rain; no pop as the things are drawn together after a second | `-our-shelf` with `-home-village-made`, `-people`, `-talk`, `-village-animals`, `-near-isle` | 600 |
| The green downs, 10:00; a lived-on island; a jungle's landing, 18:00; then 19:00 to 22:00 | walk at each animal, then creep; lift a crab from behind; lead the roped goat; take an egg, put it back; leave a fish for the gulls | the log says `ASHORE` and who lives there; lit and shaded as the trees are, no feet sliding, no jump as a body changes at 22 m or as the slow sun begins; goats go round the houses; none in a rock or over the broken cliff's old line; bats leave at dusk; fireflies bright enough and not too bright | `-animals-ashore` (wants `-island-plants`, `-made-islands`), with `-broken-cliffs`, `-slow-sun` |
| The small downs, world 1, island 537460692, with sea lions, on a day a head stands in the water off the landing: leave the raft on the sand, walk 30 m off, come back | wave from one side while a friend takes an oar; run with it; wait it out alone; lay down a fish; save and load while it sleeps | `SEA LION watches`, then `lies on the raft's oars` in the log; both oars are gone from the raft's pins and back when brought; one shoved is up in 2 s; the friend sees it where you do | `-sea-lion` with `-animals-ashore`, `-island-plants` |
| The island of dinosaurs, world 1, the jungle 71 km from home: land at sunrise, stay a day; 17:00 to 20:00 by the small path, first bare handed, then with a torch, then by the old camp at the landing | stand on a wide bare road at noon; follow it to a stand of stripped trees; wait at dusk | `DINOSAURS: herds of ..., lair, camp` in the log; the ground shakes and the puddles shiver before one passes; feet on the ground, none in a trunk, none over a cliff's broken edge; lit as the trees are, no jump at 45 m; clicks, 20 s of nothing, then one knocks you down for 2.5 s and your hands are empty; not by the camp, not with a torch | `-dinosaurs` with `-broken-cliffs`, `-island-plants` |
| The birds' island, world 1, island 538116080, 54 km out (another island than before: the islands' sizes changed): be up among the tussocks by the world's second 19070, over you at 19150 | wait; look at the birds, then at the ground, your hands and the deck | all the birds stop, come down and lie flat; a winged shadow as wide as the hill comes over the hump and across you, the same on the ground, the deck and your hands (if it is turned or mirrored on the deck, it is `RocCookie.Offset`); the first bird calls after. The white streak down the crag lies on the broken rock and does not hang before it; frames with 240 birds up | `-legends` with `-broken-cliffs` |
| The lantern moss island, world 1, island 538116176, an hour after dark, no moon | follow the lights from the stream | hoofprints that glow, one more coming with nobody there, the moss round each lit and pressed; the way they go can be told; brightness is `hoofLight` on the object Legends | `-legends`, `-slow-sun` |
| Three strange islands: the ash garden (world 5, island 536543184), whalefall (world 4, 536674384), the mushroom wood (world 2, 537591744), noon and a low sun | land, follow the path to its view, walk the beach | the hitch as the ash garden is raised (83,000 things) and frames a second from the landing to the top; the whales' ribs are not solid; caps change without a pop; the glass does not flicker; the beach's solid shells and the painted weed line of `-beach` belong together. No animals live on these twelve kinds yet | `-island-plants`, `-beach` |
| Home's hill from the sea, a wind of 8 m/s or more, any hour but a still afternoon | sail past down the wind of it, half a mile to a mile off, with the sail up; then `-not wind-shadow` | a pale flat lane behind the hill with dark patches down its edges, seen BEFORE the sail goes slack; smoke, pennant, palms, grass and the wind's sound change together at the edge; frame time on and off | `-wind-shadow` |
| The raft, Debug page, `-trade` and `-raft-made` on | "The raft has the cargo rack", then the shelter | each comes onto her at once with no long frame, and not before; save, load, still there | `-raft-made`, `-trade` |
| Home, 12:00, then the fire at 18:00 | raise a hand to a grown one and keep it up; then stand within 8 m of the fire, saying nothing | the second or third line tells of a shore: they turn, the arm lies along the way, their eyes go to the horizon. At the fire, once an evening, one tells another and is answered; you read both | `-somebody-knows` with `-talk` |
| The way they said | sail it, in hands from the sun | the sign they named, from the distance in `ShoreSigns`: a thin smoke, a low white cloud, dust to one side, a plume, birds overtaking you at dusk; none of it popping, none through the land | `-somebody-knows` |
| Half way there (the log: `SHORES told: ... Half way ...`) | look for a few birds over nothing; go to them | seals that look up and slide off one by one; a mast with its hull under it, a thing on the hatch at 7 m; a cask that opens to a hand; a canoe that a hand takes in tow; gulls, and a fish for a quick hand | `-somebody-knows` |
| Home's dock with the canoe in tow | come within 90 m, then raise a hand | she lies there after; somebody says whose she is | `-somebody-knows` |
| An island nobody lives on, with a footpath | walk to its view, sit on the log | it faces the next shore; no log floats or sinks | `-somebody-knows` with `-island-plants` |
| Home, once the ship floats, a clear night from 19:30, from the beach, a deck and the hill | look the way the log says (`HEARD AboveTheClouds at ...`), low on the sea's edge | one warm point that stays when the others turn, gone at midnight; on a still night a broken path of light on the water under it, gone in a wind; from the hill a little higher; never in front of land, never through cloud | `-hear-of-the-cities` with `-somebody-knows`, off |
| Home's dock, day (one day in four each; the log says `HEARD EyelessFish stands at`) | go near, raise a hand to somebody | five fish on a line, one white with no eyes; or a net with a tear drawn together by one gold thread and one knot. It stands on the sand, in no hut and not in the way | `-hear-of-the-cities` |
| Sail out from any shore towards a far city, the ship afloat (the log says `HEARD StrayKite goes by itself`, with how far and which way) | turn aside to it; look in the basket; come at dusk for the raft and the fish | a deep blue kite pulling its float, a raft with nobody on it and its lamp burning, or fish in a line with lights: each rides the waves, heads one way and is not jumping about; nothing left hanging in the air | `-hear-of-the-cities` |
| A half-way island, the shore on the city's side (`HEARD AboveTheClouds mark ... stands at`) | sit on the seat and look through the stone's hole | the rock lies on the shore, neither buried nor floating, and the hole frames open sea | `-hear-of-the-cities` |
| Alongside the ship at her pier, noon | Debug page, "A ship by the dock"; go aboard, down, aft; then full sail | the goose on the sail; no sea through a door; the anchor at the windlass; the stone leaves the bow | `-ship-made` |
| The ship, 18:12 and 22:00 | from astern, then in each room | four windows and three lanterns; rooms neither black nor glaring. Her 6 lights, the village's 6 and the raft's 1 burn at once here: does any go out | `-ship-made`, the lamps |
| A great city's quay, any hour | Debug page, sail in; lie still within 150 m | the city's gift hangs aboard, once; save, load, still there | `-ship-made`, the save |
| The slip of the nearest great city whose yard builds ships (the log's line `BOOK the ship's yard stands in the ... city`) | Debug page, sail in; "Pay for her keel at ...'s yard", then on | each piece on the slip some seconds after it is paid; no row for it at any other city; save, load, still there | `-ship-made`; one book with the coins (`-trade`) |
| Two or three great cities, 21:00, from 8, 4 and 1 km | Debug page, sail in, or by the chart | each city's own night, and no two alike; the lamps doubled in calm water stand under their lamps; the change at about 2 km | `-town-nights` |
| Home's beach and the ship's pier, 9:00 | Debug page, "The village on the beach, the ship at her pier"; walk down the pier to the beach, raise an empty hand to a family; then two players to two families | they get up, take what is theirs, walk down the pier and up the gangway, sit; the old one on an arm; a boy runs back; the rest wait. Nobody through a rail or in the pier; the village empty behind | `-everybody-aboard` with `-people`, `-home-village-made`, `-ship-made` |
| The ship at sea, noon, dusk, 23:00, then a gale | Debug page, "Everybody aboard the ship"; sail; walk every deck; go below | they lean a beat after her; a pot of fire always in somebody's hands; a bowl at noon; one sings at 19:00, others hum the second evening; children asleep on a sail; below in a gale and up again after; they step aside for you | `-everybody-aboard` |
| The Evening Door's bay, any hour | Debug page, "Everybody aboard, off the new home"; lie still, raise a hand to somebody on deck | the fire first, down her side, along to the beach, the old one on a back; she sits down in the sand | `-everybody-aboard`, `-evening-door-rock` |
| The Evening Door, 15:36 | from `xyz:39000,6,0` sail to the bay; middle at 42000, 300 | the arch open from the horizon; no other island near; under the arch the ship floats | `-evening-door-rock` |
| The top of the Evening Door, a fresh wind, noon and 17:30 | climb from the shore to the top, looking out all the way | the sea comes in as broken, crossed crests between 9 and 20 m up with no jump; no stripes from the top; gusts lie dark | on by itself (`-sea-blue`) |
| Off home the day before a front, 10:00, 17:00 and sunset, then a fair day | look round, straight up, from a hill; turn slowly | thin combed cloud in loose bands, thicker hour by hour; no blurred streaks running to one point, no shimmer in the far threads as one turns; on the fair day none | on by itself (`-cirrus-combed`) |
| Off home, a fresh wind (8 m/s or more), any hour | watch the sky for two minutes, then the water | no straight pale line over the sky; small wavering ones low over the water, enough to read the wind by | always on (`WindLines`) |
| Off home, noon under a closed grey sky, then as it opens | look at the open water, then at the sand by the beach | slate, darker than the sky at the line, dull green over sand; the blue comes back evenly as the sky opens, with no jump | on by itself (`-sea-blue`) |
| A great storm coming in, any hour of the day | watch it from 30 to 12 km, from the ship and from a hill | cloud all the way, its ice a sheet over it; no moment at which it changes, and no hitch (it goes over between 22 and 15 km) | on by itself (`-cloud-fluff`) |
| Home's reef, 90 m out, noon | swim under a plate and look up; put your face to a boulder; then look from the raft | dim warm green under the plates, knobs and folds in the skin, no shimmer in them as one moves; from the raft as before | on by itself (`-under-clear`) |
| The Evening Door's bay, noon and evening (`tools/views/near/e1707-fall-views.txt`) | from the beach, from under the fall, then in behind the water and out by the stream | it falls in strands and opens as it goes, a cloud at its foot, the ring's own rock beside it; its roar two thirds of a second late from the beach; the frame under it with `-no-falls` and without | `-evening-door-rock` |
| Any broken cliff, noon (`tools/views/near/1661-scars-views.txt`) | walk its foot, listen by a pale scar | nearly all dark and grown over; a fresh one is a stepped pale hollow over a bare heap; a crack and a rattle some six seconds before a stone; none on the Evening Door yet (its file was not made again with them) | `-broken-cliffs` |
| The nearest great city's slip, from 1 km and then on it | pay a piece with coins laid on the bench, come back | the ship stands there as far as she is paid, people at work round her; the last piece, and she goes down the slip once | `-ship-on-the-slip` |
| A shore somebody told of, a homestead 14 km off at noon and at dusk | look with the eyes at the line | thin smoke over it, birds; hazed as the island under it | `-far-sights` |
| The Evening Door, 17:46 | walk the way up from the camp to `ground:42331,276` | the sun in the arch, ground meeting rock, no fall through | `-evening-door-rock`, `-slow-sun` |
| The Evening Door's bay, from about 14:00, then on to the next morning | Debug page, "Everybody aboard, off the new home"; raise a hand to each family; when the last is ashore stand on the sand, then walk up with them | nobody goes out or comes in as they set off: whoever you look at walks on from where they stood; the pot of fire is carried up and the fire lit by it; four wade back for her sails and her yards are bare, five sails up by about 22:00; all asleep, all up in the morning. Watch the 20 s after the last is ashore: a pause longer than that in making the new home's people would show as nobody there | `-everybody-aboard`, `-new-home`, `-evening-door-rock`, `-people`, `-home-village-made`, `-ship-made` |
| The same, saved and loaded while they walk up; and a friend who joins then | | the same people in the same places, handed over once ("NEW HOME households" once in the log) | the same |
| The rope to the shore, by day and by the ship's own swinging | the same, in the water beside it | it runs from her bow over the water to the stake, moves with her, their hands are on it; gone a few minutes after | the same |
| At sea, 19:00, with a singer living at home | bring one of the old song's singers home first, then "Everybody aboard the ship" | the singer sits with them and sings the piece they brought; the lore keeper hums | `-everybody-aboard`, `-song-in-pieces` |
| Any village's far people by day | stand 15 m from people who talk, `-people` | their heads turn to the one who speaks, wherever in the world the village is | `-people` |
| The new home, any hour | Debug page: "The new home, day 0" to "day 40"; land from the raft | nobody through a sail or a wall; a post more every few seconds on day 1 and 3; the fire burns at the camp, then between the homes; smoke over the island from outside the arch | `-evening-door-rock`, `-new-home`, `-people` |
| The new home, day 40, 18:00 to 20:00 | stand by the fire, then from the raft outside the arch | the lamps lit one after another, somebody at each; the bell once with the last; a lamp a home to count, the ship not before them | `-new-home`, `-people`, `-slow-sun` |
| The new home, day 8, 16, 28, 40 | Debug page; walk round it | something new each time; grass off the trails; nobody through a fence, a swing or each other | `-new-home`, `-people` |
| The new home talks | raise a hand to four of them on day 1 and day 40 | they speak of the first morning; children say "always" | `-new-home`, `-people`, `-talk` |
| The new home, 19:50 | day 14, stand by the fire between the homes | one line sung by all, and once more | `-new-home`, `-people`, `-song-in-pieces`, `-slow-sun` |
| The new home, two players | the host on day 3, both at the half-raised home | the same posts in the same places; saved and loaded, it goes on | the same |
| Home and a great city by ear, at any hour | with headphones: a log at home's fire from 17:00 to 20:30; then a city's works in the morning and a lane of its homes in the evening; `-ears-voices 1`, `2`, `3` for the three ways people murmur | strokes where hands work, in bouts with rests; talk that ebbs; insects as it darkens; the city known with shut eyes | `-ears`, `-people` |

What one hears now (`docs/design/studies/what-one-hears/listen.html` first): at each place above shut your eyes a minute. On the dinosaurs' island the ground is felt before the step and the
print's rain shivers; on the birds' hill the murmur stops and the wind is left; frogs by a pool after dark, hushing as you come; seals before you see them; every foot on the gangway's plank, children
breathing on deck at night, the cable; a mallet that falls with the arm. No warning `SOUND asked for, but none is made` in the log.

Pictures without walking: `node tools/views/views.mjs <list> <folder> --game -all-new`, the lists in `tools/views/near/`:
`ship-made-views.txt`, `e1660-broken-cliffs-views.txt`, `e1660-door-rock-views.txt`, `1571-near-isle-views.txt`, and `tools/sea-bench/beach-views.txt` for the beach's places.

The lashed ships were made light with painted hulls, seen whole only so: `-all-new -town hulk-landing -town-start`: closed planked sides, no slits between boards, the
figureheads' hall; about twice the draws, 270 at the worst place.

The fjord town's houses are lived in (#1709; the town stands on its test ground): walk into a fisher's, the smith's and a widow's at noon and at 20:00, climb a loft's ladder: eight kinds of household, a lamp in a window of every home,
and no frame over the town's budget with the rooms made. The pictures to hold it against: `docs/design/studies/what-gives-it-away/towns/fjord-rooms/`.

Six more towns are painted now, not built, for everybody and behind no switch: the stilts, the fjord town, the caps, the giant, the cliffs and the home village as made. Their planks, courses, scales and thatch are
pictures on closed shapes, all of a town's on one sheet (`KitSheet`; `KitDrawn.Sheeted` has never run in Unity: the first thing to look at). Look from 2 m, 25 m and the sea: no gap to see through, no plain sheet, no colour that
jumps as a wall comes nearer; at home the thatch, the gate and the flame tree's crown from the sea, and in the houses what lies on the floors (drawn only near). `docs/design/studies/city-from-ground/painted/` has before beside after.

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
| `ShoreSignsShown.LateUpdate`, `HalfWayShown.LateUpdate`, `SomebodyKnows.Update` | half way to a shore told of, birds at dusk | 0.5 ms each |
| `Sea.WindShadow` | the sail past home's hill; one look for hills each two seconds | 1 ms; and the graphics card's frame time there with `-not wind-shadow` beside it, never measured |
| `FarShapes.Make`, `Islands.Update` | the sail from home to the jungle | 2 ms, but for one island raised |
| `VillagePeople.Update` | the village's middle at noon, and with a talk open | as `-people` alone |
| `AboardShown.Update` (as `VillagePeople.Update`), `AboardInPlay.Update` | on deck among them; below; from the pier | `VillagePeople.Update`'s own, and 0.3 ms |
| `NearVillageShown.Update`, `NearIsleInWorld.Update` | coming in to the near isle, then walking it | 2 ms |
| `TradeInPlay.Update`, `CoconutsLying.Update` | by the board with nuts on the mat, and while the gull flies | 0.5 ms |
| `SmallPlaceShown.Update`, `HomesInWorld.Update` | coming in to Ras, then its middle at dusk | 2 ms, but for one piece of up to 10,000 points |
| frames a second looking down | the middle of Sus in world 4, the most laid underfoot of the places tried: 18,008 triangles in sight (home 11,432, the near isle 9,360) | as without `-trodden-ground`, less a tenth |
| `IslandPlantsStep.Stand`, `.Trunks` | coming in to the green downs, 69,000 things | one long frame at most |
| the whale's lines (`Whales`), and frames a second with her under the raft | half way across | 0.5 ms; as without her |
| `AshoreAnimals.Put`, `.Ask`, `.Update` | the thorn scrub, all its animals in sight | 1 ms |
| `Legends.LateUpdate`, and the birds' line | the birds' island while the shadow passes, and before | 1.5 ms; the 240 birds are the dearest part |
| `VillagePeople.Update`, `VillageWetShown.Update` | the village's fire on a dry day, in a shower, and ten minutes before a storm | as `-people` alone, plus 0.3 ms |
| `Dinosaurs.Ask`, `.Put`, `.Hunt`, `.LateUpdate` | a stand of the herd's; the dearest look is 162,000 triangles without shadows | 1 ms |
| `SongInPlay.Update` | the village's fire while they sing; a quay at dusk | 0.5 ms |
| the start, from the click to the first frame | with and without `-all-new`, and `-all-new -not broken-cliffs` | say all three |

The start is where it costs most. Worked out without Unity on a four-core cloud machine with nothing beside it, on the worker threads, and the same with every switch off:

| What | Seconds, all new | Seconds, all off | Megabytes held, all new and all off |
|---|---|---|---|
| Home made | 19 (56 of one core) | 5 (12) | 321, 216 |
| The jungle island made | 3.8 (13) | 0.9 (2) | 118, 69 |
| The island of dinosaurs made, when near, and every beast's shape once | 9.8 (32) | not there | 305 |
| The Evening Door read, at the start | 0.3 | none | 33 |
| The Evening Door made, when near | 0.7 | none | 60 |
| The ship laid out and her sails painted | 1.2 | none | 26 |
| The raft dressed | 0.7 | none | 1 |

Home's 14 seconds more are the broken rock alone, two thirds of them in working out the ground with its hole, the rest in the first chunks. The made village, home's planted hill and the trodden ground add
nothing to be seen beside it. The dinosaurs' island is the dearest to raise by far: sail in on it and say whether it stands before one is near. If the
game waits for home at the start, that is the first number to bring down, or to keep in a file as the Door's rock is.

The rock, the ship, her slip, the near isle's village, the islands' homes, the islands raised and the far islands share ONE budget of 2 ms a frame (`FrameShare`), and nobody waits more than a few
frames. One piece of work can still be longer than that by itself. If islands come in too slowly, `FrameShare.BudgetMs` is the number.

What is off costs nothing: the whale, the wet towns and the trodden ground are compiled in only when they are on (`Sky/LooksCompiled.cs`). With nothing switched on the
sea's, trees' and grass's shaders are develop's to the instruction and the land's has 83 of 22,800 more. If develop's frame and this one's differ with nothing on, look elsewhere first.

## Two players

`node tools/make/net.mjs <folder> 400 local ship`, then by hand, both with `-all-new`:

1. Four metres apart in the village: the same person turns to the one who raised a hand; the other hears a hum and reads nothing.
2. The joiner sees the same ship: her name, her keepsakes, her sail; and the same trees and stones underfoot at the jungle's cliffs.
3. Two boats an hour apart, each with the chart: two lines, a picture at each end.
4. The voice: the one talked to hears the surf go softer, the other does not.
5. Save with two, load with two. The save is version 45, counted as develop counts it (36 the ship's story, 37 the hands a player has learnt, 38 the asks, the coins, what is earned and the ship's pieces paid for, 39 what the villagers have said, 40 the old song, 41 the new home, 42 who is aboard the ship, 43 what the great storm left, 44 the shores told of, 45 how a raft lies on the sand): an older Boat refuses it. Pay for a piece on the host's Debug page first: the other sees it on the slip within some seconds.
6. At the fire and on a quay: the same words, the same bowed heads, at the same second. Load with the guest's bundle ashore, in a hand, aboard, and in the middle of the song.
7. One takes a slip, the other lays the nuts, either is paid; both close a hand on the stall at once, ten times: ten sales. A purse is one player's.
8. In an online session (voices need it), with `-deck-voice` on (it is in `-all-new`): one at the ship's wheel, one in her bow. A call is heard on a
   still and a fair day and lost in a great storm; from the cabin it is as it was.
9. A mate over the ship's side (`-a-ship-that-stops`, not in `-all-new`): sail down and the wheel hard over at once, then the oars,
   backing if they are astern. Is the call heard at 100 m, are its words read at 50, is the arm seen on the crest? (#1693)

## Two pairs of eyes in a strange bay (#1711; behind no switch; seen in no running game yet)

1. Full sail at the wheel: the sea shows under the foot of all three lower sails. Brace her round both ways and let the wind drop: no foot falls over the way ahead for long.
2. Climb the main mast's rope ladder to the crow's nest (about 25 s): nothing of the yards, stays or ropes goes through hands or face on the way; look over the rail ahead and astern, sails set and in.
3. At the wheel, sails furled, hold S on: after about half a second every oar backs and the news says "Back the oars". S and D: the port side pulls ahead, the starboard backs, she turns to starboard. Let go: they rest. The mate sees the same oars.
4. Tied up at the pier the same keys do nothing to the oars.
5. An online session, a gale: one aloft calls "reef, to port". Heard at the wheel; lost in a great storm.
6. A strange bay at noon, one aloft, one at the wheel, half sail: is the reef called in time?

## Coins (`-trade`, in `-all-new`; with it the raft begins bare and earns its steps)

The board, the stall and the first coin: the list step by step is in `docs/design/studies/1560-first-coin/README.md`.

## The great storm over home (`-storm-over-home`, in `-all-new`; seen in no running game yet)

1. Debug page, "The great storm: strikes in 5 minutes": they go up the hill with baskets. Count twenty-four in the lee. Look back from the crest at each flash.
2. Stay in the village instead: the wind leans, throws, and at the third fall one wakes under the hill.
3. "The morning after": walk from the spring to the dock. Nothing in the air, nothing through anything; walk in and out of what stands. Raise a hand to Sugon.
4. Watch for a hitch the day before it strikes, when the village's houses are drawn anew. Read the cost lines before and after.
5. Save in the signs, in the storm and after, and load each. A friend who joins the morning after sees the same ruin.
6. Known: the dock's open deck still holds a body on its old planks. The hour of gong and shutters goes over into the way up the hill: watch the moment the first household sets out, when the ruin's drawing takes over from the weather's; nothing may open, jump or blink.

## The game keeps itself (`-keeps-itself`, in `-all-new`, #1730; seen in no running game yet)

1. Play past five minutes with a grown world (the ship laid, many things about), then read the log: `KEPT gathered in ... ms` is what the frame paid. Over 2 ms is a fault: say the number and what was about. About 1 ms in the core, whose loose things and boats cost nothing to ask.
2. End Boat by force (Task Manager) some minutes after a `KEPT written` and start it again: it goes on from there, the menu says "Boat stopped by itself last time. It goes on from ...", `notes` holds the log of that run, and Load is a page of rows in plain words. Start it once more after quitting by the menu: no such line.
3. Two players: end the host's game by force, start it, host again, let the friend join: they stand where they were kept some two seconds after they come in, on the raft and ashore both. Put coins on the wright's bench and wait for a keeping: they must not move.

Left as it was: leaving the game still writes over the player's own save, once one was made or loaded in that run. Proved in the core: a played hour ended at every minute (at most five minutes lost, up to eight only
when no moment was quiet), a save cut off at every step of its writing, a 0.0.13 save beside kept ones. `Save/KeptSaves`, `KeptWriting` and `RunMark` are in `tools/crossing/cannot.txt`: files, a worker's thread and a process.

## In the branch, but nothing to look at yet

- **Behind no switch:** once the great storm that ruins the village begins, it has its new shape for everybody (#1648: its wall, pushes, still eye and second wall). Until it begins the weather is as it was. The weather's settings are
  60 numbers, not 48: two machines need the same build.
- The puddles' mirror (`Hidden/Boat/Wet Mirror`) has a shader and no renderer feature yet: puddles shine and do not show the houses.
- The great storm's hour (`-song-in-pieces`): once a crew has the lines that say where to sail and has stood at the Evening Door, or has the whole song and has been home with it, the storm is given to the
  weather that night. No round of two hours gets there. With `-storm-over-home` the village is then broken as above, and with `-everybody-aboard` the voyage begins of itself once it is past: the Debug page's rows show each by itself.
- The beach fire, the passage hurried from ashore (`-beach-fire`, `-hurry-ashore`): rules only.
- (`-sit-together` is to be looked at: `docs/research/experiments/1667-sit-together/README.md` has the two players' round.)
- The clothes of the nine cities' people (78 outfits): in the files, worn by nobody yet.

