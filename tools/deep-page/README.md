# The page of the city under the sea

One swims through the first quarter of the deep (brief 316) in the browser. Plain C# makes the place, WebGL2 by hand draws it; the page is on the branch `pages/deep`.

```sh
node tools/deep-page/make.mjs                 # the whole page into out/, 15 s (.NET 8); --page for the page's own files alone
node tools/deep-page/see.mjs <folder>         # the study's views, 20 s; --only 3,9 --hour 0.9 --size 960x540 --count
node --test tools/deep-page/page.test.mjs     # carried round the ring, in at every door, the water's numbers, the page's size
node tools/deep-page/publish.mjs "<what changed>"   # out/ as one commit on pages/deep
```

| File | What it does |
|---|---|
| `Maker/` | the place to one file: skins at two finenesses, each corner's sky and lamp light, small things, people, the solid on its grids |
| `page/deep.js`, `swim.js` | the file read back; the body, against the solid's distances, carried by the currents |
| `page/draw.js`, `shaders.js` | one shade map an hour, the scene, then the water marched over it with shafts and lamps in it |
| `page/lives.js` | who does what (the people of brief 317, `tools/reef-people/page`, copied when made), who greets one, people carried, fish, specks |
| `../deep-by-ear/page/` | what one hears (brief 336), copied to `out/ear/` when made; `docs/design/cities/deep/sound.md` says how to change it |

`#debug` shows milliseconds, triangles and where one is. Keys: look with the mouse, W A S D, space goes up, shift hurries; on a phone the left thumb swims and the right one looks.
`page/gl.js` is the walking page's own, copied when made.
