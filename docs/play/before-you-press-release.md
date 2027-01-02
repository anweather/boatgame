# Before you press release: what only you can answer, and what only you do

**No release from develop before #1830 and #1838 are closed** (2 January 2027): the pits that held a player in six great cities are gone with round 38, but 21 m of shore in world 1's cliff city (594.6, 150.3) has no way out of the water that the check can find. On a volcano island in world 3 (536150048) a shaft 28 m deep holds a player (#1838).

For 0.0.14, 24 December. The long version: `the-papers.md`, `next-release-steps.md`. No lawyer has read this.

## One answer

**"Punchy".** Two files say so: `BiomeField.cs` (534 lines, "Port of Punchy's BiomeSampling", "used with Zachary Franklin's permission"; the paper it points to is not here) and `licences.txt`, which names "Skeleman". It is 1% of the 5e game's rules we carry, and the boat game never runs it: made to fail on purpose, it stopped none of 164 tests. But it ships, and whether the valley island's land was once made with it is not to be seen from here. *Suggested: ask him for one written line that covers this game, and which name he wants.* Without it: the 5e game leaves out the land maker that calls it and we take that copy, a day or so; writing our own in its place, some days, and the 5e game's lands change.

## Answered on 24 December, nine in the morning

- **The thirteen lines the players agree to** (`terms.txt`) lie beside the game.
- **Everybody who plays is 13 or older.**

## So it stands, unless you say otherwise

- **A word on privacy.** Lines 8 to 11 say what goes to GitHub, Unity and your friends, and that Host opens the microphone. *Suggested: yes for these few friends; the game itself says nothing of it before Host is pressed, which is the next thing to build.*
- **The old figure.** Its three motions still move the new people, and its licence lets it go out. *Suggested: leave it.*

## Your steps, in order

The PC does the rest between them (steps 1 to 5, 7 and 10 of `next-release-steps.md`; 1 to 5 are done since 24 December, on the build of 195c33c6c: `next-release-checked.md` says what was seen). Times are guesses.

| | What | Command | How long |
|---|---|---|---|
| 1 | Say the day, and that the number is 0.0.14 | none | 5 min |
| 2 | Done: https://github.com/anweather/boat-releases is open to everybody and holds its README | none | 0 |
| 3 | Look at the sheet of pictures, and play the first ten minutes, with one friend if you can | `unity\Builds\dawn\for-you\golden-0.0.14.jpg`, and the three start files in `unity\Builds\play-0.0.14\`, on the PC | 2 and 10 min |
| 4 | Say "merge it". The PC puts it on `main` and rehearses until the checks pass | the PC: `node tools/make/release.mjs alpha --dry-run` | 15 min |
| 5 | **Release**, on the PC, on `main` | **`node tools/make/release.mjs alpha`** | 10 min |
| 6 | Open the page signed out, download `Boat-stable-Setup.exe`, install, start | https://github.com/anweather/boat-releases/releases/tag/v0.0.14-alpha | 10 min |
| 7 | Paste the seven lines of `next-release-message.md` to your friends | none | 2 min |

If 5 stops after the tag is made, do not run it again: the zip is out, and the PC uploads what is missing. If 6 is wrong, make the release a draft again on GitHub.
