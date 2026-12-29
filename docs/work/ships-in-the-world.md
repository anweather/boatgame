# The city of old ships in the game's world, lying still (#1794, brief 511)

Branch `feature/ships-in-the-world`, on `feature/hulks-of-their-own`. All of it is behind `-land-first`, off.
**No Unity was here: nothing below was built, walked or timed in the game.**

## On the PC

Add to every line: `-land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole`. Everybody in one game needs the same.

| Start | Stand | Look for |
|---|---|---|
| `-sail-in hulks:1` | on the raft, sailing in | from 1.5 km masts and one tall ship beside a low green island; from 300 m a town. Does she look like a town or like a heap? |
| the same | make fast at the finger, the long landing on the side away from the wind | can one come alongside, tie up to a post and step over? |
| the same | the finger, then straight on into the city and through the sawn-open ship | stalls to both sides, daylight ahead. **Do the planks carry you everywhere, does nothing catch the feet?** This is the first thing that must work |
| the same | up a gangway to the big ship's deck | the market round the mast: buy something, talk to somebody |
| the same | any ship's door: open it, go in, up the steep stair to her deck | the rooms are there before the door is open; on the deck one can look out over the rows |
| the same | from the big ship over the planks from deck to deck, then down through a house | nothing to fall through; a way down in nine houses |
| the same | jump in the water between two rows | a way out close by, by the hands alone |
| the same | the breaking yard, at the end of the lee side | they mend, buy an old boat, sell parts. They build no ship: see below |
| the same | the walk on casks to the beach and back | the last plank lies on the sand |
| the same with `-start-hour 19.5` | on the finger, then sail out 300 m | the lit ports and red-gold lanterns; is she found again at night from the sea? |
| `-sail-in hulks:26` | anywhere | another place, the third island tried |
| the chart, in world 1 | | her outline, hatched, beside her island |

**What to time** (`-city-weigh` says what is drawn):

1. The frame on the big ship's deck, on the finger, inside the sawn ship and at the Captains' Row (the most in the count), against today's hulks and against the chalk city.
2. The seconds from "laying" to "ready" when she comes near, and the longest single frame meanwhile. **Her solids are the thing to watch:** 1.9 million triangles for physics to work in, off the main thread.
3. Memory with her laid. Whole ships and rooms are some 5 million corners held at once, though rooms are shown to 16 m only. If that is too much: make a ship's rooms only when somebody is near.
4. Whether one sees a ship change at 60 m, or rooms appear at 16 m through an open door.

## The door: which way, and why

1. The land cities' own door takes it (`ILandFirst`): `HulkCitiesFirst` answers for the ships' kind and hands the other kinds on to the land's planner.
2. What comes through is a `CityPlan`, as for every city: her ways are its streets, her ships its plots, the flagship's deck its market, the finger its quay (`HulkTold`).
3. So chart, talk, people, trade, signs, saves and the island cache ask what they always asked. There is no second set of rules for them.
4. The ships are not in the plan. It carries a small record (`ShipsAt`): where the pack is moored, which way it lies, its seed, its walk ashore. From it the ships are made again as bodies (`HulkBodies`), each with a place and a turn of its own.
5. The other way, a second small door beside the first, would have had every one of those readers ask two sorts of plan.

## Its place

- Each island of the fixed list is laid in the game's own wind and asked every promise (`HulkPromises`), and whether a ship gets out of the breaking yard. One that fails is passed over.
- **Worlds 1 to 40: 25 have a city of ships, and all 25 find an island**, 11 of them the first one tried. World 1 takes the first.
- What turned the others down: the swell comes from two sides at once and ships lie across it (20 times), or a plank or brow would be torn at the swell of that place (20 times). Never the water's depth.
- The island is worn by water like the other land-first ones, and nothing of it is cut or raised for the city. It is not grown, for these people live by trade.

## The water she takes, and who asks about it

The island keeps a mask of the water under her ships and ways (`IslandPlan.Taken`, 1.2 m wider than they are). Without the switch there is none and nobody asks further.

**Changed: they ask the mask now**

| Who asks "is there sea here" | What it does now |
|---|---|
| fish: a shoal's home, clouds of reef fish | never placed under her |
| sharks | keep to open water beside her |
| coral | not grown under her |
| where a wreck's or a lost crew's things wash up | a spot under a ship is no shallow |
| falling stones and icebergs | an iceberg is never put there; a stone strikes at the height of the decks |
| the sign of a wave to run from | the decks count as ground this high |
| the height a sail-in start looks over | clears the ships |
| the chart | her outline is drawn with hatching; until now the city was blank sea on it |
| who may walk where (the townspeople) | only on her boards; they went by whole metres of water before |

**Asked and right as it is**

| Reader | Why |
|---|---|
| the way in and out for a ship, the landing's depth | reads the bed only; a test sails both ways clear of every body |
| anchor, bed, sound of depth | the bed is still there under her |
| the raft: aground, alongside, pushed off | meets the solids of ships and decks |
| floating things, drifting ice, the crew's other boats | stopped by the same solids; ice stays past half way out |
| schools of the open sea, whales, whirlpools | keep 60 m, 350 m and 180 m off the island or more |
| fishing from a deck | wanted: one may |
| names on the chart, lanes of trade | the lanes keep 400 m off; no name is drawn where she lies |
| other crews, a save's place | say a place on the sea, no more |
| a wreck's graveyard, villagers' boats under way | the game puts none there |

**Left, for the PC or for the swell**

- In a big sea the surf still breaks by depth alone, so foam may run through her on the shallow side.
- Great waves and currents go through her as if she were not there.
- Gulls may cross a mast. The sea sounds as in the open between the ships.

## What a great city must have

| | |
|---|---|
| people | 408 live in her; 384 are out at ten in the morning, 80 at dusk. Asked at 15 hours of three days, none stands or walks off the boards |
| market, shops, inn, works, wells | on the flagship's deck and in the ships whose trade it is; 66 signs |
| doors | 100 doors swing, 91 are somebody's and keep their hours. Behind every one are the ship's own rooms; the nine others are work ships and stay unlocked |
| the deck over one's head | in 92 ships the ladder inside is stepped up and down like a stair; nine of them stand on the ways over the decks, so there one comes down in nine places and by the two gangways |
| the quay | the finger at the lee side; 14 posts to make fast to |
| **the breaking yard** | mends, buys an old boat and sells parts, by the user's answer of 2026-11-26 that these people break ships and build none. **So no ship can be ordered here**, though the brief says so: nothing was changed. If it is wanted, it is one word in the kind (`hulks.buildsShips`), and then a berth where she grows |
| smoke | over 88 fires and stovepipes, the villages' thin smoke |
| at night | 686 lanterns and the ships' own ports, in the red-gold this people's lanterns have |
| from far off | plain ships to 3.2 km, then the far outline every city has |
| falling in | a way out within 3.6 m everywhere (0.8 m on the average) |

**Two machines and a save:** the city is made from the island's recipe and the world's seed, alike on two threads. Nothing of her is sent. The kept island holds one small record more; a save holds nothing new.

## Pictures (the bench)

![from 1.5 km](../research/looks/ships-in-the-world/from-1500-by-day.jpg)
![from 1.5 km at night](../research/looks/ships-in-the-world/from-1500-at-night.jpg)
![from 300 m](../research/looks/ships-in-the-world/from-300-by-day.jpg)
![from 300 m at night](../research/looks/ships-in-the-world/from-300-at-night.jpg)
![the landing](../research/looks/ships-in-the-world/landing-by-day.jpg)
![the landing at night](../research/looks/ships-in-the-world/landing-at-night.jpg)
![the lanterns before, pink, and now](../research/looks/ships-in-the-world/lanterns-before-and-now.jpg)
![the market on the flagship](../research/looks/ships-in-the-world/market.jpg)
![over the rows](../research/looks/ships-in-the-world/over-the-rows.jpg)
![the street through a ship](../research/looks/ships-in-the-world/street-through-a-ship.jpg)
![a row at night](../research/looks/ships-in-the-world/row-at-night.jpg)
![the walk ashore](../research/looks/ships-in-the-world/walk-ashore.jpg)

## Measured (this machine, no Unity)

| | |
|---|---|
| the island settled, world 1's hulks | 2.0 to 3.0 s (without the switch 1.9 to 5.3 s) |
| the ships made as bodies, then worked for drawing | 1.8 to 4.3 s and 0.6 to 1.1 s, off the main thread |
| bodies | 103 ships, 230 lengths of deck, 191 planks and brows, 65 boats, the yard |
| drawn, the most of 329 places (at the Captains' Row) | 700,000 triangles in 455 objects, some 870,000 with the island's plants; 900,000 are allowed |
| from 1.5 km, from 300 m, on the landing | 234,000, 261,000, 559,000 |
| solids | 1.9 million triangles. It was 3.2: what is under 40 cm is not felt, small things are felt as their box |
| held while she is laid | 717 MB of working lists before the solids were thinned; each ship's are let go as soon as she is drawn. What is left in the game was not measured |

## Checked

- `core/Tests.Integration.Islands`, `ShipCity`: her place, two threads alike, written and read back; every door, room and way walked from the landing and from the beach in the game's own solids (964 places, none missed); out of the water; doors, people, trades, the far outline.
- **Without the switch nothing moves:** the 60 islands of seeds 1 to 20 (home, nearest isle, a great city) give the same prints as `feature/hulks-of-their-own`. **51 of these 60 tests are red there too**, with the same values: their kept numbers are older than the branches under this one. They were not taken again.
- `ALooksColourIsItsPaintingsMean` is red as before, and not from here.

## Riding the swell: what it will ask

1. A clock everybody shares: the swell's height and slope at a place and a moment, from the world's time and the seed, so nothing is sent.
2. Each body set by it: up and down by the mean under her length, tilted by the slope. `HulkLanding.Stand` has the sums, and every body has its own place and turn.
3. The planks between two ships laid anew each frame from edge to edge: they are bodies too, but their length changes by a few centimetres.
4. Solids that move: each needs a body moved by physics. 590 at once are too many; move those within some 60 m and let the far ones only be drawn moving.
5. Whoever stands on a deck is carried by it, as aboard a boat: feet, a thing put down, a rope made fast to a post.
6. The townspeople's ground asks a still map (`CityUnderfoot`): give it the body's height at that moment.
7. Doors, signs, lanterns, smoke and the wells hang on the city now, not on their ship: hang each on its body.
8. The crew's boat at the finger rides the real sea, the finger the swell: both must agree or she grinds.
9. The far ships need no more than a slow nod, done in the shader.
10. In a storm: how far she may go before a plank tears. The promises were asked at the ordinary swell of the place, 0.71 m in world 1.

## Left

- **A ship ordered here:** the brief asks for it, the user's answer of 2026-11-26 forbids it. Whose word holds is the user's to say.
- The 15 worlds of 1 to 40 without a city of hulks have none today either.
- Foam and great waves go through her (above).
