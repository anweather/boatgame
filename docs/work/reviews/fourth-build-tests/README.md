# The fourth build's long tests, run to the end

Brief 645, 31 December 2026, branch `bugfix/fourth-build-tests`, from `stack/play-full-speed-4` at "WHOLE" (6c8683533). No Unity was here: run, read and counted, nothing was seen.

**First table, 09:25 UTC. The long tests are still running; this page is written anew at the end.**

**In short.** One fault a player would meet was found and is mended: on one island of world 1 the rock laid a hill of rubble 59 m high over a gully, some seconds after the island stood. A release would have been refused for a file without its licence; mended too. The three other reds changed nothing a player meets.

## What ran

| | Tests | Green | Red |
|---|--:|--:|--:|
| The island maker, everyday | 2,598 | 2,597, one leaves itself out | 0 |
| The islands, everyday | 1,998 | 1,997 | 1, mended |
| The tools, all 245 files | 1,686 | 1,368, 315 leave themselves out | 3 in 2 files, mended |
| Long classes, all projects | 148 classes | running | see below |

## Red, and from which piece

| Test | On `develop` too | From | Now |
|---|---|---|---|
| What grows on broken ground is on its top (island 537591792) | no, green there | nowhere to be stuck, the rest (a62a39834, brief 619) | mended |
| The game's licences are whole (2 tests) | no, green there | the castle town's rooms lit from the first moment (11fb8537f, brief 640) | mended |
| The page's water from below is the game's | no, green there | this build; which merge was not looked for | mended, the same picture |
| The kept islands of seeds 1 to 20 | not run there | the bare hill (c386be25a): a new field `woodsAfar` | mended in the test; the old numbers are back, no island moved |
| No place holds a player: the castle island | not run there | the check itself | mended in the check: a slit of 2.6 cm in the hard shape under the rock, not in what is drawn |
