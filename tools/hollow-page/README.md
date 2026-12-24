# The hollow's page

The town in the cave (`docs/design/cities/hollow/`), to walk in with a browser: a page of its own, with only this place in it. On the branch `pages/hollow`, one commit.

```sh
node tools/hollow-page/make.mjs                 # wears the rock, builds the town, lays the light: about 5 minutes, into out/ (needs .NET 8)
node tools/hollow-page/make.mjs --quick         # coarse rock, one bounce: 2 minutes, for a round of pictures
node tools/hollow-page/make.mjs --dark          # no light at all: 25 s, for walk.test.mjs
node tools/hollow-page/make.mjs --page          # the page's own files alone, after a change in page/
node tools/hollow-page/see.mjs <folder> [--only 1,4,13] [--sheet all.jpg]    # the pictures of views.json
node --test tools/hollow-page/walk.test.mjs     # a body walks every way, door, ladder and hung bridge
node tools/hollow-page/open.mjs [folder]        # opens it as a visitor does, computer and phone: every error
node tools/hollow-page/publish.mjs "what changed"                            # out/ on to pages/hollow, that branch only
```

## The chair (brief 350)

The same town with one thing to do in it: `docs/design/studies/350-the-chair/`. Its own page, on `pages/the-chair`.

```sh
node tools/hollow-page/make.mjs --chair          # the town of out/ with the chair in it, into out-chair/: 3 s (out/ must be made, or unpacked from pages/hollow)
node --test tools/hollow-page/chair.test.mjs     # its rule is the game's; it is carried from the quay to the wall on what is drawn
node tools/hollow-page/play.mjs serve 7001 --log moves.txt     # held open, to be played a move at a time ...
node tools/hollow-page/play.mjs 7001 1.png "walk 2" "hand"     # ... like this; each picture shows what is then on the screen
node tools/hollow-page/film.mjs moves.txt film.mp4             # the same game again, filmed
node tools/hollow-page/publish.mjs --chair "what changed"
```

`chair/` holds what is its own; `page/with.js` is the switch. Without `--chair` nothing of it is in the page, in its shaders neither. The rule is `LandPlan/Hollow/HollowChair.cs`, turned into `chair/rules-chair.js` by each `--chair`.

| File | What it does |
|---|---|
| `core/Islands/Hollow/HollowTown.cs`, `HollowHouse.cs`, `HollowThings.cs` | the town: what stands where, a house from its site, furniture. The game's file is made from the same (`unity/docs/hollow.md`), so what changes here changes there |
| `core/Islands/Hollow/HollowShapes.cs`, `Kit/HollowLook.cs` in the game | the plain shapes, cut fine enough to be lit at their corners; what they are made of |
| `Maker/Loose.cs` | what moves |
| `Maker/Bake.cs`, `Tree.cs` | the light laid into every corner |
| `page/hall.js`, `paints.js` | the drawing: the hall, the beam, the lake's mirror, the eye that opens to the dark |
| `page/life.js` | the people by the clock; the crowd that goes with the Light |
| `page/main.js` | walking, the day of ten minutes, the list of places |

The people, the body and the few helpers come from `tools/walk-page/` when the page is made. The clothes are the hollow's own (`tools/walk-page/people/hollow/`, brief 321).
`page/ears.js` is what is heard: `Maker/Echo.cs` asks the rock at seven places by the game's `CaveEcho` (brief 320), the clips are the town sounds the game has. No friends' room, and nobody speaks in words yet.
