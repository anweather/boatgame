# The web game hears what players say (brief 617)

**What it does now.** At the end of the crossing the page asks *"What would you do next?"*, says *"This goes to the person who makes the
game"*, and sends a face and up to 300 letters to the game's own server. The server also counts how far people come and where they stop. One command prints it
all as a short page. Whoever made a party can put somebody out and shut the link. It was played by scripts in two and three browsers here;
**no person and no real phone has tried it, and nothing is put up.**

![The question, on a computer and on a phone](the-question.jpg)
![Putting somebody out, and what they read](put-out.jpg)

## What you read

`node tools/web-game/server/heard.mjs <folder>`, or on the server `docker compose exec room node heard.mjs /heard`. This is the play-through's own page, whole:
[`heard.txt`](heard.txt). (The two were set down close to the village, so all of it is in the first minute.)

## What is kept, and what is not

- **Words:** one file a day, a line each: the time to the minute, the face, the words, where they were, the last thing they had done, minutes played, how
  many were together, phone or computer. A party's link pasted into the words has its code taken out. If somebody writes a name into the words, it is kept.
- **Counts:** one file a day of sums alone. A page's message is taken apart when it arrives, so nothing says that two numbers came from the same person.
- **Never:** a name, an address, a party's code, a cookie, a number for a visitor. A test looks for them in every file.
- 256 KB of words a day, 16 MB in all, gone after 60 days. `WEB_GAME_HEARS=0` turns all of it off, and then the pages send nothing.

## Tried

| What | How it came out |
| --- | --- |
| Tests of the server, the room and the page | all pass |
| Two browsers from the beach to the question, both answer and leave (`site/try-told.mjs`) | both answers kept; two people counted, each stopped once, also when a page was put away and came back |
| Three browsers, one is put out | reads *"You were put out of this party. You can begin one of your own."*; the same link gives the same line; with everything in that browser wiped it gives *"This link is shut"*; whoever else was there comes back freely |
| The server begins again | who is out and that the link is shut still hold |
| A disk that is really full | answers are refused and the page says so, friends go on playing; when there is room again it writes again; one half-written line is lost |
| The container | words outlive a new start; the switch turns it off; `down --rmi all -v` leaves nothing |
| 610's own play-through | all steps but the hand that pulls a friend out of the water: 0 of 2 tries here, and 0 of 2 without this branch's changes |

## Mended on the way

**Nobody greeted whoever reached the village before its people had loaded**, such as a friend who joins close to the shore on a slow line. The villagers were
made twice and the page asked the ones nobody saw. One line in `tools/walk-sail/page/voyage.js`.

## What is not right, or not known, worst first

1. **The page says where the words go, but says nothing of the counting.** The brief asked for the one line only. Whether players should be told is the user's to say.
2. **Opened again, the link lets the one put out back in from another browser.** Without accounts there is no other way to know them. While the link stays shut they cannot come.
3. **Only the window that made the party can put out.** If that person leaves for good, nobody can.
4. A page that a phone kills in full view tells nothing of its last stretch. The page `heard.mjs` prints says how many have not told that they left.
5. A program that is no browser can send false words and false sums, up to the limits.
6. "Parties" counts links opened by somebody else, also when they never pressed *Join*; a server that begins again counts a party still playing once more.
7. "Under 30 frames" is counted below 29, so that a phone that saves its battery at 30 is not called slow. The shares in `heard.txt` are this machine's, drawing in software.
8. "Met somebody" is also counted when a friend beside you is the one being answered.

## Next

- Two real phones on the real server, then read the page together.
- Merge order: 609, 610, then this one; it holds both.
