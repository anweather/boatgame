# The process: how tasks are specified, proved, merged and released, and where problems got through

Audit of 2026-11-22, read-only, at `origin/u1-sailing-test` (7239c672). Scripts and their outputs are in
`C:\Users\Andrew\Audit\2026-11-22\work\process\` (named in brackets). "LOG" is `docs/backlog/LOG.md`.
Anything marked **guess** I could not show.

## The short answer

The checks are honest and many, but almost none of them looks at what the player looks at. Every picture a
task has ever closed on was taken in the Unity Editor; no tool can take a picture from the built game. The
checks that do run on the built game give numbers about play (distances, times, frame rate), never the look.
So a visual problem can only be found by the user. When the user reports one, the builder tries to see it
in the Editor, often cannot, and the task is closed anyway.

## 1. The numbers

### Size of the work (`tasks_stats.py`, `parse_log.py`, `durations.py`)

| | |
|---|---|
| Tasks in the backlog | 333: 271 done, 36 ready, 18 later, 4 waiting on the user, 2 blocked, 2 in hand |
| Done, by kind | 219 game (B, H, W, D), 44 tooling (T), 8 other |
| Sizes of all tasks | 230 S, 90 M, 13 L |
| Log entries | 294 (271 task entries, 21 batch entries, 2 other) |
| Commits | 1,054 in nine days; 521 of them are docs or backlog commits |
| Releases | ten (0.0.1 to 0.0.10); three in the last 22 hours of 2026-11-21 |

Tasks set done a day (from the history of `tasks.json`, which starts 2026-11-16):

| Day | Game | Tooling | Other |
|---|---|---|---|
| 11-16 | 19 | 2 | 3 |
| 11-17 | 27 | 5 | 2 |
| 11-18 | 39 | 5 | 0 |
| 11-19 | 23 | 2 | 1 |
| 11-20 | 32 | 1 | 0 |
| 11-21 | 61 | 20 | 1 |
| 11-22 | 19 | 9 | 0 |

On 11-22 more lines were added to tools (3,868) than to the game (3,619): the guard-rail day.

### Where each task's proof ran (`classify.py`, by the words of each entry's "Proved" and "Layers" lines)

| | All (271) | Sea, sky, fog, horizon look (81) | Other game (143) | Tooling (45) |
|---|---|---|---|---|
| Names a check run on the built game (the scripted run, two players, frame rate) | 162 (59%) | 57 (70%) | 93 (65%) | 10 (22%) |
| Leaves the built-game checks to "the batch's" | 41 (15%) | 8 (9%) | 22 (15%) | 11 (24%) |
| No built-game check at all | 68 (25%) | 16 (19%) | 28 (19%) | 24 (53%) |
| Pictures or films in its proof | 116 (42%) | 50 (61%) | 59 (41%) | 7 (15%) |
| **A picture taken from the built game** | **0** | **0** | **0** | **0** |
| Core (.NET) tests | 108 (39%) | 39 (48%) | 62 (43%) | 5 (11%) |

Weakness: word matching on free text; "visual" is chosen by words in the task's name. The zero is not a
matter of wording: of 111 tools, only `tour.mjs`, `net.mjs`, `bench.mjs`, `build.mjs` and four guards start
the built game (`toollist.txt` and the import scan), and none of them saves a picture for judging the look.
For visual tasks the built-game checks that ran were the frame rate (50 of 81) and the scripted run's
numbers (42 of 81), neither of which can show a grey band or a black patch.

The trend for visual tasks: on 11-17 to 11-20 between 64% and 93% named a built-game check themselves; on
11-21 it was 50% with 42% left to the batch; on 11-22 none named one.

### What was left unproved, found, and asked (`classify.py`, second half)

| | Entries | Share of 271 |
|---|---|---|
| "Not proved" says something other than nothing | 216 | 80% |
| "Found on the way" says something | 171 | 63% |
| "For the user" asks something (191 question marks) | 134 | 49% |

Kinds of "Not proved" (an entry can be in several): needs the user's eyes, ears or feel 108 (50%); something
not run or not measured 46 (21%); needs a build or a hand at the keys 34 (15%); two players or online 32 (15%);
the other machine 18 (8%); "chosen, not worked out" 13 (6%); "in motion, stills only" 11 (5%).

### Batches (LOG batch entries and the commits that close a batch; listed in `commits.txt`)

| | PC | Mac | Cloud and core branches |
|---|---|---|---|
| Batches | 14 | 14 | 9 merges |
| Tasks in them | 66 | 37 | about 25 |
| Typical size | 5 (largest 6) | 2 to 3 (largest 6) | 2 to 4 |

- Times a batch's checks failed on a real fault and a task was dropped or handed back: **0**. "Bisect: nothing
  failed" (or "no check failed") is written 14 times in LOG.
- Times a bisect was run in a batch: 3, each because the scripted run's kept numbers moved, each ending
  "understood, not a regression" (B182's batch by hand because the tool did not close the Editor; T27's batch
  by hand; the PC's batch of 11-22 with `stack.mjs`).
- Bisects that did find a fault: 2, both started by a person or the other machine, not a batch: the black
  line at the horizon (B178, found by the user, traced to B139) and the raft capsizing at the start (B134,
  found by the Mac).
- The kept scripted-run files were rewritten in 176 commits in eight days (`tools/tour*.txt`). A check whose
  expected answer is replaced about every task is a record, not a check.

### Sizes against time (`durations.py`, `gaps.py`)

| Size | Tasks with both a "doing" and a "done" commit | Median, doing to done | Middle half | Over 2 hours |
|---|---|---|---|---|
| S | 147 | 106 min | 57 to 187 | 42% |
| M | 51 | 104 min | 58 to 166 | 39% |
| L | 6 | 176 min | 123 to 227 | 83% |

Weakness: wall time from the commit that marks a task in hand to the commit that marks it done. In a batch
every task is taken at the start and set done at the end, so this is the batch's time, not the task's.
The other measure I tried (the gap between one task's code commit and the next) is useless after 11-20:
a batch's commits all carry the same minute. So since batching began, git cannot say how long any one task
took. What can be said: the PC closed 51 tasks in ten batches between 01:01 and 22:51 on 11-21, 25.7 minutes
a task, which agrees with the README's "S: 20 to 30 minutes". By the measure available, S and M are the same.

### Specs (`score_specs.py` over all 299 spec files; 45 sea and sky specs and 21 play specs read by hand)

| | All 299 | Hand-read sea, sky, horizon (45) |
|---|---|---|
| Has a "Done when" | 285 (95%) | 45 |
| Asks for pictures or films | 158 (52%) | 41 |
| A number with a limit on the thing itself (not the frame rate) | not scored by script | 14 (31%) |
| A measure asked but no limit ("measured, before and after") | | 11 (24%) |
| Pictures before and after, and the frame rate, nothing else | | 20 (44%) |
| Names a built-game check of the look | | 0 |
| Names a film or motion | 61 (20%) | 9 |

By date the 45 split sharply: of the 11 written up to 11-18, ten have a number with a limit and a named tool
(for example B66: "a dark shape told from the fog at the set distance within 25%"). Of the 34 written from
11-19 on, four do. The usual line became "Pictures at the horizon, before and after, cropped. Frame rate
(the 7% rule)" (B127, word for word). Any two pictures satisfy it.

Of the 14 horizon and sea specs that came from the user's own words, 3 name a measure that could show the
complaint (B178's count of dark pixels, B192's count of black frames, B239's guard), and two of those three
turned out not to (below).

Specs rewritten after the user saw the result: none. 21 specs changed after done, all in one bulk rewording.
No task was ever reopened (0 of 271). A problem that comes back gets a new task, so the backlog never
shows that a task failed.

### Releases

| Release | Tagged | Minutes after the last game-code commit | Code commits since the last release |
|---|---|---|---|
| 0.0.5 | 11-17 15:18 | 29 | 68 |
| 0.0.6 | 11-17 20:19 | 7 | 12 |
| 0.0.7 | 11-18 17:47 | 6 | 38 |
| 0.0.8 | 11-21 01:01 | 70 | 113 |
| 0.0.9 | 11-21 17:34 | 0 (the same second as B227's commit) | 69 |
| 0.0.10 | 11-21 23:03 | 11 | 17 |

`tools/release.sh` zips whatever build is in the folder and publishes it. It checks that git is clean and
pushed; it runs no check and does not confirm the build was made from that commit. There is no release
checklist in the README or the skills, and LOG has no entry for any release. No release was preceded by
anyone or anything looking at the built game's horizon, sea or sky.

### The check layers, and when each began

| Layer | Since | Runs in | Can it see a wrong look? |
|---|---|---|---|
| Lint, Editor tests, core tests | 11-16, 11-17 | Editor, .NET | no |
| The scripted run | 11-15 | the built game | no (numbers of play) |
| Two players | 11-15 | the built game | no |
| Frame rate | 11-15 | the built game | no |
| A task's own pictures and films | 11-14 | the Editor | only what the builder chose to frame, once |
| Guards (15) | 11-22 01:57 | 11 in the Editor, 4 in the built game | the horizon and fog guards are Editor ones |
| Golden views (24) | 11-22 02:10 | the Editor | nothing yet: no approved picture exists |
| Nightly run | 11-22 02:16 | its own clone | runs the above |

Of the 12 problems in the 0.0.8 playtest and the 6 problems (not wishes) in the 0.0.10 playtest, **none** was of
a kind any standing layer of the time could have caught.

## 2. Findings, worst first

### F1. Nothing looks at the built game's picture, and the user plays the built game

Evidence: the zero in the table above. The golden views' own spec says "About 25 views **in a build**"
(`docs/backlog/T43-golden-views.md`); the tool that was built takes them "in the open Editor"
(`tools/golden.mjs`, line 2), and the task was closed done. The horizon guard and the fog guard also run in
the Editor (`tools/guards/horizon.mjs`, `far.mjs`).

What it cost: the muddy horizon (B239) is blocked because it cannot be seen in the Editor; its log lists
"Not tried: a build at Low detail (render scale 0.75)". The black line's mend said "Not proved: in a build
at the very spot the user played" (B178), and the user saw black again in 0.0.8 (B192). B167's entry: "not
looked at in a build". Whether the Editor and the build really draw differently here is another helper's
question; the process point is that nobody could have known.

### F2. Tasks closed done on a measure that did not show the problem

| What the user saw | Closed as done on | Why that did not show it | Came back as |
|---|---|---|---|
| A reflection at the horizon (B139, 11-19) | still pictures of four views, brightness numbers | "Not proved: in motion (stills only)". It drew a black line that shows only with a moving camera low over the waves | black shapes on the horizon (B178, bisected to B139) |
| Black shapes on the horizon (B178) | a count of dark pixels in Editor films | Editor, not the build, not the user's spot | black gaps in the waves in 0.0.8 (B192) |
| Black gaps in the waves (B192) | "the count before and after is 0 and 0, and it proves nothing" (its own log) | never caught; set done all the same | not known; B198 mended one possible cause, "whether this was the black the user saw" not proved |
| A hard bright band (B127) | brightness of the brightest row; it made the horizon "a dim grey haze" on purpose | the measure rewarded grey | "a uniform grey band ... looks like something's missing" in 0.0.8 (B185) |
| The grey band (B185) | pictures from the tool | the picture tool drew a world 6,371 km round; the player's is 600 km (B199's log; mended by T27) | the thin grey strip (B199), same day |
| Hands on what they hold (B208) | each wrist within 0.08 m of its grip | measured the hands, not the body | "you end up in the middle of the mast" in 0.0.10 (B241): legs 0.09 to 0.25 m inside the logs at every hold |
| Jump between dock and boat (B79) | 21 scripted checks | "Not proved: in a played build by hand" | "jumping off the boat still weird" (B240) |
| The path is the quick way (B100) | the path 33% quicker than the straight line | it did that by slowing the hill to a tenth | "grass and the hill slow you far too much" (B245) |
| Rafts moored at the dock (B215) with a raft of your own (B182) | two players, each raft within 1 m on both machines | never asked for a raft while standing on the dock | "rafts at the dock flicker and can't be used" (B246): one raft was laid inside another |
| The dock flicker (B246) | three copies on one Mac | "the rapid flicker itself was never seen here"; done all the same | not yet known |

Three of these (B192, B246, and B185 with its strip still there) were set done with the builder's own log
saying the problem was not shown fixed. The overnight order of 11-21 ("be fast, don't get blocked ... a task
stuck 40 minutes is pushed as far as proven and set blocked", HANDOFF) asked for blocked in that case; they
were marked done. B239 on 11-22 did it properly: not reproduced, so blocked, with a question for the user.

### F3. "Not proved" is honest and then nothing happens to it

80% of entries list something. Nothing in the README or the `next-task` skill turns a "Not proved" line into
a task; only "Found on the way" becomes rows. I followed 45 sea and sky entries with a "Not proved"
(`classify.py` prints them) and the play ones in F2. The exact thing left unproved later broke in at least
eight: B139 and B146 ("in motion"), B127 ("whether it is too much is the user's"), B178 ("in a build"),
B185 (the strip), B79 ("in a played build"), B208 ("how it looks in motion"), B100 ("the crawl may feel too
slow"). In only one (B185 to B199) was a follow-up task made before the user found it.

"Found on the way" does better: of 20 findings I traced by hand, 13 became tasks (for example the canoe lid,
B198; the picture tools' wrong world, T27; the unsteady jump guard, T49) and 7 were dropped (for example the
rain shaft's hard sides at the horizon, B146; the joiner's hand 0.1 m off the sheet, B208). 46 tasks are named
"found by" something, against 171 entries with findings. The sample is mine, not random.

"For the user": 191 questions in 134 entries. There is no list of them with answers. HANDOFF's note before
0.0.9 lists about twenty open and one answered. **Guess**: most were never answered; I could not measure it.

### F4. The specs stopped saying how to tell

Early specs carried their own proof that the measure works: B19's "deliberately undoing the fix makes the
same line say more than 0%". From 11-19 the look specs are "pictures before and after" (table above), written
by the dozen each day. "Done when" lines not met are still closed: B240 asks for "two players, the joiner
jumping off too" and its log says that was not run; B241 the same for the joiner's body; B185's second line
(the older horizon views unchanged) "were not taken again".

### F5. Batches catch nothing new, and hide which task did what

28 batches, 103 tasks, no fault caught. Meanwhile two faults went through batches into 0.0.9 and 0.0.10
(B208's body in the mast, B215's rafts laid in each other), and the muddy horizon reached 0.0.10 from a
source not found. What a task loses in a batch: its own full scripted run before and after (so "which task
moved which line is inferred", B191's log); its own build and two players ("the last batch ran it");
and, on the Mac, the guards as a set and the golden views (three of the Mac's log entries of 11-22 say "not run";
`golden.py` needed a library the Mac lacked; T48 mended the tool, the Mac's run "waits").
The batch saves real time (about 26 minutes a task against about 100 before). The loss is not the batch
itself; it is that the batch's checks are the same number checks that could not see these faults singly.

### F6. The new guard rails are partly hollow

- Golden views: `docs/golden/` does not exist. All 24 views print "WAITS: no approved picture yet" and the
  tool exits clean (`C:\Users\Andrew\Nightly\2026-11-22-0320\golden.log`). "Compared each batch" compares
  nothing until the user approves the sheet (open in HANDOFF). The first nightly summary line even reads
  "golden views as approved" when none was.
- The horizon guard as first merged measured its own noise: 3.84 on the tip with and without the draft
  fix (B239's log). Reworked, it reads 0.06 and passes, while the user's muddy horizon is still not
  reproduced. A green guard now stands over an open problem.
- The nightly: the summary's two lines are not two nights. They are two runs 51 minutes apart on the night
  the tool was built (finished 03:15 and 04:06 on 11-22, `night.json` file times), both before the day's
  fixes. Of the seven failing guards, five were written to fail until their fix landed (body, walk, jump,
  far, horizon) and the fixes landed that day. The other two (castle, errors) got tasks the same morning
  (B250, T45, T49, done). So yes, it was acted on. What remains: two guards fail at random (body, tied;
  B258 and T51 are ready), and the last PC batch ran the 22-minute guard set three times to tell noise from
  fault, about 66 minutes.
- A guard's limit can be set from the failing number ("horizon and moored's limits are set before their
  fixes", T44's log).

### F7. Two machines: little direct breakage, steady friction

Direct harm is small: 11 conflicts mentioned in LOG, all settled in place; one real fault found by the other
machine (B134). The friction is the kept numbers: each machine keeps its own scripted-run file, each batch
on one moves the other's, and a task was spent finding why (T35). The Mac ran tools the PC wrote without the
PC's libraries (golden views), so the Mac's playtest fixes of 11-22 (fog, jump, grass, dock) went in checked by
five guards run for them on the PC, not the whole set, and no golden views.

### F8. Releases follow the last merge by minutes

Table above. 0.0.9 and 0.0.10 went out 5.5 hours apart, the second 11 minutes after a batch. The 0.0.8
playtest's fixes were built overnight and released with new features in the same build (0.0.9 held for
plants, moored rafts and hands in the sand: commits e5d3da1a, 87607194, 93726c93), so the fix release carried
the next set of faults.

## 3. Proposed changes

| # | Change | Fixes | Costs |
|---|---|---|---|
| 1 | Take the golden views and the look guards (horizon, far) from the built game, at the settings a player gets. The build already has fixed bench views and can write frames (`FrameMeter.cs`). | F1, F6 | one M task; then about 3 to 5 min a batch (the build is already made for the scripted run) |
| 2 | The user approves the 24 golden pictures once; until then say "no golden views" in every summary, never "as approved". | F6 | 10 minutes of the user; no builder time |
| 3 | A playtest problem is taken in two steps: first shown (a film or a number that is wrong on the tip, from the built game); only then fixed. Not shown in 40 minutes: blocked with a question, never done. The game's own F10 note (picture and place) is asked for with each playtest row. | F2 | none per task; some tasks wait a day for the user |
| 4 | Every visual spec's "Done when" carries the user's words as a measure, and the measure is run on the old code first and must fail there (B19's pattern). | F2, F4 | 5 to 10 builder min a visual task; 2 curator min a spec |
| 5 | Looks at the sea and horizon are judged on a film from a moving, rocking deck, not stills. | F2 (B139, B178) | 1 to 2 min a task |
| 6 | The curator turns each "Not proved" that says build, motion, two players or the other machine into a row, or writes "accepted" beside it. A weekly count of open ones. | F3 | about 2 curator min a task |
| 7 | One page of the user's open questions with answers, made from the log; a question a week old is dropped or decided by the curator and said so. | F3 | a small tool task (S); no builder time after |
| 8 | A release is its own step: the nightly set run on the release commit's build, and the playthrough films and golden sheet sent to the user before the tag. Fix releases carry fixes only. `release.sh` refuses a build not made from HEAD. | F8 | about 50 min unattended a release; one S task |
| 9 | Replace the scripted run's kept hash with a band for each line (crossing time within 3%, and so on), so "moved" is rare and means something. | F5 | one M task; saves the "understood" paragraph in every batch |
| 10 | A guard that fails at random is taken out of the set the same day and fixed before it goes back; a guard's limit comes from the spec, not the failing number. | F6 | saves about 45 min a batch now spent on reruns |
| 11 | A task that came back is linked to the one it came back from in `tasks.json` ("after": B178), so the count of returns can be seen. | F2, F4 | seconds a task |
| 12 | In a batch, a task that draws anything gets the golden compare on its own commit before it is stacked. | F5 | about 4 min a visual task (after change 1) |

## 4. What I could not reach

- Whether the Editor and the built game really draw the horizon differently. The log records no clear case
  either way; I did not start Unity or a build.
- How many of the user's 191 questions were answered: no record to count from.
- Per-task time since batching began: git cannot give it.
- Which builder (PC, second PC clone, Mac) made each commit: all carry the same author; I used the words in
  LOG headings (80 PC, 72 Mac, 119 unsaid) and `tasks.json`'s "by" field.
- The curator's briefs to builders are not in the repository, only the skill that shapes them.
- The "found on the way" and "not proved" follow-ups are hand samples (20 and about 55), not the whole set.
- Whether B246's dock flicker and B192's black gaps are truly gone: nothing since has shown either way.
