# Walk in a town in the browser

A page of the game's towns that anybody can walk in, on a computer or a phone, with no Unity and no build. Made from the same
plain code as the kit bench's pictures (`tools/kit-bench/`), lit by the bench's own sums, so a place can be judged by walking in it
the minute it is drawn. The made page is on the branch `pages/walk`, one commit, never merged.

## Use

```sh
node tools/walk-page/make.mjs --build                      # every place in places.json, into out/ (needs .NET 8)
node tools/walk-page/make.mjs --only cap-landing --again   # one place, made anew, about 20 s
node tools/walk-page/look.mjs cap-landing out-folder --only market-dusk,landing-low   # beside the study's kept pictures
node tools/walk-page/rooms.mjs cap-landing out-folder 0.5 0,12                          # inside its rooms (0 noon, 0.5 low sun, 1 dusk)
node tools/walk-page/route.mjs cap-landing homes           # can a body walk to every room?
node --test tools/walk-page/walk.test.mjs                  # the walks held (left out where the page is not made)
node tools/walk-page/publish.mjs "what changed"            # out/ on to pages/walk, by force, that branch only
```

An address ending in `#debug` shows frames a second, triangles, draws, what was sent and how long until one could walk;
`#cap-landing` opens that place at once.

## A new place's page

1. Its line in the list of places (`PlaceList`) and its study's `views.json` with lights, as the kit bench needs them.
2. An entry in `places.json`: key, name, one line on who lives there, where to begin, which way to look, its `views` and `picture`.
3. `make.mjs --only <key>`, `look.mjs`, then `made.thin` up or down until it is under 8 MB and looks right; its picture goes in `pictures/<key>.jpg`.

## What is what

| File | What it does |
|---|---|
| `Maker/` | plain C#: a place's shapes thinned to three levels (`Thinner`), its ground, lamps, rooms, people and trees, packed (`Packed`) |
| `make.mjs` | runs the maker, adds the lights and looks, gzips, writes base64 `.json` files of under 1 MB |
| `page/town.js` | reads a town back; lays a square of it into corners as one comes near |
| `page/draw.js`, `shaders.js`, `light.js`, `gl.js` | the drawing, WebGL2 by hand; the lamps' light is laid once into a box of air |
| `page/body.js` | the body that walks, against the triangles that are drawn |

`made` in `places.json`: `thin` (how far a surface may move, times the usual), `small` (more for low things), `rooms`, `folk` (more or less for
those), `wood` (metres out to which trees are sent). `boxes` lays plain blocks where a town's own steps are missing: `look,x,y,z,wide,high,deep`.
