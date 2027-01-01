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
| `jokes.js` | who asks for a joke, which of somebody's own `jokes` comes next, and what stands under it |
| `typed.js`, `typed.json`, `hears.mjs` | what kind of thing somebody typed (a joke, where am I, can you hear me, another tongue...), each with lines of everybody's in `people.json` (`lines.typed`); sixty sentences people type first; and what each gets for an answer: `node tools/web-game/minds/hears.mjs zer` |
| `prompt.js` | the words put to a mind, and the shape of its answer |
| `../site/page/hold.js` | the cord, the pole and the glass-blower's fire: tried alone, held by two, the mark after |
| `../site/page/overhears.js` | lets the two of a talk walk together and speak |
| `../site/page/keeping.js` | which page moves them when several play; the others show them (`tools/walk-sail/page/folk.js` packs what is told) |
| `memory.js`, `tiers.js` | rows of who did what; how deep somebody thinks |
| `answers.mjs`, `costs.mjs` | play the mind by hand; what an hour costs, counted from asked questions |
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
**Whoever is asked something in words gets words:** an empty line to what was typed or chosen is refused at the gate (`silent`); a mind is asked once more, then the rules speak. What is typed breaks off a thought that is under way, has six seconds and thinks as the crew does (`tierOf`, `typed`). A new kind of sentence is a row in `typed.js` and a line for each person.
**A joke** is a row in somebody's `jokes` in `people.json`, told word for word with no mind asked: `id` (never used again for another, for a player's page keeps the ids of those told), `about` (words of `Themes` in `jokes.js`), `say` (30 words at most, the surprise in the last of them), `turn` (one sentence: what one expects and what comes; a mind reads it when the player says "I don't get it") and `reply` (what a player may say to it, the first thing by the thumb). `jokeleads` are what they say first when they have none on what was asked, and when those are all told. How one is judged: `docs/work/reviews/web-game/jokes/README.md`.
**A new person:** an entry in `people.json` with a villager's number `n` in the town's `facts.who`, their file in `people/`, a line for every kind in `lines.typed`, eight `jokes`, and a place to stand in `Spots` (`minds.js`); one the town does not have is made: `town` and `look` in the entry, and `Made` in `minds.js` with a height of its own where they stand on planks (the ground under a pier is the sea's). A new deed is code: `deeds.js`, then whoever's body does it.
**A line that is not always so** says when: `{ "if": "lit", "say": "..." }`, `not` likewise; `factsOf` in `scripted.js` lists what can be asked (`did light`, `knows zers`, `at caps`, `night`, `friend`...). A line about a lantern or the mast that is not so is refused at the gate (`untrue`), whoever wrote it.
**A word to carry:** an entry in `words` (`to`, `button`, `is`, the want it `grants`), and `learns` at the topic or the want of whoever tells it.
**What is typed** goes by weight (`weighs`, `Matters` in `scripted.js`): an offer of help before a question, a question before praise, thanks and a name. `clever` in the lines holds each one's answers by the kind of question (`me`, `think`, `when`, `where`, `how`, `why`, `which`, `yes`, `fear`, `love`, `what`); `next` is always what they want.
**A talk to overhear:** an entry in `overheard` (`place`, `two`, who `goes` over, `if` it is so, `say` with 0 or 1 for the speaker); `beside` is any villager near the glass-blower.
