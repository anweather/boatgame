# The releases one by one, churn and regressions

Audit of 2026-11-22, read-only. Tip = `origin/u1-sailing-test` at `7239c672` (1,054 commits: 1,036 ordinary, 18 merges;
first commit 11-13 23:26). Scripts and raw outputs: `C:\Users\Andrew\Audit\2026-11-22\work\releases\`.
Nothing was drawn or run in Unity; every number below comes from git.

## The short answer

1. **The code is not being rewritten over and over. It is being piled up.** Of all the code lines standing at each
   release, 96% still stand at the tip unchanged (78,868 of 82,084). No release removed or rewrote more than 5.7% of
   what stood before it. The code grew from 12,441 lines at 0.0.1 to 84,350 at the tip in nine days (lines that are
   not blank; `survival.md`).
2. **The piling up lands in a few places that every task touches.** One function that colours the sea
   (`Sea.shader` `Frag`) was changed by 38 commits for 17 tasks; the sky's main file (`Sky.cs`) by 70 commits for 36
   tasks. New behaviour is added beside the old as one more special case, so each addition can disturb the others.
3. **Most playtest problems were not regressions.** Of 29 problems (28 playtest rows plus the black horizon shapes
   reported on 11-20): 4 were things that had been right and were broken by a later task (the diff is shown), 3 more
   probably were (never reproduced, so guesses), 10 had never been right since first written, 4 were built as
   specified and disliked on play, 8 were things not built yet.
4. **The real regressions are at the horizon, and they came in one day.** Three of the four shown breaks are in the
   sea/sky shaders, all committed on 11-19 by tasks that were themselves fixes of the horizon's look, during a
   stretch of 451 commits and about 39,800 added code lines between two playtests by the owner (11-17 and 11-21).
5. **No check that existed could see any of it.** Until 11-22 02:00 no check compared a picture with one the owner
   had approved. The checks that ran on every merge were the compile, 631 tests of numbers (one test file of 109
   reads pixels), the scripted play-through and the frame rate. The scripted play-through's expected answers were
   re-recorded 101 times in nine days, so it tells a builder "something moved", which is nearly always true.
6. **Fixes are closed without the fault being seen.** Of the 0.0.8 and 0.0.10 playtest fixes, the builders' own log
   says the fault was never reproduced for the black gaps in the waves (B192, "the count before and after is 0 and 0,
   and it proves nothing", marked Done), the flickering rafts (B246, Done) and the muddy horizon (B239, Blocked).

## (a) Each release

### Size

Lines added and removed in each interval, summed over its ordinary commits, by area, with the number of files touched
in brackets. Source: `stats.md` (`stats.py`).

| release (tagged) | commits (hours) | Sea | Land | Boats | Play | Net | other game code | shaders | Unity tests | Editor builders | tools | core | docs |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 0.0.1 (11-15 11:53) | 55 (35 h) | +5768 -735 (17) | - | +2322 -119 (11) | +1307 -118 (8) | - | +1216 -29 (6) | +2950 -680 (14) | +776 -9 (5) | +312 -26 (2) | +618 -40 (17) | - | +4101 -314 (37) |
| 0.0.2 (11-15 13:18) | 7 (1 h) | +266 -7 (13) | - | +17 -9 (3) | +506 -44 (8) | - | +1 (1) | +120 -14 (4) | - | +1 -1 (1) | +28 (2) | - | +44 -7 (3) |
| 0.0.3 (11-15 19:10) | 16 (6 h) | +326 -15 (5) | +803 -12 (2) | +251 -5 (6) | +464 -64 (3) | +1044 -11 (5) | +1301 -71 (7) | +391 -4 (8) | +137 -1 (3) | +81 -1 (2) | +121 -28 (3) | - | +276 -31 (8) |
| 0.0.4 (11-15 20:26) | 5 (1 h) | - | +149 -41 (1) | - | +44 -8 (2) | +51 -9 (4) | +101 -4 (2) | - | - | +3 -1 (2) | +18 -7 (2) | - | +45 -6 (3) |
| 0.0.5 (11-17 15:18) | 185 (43 h) | +3162 -810 (30) | +2658 -371 (13) | +330 -50 (9) | +3232 -374 (14) | +1164 -177 (10) | +1425 -193 (13) | +369 -72 (7) | +1560 -88 (15) | +538 -19 (5) | +6343 -1582 (75) | +678 (14) | +10341 -2773 (103) |
| 0.0.6 (11-17 20:19) | 40 (5 h) | +1303 -380 (16) | - | - | +61 -21 (4) | +7 -2 (1) | +3 -2 (2) | +270 -47 (5) | +450 -127 (8) | +149 -37 (2) | +540 -34 (9) | +5 -1 (3) | +762 -49 (10) |
| 0.0.7 (11-18 17:47) | 138 (22 h) | +2455 -154 (20) | +1871 -59 (14) | +339 -184 (12) | +440 -39 (7) | +687 -4 (8) | +290 -76 (8) | +775 -60 (13) | +1653 -26 (18) | +355 -18 (4) | +3342 -89 (30) | +545 -4 (11) | +3723 -183 (84) |
| 0.0.8 (11-21 01:01) | 296 +17 merges (55 h) | +5617 -1309 (59) | +1560 -141 (19) | +992 -461 (16) | +1586 -985 (21) | +973 -32 (14) | +2058 -227 (30) | +2263 -341 (29) | +6554 -174 (50) | +138 -12 (4) | +4043 -289 (66) | +4160 -95 (35) | +6670 -248 (90) |
| 0.0.9 (11-21 17:34) | 156 (17 h) | +608 -68 (18) | +1468 -163 (14) | +578 -84 (13) | +393 -52 (13) | +595 -70 (7) | +647 -41 (8) | +442 -28 (8) | +380 -22 (13) | +323 -8 (5) | +2021 -165 (61) | +1538 -93 (26) | +3128 -73 (71) |
| 0.0.10 (11-21 23:03) | 55 (6 h) | +350 -77 (11) | +845 -253 (22) | +27 -14 (3) | +109 -10 (6) | +410 -13 (7) | +10 -7 (4) | +100 -18 (6) | +62 -1 (3) | +30 -28 (2) | +1444 -60 (25) | +93 -3 (6) | +1037 -139 (30) |
| after 0.0.10, to the tip (11-22 11:50) | 83 +1 merge (13 h) | +34 -10 (5) | +353 -10 (11) | +686 -113 (10) | +822 -207 (21) | +727 -88 (10) | +142 -26 (4) | - | +230 -38 (14) | +6 -3 (1) | +3638 -344 (53) | +243 -4 (14) | +1766 -37 (39) |

"Sea" is the folder `Scripts/Sea`, which also holds the sky, the weather, the clock and the islands. "other game
code" is Life, Look, Sound and Save. "docs" includes the builders' log (`docs/backlog/LOG.md`, 850 KB).

**Left out as generated or as data** (lines added plus removed over the whole history): the scene file
`SailingTest.unity` (about 100,000 lines over 77 commits), `.meta`, `.mat`, `.asset`, `.prefab` and
`.inputactions` files, project settings and packages, pictures, films and sounds, the scripted run's kept answers
(`tools/tour*.txt`, `tools/lib/fixtures/`, `core/Tests/editor-numbers.txt`, `docs/backlog/pictures/`, about 12,000
lines), `reports/*.csv`, `docs/BACKLOG.md` (about 2,200) and `docs/backlog/tasks.json` (about 1,700). The 18 merge
commits' own conflict resolutions are not counted.

### Kind of change

Each ordinary commit classed from its subject and the task it names (`commit_kinds.tsv`). A task is classed from its
letter (T, C, L = tooling) and, for game tasks, from what its own name says ("found by", "the user's playtest", "No
...", "not ...", "again" = a fix of something built earlier; else new), with 148 hand corrections listed in
`stats.py`. This is a judgment from names, not a measurement. Before 11-16 commits carried no task ids.

| release | new things | fixes of earlier work | rework (the architecture review) | tooling | bookkeeping (docs, backlog) | fixes and rework as a share of commits that change code | ... as a share of code lines added |
|---|---|---|---|---|---|---|---|
| 0.0.1 | 44 | 2 | - | - | 9 | 4% | 2% |
| 0.0.2 | 6 | - | - | - | 1 | 0% | 0% |
| 0.0.3 | 15 | - | - | - | 1 | 0% | 0% |
| 0.0.4 | 4 | 1 | - | - | - | 20% | 11% |
| 0.0.5 | 50 | 13 | - | 12 | 110 | 17% | 14% |
| 0.0.6 | 7 | 4 | - | 5 | 24 | 25% | 7% |
| 0.0.7 | 23 | 15 | - | 2 | 98 | 38% | 24% |
| 0.0.8 | 55 | 38 | 10 | 12 | 181 | 42% | 31% |
| 0.0.9 | 31 | 37 | - | 18 | 70 | 43% | 21% |
| 0.0.10 | 11 | 3 | - | 12 | 29 | 12% | 13% |
| to the tip | 15 | 8 | - | 18 | 42 | 20% | 15% |

565 of the 1,036 ordinary commits (55%) change only the backlog, the log or the handoff.

Where the tasks came from, by what each task's own name says (`origin.md`): of 330 tasks, 155 name no source
(planned), 76 were asked for by the owner outside a playtest, 34 came from the owner's playtests, 52 were found by a
builder or a check while doing something else, 16 came from a review or study. In 0.0.8, 17 of the 75 tasks worked
were "found by" a builder, mostly found filming the storm and the sky.

### How much of each release was re-doing

Two measures, which disagree, and the disagreement is the finding.

By lines (`survival.md`, from `git blame -w -M -C` at every tag over every code file, non-blank lines, moved lines
counted as the same line):

| release | new code lines standing at its tag | older lines it removed or rewrote | of those, written one release before / two before / earlier | older lines removed for each 100 new (all code) | same, game code only |
|---|---|---|---|---|---|
| 0.0.2 | 862 | 47 | 47 / 0 / 0 | 5 | 6 |
| 0.0.3 | 4,435 | 39 | 34 / 5 / 0 | 1 | 1 |
| 0.0.4 | 329 | 47 | 46 / 0 / 1 | 14 | 13 |
| 0.0.5 | 17,068 | 1,031 | 41 / 265 / 725 | 6 | 7 |
| 0.0.6 | 2,287 | 427 | 416 / 0 / 11 | 19 | 25 |
| 0.0.7 | 10,829 | 167 | 0 / 70 / 97 | 2 | 3 |
| 0.0.8 | 23,361 | 764 | 141 / 30 / 593 | 3 | 9 |
| 0.0.9 | 7,499 | 234 | 110 / 23 / 101 | 3 | 5 |
| 0.0.10 | 2,973 | 301 | 48 / 43 / 210 | 10 | 16 |
| to the tip | 5,482 | 252 | 34 / 51 / 167 | 5 | 8 |

Survival of each release's lines (all code): at the next release 88 to 100%, two releases on 88 to 100%, at the tip
0.0.1 91%, 0.0.2 85%, 0.0.3 89%, 0.0.4 81%, 0.0.5 95%, 0.0.6 100%, 0.0.7 97%, 0.0.8 99%, 0.0.9 99%, 0.0.10 99%. The
one large removal was tooling: 0.0.5 replaced 62% of the shell tools with Node ones (T02). Within an interval, code
added and taken out again before the tag: 0.0.1 about 1,740 lines, 0.0.5 about 2,220, 0.0.8 about 1,380, the rest
under 420 each. Over the whole history 12.4% of code lines ever added were later removed (12,996 of 105,009; game
code 15.4%).

By purpose (the table above): from 0.0.7 to 0.0.9 about four in ten code-changing commits were fixes of earlier
work, carrying a fifth to a third of the new code lines.

So a fix here almost never replaces what was wrong. It adds a rule, a constant or a special case beside it. The
six horizon fixes of 11-20 and 11-21 added 1, 2, 3, 11, 2 and 29 lines of game code and removed 1, 1, 1, 2, 1 and 4
(B178 `1909355e`, B192 `6bffb8fd`, B185 `a313d60e`, B199 `ef15bff3`, B194 `0c1b4f88`, B193 `5d31a038`).

### What the next playtest found

| release | who looked next | what was found |
|---|---|---|
| 0.0.1 to 0.0.4 (all 11-15) | nobody played. An autopilot measuring run on 11-16 | boat speeds only: the raft three to four times as fast under sail after its new sail (B22), the canoe heeling 20 to 25 degrees where it had heeled 11 |
| 0.0.5, 0.0.6 (11-17) | the owner, in the Editor, 11-17, after 0.0.6 | "It seemed to work pretty well." 6 problems: the mast (B75), running with a log (B76), the sail in the way (B77), lightning flickering the whole sky (B78), jumping between dock and boat (B79), the wading sound (B80) |
| 0.0.7 (11-18) | no playtest of this release. The owner watched clips and asked for things; on 11-20, on the tip, black shapes on the horizon (B178) | one regression, mended inside 0.0.8 |
| 0.0.8 (11-21 01:01) | the owner alone at sea, 11-21 | "overall it's feeling pretty good". 12 problems, 5 at the horizon or the far sea and sky (B192, B185, B193, B194, B189's rain), 3 in handling (B187, B186, B191), then the fire's glow, the stars, sitting, sounds |
| 0.0.9 (11-21 17:34) | no playtest on file | - |
| 0.0.10 (11-21 23:03) | the owner and two others, 11-22 | "We have a LOT of problems. Let's pause features and do some bug bashing." 6 problems (B239, B240, B241, B242, B245, B246) and 4 new asks (B243, B244, B247, B249). Worked: three players, voice, a raft each |
| the tip | nobody yet | the newest commit's subject (`f9a21439`) says two of the new guards "fail now and then at the tip too" |

Between the owner's first and second playtests (11-17 22:09 to 11-21 02:10) there were 451 commits (0.0.7 and 0.0.8)
and 39,763 code lines added, with the game code going from 26,404 to 41,940 lines.

## (b) The ten most-churned places

Counted over the whole history (`hot_files.tsv`, `hot_funcs.tsv`). "Tasks" is the number of different task ids named
by the commits that touched it; functions are attributed from diff hunk headers, so the per-function counts are
approximate.

| # | place | commits | tasks | lines added / removed over its life | size now | why it keeps moving |
|---|---|---|---|---|---|---|
| 1 | The function that colours every sea pixel: `Sea.shader` `Frag` (the file: 45 commits, 21 tasks, +1204 -306, 899 lines) | 38 | 17 | +473 -184 | one function | Every look of the water is a branch in it: ripples, foam, wake, reflections, calm glass (B65, B74, B90), fog (B66), storm foam (B124, B136), green storm light (B144, B156), the horizon band (B127), the sun breaking through (B138), far islands (B164), the shared air (B167), the wash on the beach (B179). 9 of its commits fall in 0.0.8. |
| 2 | The sky's and weather's main file: `Sky.cs` (`Apply` 29 commits for 15 tasks, `Feel` 21 for 11) | 70 | 36 | +1784 -693 | 1,092 | It is where the weather, the clock, the light, the fog, the rain and the storm all hand their numbers to the shaders. Every weather task (calm B59, fog B60 and B66, breezes B61, storms B50, lightning B126, rain B189, the low sun B235) adds a value here. The most-touched file in the project. |
| 3 | The sky's own drawing: `Sky.shader` `Frag` (15 commits, 12 tasks) with `SkyCommon.hlsl` (32 commits, 20 tasks, +1411 -270, 1,142 lines; `Clouds` 13 commits, `Density` 12) | 21 | 15 | +623 -394 | 230 | The highest turnover of any live game file: 4.4 times its size written and removed. The horizon is drawn here. Chain of fixes each mending the last: rays B62, B68, B70; the storm sky B123; the band B127; the false reflection B139; the black line B178; the black gaps B192; the grey band B185; the grey strip B199. |
| 4 | The scene builder: `SailingTestBuilder.cs` `Build` | 56 | 24 | +281 -73 | 412 (file) | Every new thing in the world is registered in this one function, which then regenerates the scene file: 77 commits rewrote about 100,000 lines of `SailingTest.unity`. Two builders' work meets here on every merge. |
| 5 | The player: `Sailor.cs` (`Update` 22 commits, +274 -173; `LateUpdate` 25 commits) | 53 | 20 | +1887 -1017 | 871 | The most lines removed of any file. Movement, jumping, diving, carrying, resting, hands and the view all pass through two functions; split once by the architecture review (B170) and filling again since (free hands, flying, third person, the dive, all after 0.0.10). |
| 6 | The boat: `Boat.cs` (`FixedUpdate` 23 commits, 8 tasks) | 58 | 29 | +2030 -373 | 1,658 | Each boat feature adds to the same step: the anchor, tying up (B03), the crew's weight (B27), riding out storms at the dock (B102), the move to the core (T13, B112), the capsize at start (B134), getting off a beach (B187), moored rafts (B215), the autopilot peg (B253). Pure growth: five lines added for each removed. |
| 7 | The network session's list of test switches: `NetSession.cs` `Arg` and its fields | 32 | 21 | +34 -0 (file +653 -60) | 594 | Each task that needs a two-player check adds its own command-line switch and its own test class (`NetHandsTest`, `NetDockTest` ...). Nothing is ever removed. |
| 8 | The islands: `Islands.cs` (`Raise` 19 commits, `Make` 14) | 31 | 29 | +1055 -215 | 841 | Nearly one task a commit: flax, surf, the lagoon, rocks, the path, palms, grass, the forest island's ground and trees, far shapes, soft sand, plants. Each adds its step to the function that raises an island. |
| 9 | The debug panel and on-screen readout: `HelmHud.cs` `OnGUI` | 37 | 11 | +243 -101 | 461 (file) | Each skip point, dial and debug button is added by hand to one drawing function (F6 to F9, the glass sea, the forest island, a raft of one's own, the bell, the Debug page). |
| 10 | The start of the game and the skip points: `Castaway.cs` (`Update` +120 -179) | 39 | 23 | +1371 -427 | 925 | The wrecked start, the raft's parts, the first trip's wind and each new skip point for playtests and checks live together; a skip point added for a check changes the file the real start runs in. |

Also moving, outside the code: **the scripted play-through's kept answers**. `tools/tour-quick.txt` was rewritten by
101 commits, `tools/tour.txt` by 78, the Mac's two by 40 and 28, `core/Tests/editor-numbers.txt` by 25. By interval:
45 rewrites in 0.0.5, 13 in 0.0.6, 27 in 0.0.7, 59 in 0.0.8, 18 in 0.0.9, 6 in 0.0.10, 8 since. And
`tools/lib/reports.mjs` (34 commits, 25 tasks, +968 -18): each task adds its own report reader. There are 90
tool scripts at the top of `tools/`, most written by one task to prove itself.

## (c) The regressions

How to read "confidence": **shown** = the breaking diff is quoted or the string search (`git log -S`) lands on one
commit; **builder's account** = from `LOG.md`, not checked by me; **guess** = nobody reproduced it.

### The horizon rows

| what the owner saw | had it been right? | what broke it | confidence | could a check of the time have caught it? |
|---|---|---|---|---|
| Black wave-shaped patches on the horizon (B178, 11-20) | Yes, at 0.0.7 | Two changes meeting. `176dbb5a` (11-16, a frame-rate saving, no task id) made the sky paint black wherever "the sea will cover it" (`if (... d.y < _SeaHidesBelow) return half4(0,0,0,1)`). `6ca609d0` (B139, no false reflection at the horizon, 11-19) then made the sea take its far edge's colour from just below the horizon (`HorizonSkyAbove` replaced by `-dip - HorizonHazeBelow`), which is that black. The builder's bisect names `6ca609d0`. Mended by one line, `1909355e`, in 0.0.8 | shown (both diffs); the bisect is the builder's account | No. B139 took still pictures before and after; the log says the fault shows only with a moving camera low over the waves |
| Black background in the waves, now and then (B192, 0.0.8) | Unknown | Not found. The fix (`6bffb8fd`) paints the hidden strip dim grey in place of black, so a hole shows grey; the hole itself was never seen (0 of 900 filmed frames before and after). The builder suspected the open canoe's lid hiding waves behind it (later B198) | guess | No |
| Even grey band under the clouds by day (B185, 0.0.8) | Yes, before 11-19 | `b9c36db7` (B127, no hard bright band where sea meets sky, 11-19) added the grey haze under any cloud deck (`HazeUnderDeck`). The fix (`a313d60e`) keeps it full only under rain. A thin strip stayed and became B199 (`ef15bff3`) | shown (`git log -S HazeUnderDeck` gives one commit) | No. B127 made its own picture list (`tools/sky-horizon-views.txt`), judged by the builder |
| Foam on far waves that aren't drawn (B193, 0.0.8) | Never right | The foam square has worked out its folds from all waves since it was written (`5130ce6f`, 11-15), while the far sea's mesh leaves the short ones out. Possibly made plainer by the storm foam work (B124, `aa63b48e`, 11-19): guess | shown for the origin | No |
| Far clouds streaked sideways (B194, 0.0.8) | Yes, before 11-19 | `9465bb34` (B122, a storm on the horizon stands as a tower, 11-19) added a long stride over empty air (`EmptyStride = 2.5` steps, 1 km far off). The fix (`0c1b4f88`) caps it at 250 m | shown | No. B122 pictured storm towers, not fair-weather far clouds |
| Muddy horizon behind a player or a tree (B239, 0.0.10) | Unknown | Not reproduced; Blocked. Since B127 and B139 the far sea reads its colour from the picture already drawn at the horizon, and a near thing standing across the horizon covers that spot. The builder also found the new guard for this was measuring moving foam, not the horizon | guess | No. The guard written for it on 11-22 read 3.84 before and after a draft fix |
| Far too much fog (B242, 0.0.10) | Never right; already so in 0.0.8 | The numbers were set by the tasks that built them and never judged by eye: a fog "about once a day at a place" (B60, `c62b8def`, 11-17) is one every 20 minutes of play; clear air reached 30 km, damp 9 km (carried unchanged into `Air.cs` by `dcd65404`, B166). No air or fog file changed between 0.0.8 and 0.0.10 but the fire's glow | shown | No. The fog tests asserted the specified rate |

Three of the four shown breaks in this whole audit are in these rows, all three committed on 11-19 between 00:15 and
15:53, all by tasks that were fixing how the horizon or the storm looked, all in the same three shader files.

### The other rows

| what the owner saw (playtest) | class | origin | confidence | could a check have caught it? |
|---|---|---|---|---|
| Can't work out how to step the mast (B75, 11-17) | never right | the wrecked start, `af017b32`, 11-15 | shown for origin | No; only a person can say it is unclear |
| Can't sprint carrying a log (B76, 11-17) | built that way | carrying, `37b09704`, 11-15 | builder's account | No |
| The sail blocks the view (B77, 11-17) | not built | - | - | No |
| Lightning flickers the whole sky; strobes when time is sped up (B78, 11-17) | never right | `ccc814b3` (B07, the storm looks like a storm), committed 11-17 07:39, the day of the playtest: its own subject says a flash "lights the whole cloud deck" | shown | No |
| Jumping near the dock dives; no jump from the dock (B79, 11-17) | not built | the dive, `27e27dfc`, 11-15, knew nothing of docks | shown for origin | No |
| Wading tinkles (B80, 11-17) | never right | the sounds, `ff5ae451` (B05), 11-17 10:41, the day of the playtest | shown | No; the sound check measured levels |
| A beached boat can't be rowed off (B187, 0.0.8) | not built | the ground gripped a hull at the default 0.6 | builder's account | No |
| The sail flip-flops (B186, 0.0.8) | never right, mended once before | `33561679` (11-15) had already "fixed" the sail changing sides every frame by a rule (go over 12 degrees off dead astern); that rule is what flipped as the raft yawed. The second fix `1f204cf4` changed that one line | shown | No; the first fix was proved by a film |
| The rudder won't stay set (B191, 0.0.8) | not built | - | - | No |
| The fire's glow is a ball on a clear night (B196, 0.0.8) | never right | `af017b32`, 11-15: a glow "that carries over the horizon", the same size in any air | shown | No |
| Stars rise where the sun set (B188, 0.0.8) | never right | the sign of the sky's turn, wrong since `8af59b41` (11-15); copied wrong into the plan for steering by the stars (`4995a2d9`, H03, 11-18), whose tests checked the pole star and the sun but not which way the stars turn | shown | Nearly: the test file existed and tested the code against its own sign |
| Rain, wind and waves each a different way in a storm (B189, 0.0.8) | never right | the sky's rain curtains have drifted with the clouds since `bc0d071e` (11-14); the near rain was slanted with the wind by B125 (`99164d6f`, 11-19), which touched only the near rain and so made the two disagree (guess) | origin shown; the rest the builder's account | No |
| Sitting races with the waves (B195, 0.0.8) | built that way | `0dc8759c` (B131, sitting together hurries a passage, 11-20): sitting alone speeds the game up to four times | shown | No; its check proved the speed-up worked |
| Rowing, sail and step sounds bad (B190, 0.0.8) | never right | `ff5ae451` (B05), 11-17 | shown | No |
| Jumping off the boat still weird (B240, 0.0.10) | built to its spec, second time round | B79 (`3b05500f`, 11-18) kept "diving from the raft in open water as before"; all 21 of its checks passed before and after | shown | No; the checks asserted the behaviour disliked |
| Hands leave you in the mast, legs in the boat (B241, 0.0.10) | broken | `8e0f855b` (B208, hands on everything they hold, 11-21): to reach a low grip it lowers the whole figure (`lowered = ... restLowered + lean`). Measured later at up to 0.25 m into the logs | shown | No; B208's own tool measured wrists to grips only |
| Grass and hills slow you far too much; grass on the path (B245, 0.0.10) | built that way; the grass never right | the slowing is B100 (`f07c67bc`, 11-18, asked for by the owner), down to a tenth of pace straight uphill. The grass's rule to keep the path clear (`bef09082`, B98) was defeated by its own 3 m grid over a 1.7 m path | shown for both origins; the 3 m account is the builder's | No; B100's tool asserted the slowing, no picture looked at the path |
| The rafts at the dock flicker (B246, 0.0.10) | probably broken by two features meeting | a raft of your own (`e9d9dcca`, B182, 11-20) was laid at the nearest deep water; moored rafts (`5229b6f1`, B215, 11-21) were then put in that same water. The flicker itself was never reproduced | guess | No; no three-player check existed until this fix added one |
| A flying mode, third person, a bigger ship, a debug page for a controller (B243, B244, B247, B249, 0.0.10) | not built | new asks | - | - |

### The count

| class | rows | which |
|---|---|---|
| Had been right, broken by a later task, diff shown | 4 | B178, B185, B194, B241 |
| Probably broken by later work, never reproduced (guess) | 3 | B192, B239, B246 |
| Never right since first written; the first time a person looked | 10 | B75, B78, B80, B186, B188, B189, B190, B193, B196, B242 |
| Built as specified, disliked on play | 4 | B76, B195, B240, B245 |
| Not built yet | 8 | B77, B79, B187, B191, B243, B244, B247, B249 |

Checks that existed when each break was made and could have caught it: none. The checks run on every merge were lint,
compile, the tests, the scripted play-through, the frame rate and a two-player run. Pictures were taken by each task
of its own subject (30 separate view lists in `tools/*-views.txt`) and judged by the builder that made the change.
The first checks that compare the look with pictures the owner approved (`tools/golden.mjs`, `781d9105`) and the
first that fail while a playtest problem is present (`tools/guards.mjs`, `4f1648d5`) were committed at 02:10 and
01:57 on 11-22, two hours after the 0.0.10 playtest was written up.

Time from a break to the owner seeing it: B139's black shapes 26 hours (11-19 15:53 to 11-20 18:20); B127's grey
band and B122's streaks about 37 and 50 hours, with 0.0.8 cut in between.

## (d) What I could not reach

- **Nothing was seen.** I did not draw a frame or run a tool that does. "Had it been right" for a look rests on the
  diff, on string searches and, for B178, on the builder's bisect. I could not confirm that any fix works.
- **B192, B239, B246**: no cause is established by anyone. Marked guess.
- **The builders' numbers** quoted from `LOG.md` (pixel counts, seconds, metres) are theirs, not re-measured.
- **New or fix** is judged from task names and commit subjects by a rule with hand corrections (`stats.py`,
  `task_kinds.tsv`). 53 code commits after 0.0.4 name no task and were classed from their words alone. Treat the
  shares as within about ten points.
- **Per-function counts** come from diff hunk headers and attribute a change to the function above its first
  changed line; a new function is counted against its neighbour.
- **The scene file** (25,000 lines, generated) was left out, so a regression made by a setting stored in the scene
  rather than in code would not show in any of this.
- **0.0.9** has no playtest on file; whether it was played is not recorded.
- **Merges**: 18 merge commits' own changes are not in the line counts.
- **Cost and time per task** were not looked at.

## Files in `work\releases\`

`common.py` (areas, exclusions), `stats.py` -> `stats.md`, `commit_kinds.tsv`, `task_kinds.tsv`,
`tasks_by_interval.json`; `blame.py` -> `blame_by_interval.json`, `blame.out`; `survival.py` -> `survival.md`;
`hot.py` -> `hot_files.tsv`; `funcs.py` -> `hot_funcs.tsv`, `hot_funcs_subjects.json`, `funcs.out`; `origin.py` ->
`origin.md`; `commits.txt`; copies of `tasks.json` and `LOG.md` at the tip.
