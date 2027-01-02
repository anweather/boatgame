# Talk that is quick and good, made up on the spot (brief 724)

**Nothing funny is written beforehand any more.** The jokes written by hand (723) are out. What a mind is told is new: what makes a line good, how this very person is funny, and what it saw of this player today.
What counts goes to the large model, which thinks first. The wait for it is hidden: the answer under the thumb is thought out ahead, a line is said as it comes, and till then the body thinks.

![He thinks; his line has come; the name of a knock-knock; its end](talk.jpg)

## What is not right, worst first

1. **It costs some 60 times what it did, and the large model will run out on a good evening.** A talk of ten turns with Rar was 0.18 cents and is now about 10 (Zer: 3.1 and 13). With the limits as they are, one player has some three to five such talks a day before the middle model takes over, and all players together some 29. Nobody sees it on the page; the talk gets plainer. The numbers rest on a guess of how long the large model thinks (250 and 900 tokens); `/minds` shows what was really spent.
2. **No real model was asked and none could be timed:** there is no key here. Everything about seconds below is from a door that was told to be slow. How long the large one really takes to its first word stands in `/minds` after the first ten talks of each kind.
3. **Whether it is funny was judged by reading,** the curator's trial of the first forty and my thirteen by hand. The words changed after that trial (the six points below), and nobody has put the new forty to a model yet.
4. **Nobody grins.** The faces have no such thing. They turn, and do two things with their hands, from the movements that are there: nod, clap the knee, hands on the hips, hand to the chin, shade the eyes.
5. **The cap on thinking is hard.** At effort low some 600 tokens may be thought and 300 written. Whoever thinks longer is cut off with nothing said, and the middle one stands in; `/minds` counts it (`deep: thought too long`). If that is often, the cap is too low (`out` in `tiers.js`).
6. **Whether a line has used a thing of the day is told by its words** ("fell", "wet", "mast") and by what the mind says of it. "The wood is wet" counts as well, so a thing can wear out too early. If a line hints at it in quite other words and the mind does not say so, it lasts one person longer.
7. **A friend beside you does not see the "Wait, wait."** The line itself they read as it comes.
8. **A thought that is thrown away is paid for:** as far as it had come, counted on the dear side.

## What was done with the curator's six

| | |
|---|---|
| 1. The first greeting to the large one, while one walks up | Done: from 12 m, once one is a metre nearer to somebody in front. Thrown away when one turns off or goes back. The first greeting of each visit goes there, later ones to the small model |
| 2. The middle one stands in | Done: when the large one is late, refused or too dear, and when the purse runs low. The small one only when that fails too, or with a twelfth of the money left |
| 3. A worn fact | Done: once two people have said it, it is put to no mind any more, and nobody gets a thing they have said themselves. Three at most in a moment, half of what there is for each, and not the same half. One more fall is no news |
| 4. Puns and knock-knocks | The words now say how they are made: one sound, two meanings, both fit what is before the two; a knock-knock is built from its end, a plain sentence whose first word sounds like a name. A groan or a little pride may follow. Effort medium. Not tried on a model |
| 5. Longer is not better | 12 to 25 words stand in the rules, two sentences at most (30 words is the most the gate lets through) |
| 6. The thing to say back | It stands first among the three, is told to doubt, top or ask the one thing left open, and it is the one thought ahead |

## What was done with the second note

| | |
|---|---|
| 1. The middle one later | Done: 3 s before the limit (after 4 s, for a joke after 6), and only if not one word has come |
| 2. A wish granted | Goes to the middle one, and so does a gift. **It saves little:** the large one has the rules in its store by then, the middle one must first be given them (0.8 of its 1.05 cents). The second time within five minutes it is 0.3 |
| 3. What each part costs | In the table below. Thinking is the greatest part, so the words ask for three tries and the cap stands at 600. What is the same for everybody (rules, places, people) did stand first; for the large one it is now kept for an hour and not five minutes. That is dearer for one short talk (by 1 cent) and cheaper from the second within the hour on, and one store serves all players |
| 4. Words twice as fast | Done: an eighth of a second each, 18 words in 2.1 s. A tap anywhere shows the line whole. The voice hums quicker too |
| 5. The written jokes | Gone, and the written stories with them, which were the same kind of thing. With no mind: "None comes to me just now. I had one. It got wet." |
| 6. The friend beside | Done; it was small |

**A fault the slowed rounds found:** on a slow phone a line that had come after 1.2 s stood in the air only after 7. The lettering waited until the voice was worked out, and began again with each sentence. Now the words stand as soon as they are drawn and the voice joins them.

## Who thinks about what

One table, `Goes` in `tools/web-game/minds/tiers.js`; a change is one line.

| Talk | Goes to | Till the first word at most |
|---|---|---|
| the first greeting, anything typed that is more than a greeting | the large one, effort low | 7 s |
| a wish granted, a gift | the middle one | 5 s |
| a joke, a pun, a story, a knock-knock | the large one, effort medium | 9 s |
| "hi", "thanks", "ok", what the buttons say, what somebody says by the way | the person's own: small, for Zer and Loth the middle one | 2.4 to 6 s |

Three seconds before the limit, if no word has come, the middle one is asked too. At the limit its line is said.

**Checks that wait for the whole line:** whether it is silent, too long (then it ends after a sentence that stands alone), and what is done with it. **Checks before the first sentence is said:** words nobody here says, lanterns and masts that are not there, a line said before. A first sentence that only opens ("Why did the net go home?") waits for the rest. If the rest will not do, the first sentence is the line.

## What the player sees, the door being slow

Milliseconds after the typed sentence, on a hidden phone. The whole rows are in `slow.json` when `try-talk.mjs --part slow` is run.

| | 1 second | 4 seconds | 9 seconds |
|---|---|---|---|
| he turns to one and claps his knee | 125 | 121 | 113 |
| hand to the chin | | 2121 | 2113 |
| a word of his own | none | 2121 "Wait, wait." | 2113 "Oh! Hold on.", 5613 "Let me. Let me." |
| the first word of his line | 1401 | 4412 | 7212, the middle one's |
| the first sentence stands | 2207 | 5503 | 8300 |

A word comes each eighth of a second. The second sentence joins the first in the air; nothing goes.
**A tap that finds its answer ready:** 212 ms to the first word. **A greeting thought out while walking up:** 11 ms till it is there.
**A knock-knock:** he knocks at once, "Who's there?" stands on the button; the name and its end are made in one thought, so the end is there when "Mast who?" is tapped or typed. Begun by the player it goes as well: "Who's there?", "Lettuce who?" at once, and then a mind hears the end.

## Money

Ten turns with Rar: he is walked up to, "hi", "this raft is garbage", a tap, "tell me a joke", "haha and then what happened", a tap, his wish granted, a long rambling one, a tap. Counted by `minds/talk-costs.mjs` from the very words and `prices.json`.

Cents, with Rar. Before, the ten together were 0.18 (Zer 3.1).

| Turn | Model | Thinking | Written | Read fresh | From the store | Into the store | Together |
|---|---|---|---|---|---|---|---|
| walked up to | large | 0.50 | 0.15 | 0.28 | | 2.63 | 3.56 |
| "hi" | small | | | 0.01 | | | 0.02 |
| this raft is garbage | large | 0.50 | 0.15 | 0.32 | 0.07 | | 1.04 |
| tell me a joke | large | 1.80 | 0.15 | 0.39 | 0.07 | | 2.40 |
| haha and then what | large | 0.50 | 0.15 | 0.36 | 0.07 | | 1.08 |
| his wish granted | middle | | 0.07 | 0.18 | | 0.80 | 1.05 |
| a long ramble | large | 0.50 | 0.15 | 0.38 | 0.07 | | 1.10 |
| three taps, all ten thought ahead | small | | | | | | 0.20 |
| **Ten turns** | | **3.80** | **0.83** | **1.92** | **0.27** | **3.43** | **10.4** |

Zer: 13.4. If every large answer came so late that the middle one is asked too: 11.8 with Rar.
A second talk with him within the hour puts nothing into the large one's store for the rules: some 8 cents.

**If it is still too dear:** typed talk to the middle one, and only jokes and the first greeting to the large one, saves the most (about 1.5 cents a talk, and more when a store lasts).
The limits are as they were. What runs low first is a party's half dollar.

## Twelve played by hand, and one more

I answered these myself from the very words, mended what read flat in the words (the list of deeds was longer than the talk; the old lines taught shrugging; the day stood too far from the question), and let the gate read them. They are in `played/`.

| Asked | Answer | What it does |
|---|---|---|
| The pilot, after dark | You came in after dark, and straight. One had already begun to worry, politely, from up here. | Praise with an admission in it; he will not come nearer |
| Rar: this raft is garbage | She lost her mast and kept you. I have known better boats do it the other way round. | Takes the raft's side; one can fight it |
| Rar: are you any good at singing? | Niloth has to walk right down the beach to bear it, it moves her so. | Funny without knowing it |
| Zer: do you know any jokes? | Neth asked what I would do without him. Sleep, I said. That was forty years ago, and he still snores. | Dry, with a number; fond under it |
| Loth: Tell me a joke! | He sank, that is the end of it. Before that he built his own boat, and now the front will not fit on. | The end first, and she sees it |
| Niloth: I want a pun | Rar says there is a catch in his voice. It is the only one he has brought home this week. | One word, two meanings, both his |
| Rar: Who's there? | Mast. ... Mast you always come home without one? | A real sentence, and about this player |
| Kas: tell me a story | I saw a whale from up there, big as this beach. Well, a boat. Well, a coconut. But it looked at me, and one of us fell. | The correction gives him away |
| The pilot: that coat has never seen water | One has kept it beside the water for thirty years. Beside is the skill. You went in twice today, so they say. | Teased back with what was done |
| The glass-blower: my dog died | Then do not play. Sit here, the fire asks nothing of anybody. What was the dog called? | No joke; one real question |
| Loth: blorp fish banana seventeen | Seventeen what? If it is planks, I take them. If it is bananas, talk to Kas. | Nonsense taken at its word |
| Zer: hola, no hablo ingl&eacute;s | Hola. That one I know. For the rest use your hands, and I will say I understood it all along. | Meets it, and owns up |
| The glass-blower: a long ramble | An hour of rowing, and you tell it laughing. And the one who was yelling, are they dry by now? | Heard what stood in it |

## For the next trial

`asks/` holds the forty again with the words as they are now; 39 of them go to the large model, one ("hi") to the small. Put answers named alike in a folder, and `node tools/web-game/minds/asks.mjs --hears <folder>` says what the gate does with each.
Two of the forty are never put to a model in the game: whoever is rude and whoever asks "are you real" gets the fixed line, as before.

## Proved

All on one machine, slowed as GitHub's (`pipeline/slow.mjs`), against the images; not on GitHub itself and on no real phone.

| | |
|---|---|
| Tests and lint | all pass |
| The talk scenes (`slow`, `ahead`, `greets`, `friend`, `knock`), three rounds on the last build | all at the first try. The first word came 1.2 to 2.4 s after a sentence when the door took 1 s, 4.5 to 4.9 when it took 4 |
| One round of all 34 scenes on the last build | 31 at the first try, `slow` at the second; `things` and `friend` failed both times |
| `things` after that | twice more with the same build, both at the first try. In the round one of the six had not sat down at the bow; the talk has no part in that, but it is not explained |
| `friend` after that | the scene was at fault: the talk had ended by itself while the friend's phone was still loading, and then it asked for more steps than a slow phone shows. Mended, then three times at the first try |
| An earlier build, before the second note, two rounds | `slow` failed in both, which led to the lettering fault above. In the second round `six` failed twice, `ahead` twice, and `tied` and `things` needed a second try, on a machine that had grown much slower (phones not in after three minutes). `six` and `tied` passed at the first try in the last round |
| `try-minds.mjs`, all 23 parts, not slowed, the earlier build | 20 clean; `pilot`, `sea` and `jokes` failed once beside other work and passed when played again |

**To look at first when a run on GitHub is red:** `things` and `slow`.
