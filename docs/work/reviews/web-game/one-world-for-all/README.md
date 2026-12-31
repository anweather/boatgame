# Everybody lands in the same world, in the web game (brief 698)

**Whoever opens the plain address is one touch away from everybody else, with no code. Sixteen can be in that world at once;** the seventeenth finds a second one open. "A world of my own" stands small below, with the worlds one has kept, and links into those work as before.
The common world is kept for good and nothing has to be set on the server.
**No person and no real phone has tried it.** All of it was played by unseen browsers and by programs.

![First time, with Mia there; the first world full; the next day; with a world of one's own below](first-screen.jpg)

## How many?

| People in one world | Comes to each phone, all on one dock | On an ordinary evening | The server's share of a core | A slowed phone's script, a frame |
|---|---|---|---|---|
| 2 | 5 KB a second | 4 | 1% | 19 ms |
| 4 | 13 | 12 | 2% | 21 |
| 8 | 24 | 13 | 5% | 21 |
| **16** | **33** | **16** | **7%** | **28** |
| 32 | 53 | 21 | 12% | 30 |
| 50 | 75 | 29 | 15% | 40 |

- **What gets worse first is the phone,** then what comes over its line, and the server last. At 16 a slowed phone works 8 ms a frame more than alone; at 50 twice as long as alone.
- **The limit is 16.** There are now sixteen figures in sixteen colours, so nobody is anybody's double. More would need more figures first; the server alone would bear 50.
- **The server** may take a quarter of a core and 160 MB. One full world took 69 MB and 7 to 8%, so three full worlds are about what it holds. This was measured on this machine, without the kept worlds on its disk and not in its container.
- **The far ones are sent less often:** one's own raft and the five nearest twelve times a second, others in sight five times, another town once. Without that, 16 on one dock would each get 59 KB a second.
- **An hour** among 16 is some 55 MB on an ordinary evening, 120 MB if all stay on one dock.
- "Slowed" is this machine's browser slowed four times. **What a real phone's graphics take is not in the table;** in triangles, 15 people more are some 7,000 to 14,000 on top of 100,000.

![Who is here, and what one can do about somebody; sixteen on the sand by the dock; fifty](who-is-here.jpg)

(The counter says 1 in the last two pictures because the programs give no names.)

## What is whose

| | |
|---|---|
| **Each player's own** | the first morning on the beach and its light, one's place, what is in the hand, wishes, birds, what the people remember of one |
| **Everybody's** | the rafts, the ten newest masts, lanterns, glass floats and salt slabs, Rar and Kas |
| **The clock's** | the hour: from morning to dusk and back within an hour, the same for all. The slider is gone there, and sitting down hurries nothing |
| **A raft** | who comes later lashes one of their own, or shares the beach with whoever is lashing. Where the last raft has sailed off, another lies at the dock after 12 seconds. Sixteen rafts are kept, not four |
| **Comes back by itself** | a mast dropped somewhere after 5 minutes; Rar or Kas left behind alone after 4; both after 10 minutes without anybody |

**Who comes for the first time begins on the beach,** even when friends are at sea; a second button, "Straight to Mia, at sea", puts one on their raft if there is room. Who comes back goes on where they were, with "Go to Joe" below it.

## Strangers

Names pass the filter there was, nobody can write to anybody, and nobody can shut or rename the common world. Anybody can be hidden for oneself at once. Putting somebody out needs half of the others, two at the least, each there for two minutes; then it is for a day, also after a new start of the server. One address can fill half the world at the most.

**What I would want before more than friends come:**
1. A way for you to put somebody out alone, and to see who was put out. Two friends alone with a stranger can do it; one alone can only hide them or leave.
2. "Put out" holds the browser, not the person: whoever empties its memory is back. An invite word for the common world would be the simple remedy.
3. The name filter also on the server; today each page filters for itself.
4. A stranger can still sail off with the raft one stands beside, or take Rar along.

**To begin it afresh:** one line on the server, with your secret or without (`tools/web-game/server/live/README.md`, "Players' worlds"). The old world stays in the list of whoever was in it.

## The money for the minds

All common worlds together may spend 3.20 dollars a day, one person 0.65, so 0.80 of the day's 4 is left for worlds of one's own. By the earlier estimate an hour with Zer is 0.45 and one with Rar aboard 0.04: five people with an hour of Zer and two of Rar each are 2.60. The hour's limit is still one dollar: if all five talk with Zer in the same hour, people think more simply towards its end. One address may now spend 2 dollars instead of 1, for five friends in one house.

## What is not right, worst first

1. **Nobody has played it:** no person, no real phone, no evening. At most three real pages were in one world together; the crowds were programs that repeat a page's words.
2. **There is one Rar.** While somebody has him along, the others have the village without him.
3. **Two groups on the beach at once** share one morning: if a stranger lashes beside one, it is one raft.
4. **The first morning ends in a jump of the light,** from its own sun to the clock's.
5. A figure can be taken twice when two come in the same second.
6. Whoever goes back to an older version of the server finds the common world as an ordinary one, and is led into one of their own.
7. The scenes against the built images could not be run: no Docker works here. The images' own list of files is tested. For those scenes the pipeline turns the common world off (`COMMON=0`), so **no scene plays it in the images yet.**

## What was run

| | |
|---|---|
| Tests | server and minds 143, site, room, phone, pipeline and crossing 172, all pass; the walk 143 of 144, and the last, which still counted eight figures, passes since it was put right |
| New | `server/commons.test.mjs`, `server/nears.test.mjs`, `site/common.test.mjs`; `site/try-common.mjs`, 27 things asked in four stories, all yes; `server/crowd.mjs` and `site/crowded.mjs` make the table |
| Older scenes | all ten of `try.mjs`, the five of the kept worlds, and most of the caps', the mountain's, the salt city's and the people's: all yes at their last run |
| Found by them | names of the eight new figures were thrown away (mended); a raft could take a second number just after somebody took the oar, 2 times in 8, also without the rarer sending (mended, then 9 times of 9 right) |
| Lint | no errors |
| Not needed | no shader and nothing under `unity/` was touched |

In the minds' folder (693) only the count of figures changed, 8 to 16, in `memory.js` and `moment.js`.

## What comes next

1. An evening with two or three friends on real phones.
2. A scene of the common world against the built images.
3. A way for you to put somebody out alone, before the address goes further than friends.
