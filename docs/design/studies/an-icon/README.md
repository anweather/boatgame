# Boat's icon (#1726)

![Three ideas](sheet.png)

Drawn by `python3 tools/make/icon.py` from the game's own things; no letters, no picture from elsewhere. Each idea is at 256, 64, 48,
32, 24 and 16 dots in its folder, the small ones laid out for their size, with a `boat.ico` that holds all six.

**In use: 1, the raft.** To wear another: `python3 tools/make/icon.py use door` (or `tern`), then commit what changed.

## What strangers said

Three readers who were told nothing (agents, not people), each in another order, the small pictures before the large.
They saw the ideas before the last touches listed below.

| | At 16 and 24 | At 256 | What kind of program | Click first | Found fastest |
|---|---|---|---|---|---|
| 1 the raft | a sailing boat or raft, 90 to 95% sure | a log raft with a patched sail, 99% | a raft or sailing adventure | 3 of 3 | 3 of 3 |
| 2 the Door | a cave or a fireplace, 45 to 55% | a small boat in a sea arch at sunset, 95 to 97% | a calm exploring game, a travel app | 0 | 0 (second, twice) |
| 3 the tern | a bird over a fish, 45 to 60%; a fox's face | a seabird over a red fish, 95% | a fishing game, a club's badge | 0 | 0 |

The raft is the only one known when small, and it says the game's name without a letter. Against it: the sun on the sail reads as a target when
small. The Door is the prettiest large and a fireplace small, for its boat is lost.

Changed after they spoke: the raft's upper patch is off the sun's ray, the Door's smoke is pale, the two poles under the fish are gone.

## Where it goes

| Where | From | Proved |
|---|---|---|
| The setup, and the entry among the installed programs | `vpk pack --icon` in `tools/lib/updates.mjs` | a stand-in packed in the cloud: all six pictures are in the setup |
| The Start menu, the desktop | the launcher, `tools/update/Launcher/boat.ico` | the launcher published in the cloud: all six are in it |
| The game's window, the taskbar while it runs, `Boat.exe` | `ProjectSettings`, pictures in `unity/Assets/Boat/Textures/Icon/` | the files and their settings only: no Unity was there |

Unity asks for 1024, 512, 256, 128, 48, 32 and 16 and has no place for 24 or 64. What it puts there for a taskbar at 24 dots is to be looked at on
the PC. `tools/make/icon.test.mjs` holds that every file named is there.
