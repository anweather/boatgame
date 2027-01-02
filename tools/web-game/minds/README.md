# People with minds

What one of the game's own people does next, for the web game (briefs 651, 666 and 682). Plain modules that run in the page and on the server alike; no browser and no server in them. Why it is so: `docs/work/reviews/web-game/minds/` and `minds-second/` and `more-people/`.

| | |
|---|---|
| `places.json` | the places, an entry each: `reach` is `sails` (one can go there), `far leg` (by the list alone) or `told` (hearsay); `town` its key in the page, `does` what can be done there (`mast`, `line`, `cord`, `pole`, `fire`) |
| `people.json` | the eight who are played: `wants` in their order (a `kind` the game can see granted, a sign in `shows`, what they say of it), `topics` one can ask them about, `lines` for the rules, `labels` for the buttons; `called`, how else a player may name them; `words`, what one player can carry from one of them to another (`typed`: how it may be said in one's own way); and `overheard`, what two of them say to each other of what was done |
| `people/` | who they are, for a mind (brief 652): nine, of whom eight have a body here (not the crab woman) |
| `story.json` | the storyteller's days, by turns: what happened, who wants what today, who wants the opposite, what is missing |
| `world.js` | the three together, checked: a want the game cannot give stops it |
| `moment.js` | what a page may tell, and what is believed of it |
| `deeds.js` | what can be done now (`dealt`, `mayDo`), and the gate every answer passes |
| `scripted.js` | the rules: an answer for every moment, with no network |
| `hears.js` | a typed sentence taken apart into its thoughts, what kind a clever question is, and a word said in one's own way |
| `overheard.js` | which talk of two fits what has been done |
| `knock.js` | a knock-knock over its turns, begun by either: which part comes next, what is answered at once, what stands on the button |
| `today.js` | what a page saw of a player's day (fell in, lost the mast, six on one raft), and how a mind is told of it |
| `typed.js`, `typed.json`, `hears.mjs` | what kind of thing somebody typed (a joke, where am I, can you hear me, another tongue...), each with lines of everybody's in `people.json` (`lines.typed`); sixty sentences people type first; and what each gets for an answer: `node tools/web-game/minds/hears.mjs zer` |
| `steering/` | **every word put to a mind, as data:** `rules.md` (what holds for everybody) and `words.json` (all else by name, with a `version`); who somebody is stays in `people/<id>.json` |
| `steering.js` | how a slot (`{thing}`) is filled, and the check another set of words must pass: the same texts, the same slots, about the same length |
| `prompt.js` | puts the words together, and the shape of the answer; no sentence stands in it |
| `../site/page/hold.js` | the cord, the pole and the glass-blower's fire: tried alone, held by two, the mark after |
| `../site/page/overhears.js` | lets the two of a talk walk together and speak |
| `../site/page/keeping.js` | which page moves them when several play; the others show them (`tools/walk-sail/page/folk.js` packs what is told) |
| `regard.js` | what a player is to somebody: five stages out of deeds, the tone of typed words and whom they came with; what a deed is worth to whom (`takes` in `people.json`), what mends a wrong (`mends`), and what one sees of it (`mannersOf`) |
| `brings.js` | what one of them brings up unasked, one thing at most: a hint for who finds nothing (the list `Hints`, in the order one finds things), what one wears, news of the world (`touched` in `people.json`: what touches whom) |
| `notes.js` | the short note that stays of a talk: what may stand in it; how a player talks; which way of being funny made them laugh |
| `memory.js`, `tiers.js` | rows of who did what; how deep somebody thinks: `talkOf` says what kind of talk a moment is, the table `Goes` where that kind goes, `Depth` which model that is, its effort and its time |
| `errands.json` | the errands, all of it data: the tools (what each needs, changes, takes, and how it can fail), the spots of the village with the legs between them, what a tide may leave where, what there is to see, and the lines of the rules |
| `errand.js` | an errand worked out from the clock: where he is, what he does, when a step is over; whether a plan can be done; the plan by rules and another way when a step fails |
| `lies.js`, `outings.js` | what lies where and what was fetched, said from one place; the keeper of a world's one errand, for the server and for a page alone |
| `order.js` | which typed sentence is an errand, which is harm, which is neither; who may be sent |
| `planning.js`, `telling.js` | how a mind is asked for a plan and for another way; what is told when he is back, by rules and for a mind, and the check that its facts are so |
| `matters.json` | **what somebody has to tell, and when** (brief 727): Loth's and Zer's four each, with its door (`seen`, `felt`, `hidden`, `late`), its ways in, what it is, its written lines, and for a late one by whom it comes due; `left`, what they say of a silence and a walking off |
| `matters.js`, `matters.mjs` | which of them stand open for a player, the two that are dealt, what a mind is told of a closed one, what is kept; `node tools/web-game/minds/matters.mjs` prints what opens what and fails when one can never open |
| `matters.tried.json` | twenty-six typed tries to talk a door open, and ten everyday sentences for each word rule that it must let pass |
| `matter-asks.mjs` | twenty-four moments of the matters as they are put to a mind; `--hears <folder>` the gate's word on answers and what opened |
| `errand-asks.mjs` | twenty moments of errands as they are put to a mind; `--hears <folder>` the gate's word on answers, `--costs` what one errand costs |
| `answers.mjs`, `costs.mjs` | play the mind by hand; what an hour costs, counted from asked questions |
| `talk-costs.mjs` | what a talk of ten turns costs by that table, thinking ahead included |
| `asks.mjs` | forty moments as they are put to a mind, and after them those of who one is to them, hints, news and clothes, for trying the models; `--hears <folder>` says what the gate makes of their answers |
| `trial.mjs` | **before any change of words or model goes out:** the same moments under two sets of words or two models, the answers beside one another on one page, with the gate's word, cost and time of each |
| `evening-costs.mjs` | what one evening costs alone and for two, by tier, from the moments of an evening really played |

```
node --test tools/web-game/minds/*.test.mjs
node tools/web-game/site/strangers.mjs <folder> --alone --home --minds <folder>/minds    # and in another window:
node tools/web-game/minds/answers.mjs <folder>/minds
node tools/web-game/minds/costs.mjs <folder> [<folder>...]
node tools/web-game/minds/evening-costs.mjs <folder>/moments.json    # written by try-minds.mjs <folder> --part evening
```

**A new place:** an entry in `places.json`. Somebody can then want to go there, point at it and speak of it. For the page it needs a `town` that can be sailed to (`tools/walk-sail/page/ports.js`), and for a thing to do there a word in `does` and in `Works` (`world.js`), the
deed behind it in `hand.js`, and its spot in `spotOf` (`minds.js`).
**Whoever is asked something in words gets words:** an empty line to what was typed or chosen is refused at the gate (`silent`); a mind is asked once more, then the rules speak. What is typed breaks off a thought that is under way, goes to the large model when it is more than a greeting, which has seven to nine seconds to the first word (`Depth`); a greeting has six. A new kind of sentence is a row in `typed.js` and a line for each person.
**To change a word** change it in `steering/` and give `version` a new name; the tests say what is missing. A server told of a folder (`MINDS_WORDS`) takes the words that lie there instead, looks each minute, and keeps its own when they do not pass (`../server/steering.mjs`); `/minds` says which version it has, from where, and how each did with each model.
**What somebody keeps to themselves** (`never.of`) is put to no mind; only `never.see` is, and that there is something. `never.words` are the words the tests look for in every asked moment. What a player has found out goes in by `found` (`if` it is so).
**Small true things** (`small`, each with a key) are good once for each player; `uses` in the answer, or its words (`says`), tell which was spent.
**Nothing funny is written beforehand.** What a mind is told is what makes a line good (`steering/rules.md`), how this person is funny (`funny` in `people/<id>.json`: `kinds`, each with how it works for them, and `asked`, how they take being asked for a joke), and what the player did today. No sample joke stands in any of it: a sample is told again. The lines in `lines.typed` are for when no mind answers.
**Which talk goes where** is one line in `Goes` (`tiers.js`): `own` is the person's own depth (the small model for most), `deep` and `deeper` are the large one with thinking. `middle` stands in for those when they are late or dear; as the day, or what a party or a person may spend, runs low, all of it goes to `middle` first and then back to `own`.
**What is said while a mind thinks:** `thinks` in `people.json` (two things their hands do, the first at once, the second after two seconds) and `lines.waits` (words that fit whatever comes: no yes, no no).
**A new thing seen of the day** is a row in `Told` in `today.js` (`odd`, how strange it is; `of`, whether it names a place or a person) and a `saw(...)` in the page's `minds.js`. Only what the game itself saw, never what was typed. `says` tells by which words a line has spoken of it: once two people have, it is used up, for a fact that everybody brings up is soon no fun (the trial of 1 January).
**A new person:** an entry in `people.json` with a villager's number `n` in the town's `facts.who`, their file in `people/`, a line for every kind in `lines.typed`, `lines.knock`, `lines.waits`, `thinks` and a `funny` in their file, and a place to stand in `Spots` (`minds.js`); one the town does not have is made: `town` and `look` in the entry, and `Made` in `minds.js` with a height of its own where they stand on planks (the ground under a pier is the sea's). A new deed is code: `deeds.js`, then whoever's body does it.
**A line that is not always so** says when: `{ "if": "lit", "say": "..." }`, `not` likewise; `factsOf` in `scripted.js` lists what can be asked (`did light`, `knows zers`, `at caps`, `night`, `friend`...). A line about a lantern or the mast that is not so is refused at the gate (`untrue`), whoever wrote it.
**A word to carry:** an entry in `words` (`to`, `button`, `is`, the want it `grants`), and `learns` at the topic or the want of whoever tells it.
**What is typed** goes by weight (`weighs`, `Matters` in `scripted.js`): an offer of help before a question, a question before praise, thanks and a name. `clever` in the lines holds each one's answers by the kind of question (`me`, `think`, `when`, `where`, `how`, `why`, `which`, `yes`, `fear`, `love`, `what`); `next` is always what they want.
**A new tool for an errand** is an entry in `tools` (`errands.json`), its doing in `Doings` (`errand.js`) where it changes or finds something, its rule in `wrongWith` (and in `filled`, if one must stand somewhere for it), a line in `fails` of `steering/words.json` (`errand.facts`) for each way it can fail, and a gesture in `Hands`. A new spot is an entry in `spots` with a leg in `ways`, its name in `says`, half of the way to it in `half` and who sees it in `eyes`; the test walks every leg with the page's own body. A new want of somebody at home needs its words in `means`, or the gate knows only its name. A new line of the rules' tellings needs a claim in `errand-plans.test.mjs`, which says when it is true. Nobody but who has `errands` in `people.json` is sent, and only in the village of `place`.
**A new matter** is an entry in `matters.json`: two `ways` at least, each a list of facts (`been caps`, `been away`, `did loth cord`, `gave loth driftwood`, `sat zer`, `known zer`, `silent zer`, `off zer`, `opened yes`, `fell in`, `with friend`, `hour evening`), `how` it was earned (for a mind) and a `button` (for the rules). `says` are the words by which a line gives it away: a mind that says them of a closed one is refused. `hears` are the words that ask for it, for the rules alone. Both need ten everyday sentences in `matters.tried.json`. `about`, `near`, `sort`, `sign` and the buttons may not match `says`. A new fact goes into `factsIn` and into `gainedFrom`, or the print calls it never so. Nobody but the game opens one: `uses` in an answer says only which was meant.
**A talk to overhear:** an entry in `overheard` (`place`, `two`, who `goes` over, `if` it is so, `say` with 0 or 1 for the speaker); `beside` is any villager near the glass-blower.
