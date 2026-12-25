# The next version, step by step

As of 24 December, early morning: everything of the next version is on **`stack/1224-next`**, 852 commits and more ahead of `develop`, which has nothing the stack lacks.
The cloud's gate closed at 23:30 (UTC-7); after it the stack is the Mac's. Nobody has seen it whole in Unity.
Today `release.mjs alpha --dry-run` refuses, rightly: not on `main`, 0.0.13 is already made, no build of this commit. Steps 1 to 7 put that right. Only the user does 0, 6 and 8.
Times marked * are from the project's own notes; the rest are guesses.
**On 24 December 2026 steps 1 to 5 are done** on `release/0.0.14`, on the build of 195c33c6c (`next-release-checked.md`); the rehearsal names one thing only, that it is not on `main` yet. Step 6 waits for the user.

| | Who | What | How long | If it fails |
|---|---|---|---|---|
| 0 | the user | Decided on 2026-12-23: everything new is the game (D66). Left: the number and the day | 5 min | 0.0.14 stands |
| 1 | the Mac, tonight | On `stack/1224-next`: bring in `perf/1647-the-march-on-every-core` (the clouds, cheaper), lay the scene (`node tools/make/compile.mjs build`, the gorge's materials with it), then the Mac's gates; push the stack | the night | leave the part at fault out, by its merge commit |
| 1b | the PC, in the morning | The same stack: compile, lay the scene, build, the PC's gates; then merge the stack into `develop` (`--no-ff`) and push | the morning | as above |
| 2 | the PC | The round of `docs/work/in-play-list.md`, its twelve things first, with no switch, as a friend starts it | 2 h* | take the part out of the notes and out of `AllNew.Parts`, or start without it by `-not` to go on |
| 3 | the PC | On `release/0.0.14` from `develop`: `Version` in `unity/Assets/Boat/Editor/WindowsBuild.cs` and `bundleVersion` in `ProjectSettings.asset` to 0.0.14. Not sooner: a nightly takes its number from it | 5 min | |
| 4 | the PC | `node tools/make/build.mjs` (it ends "licences.txt: everything in the build is named"), then the slow set: guards, golden views, horizon, two players, the long tests, frame rate | 3 h*, up to 4.5 | mend on the release branch, build again; or name it under Known |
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
- **The icon (the PC, on the real build):** the raft under her patched sail, one of three (`docs/design/studies/an-icon/README.md`; the user can choose another). Look at the taskbar while the game runs: Unity takes no picture of 24 dots and makes its own.
- **On the PC, once, on the real build:** what Windows shows (below), and the sizes (below) as they truly are.

## What a stranger's Windows shows

Read off 0.0.13's published build and the settings; the new one is built by the same settings.

| Where | What it says | Right? |
|---|---|---|
| The window's title, the Start menu, the installed programs | Boat; there the maker is anweather, the version the release's | yes |
| `Boat.exe`, its properties | no name and no maker; the version is Unity's own (6000.3.27), not ours; Unity's copyright | Unity writes it so; leave it. Ours stands in the menu |
| `BoatLauncher.exe`, which the Start menu starts | Boat, by anweather, since 24 December (before: "BoatLauncher" by itself) | yes; its file version stays 1.0.0.0 |
| The icon | the raft, since 24 December (before: Unity's cube) | the setup's and the launcher's seen to be in them; the game's own to be looked at |
| Notes and pictures (F10) | `%USERPROFILE%\AppData\LocalLow\anweather\Boat\notes` | yes |
| The game's log | `Player.log` in the folder above, the start before it `Player-prev.log`. It holds the player's Windows name in its paths | said in the notes now |
| A crash | `%TEMP%\anweather\Boat\Crashes`, by Unity's own habit; not yet seen on a friend's machine | said in the notes now |

## What the build weighs

0.0.13 was 148 MB on the disk, 64 MB to download. No new build could be weighed in the cloud: a line marked ~ is worked out from the files and their settings.

| | What | MB on the disk | Does a friend need it? |
|---|---|---|---|
| 1 | the fire's eight pictures (`Resources/Fire`) | ~42 (~84 before 24 December) | yes. Their four motion sheets are taken in at half size now: nobody sees it (`docs/design/studies/fires-packing/README.md`) |
| 2 | Unity's player | 37 | yes |
| 3 | the voices (Vivox), for this kind of PC | 18 | yes |
| 4 | the voices again, for PCs with an ARM chip (`Plugins/ARM64`) | 0 (16 before) | no: this build cannot run it. `build.mjs` takes it out and says so, 10 MB off every download |
| 5 | the people's sixteen bodies (`People/*.fbx`) | ~14 | yes: players and near people; the same bodies again as plain numbers (`Whole`, 5) are the villagers' |
| 6 | the recorded sounds (`SoundParts`) | ~13 | yes, but `sea.ogg` and `wind.ogg` (1.2): heard only with `-not ears` |
| 7 | the Evening Door | 9.7 | yes |
| 8 | the valley island | 9.0 | yes; it packs to 1 |
| 9 | Mono | 8.4 | yes |
| 10 | Unity's own pictures and fonts (`globalgamemanagers.assets.resS`, `unity default resources`) | 12 | mostly not, and not ours to take out |

Smaller, and nobody's: the six scenes that are benches for builders (`ModuleScenes`; under 1), the measurers and the two-player runs (`Boat.Measure`, `Boat.NetRuns`; 0.5),
the robot. Nothing was taken out: none of it is plainly dead, and whether a tool still opens those benches in a build was not found out.
