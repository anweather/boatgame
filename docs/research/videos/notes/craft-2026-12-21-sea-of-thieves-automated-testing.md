# Craft: "Automated Testing of Gameplay Features in 'Sea of Thieves'" (Robert Masella, Rare, GDC 2019)

- **Link:** https://youtu.be/X673tOi8pU8
- **Channel:** GDC Festival of Gaming (555k followers); the speaker a gameplay engineer of 14 years at Rare, on the
  test framework of a co-op sailing game that ships updates every few weeks.
- **Numbers:** 66,768 views, 1,388 likes (2.1%), 80 comments; 1:05:49 (the talk to 52:20, questions after);
  uploaded 2021-09-23 (given at GDC 2019).
- **Why this one:** craft was the least-read theme (four notes, tied with life, play, sound and world; first in the
  table). Its four notes were on making a world as it runs, the frame rate, memory and shader stutter; none on the
  checks that keep the game sound, whose tag (`checks`) was judged from our own docs only. This is the studio's own
  account of testing a co-op sailing game, the nearest game to ours, and a GDC talk at 67k is high. Searches:
  "automated testing games GDC talk", "Sea of Thieves automated testing", "frame pacing myths misconceptions". Passed
  over: "Automated Testing at Scale in Sea of Thieves" (KmaGxprTUfI, Unreal Fest 2019, 41k; the same team, a channel
  already read), "Automated Testing and Profiling for Call of Duty" (8d0wzyiikXM, 26k), "Where The $@*&% Are Your
  Tests?!" (IW5i9DjKT3U, 20k), Croteam's "Myths and Misconceptions of Frame Pacing" (n0zT8YSSFzw, 6.7k, a good later
  read for the frame bench).
- **Tags:** checks, frame-bench

## What it teaches

- **Why automate (2:30 to 7:40).** An open world where every feature meets every other, a game changed every week, and
  a build that took two weeks of hand testing to trust. A bug of the speaker's own (a skeleton forgetting its target
  round a corner) passed his own try, on an open test level, and the testers, and was found weeks later by players
  saying the skeletons seemed dumber. A check written once and run every day stops it coming back; the testers' time
  goes to what a person sees better: the look, the sound, how it feels to play, and exploring.
- **Three stages and a small stage (10:00 to 15:00).** Every test is set up, act, check. An integration test is a
  tiny level, not the world: for the ship's wheel, a player on a platform beside a wheel, a faked input, and a check
  that the wheel's angle passed a tolerance.
- **Test the promise, not the way it is done (15:37 to 19:00).** Checking on the same frame broke when the wheel's turn
  moved to the next frame; a one-frame wait broke when an animation came in; a 100-frame wait costs on every run. The
  answer: wait *until* the angle is right, with a timeout (five seconds) that only a real failure pays.
- **Two players inside one test (19:14 to 22:30).** The test runs on the server, hands itself to the first client (who
  turns the wheel), then to the second (who waits to see the wheel move), then back to the server to end.
- **The other kinds (22:40 to 24:00).** Asset audits (every asset type checked against what the game expects),
  screenshot tests diffed against the last good picture, performance tests that run longer and chart frame rate,
  memory and load times for trends, and boot tests of joining a server.
- **The gate (24:16 to 31:40).** Every test about every 20 minutes on a farm of PCs; a red build blocks every commit
  until fixed; each engineer writes the tests for their own change (no test engineers); and before committing, the
  change goes to the farm, which runs the tests related to it. Asked how they are found (54:55): each day's run
  records what code and assets every test touched, and the change is looked up backwards in that map.
- **Too slow, too costly, too flaky (30:20 to 33:00).** The pre-commit crept from an hour to an hour and a half and
  queued people half a day; integration tests took 20 s against a unit test's tenth of a second, and failed at random.
- **A unit test of game objects (33:50 to 37:20).** The "actor test": a minimal world, the object made in it, its
  tick called by hand. Not the engine's true loop, but fast. The rule: an integration test for the feature's golden
  path, actor tests for its edge and failure cases, about 12 to 1.
- **Share the dear set-up (38:20 to 40:50).** Run related checks in one test (a skeleton's three attacks in a row),
  breaking "one thing a test", and move the same player from one test map to the next rather than make him again (in
  many tests making the player took longer than the test); state leaking between tests was the price.
- **Flaky tests (40:54 to 43:30).** A failed test is run again at once: red only if it fails twice. The passes on the
  second try are recorded, and each week the worst offenders go to their engineers. A test that keeps failing goes to
  a quarantine (run, never red) and its owner has a few weeks to fix it, else it is deleted: a test nobody makes time
  to fix is not worth its noise.
- **What it bought (43:37 to 47:50).** About 23,000 tests (70% actor tests, 5% integration, few screenshot, performance
  and boot tests), over 100,000 with the asset audits. A build verified in a day and a half against two weeks, 17 hand
  testers against 50, a bug count at most 214 against 3,000 on an earlier game, and less crunch.
- **Lessons (47:50 to 52:20).** Everyone must agree to it, up to the producers; start small; prototypes go on a branch
  without tests, because finding the fun and testing don't mix; tests are written after a thing works, to pin it, not
  first; test hard logic, skip trivial and very costly tests; change the method when it stops working. A question
  (63:40): performance trends from five-minute runs that visit every island, on screens in the engine team's room;
  a slow downward drift from content needs someone assigned to it.

## Against ours

Ours: `docs/work/how-we-work.md` (GitHub's checks, the core's tests, the picked set, the long set and its pass record,
the batch merge, the nightly), `docs/work/test-costs.md` (the replay), `docs/work/test-projects.md`,
`docs/work/baseline-2026-12.md` (the long set's costs, the known flakes), `tools/check/` (`picked.mjs`, `long.mjs`,
`faults.mjs`, `picked-replay.mjs`, `golden.mjs`), `tools/make/nightly.mjs`, `core/Tests.Ship/ShipInAStormTests.cs`.

- **Level, the kinds of check.** Rare's five kinds are all here: the core's plain tests (1,377, about 7.5 minutes of
  test time) and long tests; the golden views against kept pictures (their screenshot tests); the frame-rate bench and
  `BenchMemory` (their performance tests); the lint, the known-materials and known-references lists (their asset
  audits); the scripted runs, startup and two players in the nightly (their boot tests).
- **Level, the gate and who writes the test.** GitHub's checks on every push (3 min 40 s), the picked set and the long
  tests a change reaches before a batch merges, the whole set and the slow checks after; each builder proves their own
  task. A failure after the merge is bisected the same hour. Ours does not block every commit while red (a branch
  merges only after its checks), which avoids Rare's queue.
- **Ahead, testing the tests.** `faults.mjs` plants one-line faults and fails if any goes uncaught (a ratchet), and
  `picked-replay.mjs` re-ran past commits to show the picked set missed no failing class. Rare named nothing like
  either, and a questioner had to explain property-based testing to the speaker (61:40).
- **Ahead, rounds that skip what passed.** A long class that passed on the same inputs is not run again (T128), and the
  nightly runs only when something but docs changed. Rare runs every test every 20 minutes.
- **Level, sharing dear set-up.** `ShipInAStormTests` runs its 24 starts each way once and checks five things on them;
  the city tests lay each city once a run and check its digest each time it is handed out, which is Rare's player moved
  between maps with the state leak guarded.
- **Level, prototypes before tests.** Our paper prototypes and test grounds play the part of Rare's untested prototype
  branch; tests pin a thing once it works.
- **Behind, picking by names, not by what ran.** Rare's pre-commit looks a change up in a map of what each test touched
  the night before. Ours follows type names from each test, and its docs name the blind spot (a file read by a folder,
  a reach the names miss). The replay found no miss on ten commits and eight faults, a small sample; nobody knows how
  many classes run for nothing. #1497.
- **Behind, flaky checks kept by hand.** Rare runs a failure again at once, records the second-try passes, lists the
  worst each week, and quarantines a check with a deadline. Ours keeps a hand table of known flakes (T135's Editor-only
  failures, T136's golden views moving, B364's pennant) and the rule "not run again and again: say so, name its task".
  Nobody has counted how many red nights and bisects were noise. #1498.
- **Level, unknown, two players inside a test.** Rare's integration tests hand themselves between server and clients.
  Ours has pure network tests (`Tests.Net`) and the whole-build two-player run; whether a feature's two-player promise
  is checked in a small test, as the wheel was, was not checked here.
- **Not for us:** Blueprint test maps, Xbox dev kits, a team of hand testers (the user and the playtests are ours).

## Experiments

- #1497: do the long tests really run only the game files they name, or does the name-following that picks a round's
  tests miss files a class runs and run classes a change never reaches? (a coverage map of the long set, CPU only, M)
- #1498: of the nightlies' and batch merges' red results these weeks, how many were checks failing at random, what did
  they cost, and would one automatic second run with a kept list have told them apart? (reading reports, S)
