# Refining the backlog with prototypes (started 2026-11-24)

The user, 2026-11-24: "Look through the backlog in gh. Let's set a goal to refine all of the items in the backlog with
prototypes and record the outcome in the issue." Tracked in GitHub by the issue named in `docs/backlog/issues.json` as
`refine-goal` (see below). Each design or gameplay item is refined by a family of prototypes outside Unity; when a
family's prototype answers an item, the outcome goes on that item's issue as a comment (what was tried, what it showed,
what it suggests), and the item's row here is ticked. Items a prototype has nothing to add to are listed at the end with why.

## The families, in order

### F1. The loop, coins and people

How: tools/loop (P6, E1): the playable loop and the computer crews; extend with what pulls crews outward, lasting sinks, traders, people, the story.

- [x] #241
- [x] #226
- [x] #225
- [x] #218
- [x] #215
- [x] #216
- [x] #217
- [x] #222
- [x] #219
- [x] #220
- [x] #212
- [x] #126
- [x] #105
- [x] #99

### F2. Every hand aboard

How: tools/coop (C1): the crossing second by second; extend with the ship's stations, hired hands, two-person deeds.

- [x] #223
- [x] #63
- [x] #60
- [x] #61
- [x] #59
- [x] #78

### F3. Finding your way

How: new: a navigation prototype (your own chart drifting from the truth, the sun and stars, landmarks, the swell, fog by sound).

- [x] #228
- [x] #133
- [x] #130
- [x] #129
- [x] #131
- [x] #40
- [x] #41
- [x] #39
- [x] #37
- [x] #207

### F4. Dangers and chance

How: new: a hazard toy (chance moments seen while undecided, rogue waves, whirlpools, lightning, a parting line, the sandstorm, the ice) on the loop's crossings.

- [x] #107
- [x] #108
- [x] #109
- [x] #110
- [x] #111
- [x] #104
- [x] #103
- [x] #87
- [x] #84

### F5. Combat

How: new: a combat toy (held weapons, knocked down, ramming, the harpoon gun, raiders' waters, cannons) on the co-op crossing.

- [x] #114
- [x] #115
- [x] #116
- [x] #118
- [x] #119
- [x] #120
- [x] #121
- [x] #79

### F6. The islands and the world

How: the island generator's pages (the chart, the field guide, the views and gorge mock-ups); extend with interiors, archipelagos, the volcano, the edges.

- [x] #243
- [x] #230
- [x] #233
- [x] #232
- [x] #231
- [x] #211
- [x] #210
- [x] #209
- [x] #206
- [x] #205
- [x] #199
- [x] #98
- [x] #97
- [x] #83
- [x] #86
- [x] #95
- [x] #94
- [x] #246
- [x] #245
- [x] #244
- [x] #203
- [x] #202
- [x] #201
- [x] #234

### F7. The game around it

How: mock-ups of the start screen and a world per save, the player's own figure; the updater and quality settings need none.

- [x] #149
- [x] #145

## No prototype needed

Engineering items: their specs and checks refine them. Each keeps its issue as it is.

- the far view, the sea and the sky's look (refined by the horizon set, the golden views and the bench): #4, #5, #6, #8, #9, #11, #12, #14, #15, #16, #19, #20, #21, #22, #23, #25, #26, #27, #30, #31, #32, #33, #35, #36, #43, #44, #45, #46, #47, #48, #194, #235
- the boat in water and weather (prototyped already on the design branch's sea core, research_notes/sea-core; refined by its study): #66, #67, #68, #69, #70, #71, #73, #74, #236, #237
- the ship built and walked (specs from the user's own play of her): #56, #57, #77, #195, #196
- tools, checks and how we work: #153, #154, #155, #156, #158, #159, #160, #164, #165, #167, #168, #169, #170, #173, #174, #193, #240
- playing together over the network: #89, #90, #91, #137, #138, #139, #141
- the shell and builds: #146, #148
- generated islands in play, engineering found by I07: #238, #239

## Outcomes (2026-11-24)

Every item above has a comment on its issue with what was tried, what it showed and what it suggests.

- **F1, the loop** (`tools/loop`, `--outward`, `story.mjs`): far deliveries and the old songs, offered only to the ship, take crews from 7 islands to 32 (out to 97 km) at the same income, if they pay about four times a local ask's rate per minute. The canoe meets a storm on almost every crossing past home's calm, so the far sea is the ship's. Selling goods is 1 to 2% of income; asks are the economy. No settlement lies within 21.8 km of home, so the raft has one board (G04 is needed early). The world holds about 6,600 people; home 41. Moving the village takes three ship trips, 57 to 270 minutes of play.
- **F2, every hand aboard** (`tools/coop`, `coop.mjs ship`): two hired hands who pump and row take a two-player ship through a storm with 2% of her speed lost (81% without). A wheel that holds frees the helmsman in fair weather. "Two to a sheet" makes even four players lose 19% in a storm. The crow's nest sees land 4.4 km further.
- **F3, finding your way** (`tools/nav`, `docs/studies/navigation-2026-11-24.md`): heading aids order none, swell, sky or compass, and what is left is mostly from guessing the speed; on the 600 km world no land is in sight on 27% of the sea, against 7% on the 2,000 km world. The game's surf in fog is 35 to 50 dB too quiet; the dock's bell steers from 430 m.
- **F4, dangers and chance** (`tools/hazard`, `docs/studies/hazards-2026-11-24.md`): about 6 chance moments an hour, none ending a voyage in 2,700 crew-hours; readers ready for 91 to 100% of fixed dangers. Lightning's glow is too frequent under a storm; merge the freak wave into the rogue wave.
- **F5, combat** (`tools/fight`, `docs/studies/combat-2026-11-24.md`): alone, the first knockdown ends a fight; two are never beaten if helping up takes about 2 s. Reading the signs never ended worse than fighting. The harpoon gun answers creatures and raider canoes; cannons add little with four aboard.
- **F6, the islands**: 967 sights on 400 islands (2.4 an island), half of trails hide their sight three quarters of the way; the seascapes already make archipelagos; a volcano's plume is seen 113 km off, a village's smoke 30 km (21 km on the 600 km world).
- **F7**: a world per save needs its seed checked by the loop's rules and the computer crew before it is offered.

The questions for the user from every group are on their issues, and gathered on the goal's issue.

## The second pass (2026-11-24, after the user's "refine the entire backlog")

- **Ideas** (#175 to #191): each has a comment saying which prototype refines it and whether to fold it into a task
  (food and water, tides, the song, myths, villagers, the longship, charts, whales and weed lines), close it as covered
  (fog, the rogue wave, bushes and paths, caves, better boats) or groom it (tiring in the water, seasons, ropes).
  "Research" (#184) is unclear and asks what was meant.
- **Tasks opened since the plan** (#163, #227, #253 to #256): each has its outcome; the hand pump (#253) has the
  prototypes' numbers (a two-hand pump at about 24 L/s), the save and lockstep (#227) what the closed economy adds.
- **The user's decisions made into tasks** (`docs/backlog/tasks.json`, specs in `docs/backlog/`): K22 the closed economy in
  the core (#257), K23 home's sailcloth (#258), K24 far villages barter (#259), K25 treasure as a good (#260), K26 the
  cities' coins (#261), G06 hired crew with jobs, skill and orders (#262).
- **The engineering items** listed under "No prototype needed": each has its comment (why no prototype, the check that
  proves it, any gap in its spec).
- **Barter as a trade route** (#218): told of the barter villages, crews swap about 330 times in 40 hours but sail there
  to trade about once; each needs one good the markets want.
- **What the engineering pass found** (75 comments; #265 in the first list was a slip and is gone): done or superseded
  #238 to #240 (closed), #74 (folded into B41, can close), #66 to #71 (built on the core branches, waiting on #237), #139
  (a duplicate of #137), #153 (its block was a flake), #174 and #165 partly done; numbers with no value in #4, #9, #30,
  #33, #35, #137, #138, #148, #159, #164, #195; "done when" by eye alone in #14, #32, #36, #43, #45; specs out of date in
  #57, #70, #158, #160, #167, #236 and #89 (the world's size, #207); overlaps #8 and #9, #46 and #97, #45 and #4, #194 and #5;
  no spec yet for #15, #16, #19 (six wait on it), #20 to #23, #25 to #27, #44, #90, #91, #146, #155, #156, #168, #170,
  #173, #235. The backlog file and the issues have drifted apart (noted on #193).
