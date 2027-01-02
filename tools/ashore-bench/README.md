# The ashore bench: an ordinary island's pictures from where a player stands, without Unity (#202)

A made island raised by the game's own raising steps (their made halves, in the core) and drawn by the game's own shaders
on a software Vulkan driver (Mesa's lavapipe), through the sky bench's host (`../sky-bench/host.c`).

## Use

Set up the machine as `tools/sky-bench/README.md` says (lavapipe, the Vulkan headers, dxc, spirv-cross, .NET 8), then:

```sh
dotnet tools/ashore-bench/build/laid/ashorelaid.dll find 1 2 3        # world, key, kind, form, radius, peak, km from home, its own seed
node tools/ashore-bench/bench.mjs draw 1 536936480 out/ --name downs   # five eyes, about 10 s
node tools/ashore-bench/bench.mjs draw 1 536936480 out/ --eyes in40,in200 --size 1600x900 --plants
node tools/ashore-bench/bench.mjs sheet out.jpg "Title" 5 560 out/downs-landing.png="Green downs|the landing" ...
```

- `--eyes`: `landing` (the shore of the landing, looking in), `in<metres>` (so far along the trail from the landing to
  the island's best view), `back` (from there toward the landing), `wood` (where most stands), `top`, `far` (the far side's shore), `weather` and `lee`
  (the shore to the weather and away from it, looking in), `crown` (from the view toward the island's one great thing),
  `sea` (from a boat), `road` (on a road, looking along it), `by-<Kind>` or `by<metres>-<Kind>` (before the thickest stand of a plant, e.g. `by-Vane`), or `x:z:up>x:z:up` (metres from the island's middle, up from the ground). An eye steps clear of rocks and bushes.
- Any island's eye `stone<kind><nth greatest>:<metres from its side>:<bearing>[:<up>[:<how high to look, of its height>]]` stands before a loose rock (667, `Laid/StoneEyes.cs`), such as `stoneBoulder67:1:150`: the same place whatever shape the rock has; `BENCH_STONES=1` with `ashorelaid.dll lay` lists every rock by that name with its shape. `BENCH_ONLY_ROCKS=1` with `--count land` counts the rocks' dots alone.
- The land, its rocks and the grass are drawn with the game's corner shade (URP's ambient occlusion, its radius and strength from `PC_Renderer.asset`; 676), not while counting; `BENCH_NO_CORNERS=1` without. Each eye has its own map of what stands in the ground (`LandPlan/FootMap`); `BENCH_NO_FEET=1` draws the ground without it. The rocks are drawn with their worn edges (697, `landworn`); `BENCH_PLAIN_EDGES=1` without.
- `dotnet tools/ashore-bench/build/laid/ashorelaid.dll counts 1:536936480 ...`: a line today and a line planted: what stands
  there, then the plants' triangles near (30 m), middle (300 m), far and all, in the dearest of twelve ways looked, the most of
  the first five eyes. `... home <seed>`: the same at six places on the home island as raised today.
- `draw <seed> home <folder>`: the home island with its village (`Laid/HomeScene.cs`); `--plants` is `-home-planted`. Its eyes: `sea<metres>` (over 2.4 km
  the far shape is drawn), `path<metres>`, `bend1` to `bend5`, `last`, `top`, `topgap`, `rest` (behind the seat), `grove`, `gardens`, `gardens2`, `wood`,
  `woodway`, `onward`, `stream`, `lee`, `weather`, `shore`, `farside`, `farsea`, `dock`, `behind`. At most about nine eyes at a time. `home <seed> [--plants]`: its
  counts at six places; `home-map <seed> <file.ppm>`: where everything is.
- `ashorelaid.dll where <seed> [--at sea,off,beach,down] [-all-new, or any of the game's switches]` (#1647): every triangle the game hands over at four places of the home
  village, part by part: out of view, behind a hill, under two pixels, seen, and what goes into each of the sun's four shadow squares. Half a minute.
  `--painted` adds how often each dot of the houses is worked out, before and after a laying of depth alone (`PAINTED_TO=<folder>` keeps the two as pictures); `village-day`, `-left`, `-right`, `-back` stand in the middle of the village at 10:30.
  `-all-new --sun-meets 9,12,17` or `day` (brief 602): how much of the village's shade the sun meets first, and how many dots of the shadow then differ. The counts take it as the game does; `-shade-all-day` counts it whole.
  `--fire-meets` (brief 614): what home's fire is handed at each of its six sides, today and when only what it meets first is thrown, and how many dots of its shadow then differ. `--hour 21` holds the hour; past 18.5 the light is a full moon's.
  `--foam` (brief 614): how much of the foam's square round the eye is ground too high for the sea.
  `--in-runs` (brief 602): how much of the village each look is handed. `ashorelaid.dll castle-around bay,market -all-new -land-first -castle-town`: the wood round the castle town as `castle-counted`'s places see it (half a minute).
- `TREE_CARDS_TO=<folder>` before that `castle-around` keeps each far kind of tree there, and `node tools/ashore-bench/tree-cards.mjs <folder> --was <another checkout's Scripts>` takes their pictures by the game's shader and draws every tree by both, compared dot by dot, with the sums and reads of all cards, hidden and empty dots too (brief 602; `--only bay-RedPine-0` keeps the pictures, `--up 120` looks from above; `--whole <path>` lays every kind in one picture, `--sun x,y,z`, `--off <metres>` and `--aside <metres>` turn the light and carry the eye, brief 614).
- `ashorelaid.dll palm-shade 0.0287`: how alike a palm's shade is from its lighter shape (it is not).
- `ashorelaid.dll castle-counted market,hall,bay` (or `x:up:z:yaw:pitch`): the same of the castle town, its draws and its shadow's. `castle-held`: what its pieces keep in memory (brief 582).
- `ashorelaid.dll where-beach <seed> <key>,<key> [-all-new ...]` (brief 561): the same on a made island's beach, two metres in from its landing, with the lines a scripted player follows there (`home-try.mjs`).
- `draw <seed> forest <folder>`: the forest island, its eyes as `x:z:up>x:z:up`. `ashorelaid.dll forest-trees <seed> "<x:z:up>><x:z:up>" [hour]`: the triangles of its trees handed over for the picture and for each of the sun's squares of shadow, as before #1647's mend and now.
- `ashorelaid.dll eight home|valley|castle <the game's switches>` (683): the views the PC times, each thing handed to the card in the picture and in the sun's four squares; `eight far --sizes` the far islands in sight from them, and each one's coarser shapes (`FAR_SHAPES_TO=<folder>` keeps those, `BENCH_FAR_SHAPE=<one of them>` draws it in place of an island's own as `~far`).
- `ashorelaid.dll town-draws castle [--was]` and `city-draws <seed> <theme,theme> -land-first -paved-streets -squares-lived-in -chalk-houses -city-houses-whole [--was]` (691): every draw by what it is, its fineness, its look and its square, with those no dot is left of; `--was` as the sixth build drew it. `town-same <folder>`: whether the joined castle town is dot for dot what its squares were.
- `BENCH_LINES=1` with `--count <pass>` (683): which line of which file its sums and reads lie on, a `LINE` each, dearest first; with `--laid <folder>` a second count takes half a minute.
- `--count land` (with `--underfoot`, `landfoot`; or `grass`, `tree`, any pass drawn; #1647) draws no picture: what that pass does at each dot, its sums and texture reads added up as the branches are truly taken (`counting.mjs`), at the picture's own size.
  The grass's eight layers are added together, none hiding another.
  It counts work, not time, and only that pass alone, what stands before it left out. `ASHORE_BENCH_SCRIPTS=<another checkout's Scripts> ASHORE_BENCH_BUILD=<its own folder>` does it for another version's shaders.
- `--light` draws no picture: how much light each thing (cut and solid leaves, fronds, grass, ground, rock, far shape) gives back for its colour, over what level open ground takes from that sky (`lit.mjs`). `--lamp <ahead>,<aside>,<up>` stands a lamp before the eye.
  `node tools/ashore-bench/dusk.mjs <folder> [--places jungle,home] [--hours 18.2,0] [--light]` does eight places at seven hours, today and with `-woods-at-dusk` (565).
- `--holes` (#1804) draws the land alone, its backs left out as in the game, with nothing behind it, and counts the dots one sees through it and the dots that are no number (`holes.mjs`; `<eye>-holes.png` has them in black). Give it `--far` too: a joint that is whole at home gapes a hundred kilometres out. In the ship city an eye's third number is its height over the sea.
- `--far <east>,<north>` draws the same scene with it and the eye carried so many metres off (`docs/research/far-from-the-middle/`); beasts and gorges stay at home.
- `--shown`: the ground, rocks and stones in the shapes the game shows the first eye, without what a hill hides (one eye at a time).
- The grass is drawn as the game draws it, by its map (brief 605); `--no-grass-map` as before, `--few` as at low detail. `--tally` draws the picture and counts the grass over all its layers, each dot as often as it is truly worked out:
  how often asked, how often kept, sums and reads a dot of the picture, by layer and by distance; `by eights`: the dearest dot of each 8 by 4 told for all of them, as a card works them out together.
  The eyes `village<metres to the sea>[@<degrees from looking inland>]` stand in home's village; `village30` is where the PC measured.
- The light through a leaf is on as in the game (`--leaf 0` without it); `--beside` draws each eye without and with it (`_was`, `_now`). `--looks` is `all` of itself: the sky bench's, and `shade-kept` and `evening-light` for the land; `none`, or a few by name. `--month 0.03` holds the moon.
- Home's fall made again (#1709) and the cut leaves are on, as in the game; `--no-home-fall`, `--no-cut-leaves` without; `--flow 0.6` how full it runs. Its eyes: `fall`, `fallnear`, `fallpool`, `swim`, `rainbow`, `fallmid`, `streamwood`, `streamshore`, `mouth`, `steps`; the plants': `palms`, `palms300`, `palms1000`, `palmunder`, `lilies`, `orchids`, `glory`, `tuft`, `weed`.
- From the sea (#1709, `Laid/FarScene.cs`): the eyes `off<metres>[:<bearing>]` stand so far from any island's middle; `mid<metres>[@<degrees>[@<up>]]` is measured from the middle too, turned from the village's way: judge the hand-over by these with `--plants`, for 2.2 km from the dock is 3.1 km off, where the game draws no hill tree (they end at 2.6 km); after any eye `~near` draws the island itself however far, `~far` its far shape by `FarIsland.shader` however near, `~none` neither. With `--laid`, `--refar` works out only the far shape anew. `alike.py <folder>/<name> off1500 off2000` puts a number on how alike they are.
- `sea<metres>` stands so far off the landing; `farsea<metres>` draws the far shape alone from there. `--cut-leaves` cuts the plants from their sheets (an island's own is sheet 9); `counts --cut-leaves <seed>:<key> ...` says a planted island's triangles
  without and with it, and `sheet <Fells|Jungle|...> <file>` paints one sheet.
- `--laid <folder>` keeps the island laid between runs, so a round on a shader alone takes seconds; empty it when the C# changes.
- `--gorge`: with `-worn-gorges`, and the eyes `g<along>:<aside>:<up>>...` (docs/design/studies/worn-gorge); `--cliffs`: with `-broken-cliffs`, on any made island (451); `BENCH_CLIFFS_AT=0` draws them no finer than 4 m (1: 2 m), as they stand while the finer are still being made.
- `--layers`: with `-cliffs-in-layers`, as players have it; `--cliff-feet`: with `-cliff-feet` (597); `--torn-falls`: with `-torn-falls` (612). On any island with `--cliffs` the eyes `foot<nth>:<metres>:<up>[:<turned>]` stand before the nth greatest heap at a cliff's foot, `surf<nth>:...` before one in the sea,
  `fall<nth>:...` before the nth highest fall of a river (`Laid/FeetEyes.cs`), not the same places with and without the switch: to compare, draw both from `at<x:y:z>><x:y:z>`, the eyes in the first one's `scene.json`. `BENCH_FEET_COUNT=1` prints the triangles of the heaps, their stones and all the rock; `ashorelaid.dll feet-wait` what the switch adds to the wait; `--count rivertorn` (`riverfall` without) what a dot of a fall costs, and what all of it does, a dot counted as often as it is drawn over. `ashorelaid.dll falls-again <kept folder> --worn [-torn-falls]` lays only the falls and the water of the valley's river anew into a folder `--laid` keeps, in seconds.
- `--planks` (703): with `-plank-walks`; give it `--cliffs --layers --no-columns --old-land` too. The eyes `w<metres along>:<metres out from the rock>:<up from the boards>>...` stand on it or on its stair (before 0), with a fourth `:0` so far over the sea: `draw 1 537067584 out --cliffs --layers --no-columns --old-land --planks --eyes "w-20:78:5:0>22:0:17:0,w30:0.6:1.65>42:0.5:1"`.
- `--path-steps` (704): with `-steps-of-what-lies`; `--ledges-pass`: with `-ledges-pass`. `ashorelaid.dll path-steps <seed> home|great|<key> ... [--plants] [-ledges-pass]` says every flight, its cost and an eye before each,
  `ashorelaid.dll ledges <seed> ...` which islands have the pass, with eyes in it. An eye `@x:y:z>x:y:z` works on every island. `--count` needs `spirv-dis` on the PATH.
- `--underfoot`: with `-ground-underfoot`; `--trodden`: with `-trodden-ground`'s map (its loose bits are not drawn). Any eye with `~feet`, `~3` or `~15` after it looks down at the ground so many metres ahead. After rain: `--set _TroddenWet=1,0.7,0,1`.
- `--paving <sunk|cobbles|flags>:<kind of stone>:<half its width>[~<how long, 30 m>][:<x>:<z>:<degrees>] --dials <age>/<upkeep>[><age>/<upkeep>],...` (#1769, `Laid/PavingScene.cs`): a paved way over open grass, one pair of dials an eye;
  the eyes `p<along>:<aside>:<up>>...`; `--shallow` without the near depth; `--count paving` (`pavingcut` for flags). With `--plants`.
- `--city <paved|today>` (#1769, `Laid/CityLaid.cs`): the great city on a made island, its streets paved or as they are, its buildings and furniture in plain colours (Tonos, the chalk city: `draw 6 536543248`; `--houses` with the houses made for it, flint and straw; `ashorelaid.dll cities <seed>` finds others, with `--city today`: only the chalk city is paved);
  the eyes `market`, `rim` (along its edge), `main`, `side`, `lane`, `meet`, `forsaken`, `square` and `over` (a place where streets meet, the greatest first, from its edge and from above), `quay`, `roof`, `wall` and `cut` (a retaining wall and a cut face at eye height from 5 m; each a square's own, highest first), each with a number after it for the next such place. `--count pavingcut`. `BENCH_WEEDS_ALL=1` draws every weed whole.
- `--city lived` (#1790): the same with `-squares-lived-in` and the city's people at that hour, in any great city; its eyes `above`, `water`, `counter` and `shade`, each with a number after it for the nth square, the market first (tens for the nth such thing there: `counter30` the market's fourth counter). With `--houses` the painted stuffs (flint, straw, oak) are drawn with their pictures (`Laid/StuffsLaid.cs`, kept in `build/stuffs`: delete it after changing a painting). After dark its windows and lamp posts burn in the city's own night (`-town-nights`, as a player's build has it) by the game's own hours, and the four lamps nearest the eye light what stands and the paving, as `CityLamps` lets four (`lamps.hlsl`); grass and bare ground are not lit by them.
  `BENCH_SHOWER=<seconds since the first drop, less than 0 before it>` with `BENCH_SHOWER_ENDS=<seconds>`: a short shower lived (#578), who runs, waits and covers a stall, and eyes on those who wait; `BENCH_PEOPLE_ONLY=1` prints it and draws nothing. The drops are not drawn.
  With `--city-rains` too they are out in the rain (the planner sends the idle home, cloaks and hoods on whoever stays). With `--clothes` its people wear their city's own clothes (`-city-clothes`); either way it prints what each eye's people cost today and dressed, and eyes on the places where most stand.
  Its other eyes: `middle` (the main street), `kit-<type>` with `_` or a space for the kind of building, `roof`. `BENCH_CITY_FAULTS=1` prints the faults of the streets (`Laid/CityFaults.cs`) and draws nothing; `BENCH_RIBBONS=1` leaves `-paved-streets` out; `BENCH_CITY_MAP=1` writes the city's map (#1790).
  `ashorelaid.dll squares <seed> <key> <file.json>` lays them and says what stands, whether feet get through and who is there; `ashorelaid.dll square-pieces <city>` a city's pieces in triangles.
- With `--recipe` the bench also says what the game would draw of the city (`Laid/CityWeighed.cs`: its tiles, distances and what is in the picture) at each eye and at the worst place on its streets; `BENCH_MADE_OF="kelp hut,rib house"` what those kinds are made of. `ashorelaid.dll kinds-weighed <city> [type]` weighs a kit's houses alone.
- `BENCH_TOWNS=ford,quarry` (#1794): with a fresh city's towns laid too, by the words of their recipes (`Resources/TownRecipes/<kind>-<word>.json`); an eye with a town's number before it (`1f3`) is that town's, `1f1` first sight of it from the road, `1f2` where it came to be, `1f9` from above.
- `--land-first` (#1794): with `-land-first`, so a city's island is the one made for it: `draw 1 536674352 out --city lived --houses --plants --trodden --land-first --eyes "-680:-40:2.6>-470:-30:12"` is world 1's chalk city from the sea.
  `ashorelaid.dll land-first <world> <theme or all> [-land-first]` lays the world's cities, says what each has and where, and times it.
- Brooks (#1819, `Laid/BrooksSeen.cs`): with `--gravel-streams` an ordinary island has them; the eyes `k<brook>:<along>:<aside>:<up>>...` stand by one (`@x:y:z>x:y:z`, in the island's own metres, anywhere); `ashorelaid.dll brooks <seed> <key>|near<how many> -gravel-streams` says each one's length, width and falls (`BENCH_BROOKS_WHY=1`: why not elsewhere), `brooks-wait <seed> <key>` what they cost.
  `BENCH_BROOK_FALLS=1` with `--torn-falls` (694) hangs the rivers' torn fall over every fall of a brook higher than so many metres, to see what it would give; the game does not.
- `--gravel-streams` (#1819): with `-gravel-streams`; `BENCH_GAME_STREAMS=1` for the stream the game draws in place of the bench's own sheet, `BENCH_GAME_WIND=1` for world 1's wind, and the eyes `run<stream>:<station>:<metres aside>:<up>:<stations ahead>` by a stream of `draw <seed> fresh`, the same ones with and without the switch. On an ordinary island the same eyes stand by its own streams, `run<stream>:<share>%:...` that share of the way down; `ashorelaid.dll streams <world> <how many>` says which islands have some (`Laid/StreamsSeen.cs`). `--count landstream` counts the ground a stream runs through, `--count landstreamwas` those same dots as they are drawn without the switch.
- `BENCH_SEA_LAND=<folder>` with `draw <seed> fresh` (#1819, `Laid/SeaLand.cs`): the island written for `sea-bench/bench.mjs draw --land <folder>/<nth eye>`, to see the game's own sea where this bench's stand-in is not to be trusted: at a stream's mouth.
- `--without plants` or `--without plants+ground`: the same view with nothing standing, or no land at all; set beside the whole picture they say which dots are leaf (#1745).
- `--plants`: the island with `-island-plants` on. Without it, as the game raises it today.
- `BENCH_ONLY=<pattern>`: after a change of one shader, only the passes whose names fit are compiled again (`BENCH_ONLY=^river`), 10 s and not 50; whoever changed a shared file leaves it out.
- `--river` (#1756): with `-river-to-follow`, on the island `valley`. An eye `r<course>:<along>:<aside>:<up>` stands by a river, `>` and the same words say what it looks at
  (course 0 the river, 1 its way out of the lake, 4 the south river): `draw 1 valley out --river --plants --underfoot --eyes "r0:104:4:1.7>0:83:0:2.4"`.
  `ashorelaid.dll river-wait` times what it adds to the wait; `river-page` writes the land for `tools/river-page/make.mjs`. An ordinary island too: `draw 1 538116144 out --river --plants --underfoot --eyes "r0:58:0.6:1.7>0:36:0:1.8"`; `river-wait <seed> <key> ...` its wait; `river-worlds <folder> <seed> ...` every stream of a world given the rules, a line each (two minutes a world); `river-held <seed> <key> ...` how much of a river is held near an eye; `river-across <seed> <key> <course> <share>` the ground across a river there, and what lives by it.
- Where water sheets end (628): `ashorelaid.dll sheet-edges valley|<world> ... [--where]` counts the metres of a river's or brook's sheet cut off in sight, and the triangles where dry sand comes through it (650; `core/Tests.Landplan/SheetEdges.cs` says the shader's fades again: change both), `sheet-map <file.ppm> <x> <z> <half>` draws the valley's from above;
  `BENCH_SEA_HIGH=<metres>` raises or lowers the stand-in sea; `mouth-sea <folder> x:y:z>x:y:z ...` writes the valley's mouth for `sea-bench/bench.mjs draw --land <folder>/0`.
- `--worn` (#1770): with `-worn-valley`, on the island `valley`; with `--cliffs` its rock too, as a player has it: `draw 1 valley out --river --worn --cliffs --eyes "60:-40:1.7>105:250:45"`. `ashorelaid.dll worn-wait` times what it adds (`-valley-rock-flows` or `-valley-rock-plain` after it for either older rock), `ashorelaid.dll valley-map <file.ppm> [half the width, 440]` draws what grows where from above in five seconds. With `--river --worn` the bench wants `--plants --underfoot` too, as a player has them.
- `--city-rock` with `--cliffs --layers --land-first` (662): the cliff city's face in its own rock (`draw 1 538771536 out --city lived --houses --plants --trodden --underfoot --life-first ...`).
- `--layers` with `--cliffs` (#1770): the cliffs in the layers of their own rock, **as a player has them** (`-cliffs-in-layers` is on in a build); without it, blocks of no order. `--valley-rock plain` or `flows` draws the valley's rock in either of its two older ways. `--played`: beside each picture the triangles and draws of the plants with far trees as the game's pictures, and the cliffs' (`Laid/Played.cs`; nothing left out behind a hill).
- `--real-heaps` with `--cliffs` (692): the heaps under the cliffs as blocks on grit; `--count` its passes by the same names with `grit` after them.
- `--no-columns` (618): with `-no-columns`; `--columns-somewhere` with the word `somewhere` after it. The eyes `cliff<nth>:<metres>` (off the shore under the nth greatest wall over the sea) and `crag<nth>:<metres>` (before the foot of the nth anywhere), the same with a switch and without; `--again` with the second look for hollows (619) done; `--rock-told` draws each eye again saying which dots are rock, for `edges.py --told`; `--fine 1` draws each dot once.
- `node tools/ashore-bench/plumb.mjs <folder> [--worlds 1,2] [--kinds jungle] [--by 3] [--no-columns]` (618): how upright the rock's edges are on each kind's highest island, from the sea at 80 and 300 m and from 20 m before a wall.
- `python3 edges.py <picture>[=name][@x0,y0,x1,y1+...] ... [--draw <folder>]` (#1770; needs opencv): the share of a picture's long edges within 5 degrees of plumb and how even the steep ones' spacing is, inside boxes in shares of the picture that hold rock alone; photographs of rock have 0 to 13%.
- `--animals life` (#246): the island's animals too, stepped by the clock with the eye for its crew; add `fish`, `hush`, `coming` (weather),
  `egg`, `lead` or `crabheld` to the word (`lifefish`, `lead`) for what the hand and the sky do. The eye `see<metres>-<Kind>[-<which>]` stands so far from a
  company and looks at it; `--film <frames>` takes ten a second, `--crew walk|run|creep` walks the eye in after 1.5 s.
  `--animals parade:Goat:6:1.4+Deer:10:2.4` lines up a kind's poses (metres off, metres apart), one kind a frame of `--film`.
  `ashorelaid.dll life <seed>:<key> ...`: who lives there, who is met at the landing, and what a frame costs.
  `--animals lion` (#1782): the raft on the landing's sand and the sea lion on her oars, by the game's own rule; an eye is a moment, metres, degrees and height: `asleep5@215,risen4@25,chasing6@200,shoved4.6@80,wades6@140,watches10@180@1.4` (also `scratch`, `yawn`, `blowing`, `home`, `sniffs`, `eats`). `--animals lifelion`: the island's life with its sea lions.
- `--beasts` (K44, #1634): dinosaurs. `--beasts walk:26:90+raptor-look:2:150` parades one body an eye (what, metres off, degrees turned; `walk`, `browse`,
  `drink`, `lie`, `walkcalf`, `raptor-stand`, `-walk`, `-rush`, `-low`, `-lie`, `-look`; the eye `stage` is open ground), `--look ahead:aside:up` where
  each eye looks. `--beasts life --plants` on their island (seed 1: 537722720): `--look` places each eye: `beast:<herd>:<member, -1 the
  calf>:<metres>:<degrees>:<look up>`, `pack:<which>:<metres>:<degrees>:<up>`, `print|dung|nest|camp:...`, `dawn:<herd>:<member>:<from m>:<to m>:<eye up>:0:<up>`,
  `rush:<x>:<z>:<Clicking|Silent|Rushing>:<seconds in>`; `--day`, `--hour`, `--film <frames>`, `--rate <a second>`; `--shade <m>` the shadow's reach.
- `draw <seed> cay <folder>` and `draw <seed> near <folder>` (#1700, `Laid/PlaceScene.cs`): the made starting cay with what lies on it (add `--set _BeachLook=1,0,0,0`), and the near isle
  with its village. Their eyes: `side:ahead:up>side:ahead:up` in the cay's own metres or the village's; `rock<nth biggest>:<metres>:<bearing>`; `by<Plant>:<which>:<metres>:<bearing>`.
  The cay's painted looks (`KitPaintings`) are drawn by cutting their faces fine, so its `Strewn` triangles are the bench's, not the game's. The village is in plain colours.
- `draw 1 dirtjungle <folder>`, `draw 21 dirtchalk <folder>` (#1819, `Laid/DirtScene.cs`): the two islands with what the water carried off lying where it left it, no city on them; `wornjungle`, `wornchalk` as today. Their eyes: `fan`, `delta`, `mouth`, `reach`, `flat` (mud), `bar` (gravel), each with a number for the next, `above`, `x:z:up>x:z:up`. `--underfoot` draws the pebbles and the runnels. `BENCH_DIRT_STAYS=1` lays a `fresh` city on such land.
- `draw <seed> valley <folder>` (450): the valley isle as it is raised in play; its eyes `x:z:up>x:z:up` in metres from its middle, `by<Plant>:<which>:<metres>:<bearing>`. An eye `@x:y:z>x:y:z` is in metres with the height over the sea, for a wall whose ground is not the drawn grid's (#1770).
- `draw <seed> dam <folder>` (702, `Laid/DamScene.cs`, `dam.mjs`): the island with the dam as `-dam-isle` has it, its stone, bed, plants, lake and falling water by the game's own shaders; give it `--cliffs --layers --plants --underfoot`. `--dam <level>,<gate, 0 to 1>,<flood>` says how the lake stands (`30.25,0,0` full, `24.3,1,0.8` let down);
  its eyes `foot`, `crest`, `landing`, `street`, `boat`, `wheel`, `stair`, `overflow`, `lookout`, `bed`, `rock`, `ways`, `jets` and more (`DamScene.Places`), or `@x:y:z>x:y:z`. With `--laid <folder>` and `--dam` only the dam's own things are laid anew, in seconds; `--only foot,street` draws some of the kept eyes.
- `--whole`: every plant in its whole form however far (what a far form should look like); `--was`: with the far forms drawn as before `PlantAfar`.
- `node tools/ashore-bench/afar.mjs [<folder>] [--only "own Bamboo,flora Naupaka"]` (450): finds how each plant's form for farther off is best made from the plant and writes `Look/PlantAfarKept.cs`; all of them about seven minutes.
  `ashorelaid.dll levels <sheet.ppm> [--plain] [--was] [--only ...]`: every form set beside the whole one at the size it takes over at: its triangles, cover, outline and colour, the worst first, and a sheet of them.
- `ashorelaid.dll flora <seed> <how many>`: the nearest islands with the flora, their tree heliotropes and stones.
- `ashorelaid.dll grounded <from world> <to world> [--made 2]`: every palm, plant, log, hut, bench, fire and boat on home, the cay, the near isle and the nearest made islands
  against the ground under it: a table of what floats, hangs at an end or is sunk by over 15 cm, by kind, and the worst place. Half a minute a world.
- `--world <seconds> --spot x,z --weather ''`: the sky the seed gives at that second and place. `draw <seed> forest <folder>`: the high forest island, its eyes `x:z:up>x:z:up`; its cave is not drawn; its falls, pool and stream are, by `FallsWater.shader`, without their mist. More eyes there: `forestfalls`; `one:<Kind>:<metres>:<bearing>[:<nth>[:<how high to look, of its height>]]` the tree that stands most alone, `stand:` the one in the thickest of its kind, `under:` the same, looking so many metres up (2.5).
- Rocks and sand are drawn as the card reads them once packed (660); `BENCH_ROCKS_WHOLE=1` and `BENCH_SAND_WHOLE=1` draw them whole.
- The beach is drawn by `-beach`'s own look, as every player has it (until 635 this bench left it out unless told `--set _BeachLook=1`: what brief 628 showed of the sand no player sees); `--set _BeachLook=0` is `-not beach`. The sand's picture (`LandingSand`) is kept in `build/landing-sand` by `../sea-bench/landing-sand.mjs`.
- `--size`, `--fov`, `--hour`, `--weather` (as the sky bench's), `--wind` (m/s), `--clock` (s), `--set _Name=a,b,c`, `--keep`.
- Beside the pictures a `.json` says what stands on the island, each picture's triangles of plants near (30 m), middle (300 m) and far,
  and every number the shaders read that nothing set.
- The sky of an hour and a weather is drawn once (about a minute) and kept in `build/skies/`.

`BENCH_FAR_FIRST=1` draws `~far` as the island is first seen, by its coarse shape made before it is settled (637). `BENCH_NO_SEA=1` draws no water: the bed of a lagoon
from above, with `--set _BeachLook=1,0,0,0`, for the sea here is laid too coarsely to look down through.

## The far shape against the island

`--as-played` draws both with the cliffs in broken layers and the old land, as a build has them, with `--no-columns` in the rock without columns (656); `--away`, `--fov` and `--lights noon,low` choose the view (643). `ashorelaid.dll far-woods - <seed>
`ashorelaid.dll flies-past <seed> <key, 0 the forest island> [<pace, 360>] [<seconds at home, 15>] -all-new` flies there from home in real time with the game's own workers and says which shape of each island was drawn from 12 km to its shore, and for how long nothing was (1762).
`ashorelaid.dll flown-eyes <seed> <a .way of tools/views/flying> <how many>` prints the eyes of a flight over the forest island before it is raised, for `--eyes`, ten at a time. The forest island's cut sea cliffs and cave are not drawn here: only its far shape has its cliffs.

`--as-played` draws both with the cliffs in broken layers and the old land, as a build has them; `--away`, `--fov` and `--lights noon,low` choose the view (643). `ashorelaid.dll far-woods - <seed>
<key>,<key> - --cliffs --layers --old-land` counts the trees, triangles and milliseconds of each far shape beside the raised island; `ashorelaid.dll far-heaps
unity/Assets/Boat/Scripts/LandPlan/PlantedHeaps.cs` finds the far crowns' heaps anew after a tree's shape changed. Since 643 `~far` draws none of the island's own broken rock; before, it did.

`ashorelaid.dll far-rocks <folder> <seed> <key>,<key> - --cliffs --layers -old-land [--each]` holds an island's lone rocks alone to its far shape: their outline in dots at 2.2 km from eight sides, how wide three quarters up,
the worker's milliseconds; `list` for the keys lists the world's islands (657). The switch is `-old-land`, one dash; what the island itself has is kept in the folder.
`node tools/ashore-bench/far-near.mjs <folder> [--island <key>] [--sides 0,180] [--judge]` draws both from 2.2 km in three lights and fails when 21 patches' colours or the outline part (`far_near.py`; its limits are home's;
`--judge` measures what is drawn already). The largest made islands cannot be drawn: the game lets their grid go.

## The legends filmed (#1633, #1635)

```sh
dotnet tools/ashore-bench/build/laid/ashorelaid.dll legends 1 2 3     # the islands that hold one, by key
node tools/ashore-bench/bench.mjs film 1 538116080 beach out/ --name beach --from -4 --frames 144 --rate 8 --hour 12
```

- Shots of the shadow: `beach`, `hill`, `deck` (800 m off, on its way out), `birds`, `streak`; `--from` is seconds from its first
  touching land, `--passing <n>` picks another day's. Of the tracks: `found`, `near`, `follow`, `water`, `lay` (use `--hour 21`).
- `--fine 2` draws each pixel 2 x 2 (1 by default); a film is 640x360 and takes about a second a frame; `ffmpeg` joins it.
- Standing in: the birds (the game's shapes and places, plain paint), the deck and the mate (boxes), no moon at night.

## What is the game's own, read as it stands

| Part | From |
|---|---|
| the ground, rocks and path stones | `Land.shader`, its corners, maps and colours from `GroundStep`, `RocksStep`, `PathStonesStep`, `GroundLookStep` and `GroundPalette` |
| the grass | `Grass.shader`, its eight shells on `GrassPlan`'s patch round the eye |
| the plants and trees | `ForestTree.shader`, the shapes and places as `PlantStand` and `FloraStand` lay them, at the levels their distances show |
| the sky and the light | the sky bench's, at the hour and weather asked |
| the tone curve | `ToneCurve.shader` |

## What stands in

- The sea is a plain stand-in (`around.hlsl`): judge nothing of it.
- The palms are drawn by the trees' shader in their own bark's and fronds' colours, without `PalmStand.shader`'s gloss; their crown for `--leaf` is measured, where the game's is each palm's own.
- The sky's light is the game's nine numbers a colour, worked out from the bench's own sky; no shade in corners (SSAO).
- One 4096 shadow map round the eye in place of four cascades, ended at 50 m as the game's; no cloud shadows; each pixel drawn 2 x 2 in place of 4x MSAA.
- The levels change at a thing's own distance, not a square's, and do not cross-fade. The far shape past the raised island is not drawn.
- `--rained <minutes>` (#1748) lays the island's run-off after so long a rain; `--rained-side <bearing>` lets it fall on that half only; `--since <minutes>` after its end: -1000 (before), -2, 0, 2, 5, 10, 20, 30, 60 or 90.
- `ashorelaid.dll stand-again <seed> <keys> [--steps]`, `stand-disk <seed> <how many> [--every <n>]`, `stand-raise <seed> <keys> [--pieces] [--was]`, `isle-where <seed> <key> <x:y:z>x:y:z>` (brief 572): a second visit from the files, what they weigh, what is handed over on the game's own thread, and what an island draws from where one stands. `BENCH_GRASS_LAYERS=8` draws those layers of grass alone, `BENCH_COUNT_THROWN=1` counts the dots a shader throws away too.
- `ashorelaid.dll stand-list <seed>`, `stand-steps <seed> <key,key,...>`, `stand-play <seed> <key> <come|flown>`, `stand-print <seed> <keys> [--played]`, `stand-kept <seed> <keys>`, `stand-held <seed> <keys>` (brief 561), each with the
  game's switches after it (`-all-new -land-first -life-first -river-to-follow -gravel-streams -old-land`): a world's islands; each stage and step of making them, twice; the wait as play's own order brings one, and what stood before it; a
  sum over all of an island, to hold two builds together; a settled island read back from its file; what stays in memory once they are left. `docs/research/speed/stands-sooner/README.md`.
- `ashorelaid.dll life-wait <kind>:<world> -land-first` (#1807): what `-life-first` adds to the wait until a city stands, part by part, twice each.
- `ashorelaid.dll dirt-wait <kind>:<world> -land-first [-life-first]` (#1819): what `-dirt-stays` adds to the wait until a city stands, part by part, twice each; `BENCH_GAME_STREAMS=1` draws a fresh island's streams as the game does, by the ground alone.
