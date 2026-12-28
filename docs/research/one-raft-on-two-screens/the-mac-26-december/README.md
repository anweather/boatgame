# The log raft apart on two screens: four failing runs of the Mac, 26 December 2026 (#1772)

`node tools/make/net.mjs <folder> 75 local dock --three`, on the build of e416472db: a host and two joiners on one Mac. In `verdict.txt`: what the check said.

| folder | game | who | the raft, at most (limit 2 m) |
|---|---|---|---|
| `everything-new-1` | everything new | the first joiner | 3.20 m at 29.7 s; the host's player 3.03 m |
| `everything-new-2` | everything new | the second joiner | 2.23 m at 35.0 s |
| `before-1` | the game of before | the first joiner | 2.33 m at 55.7 s |
| `before-2` | the game of before | the first joiner | 2.50 m at 56.3 s |

`host.txt`, `client.txt`, `client2.txt` are each player's own report (`NetReport`); `*.log.txt` the network, bell and STOP lines of each game's log. Paths and addresses are taken out.
**They bear the finding out.** In all four the raft reads apart in the first report after that player's longest stop of the whole run:

| folder | who | the stop just before | the longest stop of the others |
|---|---|---|---|
| `everything-new-1` | the first joiner | 497 ms | 279 ms |
| `everything-new-2` | the second joiner | 575 ms, then 414 | 247 ms |
| `before-1` | the first joiner | 494 ms | 174 ms |
| `before-2` | the first joiner | 541 ms | 199 ms |

So a stop of half a second is enough, a little under the 0.6 s of the model. Each comes as the player is set down at the village dock or boards a raft there. No run with the
mended report has been made yet. Develop before that round (8d8d47c8c) failed the same way.
