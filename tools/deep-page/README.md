# The page of the city under the sea

One is let down in a bell to the first quarter of the deep (briefs 316, 329 and 344) and swims through it in the browser. Plain C# makes the place, WebGL2 by hand draws it; the page is on the branch `pages/deep`.

```sh
node tools/deep-page/make.mjs                 # the whole page into out/, 15 s (.NET 8); --page for the page's own files alone
node tools/deep-page/see.mjs <folder>         # the study's views, 20 s; --only 3,9 --hour 0.9 --size 960x540 --count
node tools/deep-page/cost.mjs                 # triangles, draws and milliseconds at six views; --out another made page, to compare
node --test tools/deep-page/page.test.mjs     # the bell, carried round the ring, in at every door, what is told as hidden, the day, the page's size
node tools/deep-page/numbers.mjs               # after changing DeepWater.cs: the water's numbers for this page and the game's shaders
node tools/deep-page/rules.mjs                 # after changing DeepSolid, DeepSwim, DeepBreath or DeepRescue: the game's C# turned into page/rules.js
node tools/deep-page/skin.mjs                  # after changing how the people are painted: the game's shader of it
node tools/deep-page/folk.mjs <the-deep.folk>  # the page's cast and bodies, for the game
node tools/deep-page/publish.mjs "<what changed>"   # out/ as one commit on top of pages/deep
```

| File | What it does |
|---|---|
| `Maker/` | the place to one file: skins at two finenesses, each corner's sky and lamp light, small things, people, the solid on its grids; the diving bell (`DivingBell.cs`); what can be seen from where (`Sight.cs`); how far every place is from air, by water (`Airward.cs`) |
| `page/deep.js`, `swim.js` | the file read back; the body, against the solid's distances, carried by the currents |
| `page/draw.js`, `shaders.js` | what no rock hides, at three finenesses; a shade map laid anew in small shares as the sun goes on; the scene, then the water marched over it with shafts and lamps in it |
| `page/ride.js`, `hours.js` | the way down in the bell; the day: its names, the lamps' feeding, the herd's way |
| `page/breath.js`, `rescue.js` | one's breath, how long and by which signs it ends; who comes when it is gone, and the way to the nearest air |
| `page/says.json` | what those say who are placed by hand: the one who waits, the quarrel, the lesson |
| `page/lives.js` | who does what (the people of brief 317, `tools/reef-people/page`, copied when made), who greets one, people carried, fish, specks |
| `../deep-by-ear/page/` | what one hears (brief 336), copied to `out/ear/` when made; `docs/design/cities/deep/sound.md` says how to change it |

`#debug` shows milliseconds (the card's own too where the browser tells them), how far the page has eased itself, triangles and where one is. `#down` begins with the bell already down. Keys: look with the mouse, W A S D, space goes up, shift hurries; on a phone the left thumb swims and the right one looks.
`page/gl.js` and `undershaders.js` (the game's water, made by `tools/walk-page/under.mjs`) are the walking page's own, copied when made.
