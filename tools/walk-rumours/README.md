# The three rumours, a page of its own

Three moments to be played, about the peak, the hollow and the deep: `docs/design/studies/three-rumours/README.md`. Made page: branch `pages/rumours`.

```sh
node tools/walk-rumours/make.mjs                 # the page into out/, seconds; home comes from pages/walk (--files: the same, people left alone; --peak: the mountain told again, .NET 8)
node tools/walk-rumours/see.mjs <folder>         # the pictures of views.txt, 40 s (--only 2-mouth,3; --add "name place second eye look fov")
node tools/walk-rumours/play.mjs <folder>        # plays them by the page's keys, two friends too (--only dawn,climb,noon,night,friends)
node --test tools/walk-rumours/rumours.test.mjs
node tools/walk-page/publish.mjs "<what changed>" --page rumours
```

`rumours.json` holds each moment: its hours, who says what when, where things lie. `page/rumour.js` is its clock; `peak.js`, `hollow.js`, `deep.js` what is drawn, `deck.js` the raft, `shapes.js` corners by hand.
A place whose facts say `rumour` gets it from `walk-page/page/main.js`; no other place fetches any of it. The raft and sea are `walk-sail/page`'s, their lantern, lamps and cave compiled in only here.
