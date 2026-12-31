# What the user met on the web game (brief 693)

**The logs lie across the way to the fire, nobody has a bald spot, and Rar answers.** Each fault had a reason behind it, and that is mended too.
Tried by programs in hidden browsers and by two strangers who are programs. **No person, no real phone, and no real mind: there was no key here.** Nothing is live before this branch is joined and put up.

![Home's fire, before and now](the-fire.jpg)

## 1. The logs: why it had to be mended twice

**The page did not have the game's code there, it had a picture of it from the day before.** The logs were turned in the game on 25 December. All the page's towns were made once, on 24 December, and every version of the web game since then has carried those same files. The page's own code was new; the village in it was old. The same was so in the near village.

**Now it is mended once.** Whenever the site is made, the seven places are made anew from the game's code as it is, if that has changed. A test fails when a place is older than the code, and another looks at the four logs by home's fire. On the old village both fail.

It costs time where the site is made: about four minutes more on GitHub's machine, by what it took here. That machine also needs one more thing (Pillow, for the paintings), and the workflow fetches it. **The workflow itself has not run yet.**

### What else on the page is a copy

| What | How old it was | Now |
|---|---|---|
| The seven places | 24 December | from the code each time, held by a test |
| The first beach had a second copy of its own, laid over the other | 25 December or before | gone; made with the rest |
| How the caps, the mountain and the salt city look from far off | 31 December, but from the old towns | from the towns each time |
| What the villagers say | 25 to 27 December; the near village's lines had changed since | from the game's own lists each time, held by a test |
| The people's bodies and moves | 27 December | made today, kept as files; a test fails when the game's people change. The outfits need Blender, by hand, 2 minutes |
| The game's rules in the page | 30 December | made again today: the same. A test held them already |
| The sea crossing, the raft, the waking | 25 December | told again each time: the same |
| **The sounds** | 25 to 31 December | **still a copy, no test** |
| **The letters people speak in** | 25 December | **still a copy, no test** |
| **The picture behind the first screen** | 30 December | **still a copy, no test** |
| **Where the mast, the bellows, the saw, Zer and Niloth are** | numbers written by hand into the page | **still so.** If the village moves, they do not. Only the played scenes would notice |

## 2. The bald spots

![Eight players and two more, before and now](heads-players.jpg)

**Only in the page. The game's heads are whole.** Everybody in the game owns a hat, and their hair is pressed flat while it is on. Whoever made the page's people pressed it for all of them, and then the page took the hats off. Now hair is pressed only under a hat.

Every head was looked at from behind and from above, near and coarse: the ten shared builds and the outfits of home, the caps, the mountain and the salt city ([others](heads-others.jpg)). **Two are bald by choice and stay so:** the old man and home's elder. The old man is also what one player in eight looks like, the one in orange.

The outfits of the towns that are not in the web game still have the fault; they always wear their hats there.

## 3. Rar

![Rar thinks, and the late line is still said](he-thinks.jpg)

**He was silent for four reasons, and I cannot say which one the user met:**

| What | Now |
|---|---|
| The mind was told that "nothing" is often the best answer, and a silent answer counted as good | Whoever says something gets words. A silent answer is refused, the mind is asked once more, and then the rules speak |
| **The written rules were silent too, which nobody knew.** A line said before in the same talk was wiped out: 15 of 60 sentences got nothing | Mended |
| The rules did not understand. "Tell me a joke" got "I can use that, in the fifth line." | Some sixty kinds of sentence, each with lines from all five people |
| A sentence typed while he was still thinking was dropped by the server | It breaks off that thought, or waits for its turn |

- **One sees that he heard:** within half a second a hand goes to his chin and three dots stand over him. The others do it by the same code; only Rar was looked at in play.
- **A late line is still said**, up to six seconds. Then the rules answer.
- **Sixty sentences, before and now:** [sixty.md](sixty.md). "Did he answer me?" Both strangers said yes to 14 of 60 before, and to 56 of 60 now. They did not know which was which. The other four were "half"; I changed those afterwards and nobody has judged them again.
- For 15 of the sixty a real mind would do what the rules cannot: use one's name, follow up, go on with a story, speak another tongue. They are marked there.
- Loth has no body in the page yet, so she says nothing.

**What it costs.** What is typed now goes to the "crew" tier for everybody but Zer, who has a deeper one. That is the same smallest model with more memory, and Rar was on it already in this branch's lists. By the price list a sentence costs about 0.018 cents, so 40 typed ones are some 0.8 cents on top of the 0.8 that 682 counted for an evening. An answer that must be asked for twice costs double. To Zer, 40 sentences are some 15 cents, as before. A deeper mind for Rar would cost the same 15.

**What the owner sees.** `/minds` now says, for typed, chosen and walking up each by itself, how often somebody asked, how often a mind answered, and why not: silent, late, under way, too many, asks a machine, rude, the purse is low, the page never asked. No typed word is kept.

## What was run

| | |
|---|---|
| Tests | the walk 204, the crossing 66, the site, the server, the room and the people 184, the pipeline and the phone 34: all pass. 153 of the walk's leave themselves out, for places that are not in the web game. The updater's test failed once while everything ran at once, and passed alone and again |
| The people's scenes, over the real server | all 14 yes, `mind` among them with a slow, a silent and an interrupted mind put in by hand |
| The caps, the mountain, the salt city | all yes |
| The older scenes | nine of ten yes. **`land` failed**, see below |
| Until one can move, at 3 Mbit/s | 3.8 s, before 3.8; a friend aboard 4.4 s, before 4.4; 0.90 MB, before 0.90 |
| The page's one changed shader, by Windows' own compiler | it draws, with 18 others of home and the caps |
| Lint | no errors |
| Not run | the two images, the workflow, a phone's frame rate |

**A friend falls off the raft when the mast is gone.** This is the fault that 677 saw once and could not find again. It shows itself when several plays run at once: in 5 of 12 with this version, and in 2 of 7 with the version before my changes, so it is older. A second player who touches nothing goes from the raft into the water about a second after home has appeared, or stands in the shallows already. I did not look for the cause: it is not of this brief.

## What is not right, worst first

1. **No real mind has been asked with the new words.** They are 9% longer. Whether the smallest model tells a good joke in twelve words nobody knows yet.
2. **The new way of making the places has never run on GitHub.**
3. The strangers judged the rules' lines for Rar alone. The other four people's lines, 341 of them, I wrote and nobody else has read.
4. The rules know a sentence by its words. A sentence of a kind nobody thought of still gets a shrug, though always a spoken one.
5. Four things in the table above can still grow old unseen.
6. The friend who falls off, above.
7. If the line breaks just when somebody types, that is counted only with the next question, or never.

## What comes next

1. Join this, let the workflow run once, and look at its time.
2. Then ask Rar for a joke on the live game, and read `/minds`: `typed` should say as many answered as asked.
3. A test for the sounds and the letters, as the people have one now.
4. The places of the mast, the bellows and the saw taken from the game's code.
5. The friend who falls off: three plays of `try.mjs --part land` at once show it.
