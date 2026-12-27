# One raft in one place on two friends' screens (#1772)

The dock's run said the log raft lay 3 to 4 m apart on two friends' screens (limit 2 m), in some runs and not in others.
**By the sums, she was not: the report read her at the wrong moment.** The report is mended. No run on a machine with Unity has confirmed it yet.

## The cause

A friend's machine does not sail the raft; it is told her place thirty times a second and moves its copy. In each frame, in this order:

1. the network's time and the shared clock move on;
2. every `Update` runs, and here `NetSession` wrote the report;
3. Netcode moves the copies of the boats;
4. every `LateUpdate` runs (the other players are placed here), and the frame is drawn.

So a report held **this frame's clock and the last frame's raft**. In a frame of a sixtieth of a second that is centimetres. After the
friend's game has stood still for a second it is a second of her way, and the clock may be up to 0.2 s ahead besides. The raft makes
about 2.5 m/s under sail in the wind the run sets.

The check leaves out a friend's reports for 1 s after a stop, but only when over 1.5 s lie between two reports. A stop of 0.6 to 1.4 s can slip under
that, and whether it does hangs on where in the second it falls. That fits what the Mac saw: often with a fresh driver store
(many stops of every length), now and then without, and once with no long stop.

## The proof

`core/Tests.Integration.Sailing/OneRaftOnTwoScreensTests.cs` sails the core's own raft in wind level 3 with three aboard, and lets her swing tied to a
post. `TwoScreens.cs` sends her over a wire to a second machine that uses the game's own clock rule (`HostClockFollow`). The most the raft was
off, judged as `reports.mjs` judges it (within 0.25 s of the host's way):

| What goes wrong | Report as it was, sailing (tied) | Report as it is now, sailing | Every frame as drawn, sailing |
|---|---|---|---|
| nothing; or the wire 0.15 s late; or ten frames a second | 0.04 m (0.08) | 0.04 m | 0.04 m |
| one packet in ten lost | 0.54 (0.42) | 0.36 | 0.47 |
| the friend stands still 0.6 s | **2.64** (1.38) | 0.05 | 0.08 |
| the friend stands still 1 s | **3.95** (1.24) | 0.03 | 0.09 |
| the friend stands still 1.4 s | **2.54** (0.85) | 0.03 | 0.93, over 0.5 m for 0.08 s |
| the friend stands still 5 s, twice | 0.03, left out | 0.05 | 6.05, over 0.5 m for 0.48 s in all |
| stops as in the first drawing (3.5, 9.5, 2.5, 1.2, 0.9 s) | 0.04, left out | 0.03 | 11.61, over 0.5 m for 0.73 s in all |
| the host stands still 0.6 s, three times | 0.23 (0.06) | 0.08 | 0.56, over 0.5 m for 0.03 s |
| the host stands still 3 s | 0.04 (0.04) | 0.04 | 0.04 |
| the wire silent for 3 s | 0.04, left out | 0.05 | 6.84, over 0.5 m for 0.23 s |

Only the friend's own short stop, read in `Update`, gives 2.5 to 4 m in a report the check counts.

**The last column is real and stays.** After a long stop the friend's raft is metres behind and glides to her place in about 0.3 s. The time is
short because the easing is Netcode's own (0.1 s). It is a glide between places the host had her in, so it takes her nowhere she was not.
It needs a stop of seconds to happen, and that stop is a fault of its own (the freeze at the dock).

**How far the model is to be trusted.** The network's part was written anew from the package's source (Netcode 2.13.3). Netcode's own time and
easing code, run beside it on the same words with stops of 0, 0.6, 1.4 and 5 s, kept within 0.05 m and 0.0003 s of it; that comparison
was made once, outside the repository. The packet window (32 waiting for an answer) was read, not run. The tied raft here is held by a line to one post,
without the dock's timber.

## The mend

- `NetReportWhenDrawn` writes the report after every other `LateUpdate`, when the boats and the players stand where the frame draws them.
  `NetSession` no longer writes it. No limit was changed and nothing of the game's picture or motion was touched.
- A report says how long its frame took (`took=`), and the check's line says it for the worst boat.
- `--raft-log` keeps the raft as drawn and as she stood before the frame moved her, and `net.mjs` prints the most by each.

## What else rides the same way

- **The canoe, the ship and the rafts of one's own** are moved and reported exactly as the log raft is. The mend holds for them.
- **The other players** are placed in `LateUpdate`, so their places in the report were a frame old too. The mend holds for them.
- **Loose things** are not in the report. They are followed in `NetWorld.Update` and their own runs log them.
- **About thirty of the other two-player runs** (`own`, `hurry`, `haul`, `ship` and more) write their own rows in `Update`, with the same fault.
  They are left as they are: a stop in one of those can still read as a parting. `NetDockTest` writes in `LateUpdate`, so its rows on the rafts of
  one's own were right. The rule for a new row is in `Scripts/Net/CLAUDE.md`.

## What is not known

- Whether the Mac's failing reports did come from frames of 0.6 to 1.5 s: their files are not in the repository, and the old report did not say.
- Whether a second cause hides behind this one. The run below tells.

## What the Mac runs

Build, put the driver's kept store aside, then three times:

```sh
node tools/make/net.mjs <folder> 75 local dock --three --raft-log --game -all-new
```

Read the line "the raft frame by frame" for each joiner:

| It says | It means |
|---|---|
| as she stood before the frame: over 2 m, in a frame that took 0.5 s or more; the two copies agree | this was the cause, and it is mended |
| as drawn: over 2 m for more than about a second in all, or the two copies do not agree | another cause: keep `host-raft.txt` and `client-raft.txt` (and `client2-raft.txt`); the check's line says how long the frame took |
| both under 2 m | no stop of the right length came; run again |
