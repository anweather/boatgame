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
node --test tools/walk-page/*.test.mjs                     # the walks, the friends and the people held (left out where the page is not made)
node tools/walk-page/trials.mjs folder                       # one's own body put through eleven trials by keys, by today's numbers and the felt ones; trials-film.mjs draws them
ONLY=cap-wood node --test tools/walk-page/opens.test.mjs   # opens every place (or those) as a phone does: no error, and within the budget (PAGE=tools/walk-sail/out: the whole page)
node tools/walk-page/standin/serve.mjs                     # the page with a stand-in room: two tabs of one browser are two friends (--slow: a bad line)
node tools/walk-page/together.mjs cap-landing out-folder   # films friends walking together, and says how far their feet slid (--rate, --lost)
node tools/walk-page/count.mjs cap-landing                 # what a phone draws and holds at the town's eyes
node tools/walk-page/birds.mjs cap-landing                 # hides its five carved birds anew, after its shapes have changed; then make.mjs
node tools/walk-page/folk.mjs <a clone with Scripts/People and People/Cities> --near <folder> [--only cap] [--shared]  # makes the people anew: each city's own, and the ten builds of every town; then talk.mjs, who.mjs
node tools/walk-page/meet.mjs cap-landing out-folder       # six people from 3 m, noon and dusk, in one sheet
node tools/walk-page/dress.mjs cap sheet.jpg [--face]      # a city's outfits alone, at their three levels
node tools/walk-page/publish.mjs "what changed"            # out/ on to pages/walk, by force, that branch only
```

An address ending in `#debug` shows frames a second, triangles, draws, what was sent and how long until one could walk;
`#cap-landing` opens that place at once.

## The web game's seven places

`node tools/walk-page/towns.mjs --stale` makes them anew whenever the game's code has changed since (three minutes on four cores; a second when nothing has), with what their people say; `web-game/site/make.mjs` asks for it each time. It keeps a print of the code in `out/towns.json`, and
`web-game/site/fresh.test.mjs` fails when a place is older than the code. The rest of `places.json` still comes made, from `pages/walk`.

## What people say, and how near they come

The rules are in `docs/design/adr/0050-words-belong-to-the-world.md`. The game's own files have the sums (`docs/work/one-set-of-rules.md`; size, rows, the place beside the head, the
glow's darkness), `page/letters.js` draws by them over the finished picture, `page/cloth.js` is the song's cloth at the Evening Door, and
`page/moments.js` is the one place that says which moments are on a cloth. Each people's letters are `page/letters-<people>.json`, made by
`tools/words/letters.py`. How near people come and how one slides round them is the game's too (`page/manners.js` hands it over).

```sh
node tools/walk-page/talks.mjs                                   # 400 talks as sums, 20 s: what is hidden, covered, cut off (--before: as it was)
node tools/walk-page/arm.mjs                                     # 2,000 ways of coming up to people, 80 s: the nearest face, who stood stuck
node tools/walk-page/said.mjs fjord-town folder near:29:1.5:0:0  # somebody saying their first line, from 1.5 m, at noon; and the light measured in the picture
```

## A place over the clouds

`"aloft"` in a place's C# (`MadePlace.aloft`; the crown of the peak) has `page/crown.js` draw the sea of cloud, the evening's pour, water that mirrors and whatever stirs (`MadePlace.stirs`), and a fall end where
one last stood. `node --test tools/walk-page/crown.test.mjs` walks all of it. `node tools/walk-page/alone.mjs <key> <out> <new folder> --push pages/<name> "..."` makes a page of one place.

## Friends

The page asks `window.claude.use('room')` for the live room an artifact is offered (the capability `room`, `{}`, declared on the server) and is
whole without it. Each town is a room of its own; each page says where its own body is (presence only, no topics), and what arrives is believed
only if it is finite, inside the town and one of the known words (`page/friends.js`, `believed`). The lobby holds which town each is in, so that
the first page can say where somebody walks. No names travel.

## What is sent and drawn

At 10 Mbit/s the first step comes after 2.4 to 4.8 s (four towns measured): the shapes round the start and every far shape first, the people next,
the rest of the near shapes last (`later-*.json`). A phone is held to a budget of triangles, the nearest first (`page/draw.js`, `picks`). The voyage's five places,
counted at 390 x 844: the cay at most 86,000 triangles and 44 draws, home 192,000 and 91, the landfall 158,000 and 88, the ship 202,000 and 88, the
Door 216,000 and 88, under 26 MB each; the other towns were last counted on 90 eyes, 87 of them under 250,000 triangles, all under 111 draws. How fast that runs on a real phone is not known: open the page at `#speed` on one.

## Whose clothes

`people/` holds the ten builds everybody shares, with what they can be seen doing; `people/<city>/` a city's own seven or eight outfits (#149's
wardrobes), under 1.15 MB, sent after one can walk. An outfit has no moves of its own: it moves as the build nearest to it. The near figures come from
that study's `city_game.py near <folder> <cities>` (Python 3.13, `pip install bpy numpy scipy pillow`; first `python3 ../../second/making/fetch.py`), about 40 s a city, and are not kept.
`folk.mjs <this repo> --shared` makes the ten builds again, with `--near <folder> --only home,cap,cone,salt` the outfits too; `heads.test.mjs` fails when the game's people have changed since, and when a head has a bald spot nobody chose. Hair is told as it
grows, with how far it is pressed under a hat; whoever has no hat on keeps it. `page/nights.js` gives each
town's lamps their colour after dusk.

**The peak's and the hollow's people** (`docs/design/studies/321-two-peoples/`) need one word: `"folk": "peak"` or `"folk": "hollow"` in the place's entry, then
`make.mjs --only <key>` and `talk.mjs`. A place with no entry of its own in `Talk/words.json` speaks as the people it wears; `came` there is what the first grown person waved at in the
first four minutes says to somebody who has just come. A colour of exactly 255, 214, 120 on an outfit is a flame and burns by itself (`personBurning`, a program of its own, made only
where somebody wears one).

The ships, the giant, the cliffs and the fjord town once came from `chore/walked-three`; they are made from this branch now, as every other town is.
`walked-three.patch` is what that needed before, kept until the curator says otherwise.

## Seen from some way off

A shape has three levels. The two for far off cannot send each board, slate and leaf, and leaving them out took the walls off a board house 20 m
away and the crown off a tree. `Maker/Panels.cs` finds the planes the strips lie in and sends each as a few flat panels, windows left open; of
leaves one in five (in fourteen, farther) is kept and grown. It costs fewer triangles than the boards that used to be kept.

## Its paint

Six towns, the ships and home are painted, not built (`docs/design/studies/city-from-ground/painted/`). With `"paint": 1` in `made`, `Maker/Paint.cs`
lays every recipe that has a painted skin by the kit's own thinner (`KitThin`), which carries each corner's place on its painting; the page keeps it
through `Packed`, `town.js` and the vertex (`place`, 16 bytes a corner). The town's paintings lie on one picture, `out/<key>/paint.webp`, 1,040 dots
wide and under 245 KB (`paint.py`; Pillow), fetched after the first step; until it comes a painted look is its painting's mean. `shaders.js`, `paintOn`:
the picture's smaller steps go down to an eighth, past that the paint fades into the mean, so nothing glitters; a dark joint takes less sky, lamp and shine.

| In `places.json` | What it does |
|---|---|
| `made.seen` | 1: colours as the game draws them (a plank shows its texture's dark corner); 0: as they are said to be, as this page had them |
| `made.nearer`, `made.plainer` | how much looser the near and the middle level are laid, times the usual |
| `made.second` | past how many metres from the start the middle level too comes only after the first step (100) |
| `borrows` | a look with no painting of its own (`a pattern of its name`) borrows one: `painting,metres across,metres up,how much[,walls][,along]`; its colour stays; `along` lays one painted board on each face, along its longer side |
| `grains` | looks that get the rock's grain and cracks (a pattern of names) |
| `lampsCast` | lamps wider than `over` metres light as far as `wide` metres, `cast` times as strong; their halos stay |
| `softens` | how much of a town's own painting is taken back towards its mean |

The body meets the near level as it is drawn, with the recipes' hand rails, and what gives way (leaves, cloth, nets) left out. The towns' own footing
(`TownFooting`) was tried and put aside: it may lie 6 cm off, and this page's body then reached 7 of the giant's 38 rooms, not 35.

```sh
node tools/walk-page/beside.mjs stilt-quarter sheet.jpg <the page as it was> "lane:197,3.1,175.9:189,2.2,179:0" [--phone]   # before beside after
```

## Between the towns: the strange islands, and home's hill

Four places nobody lives in, planted by the game's own code from branches not merged yet. A teller reads that branch's code and writes plain
files; the maker lays the ground, rocks and things from them, and the plants go straight to the page.

```sh
dotnet build tools/walk-page/Isle -c Release -p:Isles=<a clone of feature/202-ashore-strange> -o <bin>
node tools/walk-page/isle.mjs <bin>/isletold.dll ash-garden        # or cap-wood, whale-bones: the seed and the box are `isle` in places.json
dotnet build tools/walk-page/Hill -c Release -p:Isles=<a clone of feature/202-home-planted> -o <bin>
dotnet <bin>/hilltold.dll <build>/home-hill-told 872,650,1310,990
node tools/walk-page/make.mjs --only ash-garden --again
dotnet build tools/walk-page/IslesHeard -c Release -p:Isles=<the first clone> -o <bin> && dotnet <bin>/islesheard.dll <wavs>   # the game's own sound recipes
node tools/walk-page/hear.mjs <wavs> ash-garden                    # what is heard where: heard/<key>.json
```

| `page/` | What it does | in `places.json` |
|---|---|---|
| `flora.js` | the plants, each kind drawn at once wherever it stands, at three levels, held to a phone's budget | `glows`, `through` |
| `heat.js` | the air that shakes over hot ground, and steam | `heats`, `steams` |
| `snails.js` | snails on the caps they eat, their trails, their eyes drawn in when one comes near | `snails` |
| `motes.js` | spores by day, fireflies by night | `motes` |
| `whale.js` | the living whale offshore, by the clock; the strings between two ribs, which sound in the wind | `whale`, `strings` |
| `terns.js` | the Cay's terns put up from their nests, by the game's own rule | |

`things` are what somebody left there (`Maker/IsleThings.cs`), `stroll` and `long` the walk the tests take, `canopies` the shade under great caps.
`joins` ties two places by walking: near `at` in one, one goes on at `eye` in the other, the hour with one (home and its hill).

## Whose words and faces

`theirs.mjs <a clone of feature/their-own-words>` writes `Talk/theirs.json` (home, the landfall) and `Talk/cities.json` (the nine cities' `says.txt`,
a fair day's lines); `talk.mjs` lays the second beside `Talk/words.json`. The fjord town has no voice in the compendium: its own is `speaks` in
`Talk/words.json` (they tell you what to do, kindly, and food comes first), with its streets, as no plan of it is on this branch. Home's and the
landfall's faces are set by hand in `cast/who.json`; everybody else's is their own by their number (`page/life.js`). `cloths` gives a place's people
other cloth than the outfit's own: the fjord town wears the chalk city's wool in its own dyes.

## The voyage: the isle, the ship and the bay

The first page is the voyage: `places.json` is in the order one would reach the places, each with a `tale` and how one gets there (`leg`).
It begins on the starting cay, where one wakes on one's back (`wakes` in `places.json`; any step gets one up) and nobody lives (`nobody`).
A place's people can be set by hand in `cast/<key>.json` (where, at what, a way to walk, a rope to hold; `castOf` in `ways.mjs` says what
stands in something), each with lines of their own by number under `own` in `Talk/words.json`.

- `near-village` is the near isle's own made village; home on the horizon (`Vista`) and the surf are `page/afar.js`.
- `greylag` is the home village with the ship at anchor (`Maker/Ship.cs`): she can be climbed (`ladders`, `Ladder` in `page/body.js`), and the sea is
  kept out of her hull (`dry`).
- `evening-door` is made from `feature/1660-the-door-in-rock` until it is merged. With that branch checked out at `<door>` and its `rock.bin` made
  (its study's README, nine minutes) in `<rock>`: `dotnet build tools/walk-page/Door -c Release -p:Door=<door> -o <bin>`, then
  `dotnet <bin>/doortold.dll <door> <rock> <build>/door-told 24`, then `make.mjs --only evening-door --again` (`Maker/Door.cs`).

- `the-cay` is made from `feature/the-cay` until it is merged: `dotnet build tools/walk-page/Cay -c Release -p:Cay=<clone> -o <bin>`, then
  `dotnet <bin>/caytold.dll <build>/cay-told`, then `make.mjs --only the-cay --again` (`Maker/Cay.cs`).

**The evening at the Door goes by itself** (`page/evening.js`): from the first step the seconds gone give the hour by `sets.marks` in
`places.json`; the bell is struck at 421 s, the lamps are lit from 505 to 690 s, the people go to the fire from 560 to 690 s by
`cast/evening-door.json`, the song begins at 822 s and its last word is sung at about 900 s; then the night stays. The hour turned by hand
moves the evening there. Friends share the seconds gone; whoever is further along wins, until somebody turns the hour.

**What it sounds like:** `heard/<key>.json` says which sound, where, how far it carries and when. `Heard/` writes the game's own sounds and
the old song as WAVs (from `feature/1628-song-and-storm-heard` until it is merged), `hear.mjs` makes them the page's small files, and
`listen.mjs` measures what is heard at a spot and an hour. **Their words** for home's people and the first landfall's come from
`feature/their-own-words` by `theirs.mjs`; their faces from `cast/who.json`, side by side by `faces.mjs`.

```sh
node tools/walk-page/see.mjs evening-door sheet.jpg "fire:948,6.4,618:900,9,634:e850" --draft   # the evening's second 850, half the size
node tools/walk-page/hear.mjs <WAVs> the-cay,greylag      # the sounds of places
node tools/walk-page/listen.mjs evening-door "fire:905,6,634:e860:20"             # how loud, and what
node tools/walk-page/see.mjs greylag sheet.jpg "deck:1394,4,875:1402,3,878:0.8"   # any eyes, in one sheet (--phone)
node tools/walk-page/make.mjs --only none --looks                                 # the colours alone laid anew in the places already made
```

## The gorge

`the-gorge` is one island with its worn gorge (`docs/design/studies/worn-gorge/`), told by `Isle/` with the word `gorge` (`Isle/GorgeTold.cs`; built with `-p:Isles=<this repo>`), 15 s:

```sh
node tools/walk-page/isle.mjs <bin>/isletold.dll the-gorge
node tools/walk-page/make.mjs --only the-gorge --again
node tools/walk-page/hlsl.mjs          # after a change to a gorge shader: page/gorgeshaders.js, the game's own sums
node --test tools/walk-page/shaders.test.mjs # every shader of the page, the crossing and the lamp's page: its words are there, and a browser compiles it (a second)
node --test tools/walk-page/gorge.test.mjs   # the whole walk, the fall through the gap, the leap; and that the shaders are the game's as they stand
```

`hlsl.mjs` follows every file a gorge shader includes, by name, and stops with the name of one it cannot read. What the page has a part of its own for (the sun, the sky, the air) stands in
its `Handed` and is defined in `page/gorge.js`; a shader handed out for the page is exported, or the test does not see it and says so.

`page/gorge.js` lays the rock a chunk at a time at the game's four finenesses (nearer in on a phone), has the ground leave off where the rock begins, says how high the fresh water stands
where the body is, and walks one over the bridge by the game's `RopeBridge` and `BridgeCrew` (`page/rules.js`), friends' feet too. `echoes` in `places.json` is where sound echoes.

## Hold the rope

One thing to do in the city above the clouds, by the game's own rule (`Games/RopeRound.cs`): `docs/design/studies/hold-the-rope/`.

```sh
node tools/walk-page/rope.mjs play <folder> "until Offers 12; both; tend Slips 120; back; wait 2; shot held"   # played by words, the page's time held still; --film, --friend
node tools/walk-page/rope.mjs serve 9301 <folder>       # for a stranger: one order at a time by curl, a picture and what was heard after each
node --test tools/walk-page/rope.test.mjs               # held, let go, two on the rope, a friend out on the beam
node tools/walk-page/alone.mjs peak-hanging <out> <new folder> --starts rope --push pages/hold-the-rope "what changed"
```

## A new place's page

1. Its line in the list of places (`PlaceList`) and its study's `views.json` with lights, as the kit bench needs them.
2. An entry in `places.json`: key, name, one line on who lives there, where to begin, which way to look, its `views` and `picture`.
3. `make.mjs --only <key>`, `look.mjs`, then `made.thin` up or down until it is under 8 MB and looks right; its picture goes in `pictures/<key>.jpg`.

## What is what

| File | What it does |
|---|---|
| `Maker/` | plain C#: a place's shapes thinned to three levels (`Thinner`), its ground, lamps, rooms, people and trees, packed (`Packed`) |
| `Folk/`, `folk.mjs`, `people/` | the game's own crowd as ten builds and their acts, once for every town |
| `Maker/Paint.cs`, `paint.py` | the towns' paint: levels with places on a painting, one picture a town |
| `ways.mjs` | gives every person somewhere to stand or a way to walk, tried by the page's body against what is drawn |
| `shade.mjs` | the soft shade of rooms and which squares of air each lamp can see |
| `page/people.js`, `life.js` | a body laid from its acts; the people who live there, by the clock, making way |
| `page/rules.js`, `words.js`, `manners.js` | the game's own rules, made from its C# (`docs/work/one-set-of-rules.md`), and what hands the page's people and words to them |
| `page/hangs.js` | what a coarse town leaves hanging in the air, named when the web game is made (`web-game/site/make.mjs`) and not laid |
| `page/ropes.js`, `afar.js` | ropes in people's hands; the horizon, a ring of rock, surf and a fall |
| `page/evening.js`, `cast/`, `heard/` | an evening that goes by itself; who is where in it; what is heard where |
| `Door/`, `Cay/`, `Heard/` | tell a place or its sounds from a branch not merged yet, in plain files the maker reads |
| `page/friends.js`, `marks.js` | friends: the room, their motion made smooth, their marks |
| `page/alive.js`, `finds.js` | breath and swell, birds and lights; the carved birds and the names of houses |
| `page/sound.js` | what a town sounds like (made by `tools/sound/town.mjs`) |
| `make.mjs` | runs the maker, adds the lights and looks, gzips, writes base64 `.json` files of under 1 MB |
| `page/town.js` | reads a town back; lays a square of it into corners as one comes near |
| `page/draw.js`, `shaders.js`, `light.js`, `gl.js` | the drawing, WebGL2 by hand; the lamps' light is laid once into a box of air |
| `page/measure.js`, `page/speed.js` | how much a phone is given to draw, by the time its frames take; the speed test at an address ending in `#speed` (`docs/work/reviews/web-game/phone/README.md`; its tools: `tools/web-game/phone/`) |
| `page/body.js` | the body that walks, against the triangles that are drawn |

Heavy work is done in steps (`town.js` `laying`, `treading`, `cutting`; `body.js` `putting`; `people.js` `opening`): `draw.js` `fill` goes on with one piece for 5 ms a frame and
takes it up again in the next; `atOnce` does the whole at once, for tests and for ground that is stood on already. What one walks against is taken from the bare triangles (`bare`), without normals or paint.

`made` in `places.json`: `thin` (how far a surface may move, times the usual), `small` (more for low things), `rooms` (more or less for
those), `stones`, `laid` and `stonesto` (the smallest loose and laid stones kept, and how far from a house), `drops` (how small a piece goes from the plain shapes), `wood` (metres out to which trees are sent). `boxes` lays plain blocks where a town's own steps are missing: `look,x,y,z,wide,high,deep`.

## The game's clouds

`page/clouds.js` is the game's own sky and clouds, marched live; how it is made and what it costs: `docs/research/looks/clouds-in-the-browser/README.md`.

```sh
node tools/walk-page/clouds.mjs            # after a sky shader changes (`shaders` alone: 2 s); needs what the sky bench needs
node --test tools/walk-page/clouds.test.mjs
node tools/walk-page/cloud-page.mjs look out-folder "sunset=hour=17.5,weather=whole,yaw=262"   # pictures of the platform's page; make lays it, publish puts it on pages/clouds
```

- **In a place of the walking page:** `"heaven": {"weather": "whole", "moon": "full", "lift": 2250, "mountain": {"at": [x, z], "top": 0, "slope": 1.15}}` in `places.json`, or `&clouds=whole,2250` after its
  name in the address. `weather` is `whole`, `broken` or `storm` (which stands 14 km east of the clouds' own north, turned with the sun); `lift` is how high the place's zero lies over the sea: the clouds' floor is at 1,500 m, their tops at about 2,200.
  `morning` true takes the sun before noon. The clouds turn until their sun stands where the place's does. Over 300 m the place's own sea is not drawn. Until they are ready, and where they cannot run, the painted sky stays.
- **On a page of one's own:** `const c = new Clouds(gl, 'clouds/'); await c.begins('whole', 'full')`, then each frame `c.draw({ eye, way, fov, hour, clock, wide, deep, ms })` before anything else (the whole
  picture, sea and all). Or `c.makes(...)` first, one's own things, `c.behind()` where a sky would be drawn, and `c.veils({ eye, way, seen })` last, so that far things go grey in the cloud and near ones do not. x is east, y up, z north, in metres.
- `c.mountain = { at, top, slope }` lays its shadow on the cloud with the ring of light at its tip. `c.before.told` has the hour's light (`_SunDirection`, `_SunColor`, `_AmbientTop`, `_AmbientBottom`).

## Under the water

Any place whose facts say `under` has the sea from below: what each metre takes of each colour, the nets of light, the shafts, the window overhead and the mirror round it, the line across the eye, swimming and a
breath, by the game's own sums. A place without it compiles and fetches none of it. The first is the reef off home's beach, a page of its own (`pages/under`), from `lists/under.json`:

```sh
dotnet build tools/walk-page/Reef -c Release -p:Isles=$PWD -o tools/walk-page/build/reef-bin
dotnet tools/walk-page/build/reef-bin/reeftold.dll tools/walk-page/build/the-reef-told          # 10 s: the ground, the waves, the shoals, and the reef as a list of what the game's ReefGrowing asks for
node tools/walk-page/make.mjs --list tools/walk-page/lists/under.json --out tools/walk-page/out-under
node tools/walk-page/under.mjs                         # after a change to the game's water shaders or its swimming, reef or fish rules
node tools/walk-page/under-see.mjs <folder> [--only lip-out,turtle]      # pictures from the sea bench's own places (under-views.txt)
node tools/walk-page/under-swim.mjs <folder> [--film]  # swims by the page's keys; --script, --begins 90,0 (metres out, along)
node tools/walk-page/under-cost.mjs                    # triangles, draws and milliseconds, a phone's too
node tools/walk-page/publish.mjs "<what changed>" --page under
```

**For another place** (the city under the sea, the bell, a cave's dive): in its entry `"under": {...}`. `make.mjs` lays it into the facts, over what `under.json` in the place's `told` folder says.

| `under` | What it says |
|---|---|
| `level`, `clear` | the water's height (the place's own `water` when left out); 1 |
| `sea` | `wind` (its way), `speed` (m/s), `waves` (each way x, way z, number, height, sharpness, speed, phase): copy the reef's, or lower the heights for a sheltered water. Needed |
| `sand` | the bottom's colour seen in the mirror (linear). Needed |
| `breath` | seconds a breath lasts (the game's 30); 0 or none: without end. The panel has a tick for it too |
| `airs` | pockets of air: `{ "at": [x, z], "wide": 2, "level": -5, "top": -3 }`: inside one breathes and sees the water below; walls and roofs come from what the place draws |
| `shoals`, `kinds` | schools by the game's kinds, with `home`, `range`, `bed` |
| `turtle`, `large` | a turtle's round (`line`, `every` s); what passes once (`from`, `to`) after `after` seconds over water deeper than `over` |
| `ashore` | 1: every plant stands ashore, so none is drawn while the eye is under |
| `framed` | positions are `[metres out, height, metres along]` from the beach of `under.json` |

A new drawer needs nothing: every program made by `linked(gl, program(...))` whose text has the page's `hazed` (and `surfaced`) gets the water. `drawn.under` answers `heightAt(x, z)`, `bedAt(x, z)`, `depth` (the eye's), `puts(at, way, size, seconds)` for a bubble;
`window.walk.diver` has `breath`, `deep`, `dives`.

| `page/` | What it does |
|---|---|
| `under.js` | the water: its twins of the page's programs, the small waves summed on the card, the surface from both sides, the line and drops, what floats, bubbles, the glow of stirred water |
| `diver.js` | swimming, breath, pockets, walls, sound |
| `reef.js`, `reefgrown.js` | the reef (grown in a worker by the game's `ReefShape`), schools (`Schooling`), the turtle, the large one |
| `dived.js` | joins them to a place; asked for only by one that has `under` |
| `undershaders.js`, `underrules.js` | made by `under.mjs` from the game, never by hand |
