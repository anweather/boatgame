# The plank walk on the sea cliff (brief 700)

A way 78 m long along a sheer cliff, 27 m over the sea: beams in square holes, grey boards with the surf showing between them, a sagging chain at the hand. It goes in and out with the rock, up seven hewn footholds and down four, and round a corner behind which there is nothing but open sea. At its end hangs **a bell for ships in fog**, with the hollow beside it where whoever rang it sat out the night.

**The page:** "The plank walk" (`returns.json` has its link). `node tools/plank-walk-page/make.mjs` makes it; `look.mjs` takes pictures in seconds, `play.mjs` walks it, `windows.mjs` asks Windows about its shaders (fetch `tools/walk-page/windows.mjs` and `tools/walk-page/windows/` from `feature/walk-page-third` first).

Look first at `pictures/on-the-boards.jpg`, `pictures/straight-down.jpg` and `pictures/round-the-corner.jpg`.

## Why a bell

The headland stands between two courses, and in fog a ship hears nothing of it until she is on it. From the top one cannot get down, no boat can lie under it, so whoever wanted a bell there had to walk to it. That is a reason a stranger understands on sight, and it gives two players something to do for each other: one rings, one steers by it. The niche halfway has a bench for two.

## What happens on it

- **It looks as if it would break, and never does.** A board gives at most a finger's breadth, creaks by its age, lets dust fall; a pebble rolls off the first time its board is stepped on and falls for two and a half seconds. There is no number anywhere for a board that fails, and nothing is rolled.
- **The other one is felt.** The beams sink under whoever stands on them, so the next board moves too.
- **The edge holds whoever only strays**, and lets go of one who walks straight at it for half a second. The fall lasts 2.4 s, ends 5 to 9 m from the rock in deep water, and from anywhere one is back on the landing's stone in 12 to 63 s of swimming.
- **Wind and rain:** the red cloths on the first pins hang, flutter, then stand straight out: that is the sign. In a strong wind one is pressed toward the edge unless a hand is on the chain; in a storm nobody goes a step without it, and slowly. The wind puts nobody over. Rain makes the boards slick (a quarter slower). The walk's gusts are its own, run by the clock so that they can be foreseen, on the sea's steady wind (`SeaWeather.Wind`). That wind has neither the sky's gusts nor the island's lee, so a walk on the sheltered side is as windy as one in the open: accepted for now.

## The photographs

Seen on Wikimedia Commons; `pictures/beside.jpg` lays three of them beside our own pictures (that one file is therefore CC BY-SA 4.0).

| Photograph | Author, licence | What was taken from it |
|---|---|---|
| [Kingspath](https://commons.wikimedia.org/wiki/File:Kingspath_-_panoramio.jpg), the Caminito del Rey before its mending | Dreol, CC BY-SA 3.0 | a thin line on a great plain wall, few slanting props, the long shadow under it, streaks |
| [明月峡古栈道遗址照片](https://commons.wikimedia.org/wiki/File:明月峡古栈道遗址照片.JPG), the gallery road in Mingyue Gorge (rebuilt) | Nekitarc, CC BY-SA 4.0 | beams in holes, props from lower holes, how it goes round the rock |
| [长空栈道 (1)](https://commons.wikimedia.org/wiki/File:长空栈道_-_panoramio_(1).jpg), Mount Hua | dayu490301, CC BY 3.0 | the forged chain's long links, the red ribbon tied on it, pale worn rock |
| [长空栈道](https://commons.wikimedia.org/wiki/File:长空栈道_-_panoramio_-_zhanyoun.jpg), Mount Hua | zhanyoun, CC BY-SA 3.0 | the drop beside it |
| [Laojun Mountain cliff plank road 01](https://commons.wikimedia.org/wiki/File:20260819_Laojun_Mountain_cliff_plank_road_01.jpg) | 祝鱼贵, CC BY-SA 4.0 | how such a walk goes into fog |

None of them shows the old boards of Changkong close by from above; no free one was found. The boards were made from the user's words.

## The rounds

1. Whole and rough. The chain was red, the wood black, the rock like cracked mud, the stacks like pots.
2. Lines like worms in the rock; the hollow's mouth in steps, a hole in its floor.
3. Evening, fog and storm. Saw teeth along the slabs; a stretch where the boards stood more than a metre off the rock.
4. Slabs that meet softly, boards up to the rock. The tests found gaps pinched shut, beams too far apart, boards that hardly creaked.
5. Boards in bays that end on one beam, as real ones do: the gaps are right by their making (2 to 8 cm).
6. Six strangers. All the wood had been lit upside down, which is why it was dark and the holes white; a greater bell, wedges at the beams, darker steps.
7. Laid on the game's own broken rock, and gentler over jagged places.

**The strangers** (six readers with no knowledge of the game, four pictures each, round 5): all six wanted to go there on seeing it from the boat. "Would you go on?" five yes, slowly; one only where the chain is near. "Does it hold?" none was sure, four would not trust it. That is what was asked for. What they found fake first: the beams seemed to touch the rock and not go in (mended), the bell looked like a lantern (mended), the path up looked painted on (better), rocks at the water like domes (better). They have not seen it since.

## In the game

**Since brief 703 it stands in the game behind `-plank-walks`: `docs/research/looks/plank-walk-in-game/README.md`. What follows is how it was at 700.**

Plain C# in `unity/Assets/Boat/Scripts/LandPlan/PlankWalk/`, 23 tests (`core/Tests.Landplan/PlankWalkTests.cs`). **Nothing in the game calls it yet: there is no switch and no Unity part.**

| File | What it is |
|---|---|
| `PlankLine` | the line along a cliff; everything is told by along, up and out |
| `PlankWalk`, `PlankWalkBoards` | the walk laid on any rock from a seed |
| `PlankShape`, `PlankPieces` | its drawing in three forms |
| `PlankSolid` | what a body meets: one closed slab from inside the rock to the edge, so nobody is caught at a gap |
| `PlankTread`, `PlankWind`, `PlankFeet` | what boards, wind and the edge do |
| `PlankSites` | which cliffs can hold one |

**Cost** (triangles): near, all six stretches of 13 m 69,600, the two or three close by 23,000 to 35,000 in as many draws; farther off 6,900; from the sea 498 in one draw. Not measured in Unity.

**Which islands:** islands over 40 m high were asked by their heights (`islands plank-sites <world>`): a walk is laid, walked from end to end and stepped off every two metres. Then some of each world's nearest were asked again on their cliffs as the game breaks and draws them (`islands plank-rock <world>:<key>`), which is what counts.

| World | Hold one by their heights | On the broken rock, of those asked | Nearest that holds on the broken rock |
|---|---|---|---|
| 1 | 26 of 130 | 7 of 10 | 537067584, pines, 25 km |
| 2 | 19 of 120 | 3 of 4 | 537198560, jungle, 16 km |
| 3 | 11 of 94 | 3 of 4 | 536150048, cone, 38 km |
| 4 | 18 of 118 | 3 of 4 | 537591728, bird mountain, 42 km |
| 5 | 21 of 110 | 3 of 4 | 536281024, bird mountain, 38 km |
| 6 | 15 of 129 | 3 of 4 | 536281120, bird mountain, 32 km |
| 7 | 15 of 109 | 2 of 4 | 536543136, jungle, 40 km |
| 8 | 26 of 141 | 3 of 4 | 536674304, bird mountain, 12 km |

## What is not right

- **Not in the game**, and not seen on a game cliff: the page's cliff is shaped by hand. On the broken rock only walking and falling were asked; how it looks there, and whether a way leads up to it, nobody has looked at.
- **The niche and the hollow must be cut out of the rock.** `PlankWalk.Cut` says where; the broken cliffs have no way yet to be given such a cut. Until then a game's walk has its bell and no hollow.
- The search asks for no landing within a swim and for no way up from there.
- The second walker is a plain figure without a face; its feet step where they step, not on boards.
- Rock very near the eye is soft, and the far end of the headland is rough from the sea.
- Frames a second on a real card were not measured; the cliff alone is 500,000 triangles on the page.
- The sounds are made from numbers and nobody has heard them; they were not compared with the game's own.

## What comes next

1. A switch and a thin Unity part, on one island (world 2's jungle or world 8's bird mountain), over `PlankSolid` as collider; then pictures there.
2. A cut in the broken cliffs for the hollow and the niche.
3. The steps from the water by brief 699's kit, and a landing chosen with the site.
4. The bell heard at sea: how far, in what fog, and that it rings for everybody.

## The checks

23 of 23 tests; all 88 assemblies compile as Unity would; all 11 of the page's shaders draw by Direct3D 11; `play.mjs` finds nothing wrong. Two things are red and come with `stack/play-full-speed-6`, not from here: the lint's five errors are shader lines over 200 characters in `Sky/Shaders/` (`Afterglow`, `BrokenOvercast`, `OvercastEvening`), and `tools/crossing/crossing.test.mjs` fails on `Sea/Breakers.cs`, line 68.
