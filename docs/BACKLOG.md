# Backlog

Made from `docs/backlog/tasks.json` by `node tools/backlog.mjs render`: change that file (or use
`node tools/backlog.mjs set <id> <status>`), not this one. `node tools/backlog.mjs next` says what can be
started now. The why and the milestones are in `docs/ROADMAP.md`; how a task is worked is
`docs/backlog/README.md`.

**Status:** `ready` (can be started once what it needs is done) · `doing` · `done` · `blocked` · `decide`
(waits on an answer from the user) · `later` (no spec yet). **Size:** S an hour or two · M half a day · L a
day or more. **Who:** builder (an Opus agent) · curator (the Fable session) · user · mac.

## How we work

| ID | Task | Size | Status | Who | Needs | Waits on | Spec |
|---|---|---|---|---|---|---|---|
| R01 | The module map: who uses whom, written down, measured, and held by lint so coupling can only fall (the user) | M | done | builder (pc2) |  |  | `docs/backlog/R01-the-module-map.md` |
| R02 | The scene is built from parts each module brings, not one shared function (the user) | M | done | builder (pc) |  |  | `docs/backlog/R02-the-scene-is-built-from-parts.md` |
| R03 | Two-player tests and debug rows register themselves, not listed in shared files (the user) | S | blocked | builder (pc) |  |  | `docs/backlog/R03-tests-and-debug-rows-register-themselves.md` |
| R09 | The weather here and now as one plain value in the core, with tests: R04's half that needs no Unity (the user) | S | done | builder (pc2) |  |  | `docs/backlog/R09-the-weathers-frame-in-the-core.md` |
| R04 | The weather is read by those who need it, not pushed into them by the sky's one file (the user) | M | ready | builder (pc) | R01, R09 |  | `docs/backlog/R04-the-weather-is-read-not-pushed.md` |
| R10 | The boats and the land ask a crew interface, not the player's own class (found by R01: the boat and the player changed together in 28 commits) | M | done | builder (mac) | R01 |  | `docs/backlog/R10-a-crew-interface.md` |
| R11 | The carried things and the wrecked start are modules of their own, out of the land's code (found by R01: 53 reaches out of the land) | M | later | builder (pc) | R01 |  |  |
| R16 | The land's last 10 reaches to the player (weariness, sinking, held things, the mast holder's eyes) asked through the crew face or small faces of their own; the save's reach to the pace settings (left by R10 and R14) | S | done | builder (mac) | R10 |  | `docs/backlog/R16-the-lands-last-reaches-to-the-player.md` |
| R12 | A sound is asked of the sound module, not built by the land and boat code (found by R01) | S | done | builder (mac) | R01 |  | `docs/backlog/R12-a-sound-is-asked-not-built.md` |
| R13 | The clock's speed has one owner (found by R01: written from four modules) | S | done | builder (mac) | R01 |  | `docs/backlog/R13-the-clocks-speed-has-one-owner.md` |
| R14 | The player's settings are a plain value low in the map (found by R01) | S | done | builder (mac) | R01 |  | `docs/backlog/R14-the-players-settings-low-in-the-map.md` |
| R15 | The air's sums live in one module: the far view and the sky no longer loop through each other (found by R01) | M | later | builder (pc) | F25 |  |  |
| R05 | An island is raised in steps each land feature brings (the user) | M | done | builder (mac) | R01 |  | `docs/backlog/R05-raising-an-island-in-steps-each-feature-brings.md` |
| R06 | Each module has its own small scene, views and frame-rate line: the sea and sky alone, the ship alone, an island alone (the user) | M | ready | builder (mac) | R02 |  | `docs/backlog/R06-a-scene-for-each-module.md` |
| R08 | The player's moving, hands and view are parts that do not edit each other (the user) | M | done | builder (mac) | R01 |  | `docs/backlog/R08-the-player-in-parts.md` |
| R07 | The compiler holds the module map: an assembly a module (the user) | M | ready | builder (pc) | R01, R04 |  | `docs/backlog/R07-an-assembly-for-each-module.md` |
| T64 | The slow checks run after each batch in the nightly's own clone, a step at a time, and name the range to bisect (the user) | S | done | builder (pc) |  |  | `docs/backlog/T64-the-slow-set-after-each-batch.md` |
| T51 | The tied guard checks the rope reach over time, not one moment (fails at random) | S | done | builder (pc) |  |  | `docs/backlog/T51-the-tied-guard-reads-the-rope.md` |
| T61 | The near-thing rule holds the clouds still between its two pictures, a clipped sun glow is not a blank block, and the errors guard's assertion in the arm reach is found (found by the far field's batch) | S | done | builder (pc) |  |  | `docs/backlog/T61-the-near-thing-rule-holds-the-clouds-still.md` |
| T58 | The horizon's four rules have no holes: a black sea, a flat sea, a band, a halo and a short run all fail (found by the review) | M | done | builder (pc2) |  |  | `docs/backlog/T58-the-horizon-rules-have-no-holes.md` |
| T59 | A crashed or short run fails, and two players who shared nothing do not agree (found by the review) | S | done | builder (pc2) |  |  | `docs/backlog/T59-a-crashed-or-short-run-fails.md` |
| T60 | The horizon set's under-sea views are a swimmer's, with the underwater look on (found by the review) | S | done | builder (pc) | F06 |  | `docs/backlog/T60-the-under-sea-views-are-a-swimmers.md` |
| T52 | The built game writes its own pictures of a list of views (the audit) | M | done | builder (pc) |  |  | `docs/backlog/T52-the-build-writes-its-own-pictures.md` |
| T55 | The checks that cannot fail are made to fail: two players compared, frame rate against a fixed line, unapproved golden views named (the audit) | S | done | builder (pc) |  |  | `docs/backlog/T55-the-checks-that-cannot-fail.md` |
| T56 | Each folder and shader names its layer (near, middle, far, sky), and a tool says which a branch touches (the audit) | S | done | builder (pc) |  |  | `docs/backlog/T56-each-piece-names-its-layer.md` |
| T53 | The horizon set: about 80 views of where sea and sky meet, from the build (the audit) | S | done | builder (pc) | T52 |  | `docs/backlog/T53-the-horizon-set.md` |
| T54 | Four horizon rules as guards on the build's pictures: never black, never flat, the sea meets the haze, the same with a near thing (the audit) | M | done | builder (pc) | T53 |  | `docs/backlog/T54-four-horizon-rules-as-guards.md` |
| T57 | Approve the first set of golden pictures, each known fault noted beside its picture | S | decide | user | T52, F01 | the user: half an hour with the contact sheet, once T52 and F01 are in; until then the golden compare can fail nothing |  |
| T62 | The far field's standing checks: views at every radius, the frame rate from three rounds, and a count of screen reads on far pixels that may only fall (found by the review) | S | done | builder (pc) |  |  | `docs/backlog/T62-the-far-fields-standing-checks.md` |
| T66 | The blank-block rule does not fail a smooth night sky (found by F24) | S | done | builder (pc2) |  |  | `docs/backlog/T66-the-block-rule-and-a-smooth-night-sky.md` |
| T69 | The slow set after a batch gives up the graphics lock between every step and shuts its Editor (a builder waited 38 minutes; found by the PC) | S | done | builder (pc) |  |  | `docs/backlog/T69-the-slow-set-gives-up-the-lock-and-its-editor.md` |
| T72 | The backlog lives in GitHub's issues and its file leaves the source: the issue is the task, its spec, status and needs (the user) | M | later | curator |  |  | `docs/backlog/T72-the-backlog-lives-in-github-issues.md` |
| T73 | The two-player and nightly tools never touch the user's own saves: each run a save folder of its own (found by the PC) | S | done | builder (pc) |  |  | `docs/backlog/T73-the-two-player-tools-keep-out-of-the-users-saves.md` |
| T74 | Unity's own analytics turned off, so a tool's run leaves the user's save folder untouched to the file; the nightly's slow set run with the folder's listing compared (the user) | S | done | builder (pc) | T73 |  | `docs/backlog/T74-unitys-analytics-off.md` |
| T70 | The scripted run's build-stamp test passes every time on Windows (fails 2 in 5; found by the PC) | S | ready | builder (mac) |  |  | `docs/backlog/T70-the-build-stamps-test-on-windows.md` |
| T71 | The blank-block rule does not fail a night storm's smooth glow (found by the PC) | S | done | builder (pc) |  |  | `docs/backlog/T71-the-block-rule-and-a-night-storms-glow.md` |
| T65 | A view taken alone is the same picture as in the whole set: foam, smoke and reflections begin from the view's own state (split from T62) | M | ready | builder (pc) |  |  | `docs/backlog/T65-a-view-alone-is-the-view-in-the-set.md` |
| T63 | The ship is the test vehicle: the golden, horizon and bench views from her decks, and a start aboard her (the user) | S | ready | builder (pc) | B261, B264, B265 |  | `docs/backlog/T63-the-ship-as-the-test-vehicle.md` |
| T44 | Guards: each playtest problem a check that fails while it is there, run nightly and each batch (the user) | M | done | builder (pc) |  |  | `docs/backlog/T44-guards.md` |
| T43 | Golden views: the look the user approved, compared each night and each batch (the user) | M | done | builder (pc) |  |  | `docs/backlog/T43-golden-views.md` |
| T42 | The nightly run: a build of the tip played through its problem areas, filmed, with a report each morning (the user) | M | done | builder (pc) | T44, T43 |  | `docs/backlog/T42-the-nightly-run.md` |
| T47 | Films the right way up from every tool, turned in the recorder (found by T42) | S | done | builder (pc) |  |  | `docs/backlog/T47-films-the-right-way-up.md` |
| T48 | The nightly test and the golden views run on the Mac too: path separators, no numpy (found by the Mac batch 3) | S | done | builder (pc) |  |  | `docs/backlog/T48-the-tools-on-the-mac.md` |
| T49 | The guards steady: fixed jump spots, the castle counting only its own errors, a two-player check of the peg and the switches (found by the PC batch) | S | done | builder (pc) |  |  | `docs/backlog/T49-the-guards-steady.md` |
| T01 | The backlog as a file with dependencies, and a script that says what is next | S | done | curator |  |  | `tools/backlog.mjs` |
| C01 | No comments in code but one at the top of a file: the rule, and a check that warns about old ones and fails new ones | S | done | curator | T01 |  | `tools/lint.mjs` |
| T02 | The checks (build, tests, scripted run, two-player check) run on the Mac and the PC from the same scripts, ported from shell to Node, so the Mac can be a second builder | L | done | mac |  |  | `docs/backlog/T02-tools-in-node.md` |
| T03 | Each machine keeps its own expected numbers for the scripted run (the Mac and the PC each repeat exactly but differ from each other), so a task built on the Mac is judged against the Mac | S | done | builder (mac) | T02 |  | `docs/backlog/T03-each-machines-own-numbers.md` |
| T04 | The scripted run gives the same numbers after a change that does nothing in play: today adding one unused setting to the sky moves its hash, so it cannot tell a drawing change from a play change | M | later | builder | T03 | a spec; found by the PC check of B44, docs/backlog/LOG.md |  |
| T07 | A second Unity Editor on the PC, so two builders work there at once: a second clone, one graphics measurement at a time, and a second PC lane | S | done | builder (pc2) |  |  | `docs/backlog/T07-a-second-editor-on-the-pc.md` |
| T09 | Small tool fixes: tour-editor.mjs parses; flax and loom take the lock; bench waits while the other Editor draws; editview's first run, surf.mjs shots and sky.mjs's Play mode | S | done | builder (pc) | T07 |  | `docs/backlog/T09-small-tool-fixes.md` |
| T68 | The Mac has its own kept frame-rate lines, so a frame rate measured there is judged (found by the Mac) | S | done | builder (mac) |  |  | `docs/backlog/T68-the-macs-own-frame-rate-lines.md` |
| T67 | The horizon's rules pass on the Mac's own take of the tip, or the Mac has its own known list (found by the Mac's batch 6); modules-known.txt's count for RobotBody's Rest is put right | S | later | builder (mac) |  |  |  |
| T10 | Split the Sea folder by area (the sea, the clock, the weather, the sky, the islands), each subfolder with its own CLAUDE.md beside its code | S | ready | builder (pc) | T08, W01 |  | `docs/backlog/T10-split-the-sea-folder.md` |
| T12 | Plain rules into the core: life, rocks, the village's and shrine's plans; the rule for new code: plan in plain C#, draw in Unity (the user) | S | done | builder (pc) |  |  | `docs/backlog/T12-life-and-rules-in-the-core.md` |
| T11 | A raft that sails in the core, so sailing is proved without Unity: split into specs first (a split node) | S | done | curator | T12 |  | `docs/backlog/T11-a-raft-in-the-core.md` |
| T13 | The boat's forces (sail, oars, motor, rudder, anchor) through a small body interface, not the Rigidbody, and built in the core (the user: boat first) | S | done | builder (pc) | T12 |  | `docs/backlog/T13-the-boats-forces-through-a-seam.md` |
| T14 | The hull's floating, drag and the water aboard as plain classes in the core | S | done | builder (pc) | T13 |  | `docs/backlog/T14-the-hull-in-the-water-in-the-core.md` |
| T15 | A raft that moves in the core: a plain rigid body and the boat's step out of Boat.FixedUpdate | S | done | builder (pc) | T14 |  | `docs/backlog/T15-a-raft-that-moves-in-the-core.md` |
| T16 | Sailing's quick run without Unity: the first trip, a calm, the swell, in seconds in the core | S | done | builder (pc) | T15 |  | `docs/backlog/T16-the-quick-run-without-unity.md` |
| T17 | The core tests fast again (7 min now; slow ones behind a filter) and lint catches TestContext.WriteLine (found by the batch merge) | S | done | builder (pc) |  |  | `docs/backlog/T17-core-tests-fast-and-safe.md` |
| T18 | Low-sun views come out the same every time, whatever was drawn before (found by B92) | S | done | builder (pc) |  |  | `docs/backlog/T18-low-sun-views-repeat.md` |
| T19 | A rebuilt scene draws 5% slower and renumbers every id: find why, make rebuilds stable (found by B98) | S | done | builder (pc) |  |  | `docs/backlog/T19-rebuilt-scene-slower.md` |
| T20 | The core's quick run matches Unity's in a calm and in the swell (found merging T16) | S | done | builder (mac) |  |  | `docs/backlog/T20-core-run-against-unity.md` |
| T21 | Faster checks: Unity runs only the tests that need Unity, the long ones once in the core (the user) | S | done | builder (pc) |  |  | `docs/backlog/T21-faster-checks.md` |
| T22 | The crossing tool's fixes: a whole mast each leg, the film at a clear hour past the mast (found by B155) | S | done | builder (mac) |  |  | `docs/backlog/T22-crossing-tool-fixes.md` |
| T23 | The batch bisect closes the Editor before each step, so its answer is right (found by B182) | S | done | builder (pc) | T21 |  | `docs/backlog/T23-stack-closes-the-editor.md` |
| T08 | The weather and the sea's numbers run without Unity (a .NET build of the pure code), so machines without Unity can work on them | M | done | builder (mac) |  |  | `docs/backlog/T08-the-weather-without-unity.md` |
| T05 | Every test file runs: the test runner finds the tests itself instead of a hand-kept list (the storm tests have never run) | S | done | builder (mac) |  |  | `docs/backlog/T05-every-test-runs.md` |
| T06 | The frame-rate check's views fix their own weather, so a change to when storms come does not change what they draw (B55's island view lost 7.7% only because its sky cleared) | S | done | builder (pc) |  |  | `docs/backlog/T06-bench-views-hold-the-weather.md` |
| L01 | Agree the project's words: a short list of plain names for the things in the game, with the confusing ones replaced | S | done | curator |  |  | `docs/backlog/L01-agreed-words.md` |
| L02 | Rewrite the glossary and every doc in the agreed words, in plain sentences | M | done | curator | L01 |  | `docs/backlog/L01-agreed-words.md` |
| L03 | Rename things in the code to the agreed words | M | later | builder | L02 | a spec |  |
| C02 | Take the existing comments out of the code (2,371 lines in 92 files), keeping one at the top of each file and moving what is still needed into the docs and decision records | L | later | builder | L02 | a spec |  |
| D02 | Split calm and fog into parts (the first split node): the weather's numbers, the look, steering by sound, with their shared plumbing as its own task (W01) | S | done | curator |  |  |  |
| H01 | Design with the user: something to hold a heading by, the sun by day and the pole star by night (a draft for the user to read, then a paper prototype if it needs one) | S | done | curator |  |  | `docs/backlog/H01-heading-design.md` |
| D03 | What comes after the village and before the great storm: another island to reach, or more to find on the home island (the user's question, 2026-11-17) | S | done | user |  |  | `docs/backlog/D03-after-the-village.md` |
| H04 | The sun board on paper first: add it to the crossing's paper prototype, the user plays it | S | ready | curator | H01 |  | `docs/backlog/H04-sun-board-paper-test.md` |
| D04 | The second island (6 km, timber and resin, the old shrine): split into specs | S | done | curator | D03 |  | `docs/backlog/D04-the-second-island-specs.md` |

## M1. The demo holds up

| ID | Task | Size | Status | Who | Needs | Waits on | Spec |
|---|---|---|---|---|---|---|---|
| B171 | A network port and one list of boats (the architecture review) | M | done | builder (mac) |  |  | `docs/backlog/B171-a-network-port-and-one-list-of-boats.md` |
| F01 | A new game's world bends as one of 2,000 km radius: the horizon 2.8 km from the deck (the user) | S | done | builder (pc) | T53 |  | `docs/backlog/F01-a-new-world-is-2000-km-round.md` |
| F03 | The horizon's dip worked out in one place (the audit) | S | done | builder (pc) |  |  | `docs/backlog/F03-one-horizon-dip.md` |
| F02 | One function gives the far haze's colour for any direction: the far field's owner (the audit) | M | done | builder (pc) | T54 |  | `docs/backlog/F02-far-haze-by-direction.md` |
| F04 | Under the horizon the sky draws the far haze, not a dark fill (the audit) | S | done | builder (pc) | F02, F03 |  | `docs/backlog/F04-the-sky-fills-under-the-horizon-with-haze.md` |
| F05 | The sea is bent by the world's shape and reaches the true horizon, to 500 m up (the user) | M | done | builder (pc) | F03, T54 |  | `docs/backlog/F05-the-sea-is-bent-by-the-worlds-shape.md` |
| F06 | The far sea takes its colour from the world, not the screen: the horizon copy removed (the user) | M | done | builder (pc) | F02, F04, F05 |  | `docs/backlog/F06-the-far-sea-is-hazed-by-its-own-distance.md` |
| F10 | Check: the black gaps in the waves (B192) and the muddy horizon (B239) are gone | S | done | builder (pc) | F06 |  | `docs/backlog/F10-the-black-gaps-and-the-mud-are-gone.md` |
| F24 | Far clouds reach the horizon by day and night: no black bank over the night sea, no band on the line from 250 m up (found by the review) | M | done | builder (pc) | F28 |  | `docs/backlog/F24-far-clouds-reach-the-horizon.md` |
| F28 | The far cloud band drawn cheaply, so far clouds can reach the horizon without costing a tenth of the frame (found by F24) | M | done | builder (pc) |  |  | `docs/backlog/F28-the-far-cloud-band-drawn-cheaply.md` |
| F29 | The far clouds and the far sea cost a tenth of the frame on the Mac, where the PC measured nothing: found and won back (found by the Mac) | S | ready | builder (mac) |  |  | `docs/backlog/F29-the-far-view-costs-a-tenth-on-the-mac.md` |
| F11 | The sea reflects the sky from the sky itself, and at night is never brighter than the sky over it (the user) | M | doing | builder (pc) | F06, F24 |  | `docs/backlog/F11-the-skys-reflection-from-the-sky-itself.md` |
| F26 | From a height the setting sun keeps its shape: the air reaches the horizon, the sun stays put (found by the review) | S | done | builder (pc) |  |  | `docs/backlog/F26-the-sun-is-not-moved-by-the-air.md` |
| F25 | The far haze and the sky are one set of sums, not two copies; storms, rain and near land ask it by bearing (found by the review) | M | ready | builder (pc) | F28 |  | `docs/backlog/F25-the-far-haze-and-the-sky-share-one-sum.md` |
| F07 | The far sea's drawing sits apart from the near sea's, each testable alone (the audit) | M | done | builder (pc) | F06 |  | `docs/backlog/F07-the-far-sea-in-its-own-file.md` |
| F30 | An afternoon storm's haze over the horizon is not burnt out to white (found by the PC) | S | ready | builder (pc) |  |  | `docs/backlog/F30-the-afternoon-storms-haze-is-not-burnt-white.md` |
| F08 | Boats, players, palms and sails take the same air as the land and sea: one fog law (the audit) | M | ready | builder (pc) | F02 |  | `docs/backlog/F08-one-fog-law-for-near-things.md` |
| F27 | Boats, players, built things, the bolt and the fog wall bend with the sea (found by the review; F05's unmet line) | M | ready | builder (pc) | F08 |  | `docs/backlog/F27-everything-bends-with-the-sea.md` |
| F12 | Far islands and storms mirrored in calm water from their own shapes; they lost their reflection when the far plane moved (the user; found by the review) | M | ready | builder (pc) | F11 |  | `docs/backlog/F12-far-islands-reflected-from-their-own-shapes.md` |
| F09 | Far whitecaps only where a wave is drawn (the user, 0.0.8) | S | ready | builder (pc) | F07 |  | `docs/backlog/F09-far-whitecaps-where-a-wave-is.md` |
| F23 | From high up the far sea keeps its waves, drawn cheaply as a pattern that follows the real swell and wind, not a smooth smear (the user) | M | ready | builder (pc) | F06, F07 |  | `docs/backlog/F23-the-far-sea-keeps-its-waves-from-high-up.md` |
| F13 | Docks, rafts, players and animals reflected from the world by a small mirrored view, smeared by the waves (the user) | M | later | builder (pc) | F11 |  |  |
| F14 | The on-screen reflection search taken out; seeing through the water the one screen read left, fenced to near water (the user) | S | later | builder (pc) | F12, F13 |  |  |
| F15 | One table of distance bands (near, middle, far, sky) and one distance: from the eye, in 3D (the user) | M | later | builder (pc) | F06 |  |  |
| F16 | The island hand-over to its far shape fades, with slack, by the bands table | M | later | builder (pc) | F15 |  |  |
| F17 | Palms, plants, thatch and the ground thin by the bands table: no hard pop flying up over the home island | M | later | builder (pc) | F15 |  |  |
| F18 | Clouds seen from above and beside, to 500 m and from a hilltop | M | later | builder (pc) | F15 |  |  |
| F19 | The underwater look follows the eye, not the swimmer's state | S | later | builder (pc) | F15 |  |  |
| F20 | A budget for each band in the bench: triangles, draw calls and milliseconds, each with a line | M | later | builder (pc) | F15, T55 |  |  |
| F21 | Bench views for three players, flying fast and low over the forest, a dive and a storm arriving | S | later | builder (pc) | T55 |  |  |
| F22 | Above 500 m, to 8 km and beyond: a simpler level of detail made for height (the user) | M | later | builder (pc) | F15, F18 |  |  |
| B269 | The ship holds her course with the wheel centred: the hull's own shape, not a force added (found by B259) | M | done | builder (pc) | B260 |  | `docs/backlog/B269-the-ship-holds-her-course.md` |
| B259 | The ship sails only for speed: any set of them holds the heading (the user) | S | done | builder (mac) | B256, B269 |  | `docs/backlog/B259-the-ship-s-sails-only-for-speed.md` |
| B260 | The ship's plan: a pirate-ship hull of three levels (lower deck, main deck, wheel deck and fore deck over a cabin) that floats and sails, in the core (the user) | M | done | builder (pc2) |  |  | `docs/backlog/B260-the-ships-plan-of-three-levels.md` |
| B268 | The ship's parts list: every plank, rail and stair as kit parts, and the floors a walker meets, in the core: B261's half that needs no Unity (the user) | M | done | builder (pc) | B260 |  | `docs/backlog/B268-the-ships-parts-in-the-core.md` |
| B282 | The ship lies afloat at her berth: she draws 2.9 m and rests aground by the dock (found by her first run in Unity) | S | done | builder (pc) | B260 |  | `docs/backlog/B282-the-ships-berth-is-deep-enough.md` |
| B261 | The ship drawn from the kit and walked on every level (the user) | M | done | builder (pc) | B260, B269, B268 |  | `docs/backlog/B261-the-ship-drawn-and-walked.md` |
| B270 | The ship is balanced by a small held wheel on every wind and turns in five of her lengths, in the core (found by B269) | M | done | builder (pc2) | B269 |  | `docs/backlog/B270-the-ship-balanced-by-a-held-wheel.md` |
| B301 | No sea inside the ship unless she is sinking: the sea is not drawn through her hull, and water she has taken in is her own (the user) | S | done | builder (pc) | B261 |  | `docs/backlog/B301-no-sea-inside-the-ship.md` |
| B302 | The ship's wood is darker, keeps its red, and looks like planks, not a brown slab (the user) | S | done | builder (pc) | B261 |  | `docs/backlog/B302-the-ships-wood-looks-like-wood.md` |
| B303 | The frame rate from the ship's wheel is within a tenth of the raft's: her hull in the water costs 21% of the frame (found by B261) | S | done | builder (pc) | B261 |  | `docs/backlog/B303-the-ships-frame-rate.md` |
| B304 | No thin dark pole stands over a dock's post: the kit's post scales its wet sleeve twice (found by the PC) | S | done | builder (pc) |  |  | `docs/backlog/B304-no-dark-pole-over-a-dock-post.md` |
| B305 | Water the ship takes in is seen in her lower deck, and she rides lower for it (the user) | M | ready | builder (pc) | B301 |  | `docs/backlog/B305-water-taken-in-is-seen-and-sinks-her-lower.md` |
| B306 | A gangway from the dock to the ship, in place of a 70 m swim (the user) | S | ready | builder (pc) | B282 |  | `docs/backlog/B306-a-gangway-to-the-ship.md` |
| B262 | The wheel on the wheel deck steers the ship and holds where it is left (the user) | S | ready | builder (pc) | B261 |  | `docs/backlog/B262-the-wheel.md` |
| B273 | The ship under oars in the core: one player's speed, turning and stopping by oars, making way upwind where her sails fail: B263's half that needs no Unity (the user) | M | done | builder (pc2) | B270 |  | `docs/backlog/B273-the-ships-oars-in-the-core.md` |
| B274 | Buoyancy acts where the water pushes on each face, not at its middle: no false turn at rest (found by B269) | S | blocked | builder (pc2) | B270 |  | `docs/backlog/B274-buoyancy-where-the-water-pushes.md` |
| B277 | The ship in heavy weather, measured in the core: her roll, her heel under sail, what a gale and a great storm do to her, and the choices for the user | S | done | builder (pc2) | B273 |  | `docs/backlog/B277-the-ship-in-heavy-weather.md` |
| B278 | The ship's speed has a limit: the waves she makes hold her near 12 knots, where she now makes 20 to 44 in a gale (found by B277) | S | done | builder (pc2) | B273 |  | `docs/backlog/B278-the-ships-speed-has-a-limit.md` |
| B279 | How the ship rides in heavy weather: her roll, whether sails lean her or reefing is the warning, lids on the oar ports or water through them, and what a great storm costs her (measured by B277) | S | done | user |  |  |  |
| B280 | The ship leans under her sails and shuts her oar ports in a sea, her roll and a storm's cost left as they are: each a number that can be tuned (the user) | M | done | builder (pc2) | B278 |  | `docs/backlog/B280-the-ship-leans-under-sail-and-shuts-her-ports.md` |
| B281 | The ship can be rowed in a fresh sea (her oar ports higher) and a strong wind warns before it puts her rail under (found by B280) | S | done | builder (pc2) | B280 |  | `docs/backlog/B281-oars-that-work-in-a-fresh-sea.md` |
| B283 | The ship's speed across the wind is the plan's 9.4 knots again (it slid to 8.0 a tenth at a time), and her speeds are judged against the plan (found by the curator) | S | done | builder (pc2) | B281 |  | `docs/backlog/B283-the-ships-speed-across-the-wind.md` |
| B263 | Many oars worked from one rowing place on the lower deck; more players add power (the user) | M | ready | builder (pc) | B261, B273 |  | `docs/backlog/B263-many-oars-from-one-rowing-place.md` |
| B264 | Rope ladders up the masts and a crow's nest to stand in (the user) | M | ready | builder (pc) | B261 |  | `docs/backlog/B264-rope-ladders-and-the-crows-nest.md` |
| B265 | The ship's inside: no sea within the hull, light below, the cabin's beds and portholes (the user) | M | ready | builder (pc) | B261, F07 |  | `docs/backlog/B265-the-ships-inside.md` |
| B258 | Seated at the oars, the thighs clear of the cross beam (the body guard fails at random) | S | done | builder (mac) |  |  | `docs/backlog/B258-the-seated-oars-clear-of-the-beam.md` |
| B247 | A bigger, faster three-masted ship for playing together, from the debug menu (the user, 0.0.10) | M | done | builder (pc) | B249 |  | `docs/backlog/B247-a-three-masted-ship.md` |
| B253 | An autopilot on the boat: a peg by the tiller that holds the heading (the user) | S | done | builder (pc) |  |  | `docs/backlog/B253-an-autopilot.md` |
| B254 | The world own switches: a gong for the time of day, a storm shrine, a calm stone (the user) | M | done | builder (pc) |  |  | `docs/backlog/B254-the-world-s-own-switches.md` |
| B256 | Each of the ship masts its own sail, sheet and halyard (found by B247) | S | done | builder (pc) | B247 |  | `docs/backlog/B256-each-mast-its-own-sail.md` |
| B257 | The ship saved and loaded (found by B247) | S | done | builder (pc) | B247 |  | `docs/backlog/B257-the-ship-saved.md` |
| B246 | The rafts at the dock flicker fast and cannot be used with three players (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B246-the-dock-rafts-flicker.md` |
| B255 | A bell post at the dock end brings a raft when the berth is empty; replaces the moored rafts and the debug raft (the user) | M | done | builder (mac) |  |  | `docs/backlog/B255-a-boat-post-at-the-dock.md` |
| B242 | Much less fog: see about twice as far on clear and grey days (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B242-less-fog.md` |
| B239 | The horizon clean behind near things: no mud round a player or a tree (the user, 0.0.10) | M | done | builder (mac) |  |  | `docs/backlog/B239-the-horizon-behind-near-things.md` |
| B241 | Hands and legs aboard rethought: never inside the mast or the boat, the legs at the rudder (the user, 0.0.10) | M | done | builder (mac) |  |  | `docs/backlog/B241-hands-and-legs-rethought.md` |
| B251 | The body leg wrap replaced by a simple band in your colour; your own colour when you look down (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B251-the-body-s-wrap-and-colour.md` |
| B252 | Free hands: arms out in front, above, to the side on the trigger and bumper (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B252-free-hands-poses.md` |
| B249 | A simple Debug page in the pause menu, for a controller: a few one-press actions, the dials out of the game (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B249-the-debug-menu-in-the-menu.md` |
| B245 | No slowing in grass, barely uphill (at most 5%); no grass on the path (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B245-walking-slowed-at-most-15-percent.md` |
| B240 | Jump off the boat freely: a dive in deep water, else a hop off; the deck edge holds you a little (the user, 0.0.10) | S | done | builder (mac) |  |  | `docs/backlog/B240-jump-overboard-only-in-deep-water.md` |
| B243 | A flying mode for getting around, from the debug menu (the user, 0.0.10) | S | done | builder (mac) | B249 |  | `docs/backlog/B243-a-flying-mode.md` |
| B244 | A third-person view, from the menu (the user, 0.0.10) | M | done | builder (mac) | B249 |  | `docs/backlog/B244-a-third-person-view.md` |
| T45 | The Editor tests leave the log clean: the kit uses DestroyImmediate out of Play mode (found by the errors guard) | S | done | builder (pc) |  |  | `docs/backlog/T45-tests-that-leave-the-log-clean.md` |
| T46 | footing.mjs running line reads 0.84 on open ground: what does the run hit (found by B245) | S | blocked | builder (mac) |  |  | `docs/backlog/T46-footing-s-running-line.md` |
| T50 | Two players rafts 4 to 7 m apart at skip points in a calm (found by B91) | S | done | builder (mac) |  |  | `docs/backlog/T50-two-players-apart-at-skip-points-in-a-calm.md` |
| B250 | No error at Play start from Sky.NightSky in OnEnable (found by the Mac batch) | S | done | builder (pc) |  |  | `docs/backlog/B250-no-errors-at-play-start.md` |
| T41 | The Mac scene rebuild rewrites Kit resin.mat by a float rounding (found by the Mac batch) | S | done | builder (mac) |  |  | `docs/backlog/T41-the-mac-rebuild-rewrites-kit-resin.md` |
| B75 | Picking up the mast and where it goes are obvious: the aim ring finds it where it lies; holding it, the aim ring shows on its socket on the raft, and logs show their empty places (the user's playtest) | S | done | builder (mac) |  |  | `docs/backlog/B75-the-mast-goes-here.md` |
| B76 | Run while carrying a log, the mast or flax, a little slower than empty-handed (the user's playtest) | S | done | builder (mac) |  |  | `docs/backlog/B76-run-while-carrying.md` |
| B79 | Jump between the dock and the boat: a jump onto the dock from aboard, a real jump off the dock, never a dive into the dock (the user's playtest) | S | done | builder (mac) |  |  | `docs/backlog/B79-jump-between-dock-and-boat.md` |
| B84 | Looking down at your own body looks right: no seeing into the wrap or the legs; first person only (the user) | S | done | builder (mac) |  |  | `docs/backlog/B84-looking-down.md` |
| B86 | Waist-deep water does not flip between wading and swimming with each wave | S | done | builder (mac) |  |  | `docs/backlog/B86-waist-deep.md` |
| B77 | See past the sail: aboard, the sail goes see-through (dithered) where it blocks the way ahead, for your own view only (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B77-see-past-the-sail.md` |
| B78 | Lightning lights its own cloud, not the whole sky, and no strobing when the game runs faster (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B78-lightning-not-the-whole-sky.md` |
| B80 | Wading sounds like wading: a low swish and slosh in the shallows in place of the tinkling (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B80-wading-sounds-right.md` |
| B187 | A beached boat can be got off the shore: rowing astern or a push (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B187-a-beached-boat-can-be-got-off.md` |
| B192 | Black gaps in the waves seen from the deck, now and then (the user's playtest) | S | done | builder (pc) | B178 |  | `docs/backlog/B192-black-gaps-in-the-near-waves.md` |
| B185 | By day the horizon is not a uniform grey band: the sky and clouds reach down to the sea (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B185-the-day-horizon-not-a-grey-band.md` |
| B186 | The sail does not flip-flop side to side (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B186-the-sail-does-not-flip-flop.md` |
| B191 | The rudder stays where you leave it (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B191-the-rudder-stays-where-you-leave-it.md` |
| B193 | Far foam sits on the waves you see, not on waves not drawn (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B193-far-foam-on-the-waves-you-see.md` |
| B194 | The far clouds are not streaked (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B194-far-clouds-not-streaked.md` |
| B196 | The fire's glow is a sphere only in haze, not on a clear night (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B196-the-fire-glows-only-in-haze.md` |
| B188 | The stars turn the same way as the sun (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B188-the-stars-turn-with-the-sun.md` |
| B189 | A storm's rain, wind and waves agree (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B189-a-storm-s-rain-wind-and-waves-agree.md` |
| B197 | Win back the frame rate lost since B181 (about 15%, likely the spare rafts) | S | done | builder (pc) |  |  | `docs/backlog/B197-the-frame-rate-lost-since-b181.md` |
| B198 | The open canoe does not hide the sea beyond it | S | done | builder (pc) |  |  | `docs/backlog/B198-the-canoe-hides-the-sea-beyond-it.md` |
| B199 | No thin even grey strip above the sea under overcast | S | done | builder (pc) |  |  | `docs/backlog/B199-a-thin-grey-strip-under-overcast.md` |
| B203 | No Render Graph errors in a Play run | S | done | builder (pc) |  |  | `docs/backlog/B203-render-graph-errors-in-every-play-run.md` |
| B204 | Far spray reads as mist, not grey balls | S | done | builder (pc) |  |  | `docs/backlog/B204-far-spray-reads-as-mist.md` |
| T25 | A storm brought to you at sea, and a film of the far sea from the deck | S | done | builder (pc) |  |  | `docs/backlog/T25-a-storm-brought-to-you-at-sea.md` |
| T27 | The picture tools draw the world players get, and a build or an Editor opening leaves the tree clean | S | done | builder (pc) |  |  | `docs/backlog/T27-picture-tools-draw-the-world-players-get.md` |
| B195 | Sitting does not race with the waves (the user's playtest) | S | done | builder (mac) |  |  | `docs/backlog/B195-sitting-does-not-race-with-the-waves.md` |
| B190 | Better sounds aboard: rowing a splash, the sail, footsteps on wood (the user's playtest) | S | done | builder (mac) |  |  | `docs/backlog/B190-better-sounds-aboard.md` |
| T26 | A relaunched Editor does not hang on Recovering Scene Backups | S | done | builder (mac) |  |  | `docs/backlog/T26-the-editor-hangs-recovering-backups.md` |
| B200 | The village canoe gets its outrigger, so it cannot roll over | M | done | builder (mac) |  |  | `docs/backlog/B200-the-canoe-gets-its-outrigger.md` |
| B202 | The core canoe rolls as the one in play does | S | done | builder (mac) |  |  | `docs/backlog/B202-the-core-canoe-rolls-as-in-play.md` |
| B201 | A seated paddler holds on to about 50 degrees of heel | S | done | builder (mac) |  |  | `docs/backlog/B201-a-seated-paddler-holds-on.md` |
| T24 | The Game view speaker gizmos do not show in films | S | done | builder (mac) |  |  | `docs/backlog/T24-no-speaker-gizmos-in-films.md` |
| T35 | Why the quick run storm scene moved (4 m against 28) | S | done | builder (pc) |  |  | `docs/backlog/T35-the-quick-run-s-storm-scene-moved.md` |
| B226 | A raft tied up when saved loads tied | S | done | builder (pc) |  |  | `docs/backlog/B226-a-tied-raft-loads-tied.md` |
| T34 | New plant and roof shapes are built before they are first seen | S | done | builder (pc) |  |  | `docs/backlog/T34-new-shapes-built-off-the-main-thread.md` |
| T33 | Lint: nothing that touches Unity in a field initializer | S | done | builder (pc) |  |  | `docs/backlog/T33-lint-unity-in-field-initializers.md` |
| T31 | A rebuilt scene draws the beach view as fast as the old one | S | done | builder (pc) |  |  | `docs/backlog/T31-a-rebuilt-scene-draws-the-beach-slower.md` |
| B232 | The boats, the wreck and the carried things take the kit materials (the user audit) | M | done | builder (pc) |  |  | `docs/backlog/B232-boats-and-carried-things-from-the-kit.md` |
| B233 | The village other built things are made of the kit parts: flax rack, loom, mast, torches, shrine, hut walls, mould tub (the user audit) | M | done | builder (pc) | B232 |  | `docs/backlog/B233-the-village-s-other-things-from-kit-parts.md` |
| B234 | Walk into the huts, and the huts bigger (the user) | M | done | builder (pc) | B233 |  | `docs/backlog/B234-walk-into-the-huts.md` |
| B235 | The low sun orange-red, still a crisp disc (the user, on H03) | S | done | builder (pc) |  |  | `docs/backlog/B235-the-low-sun-orange-red.md` |
| H03 | The sun low down a clear disc and the pole star easy to find, to steer by - the Unity half: the low sun disc and the pole star with its pointers drawn to steer by (its core part merged) | S | done | builder (pc) | H01 |  | `docs/backlog/H03-sun-and-pole-star-to-read.md` |
| B114 | Islands bend the swell: a lee behind, crossing seas beside, so land is felt before it is seen - the Unity half: the bent swell wired into SeaWaves and the sea shader (its core part merged) | M | done | builder (pc) | H02 |  | `docs/backlog/B114-islands-bend-the-swell.md` |
| B115 | A storm's swell arrives before the storm, from its quarter: an early warning - the Unity half: the storm swell wired into SeaWaves, seen and felt before the storm (its core part merged) | S | done | builder (pc) | H02, B105 |  | `docs/backlog/B115-a-storms-swell-comes-first.md` |
| B103 | Gusts you see coming as a dark band racing over the water; a strong one throws an empty-handed player off, holding on keeps you aboard (the user) | S | done | builder (pc) |  |  | `docs/backlog/B103-gusts-you-see-coming.md` |
| T36 | Arriving at an island in a build: the slowest frames measured, and the tree sort and collision shape off that frame (found by T34) | M | done | builder (pc) |  |  | `docs/backlog/T36-arriving-at-an-island-in-a-build.md` |
| T37 | The tools clean up after themselves: a stopped compile or build ends its own work, no stray run file (found by the PC batch 8) | S | done | builder (pc) |  |  | `docs/backlog/T37-tools-clean-up-after-themselves.md` |
| B237 | The boats, the wreck and the carried things made of kit parts, not bare cubes and cylinders (found by B232) | M | ready | builder (pc) | B232 |  | `docs/backlog/B237-boats-and-carried-things-of-kit-parts.md` |
| T40 | The view kept out of the raft logs when swimming under it in the bigger swell (found by B114) | S | done | builder (mac) |  |  | `docs/backlog/T40-the-view-out-of-the-raft-s-logs.md` |
| B116 | A swell running under a glass calm: the mirror heaving slowly, the oily calm (the user) | S | ready | builder (pc) | H02, B90, F06 |  | `docs/backlog/B116-swell-under-a-calm.md` |
| B238 | A low sun that glows, squashed and soft-edged, not a flat brown circle (the user, on B235) | S | ready | builder (pc) | B235, F06 |  | `docs/backlog/B238-a-low-sun-that-glows.md` |
| B118 | The swell's long crests seen in a breeze, not only felt (found by H02) | S | ready | builder (pc) | F06 |  | `docs/backlog/B118-swell-crests-readable.md` |
| B159 | A storm's own light: a cold colour grade and the near crests clear (the storm sea study) | S | ready | builder (pc) | F06 |  | `docs/backlog/B159-a-storm-s-own-light-a-cold-colour-grade.md` |
| B160 | Spray clouds off breaking crests, and plumes where waves hit cliffs (the storm sea study) | M | ready | builder (mac) | B157, F06 |  | `docs/backlog/B160-spray-clouds-off-breaking-crests-and-plu.md` |
| B161 | A breaking crest that leans over (a faked curl) (the storm sea study) | M | ready | builder (mac) | B157, F06 |  | `docs/backlog/B161-a-breaking-crest-that-leans-over-a-faked.md` |
| B111 | The fog bank seen rolling in from clear water: a grey wall on the horizon that comes and swallows the islands (the user) | M | ready | builder (mac) | B66, F06 |  | `docs/backlog/B111-the-fog-bank-rolls-in.md` |
| B67 | Steering by sound in fog: the surf, the horn and the village heard from their true direction | S | blocked | builder (mac) | B66, B64, B272 |  | `docs/backlog/B67-steering-by-sound.md` |
| B271 | A far boat and loose things ride the sea where they are, not the host's sea: with the host in clear water a raft in a storm 25 km off rides 3.2 to 3.7 m waves where its own sea is 4.5 to 5.7 m (found by B145) | M | later | builder (pc) |  |  |  |
| B272 | In fog, how far the village fire and the reef's surf are heard: the fire is silent at 300 m, the surf at 150 m is 29 to 38 dB under the raft's own sounds and 58 degrees off on one bearing (found by B67, which waits on this) | S | decide | user |  | the user: should the fire be heard at 300 m in fog, and the surf at 150 m in near-calm water? |  |
| B145 | Two players far apart, one in a great storm: does the far raft ride the right waves on both machines? (the user) | S | done | builder (mac) |  |  | `docs/backlog/B145-two-players-far-apart.md` |
| B91 | The masthead pennant moves on every player's screen, not only the one sailing the raft (found by B87) | S | done | builder (mac) |  |  | `docs/backlog/B91-pennant-for-the-crew.md` |
| B128 | The village smoke thins and bends, not a waterspout; cloud edges not dotted (found filming) | S | ready | builder (pc) | F06 |  | `docs/backlog/B128-the-village-smoke-a-column-not-a-waterspout.md` |
| B121 | No dark dashes on the glass near the horizon; stars as bright at the sides of a wide view (found by B90) | S | ready | builder (pc) | F06 |  | `docs/backlog/B121-glass-horizon-dashes.md` |
| B69 | The Editor's view out of Play mode has drifted from the game's again (sky 2.7 a pixel, the sea's colour 10 to 14, against 0.5 and 1.5 when B58 finished), and the console shows a Render Graph error and a null reference in the reflection probe round entering and leaving Play mode | S | ready | builder (pc) | B58 |  | `docs/backlog/B69-editor-view-drift.md` |
| B71 | A 51 ms hitch about two minutes before a storm reaches the village (in the Editor; likely the wind stepping up), and 57 to 64 ms when a tool sets the weather: find and smooth it, judged in a build | S | ready | builder (pc) | B56 |  | `docs/backlog/B71-hitch-before-a-storm.md` |
| B110 | The scripted run does not hang on the order things are made; the mast scene works from either dock post (found by B66) | S | done | builder (mac) |  |  | `docs/backlog/B110-scripted-run-object-order.md` |
| B38 | The scripted run only marks the game as built once the build worked | S | done | builder (mac) |  |  | `docs/backlog/B38-built-only-if-built.md` |
| B228 | A wave master for each domain: far apart, each player masters their own sea (D19, the user) | M | ready | builder (pc) | B145, B171 |  | `docs/backlog/B228-a-wave-master-for-each-domain.md` |
| B229 | Wave masters meet and part without a jump (D19, the user) | M | ready | builder (pc) | B228 |  | `docs/backlog/B229-wave-masters-meet-and-part.md` |
| B275 | A joiner washed up goes from swimming to ashore, and both machines see the pennant the same way (fails on the tip; found by the Mac) | S | done | builder (mac) |  |  | `docs/backlog/B275-the-joiner-washed-up-comes-ashore.md` |
| B276 | The joiner's hour at the gong is the host's every time: the switches check stops failing at random (found by the Mac) | S | done | builder (mac) |  |  | `docs/backlog/B276-the-joiners-hour-at-the-gong.md` |
| B206 | The open-sea skip goes where storms come | S | done | builder (pc) |  |  | `docs/backlog/B206-the-open-sea-skip-goes-where-storms-come.md` |
| T29 | loom.mjs runs through: a woven sail let go at the mast stays fitted | S | done | builder (pc) |  |  | `docs/backlog/T29-loom-mjs-runs-through.md` |
| B129 | Clouds move smoothly, never jump (the user, watching the clips) | S | done | builder (pc) |  |  | `docs/backlog/B129-clouds-move-smoothly.md` |
| B208 | Hands on everything they hold: the oars, the lines, the tiller, the paddle (the user) | M | done | builder (mac) |  |  | `docs/backlog/B208-hands-on-everything-they-hold.md` |
| B218 | A rough sea shows it: whitecaps grow with the wind | S | done | builder (mac) |  |  | `docs/backlog/B218-a-rough-sea-shows-its-whitecaps.md` |
| B221 | Whitecaps halfway: split the difference (the user) | S | done | builder (mac) |  |  | `docs/backlog/B221-whitecaps-halfway.md` |
| B225 | Hurried, the strokes' sound and the bailing follow the drawn pace (found by B220) | S | done | builder (mac) | B220 |  | `docs/backlog/B225-hurried-strokes-sound-and-bail-at-the-plain-pace.md` |
| B220 | Bodies do not race when the passage is hurried (the user) | S | done | builder (mac) |  |  | `docs/backlog/B220-no-hurried-bodies.md` |
| B216 | Hands in the sand: kneel, move each hand with a stick, close it to take a handful (the user) | M | done | builder (mac) | B208, B209 |  | `docs/backlog/B216-hands-in-the-sand.md` |
| B217 | Hands ashore on what they work: the loom, the canoe yard, the log places, the mast lashings | S | done | builder (mac) |  |  | `docs/backlog/B217-hands-ashore-on-what-they-work.md` |
| B224 | The mould stamps a castle on a heap made by hand; prints keep the sand volume | S | done | builder (mac) |  |  | `docs/backlog/B224-the-mould-on-hand-made-heaps.md` |
| B230 | Another player bucket dips | S | done | builder (mac) |  |  | `docs/backlog/B230-another-player-s-bucket-dips.md` |
| B231 | A shelf of moulds by the village beach (the user) | S | done | builder (mac) |  |  | `docs/backlog/B231-a-shelf-of-moulds-by-the-beach.md` |
| T32 | sailing.mjs cross runs its legs side by side | S | done | builder (mac) |  |  | `docs/backlog/T32-the-core-crossings-run-side-by-side.md` |
| B210 | Win back the open sea frame rate (6.8 percent since the batch of T27) | S | done | builder (pc) |  |  | `docs/backlog/B210-the-open-sea-frame-rate-drop.md` |
| B207 | Sand that looks like sand: the wash ridges along the beach, grain, ripple marks (the user) | S | done | builder (pc) |  |  | `docs/backlog/B207-sand-that-looks-like-sand.md` |
| B209 | Sand that moves under your hands and feet near you, frozen into the beach when you leave (the user) | M | done | builder (pc) | B207 |  | `docs/backlog/B209-sand-that-moves-under-your-hands.md` |
| B211 | The stormy seas lie beyond the home horizon | S | done | builder (pc) |  |  | `docs/backlog/B211-the-stormy-seas-beyond-home-s-horizon.md` |
| T30 | The film camera keeps the raft in view | S | done | builder (pc) |  |  | `docs/backlog/T30-the-film-camera-keeps-the-raft.md` |
| B215 | Rafts moored at the village dock, for a second player to take (the user) | S | done | builder (pc) |  |  | `docs/backlog/B215-rafts-moored-at-the-village-dock.md` |
| B223 | The building kit: the village materials and parts, reused by every structure (the user) | M | done | builder (pc) |  |  | `docs/backlog/B223-the-village-s-building-kit.md` |
| B222 | The village dock is made of planks (the user) | S | done | builder (pc) | B223 |  | `docs/backlog/B222-the-dock-made-of-planks.md` |
| B212 | The home island plants drawn: ferns under the palms, fallen palms, bushes, the beach plants (the user) | M | done | builder (pc) |  |  | `docs/backlog/B212-the-home-island-s-plants-drawn.md` |
| B227 | In two players the host is put back aboard after a load | S | done | builder (pc) |  |  | `docs/backlog/B227-the-host-stays-aboard-after-a-load.md` |
| B130 | Taller grass, about knee height, and not in a grid: scattered, clumped, no rows (the user) | S | done | builder (pc) |  |  | `docs/backlog/B130-taller-grass.md` |
| B122 | A storm on the horizon reads as tall towers by day, not a grey ceiling or low veils (found filming) | S | done | builder (pc) |  |  | `docs/backlog/B122-a-storm-on-the-horizon-reads-as-towers-by-day.md` |
| B132 | One storm worth watching, not a crowd: light storms draw as showers, at most one or two towers in sight from home (found by B122) | S | done | builder (pc) |  |  | `docs/backlog/B132-one-storm-on-the-horizon.md` |
| B133 | Leaving the village under sail works again (it runs aground and goes backwards since the 7:00 start or the swell) | S | done | builder (mac) |  |  | `docs/backlog/B133-leaving-the-village-under-sail.md` |
| B123 | At a great storm's heart the sky closes all round: no blue or fair clouds beyond, no blocky white bits (found filming) | S | done | builder (pc) |  |  | `docs/backlog/B123-the-sky-at-a-great-storm-s-heart.md` |
| T38 | The two-player hands run reads the rafts 13 to 162 m apart: the host jump or a real lag (found by B230) | S | done | builder (mac) |  |  | `docs/backlog/T38-the-hands-run-s-raft-gap.md` |
| T39 | The core tests take 7 min on the Mac, not under a minute (found by the Mac batch) | S | done | builder (mac) |  |  | `docs/backlog/T39-the-core-tests-slow-on-the-mac.md` |
| B236 | A poured heap ready for a mould in 5 to 8 handfuls, not 40 (the user, on B224) | S | done | builder (mac) |  |  | `docs/backlog/B236-a-poured-heap-in-a-few-handfuls.md` |
| B135 | A great storm spreads wide: its deck and rain over tens of km, not a small dark cloud (found by B123) | M | ready | builder (mac) | F06 |  | `docs/backlog/B135-a-great-storm-spreads-wide.md` |
| B124 | Storm seas not white as snow: foam in streaks and on crests, dark water between (found filming) | S | done | builder (pc) |  |  | `docs/backlog/B124-storm-seas-not-white-as-snow.md` |
| B136 | The broad white smears and ice-like far patches in the gale film (the user): find the effect, make it fine spray and broken foam | S | done | builder (pc) |  |  | `docs/backlog/B136-the-gale-film-smears.md` |
| B125 | Rain falls along the wind, not fanning out like a jump to light speed (found filming) | S | done | builder (pc) |  |  | `docs/backlog/B125-rain-falls-not-a-jump-to-light-speed.md` |
| B126 | Lightning lights its cloud softly (no hard oval), and is bright and frequent at a great storm's heart (found filming) | S | done | builder (pc) |  |  | `docs/backlog/B126-lightning-s-glow-in-the-cloud-and-bright-at-the-heart.md` |
| B127 | No hard bright band where the sea meets the sky (found filming) | S | done | builder (pc) |  |  | `docs/backlog/B127-no-hard-bright-band-at-the-horizon.md` |
| B137 | A storm's cloud deck varies: no even grid of the same bumps from overhead to the horizon (the user) | S | done | builder (pc) |  |  | `docs/backlog/B137-a-storm-deck-that-varies.md` |
| B139 | No false reflection at the horizon: the sea's far strip takes the haze, not a copy of the sky (the user, after B127) | S | done | builder (pc) | B127 |  | `docs/backlog/B139-no-false-reflection-at-the-horizon.md` |
| B138 | The setting sun breaks through under a storm: where the horizon is clear, its light floods in under the deck (the user) | S | done | builder (pc) | B127, B139 |  | `docs/backlog/B138-the-sun-breaks-through-under-a-storm.md` |
| B146 | No hard-sided sectors along the horizon: the haze's colour changes smoothly with bearing (found checking B139) | S | done | builder (pc) |  |  | `docs/backlog/B146-no-hard-sectors-on-the-horizon.md` |
| B180 | A raft's position goes NaN in a two-player game: find why and mend it (found by B152) | S | done | builder (mac) |  |  | `docs/backlog/B180-a-raft-reads-nan-in-two-players.md` |
| B183 | The woven sail breaks the raft's mast in a moderate breeze: it should hold to a strong wind, with a warning first (found by B155) | S | done | builder (mac) |  |  | `docs/backlog/B183-the-woven-sail-breaks-the-mast-too-soon.md` |
| B205 | No error from the islands when the Scene view has no camera | S | done | builder (mac) |  |  | `docs/backlog/B205-islands-eyes-throws-with-no-scene-camera.md` |
| T28 | The crossing weather in play matches the core at the same hour | S | done | builder (mac) |  |  | `docs/backlog/T28-the-crossing-s-weather-in-play-matches-the-core.md` |
| B156 | The storm sea's green only in thin backlit crests, not wide emerald patches (found on B144's pictures) | S | done | builder (pc) | B144 |  | `docs/backlog/B156-storm-green-only-in-thin-crests.md` |
| B157 | Storm seas in long ridges, not lumps (the storm sea study) | S | done | builder (cloud) | B141 |  | `docs/backlog/B157-storm-seas-in-long-ridges-not-lumps.md` |
| B158 | Storm waves come in sets (the storm sea study) | M | done | builder (cloud) | B157 |  | `docs/backlog/B158-storm-waves-come-in-sets.md` |
| X03 | Whirlpools and rogue waves: in the game or not? (the storm sea study) | S | done | user (pc) |  |  | `docs/backlog/X03-whirlpools-and-rogue-waves-in-the-game-o.md` |
| B166 | One owner of the air (fog and haze set in one place, the look unchanged) (the architecture review) | M | done | builder (pc) | B164 |  | `docs/backlog/B166-one-owner-of-the-air-fog-and-haze-set-in-one.md` |
| B167 | One model of the air in every shader (far islands no longer float) (the architecture review) | M | done | builder (pc) | B166 |  | `docs/backlog/B167-one-model-of-the-air-in-every-shader-far-isl.md` |
| B168 | One distance policy and one far-shape drawer (the architecture review) | M | done | builder (pc) | B166 |  | `docs/backlog/B168-one-distance-policy-and-one-far-shape-drawer.md` |
| B169 | One seeded hash for the whole game, the same numbers (the architecture review) | S | done | builder (cloud) |  |  | `docs/backlog/B169-one-seeded-hash-for-the-whole-game-the-same.md` |
| B170 | The player's intent as data, then the player's file split (the architecture review) | M | done | builder (pc) |  |  | `docs/backlog/B170-the-player-s-intent-as-data-then-the-player.md` |
| B172 | The weather's rules out of the sky into the core (the architecture review) | M | done | builder (cloud) |  |  | `docs/backlog/B172-the-weather-s-rules-out-of-the-sky-into-the.md` |
| B173 | The save as a plain snapshot the core can test (the architecture review) | M | done | builder (cloud) |  |  | `docs/backlog/B173-the-save-as-a-plain-snapshot-the-core-can-te.md` |
| B174 | The view stays out of the raft when swimming beside her after a storm (found by B158) | S | done | builder (pc) | B158 |  | `docs/backlog/B174-the-view-stays-out-of-the-raft-after-a-storm.md` |
| B175 | The world's radius as one dial, behind one world-shape port: low islands found by sailing, high ones seen from far off (the user) | M | done | builder (pc) | B168 |  | `docs/backlog/B175-low-islands-are-found-by-sailing.md` |
| B176 | Hurrying a passage shows in the world: the wake and wind lines stretch, the sound lifts (B131's part 3) | S | done | builder (mac) | B131 |  | `docs/backlog/B176-hurrying-shows-in-the-world.md` |
| B178 | Black shapes on the horizon: find what changed and mend it (the user's playtest, a regression) | S | done | builder (pc) |  |  | `docs/backlog/B178-black-shapes-on-the-horizon.md` |
| B177 | The trees answer the wind's strength: a breeze a little, a gale the trunks bent and the fronds all swept to one side (the user) | S | done | builder (pc) | B165 |  | `docs/backlog/B177-the-trees-answer-the-wind-s-strength.md` |
| B179 | Water running up the beach in an uneven sheet, not a straight cut line (the user's playtest) | S | done | builder (pc) |  |  | `docs/backlog/B179-water-running-up-the-beach.md` |
| B181 | A new world is 600 km round, so low islands are found by sailing (the user) | S | done | builder (pc) | B175 |  | `docs/backlog/B181-a-world-of-600-km.md` |
| B182 | A raft of your own in a two-player game, from the debug panel, so players can sail apart (the user) | S | done | builder (pc) |  |  | `docs/backlog/B182-a-boat-of-your-own-in-two-players.md` |
| B184 | Saved aboard your own raft, loaded aboard it (found by B182) | S | done | builder (pc) | B182 |  | `docs/backlog/B184-saved-aboard-your-own-raft.md` |
| X02 | Who makes the waves when players are far apart: decided, each player the wave master of their own domain (D19) | S | done | user (pc) | B145 |  | `docs/backlog/X02-who-makes-the-waves-in-multiplayer.md` |
| B140 | In a gale no soft round spray specks, and a slamming raft's wake a narrow trail, not a wide lacy patch (the user, after B136) | S | done | builder (pc) |  |  | `docs/backlog/B140-gale-specks-and-wake.md` |
| B141 | The biggest great storms raise 10 m seas, in the open sea too (the user) | S | done | builder (cloud) |  |  | `docs/backlog/B141-great-storms-reach-10-m.md` |
| B142 | Storms come at uneven times, not on an exact beat, always from the seed (the user) | S | done | builder (cloud) |  |  | `docs/backlog/B142-storms-at-uneven-times.md` |
| B144 | Green light through a storm sea's waves: the gale's water greener between the crests (the user) | S | done | builder (pc) |  |  | `docs/backlog/B144-green-in-storm-water.md` |
| B143 | Palm leaves that look like palm leaves: structure from above and variety (the user) | S | done | builder (pc) |  |  | `docs/backlog/B143-palm-leaves-with-structure.md` |
| B89 | Tall clouds are drawn in flat blocks with hard vertical streaks: make them billow like the low ones | S | done | builder (pc) |  |  | `docs/backlog/B89-tall-clouds-blocky.md` |
| B120 | Sit anywhere and lie down: one rest key (crouch moving, sit still, on an edge legs over; again to lie back) (the user) | M | done | builder (mac) |  |  | `docs/backlog/B120-sit-and-lie-down.md` |
| B131 | Sit down together to hurry a long passage: everyone aboard sitting speeds the game up, any danger or anyone standing stops it (the user) | M | done | builder (mac) | B120 |  | `docs/backlog/B131-sit-to-hurry-the-passage.md` |
| B113 | The wet sand's compute shader warning (_SeaBed not set) in the build | S | done | builder (mac) |  |  | `docs/backlog/B113-wet-sand-warning.md` |
| B134 | The starting raft capsizes within a second when you start aboard (found by the Mac): bisect, fix, and a check that catches it | S | done | builder (mac) |  |  | `docs/backlog/B134-the-starting-raft-capsizes.md` |
| B41 | The view never goes inside the raft, swimming beside it or hanging on its side (B34 folded in) | S | done | builder (mac) |  |  | `docs/backlog/B41-view-inside-the-raft.md` |
| B37 | Using a skip point puts the raft on the water where it is, not at a fixed height (it can be thrown out of a high sea) | S | done | builder (mac) |  |  | `docs/backlog/B37-skip-raft-height.md` |
| B63 | Small fixes found by sound: a new game after the storm skip point lets the storm go; birds far from their island cry too | S | done | builder (mac) | B05 |  | `docs/backlog/B63-small-fixes-from-sound.md` |
| B58 | The Editor's view looks like the game when it is not playing: today the sea is milky, spikes stand in the near water and the clouds are blocky (the user, 2026-11-17) | S | done | builder (pc2) |  |  | `docs/backlog/B58-the-editor-view-looks-right.md` |
| B64 | Voices carry by distance alone and the storm drowns them out: no turning the weather down while a crew mate speaks; get close or use the horn | S | done | builder (pc) | B05 |  | `docs/backlog/B64-voices-by-distance.md` |
| B01 | The scripted run sails the whole first crossing and says how long it took | S | done | builder |  |  | `docs/backlog/B01-tour-the-first-crossing.md` |
| B22 | The first crossing takes about six minutes | S | done | builder | B01 |  | `docs/backlog/B22-the-first-crossing-in-six-minutes.md` |
| B02 | Two players build the raft together | M | done | builder |  |  | `docs/backlog/B02-two-build-the-raft.md` |
| B19 | The view is never inside your own body | S | done | builder |  |  | `docs/backlog/B19-view-clear-of-the-body.md` |
| B27 | Two on a deck: the crew's weight tips the boat, and nobody stands inside anybody | M | done | builder |  |  | `docs/backlog/B27-crew-weight-and-room.md` |
| B04 | Getting back aboard after falling in | S | done | builder |  |  | `docs/backlog/B04-back-aboard.md` |
| B16 | Saves you can trust | S | done | builder |  |  | `docs/backlog/B16-saves-to-trust.md` |
| B14 | Settings: sound, mouse, screen size; kept between runs | M | done | builder |  |  | `docs/backlog/B14-settings.md` |
| B15 | The menu works with a gamepad, the join code too | S | done | builder | B14 |  | `docs/backlog/B15-menu-by-pad.md` |
| B08 | The aim ring shows what your hand is about to grab | S | done | builder |  |  | `docs/backlog/B08-ring-says-what.md` |
| B17 | Frame rate measured with everything in | S | done | builder |  |  | `docs/backlog/B17-frame-rate-again.md` |
| B20 | Housekeeping: boat speed tables rerun, glossary in order, stale docs | S | done | builder |  |  | `docs/backlog/B20-housekeeping.md` |
| B03 | Tying the raft up at the dock | M | done | builder |  |  | `docs/backlog/B03-tying-up.md` |
| B35 | A steady wind carries the first trip to the village whatever the weather | S | done | builder |  |  | `docs/backlog/B35-the-first-crossings-wind.md` |
| B36 | A visible rudder, so you can see which way you are steering | S | done | builder |  |  | `docs/backlog/B36-the-rudder-seen.md` |
| B42 | One game clock that everything tells the time by, with a source a test can swap in and a speed multiplier, so the scripted play-through gives the same numbers every run and can run faster | L | done | builder |  |  | `docs/backlog/B42-the-same-run-twice.md` |
| B46 | Running the game faster gives the same result, not just nearly: the first trip takes 4 s longer at 2, 8 and 16 times speed, because the player's own movement and weight on deck are worked out once a frame, not once a physics step (the builder's reading, not proved) | M | later | builder | B42 | a spec; found by B42, docs/backlog/LOG.md |  |
| B43 | Timing you can tune: how long a day is and when storms come, as a few numbers in one place | M | done | builder | B42 |  | `docs/backlog/B43-timing-you-can-tune.md` |
| B44 | The game runs well on the Mac's graphics chip (27 to 33 frames a second today) with the same look: find where each frame goes and cut it; lower-detail settings only as a fallback | L | done | mac |  |  | `docs/backlog/B44-fast-on-the-mac.md` |
| B94 | Wet sand where the waves reach, drying back; footprints the sea takes (the user) | S | done | builder (mac) |  |  | `docs/backlog/B94-wet-sand-and-footprints.md` |
| B99 | Sandcastles: scoop a mound with an empty hand, stamp a castle with a mould, knock it down, the sea takes it (the user) | M | done | builder (mac) | B94 |  | `docs/backlog/B99-sandcastles.md` |
| B100 | The path is the quick way: pace follows the ground and the climb, so the switchbacks beat cutting straight up (the user) | S | done | builder (mac) | B81 |  | `docs/backlog/B100-the-path-is-the-quick-way.md` |
| B101 | From home, a storm in sight only about a third of the time, not nearly always (the user) | S | done | builder (pc) | B55 |  | `docs/backlog/B101-fewer-storms-in-sight.md` |
| B102 | A raft tied at the village dock rides out any storm: rocks, never capsizes or breaks loose (the user) | S | done | builder (mac) |  |  | `docs/backlog/B102-safe-at-the-dock.md` |
| B104 | Under water the world goes quiet: about 12 dB down, muffled, your own bubbles (the user) | S | done | builder (mac) |  |  | `docs/backlog/B104-quiet-under-water.md` |
| B105 | Storms drift with the wind, so you watch one roll in; never over home waters (the user) | S | done | builder (pc) | B101 |  | `docs/backlog/B105-storms-drift-with-the-wind.md` |
| B106 | A new world begins about 7:00, so the first landing is in daylight (the user) | S | done | builder (mac) |  |  | `docs/backlog/B106-the-world-begins-at-seven.md` |
| B107 | Great storms have both the stronger wind and the 6 to 8 m seas (the user) | S | done | builder (pc) |  |  | `docs/backlog/B107-great-storms-wind-and-seas.md` |
| B108 | Lightning varies by storm: none in a weak squall, often in a great storm (the user) | S | done | builder (pc) |  |  | `docs/backlog/B108-lightning-varies-by-storm.md` |
| B109 | Every storm has its own id (two sites can share one today, found by B105) | S | done | builder (pc) | B105 |  | `docs/backlog/B109-storm-ids-unique.md` |
| B112 | The raft keeps its way in the new swell (it loses way under sail since H02: leaving the village went backwards) | S | done | builder (pc) |  |  | `docs/backlog/B112-sailing-in-the-swell.md` |
| B117 | A second, weaker swell from another quarter, so steering by the swell takes learning (the user: later) | S | later | builder (pc) | H02 |  |  |
| B119 | A dial for the swell: 1 as now, 0 off, with the weather settings (the user) | S | done | builder (pc) |  |  | `docs/backlog/B119-a-dial-for-the-swell.md` |
| P01 | Andrew plays the game for twenty minutes and says what he found | S | done | user | B36 |  |  |
| D01 | Decided: a new game makes sure the first thing you do is reach the village by the starting wind blowing until you land, and a gust that snaps the mast near the dock so you row in for repairs (built by B39) | S | done | user |  |  |  |
| H02 | A swell to steer by: on a crossing a long swell runs steady from one quarter, felt in the boat and seen on the water (the user, H01) | S | done | builder (pc) | H01 |  | `docs/backlog/H02-the-swell-to-steer-by.md` |
| B90 | A glass sea at night is a mirror: the stars clear in it, near-mirror reflection on glass only (the user) | S | done | builder (pc) | B74 |  | `docs/backlog/B90-glass-stars-streaks.md` |
| B92 | Palms sit in the ground: trunk foot darker into the earth, a soft dark patch round it, fronds' undersides darker, a little more shade (the user) | S | done | builder (pc) | B85 |  | `docs/backlog/B92-palms-sit-in-the-ground.md` |
| B93 | The island's ground has layers, not one flat green: lush hollows, dry ridges, bare earth, rock, soft patches (the user) | S | done | builder (pc) |  |  | `docs/backlog/B93-ground-layers.md` |
| B95 | Plants of the beach: creeping vines, sea grass, a tide line of driftwood and shells (the user) | S | done | builder (pc) |  |  | `docs/backlog/B95-beach-plants.md` |
| B96 | Plants inland: bushes, flowering ones, screwpines on stilt roots, ferns in the valleys (the user) | S | done | builder (pc) | B95 |  | `docs/backlog/B96-inland-plants.md` |
| B97 | Palms of every age and height, in groves, not stamped out (the user) | S | done | builder (pc) | B92 |  | `docs/backlog/B97-palms-varied-in-groves.md` |
| B98 | Grass in a shader on the GPU: wind-driven bands across all the grass, a gust runs over the hill, and shell grass near you (the user) | S | done | builder (pc) | B93 |  | `docs/backlog/B98-grass-near-you.md` |
| B39 | The first trip always ends at the village: the gentle starting wind holds until you have landed, and close to the dock a huge gust (with a warning sign, the same every game) snaps the mast so you row in, where a new mast is waiting | M | done | builder | B35, B43 |  | `docs/backlog/B39-the-first-landing.md` |
| B48 | Storms can reach the islands (today none ever passes over the village or the starting island, because the weather systems keep to fixed tracks that miss home) | M | done | builder | B43 |  | `docs/backlog/B48-storms-reach-the-islands.md` |
| B50 | Days of 20 minutes and a storm about every day and a half (every 30 minutes of play), some by day and some by night, most of them light (rain) and now and then a great one (huge waves, lightning), with a dial for how fierce; plus the stormy seas, one region where storms are nearly constant; every number a setting | L | done | builder (pc) | B48, B43 |  | `docs/backlog/B50-a-storm-every-day-and-a-half.md` |
| B51 | The birds keep their daily round in a 20-minute day: today their flight out and home fills the whole day | S | done | builder (mac) | B50 |  | `docs/backlog/B51-birds-in-a-short-day.md` |
| B52 | With a storm every half hour, what happens to a raft tied at the dock and a player standing on it: today it tips 37 to 81 degrees and throws an empty-handed player off a minute before each storm (closed by the user, 2026-11-17) | M | done | builder | B50 |  |  |
| B06 | Surf that is real waves: they crest and crash coming in, and the boat feels them | L | done | builder (pc) |  |  | `docs/backlog/B06-surf-that-is-waves.md` |
| B53 | The lagoon is calm: inside the reef the open sea's waves are as high as outside today (the reef keeps only the breaking waves down) | M | done | builder (pc) | B06 |  | `docs/backlog/B53-the-lagoon-is-calm.md` |
| B54 | The first trip's straight line crosses the reef top where the surf now breaks: in one of three scripted runs the raft turned broadside and spun 35 m from the dock and took a minute longer (closed by the user, 2026-11-17) | S | done | builder | B06 |  |  |
| B07 | The storm looks like a storm | M | done | builder (pc) |  |  | `docs/backlog/B07-the-storm-looks-it.md` |
| B55 | Peaceful home waters: no storm comes overhead near the home island (but for the first trip's gust), while storms stand on the horizon often enough to be watched and learned from | M | done | builder (pc) | B50 |  | `docs/backlog/B55-peaceful-home-waters.md` |
| W01 | A kind of weather is one pattern: its settings, sharing, saving, forecast and warning signs declared once, so calm and fog are mostly their own numbers (storms, home waters, stormy seas and breezes moved onto it) | M | done | builder (mac) | T08, B61 |  | `docs/backlog/W01-a-kind-of-weather.md` |
| B59 | Calm, as weather: now and then the wind dies over a region for 4 to 8 minutes, with its warning signs (numbers, in the core) | S | done | builder (mac) | W01 |  | `docs/backlog/B59-glassy-calm.md` |
| B65 | The sea in a calm: glass, sharp reflections, only the swell; the wind coming back as dark water | S | done | builder (pc) | B59 |  | `docs/backlog/B65-the-sea-in-a-calm.md` |
| B73 | A skip point to the glass sea for playtests (Shift F9): the raft in a calm, pressed again for dusk, night, day | S | done | builder (pc) | B65 |  | `docs/backlog/B73-skip-to-the-glass-sea.md` |
| B74 | The glass sea reflects: the clouds and sky clearly but not as a full mirror, the stars at night, and far lightning only as a faint glow toward it | M | done | builder (pc) | B65 |  | `docs/backlog/B74-the-glass-sea-reflects.md` |
| B85 | Palm trunks drawn right (they look as if seen from inside, the user) | S | done | builder (pc) |  |  | `docs/backlog/B85-palm-trunks.md` |
| B87 | In a calm the sail hangs: no wind on it (today about 1 m/s from the sea's wind table, found by B73) | S | done | builder (pc) | B59 |  | `docs/backlog/B87-still-sail-in-a-calm.md` |
| B88 | Every world has its path and shrine (the path's planner finds none on 6 of 30 seeds, found by B81) | S | done | builder (pc) | B81 |  | `docs/backlog/B88-a-path-on-every-seed.md` |
| B60 | Fog, as weather: banks round dawn and after rain, light winds only, how far you can see (numbers, in the core) | S | done | builder (mac) | W01 |  | `docs/backlog/B60-fog.md` |
| B66 | How fog looks: the sea closes in to a few dozen metres, lights glow, things loom | M | done | builder (pc) | B60 |  | `docs/backlog/B66-how-fog-looks.md` |
| B62 | Rays at sunrise and sunset: the clouds' shadows thrown across the air and onto the high cloud, as in the user's photograph | M | done | builder (pc) |  |  | `docs/backlog/B62-rays-at-sunrise.md` |
| B68 | Rays at sunrise, second pass, like the user's photograph: rays with the sun just above the horizon behind cloud, bright rims on the puffy clouds, and no hatching or flicker in the rays | M | done | builder (pc) | B62 |  | `docs/backlog/B68-rays-second-pass.md` |
| B70 | Rays at sunrise, subtler, tested under a sky full of clouds like the user's photograph: one cloud casts a faint shaft, the open sky above keeps its colour | S | done | builder (pc) | B68 |  | `docs/backlog/B70-rays-subtler.md` |
| B72 | To look at later (the user, 2026-11-17, kept B70's faint rays): rays as deep as the photograph under a sky full of cloud without a lone patch casting a fan; the low-sun sky greyish-tan where the photograph's is deep blue; no view from the seed has a sky well covered in puffy cloud | M | later | builder (pc) | B70 | the user, when the sky is next looked at; B70's log entry and pictures (docs/backlog/pictures/B70/) |  |
| B61 | Land and sea breezes: near an island the wind blows off it at dawn and onto it in the afternoon, so a raft can sail out of the village at dawn | M | done | builder (mac) | B55 |  | `docs/backlog/B61-land-and-sea-breezes.md` |
| B56 | No 0.6-second freeze when the storm skip point puts the raft in the storm (the scripted run's slowest frame in the storm with empty hands is 611 ms) | S | done | builder (pc) |  |  | `docs/backlog/B56-no-freeze-at-the-storm.md` |
| B05 | Sound: what is missing, and levels by number | M | done | builder (pc) |  | the user's ears: built and measured, nobody has listened (docs/backlog/pictures/B05/) | `docs/backlog/B05-sound.md` |
| B34 | Hanging on to the raft's side in the storm, the view goes inside its logs | S | later | builder | B41 | folded into B41; closes with it |  |
| B33 | The raft stops dead in a light wind when old waves are still running from another direction | M | later | builder |  | a spec; found by B01, docs/backlog/LOG.md |  |
| B21 | Leaving the village under sail (the wind that brings you pins you there) (closed by the user, 2026-11-17) | M | done | builder |  |  |  |
| B28 | Voices and the horn heard by real people | S | blocked | user |  | two people on two machines |  |
| B284 | The water damps a boat's roll: eddies off the hull, not one fixed damping for every boat (the user's order: first) | S | ready | builder |  |  | `docs/backlog/B284-the-water-damps-the-roll.md` |
| B285 | The keel holds a boat across the wind: keels and the rudder are foils with lift, so leeway is small at speed (the user's order: second) | S | ready | builder | B284 |  | `docs/backlog/B285-the-keel-makes-lift.md` |
| B286 | Breaking crests come aboard: where the foam is, the sea pours in and knocks a small boat down (the user's order: third) | M | ready | builder | B285 |  | `docs/backlog/B286-breaking-crests-come-aboard.md` |
| B287 | A sea anchor for deep water: a cone on the anchor's line holds the bow into a storm (the user's order: fourth) | M | ready | builder | B286 |  | `docs/backlog/B287-a-sea-anchor.md` |
| B288 | Which boat lives in which sea: one table of every boat in every sea, held by a test (the user's order: last) | S | ready | builder | B287 |  | `docs/backlog/B288-which-boat-lives-in-which-sea.md` |
| B307 | The wind on a boat's hull as far as her sails are down; one rower still makes way into a fresh wind; a ship left beam-on in a great storm is lost in about ten minutes; a pump's stroke (the user) | M | doing | builder (pc) | B288 |  | `docs/backlog/B307-the-wind-on-the-hull-always.md` |
| B310 | A hand pump on the ship: a deck pump two hands work, that can save her in a great storm where buckets cannot (the user) | M | later | builder (pc) | B309 |  |  |
| B309 | The boat in water and weather merged and proved in Unity: the six core branches, crests breaking aboard in play, the sea anchor in the hand | M | later | builder (pc) | B307 |  | `docs/backlog/B309-the-boat-in-water-stack-in-unity.md` |
| B308 | The foam breaks a fresh sea more often than a strong one (1.7% against 1.4%): the foam's table by wind made to rise with the sea (found by B286) | S | later | builder (pc) |  |  |  |

## M2. A reason to go and a reason to come back

| ID | Task | Size | Status | Who | Needs | Waits on | Spec |
|---|---|---|---|---|---|---|---|
| B266 | How the canoe and then the ship are earned: the steps from the raft (the user: raft, then a canoe, then the ship) | M | done | user | B261 | the user: how each boat is earned (a proposal: D34, the canoe from the village, the ship from a great city's shipyard); until then the ship comes from the debug menu and the dock's bell |  |
| B83 | A torch to carry: take one from the village, it lights the dark, goes out in water and dies in rain, relit at a fire (the user) | M | done | builder (mac) |  |  | `docs/backlog/B83-a-torch-to-carry.md` |
| B162 | Whirlpools: a danger between islands, read by the foam - the Unity half: the whirlpools drawn and felt in play (its core part merged) | M | ready | builder (pc) | B157 |  | `docs/backlog/B162-whirlpools.md` |
| B163 | Rogue waves: rare, much higher, warned of by the sets (the user, X03) | M | ready | builder (mac) | B158 |  | `docs/backlog/B163-rogue-waves.md` |
| W11 | The sea is the same at x and at x less the world's width: the far swell and the islands' bent swell repeat (split from W02) | M | done | builder (mac) |  |  | `docs/backlog/W11-the-sea-repeats-round-the-world.md` |
| W12 | Sailors, boats and loose things are moved across the world's seam with no jump (split from W02) | S | later | builder (mac) | W11 |  |  |
| W13 | Two players either side of the world's seam see each other rightly (split from W02) | S | later | builder (mac) | W12, R03 |  |  |
| W02 | The world wraps east to west - check in play that sailing past the edge wraps, and close it (its core part merged) | S | later | builder (mac) | W11, W12, W13 |  | `docs/backlog/W02-the-world-wraps.md` |
| B214 | Rocks on the forest island: boulders, outcrops, scree, stones in the stream (the user) | S | done | builder (mac) |  |  | `docs/backlog/B214-rocks-on-the-forest-island.md` |
| B219 | No white streaks down the forest island cliffs (the user) | S | done | builder (pc) |  |  | `docs/backlog/B219-white-streaks-down-the-forest-cliffs.md` |
| B213 | The forest island own trees: pines, spruces, aspens and the growth under them (the user) | M | done | builder (pc) |  |  | `docs/backlog/B213-the-forest-island-s-own-trees.md` |
| B147 | The forest island: its place and its shape (the second island) | M | done | builder (cloud) |  |  | `docs/backlog/B147-the-forest-island-its-place-and-its-shape.md` |
| B148 | The forest island seen from far off: a dark peak under its own cloud (the second island) | S | done | builder (pc) | B147 |  | `docs/backlog/B148-the-forest-island-seen-from-far-off-a-dark-peak.md` |
| B149 | The forest island's ground: black sand, dark rock, moss and fern (the second island) | S | done | builder (pc) | B147 |  | `docs/backlog/B149-the-forest-island-s-ground-black-sand-dark-rock.md` |
| B150 | The tall forest: straight timber trees and the resin trees (the second island) | M | done | builder (pc) | B147 |  | `docs/backlog/B150-the-tall-forest-straight-timber-trees-and-the-re.md` |
| B151 | The waterfall and the stream (the second island) | M | ready | builder (mac) | B147 |  | `docs/backlog/B151-the-waterfall-and-the-stream.md` |
| B152 | Timber and resin to gather and bring home (the second island) | M | done | builder (mac) | B150, B180 |  | `docs/backlog/B152-timber-and-resin-to-gather-and-bring-home.md` |
| B153 | The village builds the canoe from what is brought (the second island) | M | done | builder (mac) | B152 |  | `docs/backlog/B153-the-village-builds-the-canoe-from-what-is-brough.md` |
| B154 | The old shrine and its carving (the second island) | S | ready | builder (mac) | B147, B151, B233 |  | `docs/backlog/B154-the-old-shrine-and-its-carving.md` |
| D05 | Decided: the village canoe, paddled, is how the crew gets to the forest island against the wind: the canoe, oars, the dawn breeze, or the island moved off the wind (found by B155) | S | done | user |  |  |  |
| B155 | The crossing to the forest island can be made and is worth making (the second island) | S | done | builder (mac) | B147, B148, D05, B183, B153, B200, B201, B202 |  | `docs/backlog/B155-the-crossing-to-the-forest-island-can-be-made-an.md` |
| B164 | Every island seen far off through its own haze, not lost in the fog at 2 km (found by B148) | S | done | builder (pc) | B148 |  | `docs/backlog/B164-every-island-seen-through-its-own-haze.md` |
| B165 | The forest's crowns and the palms' fronds move in the wind (found by B150, B143) | S | done | builder (pc) | B143, B150 |  | `docs/backlog/B165-trees-and-palms-move-in-the-wind.md` |
| B57 | Washed up, you keep half of what you carried, strewn along the shore where you come to | S | done | builder (mac) | B11, B09 |  | `docs/backlog/B57-washed-up-things.md` |
| W03 | The ice wall in the north: colder sea, fog and a towering cliff (split from W03: drifting ice and calving are W05) | M | ready | builder (pc) | W02 |  | `docs/backlog/W03-the-ice-wall.md` |
| W04 | The long sand coast in the south and its dunes (split from W04: the sandstorm is W06) | M | ready | builder (pc) | W02 |  | `docs/backlog/W04-the-sand-coast-and-storm.md` |
| W05 | Drifting ice and the ice wall calving, warned of (split from W03) | M | ready | builder (pc) | W03 |  | `docs/backlog/W03-the-ice-wall.md` |
| W06 | The sandstorm beyond the south coast that turns you back, warned of (split from W04) | M | ready | builder (pc) | W04 |  | `docs/backlog/W04-the-sand-coast-and-storm.md` |
| B82 | Rocks on the islands: boulders and outcrops on slopes, beaches and by the coming path, from the 5e game's if good (the user) | M | done | builder (pc) |  |  | `docs/backlog/B82-rocks.md` |
| B81 | A winding path up the home island's hill to a shrine at the top, to watch the storms and the sunrise from (the user) | M | done | builder (pc) | B82 |  | `docs/backlog/B81-the-path-to-the-shrine.md` |
| B11 | Losing the boat is not the end: you wash up, and the wreck stays where it sank | M | done | builder (mac) |  |  | `docs/backlog/B11-washed-up.md` |
| B09 | Flax: something to find on another island and carry home | M | done | builder (mac) |  |  | `docs/backlog/B09-something-to-carry.md` |
| B10 | The village weaves the flax into a bigger sail, and the raft is faster for it | L | done | builder (mac) | B09 |  | `docs/backlog/B10-the-village-makes.md` |
| K22 | The closed economy in the core: settlements make and use goods by their people's jobs, prices by stock against need, asks paid from the giver's chest, every coin counted (the user) | M | ready | builder |  |  | `docs/backlog/K22-the-closed-economy.md` |
| K23 | Home's sailcloth goes to market: home's weavers make sails from its flax, and the ship sells home's spare goods for it, a quarter to the crew (the user) | S | ready | builder | K22, B261 |  | `docs/backlog/K23-home-sails-its-sailcloth.md` |
| K24 | Far villages barter: over 40 km from a city no coins, asks paid in goods, each swap judged on its own, one good the markets want; the elders tell of them (the user) | M | ready | builder | K22 |  | `docs/backlog/K24-far-villages-barter.md` |
| G06 | Hired crew with jobs, skill and orders: bosun, deckhand, rower, lookout; orders by a word; wages that rise with skill (the user) | M | ready | builder | B262, B263 |  | `docs/backlog/G06-hired-crew-and-orders.md` |

## M3. Finding your way

| ID | Task | Size | Status | Who | Needs | Waits on | Spec |
|---|---|---|---|---|---|---|---|
| B13 | Smoke means a village: seen from afar, for every village | M | later | builder |  | a second village | `docs/backlog/B13-beacons.md` |
| B31 | A volcano: a plume seen from far off | L | decide | builder |  | Q9 in docs/ROADMAP.md |  |
| B12 | Something to hold a heading by (the sun, the pole star) | M | later | builder |  | the design (D16 step 3) |  |
| B23 | The first chart | L | later | builder |  | the charting paper prototype played (Q7) |  |
| B24 | A compass, found | M | later | builder | B12 |  |  |

## M4. A game around it

| ID | Task | Size | Status | Who | Needs | Waits on | Spec |
|---|---|---|---|---|---|---|---|
| B45 | The game gets its own app ID on the Mac (it shares the Unity template's with Punchy, so their saved settings collide) | S | done | builder (mac) |  |  | `docs/backlog/B45-own-app-id.md` |
| B25 | A start screen; a world per save | M | later | builder | B16 |  |  |
| B26 | The updater, so friends always have the newest build | M | later | builder |  |  |  |
| B29 | Quality settings; frame rate on an RTX 4070 and one weak machine | M | later | builder | B17 | another machine |  |
| B18 | A player figure of our own in place of the dressed robot | M | decide | builder |  | Q6 in docs/ROADMAP.md |  |
| B32 | Villagers: adults and children, pets, life in the village | L | later | builder | B18, B10, K04 |  |  |
| B289 | Chance moments: one shared draw that every player sees the same, shown while it's undecided (D23) | S | doing | builder |  |  | `docs/backlog/B289-chance-moments.md` |
| B290 | Lightning on the mast: St Elmo's fire crawls up the mastheads first, and a strike can split a mast (D23) | M | doing | builder | B289 |  | `docs/backlog/B290-lightning-on-the-mast.md` |
| B291 | A chafed line can part: a hard-loaded line frays where it rubs, then may snap and the sail flogs (D23) | S | doing | builder | B289 |  | `docs/backlog/B291-a-chafed-line-parts.md` |
| B292 | A freak wave in a great storm: a deep trough opens ahead and a wall of water breaks over the boat (D23) | S | ready | builder | B289, B286 |  | `docs/backlog/B292-a-freak-wave.md` |
| B293 | A bite on a fishing line: a trailed line twitches and its float bobs, then a fish or the bait taken (D23) | S | doing | builder | B289 |  | `docs/backlog/B293-a-bite-on-the-line.md` |
| B294 | Held weapons: a boat hook and an oar fend off and strike, by the swing of the hand (D24) | M | doing | builder |  |  | `docs/backlog/B294-held-weapons.md` |
| B295 | Ramming: a boat struck by another's bow is holed and left sinking, never sunk outright (D24) | S | doing | builder |  |  | `docs/backlog/B295-ramming.md` |
| B296 | Knocked down, helped up: a badly hurt sailor falls and can't use their hands until a crewmate helps them up or they rest (D24) | S | doing | builder |  |  | `docs/backlog/B296-knocked-down.md` |
| B297 | The ship's bow harpoon gun: a big crossbow held like the wheel, firing a harpoon on a line that tows (D24) | M | ready | builder | B294 |  | `docs/backlog/B297-the-bow-harpoon-gun.md` |
| B298 | Raiders guard their own waters: crewed boats that hold an island or strait and attack only inside it (D24; where they live is the world's) | M | later | builder | B294, B295 |  |  |
| B299 | Players can hurt players only when the host turns it on (off by default) (D24) | S | ready | builder | B294 |  | `docs/backlog/B299-players-hurt-players-only-if-the-host-allows.md` |

## Later

| ID | Task | Size | Status | Who | Needs | Waits on | Spec |
|---|---|---|---|---|---|---|---|
| B267 | A setting that makes the ship need a crew or friends to sail and row (the user: later) | M | later | builder | B263 |  |  |
| X04 | Storms that break trees and strip an island, perhaps the reason the village must leave (the user, later) | L | later | user |  |  | `docs/backlog/X04-storms-break-trees.md` |
| B40 | On the longship the person steering cannot see over the stern, so cannot see the rudder: should they stand or sit higher? | S | decide | builder | B36 | Andrew's answer; the longship is not in the played game yet |  |
| S02 | Story idea (the user, 2026-11-16): a great storm rolls through and destroys the village, and you must build a bigger boat to take the villagers to a new island | L | later | builder | B48, B32 | the design: the storm must come from the world's weather with its warning signs, not by chance; needs villagers and a bigger boat to build |  |
| S01 | A written study of the 5e game's engine for effects on materials (cells that get damp, wet, burn, and spread) | M | done | mac |  |  | `docs/studies/5e-effects-engine.md` |
| X01 | Effects on the cells of a boat (damp, wet, burning wood, spreading over a big boat), from the 5e game's engine; not on the sea, or coarser there | L | decide | builder | S01 | Andrew's answers to the study's eight questions (docs/studies/5e-effects-engine.md, the end), then a spec |  |
| B300 | Cannons along the ship's sides: decided after playing with the harpoon gun (the user, 2026-11-23) | M | later | builder | B297 |  |  |
| G01 | The gameplay loop's first ask in play: the land reports got, gave and reached as deeds, the village's board by the fire offers the day's asks, a done ask pays coins into the village's chest (D25) | M | decide | user |  | D25 accepted, and how an ask is shown with no words on the screen |  |
| G02 | Coins as things: a purse on each player, the ship's strongbox and the village's chest, saved; half a purse strewn when washed up, the strongbox left in a sunk ship's wreck (D25) | M | decide | user |  | D25 accepted |  |
| G03 | Fishing on a line in the core: shoals by biome, depth and hour; the fish's pull and the line's tension as a plan; caught fish spoil in a day unless salted (D25, the study's section 5) | M | decide | user | L11 | D25 accepted |  |
| G04 | A second village with a stall on a Palm isle near home, prices from Stall, so there is somewhere to sell and buy (D25) | M | decide | user |  | D25 accepted, and where the second village is |  |
| G05 | Hirelings aboard the ship: hired at a dock, paid from the strongbox each day, one rows or bails, leave when unpaid (D25, D21) | M | decide | user |  | D25 accepted |  |
| I01 | The island maker in play: MadeIslands installed as the islands' plan's source (K02, built in the core), and raising steps for the biome's grounds and colours, the sites, the ways, the fields, the anchorage and the cave mouths (D26, D28 to D30, D33, D34) | L | later | user |  | split into I07 to I10 (the user, 2026-11-23: start building in Unity) | `docs/backlog/I01-islands-in-play.md` |
| I07 | The generated islands at sea behind a switch: -made-islands and a Debug row install the island maker as the islands' source; today's steps raise them; arrivals and pictures measured (the user) | S | done | builder (pc) |  |  | `docs/backlog/I01-islands-in-play.md` |
| I11 | A generated island is seen from the deck, not only from above: the distant view leaves the generated ones out (found by I07) | S | done | builder (pc) | I07 |  | `docs/backlog/I11-a-generated-island-is-seen-from-the-deck.md` |
| I12 | Arriving at a generated island does not freeze the game: islands are built off the main thread, and the far view asks only for outlines (freezes of 6 to 88 s; found by I07) | M | done | builder (pc) | I07 |  | `docs/backlog/I12-arriving-at-a-generated-island-does-not-freeze.md` |
| I13 | No long frame while generated islands are made in the background: frames of 0.05 to 0.42 s (once 3.4 s) while the worker makes islands, the cause found and mended; the film of sailing up to one (found by I12) | M | done | builder (pc) | I12 |  | `docs/backlog/I13-no-long-frame-while-islands-are-made.md` |
| I15 | A generated island does not vanish at about 5 km when it is made in the background: the gorge island and the pine fells are not drawn from there (found by I08) | S | done | builder (pc) | I12 |  | `docs/backlog/I15-a-generated-island-does-not-vanish-at-5km.md` |
| I14 | A generated island comes into detail in steps as you approach, each step loaded on demand: a stand-in far out, a coarse island, the whole island, a light haze covering the change (the user) | M | done | builder (pc) | I13 |  | `docs/backlog/I14-an-island-comes-into-detail-as-you-approach.md` |
| I16 | A long sail among generated islands holds its memory (54 MB grew to 153 MB), and the last hand-over close in, at 0.9 km, is not seen from the deck (found by I14) | M | done | builder (pc) | I14 |  | `docs/backlog/I16-memory-holds-and-the-last-hand-over.md` |
| I08 | Generated islands look like their biome: the ground's colours from the biome's grounds, rivers and lakes drawn as water (the user) | M | done | builder (pc) | I07, K16 |  | `docs/backlog/I01-islands-in-play.md` |
| L10 | Birds keep the first version of an island they saw, roost on a stand-in's ground and hold islands the maker has let go (5 to 6 MB, an 85 ms hitch once): the birds follow an island's steps (found by I16) | S | later | builder (pc) | I16 |  |  |
| I17 | Far generated islands are duller, fading toward the sky's colour with distance; close up unchanged (the user) | S | ready | builder (pc) | I16 |  | `docs/backlog/I17-far-generated-islands-fade-toward-the-sky.md` |
| L11 | Birds fish where the fish schools are: the birds' fishing grounds and the schools come from one sum of the seed, not two (found by B293) | S | later | builder (pc) |  |  |  |
| I09 | Generated islands' plants by biome (forest height, palms, open grass) and their streets, paths, tracks and fields drawn; a trail walked to a view (the user) | M | ready | builder (pc) | I08 |  | `docs/backlog/I01-islands-in-play.md` |
| I10 | The gorge walk in play: the rope bridge, the falls and the cave below it; each sight a placeholder with its tell and hour; the ship's mooring buoy (the user) | M | ready | builder (pc) | I09 |  | `docs/backlog/I01-islands-in-play.md` |
| I02 | Islands in archipelagos: a layout of 12 km squares, most holding a group of 3 to 7 islands 1 to 3 km apart, with empty quarters, counted by the island tool's census before any change to the world (D26, the study's section 8) | M | decide | user |  | the user's choice of layout |  |
| I03 | Twin islands: Seeded.Unit(seed, i, j, k) gives square (i, j) and (-i, -j) the same numbers, so 84 of 518 islands mirror another through home; a new Seeded variant for IslandPlan.For (moves every far island, so the golden views) | S | decide | curator |  | a spec, and whether to move every far island now or with I01 |  |
| C10 | Combat reopened: choose none, creatures (hunt and be hunted, a held spear or torch), or creatures and boats against boats (D27) | S | done | user |  | the user's choice in D27 |  |
| I04 | Sites in play: an island's great, major and minor sites drawn on its ground (each a kit recipe or a marker at first), its draw seen from the sea, and the site rules kept as the islands are raised (D28) | L | decide | user | I01 | D26 and D28 accepted; then split by tier |  |
| I05 | Cave mouths in the ground mesh: the near ground grid leaves out a mouth's cut cells and a cave mesh joins its collar to its throat, the seam checked watertight in the Editor (D29) | M | decide | user | I01 | D29 accepted |  |
| I06 | Traders on the sea lanes: boats sailing between the five great cities on their timetables, seen at sea and met in port, their lanes bent round islands and reefs (D29) | L | decide | user | I01 | D29 accepted; then split (the lanes round land; the trader boats; trading with them) |  |
| K01 | The world's layout decided: seascapes' shares and pattern, the world radius (600 km for empty horizons or 2,000 km for the far field's look), the world's size; archipelagos as regions with a people of their own (D33) | S | decide | user |  | the user's choice of radius and shares (docs/studies/core-first-plan-2026-11-23.md) |  |
| K02 | The bridge: IslandPlan answers height, grounds and plants from an IslandShape for every placed island, home, the wreck and the forest island kept, tested height for height in the core | M | done | user | K01 | D26 and D33 accepted |  |
| K03 | Site interiors as plans: rooms, passages and levels for every site kind (caves, castles, towers, cities' districts and streets, villages' houses) laid on the island's ground, drawn as floor plans on the chart | L | decide | user |  | D28 accepted; then split by site kind |  |
| K04 | People and their days: each settlement's people, jobs and hourly whereabouts from the seed; the traders' cargo and prices along the lanes; the hirelings at each dock | L | decide | user | K03 | D25 and D27 decided; then split |  |
| K05 | The economy run for a year in the core: stalls, traders and villages day by day; prices settle; the coins an hour by each ask kind | M | decide | user | K04 | D25 accepted |  |
| K06 | Asks on the real world: IAskWorld from the layout and sites, chains of asks as stories, the song's verses from real landmarks with a solver that proves each song can be followed | L | decide | user | K04 | D25 and D8 accepted; then split |  |
| K07 | Seeing and charting: the horizon census as the rule for what is seen from where, Sighted and Charted deeds, the crew's chart as data with dead reckoning's errors, beside the true one on the chart | M | decide | user | K01 | D33 decided |  |
| K08 | Sailing times between every pair of islands by raft, canoe and ship in the seed's weather (the quick run), lanes bent round land, shown on the chart | M | decide | user | K01 | K01 decided |  |
| K09 | A crew played by the core: a bot takes asks, sails by K08's times, earns, hires, buys the ship, finds verses over a hundred game days; a pacing report | L | decide | user | K05, K06, K08 | K05, K06 and K08 done |  |
| K10 | One save and lockstep for the world's new state: the journal, hoards, charts, people and the world's changes in SaveGame, and a per-tick hash shared between peers | M | decide | user | K09 | the systems above settled |  |
| K11 | Views from the ground as it is: each island's sights with their vantages found by line of sight, a trail, a track or none to each, every wild sight findable, every vantage showing something out of reach, drawn by the island tool and listed on the chart (D36) | M | done | user |  | D36 accepted |  |
| K12 | Sights that shape the ground: a sea arch, a sinkhole, a crater rim, a stair of falls, terraced pools and a stone window cut as earthworks, so a view is in the ground and not only marked on it (D36, V2) | M | later | user |  | D36 accepted | `docs/adr/0036-views-sights-vantages-and-tells.md` |
| K13 | The sights' giveaways and hours as data for play: where a falls' roar, a plume, steam or a glow is and how far it carries; the timed sights (the geyser's clock, the giant's eye, the glacier calving, low and high water) fixed by the clock and the tide (D36, V3) | M | later | user | K12 | D36 accepted | `docs/adr/0036-views-sights-vantages-and-tells.md` |
| K14 | Gorges that look worn, not carved: walls that vary in steepness, a plunge pool and spray under the falls, the river's bends kept below the bridge; the city's port quarter set at its quay (D35) | S | later | user |  | D35 accepted | `docs/adr/0035-trails-lead-to-views.md` |
| K15 | The user decides the three open proposals: the world as a chart in a browser (D32), rivers, gorges and rope bridges (D35), and views with lookouts, trails and giveaways (D36) | S | decide | user |  | the user's word on each | `docs/DECISIONS.md` |
| K16 | A generated island tells the game what its ground is at a point (one face on the islands' plan, with its test), so the ground step can colour it by biome (needed by I08) | S | done | builder (pc) |  |  | `docs/backlog/I01-islands-in-play.md` |
| K17 | The loop's pace: decide the asks' clock, how asks pay, how far the city is and how often storms meet a crossing (the user: "seems way too slow") | S | decide | user |  | the user's choices on the five recommendations in the issue | `docs/studies/gameplay-loop-2026-11-23.md` |
| K18 | Plants in layers in play: each biome's tall trees, understory, ground cover, shore and water plants from the catalogue, placed by their grounds and habits with their partners near them (extends I09, D37) | M | later | builder (pc) | I09 |  | `docs/adr/0037-islands-are-alive.md` |
| K19 | Stone underfoot in play: each biome's beach, stream, cliff and high stone as rocks and ground looks (rounded, angular, columns, crystals, salt crust, bone), sharp ones marked (extends I08, D37) | M | later | builder (pc) | I08 |  | `docs/adr/0037-islands-are-alive.md` |
| K20 | Animals in play: an island's own share by its size and seed, birds and shore life first, then prey that flee and hunters with their signs (D37, D27, D24) | L | later | builder (pc) | I07, B294 |  | `docs/adr/0037-islands-are-alive.md` |
| K21 | The user decides on islands that are alive (D37): the layers, the stone, the island-size rule, and which creatures of myth stay (dinosaurs, griffins, unicorns, the roc, the phoenix and the rest) | S | decide | user |  | the user's word on D37 | `docs/adr/0037-islands-are-alive.md` |
| K25 | Treasure is sold as a good, never minted: its price falls as more is found and the money in the world is unchanged | S | later | builder | K22 |  | `docs/backlog/K25-treasure-is-a-good.md` |
| K26 | The cities' own coins, with rates that float and a money changer, once the far voyages exist (the user: one coin first) | M | later | builder | K22, K24 |  | `docs/backlog/K26-the-cities-coins.md` |

## Ideas with no task yet

Ideas are GitHub issues labelled idea: node tools/issues.mjs ideas.

## Before this list

Built before this list began: the sea, the weather, the sky, day and night, islands, birds, fish, reef and tunnels · three hulls and a raft on one physics, breaking a mast, lashing boats · first-person hands, going ashore, swimming, diving · multiplayer, voices, the horn · the anchor · the village's look, its fire, smoke and dock · the wrecked beginning and the raft built from parts · hanging on, hauling aboard, pulling a crew mate up · four jump-ahead points · the menu, save and load · the scripted run and playtest notes · Alpha 0.0.1 to 0.0.4 released.
