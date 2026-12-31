# The web game whole, and played by strangers (brief 622)

**Two people who know nothing get from the link to the question together, on one raft, in six and a half minutes.** The first two strangers
needed over ten, and sailed off on two rafts. What parted them is mended; two new strangers then played the mended game.
The strangers were agents, each with a phone's picture and touches alone and no sound. **No person and no real phone has tried it. Nothing is put up.**

![The first pair on the left: lost with the mast, and each on a raft of their own. The second pair on the right](strangers.jpg)

## How long each part took, in seconds from their own *Begin* or *Join*

| | first pair | second pair, after the mending |
|---|---|---|
| on their feet | 13 and 9 | 11 and 7 |
| both logs in | 81 | 69 |
| the raft whole | 250 | **113** |
| both aboard the same raft | **never** | 125 |
| the mast breaks | 573 and 495 | 319 and 314 |
| ashore | 596 and 534 | 354 and 348 |
| the question | 640 and 566 | 370 and 391 |

**What they thought it is:** all four said much the same. One is cast ashore, mends a raft with a friend from what lies about, and sails for the island with the smoke.
All four said they would play again, the first pair with less heart: *"as a game for two it kept us apart"*.

## The worst three, and what the game does now

1. **The raft left without the friend.** Taking the oar cast her off at once, and the one ashore was given a second raft. Now she stays tied while a friend is ashore close by, for 45
   seconds at most; whoever has the oar points at them, and the friend sees where to step on. A tap there takes one aboard.
2. **Over two minutes lost with the mast in the hands.** A swipe begun on the left half walked instead of turning the head. Now the whole upper half of a phone's picture turns it,
   and whoever carries a part sees where it goes, also behind them. The mast took 17 seconds instead of 128.
3. **Nothing on the beach answers a tap.** Barrel, chest, plank and cloth are tapped by everybody. Now such a tap shows the part the raft wants next.

![A tap shows the wanted part; where the carried part goes; where to step on; the small word for who has played before](what-is-new.jpg)

Also found by them and mended: **the box for the answer swallowed every space**, and an F in it waved; a swipe begun on a log did nothing; with two at the
helm each saw the signs for both the oar and the sail; a tap on a friend ashore did nothing, and now it waves to them. The log, the signs and the wave came after or
beside the second pair's trial, so no stranger has judged them.

## The hand that pulls a friend out: ten of ten

![The sign over a friend in the water, twice, and a friend who fell in](a-hand.jpg)

- **Why it failed:** when the oar changed hands, one page could have the raft some two and a half seconds behind the other, and catching up took about twenty. So the friend was
  beside her on one screen and metres off on the other, and both screens had to agree. A press also had to come from the right side of the raft, and with the mast gone it took the oars.
- **Now** the late page catches up in seconds, a swimmer says where they are beside *her*, and the page of whoever presses decides. That one goes to the right side by themselves
  and hauls the friend in by the rope, from up to 12 m. A raised hand marks the friend.
- **Tried** (`pulls.mjs`): each side, both ends and a corner, drifting and under sail, from the far side and from the oar, 150 to 200 ms late. 4 of 10 before; 10 of 10 each time since,
  five runs with the rope or after it. In the play-through at sea it holds too. Rowing with the mast gone missed 3 of 7 until the rope reached 12 m (in one of them she had found the bottom herself); since then 9 of 9.

A mistake of this round's own, found by playing it again: somebody who had closed their page while swimming beside her was still pulled at, and the oar
could not be taken. Only who has been heard of in the last seconds counts now.

## Who has played before

*I have played before* stands small under *Begin* and *Join*, only in a browser that has been to sea. Alone one stands beside the whole raft, and no squall comes a
second time. Beside a friend on the beach one is on one's feet at once, and the raft is as the friend has it.

## The rest

- **617 is joined.** Where the question is asked it now says: *"The game also counts how far people come, without a name."*
- **The made files** are on `pages/web-game`. They keep what players say in `heard/` beside them; `node run.mjs --deaf` keeps nothing.

**To try it on one machine with four windows:** `git fetch origin pages/web-game`, then `git archive origin/pages/web-game | tar x -C <a new folder>`; in that folder `node run.mjs`
(Node 22), and http://127.0.0.1:8170/ in a browser window. Press *Begin*, the little figure at the top, *Bring a friend*, *Send the link*: the link is copied. Open it in three more
windows and press *Join*. Keep all four in sight side by side, for a browser stops a window that is hidden. `node server/heard.mjs heard` prints what was said.

## Proved

| What | How it came out |
|---|---|
| The play-through, all seven parts, over the real room with a bad line | every step yes on the last game; after it only what counts the squall was changed, and its own try played again, 4 of 4 |
| Tests of sailing, two on one raft, the morning, the room, the server, the phone and the site | all pass; lint says no errors. *Two on one raft over a bad line* failed once in 12 runs, its message not kept, and not again in the 11 after |
| The made branch, unpacked, with four browsers | each sees the other three; an answer sent from it was kept |

## What is not right, worst first

1. **No person, no real phone, no sound tried.** Agents think while time stands still, so their seconds are kinder than a hurried thumb's.
2. **The oar puzzles everybody**, all four: it stays where one leaves it and the thumb only pushes it. It cost each about a minute. It was left as it is, for it is how the game's oar feels.
3. **The village has nothing to do.** A long and lovely arrival, then nobody answers but the one with the raised hand.
4. **Nobody understood why the mast broke**, nor saw the warning; each thought it their own fault. The man at the dock explains it half a minute later.
5. The long middle of the crossing is dull for the one without the oar, and friends have no way to say a thing to each other but a wave they do not find.
6. The second pair saw slabs, a pole and a square hanging in the air by the huts and the pier, and the island come into view all at once. Not looked into.
7. After 45 seconds the raft leaves a friend who does not come, and turning back for them is hard.

## Next

- Two people, two real phones, one raft.
- The oar: a try where it follows the thumb, beside today's.
- One small thing two can do in the village.
