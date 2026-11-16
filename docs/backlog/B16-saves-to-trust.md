# B16. Saves you can trust

**Size:** S · **Milestone:** M1 · **Needs:** nothing

## Goal

A save never loses a session's progress and never loads into nonsense: it
is written when you leave, it knows its version, it keeps the crew's places,
and a broken or older file is refused politely.

## Now

- `Play/PauseMenu.cs`: one file, `save.json` in
  `Application.persistentDataPath`, written by the menu's Save, read by Load.
  It holds the world clock and hour shift, the raft's place and sail,
  `Castaway.Saved` (logs laid, mast, done, storm, each loose part's place),
  and the saver's own place.
- `version = 1` is written and never read.
- Leaving the game does not save. Loading has no confirmation. A session's
  crew members' places are not saved (after a load they are put on the raft).
- The anchor is not saved (it is stowed on a load).
- Tried by script, twice, alone. Never in a session.

## Build

1. **Version:** refuse a file whose `version` is higher than this build's
   with a line in the menu ("Saved by a newer version"); accept older ones by
   filling what they lack with defaults. Bump to 2 with this task's additions.
2. **Write safely:** to `save.json.tmp`, then replace; keep the last good one
   as `save.bak`. A file that fails to parse falls back to `save.bak` and
   says so.
3. **Save on leaving:** the menu's Quit saves first (alone, or the host).
   Also on `Application.quitting` if a save has been made or loaded this run
   (so that a first-time player who quits in the first minute does not get a
   save they never asked for... but one who has saved once always has their
   latest). No timed autosave in this task.
4. **The anchor:** line out, the stone's place, on the bed or not
   (`Boats/Anchor.cs`: add a `Restore(stone, out, onBed)` beside `Show`).
5. **The crew:** in a session the host's save keeps, for each crew member by
   their sign-in id (`NetSailor.SignInId`; client id when there is none):
   aboard or not, deck place or world place, facing. On a load the host tells
   each (an RPC to the owner on `NetSailor`, as `PulledAboardRpc` is) where
   to be. A crew member who was not in the save is put on the raft beside the
   host, as now.
6. **Load asks once:** a second press within three seconds ("Load: press
   again") rather than a dialog. Loading is not undoable.
7. **A test** in `Editor/Tests/`: `PauseMenu.Save` round-trips through
   `JsonUtility` with every field kept; a version-3 file is refused; a
   truncated file falls back to the backup.

## Done when

- The new tests pass with the rest (`tools/tests.cs`: add the class to its list).
- By script in the Editor (as the handoff's two round trips were): save with
  the anchor down in the lagoon, sail off, load: the raft is back on its
  anchor, line out as saved, and holds (it is within its line's length of the
  stone 30 s later with the sail up).
- A hand-corrupted `save.json` loads the backup and the menu says so.
- Quit from the menu, start again, Load: back where Quit was pressed.
- Two copies (`tools/net.sh`, a small `-net-test-save` flag on the host:
  save, jump to the open sea, load): the joiner, who stood ashore at the
  save, is ashore at the same place after the load, on both machines.

## Not in this task

- More than one save, a world per save, a start screen (B25).
- Saving anything the game does not have yet (cargo, the village's work).
