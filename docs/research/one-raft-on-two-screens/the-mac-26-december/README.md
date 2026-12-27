# The log raft apart on two screens: four failing runs of the Mac, 26 December 2026 (#1772)

`node tools/make/net.mjs <folder> 75 local dock --three`, on the build of e416472db: a host and two joiners on one Mac. No stop over 0.6 s in any player's game,
so the freeze of a first visit (#1771) is not the cause here. In `verdict.txt`: what the check said.

| folder | game | who | the raft, at most (limit 2 m) |
|---|---|---|---|
| `everything-new-1` | everything new | the first joiner | 3.20 m at 29.7 s; the host's player 3.03 m |
| `everything-new-2` | everything new | the second joiner | 2.23 m at 35.0 s |
| `before-1` | the game of before | the first joiner | 2.33 m at 55.7 s |
| `before-2` | the game of before | the first joiner | 2.50 m at 56.3 s |

`host.txt`, `client.txt`, `client2.txt` are each player's own report (`NetReport`); `*.log.txt` the network, bell and STOP lines of each game's log. Paths and addresses are taken out.
Not in every run: of the dock runs with no long stop that evening some passed. Develop before that round (8d8d47c8c) parts too.
In these runs the host reported once a second; since 4c2b02e06 it reports four times a second, and the three runs on f6464869c did not part. Whether the check
read a parting that was only the gap between two rows is not looked into.
