# The update tried beside the running game (brief 658)

**In short:** a new version now stands beside the running one, is asked for its health there, and only then takes its place. A sick one is never seen: the players are parted for 0 seconds where it was 62.
The workflow is green on GitHub as far as the tag `next` ([the run](https://github.com/anweather/boatgame/actions/runs/52935559951), 14 min 49 s). **Nothing has gone live and nothing has run on the real
server: the environment `web-game-live` is not made yet.**

Picture: [a phone before and after an update, two in the party both times](before-after.jpg).

## 1. The first run on GitHub: what went wrong

| Test | Was it only patience? | Now |
|---|---|---|
| The room, 18: the server begins again | **Neither patience nor a slow machine.** GitHub had Node 22.23.5, which never says "closed" when a connection is refused; browsers and Node 22.24 do. With that Node it failed here 31 times in 40. No player meets this: their browser says it, and the server uses another library. | The test's stand-in for a browser says it as a browser does: 0 in 40. No number was changed. |
| The crossing, 20: two on one raft | **Not the line.** In the trial with a clock of its own, a line a second late that loses 3 words in 10 has the two within 4 cm. It is the machine of the one who sails that stood still. | Both pages go on by one shared clock, a frame at a time. Calm or loaded, the same 188 frames, worst 1.3 cm. |
| The scenes `mast` and `land` | The first browsers opened while the containers' networks were still coming up, and Chromium dropped what it was fetching. | They wait until the network has been still for 3 s. Both passed at the first try. |
| The scene `mast`, second try | Not proved: it did not fail here, on one loaded core either. I think it tapped where the sign had been a moment before. | It taps once the sign stands still, and counts in the game's seconds. |

**What is real behind the second one:** when the device of whoever sails stands still for 2 or 3 s, the friend's sea is 1.5 to 2.6 s ahead for some 4 s more. When it stood still for 5 s just after both had boarded, the
friend's raft was up to 3.8 m off, and slid back in about a second. GitHub's 7.4 m I could not bring about. I changed nothing in the game for it; see 6.

## 2. The trial beside the old one

| | |
|---|---|
| A new version | tried for 5 s, then up after 6 s; players lose sight of each other for 1.3 s; two real browsers came back to their party |
| Sick: its room ends at once, or its first screen is missing | found beside the good one, which is not begun again; players apart for **0.0 s** |
| Well beside, sick in its place (it cannot bear what players said) | put back by itself; players apart for 13 s with a patience of 10 s, so about a minute with the usual 60. The one case that is left |
| The machine stops in the middle of a trial | the next look clears it away and begins again |
| Too little memory | under 250 MB free there is no trial: as before, and the log says so |
| The move from the install by hand | tried beside it too |
| The other trials of 653 | all yes |

**Memory:** both at once used 63 MB with two players and two browsers in. The limits allow 200 MB each, so 400 MB at the very most, for some five seconds (a minute when it is sick).
The trial has an empty folder for what players say, of its own, that goes with it.

## 3. Going back, from a phone

1. *Actions*, *web game*, the run of the version you want back. The page of the run that is live links to it.
2. Its job *Live, after the owner's tap*.
3. *Re-run job*, and once more to be sure.
4. *Review deployments*, tick, *Approve and deploy*.
5. Within some three minutes the server has it.

GitHub's changelog says its app can run a single job again, [approve](https://github.blog/changelog/2021-04-01-reviewing-deployments-on-github-mobile) and [*Run workflow*](https://github.blog/changelog/2024-07-30-run-workflows-set-as-workflow_dispatch-manually); whether that
last one shows the field for the commit it does not say, so the way above needs none. The words with the link were tried against a registry on this machine and GitHub's list of runs. I tried running one job of a finished run again (*Tagged next*): 45 s, nothing built. **Not tried: the app itself, and the job *Live*.**
It works for 30 days after a run; then *Run workflow*, which GitHub shows only once the workflow is on `develop`.

## 4. The updater's own files

They stay as they are and the log names those that are old, once. It is the safer one: the script may use Docker, so it is as good as root there. If it came with the image, whoever could put
a bad image into the registry would have the machine; now they have a container without rights. And a broken script could not mend itself. One line in `server/live/README.md` brings all four.

## 5. What players said, `.env` and the volume

`live.test.mjs` runs the updater with a pretended Docker at every change (15 s): nothing it says can take the volume, and `.env` is the same file. `proof.mjs` compares, after each change, the words to the byte, the
volume and `.env`. The day's counts may change, for the game itself writes them.

## 6. The scenes on GitHub

| Scene | Seconds | | Scene | Seconds |
|---|---|---|---|---|
| land | 124 | | beach | 64 (133 when played twice) |
| mast | 97 | | back | 55 to 60 |
| ends | 77 to 89 | | been | 38 |
| squall | 74 to 80 | | phone | 26 to 29 |
| sea | 72 to 83 | | hands | 25 |

Two go side by side: 6 min 23 s in all, about 5:20 with none played twice.

**I would leave out `mast` and `ends`:** the long mast is one thing in the village, and `ends` does not play the room's image anyway. That saves about a minute and a half. **It does not bring the whole under eight minutes, and no two
scenes do:** 6 minutes go before the first scene and 2:20 after the last. What would, by my reckoning and not tried: the tests beside the scenes, and the scenes on three machines. That is about 7 to 8 minutes with every scene kept.

`beach` was played twice for a reason worth knowing: a friend who is not heard for 3.6 s no longer counts as waiting on the shore, and the raft casts off without them. A phone that stutters could do that.

## 7. What is not right or not proved, worst first

1. The job *Live*, its tap, and the way back it writes on its page have never run: they need the environment.
2. Nothing has run on a real server, nor in GitHub's app.
3. A version that is sick only with what players really said still parts them for about a minute.
4. After a stutter two friends are up to 2.6 s apart for some seconds, and a raft may leave a friend whose phone stuttered.
5. The scene `mast` failed once for a reason I only think I know.
6. A change in the updater's files alone reaches the server's log only with the next version that is new to players.
7. The last push took this branch out of the workflow again, so the run is of the commit before; since then only that, and texts, have changed.

`lint.mjs`: "no errors". Nothing under `unity/` and no shader was touched.

## 8. What comes next

1. The environment `web-game-live` (653's report, 2), and both packages made public.
2. One going live and one going back, from the phone.
3. If eight minutes matter: the scenes on three machines.
4. For the game: a friend on the shore counts as there for longer than 3.6 s, and the friend's sea comes back sooner after a stutter.
