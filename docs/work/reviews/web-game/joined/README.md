# The web game joined and made (brief 616)

**It can be tried tonight.** The room, the site and the phone's work are one thing, and the made files lie on the branch `pages/web-game`.
Played through here by scripts, two to five browsers at once. **No person and no real phone has tried it.**

- **The game:** `git archive origin/pages/web-game | tar x -C <folder>`, then `node run.mjs` there (Node 22) and http://127.0.0.1:8170/.
  `--open` lets a phone on the same network in. Over plain http a phone cannot share or copy the link by itself, or stay awake; over https it can.
- **The speed test alone:** the folder `speed/` there. 72 files, all by relative paths, no server and no room, each file far under 15 MB.

![The speed test that stands alone: before, during, after](speed-alone.jpg)

## What is new for a player

| | Before | Now |
|---|---|---|
| A friend on the raft, at 3 Mbit/s | one stands after 4.0 s, sees them after 8.7 s | stands and sees them after 4.4 s; their own body after 9.1 s |
| The same at 10 Mbit/s | 2.2 s, 3.4 s | 2.4 s; own body after 3.6 s |
| A hand that pulls a friend out, pressed a moment too soon | 3 of 6 | 6 of 6 |
| An old link | "That party is over" | the same |
| A link the room does not know how to read, or mistyped | nobody is here, or the words of an old link | "This link leads to nobody. Ask for it again, or begin one of your own." |
| How fast is this phone? | an address to know by heart | a small line on the first screen, and a way back after it |

![The plain figure, then the friend's own body](plain-then-whole.jpg)

**The plain figure** is one of the game's people, moving as they all do, in the friend's own colours. It costs 32 KB. It is a grown man, so somebody
small changes size when their own body comes.

## The hand: the try was right, the game was wrong

A press while the friend is still a little astern did not reach, so it took the oar instead. That draws one to the seat, and from the seat no hand reaches
the other side of the raft. The page's own scene never pressed too soon. Now, with a friend within 4 m of the raft, a press holds the hand out for four seconds
and takes hold when they come near; a second press takes the oar as before. With the mast gone the hand now comes before the rowing oars too; that was not played.

## Also mended

- **Sound after a phone call:** 611's lines are in. With a sound made to say "interrupted", a tap brings it back. Not tried on an iPhone.
- **The speed test counted the browser's beats, not the pictures drawn:** a phone the page had put at 30 would have said 60. It says 30 now.
  Lines copied from an earlier version cannot be compared with these.
- **`measure.js`** is in the site's pages, and a lost card is given back without loading the page again.

## Proved

| What | How it came out |
|---|---|
| 610's play-through, all five parts, over the real room with a bad line | every step yes, on the three branches joined and again with the changes. After that the plain figure was made finer and only the beach was played again |
| The made branch, unpacked and begun with `run.mjs` | two browsers see each other, one a phone's size |
| `#speed` and `speed/`, played to the end | both; each asked for its own files alone, and the line can be copied |
| Windows' compiler | all 31 shaders of the four places |
| The site's search for words of the story, and its other tests | 15 of 15 on the last files |
| Room and server; the phone's; two on one raft; sailing and morning | 48; 4; 2; all pass |

18 tests of the walking page itself were not run: they need all its towns made, which this machine did not do.

## What is not right

1. **No real phone.** Safari, heat, a real call and the share sheet are still unknown.
2. A phone that locks itself in the middle of the speed test spoils it. The page asks to stay awake, but inside a private page that may be refused; it says so on its first screen.
3. The hand's 6 of 6 is one made scene. A swimmer beside a fast raft is seen a little behind where they are.
4. What 610 left open stands: the mast that comes back after a page is thrown away at sea, a seat held for a minute, names only on far friends.

## Next

- The one line from the user's own phone; then four or five others.
- Two real phones on one raft, one of them not on the same wifi.

To make it all again: `tools/web-game/site/make.mjs`, the same with `--speed`, then `tools/web-game/pages/lay.mjs --commit "..."`.
