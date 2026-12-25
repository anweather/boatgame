# D39. The game updates itself by a launcher beside it, in small steps, by channel, and can be held or put back (2026-11-25)

**Status:** Accepted (in force: built by T87 and B337; the user chose its channels, the hold and the way back, 2026-11-25
and 26, `docs/work/RULINGS.md`). The first real release through it is the user's to make (#1532)

- **Decision:** a player's copy is installed and updated by Velopack, as D1 named, but the Velopack program is a small
  launcher beside the game (`BoatLauncher.exe`, `tools/update/Launcher`), not code inside the Unity game. At each start it
  reads the player's choices in `updates.txt` beside the game (the channel, a version to stay on, going back), asks its
  channel's feed for a newer version for at most 2 seconds, takes it in small steps (a delta against the version it is on)
  when it is under 32 MB, restarts into it, and starts `Boat.exe` with a line saying what it did (`-update-line`). A bigger
  update, or a feed that answers late, is downloaded while the game runs and taken at the next start. Before an update it
  keeps the version it is on (its full package, in `kept/`), so going back needs no network. Two channels: `stable` (the
  releases) and `nightly` (each night's build that passed, versioned `<next>-nightly.<date>.<hhmm>` so it sorts after the
  release before it and before the next); a copy changes channel by a full package. `tools/make/release.mjs` packs and
  publishes; `--dry-run` packs into a local feed and publishes nothing.
- **Taken from the 5e game:** Velopack itself and its `vpk pack` (a full package, a delta against the last published
  release on the channel, `Setup.exe`, a portable zip, the feed `releases.<channel>.json`); the delta made from the newest
  *published* release on the channel, never a draft; packages uploaded before the feed, so a client never reads a feed
  that lists a file not there yet; the check at start with a time limit; `WaitExitThenApplyUpdates` then exit.
- **Changed, and why:** the 5e game runs Velopack inside Unity (`SelfUpdate.cs`, `RuntimeInitializeOnLoadMethod`), which
  needs Unity code, the Velopack DLLs in the player, and hooks that end Unity's process by hand (Unity does not honour
  `Environment.Exit`); the launcher is plain .NET, so it needs none of that and can be tested without a Unity build (a
  stand-in game the real one's size and shape, `tools/update/game-shape.txt`). The 5e game has no hold, no going back and
  one channel per platform; those are new. Its check waited 30 s; this one 2 s, and goes on in the background.
  Its Mac and Linux packing are not taken (the Mac's would be `vpk [osx] pack` of the `.app` with the launcher inside it,
  and a notarization).
- **Why:** the user: "auto updates when you boot the game ... I wanna be able to pin a version ... go back to the last
  version. Or maybe channels? That should be no Unity for the updater I think."
- **Reopen if:** the game itself must stop a session over a version (then it reads the launcher's line), Velopack drops
  its downgrade (`AllowVersionDowngrade`), or the feed moves off GitHub's releases.
