# The page of the three ways to speak

The home village at evening with four ways to show what people say, for the user to choose from (`docs/research/looks/three-ways-to-speak/`). The town, the ground, the bodies and the drawing are the walk page's
(branch `pages/walk`); `page/` is laid over them. The made page is on `pages/three-ways-to-speak`.

```sh
node tools/three-ways-to-speak/make.mjs                     # into out/, about 6 MB (git fetch origin pages/walk first)
node --test tools/three-ways-to-speak/*.test.mjs            # the rules, and the made page driven by keys
node tools/three-ways-to-speak/count.mjs 20                 # lines a minute that each way shows
node tools/three-ways-to-speak/look.mjs <folder> a:4:Moralik:4:12.9:round=-60,night   # pictures; the options are at its top
dotnet run --project tools/three-ways-to-speak/Count -c Release                       # how often the game's own rules speak today
```

| `page/` | What it does |
|---|---|
| `lines.js` | who sits where, and what they say |
| `round.js` | the talks by the clock, who has noticed one, the raised hand and its answer |
| `ways.js` | what each way lets one read, from how far, how large |
| `drawn.js` | ways 2 to 4 drawn; way 1 is the walk page's own lettering, by the game's rules |
| `cast.js`, `voices.js` | the bodies and one's own hand; the murmur, the fire, the shore |

Looking exactly level (a tilt of 0) the walk page's ground tears near the eye; this page never looks exactly level (`NeverLevel` in `main.js`).
