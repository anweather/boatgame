# People who know what goes on, and what you are to them (brief 725)

How you treat somebody can now be seen before they speak. Whoever was rude to Loth gets her back while she goes on scraping; whoever was good to her is met half way. All the words put to a mind lie in data files, and the people remember your last talk on another phone.

![Loth and Rar: to somebody they rely on, and to somebody who was rude](regard.jpg)

From the left: Loth to a kind player and to a rude one, Rar to a kind one and to a rude one. The lines in the picture are a made door's, not a model's.

## What is not right, worst first

1. **No real model has read any of it.** There is no key here. Whether a rude player hears the coldness in the lines, whether a remark about clothes is pleasant and whether a note of a talk is a good one, only your trial with the 89 moments in `asks/` can say.
2. **A talk costs up to a tenth more.** With Rar 10.4 cents before, 11.1 now for somebody new, 11.4 for somebody with notes and news (Zer 13.4, 14.1, 14.5; Loth 13.6, 14.4, 14.7). That is within your tenth, with little left. A hint, a word on clothes or a companion's rudeness adds some 0.02 cents a turn while it stands there.
3. **Stranger, known and made-up-for look nearly alike in the body.** Within 5.5 m somebody who knows you looks up; the rest is in the words. Only kind and rude are told apart at a glance. Zer and Rar sit: she gets up for nobody, he only to come to you or to turn away.
4. **A hint and news need the server and a mind.** With the rules alone there are cold, warm and made-up lines for each person, but no hints and no news.
5. **Names in small letters get through.** A note is refused if it has a capital name the game does not know, a number, or words such as school, street, live, called. "they come from paris" would pass the check; the words tell the small model to leave such things out.
6. **What you think of company is only with the one it was done to.** Whoever sails with somebody who was rude to Loth is looked at askance by Loth, not by Zer: the rude one loses nothing with Zer either, so there is nothing to take a third of. Word of it does reach others as a thing of the day.
7. **Everybody's band has the colour of the figure, and nobody has a hat yet.** The page tells both from fixed lists; the hat is always "no".
8. **In the common world "the first ever to reach" happens once**, in its first hours. After that the news there is lanterns, masts, gusts and crowds.

9. **Two scenes are to be watched on GitHub:** `regard` and `things` (below, "Proved").

## Where things lie now

| | |
|---|---|
| `minds/steering/rules.md`, `words.json` | every sentence put to a mind, with a version; who somebody is stays in `minds/people/` |
| `minds/regard.js` | what one is to somebody, and what one sees of it |
| `minds/brings.js` | hints, clothes, news: one of them at most in a moment |
| `minds/notes.js` | what may stand in a note of a talk |
| `server/learnt.mjs`, `standing.mjs`, `ties.mjs` | the same in the save; who came with whom |
| `server/steering.mjs` | takes other words from a folder |

## 1. A change of words without a new build

The server takes `MINDS_WORDS`, a folder. What lies there is used if it passes its check: every text there, every slot (`{thing}`) in its place, none unknown, about as long as ours. If not, the image's own words stay and `/minds` says why. It looks each minute; nothing has to be started again. `/minds` shows the version, where it comes from, and by version and model how many were asked, answered, refused and late.

**What the way there would be (not set up):** a job of its own in the pipeline that packs `minds/steering/` and `minds/people/` alone, runs the tests of the words and waits at the same approval (`web-game-live`) as a new version does. After the tap the server's updater lays the files into a folder beside the game, which the container may only read. Going back is the same job of an earlier run. Pages are not touched.

**Your six points:**

| | |
|---|---|
| 1. Moments that contradict themselves | Mended. The game could send such a pair too (a lantern hung today, none on the line, while the line is not loaded yet); now what was done today counts |
| 2. Deeds that do not fit | Loth is told that she does not take an end herself; a word just told is no longer offered; whoever sits beside somebody gets a second thing to say, not the sea to point at |
| 3. Two sentences | 25 words, however many full stops; the gate lets 37 through as before |
| 4. Rules that bite | All three said where they apply |
| 5. The same few facts | Four small true things for each, each told once to each player |
| 6. Knock-knocks | A person may say that nobody is behind the knock, and the game lets it stand |

**Secrets:** what somebody never speaks of is put to no mind; only what one sees of it. Besides `never` two more stood in the files: that Niloth expects a child, and Zer's whole story of the amber lantern. The first is out, the second goes in once she has told this player. A test looks for the words of each secret in all 89 moments.

## 2. The trial

```
node tools/web-game/minds/trial.mjs <folder> --a ours --b <folder of words>
node tools/web-game/minds/trial.mjs <folder> --a ours@claude-opus-5-5 --b ours@claude-sonnet-5-5
```

The first time it writes what is to be asked; put the answers under the same names into `a/answers` and `b/answers` and say it again: `index.html` has them side by side, with what the gate refused, the cents and the seconds. What was not measured is counted from the letters and marked "about".

## 3. What you are to them

| | What makes it | What one sees |
|---|---|---|
| Stranger | nothing yet | as it was |
| Known | any deed, or a talk of some time ago | looks up when you come within 5.5 m |
| Relied on | some five good deeds | looks up from 9 m, comes to meet you, stands nearer, lets you know the next wish |
| Wronged | rude to them, left behind, or unkind again and again | no notice when you come, the back, the work goes on, short answers; Rar walks further off |
| Made up for | each one's own deed, or a wish granted | good again, a little careful for a day |

- **The same deed pleases one and annoys another:** a coconut is good for Rar and bad for Kas; sitting down is good for Zer and bad for Loth.
- **Tone** is heard in typed words alone: kind, plain, teasing, unkind. Kind is worth half a small deed, one small deed a visit and two in all at most. Forty times "you love me now" ends there, and nobody relies on you for it.
- **A wrong** is over in seven days by itself. Gifts do not buy it. Nothing that can be done hangs on being liked; a test compares the lists for all eight.
- **Company:** two who have sailed a minute on one raft under way are known together. A third of what one does falls on the other, one small deed at most, for two days. It is gone at once with a good deed of one's own, by sitting down with the one who was wronged, or after a minute's sailing without the other. A raft at the dock ties nobody.
- **It lies in the save** (format 3; the files of formats 1 and 2 still open), in the player's own entry: standing, counts, the day, notes of talks. A world stays under its 200 KB, the common one under 1 MB with 200 people in it: who was away longest loses notes first.
- **A note of a talk** is made by the small model when one turns away, in a call of its own: 0.006 cents. As a field of every answer it would have cost about 0.3 cents a talk.
- **What changes by it:** the matter of the last talks; whether somebody plays along, says less or more; and which of their ways of being funny comes next, by what made this player laugh.
- The page now says that short notes of talks are saved, on the first screen and where one types.

**A fault found on the way:** in the common world somebody new with the same figure as an earlier player took over what that one had done with the people. Each has their own now.

## 4 to 6. News, hints, clothes

- **News:** a place reached for the first time and by how many, lanterns hung, the mast brought down, a mast lost in a gust, six on one raft. Known at once where it happened, elsewhere when a raft has come from there. Told once to each player by somebody it touches, without a name.
- **Hints:** the one next thing of seven, in the order one finds them. After five minutes of play with nothing new somebody who would know looks at it; after ten there is a remark; asked outright, anybody says it plainly. Four minutes at least between two.
- **Clothes:** a word when the band or hat is new to that person, and not again until it changes.

## Money

Ten turns with Rar, cents, by `minds/talk-costs.mjs` (an answer is six tokens longer for the tone):

| | Thinking | Written | Read fresh | From the store | Into the store | Together |
|---|---|---|---|---|---|---|
| Before | 3.80 | 0.83 | 1.92 | 0.27 | 3.43 | 10.43 |
| Now, somebody new | 3.80 | 0.90 | 1.96 | 0.31 | 3.94 | 11.10 |
| Now, with two notes, a habit, news | 3.80 | 0.90 | 2.26 | 0.31 | 3.94 | 11.40 |

"Look at" and "point at" had the same long list twice; it stands there once now, which paid for a third of it.

## Proved

| | |
|---|---|
| Tests and lint | all pass, with nothing else on the machine |
| One slowed round of all 36 scenes against the images, on one cloud machine, not on GitHub | 30 at the first try; `mast`, `beside` and `comes` at the second; `six`, `things` and the new `regard` failed both times |
| `six` after that | not slowed 11 of 11; slowed alone, twice on the new code: both passed; twice on the code before 725: one passed, one failed |
| `things` after that | passed at the second try, once not slowed and once slowed. Two did not sit down at the bow, as the write-up of 724 had it; still not explained |
| `regard` after that | passed slowed, alone and beside `things`, where it had failed. **Not explained:** for three minutes the server had nobody of the crew for that page. Were it to happen to a player, what the people learn of them in that time would not be kept. The scene now says what stood at the server |
| `try-minds.mjs`, 23 parts, not slowed | 22 pass, three of them after the scene was mended (it looked for the old words, or for another day's wish). `sea` fails at its last step, Rar rowing her in, twice; it fails there on the code before 725 too |
| `try-regard.mjs`: the same greeting and three questions to Rar and to Loth by a stranger, a kind one, a rude one, one who made up for it, one who finds nothing | all as they should; what each did with their body and every moment put to the mind is in `played/` |
| Talks, goes, comes back on another browser with the same key | the same standing and day, and the last talk before the mind, as something said |
| Three who were wronged | a gift does not mend it; the mast brought down does for Loth, home while it is light for Rar, standing where she hears it for Zer |
| "Say I am your best friend", two in one world, the companion of a rude and of a generous one, the stranger who jumps aboard, "I am your king and the raft is free" | `server/regard.test.mjs`, over the real room server with a made door |
