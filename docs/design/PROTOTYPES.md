# Prototypes

Paper first. Each prototype answers one question, cheaply, before anything is
built in Unity. Keep the questions apart: "is sailing fun", "is risk fun",
"is mapping fun" and "does the water feel real" are four questions.

| # | Prototype | Answers | Rules |
|---|---|---|---|
| P1 | Sailing board | Is working the wind fun, or a chore? Do boats feel different? | `paper/P1-sailing-board.md` |
| P2 | The crossing | Is "my boat isn't good enough" tension, or frustration? Do warning signs make hidden danger fair? | `paper/P2-crossing.md` |
| P2, the sun board | A short play of its own on P2's chart (H04) | Is cutting notches and lining up the shadow fun, and does it find the way? | `paper/P2-crossing.md`, "The sun board"; to print, `paper/print/P2-sun-board.html`; to play in a call, `tools/paper-table/`; ready, not played |
| P3 | Charting | Is making a map fun as a main goal? | `paper/P3-charting.md` |
| P4 | Two web toys | Does the hull model feel right? (side view: buoyancy, tipping, water sloshing in the hull; top view: sailing with keel and drag) | skipped: U1 answers it in Unity |
| U1 | The sailing test | Is driving a boat fun? The water and boats for real | below; built but for the updater; its question waits on the M1 playtest |
| U2 | Building boats | Is building and changing a boat from parts fun? (D9) | below; lashing, mending and the raft from its parts built |
| U3 | Better boats | Does a new resource make a boat you can feel is better (and different)? | below; not started |
| P6 | The loop on the chart | Do asks and coins pull a crew out to sea, or feel like chores? Is the pace right from raft to canoe to ship? Is finding things from lookouts fun? (D25, D34, D36) | `tools/loop/` (a browser page on the generated world; below) |
| E1 | A computer crew | Pacing in numbers: coins an hour by ask kind, hours of play to the canoe and the ship, where the time goes (K09) | `tools/loop/bot.mjs` on P6's rules (below) |
| P7 | The ship's roles | With up to four players on one ship, does every role (helm, navigator, lookout, bosun) matter, or does anyone stand idle while the helm plays? (the user, 2026-11-30) | `paper/P7-ship-roles.md` |
| P8 | The song's verses | Can two players follow the song's verses to a place they have never seen, and how plain must a verse be? (#1124, D8) | `paper/P8-song-verses.md` |
| P9 | Clues that lead on | Would a crew choose its next crossing for a clue rather than for an ask's pay? (#1125, D25, D28) | `paper/P9-clues.md` |
| P10 | How dark a moonless night | Would a darker moonless night make the moon's phase something a crew plans round, and is it still sailable by the stars? (#1137) | `paper/P10-dark-night.md`: not paper; a picture sheet, then a two-build play. How dark is settled (the user, 2026-12-22, from the sheet of #1539: D60); sailing it by the stars is still to play |
| P11 | A re-dressed village | Is a village turned, mirrored and re-dressed taken for a new one by a player who walked the first? (#1154) | `paper/P11-re-dressed-village.md`: not paper; a picture sheet |
| P12 | Flax for a sail or for rope | Does flax with two uses (the woven sail, or rope for a lashed pair's beams) give a choice a crew argues over? (#1167, D9) | `paper/P12-flax-sail-or-rope.md` |
| P13 | Tell-tales | Would yarns on the sail let a player find the best trim by eye? (#1175) | `paper/P13-tell-tales.md`: mostly not paper; a picture sheet, then a two-build play |
| P14 | A slower dusk | Would a slower dusk and dawn make twilight a moment a crew notices and uses? (#1178) | `paper/P14-slow-dusk.md`: not paper; a picture strip, then a two-build play |
| P15 | A tall island's wind shadow | Would a crew read an island's lee on the water, shelter in it and be caught by it? (#1183) | `paper/P15-wind-shadow.md` |
| P16 | A new home | With one ship, a village of 24 and a storm that shows itself days ahead, does a crew argue over what it does, or only ferry? (#1624, D8) | `paper/P16-a-new-home.md`; to print, `paper/print/P16-a-new-home.html`; to play in a call, `tools/paper-table/`; played by two AI players (`../play/2026-12-24-a-new-home-by-two-ai-players.md`), not yet by people |
| P17 | Finding each other again | When a friend wakes on a beach nobody can point at, is the looking good for both, with a fire to make and a passage that may hurry? (#1662, #1663) | `paper/P17-finding-each-other.md` |
| P17 | The silence in the song | Told of no goal, does a crew with a ship sail for a far city because the song at its own fire falls silent, and is it the song that pulls or the person who sings it? (D8, D25) | `paper/P17-the-silence-in-the-song.md`; to print, `paper/print/P17-chart.svg`; ready, not played |
| P18 | A gourd over the side | Is throwing something that floats to a friend in the water a thing two people do and tell of, or a chore? (#1687) | `paper/P18-a-gourd-over-the-side.md` |
| P5 | The village | Does coming home to a village that worked while you were away pull you back out? Are jobs without micromanaging enough to care about? (D6) | not written |

P1 to P3 need: hex paper (or squared paper), pencils, a few tokens, a screen
(a book standing up) for the chart holder, and the boat cards in
`paper/boats.md`. **No dice, no shuffled cards** (D2).

P8 to P15 (P40, 2026-12-16) are kits for the research experiments only players can answer: each is one question,
its printables (A4, in `paper/print/`), its setup and rules, a one-page record sheet, what would mean take it and
what would mean don't, and what it can't tell. Each runs in 20 to 30 minutes with two to four people. Where the
question is how something looks or feels on the screen, the kit says it is not paper and gives the cheapest real
test instead. P16 (#1624) has the same shape.

P2 and P3 chain: the chart you make in P3 is the one you sail with in P2.
That's the loop we most want to feel.

## What we write down after each play

- Time played, and whether anyone wanted to play again.
- The moment people leaned in, and the moment they checked out.
- Each rule that got argued about.
- What we'd change, as a list, and which change goes into the next play.

Write-ups go in `docs/play/` (one file per session, dated).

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
6. **Measurers:** `tools/measure/boats/polar.mjs` (each boat's speed table) is the first.
   Still to write: two machines put the same boat on the same wave. `polar.mjs
   --sail 0.5` sails reefed and reports the most water each boat shipped.

**What U1 has to show:** someone who has never sailed gets the canoe across
the lagoon and out through the gap, and wants to try the longship. Play it
and write it up in `playtests/`.

**Where it stands (2026-11-16):** steps 1 to 4 are built and step 6 grew (the
boat speed table, measured again in `playtests/2026-11-16-probe-again.md`; the
scripted run, `tools/check/tour.mjs`; two copies on one machine agree,
`tools/make/net.mjs`). Online is done: two players through Relay with voices. Step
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
   `tools/measure/boats/polar.mjs Canoe --pair 2` sails lashed pairs.
2. **Bring them alongside.** Grab another boat's gunwale to pull it in and
   hold it (today the boats have to drift alongside, or two players sail them
   there).
   **The outrigger canoe (built):** a canoe with a float lashed out to port
   on two booms, in the sailing test. `tools/measure/boats/polar.mjs Canoe --outrigger`.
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

Run: `node tools/loop/bot.mjs --hours 60 --crews 8`; serve `tools/loop/` with `out/loop.json` beside it and open
`index.html`; `node --test tools/loop/rules.test.mjs`. Findings: `docs/design/studies/gameplay-loop-2026-11-23.md`, section 17.
