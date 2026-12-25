# The next version, step by step

Today `release.mjs alpha --dry-run` refuses, rightly: not on `main`, 0.0.13 is already made, no build of this commit. Steps 1 to 7 put that right. Only the user does 0, 6 and 8.
Times marked * are from the project's own notes; the rest are guesses.
**On 24 December 2026 steps 1 to 5 are done** on `release/0.0.14`, on the build of 195c33c6c (`next-release-checked.md`); the rehearsal names one thing only, that it is not on `main` yet. Step 6 waits for the user.

| | Who | What | How long | If it fails |
|---|---|---|---|---|
| 0 | the user | Decided on 2026-12-23: everything new is the game (D66). Left: the number and the day | 5 min | 0.0.14 stands |
| 1 | the Mac | Pass `feature/everything-new-on` into `develop`; the tools play the game of before by `-nothing-new` | half a day | leave the part at fault out, by its merge commit |
| 2 | the PC | The round of `docs/work/in-play-list.md` with no switch, as a friend starts it | 2 h* | take the part out of the notes and out of `AllNew.Parts`, or start without it by `-not` to go on |
| 3 | the PC | On `release/0.0.14` from `develop`: `Version` in `unity/Assets/Boat/Editor/WindowsBuild.cs` and `bundleVersion` in `ProjectSettings.asset` to 0.0.14. Not sooner: a nightly takes its number from it | 5 min | |
| 4 | the PC | `node tools/make/build.mjs`, then the slow set: guards, golden views, horizon, two players, the long tests, frame rate | 3 h*, up to 4.5 | mend on the release branch, build again; or name it under Known |
| 5 | the PC | Load an 0.0.13 save in that build (`core/Tests/save-0.0.13-on-the-forest-island.json` as `save.json` in a `-save-folder` of its own); start it as a stranger does; install it by its setup on a machine that never had it | 45 min | the save: stop, tell the cloud. The setup: release the zip alone and change the message |
| 6 | the user | Look at the sheet of golden views; play the first ten minutes with one friend | 45 min | back to 4 |
| 7 | the PC, at the user's word | Merge the release branch into `main`, push, `git switch main`, then `node tools/make/release.mjs alpha --dry-run` until it says the checks pass. `main`'s merge holds the very files built, so no new build | 15 min | it lists what to put right |
| 8 | **the user** | **`node tools/make/release.mjs alpha`**, on the PC | 10 min | nothing is out until its last lines. If the feed step fails after the tag: the zip is out; have the PC upload what is missing, never tag again |
| 9 | the user | Open the page, download the setup, install, paste `docs/play/next-release-message.md` | 10 min | make the release a draft again on GitHub |
| 10 | the PC | Merge `main` back into `develop` | 5 min | |

## Done beforehand

- **The notes** come from `docs/play/next-release.md` now. The tool held 0.0.13's text in its code and would have published that again. It refuses notes of another number.
- **An old raft** comes along, and the old save is kept (`OldRaftTests`).
- **Private things.** The notes hold none (a test). 0.0.13's published build holds the folder `C:\Users\Andrew\Development\boatgame` in its code file, and nothing else of the user's was found in it (names, mail addresses and user paths searched). `node tools/check/private.mjs` scans a build the same way, and `release.mjs` refuses one that has any; what wrote that path is mended. No keys were found in the game's files.
- **Licences.** Sounds: public domain or CC0, named in `unity/Assets/Resources/SoundParts/CREDITS.md`. People: CC0 (`docs/design/adr/0059-the-people-are-one-free-figure-in-our-clothes.md`). Fire, islands and cities: our own.

## Still to do, and by whom

- **The sheet of golden views (PC):** `golden.mjs release-sheet v0.0.13-alpha` refuses, for that tag holds no pictures. Use `golden.mjs sheet <take> <out.jpg>`, this once with nothing beside it.
- **The papers (the user):** five things to say yes or no to, and your own steps in order, on half a page: `docs/play/before-you-press-release.md` (what they rest on: `docs/play/the-papers.md`). The old robot figure may stay.
- **Others' licences (PC):** `build.mjs` writes `licences.txt` beside `Boat.exe` now, and says what it cannot name. See that it is there, and `terms.txt` with it. `release.mjs` refuses a build without either.
- **Nothing to type:** a friend starts Boat and has everything new. Two friends who did start differently are told what differs and can start again alike from the menu.
