# From home to the town in the caps (brief 639)

**From home's dock one sees broad red caps on the horizon, and the raft now sails there in a little over three minutes.** Two strangers who knew nothing left home together, came
to the pier, and hung three lanterns there: seven and a half minutes in all. They were agents with a phone's picture and touches, no sound and time to think.
**No person and no real phone has tried it. Nothing is put up.**

![What the third pair of strangers saw: the caps under the sail, half way, the pier, the lanterns, hauling with one in hand, three hung](strangers.jpg)

## What one does

- **The way.** The town's shape stands on the horizon once home is reached. The wind out of home blows for it; whoever points the raft at the cay gets the wind for the cay. At the caps the wind turns for home.
- **The town** is the one that was there, with its people, its lamps at dusk and its sound. It comes in while one sails: nothing of it is asked for before the raft is on her way.
- **The lamp line**, the thing for two. Up the street stands a table with dark lanterns; over the shore hangs a line. One hauls the line down at its post, the other hangs a lantern on it. As the line
  runs up the lantern lights, in the colours of both. It stays for whoever comes by the same link, ten at most, as the masts do at home. **Alone** one hauls, lets go and hurries under it before it is up again.
- **Who comes by the link** while friends are there reads "Ann and Ben are in the town in the caps", wakes beside them, with their raft at the pier and their hour of the day.

![The line hauled down, seen by the one with the lantern and by the one who hauls; and the lantern hung](lamp-line.jpg)
![On the horizon from the raft, near the pier, and the landing at dusk](landing.jpg)

## Numbers

| | |
|---|---|
| Added in all | **9.7 MB**, of which 0.08 at home (the horizon) and 9.6 on the way: the town 6.8, its people 0.7, its sound 2.1 |
| The first screen, until one can walk | 0.87 MB, 0.84 before |
| The crossing with a steady hand | 190 s there, 192 s home; the cay from home 220 s |
| The picture stands still as the town comes, with the processor slowed four times | about 1.1 s at the worst, before 632's own spreading of such work was taken in; 4 s before the lamps' light was summed beside the page |

**On a phone** (`count.mjs`, 390 by 844), beside home's dock, where a real iPhone held 57:

| | home's dock | home's fire | the pier | the street at dusk |
|---|---|---|---|---|
| sums for each dot shown | 1,180 | 1,078 | **597** | **784** |
| triangles | 166,000 | 289,000 | 172,000 | 247,000 |
| draws | 85 | 86 | 81 | 102 |
| script a frame, ms | 2.2 | 2.3 | 2.7 | 3.5 |
| on the card, MB | 43 | 52 | 70 | 76 |

So the card has half to two thirds of the dock's work. **Not cheaper than the dock:** the pier has 4% more triangles; the street has half as many again (fewer than the fire, which the iPhone held at 60), and
its script is dearer by about 1.3 ms. Fewer people and nearer limits are drawn there than elsewhere (`Lighter` in `ports.js`).

## The strangers, three pairs

1. **The first saw the caps, wanted to go there, and ended at the cay.** The wind blew between the two islands, so on a narrow phone the caps lay hidden behind the sail. Now it blows for the caps.
2. **The second came there**; one fell in on the way and was left behind. The other found the lanterns, but read the table as "a drum" and the mark as "raise a house". The lanterns and marks were drawn anew,
   and one of the town's own hangs there from the start.
3. **The third did all of it.** Each hauled for the other, yet neither knew it: the view did not turn to what the friend did. It does now; **that, and the pier's piles, no stranger has tried since.**

They also found that whoever came by the link while a friend was in the **village** had a picture that stood still for good. That was so before this branch too; mended.

## Proved

- Tests of the way to the caps (8), sailing, the morning, two on one raft, the room, the server and the site: all pass, none left out. Lint: no errors.
- `try-caps.mjs`: 29 steps by unseen browsers over the real room with a bad line, all yes on the last game.
- 632's own play-through: its part `land` fails at the squall on this branch **and on 632's as it stood then**. Not looked into. The others pass.
- Every shader of the three places draws by Direct3D 11 (28, `windows.mjs` under Wine).

## What is not right, worst first

1. **No person, no real phone, no sound tried.**
2. **Nobody understood that two are quicker.** The last mending may help; it is not known.
3. **Whoever comes by the link straight into the village or the caps lacks the marks of the beach** (the oar's, the hand for a friend in the water): these begin on the cay alone. They have the words at the foot instead.
4. A friend who falls in and is left behind far out is washed up at home, not at the caps. "Go to them" in the list of who is here brings them back.
5. From the water one cannot climb on to the pier; one swims to the shore.
6. The page holds some 170 MB of its own memory at the caps, 70 at home. An old phone may mind.
7. The town's lamps glow from afar only at dusk; by day the caps alone show the way.

## The next place, in five lines

1. **With the same code** (a town the walking page has): **2 to 11 MB**, about 2 hours of an agent's work; this one took two with its three pairs of strangers.
2. It needs its place in the sea and its wind (the rule knows two ways out of home, a third wants a small change), its pier's piles, its shape on the horizon (made by one tool), and a thing for two of its own, which is half the work.
3. **The castle island** has a page and drawing of its own: **16.5 MB** as it is (its town 25), up to 350,000 triangles near by, twice what a phone holds here.
4. Sent on to as another page, the friends, the raft and the hour are lost at the door unless its page learns the room: some 4 to 6 hours, and one waits for the whole file.
5. Laid in this page's own form instead, so that one sails up to it: 8 to 12 hours, and perhaps 8 MB. These two are guesses; nothing of it was begun.

## To try it

`git fetch origin pages/web-game-caps`, then `git archive origin/pages/web-game-caps | tar x -C <a new folder>`; there `node run.mjs` (Node 22), and http://127.0.0.1:8170/ in a browser.
The server's rules have changed too (`parties.mjs`, `room.js`): without them the lanterns are not kept.
