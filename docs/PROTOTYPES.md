# Prototypes

Paper first. Each prototype answers one question, cheaply, before anything is
built in Unity. Keep the questions apart: "is sailing fun", "is risk fun",
"is mapping fun" and "does the water feel real" are four questions.

| # | Prototype | Answers | Rules |
|---|---|---|---|
| P1 | Sailing board | Is working the wind fun, or a chore? Do boats feel different? | `paper/P1-sailing-board.md` |
| P2 | The crossing | Is "my boat isn't good enough" tension, or frustration? Do warning signs make hidden danger fair? | `paper/P2-crossing.md` |
| P3 | Charting | Is making a map fun as a main goal? | `paper/P3-charting.md` |
| P4 | Two web toys | Does the hull model feel right? (side view: buoyancy, tipping, water sloshing in the hull; top view: sailing with keel and drag) | skipped: U1 answers it in Unity |
| U1 | The sailing test | Is driving a boat fun? The water and boats for real | below; built but for the updater; its question waits on the M1 playtest |
| U2 | Building boats | Is building and changing a boat from parts fun? (D9) | below; lashing, mending and the raft from its parts built |
| U3 | Better boats | Does a new resource make a boat you can feel is better (and different)? | below; not started |
| P6 | The loop on the chart | Do asks and coins pull a crew out to sea, or feel like chores? Is the pace right from raft to canoe to ship? Is finding things from lookouts fun? (D25, D34, D36) | `tools/loop/` (a browser page on the generated world; below) |
| E1 | A computer crew | Pacing in numbers: coins an hour by ask kind, hours of play to the canoe and the ship, where the time goes (K09) | `tools/loop/bot.mjs` on P6's rules (below) |
| C1 | Every hand aboard | On one boat, does each of two to four friends have something that matters on a crossing, and how often must they act together? | `tools/coop/` (a crossing second by second; below) |
| N1 | Finding your way | How far off does a crew land holding a heading by nothing, the swell, two swells, the sun, the pole star or a compass? How often is no land in sight on a 600 or a 2,000 km world? How wrong is the chart it draws? In fog, what can it hear and steer by, and how much warning does a fog bank give? | `tools/nav/` (on the generated world; below) |
| H1 | Dangers and chance | Do warning signs give a crew that reads them time to act, and are chance moments rare, seen and never the whole loss? (D2, D23) | `tools/hazard/` (the loop's crossings with their dangers; below) |
| B1 | Combat | Does avoiding a danger stay the better answer, how long does a fight last, how do numbers aboard change it, how often does a crew wash up, does bailing save a holed boat, is the harpoon gun enough before cannons? (D24, D27) | `tools/fight/` (encounters second by second; below) |
| P5 | The village | Does coming home to a village that worked while you were away pull you back out? Are jobs without micromanaging enough to care about? (D6) | not written |

P1 to P3 need: hex paper (or squared paper), pencils, a few tokens, a screen
(a book standing up) for the chart holder, and the boat cards in
`paper/boats.md`. **No dice, no shuffled cards** (D2).

P2 and P3 chain: the chart you make in P3 is the one you sail with in P2.
That's the loop we most want to feel.

## What we write down after each play

- Time played, and whether anyone wanted to play again.
- The moment people leaned in, and the moment they checked out.
- Each rule that got argued about.
- What we'd change, as a list, and which change goes into the next play.

Write-ups go in `docs/playtests/` (one file per session, dated).

## U1: the sailing test

Started 2026-11-14, ahead of P1 and P2: the core of the game is water that
feels real and boats that feel good to drive with friends, and paper can't
answer how a boat *feels*. P4's question (does the hull model feel right)
moved here. The scene is `unity/Assets/Boat/Scenes/SailingTest.unity`
(**Boat > Build Sailing Test**); how to drive it is in `unity/docs/editor-driving.md`.

1. **The sea on a shared clock.** Done for one machine: `SeaWaves` is one
   function of position, time, seed and weather (wind sea plus a swell), the
   shader and the CPU use the same numbers, and `GameClock` (D17) is the hook for the
   network's time (D3).
2. **Three hulls** (raft, canoe, longship) with per-triangle buoyancy and drag
   (Kerner), wave-making drag, a sail, oars and a rudder. Done; the numbers
   are in `playtests/2026-11-14-U1-probe.md`. A test island with a reef, a
   gap, a lagoon and rocks shows how deep each boat sits: the longship grounds
   on the reef, the canoe crosses it.
3. **Water in the hull** as sloshing mass, and bailing. Done (`Bilge`): water
   comes over any part of the gunwale under the sea and through leaky seams,
   adds its weight, runs to the low side of the hull and sloshes; a full
   hull floats awash (full of water); the raft's logs let it run through. Hold B
   to bail (until hands, step 4). The hulls are drawn open, with the water
   in them.
4. **Two players on one deck**, online: one steers, one trims or rows, with
   bodies and two hands each (D7). **Aboard with two hands: done, for one
   player** (`Sailor`, `Handle`): you kneel in the boat with the horizon
   level, and the left and right mouse buttons take hold of what you look
   at: the tiller (A/D steers), an oar (W/S rows; one in each hand, A/D
   turns), the rope that sets the sail's angle (W eases, S hauls in), the rope
   that raises and lowers the sail (W raises, S lowers)
   or the bucket (W/S bails; carry it about). Each hand on an oar is one
   rower, so one player barely moves the longship. The helm keys are still
   there on F1. **Next: online** (Netcode, D1), each player sending what
   their hands do.
5. **The updater** wired up from the start.
6. **Measurers:** `tools/polar.mjs` (each boat's speed table) is the first.
   Still to write: two machines put the same boat on the same wave. `polar.mjs
   --sail 0.5` sails reefed and reports the most water each boat shipped.

**What U1 has to show:** someone who has never sailed gets the canoe across
the lagoon and out through the gap, and wants to try the longship. Play it
and write it up in `playtests/`.

**Where it stands (2026-11-16):** steps 1 to 4 are built and step 6 grew (the
boat speed table, measured again in `playtests/2026-11-16-probe-again.md`; the
scripted run, `tools/tour.mjs`; two copies on one machine agree,
`tools/net.mjs`). Online is done: two players through Relay with voices. Step
5, the updater, is not (B26). The game grew out of the test: the scene is
still the sailing test's, but a played build begins wrecked (D16). Nobody who
has never sailed has played it yet: that is M1's playtest.

## U2: building boats from parts (D9)

Boats are parts you put together with your hands: hulls, spars (masts and
beams), sails, oars. Lash two boats together, break a mast in a gale and
step a spare, build a boat on the beach from what the village made (D6).
Not hyper-real. Each part is numbers in the boat stats (D4), so what you built
is what you sail.

1. **Lash and mend (built, in the sailing test).** Every boat carries a spare
   spar. Let go of it on a boat alongside and the two are lashed into one
   craft with a beam; let go of another for a second beam. A mast breaks
   under a full sail across a gale and falls over the side; let go of a spar
   on its step for a new one. The readout shows mast and beam strain.
   `tools/polar.mjs Canoe --pair 2` sails lashed pairs.
2. **Bring them alongside.** Grab another boat's gunwale to pull it in and
   hold it (today the boats have to drift alongside, or two players sail them
   there).
   **The outrigger canoe (built):** a canoe with a float lashed out to port
   on two booms, in the sailing test. `tools/polar.mjs Canoe --outrigger`.
3. **Parts on the beach.** A hull, spars, a float and a sail lying on the
   sand; carry them (two hands for a heavy one, crew-build's grips), let go
   where they go, launch what you made.
4. **Take it apart.** Pry a part off to change a boat or move it to another.

A paper pass is still cheap for the gathering side: is the gather-and-build
list a chore or a goal?

**Where it stands (2026-11-16):** step 1 is built; step 3 is built for the
raft only (four logs and a mast carried to its frame on the starting island's
beach, D16, by one or two players); steps 2 and 4 are not.

## U3: better boats (after U2)

New resources, found further out, change a boat's stats: better wood (a
lighter, stiffer hull), pitch (no leaks), sail cloth (more sail, stronger in a
gale), a keel timber (less sideways drift, but the boat sits deeper). Bigger
boats have pros and cons that come out of the physics: faster, steadier, more
cargo and crew, but they draw more (the reef keeps them out of the shallows),
need a crew to row and turn slowly. No motors: oars and sails only.
## P6 and E1: the loop on the chart, and a crew played by the computer (2026-11-24)

Built outside Unity (the user, 2026-11-24: "A and E"). `tools/loop/rules.js` is the loop's rules, with no page or Node
code; `index.html` plays them by hand on a chart that shows only what has been sighted; `crew.js` plays them alone, and
`bot.mjs` prints its pacing. The world is the island maker's (`islands loop 1 tools/loop/out`, about 50 s): every
island with its goods, fish, beasts, wrecks, sites, views, anchorage and coast, home, the wreck cay and the forest
island, and the five cities. The rules count **real minutes of play**: a game day is 20 of them (play's pace), boats
sail at their real speeds (raft 1.7 m/s, canoe 2.6, ship 4), and storms come over each 12 km patch every 1.5 game
days, 4 minutes overhead after 6 minutes of signs, never within 10 km of home (`Storms`' own numbers). The asks are
the goals module's twelve kinds and their pay (D25), plus a painter who pays to hear of a view (D36); the canoe and the
ship are earned as D34 says. Prototype rules: the hash is the prototype's own, not `Seeded`.

Run: `node tools/loop/bot.mjs --hours 60 --crews 8 [--tuned] [--extras]` (the tuned pace, section 19; the hunters, the village's projects and food and water, section 21); serve `tools/loop/` with `out/loop.json` beside it and open
`index.html`; `node --test tools/loop/rules.test.mjs`. Findings: `docs/studies/gameplay-loop-2026-11-23.md`, section 17.

## C1: every hand aboard (2026-11-24)

The user chose co-op on one boat as the second exploration. `tools/coop/crossing.js` plays one crossing second by
second for a crew of one to four on the raft, the canoe or the ship, in fair, fresh or stormy weather: each boat's
stations (helm or wheel, the sails' sheets, bailing or the pump, the lookout or crow's nest, the canoe's outrigger
and line, the ship's lead line and oars), and what the sea asks of them (a wind shift to trim for, a gust to ease,
water to bail, a fish to haul, a shoal to sound and steer through together, a storm's sail to shorten together, a
calm to row). The crew goes to the most urgent; the peg holds the course in fair weather. `node tools/coop/coop.mjs`
prints the table; `tools/coop/index.html` shows the watch for any boat, weather and crew; `node --test
tools/coop/crossing.test.mjs`. Findings: the study's section 20.

Hired crew (2026-11-24, #223): hirelings hired for a job (deckhand, rower, lookout, a bosun who steers short of a
storm), slow when new and seasoned after six crossings, who keep their job's standing rule until a player gives an
order by a word ("take the wheel", "all hands", "row", "stand easy"), and a turning weather (fair, fresh, a storm,
easing). `node tools/coop/coop.mjs crew`. Findings: `docs/studies/hired-crew-2026-11-24.md` (one player hires three,
two hire two; four orders do the work; 11 bronze a game day for three).

## H1: dangers and chance (2026-11-24)

The backlog's dangers and chance moments on the loop's crossings (`tools/loop/rules.js`: real minutes, its storms,
its world), played second by second as the co-op crossing plays them. `tools/hazard/hazards.js` has each danger's
warning sign, how long before and how plain, what a crew does once warned and what happens if not: the four chance
moments of D23 (lightning on the mast, a chafed line parting, a freak wave, a bite on the line), each drawn once from
a shared hash of the seed, the place and the clock, shown while undecided, at most one waiting; and the fixed
dangers (rogue waves warned of by the sets, whirlpools in the narrows read by the foam, drifting ice and the ice
wall calving, the sand blowing off the south coast). Crews read the signs well, badly or not at all. A wave that
breaks aboard unready holes the boat (the user, on #110: "Wave could sink if crew doesn't repair it"): water comes in
until a hand repairs the hole while the rest bail or pump, and she sinks only if it is not repaired in time; a crew
that starts within a minute always saves her, one to four aboard. A sinking leaves the strongbox in the wreck and
washes the crew up (#216).
`node tools/hazard/hazard.mjs [--hours 200]` prints the tables; serve `tools/` and open `hazard/index.html` to play
a crossing with its signs; `node --test tools/hazard/hazard.test.mjs`. Findings: `docs/studies/hazards-2026-11-24.md`.

## N1: finding your way (2026-11-24)

Built outside Unity for the backlog's refinement (`docs/studies/backlog-refinement-2026-11-24.md`, family F3).
`tools/nav/nav.js` sails legs of 5 km (raft), 15 km (canoe) and 40 km (ship) between the island maker's real islands
(`tools/loop/out/loop.json`), holding a heading by an aid with an error chosen for it (nothing, the swell, two swells
learned or not, the sun by eye, a sun board, the pole star, sun board and star together, a found compass), the crew
reckoning where it is from heading and time; a peak is seen when its top stands over the curve of the world (the
island maker's horizon rule), only by day; bearings to charted peaks fix the crew's place. It also counts the islands
in sight on a 600 and a 2,000 km world, draws the chart a crew makes on a voyage of twelve legs against the true one,
reckons what is heard in fog against the boat's own noise, and how long a fog bank is seen before it arrives.
`node tools/nav/nav.mjs [legs|radius|sky|chart|sound|fog]` prints the tables (about 40 s for all); serve `tools/` and
open `nav/index.html` for one crossing's true and believed tracks; `node --test tools/nav/nav.test.mjs`. Findings:
`docs/studies/navigation-2026-11-24.md`.

## B1: combat (2026-11-24)

`tools/fight/fight.js` plays encounters second by second, fixed by the seed and never rolled (D2, D23, D24, D27): a
bear, a big cat or a griffin met ashore by one to four sailors holding nothing, torches, spears or oars, who walk in
heedless, read the signs (wait for it to sleep, go round, back away from one that has fed) or hunt it; a shark or a
sea serpent at the boat; a raider canoe or ship in its own waters (smoke, flags, a horn), kept clear of, turned from
at the horn or fought: rammed (`Boat.Strike`'s holing), fended off, boarded; the ship's bow harpoon gun; the ship fitted light
and fast or with cannons, heavier and slower, loaded by players and hired hands, two to a gun or one alone, and fired by anyone (the user's choices, 2026-11-24); a holed boat's leak against bailing and patching; fire and wet on a deck's cells (X01). Harm is
the body's and the boat's: limping, a hand that hangs, knocked down and helped up, overboard, washed up; holed,
leaking, full of water. `node tools/fight/fight.mjs [--seeds 200] [--only ashore,down,pvp,sea,raiders,gun,fit,ram,bilge,deck]`
prints the tables; `node --test tools/fight/fight.test.mjs`. Findings: `docs/studies/combat-2026-11-24.md`.
