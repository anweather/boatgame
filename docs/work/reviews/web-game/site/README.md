# The web game's site (brief 610)

**The first milestone holds, in browsers here.** One begins, sends the link; the friend taps it on a phone's size of screen, with a bad line and
no account, and stands on the same raft. It was played by scripts against the real room server (609's branch, its newest). **No person and no real phone has tried it.**

![The link and the beach, from both sides](link-and-beach.jpg)

## Seconds until one can move

A phone's screen, nothing kept from before, tapped the moment the button is there. This machine's processor is faster than a phone's.

| | the button | one can move | others are seen |
|---|---|---|---|
| Begin, 10 Mbit/s | 0.2 s | 1.7 s | |
| Join a raft at sea, 10 Mbit/s | 0.7 s | 2.2 s | 3.4 s |
| Begin, 3 Mbit/s | 0.3 s | 3.4 s | |
| Join a raft at sea, 3 Mbit/s | 1.4 s | 4.0 s | **8.7 s** |

0.79 MB are sent until then; the whole site is 11.3 MB, of which the home village's 2.2 come while one sails.

## What was played, and holds

Each browser is somebody of their own; the line is 150 to 200 ms late there and back.

- **On the beach:** both see each other, and one raft is made by both: a log one lashes is in the other's raft, and one sees the other carry it.
  (Before, each had their own beach.) The line cut, and two seconds of silence: nobody is parted.
- **At sea:** the friend wakes aboard, half way over. Four fit; the fifth wakes in the water on her rope and is told *"She carries four. You can
  swim with them, hold her rope, and walk ashore."* The oar changes hands. One falls in and is pulled out.
- **The squall** takes the mast for both, also for who came in the middle. Either can row now; before, only the one whose word counted could.
- **Ashore:** one leaves, the link leads him back beside her. On to the near village or up the hill, and *Go to them* when friends are apart.
- **A phone:** the share sheet, sideways, nothing scrolls, and thrown away at sea and opened again: *Carry on*, where she was.
- **The ninth** reads that the party is full, an old link that it is over; without WebGL2 there is one sentence.

![At sea](at-sea.jpg)
![Ashore, leaving and coming back, the question](ashore.jpg)
![On a phone, and sailing on](on-a-phone.jpg)

## What playing it found, and is mended

1. Who tapped before the party had answered was offered *Begin* and stood alone on the beach. The page waits for the answer now (2.6 s at most).
2. A friend who sailed off in the second one tapped left one behind. One is taken to where they are now.
3. **A face in a wall:** in 5.1% of the steps walked about the village something was within a hand of the eyes, mostly low eaves and hanging
   gourds. One ducks now: 0.8%. 0.09 ms a frame here.
4. Boats that let nobody by: a script swam in from all round the dock, and nothing at the boats held it; under the dock it stuck five times when
   it only ever pushed straight on, and from there three or more of eight ways lead out.

## What is not in the files

A test unpacks every made file and looks for the names, words and tales of all other places, the song's lines and the story's words. Three lines of the villagers
hinted at them (an island that moves, a song with a place in it) and are other lines on the site. The rules still hold a few general words, such as "peak".

## Not right yet, worst first

1. **No real phone:** Safari, heat, frame rate (611's), a real call, the notch, the wake lock and the share sheet of a real one.
2. At 3 Mbit/s one stands on the raft 4 to 5 s before the others can be seen: their bodies are 1.2 MB.
3. After a page is thrown away at sea with the mast gone, she has a mast again, and the squall can come twice. With a friend aboard it does not happen.
4. If somebody vanishes without a word, their seat is held for a minute, so a full party stays full that long.
5. A name shows only on a friend's mark, that is when they are far or hidden, and in the list; not over somebody beside one.
6. Whoever has played before gets the whole morning again each time; there is no short way to the raft, as the brief asks for one button.
7. The way home against the wind was not played again: it still waits for the wind to turn, as before.

## For the curator

- **To try it:** the commands in `tools/web-game/site/README.md`; `serve.mjs`, then two browsers.
- **Together with 609 and 611:** nothing of theirs is touched. The folder fits 609's `nginx-pages.conf` as it is. When both are on `develop`, `make.mjs` finds `room.js` by itself.
- Windows draws it: all 30 shaders of the four places by its own compiler (`windows.mjs` from `feature/walk-page-third`); the site sends the very same ones.
- `told()` keeps faces and words on the player's own device. **Until a server takes them, you hear nothing of what players say.**
