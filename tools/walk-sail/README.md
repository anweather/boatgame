# The crossing in the walking page (#1692)

From the cay to home and back on the core's raft and sea, alone or with friends aboard, inside the walking page. What was found:
`docs/research/experiments/1692-sail-on-the-page/together/README.md`.

```sh
git fetch origin pages/walk:refs/remotes/origin/pages/walk   # the towns come from there
node tools/walk-sail/make.mjs                    # the whole page into out/ (needs .NET 8); --rules or --files for a part
node tools/walk-sail/make.mjs --towns            # the same with the towns made here (tools/walk-page/out); then node tools/walk-page/publish.mjs "<what>" --sail
node tools/walk-sail/serve.mjs --two             # http://127.0.0.1:8160/ ; two windows are two friends (--bad: a bad line)
node tools/walk-sail/cross.mjs <folder>          # there and back by script, with pictures (--phone)
node tools/walk-sail/pair.mjs <folder>           # two browsers, one raft, a bad line: pictures from both sides, curves (--numbers, --fine)
node tools/walk-sail/two.mjs [curves.svg]        # the same in .NET alone, 8 s (--late, --lost, --stops, --swaps, --gone)
node tools/walk-sail/phone.mjs <folder>          # an upright phone by touches; how often the smoke is in sight
node tools/walk-sail/same.mjs 600                # .NET's raft and the page's, how far apart (--ashore: among shoals)
node tools/walk-sail/asked.mjs                   # how far she ends when the sea is asked less often
node tools/walk-sail/cost.mjs                    # milliseconds a frame, slowed four times too
node --test tools/walk-sail/*.test.mjs
```

| | |
|---|---|
| `Rules/` | C# run by .NET and the page alike: `Afloat` (boat, wind, ground, posts, painter), `Alike` (keeping two pages the same), `HerWord` (what is told of her), `Crew` (who has oar and rope), `Which` (which raft is one's own), `Deck` (feet, hands, water, looking past the sail), `Lull` (the wind that turns), `SailSeen`, `Aboard`; `Trial`, `TwoTrial` |
| `Told/`, `kept/` | .NET tells the crossing and the raft's faces; what it told, kept |
| `page/` | `voyage.js` joins it to the walk (`walk-page/page/main.js` asks for it at the cay, or when a raft is heard of at home); `mates.js` the others aboard; `worker.js` sails her; `water.js`, `raft.js`, `farisle.js` draw |

Keys: click (or E) takes hold and lets go; A D the oar, W S the sheet; C sits, F points.
