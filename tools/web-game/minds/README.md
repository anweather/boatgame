# People with minds

What one of the game's own people does next, for the web game (briefs 651 and 666). Plain modules that run in the page and on the server alike; no browser and no server in them. Why it is so: `docs/work/reviews/web-game/minds/` and `minds-second/`.

| | |
|---|---|
| `places.json` | the places, an entry each: `reach` is `sails` (one can go there), `far leg` (by the list alone) or `told` (hearsay); `town` its key in the page, `does` what can be done there (`mast`, `line`) |
| `people.json` | the five who are played: `wants` in their order (a `kind` the game can see granted, a sign in `shows`, what they say of it), `topics` one can ask them about, `lines` for the rules, `labels` for the buttons; and `words`, what one player can carry from one of them to another |
| `people/` | who they are, for a mind (brief 652): eight, of whom five have a body here |
| `story.json` | the storyteller's days, by turns: what happened, who wants what today, who wants the opposite, what is missing |
| `world.js` | the three together, checked: a want the game cannot give stops it |
| `moment.js` | what a page may tell, and what is believed of it |
| `deeds.js` | what can be done now (`dealt`, `mayDo`), and the gate every answer passes |
| `scripted.js` | the rules: an answer for every moment, with no network |
| `prompt.js` | the words put to a mind, and the shape of its answer |
| `../site/page/keeping.js` | which page moves them when several play; the others show them (`tools/walk-sail/page/folk.js` packs what is told) |
| `memory.js`, `tiers.js` | rows of who did what; how deep somebody thinks |
| `answers.mjs`, `costs.mjs` | play the mind by hand; what an hour costs, counted from asked questions |

```
node --test tools/web-game/minds/*.test.mjs
node tools/web-game/site/strangers.mjs <folder> --alone --home --minds <folder>/minds    # and in another window:
node tools/web-game/minds/answers.mjs <folder>/minds
node tools/web-game/minds/costs.mjs <folder> [<folder>...]
```

**A new place:** an entry in `places.json`. Somebody can then want to go there, point at it and speak of it. For the page it needs a `town` that can be sailed to (`tools/walk-sail/page/ports.js`), and for a thing to do there a word in `does` and in `Works` (`world.js`), the
deed behind it in `hand.js`, and its spot in `spotOf` (`minds.js`).
**A new person:** an entry in `people.json` with a villager's number `n` in the town's `facts.who`, their file in `people/`, and a place to stand in `Spots` (`minds.js`). A new deed is code: `deeds.js`, then whoever's body does it.
**A line that is not always so** says when: `{ "if": "lit", "say": "..." }`, `not` likewise; `factsOf` in `scripted.js` lists what can be asked (`did light`, `knows zers`, `at caps`, `night`, `friend`...). A line about a lantern or the mast that is not so is refused at the gate (`untrue`), whoever wrote it.
**A word to carry:** an entry in `words` (`to`, `button`, `is`, the want it `grants`), and `learns` at the topic or the want of whoever tells it.
