# #1498: how many red results were a check failing at random?

**The question:** of the nightlies' and merges' red results from 2026-11-22 to 12-22, how many were checks failing at
random and how many were real? What did they cost, and would one automatic second run, with a kept list of what passed
only then, have told them apart?

**Verdict: take it, with two changes, and mend the nightly first.** Flakes were the largest group of fresh reds, but a
second run by itself sorts too little. It has to be run alone, after everything else, and a check that is red twice has to
be run once on the tip before anyone bisects. Three of the nightly's steps cannot pass as they are written today.

| 569 red results | reds | share of the fresh ones |
|---|---|---|
| **the same red again**, already known on the tip | 263 | |
| **fresh reds** | 306 | |
| real: 50 faults, and 27 meant changes whose kept answer had to be taken again | 77 | 25% |
| a flake: the same code gives both answers, or load decided it | 136 | 44% |
| the check itself: out of date, set up wrong, misreading, or never finished | 76 | 25% |
| unknown: the record does not settle it | 17 | 6% |

- **The nightlies alone, since 11-24:** 52 reds, 31 of them repeats. Of the 21 fresh ones 2 were real (one fault, the ship
  thrown about at her pier), 5 flakes, 7 the check itself and 7 unknown.
- **Which check is red says most of it.** The core's tests, the timing ones aside, were real 31 times of 33. The two-player
  runs were real once in 61. The timing tests were flakes 43 times of 43.
- **Flakes have fallen:** 72 in the first week, 12 in the last ten days. Checks that were themselves wrong are now the larger
  group: 32 in the same ten days.
- **A second run was tried on 65 of the 136 flakes: 50 passed, 15 failed again.**
- **Three checks called random were telling the truth:** the hands guard, the body guard and the two-player gong.

## How it was counted

Read only: the 14 nightly and after-batch runs with a result (`C:\Users\Andrew\Nightly\`), 1,638 issue comments, 3,874
commit messages, and the old log (`git show 56cbb66d:docs/backlog/LOG.md`; "log R02" below is its batch that holds R02).
Nothing was run again.

- **One red** is one check red in one night or one merge, however many views or lines it named. The horizon guards count
  one a rule. 195 merges had a red; those with none were not counted.
- **Real:** a commit fixed it, it was held back or backed out, or its kept answer was taken again. **Meant** is the last.
- **A flake:** the same code passed on another run, or the report lays it to load, order or the clock and later runs pass.
- **The check itself:** the record settles that the game was right and the same red would come again, or no verdict came.
- **Not counted:** lint, compile and format errors; releases; a builder's own runs before a merge (the forest timing test
  failed in 13 more of those); GitHub's own checks (35 red of 310, off since 12-13 by the user); a guard broken on purpose
  on 11-23; and a golden view that moved after 12-13, which is a note since then and not a red.

| check | fresh reds | real | flake | the check itself | unknown | repeats |
|---|---|---|---|---|---|---|
| two-player runs | 61 | 1 | 24 | 30 | 6 | 19 |
| the guards but the horizon's | 58 | 5 | 25 | 19 | 9 | 29 |
| timing tests (core and tools) | 43 | 0 | 43 | 0 | 0 | 0 |
| golden views, picture tests | 35 | 5 | 26 | 3 | 1 | 1 |
| horizon guards (five rules) | 34 | 18 | 9 | 7 | 0 | 156 |
| the core's tests, plain and long | 33 | 31 | 0 | 2 | 0 | 8 |
| frame rate | 15 | 6 | 6 | 2 | 1 | 3 |
| the Editor's tests | 10 | 2 | 2 | 6 | 0 | 42 |
| the tools' tests | 9 | 6 | 0 | 3 | 0 | 3 |
| scripted runs, sail-ins | 8 | 3 | 1 | 4 | 0 | 2 |

| fresh reds by week | real | flake | the check itself | unknown |
|---|---|---|---|---|
| 11-22 to 11-28 | 30 | 72 | 22 | 11 |
| 11-29 to 12-05 | 22 | 29 | 8 | 2 |
| 12-06 to 12-12 | 4 | 23 | 14 | 0 |
| 12-13 to 12-19 | 17 | 6 | 29 | 1 |
| 12-20 to 12-22 | 4 | 6 | 3 | 3 |

## The flakes, by check (136)

An arrow is what a second run read. The check's limit is in brackets.

| check | reds | where | what was behind it | today |
|---|---|---|---|---|
| golden view raft-deck-sail | 15 | #908, #918, #922 (passed second), #931, #956, #966, #969, #968, #941, #907, #970, #972, #976, #971, 17203b0ec (moved twice) | the raft drifted while the picture waited (#1484) | mended 12-20, 12-22 |
| golden views of the sea | 11 | log R02, R03, C; #761 (twice the same), #833, #916, #705 (passed twice), #913, f02549433, dcac5f296, #1057 | foam stepped by real time (#1056); waves kept from the view before (#1063) | mended 12-12, 12-13 |
| forest timing test (400 ms) | 24 | log: 16 batches, 11-22 to 11-24; #621, #628, #642, #646, #647 twice, #649, #658. Alone it passed twice and failed three times, at 401.6 to 403 | a limit on the wall clock | mended 11-25 (bcea9ce59), none since |
| other timing tests | 19 | made islands #700 (both long runs, passed alone), #754, #780, 468e7ab20, #986, 1c659b7ef; storm swell log A and I13, 468e7ab20, #980, #986; build stamp log PC 2, A, E, #237; patches #1380, 156d82b64; lock #264; updater #856 | the same; two file times alike | stamp, lock and updater mended, made islands in part (#704); **storm swell and patches not** |
| two players, pennant (10 degrees) | 12 | log A 28.4; #638, #719, #807, #793 twice, #841, #866, #762 (19.8 -> 8.2), #881, #976, #1313 | the check guesses between rows a second apart | mended in steps to 12-19; #1313 is new |
| two players, the rest | 12 | night 11-23 (14.7 m); log R02: plain, tie, hands (all passed), then plain five of five; log PC 2 (one of five); log Mac 8, the gong; #761, 204814cde, #1084, 2a9204819 twice | a player's row written before it is placed (#1084); load; **the gong was the game** (B276) | mostly mended |
| hands guard (0.08 m) | 9 | night 11-27; log R03, C; #617 (0.174 -> 0.050), #635 (0.093 -> 0.046), #615, #703 (0.095 -> 0.077), #758 (0.120 -> 0.066), #1010 | **real slips off the sheet, the anchor's line and the paddle** (#1010) | mended 12-10, passes since |
| horizon views at their limit | 9 | log F02; #852 (0.27 -> 0.12), #941, #1057, 212ed8c73, c3ebe33fb (0.21 -> 0.17), #12 and night 12-20 (6.9 to 9.0 against 8), 5abbdaa8e | a view whose own takes straddle the limit | the worst marked noisy |
| body guard (0.03 m) | 7 | log: four PC batches of 11-22; night 11-27; #658 (0.051 -> clear), #679 | **four were the hips in the beam** (B258); three the wall clock (#679) | mended 11-23, 11-27 |
| frame rate | 6 | nights 11-23, three; log R02; #658; #1042 | builds, tests or a screensaver beside it | as it was |
| other guards and tests | 12 | log: jump and tied, twice each; nights 11-23 (dock, switches), 11-27 (arms), 11-30 (walk: the Editor did not answer); #164, #780, 0ec7cd4df, 6ac241c9e | load, order | mostly mended |

## The checks at fault (76)

| what was wrong | reds | which |
|---|---|---|
| a two-player check read the game wrongly | 17 | log T52; #642, #728, #751, #768, #1084, #1092, #1270 twice, #1281, #1420, #1422, c0e6e39d5, #1429, 7c4e01cd8, c8b70c0e4, 08b18582d |
| out of date, or misjudging | 17 | nights 11-22 (errors read from the tools' own logs), 11-24 (dry), 12-19 (walk); log T52 twice, PC 2; #962, #986, ae8910f9a, 4cd4ecec0, #1052, 69a8eb86c, 95871b1c9, 036c6c7b9, #1317, #1417, #1508 |
| set up so that it cannot pass | 12 | night 12-19, three (below); d95edcacc, #1296, #1421, 866033351 twice, #1423, 548fd78f4, bd00256a9, 0cad8d1ad |
| the machine and not the game | 12 | log Mac 3; a564f0bc7, #697, 468e7ab20 twice, #705 twice, 9d0f0c87b twice, e109b9424, 4dd401563 twice |
| never finished: the lock, a deadline, memory | 12 | nights 11-23, six, and 11-27, two; #853, #975, #1491 twice |
| something another run left in the Editor | 6 | log Mac B249; #642, 3d7d18d30, #892, 550b30a81, a91b6f412 |

## The real ones (77)

- **Held back or backed out before landing (12):** the far cloud band and the far haze (log F24, three checks), the ship
  at her berth (log R02), the far haze again (log PC 2), the night sea twice (log H, I), the deeper fogs (#1334, two checks), a
  leap's fog (#1288), the fair wage (e55bba779) and the swell by day (#36).
- **Mended in the batch or the task that found it (23):** nights 11-22 (castle, errors) and 11-26 (anchor, sane: #688); log
  B247, Mac 8; #237, eb971744a, 883903b29, #719 twice, #832, #856, #865, #805 twice, #852, #870, #869, #883, #948,
  873ebb9ef, 13834bdd8.
- **Landed first and found later (15):** frame rate (log Mac 10, #871, #1055, #1159), the chart's slow frames (#1473), the
  storm's grey band (#1052), the glow (#1133 twice), the far whitecaps (#1160), the cities' rooms and streets (#740,
  28c06b6e4, #800, #949), a city's slip (34f7ecb7b) and the ship in a great storm (#1504).
- **Meant, the answer taken again (27):** log B249, B247, T61 three, F24 three, PC 2; #689, #782 twice, #810, #761, #882,
  #957, #931, #956, #1037, a2e3fb993, b8986945d, #1318, #1294, 758f5762e, 6433b187f, #1519, #1481.

**Eight of these sat in the core's long tests on `develop` for hours to days** until a later builder met them: two sets of
kept islands (#957, #1037), two sets of village shapes (a2e3fb993, b8986945d), the fog tests (#1294), the slip, the
canoe (#1481) and the ship in a storm. The after-batch run exists to catch these.

## Unknown (17)

- **The tied guard, five nights** (11-26, 11-27, 11-28, 12-19, 12-22): 0.28 to 0.32 m against 0.25. It read 0 to 0.18 on
  the six runs before, and 0 to 0.07 ten times running when it was made steady (log, T51). That looks like a step on
  11-26 and not noise. It passed on 12-20 (0.13). No issue names it.
- `alone` on 12-22 (1.48 against 1). T65 changed that view later that morning.
- `arrive` on 11-23 (54.4 ms) and 11-24 (one frame of 300.5 ms); two players' hands on 11-23 (10.5 degrees against 10).
- Merges: no report from two players, twice, and a tie never made (log PC 2, R03); an assertion in the walk (log F02); a
  frame rate on a busy machine (#647); the fog bank's picture (#786); the ship 455 m apart as she is laid (#816, gone since,
  never traced); a motor canoe 28 to 33 m apart (#1349).

## The same red again (263)

- **The horizon guards, 156.** Nearly every take from 11-23 to 12-08 failed the same 20 to 30 views from 60 to 500 m. They
  were a real fault, but not on the known list, so each builder proved again that they were the tip's. The sea was mended
  on 12-07 (4dc7e3424).
- **Four Editor tests, in 42 merges** (T135's), from 11-27 to 12-08. Neither the game nor chance: see below.
- The pennant 12, the body guard 8, long core tests 8, `walk`, `arrive` and the ship's laying 4 each, others 25.

## What they cost

The record gives few hours. What it does say:

- **34 bisects, or searches by hand.** 24 ended at the change that did it. 3 ended at a change where the check needed the
  mending (4cd4ecec0, 95871b1c9, #1317). 3 chased a flake (#761, 08b18582d and the refactor below). 4 ended at no commit or
  a false one (#688, 69deb43de, 3bb19877f, and #1473, which named a commit of docs).
- **Work held back by a red that was not its own:** the refactor of the two-player tests (R03) failed five of five beside
  the slow set and agreed four of four that afternoon. It then met a run with no report, never explained, and landed
  after 26 days (#153). Two chance moments were out for 7 hours for their runs' faults (866033351, #1344). The mended
  cloud edges waited 18 hours on a rule that misjudged one view (#986, 95871b1c9).
- **Mending the checks:** 80 commits, of which 53 carry a time: **28.5 builder hours.** The largest are the scripted run made
  repeatable (9.2 h) and the views taken alone (2.6 h).

## Would one automatic second run have told them apart?

| | run again | passed | failed again |
|---|---|---|---|
| flakes | 65 of 136 | 50 | 15 |
| the check itself | 64 of 76 (12 gave no verdict) | 3 | 61 |
| real | 77 | 1 | 76 |

The flakes' line is what the reports say. The other two are mostly reasoned from the cause; few were in fact run twice.

- **For flakes, about three times in four.**
- **At once is the wrong time.** The load that failed a check is still there: the refactor above five times of five, the made
  islands in both long runs, the frame rate in the middle of three rounds. Those that passed were mostly run alone.
- **It could have cleared ten reds that meant something:** the hands (four), the hips in the beam (four), the gong, and two
  long tests that a change had starved and that pass alone (one red, 13834bdd8). Only the kept list shows those.
- **It does nothing for a wrong check or a known red,** 339 of the 569. Running the same check on the tip does.

## The rule, as it would be written (not wired)

1. **A red check runs once more, alone,** after everything else in the run has ended and no other tool of ours holds the
   lock or a test host. It costs the check's own time again: 1 to 8 minutes a guard, 9 for the horizon's pictures.
2. **It passes:** the run goes on, and a line goes in `flakes.txt` in `tools/check/`: the date, the commit, the machine, the
   check, both numbers and the limit. It is reported as a flake, never as a pass.
3. **It fails:** the same check runs once on the tip of `develop`. Red there too: known, named with its issue, no
   bisect. Green there: a regression, and the bisect starts.
4. **Three lines for one check in 14 days:** an issue with a date two weeks on, and quarantine till then (it runs, it is
   listed, it turns nothing red). By the date it is mended or deleted. The issue starts from "the check is right".
5. **"Did not run" is a third answer:** a tool that refuses, waits past its deadline or finds no Editor is neither red nor
   green. Two in a row is an issue that day.
6. **A red on the tip for a week** goes on a known list with its issue, or is mended.

On this record it would have quarantined the forest test on 11-23, the hands guard on 11-25 (its slips were found on
12-10), the pennant on 11-27 and the deck's golden view on 12-04. The list's first lines, from the last ten days:

```
2026-12-17 c3ebe33fb mac horizon-block hz-2000-storm     0.21    0.17    limit 0.20
2026-12-18 8ad784544 mac PatchCostTests (the ship's)     over    passed  its time
2026-12-19 829a0e4b1 pc  horizon-flat alt-60m-0000-away  9.0     6.9     limit 8
2026-12-20 a9c54c5c0 mac net city, citywalk              failed  passed  the Editor open, then closed
2026-12-21 156d82b64 mac PatchCostTests                  2.17    passed  limit 2.0 ms
2026-12-22 fff1753e7 mac net far, the pennant            no rows 5.2     limit 10 degrees
```

## What the records say against what we believe

- **"Two players NOT agreeing" on the last three nights is not so.** The plain run agreed each night. The hands run never
  started: the nightly gives it 120 s and `tools/make/net.mjs` has refused under 160 since 12-18 (78e7a2bfa).
- **The quick run twice has never run at night.** `tools/make/nightly.mjs` closes the Editor, then starts a tool that wants
  to build. It waits 300 s and fails, on all three nights since it was added.
- **No night has finished its guards since 11-25.** The 30 take about 72 minutes at their last times; the deadline is 50.
  `errors` and `arrive` last ran at night on 11-25. The night of 11-30 said "1 failures" with 22 of 26 guards never run.
- **The after-batch run has not run since 11-24,** and never on `develop` (six folders, no `develop` in `passes.json`). The
  docs lean on it for the core's long set, the planted faults and every Editor class. The 03:00 night has no core step.
- **The nightly was blind from 12-01, not 12-06:** 18 nights running say "no changes". 1,260 commits to the game or its core
  lie between the night of 11-30 and that of 12-19 (`docs/work/how-we-work.md` and #1331 say 12-06 to 12-17).
- **The `walk` guard's red is the guard's.** It prints "0.950 of the path (at least 0.950)", but what fails is "grass on
  97.7% of the path". It asks `GrassPlan.Clear`, which has left the path to the shader since 12-10 (ef49423bd). The night's
  own film shows bare earth.
- **The baseline's three known flakes are out of date** (`docs/work/baseline-2026-12.md`). T135's four Editor tests failed
  because the runner never called a test's set-up (#1227, #678). T136's views moved by real time and drift, both mended
  (#1056, #1484). B364's pennant was the check wherever anyone traced it (#1270, #1432, #1434). #878 and #885 are open still.
- **"Known to fail at random" was wrong of the hands guard** (#615, #640; the cause in #1010). So was "at random" of a run's
  first view: that was the logging (#1063). "The known foot in the logs", 0.42 m in six merges, was never in the logs (#1317).

## What to do, a task each

1. **Mend the nightly:** hands at 160 s; the quick run twice before the Editor closes; the guards' deadline at 90 minutes; "did
   not run" said as such in the summary. That is three of each night's five or six reds.
2. **The `walk` guard** asks the path's near map, as the shader does: a fourth.
3. **Run the core's long set and every Editor class on `develop` each night,** or start the after-batch run again.
4. **The tied guard:** find what moved it on 11-26, with both its numbers.
5. **The rule above** in the merge gate first (nearly nine in ten of the fresh reds are there), then in the nightly.
6. **The storm swell and patch timing tests** count their work, as the forest test does since 11-25.

## What this does not show

It is one reader's sorting of written reports, and a few of the 569 could sit in another group. A red nobody wrote down is
not here. "Load" is often a builder's word, taken where later runs passed. No check was run again to test any of it.
