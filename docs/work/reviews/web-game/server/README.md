# The web game's room: friends by a link, no account (brief 609)

**What it does now.** One makes a party and sends its link; the friend opens it in another browser and is on the same raft, one at the
oar, the other at the rope. Two parties never hear each other. A dropped line, a phone that slept or a server that begins again
brings everybody back as the same one, by itself.

![from the oar](one.jpg)
![from the rope](two.jpg)

*Two browsers that share nothing, through nginx with a certificate, the two containers and the room, at `/p/<code>`. The picture is the
walking page's own (drawn in software, coarse on purpose); its site is 610's.*

## Where things are

`tools/web-game/room/room.js` is the page's side, `tools/web-game/server/` the server, its `README.md` has the calls, how it goes and every limit
with what a player sees at it, `PUT-IT-UP.md` how to put it up and take it away. Nothing is put up anywhere.

## Tried

| What | How it came out |
| --- | --- |
| The page's own tests over this room, unchanged (`friends.test.mjs`, `pair.test.mjs`) | all 20 pass, the same as over the stand-in |
| The calls' shapes and errors, asked of the stand-in and of this room alike; parties, limits, rubbish, floods | 48 tests, ten seconds |
| Two browsers through nginx, containers and the room (`room/browser.mjs`) | they share a raft; a stranger of another party sees nobody; the container made anew under them: both back as the same ones in 6.7 s; page read anew: the same one; tab opened twice: two people |
| Ten minutes of 50 parties of 4, ten words a second each, a tenth on bad lines, a flood, a new start in the middle, in the container under a quarter of a core and 160 MB (`ten-minutes.json`) | 0.20 of a core (at most 0.22 over five seconds), 84 MB; on good lines the middle word 20 ms late, the hundredth 147, the worst 383; on bad lines 125 and 1732. 3.5 million words, none in a wrong party. After the new start all 200 were back, each as the same one, the last after 4.9 s. The flood was closed after 24 ms |
| 610's own play-through over this server (`site/try.mjs`, its branch at 5d5a79b9) | 29 of 30 steps; the thirtieth, a hand that pulls a friend out of the water, came off in 1 try of 5 (and in 1 of 2 over the stand-in, 0 of 2 over this server's first version) |
| The page's own scene of that (`pair.mjs --only fall`) | pulled out 2 times of 2, over this room and over the stand-in |
| The way away (`docker compose down --rmi all`) | leaves no container, no image and no network of it |

The crowd says 600 bytes a word; the page's two on a raft say about 290.

## What was found on the way

- **The small image of Node (`alpine`) costs half as much again** as `slim` for this work: 0.30 of a core, not 0.21. It is `slim` now.
- **More than half of the server's work is sending.** What one person is owed is gathered for up to 30 ms, which saves about an eighth in parties
  of four and costs 18 ms of lateness. With more friends in a party it should save more; that was not measured.
- **A hard quarter of a core is just enough** for a full house: the hundredth word is then about 0.18 s late, against 0.07 s with half a
  core (ten-second tries; 0.15 s over the ten minutes). The compose file says a quarter, as asked.

## What is not right, or not known

1. **No real phone and no real mobile network.** The sleep, the change of network and the bad line are made here (a road that is late, stands still, is cut).
2. **The share of a core is this machine's.** The server it is meant for may be slower; `trial.mjs` runs there too.
3. **The image was built here with one line more,** for this machine's own certificate; the `Dockerfile` as it stands could not fetch `ws` from in here.
   The front's file was tried without its IPv6 line, which this machine lacks.
4. **610's step where a hand pulls a friend out fails more often than not,** over this room as over its first version. The page's own scene of it does not, so
   I take it for the try's aim in a slow browser; I have not shown it.
5. **For a server's first hour any well-made code opens a party,** because it cannot know which stood before. A mistyped link then gives an empty
   party, not "gone".
6. **Whoever has the link is in.** There is no way to put somebody out of a party.
7. **A program can claim any origin.** Against programs there are only the limits.

## Next

- 610: `POST /party` answers `{ party }` and `room.js` ends with the message `full`, `gone` or `refused`, as its first screen reads them today; it has no
  words yet for `gone` (an old link).
- 611: a real phone locked for a minute, and from wifi to mobile, with a friend aboard.
