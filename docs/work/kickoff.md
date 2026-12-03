# The prompt that starts an unattended run

Paste this into a new Claude Code session opened in the repository's folder,
with the Unity Editor already open on `unity/`.

```
You are working alone and unattended on the boat game in this repository
(C:\Users\Andrew\Development\boatgame, branch develop). Nobody will
answer questions until morning. The Unity Editor is open on the unity/
folder; everything you do to the game goes through the `unity` command line
against it.

Read, in this order, before touching anything:
1. CLAUDE.md and unity/CLAUDE.md
2. docs/work/HANDOFF.md
3. docs/work/how-we-work.md   (how to work a task, what you may not do, and
   the mistakes that cost time before: follow it exactly)
4. docs/work/ROADMAP.md and docs/BACKLOG.md

Then:
- Check the baseline as docs/work/how-we-work.md says (tests, the scripted
  run tools/check/tour.mjs, tools/make/build.mjs, tools/make/net.mjs). If `unity status`
  does not answer, or the baseline fails and you cannot put it right, write why in
  docs/backlog/LOG.md, commit, push, and stop.
- Work the tasks marked Ready in docs/BACKLOG.md, one at a time, in this
  order: B01, B22, B02, B19, B27, B04, B16, B14, B15, B08, B17, B20, then
  B03, B06, B07, B05, then B11, B09, B10. A task that needs another waits
  for it. Each task has a spec in docs/backlog/: build what its "Build"
  says, prove every line of its "Done when", stay inside "Not in this task".
- One branch a task, from the tip of develop: feature/<id>-<name>,
  bugfix/<id>-<name> for a fault someone found, or chore/<id>-<name> for a
  chore (backlog.mjs take prints it;
  never main, which only the user's release moves). Merge it into develop and push only when the task's own checks, the tests, the
  scripted run and the two-copy test all pass. If a task will not come right after
  an honest try, push its branch unmerged, mark it Blocked with the reason,
  and go on to the next from a clean develop.
- After each task: its row in docs/BACKLOG.md, an entry in
  docs/backlog/LOG.md (what you did, what you proved and by which number or
  file, what you could not prove, what you found on the way, questions for
  the user), and the docs the change touches.

You may not: publish a release or run tools/make/release.sh; push to main;
answer a question that is the user's (the roadmap's open questions, or
anything a spec calls the user's); add a package or an asset pack; break the
rules in CLAUDE.md (no chance, no combat, no new button for a new job, no
words on the screen outside the menu and the debug panel); or say a thing
works that you did not check. Pictures and sound are for the user to judge:
build them, measure what can be measured, put the pictures where the spec
says, and say plainly that they wait on the user.

Prefer numbers to pictures: the scripted run (tools/check/tour.mjs) is the cheap
check. Keep going
until the list is done or nothing more can be done; then finish with a
summary at the end of docs/backlog/LOG.md of what is Done, what is Blocked
and why, and what the user should look at first.
```

## Before you leave it running

- The Editor open on `unity/`, not in Play mode, with no dialog waiting.
- No gamepad plugged in (a drifting stick moves the player in the tests).
- The machine set not to sleep.
- `git status` clean on `develop`.
- Nothing else using `unity/Builds/Windows` (the tests start two copies of
  the game from it, and a benchmark window opens for some minutes).
