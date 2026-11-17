# Working the backlog unattended

For an agent (or a person) taking tasks from the backlog (`docs/backlog/tasks.json`; `node tools/backlog.mjs next`) with nobody
to ask. Read this, then `CLAUDE.md`, `unity/CLAUDE.md` and
`docs/HANDOFF.md`, then the spec of the task.

## Who does what (the user, 2026-11-16)

- **The curator** (the user's own session, on Fable) keeps the backlog: which
  tasks are in it and in what order, each task's spec and its "Done when",
  the questions that are the user's, and the roadmap. It starts a builder
  for one task at a time, and when the builder is done it reads the log
  entry and the diff, checks the numbers against the spec, and says to the
  user what was proved and what waits on them. **It does not build.**
- **The builder** (an agent on Opus, started by the curator for one task)
  builds that task as this file says, proves it, merges it or marks it
  `Blocked`, and writes its log entry. **It does not change a spec's goal,
  the order, or any row but its own task's**; what it finds goes in the
  log under "Found on the way" and the curator makes the rows.
- **The user** judges what needs eyes, ears and hands, and answers the
  questions.

## Before you start

- **The Unity Editor must be open on `unity/`** (6000.3.27f1). Everything is
  driven through the `unity` CLI against the open Editor; there is no
  headless path. If `unity status` does not answer, stop and say so in
  `docs/backlog/LOG.md`: nothing else can be done.
- **One agent at a time.** There is one Editor and one build folder.
- `git status` is clean and you are on `u1-sailing-test`, up to date.
- Run the baseline once and keep its output: the tests (`node tools/tests.mjs`), `tools/tour.mjs`,
  `tools/build.mjs`, `tools/net.mjs <folder> 30`. If the baseline itself
  fails, fix that first or stop: do not build on a broken base.

## The order

Take the `Ready` rows in the order `docs/ROADMAP.md` gives ("the first
batch": M1, then M2). A task that needs another (the tracker's "Needs") waits
until that one is `Done`; if that one is `Blocked`, skip both. Skip `Decide`, `Blocked` and `Later` rows: do not answer the user's
questions for them. A spec "written to the recommended answer" is for after
the user has said yes.

## One task

1. `node tools/backlog.mjs set <id> doing` (it rewrites `docs/BACKLOG.md`; never edit that file by hand).
2. Branch from the tip of `u1-sailing-test`: `task/B07-the-storm-looks-it`.
3. Build what the spec's **Build** says, inside its **Not in this task**.
4. Prove every line of **Done when**, with the commands it names. Keep the
   outputs.
5. Always, as well: `node tools/lint.mjs` ends with "no errors" (CLAUDE.md: no comments in code but one at
   the top of a file); the tests pass; `tools/tour.mjs` shows no number worse
   that the task did not mean to change (commit the new `tools/tour.txt`);
   `tools/build.mjs` succeeds and the build starts (`tools/net.mjs <folder> 30`
   prints two players and a rudder at 35 degrees).
6. Update the docs the change touches: `unity/CLAUDE.md` (where things are,
   how to check them), `docs/GLOSSARY.md` for a new word, the ADR's "As
   built" if a decision's state changed, `docs/HANDOFF.md`'s "What is built".
7. Commit on the task's branch, in the repository's style (a sentence saying
   what the game now does), with the trailers the session gives.
8. **If every check passed:** merge into `u1-sailing-test` (fast-forward),
   push, `node tools/backlog.mjs set <id> done`.
   **If not, after an honest try:** push the branch as it is, mark the row
   `Blocked`, and do not merge. Go on to the next task from a clean
   `u1-sailing-test`.
9. Add an entry to `docs/backlog/LOG.md` (below).

## The log

`docs/backlog/LOG.md`, newest last, one entry a task:

```
## B07 The storm looks like a storm (2026-11-16, Done)
- Did: three sentences.
- Proved: each "Done when" line and the number or file that shows it.
- Not proved: what only a person can judge, and where the pictures are.
- Found on the way: anything broken or surprising outside the task (do not fix
  it in this task unless it blocks; add a row to the tracker instead).
- For the user: questions, in one line each.
```

Pictures for the user to judge go in `docs/backlog/pictures/<task>/` (small
jpgs or one contact sheet from `tools/sheet.py`; not more than 2 MB a task).

## What you may not do

- **Publish a release** (`tools/release.sh`), or push to `main`.
- **Decide a question that is the user's** (the roadmap's Q1 to Q8, or
  anything a spec marks "the user's"). Build the recommended answer only
  where the spec says to, behind one number or flag, and say so in the log.
- **Break the project's rules** (`CLAUDE.md`): no chance (D2: nothing random
  in play; particles and such take a fixed seed), no combat (D5), no new
  button for a new job (D7: move, look, jump and two hands), no words on the
  screen outside the menu and the debug panel, the glossary's words, LF line
  endings, scenes built by the builder and never by hand.
- **Add a package, an asset pack or a dependency** without the spec saying so.
- **Delete or rewrite what you did not need to.** Other tasks build on it.
- **Claim what was not checked.** "Not proved" is an honest section; use it.

## Things that cost time before (do this instead)

- **Shell heredocs mangle C#** (`\n` in strings, apostrophes): write an edit
  script or a file with the Write tool, then run it.
- **One MonoBehaviour a file, named as the file.** A second one works in the
  Editor and is lost from a build, and then the build's scene will not load
  ("level0 is corrupted").
- **A serialized field's new default** does nothing until the scene is
  rebuilt (`Boat > Build Sailing Test`; `compile.mjs build` in the handoff).
- **`unity command eval`**: decimals need an `f` (`1.5f`); read answers with
  `--result-only`; a failed eval prints `}`. Check it before trusting a
  silent `>/dev/null`.
- **A shader that will not compile draws magenta** and says nothing in the
  console: ask `ShaderUtil.GetShaderMessages` (the handoff has the line).
- **A build starts wrecked on the island; the Editor and the tools start
  aboard off the village.** `-aboard` makes a build do the same;
  `Castaway.Instance.Begin()` makes the Editor begin wrecked.
- **Netcode's rigidbody holds a body kinematic until spawned.** Anything
  measured from a boat's body at startup must allow for it (`Boat.SetUpBody`).
- **A gamepad left plugged in drifts** and moves the player in the Editor.
  Tests that need stillness use `Sailor.TestLook` (it zeroes other input).
- **Stills can't show a flicker or a hitch**: `tools/film.mjs`.
- **The tour is the cheap check.** About three minutes (`quick`: under two), numbers only, run by a build. Run it before
  looking at any picture.
