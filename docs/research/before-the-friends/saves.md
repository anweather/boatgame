# Before the friends: saves (24 December 2026)

Everything that writes or reads a save since v0.0.13-alpha, on `batch/pc-2026-12-24` (b72676c01), read and tried in plain C#.
**28 things looked at (each row and bullet below), 9 faults, all 9 mended**, each with a test, on `bugfix/a-friends-save`. The rules are proved in the core and all
of it compiles as Unity does; **nothing here was seen running in Unity**, and what only Unity or Windows can answer is listed below.

## The faults, worst first

| What one saw | When | Now |
|---|---|---|
| Quit from the menu (or Save) in the first seconds of the second evening: the fresh beach was written as the newest save, and the next start went on from it. The evening was still in Load, if one looked | Whoever never pressed Save, and quits or saves while the islands are still being made (up to a minute) | Nothing is written until the kept game is back (`WorldToSave`) |
| Two friends, one with the great storm over home and one without. The storm of one's own world came along into a host's world that had none | Whoever is far enough in the story, and joins a friend who is not | The host's world is taken whole (`Pace.UseOfAnotherWorld`) |
| An evening before the great storm, loaded to get away from it, had the storm in it too, and was then saved so | Load in the same sitting, once the storm has begun | As above |
| New game: the old evening was pushed out by the new one's own keeping, in 15 to 24 minutes, and `save.json` by leaving it twice | Whoever tries New game to show somebody the beginning. The menu does ask twice | Kept beside it, the last three times; Load says *Before the new game, yesterday evening* |
| A first evening closed by the window's cross or Alt+F4 lost what came after the last keeping, 8 minutes at most | Whoever never pressed Save | Saved as it is left, once the game has kept itself. A look of a few minutes still leaves no save, as in 0.0.13 |
| Joining a friend lost the last minutes of one's own world the same way | Every join from one's own game | One's own is saved first |
| A save the machine refuses to open (access denied, not a torn one) stopped the start: no word, a new game | Rare: a virus guard, rights gone wrong | Passed over like a torn one, and said |
| A save of 0.0.13 with the raft half built: a log of three lay in the sea (seed 1: 1.7 m deep, 28 m from the raft), for half of the old beach is sea on the new waking island | Whoever stopped in 0.0.13 before the raft was done | Such things lie by the camp |
| A save of 0.0.13 took the boat hook and the oar off the village's dock for good | Every 0.0.13 save | They stay |

Beside these, in the files the game makes for itself: a torn island file was made again at every start and never put right, and each write
that failed on a full disk left its half behind, so the disk filled further. Both mended (two of the 28 and none of the 9: one
sees a slower start, no more).

## Looked at, and it holds

- The save of 0.0.13 on the forest island: comes home with its island, with a friend, an own raft, the sail, the logs; the file is kept as
  `save.from-0.0.13.json`; storms at home and the slow sun are on in it; its own storm and fog days stay as they were, as meant.
- Old kinds of things, sails, posts, the canoe's name and players' numbers mean the same as in 0.0.13.
- Torn, empty, all zeros: the one before is taken and said so. A cut at any step of either way of writing leaves the one before.
- A newer version's save: refused in words, never written over, set aside.
- A full disk: the save there is stays whole; the menu says it in one line and it goes on trying.
- A folder that is gone or cannot be written: the same; the game goes on.
- Two copies at once: each write is whole; the newest kept is gone on from; the second is no crash of the first.
- The raft pulled up, one going round the island, the ship half paid, coins on a bench, the story, the new home, the people carried,
  the ruin, the shores told of, the song, what was said, the chart: all in the kept save as in one's own, and all read back; each text that
  will not read is dropped alone, except the asks (below).
- `IslandCache` and the kept rocks: of another version, cut short, zeros: made again.
- A joined friend never writes the host's world over their own.

## Not mended: what to tell a friend

(Since then two copies are said and a load that fails ends: `whoever-is-there.md`.)

- **Windows shutting down with the game open, or the game killed:** Windows may not let it finish. At most 8 minutes are lost, and the next
  start says *Boat stopped by itself last time*, which is not a crash then. Not tried: it needs Windows.
- **Two copies of the game on one machine:** both keep into the same three places, and the next start takes the last one kept. Tell them to
  close one; the other's evening is in Load for a quarter of an hour of play.
- **The clock of the PC set back** (a flat battery, a trip west): the newest save is chosen by the clock, so an older evening could be gone on from.
  Load names them all.
- **A mistake while a save is being put back** would leave the game saying *still loading* and never saving again until it is started anew. No
  way to make it happen was found; the last save would be untouched. If somebody reads those words for more than a minute: close, start again.
- **The asks, coins and the ship's paid pieces are one text:** should it ever not read, all of it begins anew, with one line in the log. No
  save the game writes was found to do it.
- Sandcastles, and masts of the ship split by lightning, are not in a save: the first are gone, the second whole again. Known.

## To see in Unity, five minutes

1. Play six minutes from a new game, never press Save, close by the cross; start: it goes on from where it was closed.
2. Start again and choose Quit while the islands are still being made; start once more: the same evening, not the beach.
3. New game, play a moment, open Load: *Before the new game* is there and loads.
