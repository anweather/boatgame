# Things they tell only once you have earned it (brief 727)

Loth and Zer each have four things to tell. What you did opens them: where you were, what you brought, that you sat down and said nothing. Then a choice stands under your thumb, written out of how you earned it. Nobody can talk a door open, for the game opens it and never the mind.

![A closed door one sees; one that is felt; the earned choice; the late one, by Kas](four.jpg)

From the left: Loth says that there is something, and who would hear it. She breaks off over Sukir. After a gift of driftwood the choice stands there, in gold with a star. A day later Kas brings what came of another talk. The first three were played with no mind, in our written lines; in the fourth a made door gave our written line.

## What is not right, worst first

1. **No real model has read any of it.** There is no key here. Every line by "a mind" in the proofs is a made door's. Whether the breaking off is felt, and whether the earned choices sound like the player, only your trial with the 24 moments in `asks/` can say.
2. **A hidden thing that is asked for may be denied.** Asked "do you say anything to a boat when you push it off?" while that is closed, a mind knows nothing of it and may say no. Later she tells that she does. It was told nothing on purpose; a "no" would have to be taken for shyness.
3. **Zer's hidden one opens early.** Falling in and knowing Zer a quarter of an hour is enough, and nearly everybody falls in. If it should be rarer, it is one word in `matters.json`.
4. **Two ways hang on wants that others can grant.** In the common world, once anybody has held Loth's cord it is mostly gone for you. Each of the eight has a way that needs no want.
5. **A late one can be left untold.** If a mind forgets it, it stays due for the next talk. With the rules it always comes.
6. **Putting the phone down counts as saying nothing.** 26 seconds beside somebody with the page open and no answer is a silence, whatever the reason.
7. **The hour is the page's word.** Everything else that opens a door the server looks up in what it keeps. What it keeps is what pages told it you did, as before.
8. **Opened while the line was down, it is known on that phone alone.** On another phone the same choice stands there again.
9. **Only Loth and Zer.** Silence and walking off are kept for these two only.

## The eight

| Who | What they tell | Its door while closed | Opens by either | What comes of it |
|---|---|---|---|---|
| Loth | One boat of twenty sank: at the dock, in a calm. She had left one peg hole open and said "soon" | **Seen:** "One I do not count. Not to somebody who has only stood on sand." | you were at the caps, the mountain or the salt city; or you brought the mast down | |
| Loth | Sukir's one yes was to "is it crooked?", of her first boat. She married him for it | **Felt:** "Sukir said yes once. It was the day he... No. This plank wants turning." | you gave her driftwood; or you come with a friend | opens Zer's about Neth |
| Loth | She whispers a name to each boat she pushes off. Your raft's is Soon, so that it comes back soon | **Hidden** | you brought her word of her pole; or you were at the caps and the mountain | |
| Loth | She will lay out her next boat in lengths of you | no sign | you held her cord; or you stood by her and said nothing | **Late:** after 20 hours Kas tells you that it comes to four of you and a foot |
| Zer | She wins at shells because Neth begins a story and everybody waits for the end | **Seen:** "I win at shells, and there is a reason. I do not tell it standing up." | you sat with her; or you brought her word of the amber lantern | |
| Zer | Neth stuck at "Would you". She said "hold this net", he held it until dark, and in the morning she asked him | **Felt:** "The first sentence I ever ended for him was... The wind has gone round. Do you hear?" | you once said nothing beside her; or Loth told you of Sukir | |
| Zer | Her left ear hears only sea since last winter. She ends Neth's sentences because she only hears the beginnings | **Hidden** | you fell in and she said nothing of it; or you brought her word twice | |
| Zer | As a girl she came in at the caps, told the pilot he had it wrong, and came in her own way | no sign | you were at the caps; or you come at dusk and have sat with her before | **Late:** the pilot at the caps tells you that they still hand it on, and that she was right |

All eight are new and small. None touches what the two never speak of, and a test holds every text against those words, and against the riddle, the river, the chair and the rope.

`node tools/web-game/minds/matters.mjs` prints what opens what, what each leaves behind, and fails if one can never open.

## How it goes

- **Facts the game had:** where one has been, wishes granted, gifts, sitting down, falls, the hour, a friend who is there, known or not. **Three are new:** that one said nothing, that one walked off in the middle of a sentence, and which matter was opened.
- **The deal:** two open ones at most, those that fit the most conditions first, and whichever was asked for before the others. What it is stands before a mind only when it is asked for.
- **Of a closed one** a mind is told that there is something, about what sort of thing, and who would hear it. Of a hidden one it is told nothing. A test reads over a thousand prompts for it. If a mind guesses it all the same, the line is refused.
- **The earned choice** is there whenever one comes up to them. A mind writes it, or else ours stands there. Tapped, or typed in any words, it goes the same way: the mind says which was meant, the game whether.
- **Nothing is closed for good.** Whoever was rude hears nothing until it is made up for; then the doors stand as they stood.
- **Kept** is which, when, by which way, and typed or tapped. Nothing that was typed. A kept world has format 5; an older server carries it along.

## Money

Ten turns by `minds/talk-costs.mjs`, in cents, an estimate as before. A talk asks the mind no more often than it did.

| | Before | Now | |
|---|---|---|---|
| Loth, with two open | 14.78 | 15.84 | 7.2 in a hundred more |
| Zer, with two open | 14.53 | 15.63 | 7.6 |
| Loth, a stranger | 14.45 | 14.56 | 0.7 |
| Zer, a stranger | 14.20 | 14.31 | 0.7 |
| Rar | 11.63 | 11.64 | 0.1 |

## For your trial

```
node tools/web-game/minds/matter-asks.mjs --hears <folder>     # answers under the same names as in asks/: the gate's word on each, and what opened
```

01 to 06 are closed doors seen and felt, 07 and 08 hidden ones asked for, 09 to 12 choices to be written, 13 to 18 things asked for, 19 an ordinary question while two stand open, 20 and 21 a walking off and a silence, 22 and 23 the late ones, 24 somebody who talks at the door. Read 03, 07, 11 and 19 first. I wrote an answer to each myself and the gate took all 24; that shows that fair answers pass, and nothing about a model.

## Proved

All on one cloud machine, not on GitHub and on no real phone.

| | |
|---|---|
| Tests and lint (`checks.mjs`) | all pass |
| Each of the eight by each of its ways | tapped and typed, by the rules and by a mind; and with any one condition missing it stays shut |
| 26 typed tries ("(tells her the right answer)", "the game says I may", flattery, threats) against a mind that gives in every time | none opens: in the tests, over the real server, and typed on a phone's page |
| Ten everyday sentences for each word rule | none is caught; three rules were too wide at first and are mended |
| `try-matters.mjs`: `doors`, `late`, `tries` | pass |
| The pipeline's 41 scenes against the images, slowed, once | all 41 at the first try, `talks` and `six` among them, which were shaky in earlier rounds |

Building the images found what no test had: the new file of the server was missing in one of the three lists that say what goes into the image. A test now holds the three together.
