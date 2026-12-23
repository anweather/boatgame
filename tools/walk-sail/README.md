# Sailing on the page (experiment #1692)

A page of its own: from the cay to home on the core's raft and sea. The answer: `docs/research/experiments/1692-sail-on-the-page/README.md`.

```sh
git fetch origin pages/walk:refs/remotes/origin/pages/walk   # the two places come from there
node tools/walk-sail/make.mjs                    # all of it into out/ (needs .NET 8); --rules or --files for a part
node tools/walk-sail/serve.mjs                   # http://127.0.0.1:8160/ ; #debug shows its numbers
node tools/walk-sail/same.mjs 600                # the core's raft and the page's, how far apart (--ashore: among shoals)
node tools/walk-sail/cost.mjs                    # milliseconds a frame, slowed four times too
node tools/walk-sail/see.mjs <folder> --at 12,95,186 --look 24 --quick 20   # sails by script and takes pictures (--phone)
node tools/walk-sail/thumbs.mjs <folder>         # the first and last minute by touches alone
node tools/walk-sail/stranger.mjs <folder>       # a phone for somebody who cannot hold one
node --test tools/walk-sail/sail.test.mjs        # to the bit, the places, the hands
```

| | |
|---|---|
| `Rules/` | C# run by .NET and the page alike: `Afloat` (the core's boat, wind, ground, posts, painter), `SailSeen` (her cloth), `Aboard` (what the worker asks), `Trial` |
| `Told/`, `kept/` | .NET tells the crossing and the raft's faces; what it told, kept |
| `page/` | `worker.js` sails her; `sail.js` the page; `water.js`, `raft.js`, `farisle.js` draw; `hands.js`, `frames.js` sums; `heard.js` sounds |

Keys: W A S D, the mouse looks, click (or E) takes hold and lets go; then A D the oar, W S the sheet.
