# T03. Each machine keeps its own expected numbers for the scripted run

**Size:** S · **Group:** how we work · **Needs:** T02

## Goal

A builder on the Mac can tell whether its change made the game worse. Today
the kept files of the scripted run (`tools/tour.txt`, `tools/tour-quick.txt`)
are the PC's, and the Mac's run, though it repeats exactly, differs from
the PC's in the storm, overboard and dock scenes.

## Build

1. `tools/tour.mjs` keeps its lines in a file of the machine it runs on:
   `tools/tour.txt` and `tools/tour-quick.txt` on the PC as now;
   `tools/tour.mac.txt` and `tools/tour-quick.mac.txt` on the Mac. The
   machine's name comes from `tools/lib/machine.mjs`. A file named on the
   command line is used as given.
2. The Mac's two files made from the tip of `u1-sailing-test` and
   committed. The PC's files are never written on the Mac, nor the Mac's
   on the PC.
3. `tools/tour-editor.mjs` the same way if it keeps a file.
4. The docs that name the files (`unity/CLAUDE.md`,
   `docs/backlog/README.md`) say which is whose.

## Done when

- On the Mac: `node tools/tour.mjs repeat 2` and `node tools/tour.mjs quick
  repeat 2` agree with themselves and write the Mac's files; `git status`
  shows the PC's files untouched.
- `node --test "tools/**/*.test.mjs"` passes, with a test that the file
  chosen is the machine's.
- `node tools/lint.mjs` ends "no errors".

## Not in this task

- Making the two machines agree.
