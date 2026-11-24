# The gameplay loop: primitives, asks, cowries and a world of strange islands (2026-11-23)

A brainstorm and a first build, asked for by the user on 2026-11-23: "Define a set of gameplay primitives and
then build goals from these ... we need some currency or quest reward. Then a reason to have currency ... And a
place to store currency. Think of other quest archetypes ... fishing, diving for treasure, other boats, boat
combat or creatures on the island to hunt (or that hunt us), charting new islands ... evaluate how many islands we
can fit in the world as is, and start building an island generator ... Each island's biome can be unique, and even
esoteric / bizarre, as long as it has at least one beach. We had some initial theme rules, but I'd like to throw
those out. Also we can revisit the no combat. Be creative and don't worry about building the wrong thing."

What was built in this session (no Unity; all in the core, `dotnet test core`):

- **The goals module** (`unity/Assets/Boat/Scripts/Goals/`, D25): deeds, asks of twelve kinds, the day's board
  at a place, rewards, cowries and the three places they are kept, a stall with prices, hired crew and wages.
  11 tests in `core/Tests/GoalsTests.cs`.
- **The island maker** (`unity/Assets/Boat/Scripts/IslandMaker/`, D26): 20 biomes from ordinary to bizarre, a
  recipe rolled from a square, a shape (eight landforms), a check that every island has a landing. 6 tests in
  `core/Tests/IslandMakerTests.cs`.
- **The island tool** (`core/Islands`, `dotnet run --project core/Islands -- <command>`): `census` (how many
  islands fit), `sheet` (islands drawn from above into a PNG), `world` (the whole map, a dot an island),
  `asks` (home's board for some days), `faults` (why recipes fail the check).
- Three proposed decisions: **D25** (goals are asks made of deeds; cowries), **D26** (islands from a maker of
  recipes and biomes, each with a beach; D13's four kinds and the village themes set aside), **D27** (combat
  reopened: what's on the table).

Nothing here is wired into the game yet. Each module only uses `world` (the seed and the world's size), so wiring
is adding readers, not editing the sea or the boats (D22).

---

## 1. Where we stand

You wake wrecked, build a raft, sail six minutes to the village, and bring flax home for a better sail. The ship
(D21) is coming. After that, nothing asks anything of you. The loop in `IDEAS.md` (home, build, cross, chart,
return) has its crossing and the first "bring something home"; it has no reason to choose *where* to go next,
no way to measure that you did well, and no reason to come back with more than you need.

What an exploring sailing game needs on top of sailing, from the games that do it well:

| Game | What it does that we want | Its loop in one line |
|---|---|---|
| Dredge | Fishing as a puzzle of where and when; a hold that fills; things spoil; a strange sea that gets stranger further out | fish → sell → upgrade boat → go further at night |
| Sea of Thieves | Voyages as cards from trading companies (gold hoarders, merchants, order of souls); reputation per company; loot is a physical thing carried aboard and can be lost | take a voyage → sail → dig/fight → carry loot home → hand in |
| Sid Meier's Pirates! | A sea of ports with prices; every town wants something; reputation with nations | trade, fetch, chase, map pieces lead to treasure |
| Outer Wilds | Knowledge is the progression; a journal of what you found | look → learn → the next place makes sense |
| Valheim | The world's biomes ARE the progression: each needs better gear, each gives what makes the next possible | biome → materials → better kit → next biome |
| Sunless Sea | Each port is a story; supplies and fuel make a crossing a risk; terror (read: our weather) | port stories → trade → push into the unknown |
| Raft, Subnautica | Diving for what you can't get on the surface; the depth you can reach is gear | dive → salvage → build → dive deeper |
| Sail Forth | Small sea of islands with people asking for things; collecting fish and charts | sail → meet → ask → reward → new waters |

What we take: **Valheim's biome ladder**, **Dredge's spoiling hold and stranger-further-out sea**, **Sea of
Thieves' loot that is a real thing in your hands and can be lost**, **Pirates!' prices that make routes**,
**Outer Wilds' knowledge as progress** (charts and the song). What we keep from ours: no chance (D2), few
actions (D7), co-op, the sea as the main danger.

## 2. The primitives

Three layers. The top two are new; only the first exists today.

### 2.1 Body (unchanged, D7)

Move, look, jump, two hands. A hand holds a thing and the thing decides the deed: a line fishes, a lead line
sounds, a spear throws, a pencil and the chart trace a shore, a coin pouch pays.

### 2.2 Deeds: what the game reports

A **deed** is one plain fact: *who did what, to what, where, how many, when*. The game's modules report deeds;
the goals module counts them. That is the whole coupling: the sea never knows an ask exists.

| Deed | Reported by (today's module) | When |
|---|---|---|
| Got | land (loose things) | a hand takes a thing: a bundle of flax, a parcel, a passenger stepping aboard |
| Gave | land | a thing is let go at a rack, a stall, a person or a place's dock |
| Reached | boats/player | a boat ties up or a player walks up the beach of a place |
| Sighted | far | an island's far shape is on screen, unhazed, for some seconds (or seen from the crow's nest) |
| Charted | (new: charts) | a stretch of a shore is traced onto a chart; counted in hundredths of the shore |
| Caught | (new: fishing) | a fish comes aboard |
| Raised | (new: diving) | a thing comes up from the bottom to the surface |
| Hunted | (new: creatures, D27) | a creature is driven off or taken |
| Escaped | (new: creatures) | a creature hunting you gives up |
| Weathered | sky | a crew at sea while a storm's heart passes over |
| Sounded | boats (lead line) | the lead touches bottom at a marked place |

### 2.3 Goals: what the game asks

- An **ask** is someone's want: a list of **steps**, each "this many of this deed, of this thing, at this place",
  in order or not, by a time or not, and a **reward**.
- A **reward** is cowries, goods, **standing** with the asker's island, and sometimes an **unlock** (a verse of the
  song, copies of a chart, a boat part's recipe, a villager who comes home with you).
- The **board** at each place offers three asks a day, from the seed, the place and the day (D2: nothing rolled;
  two crews on one seed see the same board). The **journal** holds what the crew took.

Everything bigger is made from these: a story arc is a chain of asks where each one's unlock offers the next; a
collection is one ask with many steps in any order; a race is an ask with a short time.

## 3. Ask kinds (archetypes)

Built (each one a class in `Goals/Archetypes.cs`, `dotnet run --project core/Islands -- asks 1 5` prints home's
boards):

| Kind | Words | Steps | Teaches / needs |
|---|---|---|---|
| fetch | "Bring me 6 coconut." | Gave X ×n here | where things grow; the hold |
| carry | "Take this parcel to them." | Got parcel here → Gave parcel there | a known route |
| ferry | "Take me across, and be quick." | Got passenger → Gave passenger there, by a time | speed, the weather ahead |
| find | "The birds fly home that way at dusk. Find where they go." | Sighted an unknown island → Reached home | reading the signs; sometimes pays a **verse** |
| chart | "Draw me its shore." | Charted 50 or 100 → Gave chart here | charting; pays chart copies to sell |
| catch | "We feast tomorrow. 4 tuna, fresh." | Caught → Gave here, within a day | fishing; spoilage |
| raise | "My grandfather's longship went down off that island. Bring up its anchor." | Raised there → Gave here | diving |
| hunt | "The wolf on that island has taken two of ours. Drive it off." | Hunted there → Reached here | D27 |
| race | "My boat is faster than yours. There and back by sundown." | Reached there → Reached here, by a time | sailing well |
| supply | "The hermit out there is out of water again." | Gave fresh water ×n there | standing; a regular run |
| sound | "Is the gap in its reef deep enough for a ship?" | Sounded ×3 there → Reached here | the lead line; pays well, the ship needs it |
| weather | "No one is a sailor until they've ridden out a storm." | Weathered → Reached here | bravado; storms |

More, not built yet:

- **Message in a bottle.** A bottle washes up (fixed by the seed, on a fixed beach on a fixed day); the note's
  words describe signs that point to a place ("where the red cliffs face the sunset"). Treasure maps with no
  chance: the X is the seed's, the reading is yours.
- **Castaway.** Someone is stranded on a cay (you see their smoke, the one exception to Q2's "smoke means a
  village"): reach them before the water runs out; they become a villager or a hireling.
- **Collection.** "One of every fish in these waters" / "a stone from every island you've charted": a museum or
  shrine in the village that fills up and shows it. Long goals, no time.
- **Keeper of the light.** Keep a beacon lit on a rock for three nights (bring fuel); the beacon then guides
  every crew home.
- **Escort.** A slow trader's boat on a fixed route through a reef; you lead it through the gap (other boats).
- **Census.** Count the birds of a colony at dawn (Life already has colonies): naturalist asks, rewards standing.
- **Pilgrimage / myth trials.** The myth islands of `IDEAS.md` as one-off asks with a verse at the end.
- **Smuggling.** Carry something one island wants and another forbids; the forbidding island's boats look at
  your hold (other boats; needs no combat).
- **Village builds.** The village asks too: "the loom needs a frame: 4 timber"; paid not in cowries but in what
  the village becomes (D6).

## 4. Cowries: what pays, what costs, where it's kept

**The currency is the cowrie** (a shell used as money across the Indian Ocean and West Africa for centuries:
plain, of the sea, and a thing you can hold). Prices are small whole numbers.

**Where it comes from:** paid asks; selling goods at a **stall**; salvage (raised things); treasure (bottles,
myth islands); selling chart copies.

**What it buys (the sinks), in the order they'd come:**

1. **Hirelings.** The ship (D21) works with one player but works better with more hands. Hired crew row, bail,
   fish, dive, keep lookout or mend, and want a **day's wage**. Owed more than two days, they leave at the next
   dock. This is the steady drain that makes a voyage cost something.
2. **What the village can't make:** a lens from the glass dunes, a lodestone for a compass, bronze fittings; bought
   at far stalls, carried home.
3. **Charts and verses** sold by other islands' people (a known route for cowries, or find it yourself for free).
4. **Repairs and supplies** at foreign docks: water, food, pitch, a new mast.
5. **The village's growth** (paying a shipwright from elsewhere to come home with you).

**Where it's kept (a hoard, three kinds):**

| Hoard | Where | Risk |
|---|---|---|
| **Purse** | on a player | half lost when you wash up (as held things already are, B57), strewn on that beach |
| **Strongbox** | in the ship's cabin | goes down with the ship; lies in the wreck, a thing to dive for |
| **Chest** | in the village | safe |

So carrying cowries is a choice: bank at home and come back to spend, or carry a purse far out to buy what you
find there, and risk it. Wages come out of the strongbox, so a ship that sinks with its box has a crew it can't
pay.

**Prices that make routes:** each stall pays little for what its island has plenty of (60%) and up to 150% for
what it lacks (fixed by the seed per island and good), with a 25% margin each way. Every unit sold makes the next
pay 5% less (a glut), and half the glut wears off each day. So a hold full of one thing is worth less than a
mixed one, and the best trades are carried from one biome to another that lacks it: guano from Bird mountain
to farming islands, salt from the Salt pans to fishing islands, timber from the Pine fells to everyone.

**Spoiling:** fish spoil in a game day (glow moss in three); **salted fish** don't. A salt island near a fishing
ground is worth knowing.

**Numbers to start from** (to be judged in play): a fetch pays its goods' worth ×1.5 plus 6 cowries a km of trip;
a hireling costs 2 to 7 a day; a pearl is 40, ambergris 120.

## 5. The new activities

### Fishing (no chance, D2)

- **Where the fish are is the seed's:** each biome lists its fish; shoals (`Life/Shoal` already exists) are where
  the seed puts them, by depth, time of day and season. **Signs:** birds diving, boiling water, the frigatebird
  pirates (already in the glossary), other boats' fleets.
- **Catching is skill, not luck:** a line is a held thing; a fish on it pulls; you give and take line by its
  tension (a hand's grip), and it's landed or the line parts. From the ship, a net worked by two hands or a
  fishing hireling.
- **The hold and spoiling** make it a race home; salt turns it into a trade good.
- Deeds: Caught. Asks: catch. Sells at every stall.

### Diving for treasure

- **Wrecks are the seed's:** each biome names its kind of wreck (a whaling ship at Whalefall, a junk off the
  bamboo, a pearling lugger on the Risen reef). They lie at depths a diver can reach, or not yet.
- **Breath** is the clock; deeper needs light (lantern caps, glow moss) and a weight to go down fast and a float
  to bring heavy things up (a rope from the ship, a hand on it).
- **Raised things** are loose things: an old anchor, a bronze bell, a giant clam, the strongbox of your own sunk
  ship.
- Pearls: dived for in lagoons; the reef's coral is already built (`Life/Reef`).

### Other boats

- **Traders** on fixed routes and fixed days between islands with stalls (moving stalls; meet them at sea).
- **Fishing fleets** that are themselves a sign of fish.
- **Rivals** for races; the boat that asks you to race is at the dock the next day.
- **A ghost ship** seen only in fog, on a fixed night; follow it and it leads to a wreck.
- Whether any of them can harm you is D27.

### Creatures (D27)

- **That hunt us:** each biome lists them: salt-water crocodile (mangrove), wolf (pine fells), white bear (ice),
  tiger (bamboo), spore stalker (mushroom wood), glass scorpion (glass dunes), and the sleeping giant if woken.
  Each has warning signs (D14: what it does shows what it needs) and a way out: up a tree, into the water, a torch
  held up, back to the boat.
- **That we hunt:** deer, goats, seals, walrus. A spear or harpoon is a held thing (D7: throw is what a hand
  holding a spear does). Hides, ivory, oil.

### Charting (discovery first, full mapping after)

1. **Sighted:** an island seen; it gets a mark on your chart at a guessed place and a name (yours, or the one the
   asker used).
2. **Reached:** landed; its biome, its landing and its people (if any) are known.
3. **Charted:** the shore traced, in hundredths: sailing along it traces the stretch you can see; from a peak,
   bearings fix landmarks. Charted 100% shows the reefs and the gaps.
4. **The chart is a thing** (IDEAS.md): copies sell, and an island's people will pay for a good one of theirs.

## 6. Combat, revisited

See D27 for the options. In short: **(A)** none, as D5; **(B)** creatures only: you can be hunted and you can
hunt, with held tools, and the worst a creature does is put you in the water or send you to wash up; **(C)** B and
boats against boats (ram, board, take a strongbox), no killing: a crew that's beaten washes up. My recommendation
is **B** now, C later if races and smugglers make you want it.

## 7. Storyboards

Panels in order, each a moment the player would see. Words in quotes are the game's only words (an asker's line,
shown in a speech bubble or spoken).

**A. The first ask (after the raft lands, before the woven sail).**
1. The dock, afternoon. A villager at the end of the dock, a basket at her feet, looking at you.
2. Close: she holds up a coconut, then three fingers. "Bring me three."
3. You look along the beach: palms. The aim ring over a fallen coconut.
4. Two in hand, one more. The basket fills; a shell drops into your open hand: three cowries, then a fourth.
5. Night: the board by the fire shows three carved tokens: a fish, a parcel, a bird flying west.

**B. A catch against the clock.**
1. The board's fish token: "We feast tomorrow. 4 tuna, fresh." The sun is low.
2. The ship out past the reef at dawn. Birds diving a kilometre off: a boil of water under them.
3. A line in your hand, taut, the tip of the rod bending, a friend at the wheel turning into it.
4. Four tuna on the deck; a second player looks at the sky: a tower of cloud to the west.
5. Run home before the storm; the fish laid on the dock as the first rain hits. "Fresh!" Cowries into the chest.

**C. The wreck under the Risen reef.**
1. A bottle on the white rubble beach. Inside: a drawing of three white cliffs and a blowhole.
2. The ship anchored off three white cliffs; a blowhole booms.
3. Under water: blue light, a pearling lugger on its side at 12 m, a glow cap held up for light.
4. Back up for breath, down again with the rope; the strongbox lashed, the crew hauling.
5. In the cabin: pearls, and a page of a song. A verse.

**D. Charting the Lodestone red.**
1. From the crow's nest: a red smear on the horizon where the chart has nothing. The compass card twitching.
2. Closer: red cliffs, red water at their foot. The compass swings toward the island and won't settle.
3. Steering by the sun instead; tracing the shore as you go round (the chart in one hand, the line drawing in).
4. A landing on red sand. A lodestone in hand, heavy.
5. Home: the village shipwright turns it over; next morning a compass sits on the ship's wheel.

**E. Hunted on the Mushroom wood (D27 option B).**
1. Dusk; the cap forest begins to glow. Something large moves between the stems, also glowing.
2. It stops when you stop. Spores drift toward you: the warning (it hunts by scent, downwind).
3. A friend shouts from the beach, holding up a torch; the stalker turns from the light.
4. Running down the beach with a basket of lantern caps; the boat; pushing off as it reaches the surf and stops.
5. At sea, the island glowing behind you. "Escaped".

**F. The race.**
1. A rival's canoe at the dock, its owner pointing at the far island and at the sun: "To there and back by
   sundown."
2. Both boats out through the gap together.
3. The rival tacks inshore; you hold out to sea where the swell says the wind is stronger.
4. Rounding the far island's rock, the rival's sail ahead on the way back.
5. Into the lagoon as the sun touches the horizon, a length ahead. Cowries, and the rival's lend of their canoe.

## 8. How many islands fit

`dotnet run --project core/Islands -- census 1`, on seed 1:

**Today:** 240 × 120 km (40 × 20 squares of 6 km), 62% of squares hold one: **518 islands** (High 221, Atoll 110,
Cay 107, Islet 81, plus the wreck cay and the forest island). The land is 14 km² of 28,800 km² of sea (0.05%).
Nearest neighbour: median 5.5 km (least 0.8 km, at the forest island, most 9.1 km).

**Seen from how far** (the world's radius is a dial; a new game is 2,000 km):

| world radius | from the deck to a 20 m palm top | to a 60 m hill | to a 150 m peak | hilltop to hilltop (60 m) |
|---|---|---|---|---|
| 600 km | 6.6 km | 10.2 km | 15.1 km | 17.0 km |
| 2000 km | 12.1 km | 18.7 km | 27.7 km | 31.0 km |
| 6371 km | 21.6 km | 33.3 km | 49.4 km | 55.3 km |

So D13's "no island is ever seen from another" no longer holds: at today's radius, from a 60 m hilltop you see
every hill within 31 km, a dozen islands. (Haze cuts this, `Reach.LowSeenTo` is 40 km.) That's fine and even
good: a peak is where you see where to go next (IDEAS.md loop step 1). It does mean "found by reading signs" is
for the low islands (cays, atolls, salt pans, the sleeping giant), not the high ones.

**Other layouts of the same sea:**

| layout | squares | islands | typical gap | raft (4 kn) | ship (8 kn) |
|---|---|---|---|---|---|
| today: 6 km, 62% hold one | 800 | 496 | 7.6 km | 1.0 h | 31 min |
| 5 km, 62% | 1152 | 714 | 6.4 km | 51 min | 26 min |
| 4 km, 62% | 1800 | 1116 | 5.1 km | 41 min | 21 min |
| 3 km, 50% | 3200 | 1600 | 4.2 km | 34 min | 17 min |
| 8 km, 75% | 450 | 338 | 9.2 km | 1.2 h | 38 min |
| 12 km squares of archipelagos of 5 | 200 | 700 | 5.4 km in a group | 44 min | 22 min |
| round the world | | | 240 km | 32 h | 16 h |

(Real minutes are game minutes divided by the pace; a game day is 20 real minutes, so the ship crosses a 6 km gap
in about half an hour of game time.)

**Recommendation:** the number of islands is not the limit (500 already takes a hundred hours to visit); **the
spread is.** Evenly scattered islands make every crossing the same. Try **archipelagos**: 12 km squares, most
holding a group of 3 to 7 islands 1 to 3 km apart round a shared lagoon or bank, with empty quarters between. A
group is a region (one biome family, one people, one stall), crossings inside it are short and safe, crossings
between groups are the long voyages D13 wanted. The island maker doesn't care where it is put.

**A bug found on the way:** `Seeded.Unit(seed, i, j, k)` gives the same number for square (i, j) and (−i, −j)
when i is odd, so in today's world **84 of 518 islands are twins** of the island mirrored through home (same kind,
size, shape and offset). The island maker keys squares as one number and avoids it
(`IslandRecipe.Key`, tested by `MirroredSquaresMakeDifferentIslands`); `IslandPlan.For` still has it. A task for
the curator: fix `IslandPlan.For` with a new `Seeded` variant (it changes every island but home, the wreck and the
forest island, so the golden views move).

## 9. The island maker

Read `unity/Assets/Boat/Scripts/IslandMaker/CLAUDE.md` for how it works. What it is:

- **A recipe** is ~15 numbers: biome, landform (dome, ridge, caldera, mesa, spires, twins, crescent, shelf),
  radius, stretch, turn, roughness, peak, number of beaches (1 to 4), beach width, how much of the rest of the
  shore is cliff, reef (none, fringing, barrier), lagoon depth.
- **Rolled from the square:** warm (0.8) round home, cooling to 0 at the ice wall in the north and warming to 1 at
  the sand coast in the south; wetness from a 30 km pattern; **strangeness** grows with distance from home (an
  island 130 km out is about as strange as the strangest), plus a seeded nudge. The biome that best fits those
  three (with a seeded nudge so neighbours differ) is chosen.
- **Shaped:** the shore is a bent ring (two lobes for twins, a bitten ring for a crescent), the landform raises
  the inside, each beach bends its stretch of shore down to a 1-in-18 sand slope with shallows off it, cliffs
  stand much of the rest up, and a reef has a gap off the first beach.
- **Checked:** for every 3° of bearing, march in from the open sea; a **landing** is where a boat drawing 0.8 m
  meets nothing shoaler until the last 40 m, and the beach 10 m inland is under 2.8 m high. No landing, too little
  land or land off the grid: shape again from the next seed; after six tries the cliffs and reef are taken away and
  four beaches given. Over the 518 squares: 2 shapings an island on average, 2.6 landings an island.
- **Biomes** (20): Palm isle, Thorn scrub, Mangrove maze, Pine fells, Wind moor, Ice-bound skerry, Smoking cone,
  Organ pipes (basalt columns), Singing bamboo, Mushroom wood, Salt pans (a pink lake), Whalefall (bone hills),
  Glass dunes, Lodestone red (pulls the compass), Risen reef (blowholes, a blue hole), Geode isle (a cracked
  crystal egg), Sleeping giant (not an island), Ash garden, Lantern moss (glows at night), Bird mountain. Each has
  names and colours for its eight grounds, what grows, roams and hunts there, its fish, its goods, its wreck, its
  warning signs, and its oddity.

The sheets (`sheet 1 out.png 20` one of each biome; `sheet 1 out.png 20 world` the 20 squares nearest home) are the
way to judge it without Unity. Red dots are landings; the white bar is 100 m.

One of each biome (numbered as in the list above):

![One island of each biome](gameplay-loop-2026-11-23/biomes.png)

The 20 squares nearest home, as the world would make them (warm and ordinary near home):

![The islands nearest home](gameplay-loop-2026-11-23/near-home.png)

The whole world, a dot an island coloured by its biome (north up; home white; the cold north, the strange far west
and east):

![The world's islands](gameplay-loop-2026-11-23/world.png)
 Known faults: summits still show faint radial creases; the island grids are coarse
for big islands (2 to 14 m a cell); landings are counted generously on low islands.

**Not yet:** feeding the Unity side. `IslandPlan` and the raising (`Land/Raising`) know four kinds. The bridge is
small: an `IslandPlan` that answers `Height` from an `IslandShape`, the ground's colours from the biome's eight
grounds, plants from its growth list. The village and the home island stay hand-made.

## 10. What to build next (proposed order)

1. **The goals face in play:** a deed sink (the land module reports Got/Gave/Reached), a board carved by the
   village fire, the journal held in a hand (no words on the screen: tokens and pictures), cowries as loose things and a chest in the village. *Needs Unity.*
2. **Fishing on a line** (core first: the fish's pull and the line's tension as a plan; the shoals already exist).
3. **The island maker behind IslandPlan** for squares away from home, so the strange islands can be sailed to.
4. **Charting's Sighted and Charted deeds** (the far field already knows when an island is seen).
5. **Stalls at a second village** (the forest island has none; a new people on a Palm isle near home).
6. **Archipelagos** as a layout to try (census first).
7. **D27's answer**, then creatures.
8. **Diving and wrecks.**

## 11. Sites: a reason for every island (added 2026-11-23, D28)

The user's follow-up: every island needs a reason to exist. Each island now gets **sites** in three tiers (minor 1
point, major 4, great 12), placed on the ground each needs, by rules in D28: at most one great site, majors by size
(1 to 3), 5 to 10 minors (3 to 5 on a barren island), and a **draw** that is a real discovery.

Over today's 518 squares (`census 1`): 56 tiny, 208 small, 199 medium and 55 large islands; 128 barren, 219
outposts, 171 destinations; 14.3 points, 6.3 minor and 1.0 major sites an island; **no island breaks a rule**. The
great sites: a city with a port 28, a ship graveyard 24, the great library 21, a half-drowned city 20, a great tower
18, a giant castle 13, a temple complex 11, a cave network 10, the cliff city of the birds 8, then the rarer
biome-only ones.

Gold rings are great sites (drawn at their footprint), orange squares major, white dots minor. The full lists, room
counts and parts are in `sites-biomes.txt` and `sites-near.txt` beside this file.

![Sites on one island of each biome](gameplay-loop-2026-11-23/sites-biomes.png)

![Sites on the islands nearest home](gameplay-loop-2026-11-23/sites-near.png)

More site ideas, not in yet: a smugglers' cove (a cave with a hidden landing), a signal tower chain across
islands, a giant's chessboard, a seed vault, a sunken lighthouse, a beached sea creature, an old observatory with a
working orrery, a hanging bridge between twin peaks, a pirate's treasure hoard (a raise ask's target), a mapmakers'
guild, a festival ground that fills on fixed days. Rules to try next: no two great sites of one kind in a region;
the great site shapes the ground (a city levels its land, a castle sits on a crag); sites feed the asks (a village
offers a board, a library sells charts, a lighthouse is a beacon to keep lit).

## 12. Great sites over the world, five cities, and ground shaped for its site (added 2026-11-23, D29)

The user's follow-up: no great sites on neighbouring islands; five great cities spread evenly, with people
travelling between them; great sites shaping their islands; and caves that meet the height map with no gap.

**Over the world** (`census 1`): 5 cities and 77 other great sites, none in neighbouring squares, the nearest two
12 km apart and the median 13 km; 82 destinations, 271 outposts, 165 barren. The cities on seed 1: a Pine fells
island 25 km from home, a Thorn scrub ridge and a Mangrove shelf 60 to 70 km south, a Smoking cone 89 km east and a
Sleeping giant 118 km west (a city on the giant's back). Six lanes join them, 51 to 105 km long, 13 traders between
them, each round trip about a game day.

White rings are the cities, gold rings the other great sites, blue lines the sea lanes, red dots traders at time 0
(the lane off the left edge comes back on the right: the world wraps):

![The world's great sites, cities and lanes](gameplay-loop-2026-11-23/world-sites.png)

The five city islands, each levelled in terraces round its city (gold ring) with a harbour dredged off its landing
(lists in `cities.txt`):

![The five great cities](gameplay-loop-2026-11-23/cities.png)

**Caves.** A cave network's mouth on a 2 m ground grid: the cut cells (black), the collar (gold) along the grid's
own edges, its corners (orange) the vertices the cave mesh shares with the ground:

![A cave mouth cut from the ground grid](gameplay-loop-2026-11-23/mouth.png)

How the seam is made watertight, and why it stays so: the ground mesh is quads on a grid and simply leaves the cut
cells out; its open edges are then exactly the cut's outline, and `CaveMouth` walks that outline as one loop of grid
corners (cells that touch only at a corner are filled first, so the loop never pinches). The cave mesh's first row
of quads joins those same corners, at the heights the ground gives them, to a ring inside the hill. So every edge
of the hole is used by one ground quad and one cave quad: no gap, nothing to fill, no T-joins
(`WorldSitesTests.ACaveMouthLeavesNoGap` builds the ground's edges and checks it). Two rules keep it so in play: the
hole and the cave appear together on the near ground grid only (the far grids keep the ground whole), and the cave
takes its rim from the ground's vertices rather than sampling the height again. Inside, rooms and passages are
their own meshes hung from the throat; a cave network's 2 to 4 mouths are its ways in, one of them often a sea
mouth.

**Next:** lanes that go round islands and reefs; traders that stop at islands on the way and carry real goods
(a stall that moves, D25); asks that send you along a lane; the cities' own asks and news; the cave's inside as a
graph of rooms from the site's room and level counts.

## 13. Islands shaped by their people, a pastoral island, and every size (added 2026-11-23, D30)

The user's follow-up: keep the giant city; streets, ramps and paths; reshaping that feels organic, "like someone
worked hard to cut this island into a place where cities can be"; a pastoral island of rolling grass hills and
farmland; a wide variety of sizes.

**Ways.** Each is found by the cheapest route over the ground, where any grade steeper than the way allows costs
hard and every turn costs, so ways wind up hills in long switchback legs; then they are rounded into curves, graded,
and cut in or banked up (banks wider for deeper cuts). Where the grade can't be kept within a 3 m cut, the way
climbs as steps. The first try made "micro-switchbacks", 9 m legs alternating direction that only averaged a legal
grade and vanished when the line was smoothed; the turning cost fixed it (a ramp up a 1-in-2 cone: 255 m mostly
steps before, 430 m of ramp after).

Close up, at about 1.2 m a pixel with contours every 2 m: (1) the city on the sleeping giant's back, (2) the city on
the salt pans, (3) a castle on its crag with its ramp along the flank, (4) a market town in its clearing among
hedged fields, (5) a farmstead's fields on the thorn scrub, (6) a great tower's path climbing a mesa by stairs:

![Great sites close up](gameplay-loop-2026-11-23/closeup.png)

**The pastoral island.** Ten Green downs islands, small to huge, with farmsteads, windmills, market towns and their
fields (lists in `downs.txt`):

![Green downs](gameplay-loop-2026-11-23/downs.png)

**Sizes.** Three islands of each size, from islets to huge, at one scale (8 m a pixel; the bar is 500 m):

![Islands of every size at one scale](gameplay-loop-2026-11-23/lineup.png)

Over the world on seed 1: 70 islets, 161 small, 180 medium, 74 large and 33 huge islands, land from 0.13 ha to
240 ha (median 8 ha); 85 destinations, 248 outposts, 185 barren islands; no island breaking a site rule, no great
sites in neighbouring squares. The five cities: the sleeping giant (95 km west), the salt pans (59 km), a whalefall
island (40 km), a huge smoking cone (51 km) and a whalefall crescent (89 km), joined by six lanes.

**Known:** the Risen reef biome takes 148 of 518 islands (its warmth, wetness and middling strangeness fit most of
the sea); a castle's approach can still cut a short trench through its crag's rim; a tower on a mesa climbs mostly
by stairs.

## 14. Biomes balanced, and the world as a chart (added 2026-11-23, D31, D32)

**Balanced biomes.** The biome of a square is now drawn by weight (its climate fit to the 12th power, times a
balance worked out for the world so each biome holds its share). On seed 1 every biome holds 17 to 36 islands
(Risen reef held 148 before); palm isles, pine fells and green downs most, the geode, glass dunes and the sleeping
giant fewest; the nearest green downs 12 km from home.

**The chart.** `atlas` renders all 521 islands in 47 s into 11 picture sheets and a line of data an island; the
page in `tools/atlas/` pans, zooms and wraps east to west, shows great sites, the five cities, their sea lanes and
traders moving with a day slider, and a card for each island with its draw and every site.

## 15. A trail to a view: the gorge, the falls and the rope bridge (added 2026-11-23, D35)

The user's example, built: a trail winds through the jungle to a cliff edge, walks the gorge's rim, crosses a rope
bridge, and from the bridge the falls come down from above you to the river twice as far below. On the left of each
row, from above (trail cream, bridge brown, falls white, your eye on the bridge gold, where the trail reaches the
rim orange); on the right, the gorge cut along the river with the two lines of sight from the bridge:

![Three gorges](gameplay-loop-2026-11-23/gorge.png)

## 16. Views: sights, the places to see them from, and the ways to reach them (added 2026-11-23, D36 proposed)

The user: the bridge is one example. Make more views that inspire, themed by biome (and strange on the strange
islands); not every one on a trail; some found in the jungle, often seen first from far off; and views that show you
something else: you cross the bridge and look down on a cave, you reach the summit and see a canyon in the distance.

### The model: a sight, a vantage, an approach, a tell

- **A sight** is a thing worth seeing: a falls, a sea arch, a crater lake, a glowing river. Most are minor sites
  (their kind is `Wonder`); the biggest are majors (the gorge). Each says what ground it needs, how big it is, from
  how far it can be seen, and *when* it shows (always; at dusk, at night, at low water, at noon, at a set hour, with
  the wind from one quarter: all from the clock, the tide and the weather, never a roll: D2).
- **A vantage** is a place to see from: a summit, a rim, a bridge, a ledge, a headland, a climbed tree, a built tower,
  a cave's mouth looking out, or the deck. The maker finds it by line of sight over the island's ground (as the
  bridge's falls are found today): the sight in view, big enough in the eye to matter (a few degrees at least), and
  framed (in front of you as you arrive).
- **An approach** is how a crew gets there: a **trail** (made, worn, maybe marked), a **track** (faint: a goat path,
  a stream bed, a ridge you follow), or **wild** (no way at all: you push through the forest toward it).
- **A tell** is what gives a sight away from further than you can see it: the falls' roar, a mist plume over the
  trees, birds wheeling, steam, a glow at night, a smell, a drum-boom in a swell. A tell is how a wild sight is found
  fairly (D2: every hidden thing has a sign the player can learn to read).

### The rules that make discovery

1. **The island's lure has a trail;** the other sights are about a third trails, a third tracks, a third wild.
2. **Nothing is found by luck alone:** every wild sight is seen from a vantage a crew can reach, from the sea, or
   has a tell that reaches a trail or a beach.
3. **Every vantage shows something you can't reach yet:** the bridge looks down on a cave mouth in the gorge's wall
   with no way to it; the summit shows a canyon on the next island. A view is a promise.
4. **Hide, then show:** a trail's last stretch keeps its sight out of view (the forest, a ridge, a bend) until the
   vantage, and then the whole thing at once. The maker checks it: the sight unseen from the trail until its last
   30 m or so, then in full view.
5. **Views chain across the sea:** what a summit sees on other islands goes on the chart as a mark (seen, not
   visited), which is a reason to sail there (charting, section 5).
6. **The views are fixed by the seed:** the same world shows the same falls from the same rock at the same hour.

How it pays: a sight seen goes in the journal; looking from a vantage charts what it sees (D7: *look* is already an
action, so no new button); asks can name a view (a painter wants to hear of the glowing river; a mapmaker pays for
bearings taken from the summit cairn).

### Sights, biome by biome

Each line: the sight, from where you see it, and its tell. The strange islands get stranger ones.

**Palm isle** (ordinary)
- A sea arch at the island's point, the surf through it; from the headland, or from the boat through it.
- The lagoon from the ridge: the reef's rings of colour, white surf, turquoise, deep blue; from the summit.
- A wreck under clear water, seen whole from the cliff above it; the tell is its mast just out at low water.
- The green flash at sunset from the west point (dusk, clear sky).

**Green downs** (ordinary)
- A giant figure cut in the chalk, whole only from the sea or the facing hill (already a minor site).
- A sunken lane: a path worn deep, the trees meeting overhead, that opens all at once on a chalk cliff.
- A ring fort's banks from the beacon hill, the fields' patchwork round it.
- A lone tree on the skyline: the island's mark from the sea.

**Cloud jungle**
- The gorge, the falls and the rope bridge (D35).
- From the bridge, a cave mouth in the gorge's wall with no way down (wild; rule 3).
- A stair of falls: pool after pool down a slope; the tell is the roar.
- A temple swallowed by a fig tree, seen from above out of the canopy (from a climbed tree).
- Above the clouds at dawn: from the summit the forest is under a white sea and only other peaks stand out.
- A sinkhole with light falling into it at noon; the tell is the birds coming out at dusk.

**Thorn scrub**
- The one spring: a green dot in the red, from the ridge; the tell is goats and birds going there.
- A dry falls: a cliff a waterfall left long ago, its pool now sand.
- Wind-carved pillars at dusk, their shadows long.
- A stone window: a hole in the ridge that frames the sea.

**Mangrove maze**
- A hidden lagoon at the end of a channel that opens only at high water (a set hour).
- From the one tall tree, the whole maze as a map (a vantage that charts).
- A tree full of herons, white against the green; the tell is their noise.
- Trees that blink together at night (fireflies).

**Pine fells**
- A tarn that mirrors the peak, on a still morning.
- A knife-edge ridge walk with a drop on both sides.
- A fire lookout tower over the forest (a built vantage).
- A fjord seen from its rim, the sea far below.

**Wind moor**
- A stone avenue that lines up with the midsummer sunset (a set day and hour).
- A tor with a rocking stone at its top.
- A sunken causeway through the bog, seen when the water is low.
- A sea stack of puffins, from the cliff edge; the tell is the birds over the water.

**Ice-bound skerry**
- The ice wall at the world's edge, from the summit.
- A blue ice cave.
- A glacier front that calves at set times; the tell is a thunder crack heard at sea.
- A ship frozen in the ice; the aurora at night.

**Smoking cone**
- The crater from its rim: steam, yellow sulphur, a glowing floor at night.
- A crater lake of milky turquoise.
- A lava tube's mouth, its roof fallen in to make skylights.
- The plume: seen from three crossings away (the tell that is a sight).

**Organ pipes**
- Hexagon columns stepping down into the sea like a stair.
- A sea cave of columns that booms in the swell; heard before seen.
- A falls over a column cliff.
- A column stair up to the summit.

**Singing bamboo**
- A bamboo tunnel that opens on a cliff over the sea.
- A grove that sounds a chord when the wind is from one quarter.
- A moon-viewing platform over a still pond (night).

**Mushroom wood**
- A ring of caps seen from a high cap.
- Spore clouds drifting at dawn, lit gold.
- A fallen cap that bridges a ravine (a natural bridge).
- A hollow stem you climb up inside to a lookout.

**Salt pans**
- The pink lake from the crystal ridge.
- A mirror flat after rain or at high water: the sky below you.
- Salt pillars, white figures on the flat.
- A salt cave of crystal.

**Whalefall**
- An avenue of rib arches.
- A skull with a cave inside it: you look out of its eye socket.
- A spine ridge walk to the head.
- A blowhole that sounds like a whale.

**Glass dunes**
- A glass tree made by lightning (a minor site already).
- A lens dune that focuses the noon sun to one bright point.
- A mirror valley: the sky below you.
- The dunes at sunset glowing green; dunes that sing when you slide down them.

**Lodestone red**
- A boulder held in the air by the lodestone.
- Iron spires that draw lightning in a storm (a view and a warning).
- A red canyon whose stream runs rust.
- A ring of needle stones all pointing at the island's heart.

**Risen reef**
- The blue hole from the cliff: a dark circle in white water.
- A row of blowholes firing one after another.
- Fossil coral arches; a giant clam's fossil shell as an amphitheatre.

**Geode isle**
- Inside the geode: crystal all round, and at noon light through the crack.
- The crack itself as a canyon to walk through.
- Crystal spires on the rim.

**Sleeping giant** (as strange as it gets)
- Its eye opens at a set hour.
- Its breath: vents that steam in time, and the island rises and falls a little.
- From its shoulder, its hand on the sea floor under clear water.
- The spine walk to the head.

**Ash garden**
- Warm terraced pools stepping down a slope.
- The flower slopes in bands of colour from the ridge.
- A geyser on a clock: it goes up at a known interval (the perfect D2 sight: learn it, time your arrival).

**Lantern moss**
- A river that glows at night, seen from the ridge.
- A cave whose ceiling is a sky of glow-worms.
- The glowing ring on the summit: a seamark from the sea.
- A falls that runs upward (the strangest islands only).

**Bird mountain**
- The evening return: the sky goes dark with birds at dusk.
- A cliff of nests in tiers, from a ledge.
- A spire stack, and the white summit.

**Anywhere strange** (strangeness over 0.7): a hole straight through the island with waves seen far below it; a stair
up to nothing; a stone hand out of the hill; a second, upside-down island reflected in a lake that is not there.

### How it goes into the maker (no Unity)

- **V1: views from the ground as it is.** `SightType` entries beside `SiteTypes` (each a Wonder site with `seenKm`,
  `when`, `tell` and the vantage kinds it suits); `Views.Plan(shape, sites)` finds each sight's vantage by line of
  sight (`Gorge.Sees` generalised), picks the approach by the rules above, lays trails and tracks with `WayFinder`,
  and checks hide-then-show and "every vantage shows something you can't reach"; `ViewsTests` hold the rules; the
  island tool draws each island's sights and vantages with their sight lines, and the chart's card lists them.
**V1 built (2026-11-23, the user: "Step 1 now"):** `Sights.cs` (the catalogue: 95 sights, at least three a biome, a
few for any ordinary island and five for the strangest) and `Views.cs` (the planner), run by `IslandMaker.Shape` after
the ways, so every settled island has `plan.views`. What it does, and what it found:

- **The forest hides things.** Wooded ground (a biome's `canopy`: the jungle's 25 m, the pines' 18 m, the palms' 12 m)
  stands in every line of sight beyond a clearing of 12 m round the eye and the sight, but not on cliffs. So in the
  jungle a sight is found by its tell or from a summit, a cliff edge or a climbed tree (whose eye is put above the
  canopy), which is the discovery the user asked for.
- **Flat sights are seen from above** (a lagoon, a pink lake, a ring fort, a blue hole): the eye must look down on
  them by at least 3 in 100. The horizon (the green flash, the aurora, a sea of cloud) is a sight seen level from a
  summit or headland that faces it.
- **Out of reach** means no way goes to it: from a ridge the ring fort 130 m off, which no path reaches; an island's
  own sites with no path count too (the ruin seen from the summit). Where nothing is, a cave mouth is put in a cliff in
  view. Islets are spared: what their summit shows is the next island.
- **Across the sea:** the chart lists, for each island, the sights on other islands its summit can see (a plume 40 km
  off, a lone tree 5 km, a lagoon's colours 7 km), within the curve of a 2,000 km world.
- **The rope bridge looks down on a cave** in the gorge's wall below it, with no way down (the user's example).

Over 176 islands (seed 1; `islands views 1 counts 176`): 2.6 sights an island (an islet 1.2, a small island 2.2, a
medium 3.1, a large 3.8); 55% reached by a trail, 14% by a track, 31% wild; 87% of the vantages a way reaches show
something out of reach; 5 islands where none does. A trail's sight is in view along about a third to three fifths of
the trail before its last 40 m (the median, by world), and nearly half of trails hide it for three quarters of the
way. Nine of them, from above (green a trail, gold a track, red wild; the lookouts white, the lines of sight gold):

![Views on nine islands](gameplay-loop-2026-11-23/views.png)

**Mock-ups of the intent (2026-11-23):** the chart's ringed islands open with pictures of what a crew would see
from the lookout: the island's own ground and forest, the sea and the sky at the sight's hour, the sight sketched in
(a falls, a plume, stacks, a tree, an arch, a cave mouth, a lake's colour, a glow). `islands spectacle 1 <folder>` draws
a set; `Spectacle.cs` is a guide to the intent, not the game's picture.

- **V2: sights that shape the ground:** the arch, the sinkhole, the crater, the stair of falls, the terraced pools, the
  stone window, as earthworks.
- **V3: the tells and the timed sights** as data for the game (where the sound, the plume or the glow is, and when).
- **V4, in Unity:** drawing them (I01's raising steps, props and effects).

## 17. The loop played: a crew on the chart, by hand and by the computer (added 2026-11-24, P6 and E1)

The user chose to prototype the loop outside Unity (A) and a crew played by the computer (E). Both run one set of rules
(`tools/loop/rules.js`) on the island maker's world; the page is at the chart's side, the numbers come from
`node tools/loop/bot.mjs --hours 60 --crews 8`. The crew is greedy and simple: its numbers say what the rules allow, not
what a good player would do, so read them as the shape of the pacing, not its last word.

**The finding that changes the most: the two clocks.** A game day is 20 minutes of play, and boats move at their real
speeds, so a 6 km raft crossing to the forest island takes about an hour of play: three game days. The goals module
(D25) was written as if a day were 24 real hours: its deadlines (`Stall.Day` = 86,400 s), a ferry's "be quick", fish
that spoil "in a day" and the race "by sundown" all assume the clock and the boats agree. In play, "we feast tomorrow"
is 20 minutes away and fish spoil on the way home. Every time-bound ask needs its deadline in minutes of play, and
"tomorrow" in the asks' words needs another meaning, or the world's day needs to be longer. That is the user's call.

What eight crews did in 60 hours of play each (seed 1):

- **Sailing is the game: 90% of the time.** Islands near home are 5 to 9 km apart: 45 to 90 minutes a crossing by raft,
  30 to 60 by canoe. Everything else (gathering, fishing, climbing, views, trade) is 10%.
- **The canoe comes after about 8 hours of play** (all eight crews, 4.7 to 9.1 h), most of it hauling timber and resin
  from the forest island, a log at a time.
- **The ship came to one crew in eight, after 35 hours.** The others had the coins (4 to 7 gold, the ship is 6) but not
  the city's standing: the nearest great city is 22 km from home, the last 18 km open water, two to three hours by
  canoe, and on that crossing a storm comes over most times (crews were caught 2 to 27 times in 60 hours). The city
  is the wall.
- **Pay: 1 to 4 silver an hour of play.** By kind, a feast's fish (caught at the village, 8 minutes) pays about 240
  bronze an hour; carrying and fetching, paid at 6 bronze a km, pay 13 to 19 an hour, because a km by raft is 10 minutes.
  Pay by the km rewards fast boats twelve times over the raft; pay by the hour would not.
- **Exploring is slow.** Crews sight 20 to 50 islands and land on 6 to 11 in 60 hours.

What it suggests (each a dial or a decision, none taken):

1. **Decide the asks' clock** (the finding above): minutes of play, or a longer world day.
2. **Pay by the time an ask takes for the boat it needs**, not by the km, so the raft's first hours pay their way.
3. **Bring the city closer, or the crossing shorter**: a lane of islands toward it, a trader that tows a canoe, or the
   ship commissioned from the village with the city's goods.
4. **Fewer storms on the main crossings**, or signs long enough to turn back: a storm every half hour of play over a
   patch meets most crossings over an hour.
5. **Slow fish and fast feasts don't mix**: give the village's own asks room to be short and the far ones room to be
   long.

The page lets the user feel each of these by hand: take a parcel to the next island and watch the hour go.

## 18. What makes an island alive: plants in layers, stone underfoot, hunters and prey (added 2026-11-24, D37 proposed)

The user: define each biome's flora as plants that grow together, high and low; its geology (sand, boulders, flaky
rock, salt, jagged rock, smooth river stones); and its animals as predators and prey, with creatures of myth
(griffins, unicorns, dinosaurs) on the strange islands. Built as the island maker's catalogue (`Natures.cs`) and a
field guide page (`islands nature`, `tools/nature/`), with a cross-section of each biome from the sea to the summit.

- **Plants in layers**, each naming the plants it grows with: the palm isle's coconut palms and breadfruit over
  pandanus, bird's-nest fern and tall grass, with beach morning glory and sea grape on the sand; the pine fells' scots
  pine and spruce over birch and juniper, blaeberry, moss and lichen; the cloud jungle's emergent kapok and strangler
  fig over tree ferns and lianas, heliconia, orchids and moss; the mushroom wood's giant caps over puffballs and shelf
  fungus, on glowing moss.
- **Stone and sand** by where it lies and how it breaks: the palm isle's white coral sand and sharp coral rubble,
  black lava boulders and smooth basalt pebbles; the downs' shingle, flaky chalk, knife-edged flint and sarsen
  stones; the cone's black sand, ropy lava, ankle-breaking clinker, floating pumice and stinking sulphur crust; the
  salt pans' crunching crust, salt pillars and clear gypsum blades; the whalefall's bone sand and rib arches.
- **Animals by role**, every hunter with its prey and a sign: the jaguar (the monkeys go silent), the caiman (eyes at
  the waterline, red in a torch), the wolf (howls at dusk), the brown bear (claw-scored trees, overturned stones), the
  saltwater crocodile (a slide mark and rings on still water), the polar bear (the seals all slipping into the sea).
- **Island size decides who lives there**: on an islet, birds, fish and crabs; a large animal (elk, jaguar, tapir)
  needs a medium island; a huge one (brown bear, polar bear, orca's sea lions' island) a large one; a hunter stays only
  where its prey is.
- **Myths on the strange islands**: raptor packs and long-necked grazers in jungle islands far out (strangeness 0.5),
  the griffin on lodestone islands, the unicorn in lantern moss woods, the roc on bird mountains, the phoenix on ash
  gardens and cones, the salt wyrm, the glass serpent, the crystal drake, the frost giant, the ghost whale, the
  black dog of the moors, the qilin in the bamboo, walking caps in the mushroom wood.

Into play (tasks K18 to K21): plants by layer (with I09), stone as rocks and textures (with I08), animals from birds
and shore life first to hunters with their signs, and the user's word on the proposal and the myths.

## 19. The pace, tuned (added 2026-11-24, K17)

The user chose to try the pace recommendations (K17, issue #241) in the prototype. `tools/loop/rules.js` has two
presets, `Paces.today` and `Paces.tuned` (`usePace`); the page plays either, tuned by default; `bot.mjs --tuned`.

Tuned: the raft at 2.2 m/s with its woven sail, an outrigger canoe under sail at 3.5, the ship at 4.8 (her 9.4 knots,
B283); the autopilot peg holds her on a clear crossing and the crossing plays three times faster (a storm met plays in
full); asks pay 1 bronze a minute the slowest boat able takes; fish keep 90 minutes of play; storms every 45 minutes
over a patch, 15 minutes of signs, none within 3 km of the line home to the nearest city; the ship built at home (5
gold, 8 timber, 4 resin, 2 sails); the canoe 2 timber, 2 resin, 3 silver.

Eight crews, 20 hours of play (seed 1): the canoe after a median 1.9 hours (8 hours as today), the ship after 6.8 for
all eight (none in 20 hours as today), a paid ask about every 25 minutes (50), sailing 72% of the time (89%), almost
no crew caught by a storm. Still open: coins pile up after the ship with nothing to spend them on (the village's
projects, section 21, are to be that sink); asks could come oftener; and the peg's speed-up is a choice for the game
itself, not only a dial (the world's clock runs on while the crew rests on a clear crossing).

## 20. Every hand aboard: co-op on one boat (added 2026-11-24, C1)

Does each of two to four friends have something that matters on a crossing? A 40-minute crossing, seed 1
(`node tools/coop/coop.mjs`); "engaged" is working a task, or standing the helm or the lookout:

- **Fair weather leaves passengers.** The raft with three or four aboard: the least busy player is engaged 8 to 16%
  of the time; with two, 34%. The canoe with four: 18%.
- **Weather calls for hands.** A fresh wind keeps three busy on the canoe (the least 71%); a storm needs three or four
  on any boat: one or two lose 65 to 85% of their way to it, four almost none.
- **The ship is a crew's boat.** One or two can't keep her wheel, three sails and pump answered even in fair weather
  (12 of 36 asks undone by one); four can. Hired hands (G05) or friends.
- **Acting together is rare.** Two stations at once only where the rules make it: the canoe's gusts (ease the sheet
  while someone leans out on the outrigger) give 18 to 22 such moments an hour in a fresh wind; elsewhere 0 to 3.

What it suggests:

1. **Things worth doing for idle hands in fair weather**, each feeding the loop: a line out (fish for the feast and the
   purse), the lookout (sightings and storm signs earlier; with D36, views from the sea), charting the coast as it
   passes (exploration 3), mending and making (a sail, a rope, a spear), cooking the catch (provisions, exploration 7).
2. **More two-person deeds**, made so by the boat, never by a rule: reefing (one at the halyard, one at the sheet),
   raising the anchor and the sail, landing through surf (helm and lead line), hauling a big fish (one on the line, one
   with the gaff), pulling a mate back aboard, rowing the ship in a calm.
3. **The boat suits the crew**: the raft for one or two, the canoe for two or three, the ship for four or a hired crew,
   and the weather to pick by: a solo player stays near home in fair weather, a full crew can take on a storm.

## 21. Hunters, the village's projects, and food and water (added 2026-11-24, P6 extras)

The user's next explorations, built into the loop prototype behind one switch (`useExtras`, `bot.mjs --extras`, the
page's "hunters, village projects, food and water", on by default):

- **Hunters on the islands** (D37, D27): each island's own dangerous hunters from the field guide (large and huge
  ones, wolves, raptors, crocodiles, venomous snakes and myths; foxes, eagles and otters are no danger to people),
  their signs shown on landing, their waking hours (by day, at dawn and dusk, by night, at all hours). Going ashore to
  gather, climb, see a view or hunt while one is awake: a torch drives it off (a myth wants a spear too); two or more
  with a spear stand it off; alone with neither, it mauls you, what you carried is lost and you are slow for half an
  hour. Or wait in the boat until it sleeps. Torches (3 bronze) and spears (15) at any village.
- **The village's projects**, built while you sail: a lookout tower (every island within 25 km on the chart), a
  smokehouse (salted fish keeps), a sail loft (sails from half the flax, the canoe a tenth faster), a market (two more
  asks on the home board, a fifth more for goods sold at home), a calm shrine (no storm within 20 km of home), a
  dredged quay (the ship alongside at home). 60 to 300 bronze and timber, resin or flax each.
- **Food and water at sea**: a jar of water an hour and a ration every two hours for each of the crew (the raft one,
  the canoe two, the ship four); short of either, the crew is weak (slower at sea and ashore) until fed and watered at
  a village or a stream. Water jars fill free at any island with water; rations from villages.

Eight crews, tuned pace, extras on (`node tools/loop/bot.mjs --hours 40 --crews 8 --tuned --extras`):

- **The projects are a sink, but a short one.** Seven crews in eight build all six between hours 9 and 17 of play;
  by hour 40 they hold 65 to 70 gold again with nothing left to buy.
- **Provisions cost time, not danger.** Fishing and buying for the next crossing take 16% of the time (from 4%); the
  canoe comes at 3.7 hours (from 1.9), the ship at 8.4 (from 6.8); crews ran short on a crossing 0 to 2 times in 40
  hours.
- **Nobody met a hunter.** The island-size rule (D37) keeps the home waters safe: no island within 24 km of home is
  big enough for a dangerous hunter; the first bear and wolves are on the pine fells 24 to 27 km north. And the asks
  never send a crew past about 10 km: a village asks about its six nearest islands. Scripted on Kek (24.5 km out,
  wolves at dusk, a bear by day), the rules do what they should: without fire by day the bear mauls the crew and the
  cargo is lost; with a torch it backs off; at night both sleep.
- **Free goods must never be sellable**: the first run found a crew filling free water jars and selling them forever.

What it suggests:

1. **Something must pull crews outward**: asks about farther islands as a crew's standing grows (the city's board,
   the far villages), the song's verses (S02), charting's rewards for islands no one has drawn, and the views and
   gorges of the bigger islands out where the hunters are. The home waters safe and the farther seas dangerous is a
   good shape; the game needs reasons to cross the line.
2. **Lasting things to spend on**: more projects in tiers (each one opening the next), a second boat, a crew to hire
   (G05), trade goods for the cities, offerings, and coins that can be lost (a purse strewn when washed up, G02).
3. **Storm signs are on the horizon 40% of the time** with the tuned storms (every 45 minutes over a 12 km patch,
   signs 15 minutes): fine for the sailing, but they should read as a sky to judge, not a list of bearings.
