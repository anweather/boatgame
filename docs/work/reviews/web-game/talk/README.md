# Talk that is quick and good, made up on the spot (brief 724)

**Nothing funny is written beforehand any more.** The jokes written by hand (723) are out. What a mind is told is new: what makes a line good, how this very person is funny, and what it saw of this player today.
What counts goes to the large model, which thinks first. The wait for it is hidden: the answer under the thumb is thought out ahead, a line is said as it comes, and till then the body thinks.

![He thinks; his line has come; the name of a knock-knock; its end](talk.jpg)

## What is not right, worst first

1. **It costs some 70 times what it did, and the large model will run out every evening.** A talk of ten turns with Rar was 0.18 cents and is now about 13 (Zer: 3.1 and 16). With the limits as they are, one player has some three to four such talks a day before the middle model takes over, and all players together some 23. Nobody sees it on the page; the talk gets plainer. The table below says what to change. The numbers rest on a guess of how long the large model thinks (350 and 900 tokens); `/minds` shows what was really spent.
2. **No real model was asked and none could be timed:** there is no key here. Everything about seconds below is from a door that was told to be slow. How long the large one really takes to its first word stands in `/minds` after the first ten talks of each kind.
3. **Whether it is funny was judged by reading,** the curator's trial of the first forty and my thirteen by hand. The words changed after that trial (the six points below), and nobody has put the new forty to a model yet.
4. **Nobody grins.** The faces have no such thing. They turn, and do two things with their hands, from the movements that are there: nod, clap the knee, hands on the hips, hand to the chin, shade the eyes.
5. **With no mind to answer, the old lines speak,** and those are written: three short jokes each, as before 723. I put them back as they were. If the user wants none at all, they have to become "nothing comes to me just now".
6. **Whether a line has used a thing of the day is told by its words** ("fell", "wet", "mast") and by what the mind says of it. "The wood is wet" counts as well, so a thing can wear out too early. If a line hints at it in quite other words and the mind does not say so, it lasts one person longer.
7. **What a friend beside you sees:** the whole line once it is whole, not sentence by sentence, and not the "Wait, wait." before it.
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

## Who thinks about what

One table, `Goes` in `tools/web-game/minds/tiers.js`; a change is one line.

| Talk | Goes to | Till the first word at most |
|---|---|---|
| the first greeting, anything typed that is more than a greeting, a wish granted, a gift | the large one, effort low | 7 s |
| a joke, a pun, a story, a knock-knock | the large one, effort medium | 9 s |
| "hi", "thanks", "ok", what the buttons say, what somebody says by the way | the person's own: small, for Zer and Loth the middle one | 2.4 to 6 s |

After 2.5 seconds with no word the middle one is asked too, to be safe. At the limit its line is said.

**Checks that wait for the whole line:** whether it is silent, too long (then it ends after a sentence that stands alone), and what is done with it. **Checks before the first sentence is said:** words nobody here says, lanterns and masts that are not there, a line said before. A first sentence that only opens ("Why did the net go home?") waits for the rest. If the rest will not do, the first sentence is the line.

## What the player sees, the door being slow

Milliseconds after the typed sentence, on a hidden phone. The whole rows are in `slow.json` when `try-talk.mjs --part slow` is run.

| | 1 second | 4 seconds | 9 seconds |
|---|---|---|---|
| he turns to one and claps his knee | 107 | at once | 100 |
| hand to the chin | | 2112 | 2100 |
| a word of his own | none | 2212 "Wait, wait." | 2219 "Oh! Hold on.", 5719 "Let me. Let me." |
| the first word of his line | 1607 | 4612 | 7318, the middle one's |
| the first sentence stands | 3007 | 7012 | 10300 |

From then on a word comes every quarter of a second, as he speaks. The second sentence joins the first in the air; nothing goes.
**A tap that finds its answer ready:** 212 ms to the first word. **A greeting thought out while walking up:** 11 ms till it is there.
**A knock-knock:** he knocks at once, "Who's there?" stands on the button; the name and its end are made in one thought, so the end is there when "Mast who?" is tapped or typed. Begun by the player it goes as well: "Who's there?", "Lettuce who?" at once, and then a mind hears the end.

## Money

Ten turns with Rar: he is walked up to, "hi", "this raft is garbage", a tap, "tell me a joke", "haha and then what happened", a tap, his wish granted, a long rambling one, a tap. Counted by `minds/talk-costs.mjs` from the very words and `prices.json`.

| | Before | Now | Of it ahead | Of it to be safe |
|---|---|---|---|---|
| Rar | 0.18 c | 12.9 c | 0.2 c | 2.5 c |
| Zer | 3.1 c | 15.7 c | | |

**If it is too dear,** in the order I would do it: ask the middle one only when the large one is late (`Spare` in `server/minds.mjs`; 2.5 c); the wish granted back to the small one (1.3 c); typed talk to the middle one and only jokes and the first greeting to the large one (about 4 c).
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

The three slowed rounds of all the played scenes are running; what they say comes here.
