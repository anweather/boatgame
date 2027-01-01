# The docs

A line a file or folder. The tasks themselves are GitHub's issues (`node tools/work/backlog.mjs next`); the Unity
project's own topic files are in `unity/docs/`, mapped by `unity/CLAUDE.md`; the tools' are `tools/README.md` and
`tools/CLAUDE.md`.

## `design/`: what the game is and why

| Path | What it is |
|---|---|
| `design/IDEAS.md` | The game: the water, boats, risk, charting, multiplayer |
| `design/GLOSSARY.md` | The words we use in code, docs and talk |
| `design/DECISIONS.md` | The decisions' index, one line each |
| `design/adr/` | One file a decision (ADR), numbered |
| `design/MODULES.md` | The modular approach on one page (D22), and where it stands |
| `design/cities/` | The city compendium: one folder a great city (its region, materials, architecture, furniture, plan, people, goods and voice), how a new city is added; written first, the code follows it |
| `research/looks/plank-walk-in-game/` | The plank walk in the game (brief 703): pictures on the game's own rock, which islands have one, its start file, what is not right |
| `design/places/` | Small single places made whole, one folder each: the plank walk on the sea cliff (brief 700) |
| `design/spells/` | The big spells cast from charms, a design each before it is built: the rogue wave, the lightning, the iceberg (X23 to X25), and what they share |
| `design/canoe-shunt.md` | The canoe sails both ways like a proa: the shunt ordered from her helm, the design and its questions (B374) |
| `design/lod-standins.md` | Stand-ins at distance (F46, D53): what is drawn at each distance today, the levels, the order of work, the questions |
| `design/PROTOTYPES.md` | What to prototype, in what order, and what each answers |
| `design/paper/` | The paper prototypes' rules and their boats (the crossing's with the sun board, H04); the kits for the experiments only players can answer, P8 to P15 (the song's verses, clues, the dark night, the re-dressed village, flax for a sail or rope, tell-tales, a slower dusk, the wind shadow), P16 (the village carried to a new home) and P17 (finding each other again; and the silence in the song, a second P17), their printables in `design/paper/print/` |
| `design/studies/` | Studies and reviews: the audit of 2026-11-22, the modules, the gameplay loop, the storm sea, the boat in water and weather, the winds and the currents (W14, W15), the belts in play measured again (W16), people who speak (`talk-D50/`), people with days (`people-K31/`), the new towns walked by a body (`walked/`), their every door, stair and ladder tried (`192-towns-one-can-climb/`), their evening, greens and day's end (`K36/`), the cities' signs, workplaces and yards as the user answered (`cities-C37/`), the crew's chart drawn (`chart-H10/`), each boat's own line on it (`chart-tracks-1665/`), sailing to the city: the plan and the estimate (`C65/`), island sizes and shapes by biome (`island-sizes/`), the grown home island going into the game (`home-island-grown/`), the ship as a home at sea (`ship-made/`, #1655), the ship growing on the city's slip and her launch (`ship-on-the-slip/`, #1655), the home village made to be looked at, with its pictures (`home-village-made/`), its five places to find (`home-places/`, #1555), the ordinary islands planted, before and after (`ashore/`, #202), three ways of making a village becoming one (`settlements-in-the-world/`, D56), the near village 7.4 km from home (`settlements-in-the-world/near-isle/`, D61), the island the story ends on, in every world (`evening-door/`, D64) and its cliffs in broken rock and columns (`evening-door/rock/`, #1660), cliffs as they form, for the forest island (`cliffs.md`, C184), villages laid by rules and their worn ways (`village-maker/`, #1616, #1595), the people of the game and the figures they were chosen from (`149-figures/`, #149), the starting cay made as a place, its first ten minutes (`the-cay/`), the ground where people work and walk (`trodden-ground/`), a whale met half way across (`whale-met/`), home's hill and woods planted (`home-planted/`, #202), light through the leaves, before and after (`leaf-light/`, #1122), the villages full of them by the hour (`149-villages-alive/`), warmth, the sun by place, melting ice and the ice hauler (`temperature-and-ice.md`, W08), the second half of the game, from the ship to the Evening Door (`ship-to-the-door.md`), and its song kept by people as built (`song-kept-by-people.md`), people who make way for a player (`149-make-way/`), the great storm over home and the village after it, with its film (`after-the-storm/`, #1630), and where one is told by ear, eight walks to listen to (`places-by-ear/`, #1445) |
| `design/places/ledges-pass/` | A pass through broken ledges, and the kit of steps any path can use (brief 699): pictures, what it costs, which islands could hold it |
| `design/reports/` | The first research reports (better water, the sky and weather) and their frame-rate tables |
| `design/research_notes/` | The research behind those reports, and the first sea and boats model (`sea-core/`) |

## `research/`: what was looked up and tried

| Path | What it is |
|---|---|
| `design/studies/first-evenings-jobs/` | The first four hours of four crews, half an hour at a time: what is new to them, and how home's jobs came to lie each on another shore |
| `design/studies/near-board-1728/` | The near village's board in the first hours: what a pair earns with it and without, and when both chests run dry (#1728) |
| `design/studies/1706-storms-at-home/` | The ordinary storms over home: how often, what a crew ashore and one at sea can do, what it costs, what tells the great one apart; a film |
| `design/studies/lamp-with-a-lid/` | A lamp with a lid to talk by at night: how far it is seen, what it costs, what two who could only wink came up with: `-a-lamp-with-a-lid` |
| `design/studies/streets-furnished/` | What seven great cities' streets had no pieces for, counted over ten seeds, and the pieces they have now, beside the bone city's |
| `design/studies/no-arrow-at-sea/` | The boat off the chart out of sight of known land (#1670): what tells a crew the way, sign by sign, and how often crews miss, are lost and find land: `-no-arrow-at-sea` |
| `design/studies/village-by-night/` | The home village asleep, and the screwpines before and after, the sleepers' blankets before and after: pictures from the core, no Unity |
| `research/asks-that-send-you-out/` | Why sail to that island (#1568, briefs 530 and 543): the board asks for a shore drawn, home by another island, with a question only going there answers; brief 543: in play behind `-asks-that-send`, another kind of land first, every question, what to look at in Unity |
| `research/looks/the-castle-island/` | The island with the Japanese castle, planned land first (#1823, briefs 523 and 525): before people and after, twelve pictures, the seven faults mended, what is right and what is not, how to start the game with it |
| `research/speed/faster-islands/` | The five speed pieces in one branch (brief 586): what was joined and left out, the same islands and pictures, when an island may be seen, what a hurt file does, ten minutes for the PC |
| `research/speed/no-litter/` | No litter in the middle of a frame (brief 594): what is thrown away a second in four places before and now, the check that holds it, the PC's one line |
| `research/speed/the-first-three-minutes/` | The first three minutes (brief 696): all that still runs once one can move, one budget a picture for it, how many threads beside the game, what is thrown away, a line a minute and one command for the PC |
| `research/speed/saved-game-start/` | A saved game goes straight to where one was (brief 661): the new order of the start, five places before and now, which old saves go the old way, why joining a friend with other switches starts twice, ten lines and one command for the PC |
| `research/speed/from-click-to-beach/` | From the click to the beach (brief 655): all that a start works out, what each part is for, the five dearest read from the disk, what could come with the game and its MB, what stands on the screen, one command for the PC |
| `research/speed/what-is-held/` | What the game holds in memory (brief 649): home, the near village, the castle town and the vastest worn island by who holds what, what was held too long and is let go, three hours past twelve islands, litter at home, one command for the PC |
| `research/speed/what-is-held-second/` | What the castle town, the great cities, the ship and the storm hold (brief 660), the sand and the rocks packed smaller on the card with pictures side by side, litter of the cities and a burning raft |
| `research/speed/city-stands-sooner/` | A new city stands when one arrives (brief 665): what is laid of each city, in what order, how long until it is seen whole and until all stands, what the PC is to time |
| `research/speed/stands-sooner/` | An island that stands sooner (brief 561): who waited for whom, each step before and after, what is kept, what stayed in memory, what the PC is to time |
| `research/speed/grass/` | The grass near the eye for a quarter of its sums (brief 605): what each layer cost, the ways tried, the same picture by day and night, five minutes for the PC |
| `research/speed/four-slow-places/` | The four places under 120 frames (brief 582): home's village, the castle's market, hall and bay counted, what was mended with the same picture, what memory is left, the long stops, and five minutes for the PC |
| `research/speed/first-seen/` | No stops the first time something is seen (brief 591): why the Mac's recording of the shaders' forms does nothing for the PC, the one command that makes the PC's, when they are made ready, what is still missed, fewer forms, and five steps for the PC |
| `research/looks/rocks-at-sea/` | The rocks along the ways over the sea with a face each, and lights by night (briefs 575 and 583): the second round's pictures before and after (arch, stone at ten metres, breaking shelf, a real fisher, gulls), the first round's sheets, the cost, what is not right; `third/` (brief 590): the foot, the surf and the spray before and after |
| `research/looks/loose-rock-close/` | The loose rock one walks past (667): four shapes, lichen with torn rims, moss low in the shade, cracks from an edge, no discs and no worms, half the sums; today beside new at 1 to 40 m, beside photographs, what six strangers said |
| `research/looks/stone-meets-ground/` | Where a stone meets the ground (676): soil banked above, bare earth below, leaves caught, long grass round it, told by a small map laid round the eye; great outcrops and basalt columns as broken masses of leaning blocks |
| `research/looks/great-outcrops/` | Great outcrops one would stop at (684): squat blocks in tilted beds with a mossy ledge, a slid block and rubble; beside three photographs, what nine strangers said, what the cliffs' rule would cost at this size, and how islands share out their triangles |
| `research/looks/worn-edges-of-rock/` | Edges of loose rock worn round and chipped, outline and all, with no more triangles (697): how, what it costs, four rounds of readers, and why the cliffs are not done |
| `research/speed/kept-on-disk/` | What an island keeps on the disk (brief 572): a second visit in half the time and what each part costs in MB, what is handed over on the game's own thread, the moor's beach and its grass |
| `research/speed/home-and-bay/` | Home's shadow and the castle's bay (brief 602): what throws the village's shade and what the sun never meets, the bay's dearest things, home's frame pass by pass, three pairs of pictures with their difference, what is left to win, and five minutes for the PC |
| `research/speed/fire-and-far-wood/` | The fire's shade and the far wood (brief 614): what home's fire and the moon meet first, the castle's far trees worked out more plainly, path stones, palms, the foam's map, the grass's new forms the PC must record, pictures with their difference |
| `research/looks/a-river-to-follow/` | The valley isle's river from its spring to the sea, and rivers for the ordinary islands by the same rules (#1756, briefs 531 and 542): thirteen pictures, what came of it over twenty worlds, the wait, the worst faults |
| `research/looks/river-mouth/` | Where a river or a brook meets the sea (628): why the water ended in a sawtooth, the mouth before and after at three heights, the edges counted over six worlds, and the cost |
| `research/looks/cliff-feet/` | The ground at a cliff's foot as fallen blocks in soil and grass, and a river's fall as torn water (597, `-cliff-feet`): where the shards and the dark sliver came from, three islands and three falls before and after, and the cost |
| `research/looks/great-fall/` | A great fall one can walk behind (634, `-great-fall`): one island of about half the worlds, its gorge, the path behind the water and out on the other side, how one finds it, what it costs, and the page to walk it on |
| `research/looks/great-fall-in-game/` | The great fall as it stands in the game (688): the gorge without posts or ribs, the way out onto the heath walked by the player's body, one pool, the fire both see and a save keeps, what it costs, what is not right |
| `research/looks/great-fall-second/` | The great fall close by (646): its rock in beds and blocks with edges, its streams unlike, heather to the brink, somebody's old fire in a nook behind the water and the rule that lights it, what it costs now |
| `research/looks/sea-from-high/` | The sea from the crow's nest, 60, 250 and 500 m at sunset and dusk (673, #1712): the sky's light on the waves in place of a smooth teal or brown, before and after, beside a photograph, what it costs, and the views left as they were |
| `research/looks/clouds-at-low-sun/` | The clouds at a low sun (686): heaps after sunset without rims, a soft hole in the grey deck, the glow behind the deck; 200 views, a count of outlines, what it costs, beside two photographs |
| `research/looks/sea-from-high-second/` | The same, second round (678): fine grain in place of orange patches from 250 and 500 m, the climb from 9 to 500 m, the path under the glow at dusk, the nest's bands broken, beside two photographs, what it costs |
| `research/looks/falling-water-third/` | The same fall, rounds 17 to 20 (631): a wide fall breaks into streams, lace and spray, a small one keeps its ropes, by its size; all rounds measured, which one strangers find nearest to the photograph, the cost |
| `research/looks/falling-water-second/` | The same fall, rounds 12 to 16 (629): ropes of clear and white water, the splash, the boil and the foam where it lands, soaked rock beside it, the cost |
| `research/looks/falling-water/` | A river's fall that breaks into lumps, threads and drops as a real one does (620, `-torn-falls`): eleven rounds beside a photograph, measured, three falls in three lights, the cost, and the page to try it on |
| `research/looks/valley-mountains/` | The valley isle's mountains worn by thousands of years of water (#1770, brief 552): where the saw's teeth came from, six places before and after, measured beside four real mountains |
| `research/looks/valley-whole/` | The Valley Island as one place (#1770, brief 558): what grows on its floor and walls, the sand's edge, the blue lake, one ground for the fire, and the wait; eight places beside today and beside the river and mountains alone |
| `research/looks/valley-last-tenth/` | The Valley Island's last tenth (#1770, brief 573): the fall and the crag in broken rock, no cleft that traps, the meadow close by, what it costs, the walk every 40 m, and the rock with and without its layers |
| `research/looks/valley-rock/` | The Valley Island's rock, a third way (#1770, brief 585): basalt flows of very unlike thickness, the fall's walls in columns, the crag a tower, beside the other three ways from five eyes |
| `research/looks/valley-rock-mix/` | The Valley Island's rock, the best of two (#1770, brief 596): calm mountains without layers, columns at the crag, the fall and the river between, beside today and the two ways before it |
| `research/speed/worn-land/` | Worn islands drawn with half the rock and raised in the time today's take (#1770, brief 593): rust's crag at four distances before and after, every kind counted, the wait stage by stage, what is not right |
| `research/looks/valley-rock-broken/` | The Valley Island's rock without columns (#1770, brief 604): the fall's walls, the crag and the low rock by the river broken aslant as in photographs, measured beside them, without layers and the mix |
| `research/looks/city-of-hulks/` | The city of old ships planned from the water it lies in (#1794, brief 509): its sheet, eight pairs beside today's, how it rides the swell, what the game's world would need to take it |
| `research/looks/brooks/` | The ordinary islands' small streams as brooks in a notch of their own (#1819, brief 553): thirteen pairs beside today's, six from close by, what is not right |
| `research/looks/dirt-in-the-game/` | Gravel beds and clear water along the streams inland, on today's land (#1819, brief 540): twelve pairs beside today's, what it costs, what is not right |
| `work/reviews/second-play-build/` | The user's second play build on one branch (brief 577): what is in, what clashed, its start files and read me, twenty minutes for two, ten minutes for the PC |
| `work/reviews/third-build-faults/` | The third play build's small faults (brief 623): nobody of the near village wades, old Neth is at the fire on another's evening, nobody of home is suddenly elsewhere, fewer steps over banks; six worlds played to the end; which long tests are red and whose |
| `work/reviews/play-build-three/` | The user's third play build on one branch (brief 598): what is in, what clashed, which of the first evenings is whose, its start files and read me, ten minutes for the PC |
| `work/reviews/fourth-play-build/` | The user's fourth play build on one branch (brief 613): what is in, home's frame counted again, the line that times each speed piece by itself, its start files and read me, ten minutes for the PC |
| `work/reviews/third-build-last/` | The third play build's last mends (brief 640): the castle town's rooms lit from the first moment, what burns glows, where whoever comes along sits, with pictures and what is not right |
| `work/reviews/fourth-build-read/` | The fourth play build read once more where its pieces meet (brief 633): nine mends, the pairs of switches never on together before, what is doubtful, ten places where the PC looks first |
| `work/reviews/fourth-build-tests/` | The fourth play build's long tests (brief 645): every red with the piece it came from, a hill of rubble mended, what did not run |
| `work/reviews/city-ground/` | The great cities' ground (brief 606): every road of forty cities walked before and after, people by the stairs, twelve places in pictures, what is not right |
| `work/reviews/city-ground-third/` | The cliff cities' edges and hewn stairs, the black cone's landings (brief 644): forty cities counted again, the ten places before and after, what is not right |
| `work/reviews/sixth-build/` | The user's sixth play build on one branch (brief 669): what is in, what lay where the pieces meet, and what the PC walks first |
| `work/reviews/seventh-build/` | The seventh play build on one branch (brief 709): what is in, where the pieces meet, its start files and read me, and what the PC walks first |
| `work/reviews/fifth-build/` | The user's fifth play build on one branch (brief 648): what is in, what lay where the pieces meet, its ten start files and read me, the great fall's pictures and what the PC walks first |
| `work/reviews/full-speed-hunt/` | A fault hunt over the second play build with everything on (brief 587): what breaks between the pieces, over a save and between two friends, eleven mends, what is left worst first, world 1 played three hours by script |
| `work/reviews/flying-faults/` | The film of flying gone through again (brief 674, #1762): its 18 faults as they are today, the forest island met as a wood and not a dark block, home's steep streams, and 60 stills of one flight |
| `work/reviews/no-place-holds/` | Every kind of place of the play build asked whether one can get in and not out (brief 601): the program, five kinds of mend with pictures, the check a new place must pass, what is left with its metres |
| `work/reviews/no-place-holds-second/` | The rest of it (brief 619): the hollows left in the rock, the castle's sea cliff, the ship decks, worlds 2 to 6 and rafts asked, the check of one world in under eight minutes |
| `work/reviews/new-rock-holds-nobody/` | The rock without columns holds nobody (679): why three places did and the rules mended, the islands of worlds 1 to 6 asked, granite from afar without grooves, the finest pieces made in little more than half the time |
| `work/reviews/first-hour/` | The first hour walked minute by minute in worlds 1 to 3, alone and as two (brief 563): where it is dull and where one is lost, what is mended behind `-first-hour`, six questions for the user's test |
| `research/looks/giant-second/` | The giant's city as good as the others (#1794, #1807, brief 560): its first sight, its ground and what is hung there, twelve pairs beside today's; the bird cliff's road on the land, the weight of a city counted right |
| `research/looks/giant-third/` | The giant's headland found, not told (#1794, brief 570): its face as folds of the land that lie together from one seat ashore and are ledges from the ship, rock stacks at the far point, a landing square with its work and its people, a level edge where rock meets water |
| `work/reviews/first-evening-for-two/` | One thing two friends do together on the first evening at home (brief 568): three ideas, the one built behind `-first-evening` (the boatwrights' hens, out in the dark), how scripted crews did, and minutes 12 to 22 with it |
| `work/reviews/sea-on-the-way/` | Every passage of the first three hours in worlds 1 to 3, what comes near and when (brief 569), and the order that fills the ways over the sea behind `-sea-on-the-way`, before and after |
| `work/reviews/the-last-boat/` | The second evening for two (brief 576): an old man late with his canoe, two lamps in line bring him through the reef (`-last-boat`), a page to try the rule on, how scripted crews did, and the night that waits for slow people |
| `work/reviews/the-last-boat-second/` | Its second round (brief 584): the waited night given back, the evening for a friend while the host is far off, palms that hide a lamp, the villagers' paddling move, and which of 200 worlds have no straight way in |
| `work/reviews/three-hours/` | Hours one to three walked in worlds 1 to 5 by a curious and an easily bored crew (brief 581): where the pull breaks, three mends behind `-three-hours`, before and after, five larger ideas |
| `work/reviews/somebody-comes-along/` | A child and then an old one of the two villages sail along on the raft, behind `-somebody-comes` (brief 588): what they do and say, how each voyage ends, how far the raft tilts, and the same ten crews' three hours with and without them |
| `work/reviews/somebody-comes-along-second/` | The second round (brief 599): home's weaver, who wants to see a shore the crew was told of; swimming, hauling in and two meetings pictured; a friend's raft and the ship; the ten crews again |
| `work/reviews/the-shelf-at-home/` | The crew's own wall at home, behind `-our-shelf` (brief 600): what hangs there and stays, what home's people do with it and ask, forty things in draws, six pictures, what is not right |
| `work/reviews/the-shelf-at-home-second/` | The crew's wall, second round (brief 608): what the great storm does to it, the camp's mat, the new home's wall, hands that reach, the ground worn bare, eight small things for far shores and the list of what each place has, pictures, what is not right |
| `work/reviews/somebody-comes-along-third/` | The third round (brief 615): where they step ashore on every shore of six worlds, your own hands in the haul, what is brought home, home's boatwright, the old dog of an evening, and what they do when the words are out; the ten crews again |
| `work/reviews/life-and-gravel/` | Life before every city and gravel by its streams on one ground (#1807, #1819, brief 550): three places of each city before and after, what was mended, what is not right |
| `research/looks/fresh-city/` | A great city planned land first on a worn chalk island (#1792, brief 505): the eight steps, today's way beside it in pictures and numbers, the verdict |
| `research/looks/the-castle-town/` | The castle town round the user's own Chambord (#1824, briefs 524 and 526): its sheet, twenty-five places, what is reached on foot, what is not right yet and what the game needs to take it |
| `research/looks/people-close/` | The great cities' people in their own clothes in place of the pegs the game draws (#562, `-city-clothes`), and the castle's without fleeces on their heads: twelve of each city, three streets beside today's, what it costs, what is not right |
| `research/looks/people-alive/` | The people alive everywhere (#566, `-city-clothes`): every place that still drew pegs, dressed; faces that blink and talk, work under the tools, cloaks in the rain, no two alike side by side; what it costs, what is not right |
| `research/speed/people-draws/` | The people in a third of the draws (#607): what each kind cost at five places, everybody in one mesh, how it was proved without Unity, and the PC's list |
| `research/speed/town-draws/` | Fewer draws in the castle town and three great cities (brief 691): what each draw was, one shade and depth for all looks of a thing, squares and small tiles joined from far off, what is hidden and why no test for it, the PC's three lines |
| `research/looks/villages-lived-in/` | The villages' supper and their rain (#595, `-city-clothes`): a fire with a pot and their own dish, running for a roof and waiting together, the hour of the rain mended for everybody, what it costs, what is not right |
| `research/looks/people-in-rain/` | The people when it rains (#578, `-city-clothes`): cloaks that hang and blow and are put on, people waiting under roofs, stalls covered, round boots; people in the six villages and three landings; what it costs, what is not right |
| `research/looks/hands-one-can-see/` | What one sees of one's own hands: every gesture and carried thing before and after with its share of the picture, the hands at the sand, a swimmer in a current (453) |
| `research/looks/no-columns/` | The islands' cliffs without columns, broken in leaning masses, a kind of rock at a time (618, `-no-columns`): beside photographs and today's, how upright every kind is in six worlds, what two strangers said, the cost |
| `research/looks/cliff-city-rock/` | The cliff city's face in broken pale rock (662): the islands' thin beds, how it stops at the galleries, what it costs, and what is still wrong |
| `research/looks/cliff-city-rock-second/` | The same wall, second round (670): great plain faces over deep hollows, no pillars, streaks of water, trees and bushes, what it costs, and what is still wrong |
| `research/looks/cliff-city-rock-third/` | The same wall, third round (681): no saw teeth, streaks each their own, the heap in the wall's paint, what it costs, and what is still wrong |
| `research/looks/the-heap-at-the-foot/` | The heap under every broken cliff as real blocks on grit and soil (692, `-real-heaps`): three places before and now, what six strangers said, nobody held, what it costs, and what is still wrong |
| `research/looks/cliff-city-on-its-hill/` | The same city tied to its hill (707): its great stair between walls, terraces and yards, roof lines, long walls, a trodden quay, what it costs, and what is still wrong |
| `research/looks/no-columns-second/` | The same rock made ready (636): quicker to make, nobody held in it, sandstone in thin beds with sea caves, fewer draws, and what is still wrong |
| `design/studies/1153-before-the-storm/` | The home village's hour before a storm: who does what, the sail that calls a crew home, what is left when all is shut, and the mending after; a film |
| `design/studies/what-gives-it-away/` | Eight things on the first two islands that gave the game away (#1700): why each looked so, the mend at its root, before and after |
| `design/studies/the-first-rafts-lamp/` | The lamp at the camp on the first island, carried to the raft: `-first-lamp`, on since the user said yes; four strangers, one would go on |
| `design/studies/a-night-at-sea/` | The raft's lamp by night, the eye used to the dark, lights to steer by, four strangers who would not yet go on: `-dark-nights` |
| `design/studies/nights-one-can-play/` | How much of the first eight hours is night, and which kind, in worlds 1 to 4; the moon at the start, the glow of a covered night, the lamp lent the first evening, shorter nights to choose; pictures before and after |
| `design/studies/first-three-hours/` | The first three hours of world 1 in forty pictures, as a pair meets them (#1709): the hours, what is broken, dull or gives it away, three strangers' words, the mends, and the first day that waits |
| `design/studies/a-mountain-above-the-clouds/` | The mountain the city on the peak stands on (brief 312): what our world does with 2,600 m and the mends, from the sea, the way up in stages, the lift as a true machine, what the top sees |
| `design/studies/411-the-way-up-in-the-game/` | The harbour in the rain, the two landings, the stair and the three baskets up to the city above the clouds, in play behind `-the-way-up`: one command, what to try first, what is not good yet |
| `design/studies/haze-that-lies-low/` | Haze that lies low over the sea (brief 422, `-low-haze`, on for everybody): the great mountain's head clear and its foot lost, beside photographs of Fuji and Pico; strangers do not say it higher for it; what it costs |
| `design/studies/islands-one-knows/` | Eight more kinds of island one knows from afar, for the user to choose from (brief 416): each from 8 km, 1 km and its one spot, what a crew does there, what it costs, twenty ideas; nothing of it in the game |
| `design/studies/an-island-cut-in-two/` | A new kind of island (brief 421): a tilted red table split from top to sea by a street of water one can sail, a stone wedged over it, daylight through it from one bearing; how it is made, its wind, how to raise it, pictures; `-cut-isles`, off |
| `design/studies/an-island-of-pools/` | A new kind of island (brief 419): a pale slope of hundreds of warm pools under a cleft, made by water: how it is made and carried, the way up, how to raise it, pictures; `-pool-isles`, off |
| `design/studies/an-island-of-spires/` | A new kind of island (brief 406): a broad mountain with rows of needles, three sizes, the greatest with the city above the clouds on it: how it is made and carried, where it stands, how to raise it, pictures; `-spire-isles`, off |
| `design/studies/an-island-on-a-stem/` | A new kind of island (brief 420): a wood in the air on one pillar, sailed in under, climbed inside: how it is made, how to raise it, pictures, strangers; `-stem-isles`, off |
| `design/studies/clouds-before-land/` | Clouds pass in front of land in the game itself (brief 346): how, what it costs, that nothing is paid without a mountain, how others hide the edges, and what a builder with Unity must look at |
| `design/studies/hollow-way-in/` | The way in to the city in the cave, made whole on a page of its own: the dive, the squeeze, the black hall, the fork of three, the ledge; how real caves go, with sources (brief 314) |
| `design/studies/hollow-ways-in-the-game/` | The way in and the black river standing round the city in the cave, by the game's own shaders beside their pages: what is lost and won, what they cost, how they were gone through: `-hollow-ways` (brief 372) |
| `design/studies/the-dark-by-ear/` | The way into the cave city by ear alone: its score minute by minute, the signs one can learn, what the rock must be for a step to come back, and a page to listen to (brief 320) |
| `design/studies/black-river/` | The other way in to the city in the cave, on one's own raft: a cove that drinks the sea, the low roof, the fork with the fall, the race, the dark, the town behind its pillar; its own page (brief 333) |
| `design/studies/reef-people/` | The people of the city under the sea: four ideas, ten of them dressed, the skin that speaks, their moves and their hum, and how to put them in a place (brief 317) |
| `design/studies/worn-gorge/` | One gorge made whole on the pine island nearest home: the stream, the falls and the cave behind them, the way up, the rope bridge: `-worn-gorges` (#203) |
| `design/studies/the-whole-voyage.md` | The whole story played by a program from the first morning to the last lamp: the chapters, their hours, what one sees first in each, the three dullest stretches, what stood in the way |
| `design/studies/home-from-afar/` | Home and the other islands from the sea, near shape and far shape from the same eye (#1709): a number for the same island, before and after in three lights, the hand-over, what is left |
| `design/studies/homes-fall-and-palms/` | Home's waterfall over its ledges, its pool and stream, the palms and the thin plants (#1709): before and after in four lights, what it costs by count, what strangers said |
| `design/studies/after-the-rain/` | A high island after rain (#1748, `-after-the-rain`): thin falls, brown streams, the stain in the bay; the rule, pictures, what strangers said |
| `design/studies/leaves-at-home/` | Every plant of home cut from sheets of leaves with a drawn edge (#1709): before and after in four lights, what it costs by count, what strangers said |
| `design/studies/hollow-in-the-game/` | The city in the cave by the game's own code and shaders beside its web page: what is lost and won, what it costs, what the game has none of: `-hollow` |
| `design/studies/dark-places/` | A cave, a home and the ship's hold as dark as they are, a torch's shadow, and the hollow with its lamps and beam: `-dark-places` |
| `design/studies/373-the-chair-in-the-game/` | The chair in the Light in the game (`-the-chair`): one command for a builder with Unity, what to look at, its moments beside the page's |
| `design/studies/389-hold-the-rope-in-the-game/` | Hold the rope in the game (`-hold-the-rope`): one command for a builder with Unity, what to look at, its moments beside the page's |
| `design/studies/414-the-cities-heard/` | What one hears in the three cities in the game: five spots a city for a builder with shut eyes, what must be heard, the levels |
| `design/studies/390-the-third-note-in-the-game/` | Humming with the people under the sea in the game (`-the-third-note`): one command for a builder with Unity, what to listen for, the three ways to hum, its moments beside the page's |
| `design/studies/three-cities-have-a-place/` | The rule that finds the three cities a place in every world (`-three-cities near` or `far`, off): how often it holds on worlds 1 to 200, from where each is seen, a chart a world, and what they cost a crew in hours by both players of the voyage |
| `design/studies/why-one-goes-back/` | What each of the three new cities wants brought by hand, what stands there afterwards and from how far one sees it, what they give for it, the second and the fifth visit (brief 417): six pictures of a player's hands, what the whole voyage gains or loses, what a builder with Unity looks at |
| `design/studies/tomorrows-kite/` | What the city above the clouds is for: a kite that flies in tomorrow's wind, tried on a page of its own (`pages/tomorrows-kite`); how often it differs from today's, whether it is true at sea, four strangers, a film |
| `design/studies/three-cities-in-the-voyage.md` | Where the peak, the hollow and the deep would stand in a world and in the story (D67, proposed): a chart of six worlds, how one hears of each, what each is for, the voyage played with them two ways, what the user decides |
| `design/studies/village-weather/` | The home village dry, at the first drops, in rain, after it, in fog and with the storm sail up, its people living each: `-village-weather` |
| `design/studies/trails-to-views/` | What is at the end of a trail, counted on 200 islands before and after; the near isle's climb to a seat that gives away the next goal: `-trails-to-views` |
| `design/studies/how-one-hears-of-the-cities/` | How a crew first hears of the three cities nobody has seen: three signs each, worked out from where the city stands, the words, nine pictures, what one meets on the long sail out, what strangers said, and 120 crews that play it: `-hear-of-the-cities` |
| `design/studies/what-one-finds/` | What lies on Maru's raft and where any view pointed, who it is for, and the lamps of homes seen to 14 km after dark |
| `design/studies/land-at-half/` | Where the land's, the plants' and the shadows' triangles were and what was cut (#1647), counted without Unity; what the Mac is to time |
| `work/reviews/stack-of-the-evening/` | Eight branches of 29 December tried as one before the one build (brief 545): what got in what's way and how it was mended, one start line, a walk of fifteen minutes |
| `work/reviews/whose-raft/` | Whose raft is whose told to every friend, city doors, eggs and the dog's fetch alike for both, and a whole evening played between two worlds in one process and compared step by step (brief 603) |
| `work/reviews/two-in-everything-new/` | Two friends in everything built since 26 December (brief 571): thing by thing what both see alike, ten mends, and twenty minutes for two people to try |
| `research/marks-to-plant/` | Leading marks a crew carries and plants (#1782, brief 539): what is built behind `-leading-marks`, how many reefs lie near home, how wide their gaps are, whether a raft that misses the line touches |
| `research/challenges-for-two/` | Fifteen small challenges for two friends built and played by script (#1782, brief 527): the seven kept, where each stands and what it gives, why the eight went, thirty ideas; tried on a page (`tools/challenges-page/`) |
| `research/the-sea-lion/` | The sea lion that lies on a raft's oars, in the game behind `-sea-lion` (#1782, brief 548): what a crew meets, its pictures at noon and dusk beside real ones, what is not tried |
| `research/before-the-friends/` | What could go wrong for a friend on 24 December, looked for by reading and trying: saves (`saves.md`), two in one world (`two-friends-one-world.md`), the machine it runs on (`a-strange-pc.md`), and what was mended of it after (`whoever-is-there.md`) |
| `research/far-from-the-middle/` | What breaks 40 and 120 km from the world's middle, pictured at home and far off: the foam and the low sun's shade mended, what is left, the rule for the next shader |
| `research/what-every-frame-pays-for/` | Everything of ours that runs each frame or physics step with everything new on, what it costs, what was mended on 24 December and what is next |
| `research/weather/storm-shape/` | The great storm's shape with its still eye (#1648): minute by minute, from the side for a painter, the island at seven moments |
| `research/one-raft-on-two-screens/` | Why two friends' raft read 3 to 4 m apart at the dock (#1772): the report set this frame's clock beside the last frame's raft; the model of two machines and a wire, the mend, what the Mac runs |
| `research/every-world-starts/` | Whether every world starts whole (#1784): worlds 1 to 200 made in plain code with every new part on, the empty home villages and the sheds in the sea mended, each kind of made island and great city, and what is left |
| `research/checks/` | Checks that failed, gone through one by one: the long tests of the night of 26 December 2026 (`the-long-reds.md`), which were faults and which old numbers; why her launch had come later, and what mended it (`her-launch-in-time.md`) |
| `research/sky-cost/` | What the sky costs a weak graphics card (#1647): each pass and each look by its sums, what was mended with the same picture, and what light detail could leave out; `clouds-that-do-not-wait.md`: the march that asks several places at once, timed on the Mac and closed |
| `research/storm-near-cost/` | What a storm near costs a weak graphics card (#1647): each pass by its sums, what was mended with the same picture, and which clouds the Mac has to time |
| `design/studies/all-by-ear/` | One sound out of seven (`-ears`): ten places now and new to listen to, what is heard first at each, the numbers |
| `research/sound/ears.md` | The machine that says what it hears in a sound, where it may be trusted, and the bench to listen on; `before/` is every sound and place before the work of 23 December |
| `research/sound/223.md` | What hands, feet, oars and hulls sound like from real recordings (`-ears`), the rounds and the numbers |
| `research/sound/song-and-storm/` | The old song's tune, its score and how it is met, and the great storm from the beach and from a hut, to listen to (#1628) |
| `research/second-evenings/` | Why half the evenings after the first were dull, what is made already and lies in reach of home, and two rules that mend it, played by 120 crews on twenty worlds; both are in the game now, `-somebody-knows` (pictures: `design/studies/half-way/`); a third for the slowest crews, `design/studies/1655-the-village-gives/` |
| `research/weather/people-in-the-wind/` | What a person on foot could do in the great storm: where on the home island one can stand, stronger storms, an eye |

## `work/`: how the work is done and where it stands

| Path | What it is |
|---|---|
| `work/how-we-work.md` | How a task is taken, built, proved and merged; the checks in layers; the backlog as issues |
| `work/make-a-city.md` | How to make a great city from a recipe, for somebody who has never done it |
| `work/one-set-of-rules.md` | How a rule is written so that the game and the walking page both run it, which do, and how to turn their numbers by hand |
| `work/prototype-mode.md` | Prototype mode (#1542): fast rounds on a look branch with the structure rules relaxed, the full lint at merge, what each prototype owes (`tools/work/prototypes.txt`) and round times; written so another repository can take it up |
| `work/HANDOFF.md` | Where the work stands today |
| `work/three-cities-on-today/` | The three cities on 30 December 2026: what is mended, what is not, and the order in which the PC looks at it |
| `work/handover-three-cities.md`, `work/walk-the-three-cities.md` | The branch with the three cities and five new kinds of island: what is in and not, the order for `develop`; how to walk it |
| `work/two-friends-in-the-cities.md` | Two friends in the three great cities: who decides each thing, what a joiner, a leaver and a save see of it, and ten minutes for two copies on the PC |
| `work/in-play-list.md` | Everything new in one game (`-all-new`): one round for a builder with Unity, what to look for at each place, what it costs, then two players |
| `work/test-projects.md` | The core's tests as a project a module (T104): how they are put together, the ring by project, side by side |
| `work/after-the-evening.md` | The seven finished pieces joined after the evening's round (25 December 2026): what is in, what is off and by which switch, what was mended, the tests; its pictures `research/looks/after-the-evening/` |
| `work/test-costs.md` | What a landing's checks cost, before and after the core's tests were picked by module (T97) |
| `work/ROADMAP.md` | The milestones and the questions still open |
| `work/RULINGS.md` | The curator's rulings and the user's answers that belong to no task |
| `work/kickoff.md` | The first unattended run's prompt (2026-11-15), kept as it was |
| `work/reviews/` | Reviews of the whole: how healthy each module is by its numbers, and what watches it (`health-2026-12-27.md`, #1789, and its five weakest made better, `weak-systems-2026-12-29/`, and those under the evening's stack, `under-the-stack.md` in it); the architecture in December 2026 (are the modules still apart, `architecture-2026-12.md`); the rule against components that decide, tried on 2,400 commits (`components-that-decide-2026-12-23.md`); the shared base sorted, emptied and fenced (`base-2026-12-27.md`); and the modules' inside, with the first review's list brought up to date (`inside-2026-12-23.md`), and faults looked for in what is new since 0.0.14 (`since-0.0.14/`) |

## `play/`: what playing found

| Path | What it is |
|---|---|
| `play/README.md` | How a playtest is written up |
| `play/2026-*.md` | Each playtest, by its date |
| `play/before-you-press-release.md` | For the user, half a page: what to answer before the next release, and the steps only the user does |
| `play/terms.txt` | The lines the players agree to; the build puts them beside the game |
| `play/the-papers.md`, `the-papers-quoted.md` | What others' rights ask of a version handed out: settled, for the user to decide, and the sentences it stands on |

## Not in git

- `golden/`: the pictures the user approved for the golden views, made by `node tools/check/golden.mjs approve`.
