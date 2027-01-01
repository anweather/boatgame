# The web game's next live version: one menu, six on a raft, and jokes that get through (brief 715)

**The one menu and the six on a raft are joined onto the live version, and Rar may now tell a whole joke.** All tests, the lint and all 18 played scenes pass against the two real images.
**No real mind was asked:** there is no key here. A stand-in told ten jokes I wrote. No person and no real phone has tried any of it.

![The longest joke that gets through whole, on an upright phone: the one who asked, a friend near by, at sea, and at sea with no town near](jokes.jpg)

## What is not right, worst first

1. **Whether a real mind keeps to 30 words, and is funny, is not known.** After it goes live, ask for five jokes and look at `/minds`: under `typed` stand `thrown away, too long` and `cut short` now.
2. **Sailing along (706) is not in it.** It became READY while I worked (b7e656425), with 713 in it. It still clashes with this in 17 files: with the six on a raft in how one gets aboard, and with the jokes in what a person may say and how friends hear it. This was all but done and tested, so I ended without it.
3. **A long line sometimes stands as a narrow column** beside him (the second and third picture). It covers no face and no button, but it is not pretty.
4. **A page from before this version** does not hear a long joke told to a friend: it shows Rar, and no words. Asking for a joke itself, it goes on refusing long ones until it is loaded again.
5. **The night test did not hang in twenty runs, so its cause is still not proved.** See below.
6. **The scene with six wants a machine that keeps up.** It failed twice here because it put the swimmer into the water before her own page had seen the raft leave; that is mended. With fourteen browsers at once on this machine it failed once more: one page was so late that it got on a raft of its own.
7. Four of six on a raft still have little to do, as 714 said.

## 1. What is joined

| | |
|---|---|
| **713, the one menu** | whole, as it stands on `release/web-game` |
| **714, six on one raft** | joined by hand where the two met. Its sentences stand in 713's file: "The raft is full (6 people)." In the water also: "Hold the rope behind it, or swim to shore." For the oars: "Someone is already rowing. You can row when they stop." |
| **706, sailing along** | left for the next one |

![The seventh, on a phone](the-seventh.jpg)

My first join said "The raft is full (undefined people)". The played scene caught it, and a test holds it now.

## 2. The jokes

**Why all four were thrown away:** no line could be longer than twelve words, and a joke seldom is that short.

| | |
|---|---|
| **Asked** for a joke, a story or an answer, typed or by a button | up to 30 words, two sentences. "Another one, about a fish" counts too, after a joke |
| **Unasked**, or only greeted | twelve, as before |
| **The gate** | a quarter more than the mind is told: 37 words, and 15 for the short ones. It counts words and letters (220), not sentences, so three short ones pass |
| **One place** | `Short` and `Long` in `minds/deeds.js`. The prompt, the gate, the second try and the trial tool all read them there |
| **Still too long** | cut after the last whole sentence that fits, if that is at least half of it and no open question. Else refused, and the mind is asked once more, if it was typed. A joke that is cut can lose its last words |

**Of the ten jokes** (17 to 39 words) seven came through whole, one was cut, two were refused.

**Four more things stood in the way**, which a larger number alone would have run into:

- **Rar would have vanished for friends.** Their pages threw away all they heard of him when one line was over 90 letters. A long line goes beside the rest now, and older pages keep him.
- **The end of a long line was not drawn.** The sheet the letters are written on held about 26 words.
- **Lines ran behind the menu's button.** They keep off it now, and off the round *talk* mark. On an upright phone a long line has smaller letters, still larger than those on the buttons.
- **A line vanished at sea** when the nearest town changed while it was being said. It goes on as a plain line now.

A long line stays at least as long as it takes to read (looked at after 10 seconds for 33 words), and no chance remark takes its place meanwhile.

**Other typed things:** the same limit held for everything typed or chosen, so longer answers to plain questions were thrown away too. Those have the 30 words now. I could not look at the live numbers: `/minds` wants your secret.

**What it costs**, by our price list and an estimate of the tokens, for the longest line allowed:

| | One answer, just after another | One answer after a pause | How many of the dear kind in 4 dollars | in 50 dollars |
|---|---|---|---|---|
| Rar and all others but Zer | 0.014 cents (a short line: 0.012) | 0.041 cents | 9,700 | 121,000 |
| Zer | 0.24 cents (a short line: 0.19) | 0.81 cents | 490 | 6,100 |

A second try costs about as much again.

## 3. What was run

| | |
|---|---|
| Tests | the walk 204, the crossing 80, the site, the phone and the pipeline 93, the room and the people 184, the crossing over the real room 2: all pass. 153 of the walk's and one of the room's are left out on this machine, as for 714 |
| Lint | no errors |
| Run beside the scenes, the tests fail | three did here (the salt city drawn too often, two of the server's updater), and all pass when they have the machine to themselves, as on GitHub |
| The 18 scenes against the two real images | all yes, each at the first try, on the last commit that changes code |
| The ten jokes, by two phones, in the village and at sea | 21 things asked, all yes. This scene is not in the pipeline: it needs the stand-in mind. An earlier run beside the other scenes ended in a click that came too late |
| **A world from the live version (c69451888)** | found again at the same spot: a world of one's own and the shared one |
| **A world from 713 (b96b26c0a)** | the same |
| **A page of either left open while the server changes** | finds the new server by itself, stands where it stood, and sees a friend with the new page |
| The night test | twenty times on two cores, ten of them two at once beside the other server tests: no hang, 5 to 6 seconds each |

**About that hang:** reading the test, I found two places where it could wait for ever: for a server that has already ended, and for a connection that closed before it opened. Both are mended and would say so now. Whether one of them was it, I cannot prove.

**The images** were built here on a base with the packages already in it, since a container cannot reach the net from this machine. The two Dockerfiles are unchanged. GitHub's own run has not been tried with this branch.

## What comes next

1. Your yes, then this goes onto `release/web-game`.
2. Five jokes asked of the real Rar, and a look at `/minds`.
3. 706 on top of this.
