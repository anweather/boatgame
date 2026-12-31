# People with minds

What one of the game's own people does next, for the web game (brief 651). Plain modules that run in the page and on the server alike; no browser and no server in them. Why it is so: `docs/work/reviews/web-game/minds/`.

| | |
|---|---|
| `places.json` | the places, an entry each: `reach` is `sails` (one can go there), `far leg` (by the list alone) or `told` (hearsay); `town` its key in the page, `does` what can be done there (`mast`, `line`) |
| `standins.json` | the people until 652's are joined: who they are (`sheet`, for the mind), `wants` in their order, `lines` for the rules, the topics a player can ask about (`offers`) |
| `story.json` | the storyteller's days, by turns: what happened, who wants what today, who wants the opposite, what is missing |
| `world.js` | the three together, checked: a want the game cannot give stops it |
| `moment.js` | what a page may tell, and what is believed of it |
| `deeds.js` | what can be done now (`dealt`, `mayDo`), and the gate every answer passes |
| `scripted.js` | the rules: an answer for every moment, with no network |
| `prompt.js` | the words put to a mind, and the shape of its answer |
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
**A new person:** an entry with a villager's number `n` in the town's `facts.who`. A new deed is code: `deeds.js`, then whoever's body does it.
