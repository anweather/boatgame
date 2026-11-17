# Handoff

Dated 2026-11-17 (rewritten whole; the history is in git and `docs/backlog/LOG.md`). The main work branch is
`u1-sailing-test`, pushed. Version 0.0.5 is built and **not released**; 0.0.4 is the last release.

## Read first

1. `CLAUDE.md` (the rules) and `unity/CLAUDE.md` (where things are; driving the Editor; the checks).
2. `docs/backlog/README.md`: who does what, two builders on two machines, how a task is worked.
3. `node tools/backlog.mjs next` (the backlog is `docs/backlog/tasks.json`; `docs/BACKLOG.md` is made from it).
4. `.claude/skills/next-task/SKILL.md`: the curator's loop.
5. `docs/backlog/L01-agreed-words.md`: the plain words agreed with the user.
6. `docs/backlog/LOG.md`, the last entries (B39, B48), and `docs/ROADMAP.md` for the milestones.

## The project

A co-op game of boats, the sea and finding your way, in Unity 6 (URP): nothing random, no combat, few actions,
no words on the screen. You begin shipwrecked on a small island, build a raft by hand, and sail six minutes to
a village's smoke. The world comes from a seed and one game clock, so every machine computes the same sea.

## How we work now (the user, 2026-11-16 and 17)

- **This session (Fable) curates and does not build.** It keeps the tasks, their order and specs, turns what
  builders find into tasks, checks each finished task against its spec, and tells the user in plain words.
- **Opus builds**, one builder a machine, one task at a time (the Agent tool, `model: opus`; the brief's shape
  is in the `next-task` skill). The PC's builder is started by this session. **The Mac** (session
  `SpellValleyMac`, reached with SendMessage) has its own Unity Editor and a clone at
  `~/Documents/Development/boatgame`.
- **Very few messages between sessions:** one full brief, then nothing until the result. Look at git instead
  of asking.
- **Say it plainly to the user:** a task by what it does, never its number alone; everyday words.
- **No comments in code** below the top of a file, and **no direct reads of Unity's time**: `node tools/lint.mjs`
  warns about old ones and fails new ones, on every commit too.

## What is built (each in the log with its numbers)

Since the last handoff:
- The steady starting wind for the first trip (B35).
- A visible rudder (B36, accepted for the raft and the dugout; the longship's helm cannot see over its
  stern, B40).
- **One game clock** (B42, D17: `GameClock`). The scripted run now repeats exactly on one machine; Shift F5
  runs the whole game 1 to 8 times as fast; faster runs differ by 4 s (B46).
- **The world's pace as settings** (B43): day length, start hour, the weather's pace and start, in
  `pace.json`, on the command line and on the debug panel; `node tools/weather.mjs` forecasts.
- **The first landing** (B39): the starting wind holds until you land; 120 m from the dock a warning sign,
  then a gust that breaks a raised mast; you row in; a new mast waits on the dock.
- **Storms can reach the islands** (B48), but far too rarely: see B50.
- **The checks in Node on both machines** (T02: `tools/*.mjs`). Only `release.sh` is left in shell; its Node
  copy has never been run.
- The backlog as a file with dependencies and lanes (`tools/backlog.mjs`: `next`, `take <pc|mac>`, `set`,
  `check`, `render`); the agreed word list (L01); the Mac's study of the 5e game's cell effects engine
  (`docs/studies/5e-effects-engine.md`).

**Not merged:** the Mac's drawing optimization (B44), on `origin/task/B44-fast-on-the-mac` (76ed4ba). On the
Mac every view is faster by 1 to 27% and the 5-second hitch is gone (the ambient light now comes from the
sky's probe); 60 frames a second was not reached. It rebased cleanly onto the tip as the local branch
`verify/B44`, but its check on the PC did not finish (see Loose ends). The PC's numbers before it, at
2560x1440: fair-sea 239.1, island 313.1, the-storm 422.8 frames a second.

## Decisions from the user to keep

All the earlier ones hold (first person only; no words on screen; begins wrecked; parts are real things;
voice is core; the first trip about six minutes; smoke means a village; flax first; the village empty for
now; releases only when asked). From 2026-11-16 and 17:
- A new game's first act is always "build the raft, reach the village": the starting wind until landed, and
  the gust that takes the mast near the dock (built, B39). The starting wind blowing everywhere until then
  is fine.
- **Days of 20 minutes; a storm about every day and a half** where you are, by day and by night. Most storms
  light (rain), now and then a great one (huge waves, lightning), with a dial. **The stormy seas:** one region
  of nearly constant storms. Every number a setting. A session is about an hour. (B50: specified, not started.)
- Storms must be able to reach the islands. A story idea kept for later (S02): a great storm destroys the
  village and you build a bigger boat to take the villagers to a new island.
- The effects engine comes from the 5e game, **nothing from Punchy**; it is "build new, borrowing the ideas".
- Prefer optimizing the drawing to lower-detail settings.
- Tools in Node, one copy for both machines.
- F5 (the day and the weather) and Shift F5 (the whole game) are fine as debug keys.
- **Run overnight with two builders:** the Mac starts pulling tasks off the backlog too.

## Next steps, in order

1. **Sort out the PC's Editor** (Loose ends), then finish checking B44 on the PC. On `verify/B44`: rebuild
   the scene (`node tools/compile.mjs build`), tests, lint, build, then
   `node tools/bench.mjs 2560 1440 "" -bench-views fair-sea,island,the-storm` (each within 3% of the numbers
   above, or better), `node tools/tour.mjs quick` (drawing changes should not move its hash from the tip's),
   `node tools/net.mjs <folder> 30`. If it passes, fast-forward `u1-sailing-test` and set B44 done.
2. **Start the PC's builder on B50** (`docs/backlog/B50-a-storm-every-day-and-a-half.md`; lane pc). It is
   large: if one part fights the others, split it. After it: B06 surf, B07 the storm's look, B05 sound.
3. **Brief the Mac once for the night** (not yet sent): read `docs/backlog/README.md` ("Two builders, two
   machines"), then loop `node tools/backlog.mjs take mac`. Its queue: T03 (its own expected numbers for the
   scripted run), B11 (washed up after losing the boat), B09 (flax), B10 (the village weaves a bigger sail).
   It merges its own work by those rules and sends one message when its queue is done or it is stuck.
4. **L02**, the curator's own: rewrite the glossary and the docs in the agreed words.
5. **Ask the user**, none blocking:
   - Is the gust's warning sign strong enough? The pictures in `docs/backlog/pictures/B39/` show the water
     darkening all at once, not a clear band coming.
   - Should the gust throw an empty-handed player off the raft?
   - The lower-detail settings the Mac proposed, and the study's eight questions.
   - To play for twenty minutes (P01): nobody has yet.

## How to work here

- The Editor open on `unity/` on each machine; everything through the `unity` command line. After code
  changes `node tools/compile.mjs`. The checks: `node tools/tests.mjs --quiet`, `node tools/tour.mjs`
  (`quick`, `repeat <n>`, `from <s>`; a closing line gives the run's hash), `node tools/build.mjs`,
  `node tools/net.mjs <folder> 30`, `node tools/lint.mjs`, `node --test "tools/**/*.test.mjs"`.
- One branch a task from `u1-sailing-test`, fast-forward merge, push. Commit messages from a file
  (`git commit -F`), a blank line before the trailers.
- **A builder is using the project folder while it works.** For the curator's own commits then, use a spare
  working copy: `git worktree add <scratch folder> origin/u1-sailing-test --detach`, commit,
  `git push origin HEAD:u1-sailing-test`, remove it.
- Gotchas that cost time:
  - The Editor grows over a long day (16 GB once): restart it when free memory is under 6 GB.
  - **Changing branches or rebasing under an open Editor when the scene file differs can leave it stuck on a
    dialog** (it says "ready" but answers nothing). Do it with the Editor closed, or rebuild the scene after.
  - A stopped builder cannot be continued by message: start a fresh one with what the last one found.
  - The Mac and the PC each repeat the scripted run exactly, but not each other's.
  - The storm scenes of the scripted run are chaotic and prove less than the calm ones.
  - Long shell heredocs break, and they mangle C#: write files with the Write tool.

## Loose ends

- **The PC's project folder is on the local branch `verify/B44`, and the Editor (pid 35620) is very likely
  stuck on a dialog** after that branch change: `unity status` says ready, a command times out. A check job
  (`node tools/compile.mjs build`, started by the last session) may still be waiting on it. The last session
  was not allowed to close the Editor. The user should look at the Unity window and dismiss the dialog
  (reload the scene from disk), or restart Unity; then `git checkout u1-sailing-test`.
- The Mac is idle after B44 and has had no brief for the night.
- B50 has grown three times in a day (frequency, the stormy seas, storm sizes).
- A Mac build's settings share Unity's template app ID with Punchy (B45).
- Two old comments still name deleted shell scripts (`SailingTestBuilder.cs`, `Sky.cs`); they go with the
  comment clean-up (C02: 2,361 old comment lines).
