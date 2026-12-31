# The web game builds, tests and puts itself up (brief 653)

**In short:** a merge is made into a game, tested and played by hidden browsers, and about eleven minutes later it waits for one tap. After the tap the server fetches
it by itself within some two minutes, and goes back by itself if it is sick. GitHub knows nothing of the server. **It is proved here in containers; the workflow has not run on GitHub yet, and nothing has run on the real server.**

Pictures: [the version, small under the question](version.jpg), [a phone's page before and after an update, still two in the party](before-after.jpg).

## 1. From a merge to the player's phone

| | Minutes | |
|---|---|---|
| Fetching the code, Node, .NET | 1 | measured in part |
| The site, from source | 2 | measured here |
| A hidden browser | under 1 | not measured |
| Tests and lint | 1 | measured here |
| Two images; they stand; two players meet | under 1 | measured here |
| Ten played scenes against these images | 4 to 4.5 | measured here |
| Handing on, the registry, the tag `next` | 1 | guessed |
| **Your tap** | yours | |
| The tag `live` | under 1 | guessed |
| The server looks | 0 to 2 | each two minutes |
| It fetches (first about 135 MB, then mostly the site, 35 MB) and starts | under 1 | starting: 5 s, measured |

Whoever is playing loses sight of their friends for 1 to 2 seconds and is back in the party; they meet the new version when they next open the page. "Here" is a machine with four
cores, as GitHub's are for a public repository; the lint takes 15 s on both. Kept between runs: the packages of .NET and the browser, nothing that was made.

## 2. What you click once

**Before the merge, the tap** (a minute): the repository's *Settings*, *Environments*, *New environment*, name `web-game-live`, *Configure environment*. Tick *Required reviewers*, put
yourself there, leave *Prevent self-review* off, *Save protection rules*. Under *Deployment branches and tags* choose *Selected branches* and add `develop` and `release/web-game`.
If this is missing nothing goes live and the run says so: GitHub would otherwise make the environment itself, with nobody asked.

**After the first run, the packages** (a minute): your profile, *Packages*, `web-game-room`, *Package settings*, *Change visibility*, *Public*; the same for `web-game-pages`. They hold only what this
public repository and the public page hold already. While they are private the server cannot fetch them.

**Then the tap:** *Actions*, *web game*, the waiting run, *Review deployments*, tick, *Approve and deploy*. GitHub also writes to you when a run waits.

**Then the server,** once `live` is there: five lines in [`server/live/README.md`](../../../../../tools/web-game/server/live/README.md), with the old `.env` copied in; what players said stays.

**Going back:** *Actions*, *web game*, *Run workflow*, the older commit into the field, then the same tap. It takes a minute or two and builds nothing.

## 3. What was built

1. **The workflow** (`.github/workflows/web-game.yml`; GitHub took the push). Pull requests are built and tested, with no secret and nothing published. A change that gives players the
   same game as before is tagged `next` and asks for no tap, for many merges touch only the game in Unity.
2. **The site is made from source,** all but its four places: they come made from the branch `pages/walk`, for The Cay's ground is made by a tool whose files are not in the repository.
3. **The updater** (`tools/web-game/server/live/`): a script and a timer of an ordinary user who may use Docker. It takes the two images only when both are of one version. It keeps the files of the version
   before, so a page that is still open finds what it loads later; without that an old page would have broken at the next island.
4. **`/version`** says commit and date, the closing question shows it small, and what players say carries it.

## 4. What was proved here

| | |
|---|---|
| The move from today's hand-made install | players back after 1.3 s, what they said is there, `.env` as it was |
| Nothing new | half a second, not a word, nothing started anew |
| A new version | up after 5 s; two real browsers back in their party, and again after loading the new page |
| A sick server; a sick page | back to the good one by itself; the sick one is not tried again |
| The line cut after 20 MB | what runs stays; said once; goes on when the line is back |
| The machine stopped in the middle of the change | the next look finishes it |
| Only one of the two tags moved | it waits |
| Back to an older version; a container taken away | both by itself |
| The same eleven on Docker's older way of keeping images | all yes |
| The timer under a real systemd, as an ordinary user, every 8 s for the trial | fires, and stops when taken out; it ran a stand-in for the script |
| The five lines in and the one line out, as written | yes, with the timer's own commands stood in for |
| The workflow's steps in a fresh clone; tests; ten scenes; `lint.mjs` | all yes; "no errors" |
| Unity | nothing under `unity/` was touched |

## 5. What is not right or not proved, worst first

1. **A sick version parts the players for a minute** (62 s), as the brief has it. Trying the new version beside the old one before the change would spare them that.
2. **GitHub itself:** no run yet. Unproved are the first push to the registry, the asking whether a reviewer is there, the waiting for the tap, and that a newer version takes an older one's place in waiting.
3. **Two jobs may write packages, not one:** `next` and `live` each move a tag, and GitHub has no smaller right for that. Neither builds or tests anything.
4. **206 of the walk's tests are left out** by themselves: they ask for all the towns, which are not made here. They were left out before too.
5. **Left out of the workflow by name:** `pulls.mjs`, `strangers.mjs`, `speeds.mjs`, `times.mjs`, `try-told.mjs` (long, or numbers a machine without a graphics card cannot give), and the shaders by Windows' compiler (ten minutes).
   No shader was changed. The scene `ends` plays the same files, but not the room's image: it needs a server that forgets parties after seconds.
6. A scene that fails is played once more; the table of the run says "at the second try".
7. The updater's four files do not renew themselves, and who may use Docker is as good as root on that server.
8. The older workflow `checks` has been switched off by hand on GitHub since some time after 13 December, when its last run failed. I left it alone; this one does not need it.

## 6. What comes next

1. The merge, the clicks above, and one look at the first run.
2. The move on the server, with the old folder kept for a day.
3. The trial beside the old version (5.1), about thirty lines in `update.sh`.
