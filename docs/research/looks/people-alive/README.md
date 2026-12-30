# READY to judge: the people alive, everywhere (#566)

**Look first:** [the city above the clouds](town-peak-hanging.jpg) and [the fjord town](town-fjord-town.jpg), today above, new below; [the white grid at work and in the rain](alive-salt.jpg); [a chalk street today, new and in the rain](street-chalk.jpg); [eight pictures of its market](market-film.jpg); [a face that talks and one that blinks](talking-giant.jpg).

**Every picture is the test bench's. Nothing was opened, timed or walked in Unity.** The code compiles as Unity would compile it, the changed shader too.

**Start it:** `-city-clothes`, off by default, with any great city or `-town fjord-town`, `-town peak-hanging`, `-hollow`, `-cap-town`. One thing changes without it: a rake or broom at work rests on the ground (it reached 40 cm into it).

## Where the game still drew a plain figure

| Place | Now |
|---|---|
| Towns kept in files with people: fjord town, city above the clouds (hanging side, crown, the stops on the way up), salt, chalk, bone, cone, giant's and caps' landings | Dressed, each by its place's wardrobe; they stood frozen, now they live |
| The fjord town had no wardrobe | A new one of eight outfits: knitted wool, oiled fronts, red caps |
| The city in the cave | It wore its own clothes but stood as statues; the same clothes, alive |
| The caps' town in the sailing world (`-cap-town`), awake and asleep | Dressed. It has a drawing of its own and was on nobody's list |
| The yard round a ship on the slip; the ship's own hands at her lines | Dressed, the yard in its city's clothes, the hands in home's |
| The home village and the castle, past 45 m in a crowd | Their own clothes, 44 triangles |
| The city under the sea | Never had pegs: its people are its own |
| Another player's body past 150 m | Left: it stands for a player, not a townsman |

The stilt, hulk and rookery landings and the six ground villages have nobody in them today, so nobody to dress; their wardrobes are chosen for when they do.

## What else is new

- **Faces:** the nearest six blink, and whoever talks moves the mouth.
- **Work:** a hammer comes down on a plank on a trestle, a scraper on a hide, a rope runs from a block to its coil, a rake draws in salt or hay, a basket is packed on a table. Who works stays at one thing in one place; with no room before them they do something else. In the kept towns nothing is added: they have their own things.
- **Rain:** cloaks of each city's own stuff, a hood for whoever has no broad hat, each at their own moment. The city's day now knows its weather: at noon in the chalk city 226 people are out instead of 357, walking at 3.0 m/s instead of 2.1. In wind and cold some wear the cloak with no hood.
- **No two of one cut within 6 m:** none among 1,085 people in nine towns, nor in a test crowd of 200 in each wardrobe. A cut is an outfit with or without its hat.
- **The castle's and the villages' people** past 13 m: about 430 triangles, was about 1,650. Their boots stand on the ground.

## What it costs, counted, not timed

| View in the chalk city, people within 150 m | Triangles today | New | Draws today | New |
|---|---:|---:|---:|---:|
| Among the stalls | 27,316 | 64,708 | 172 | 37 |
| Before the stalls | 24,978 | 39,553 | 153 | 33 |
| By the hammerer | 16,824 | 44,437 | 141 | 33 |
| Among the stalls, in the rain | 14,860 | 34,897 | 103 | 25 |

**A whole view has up to 2.6 times today's triangles, nearly all of it from people within 13 m.** At 30 m nobody costs more than today: at most 586 with a tool and what they work at, cloaked or not, where a plain figure at work was up to 614. Nearer than 13 m a cloak adds up to 190. Shadows are not counted. The thirteen wardrobes are 9.8 MB on disk, the lighter figures 0.13 MB.

## Not right yet, worst first

1. **Not seen in Unity:** the frame, the shadows, people changing figure at 5.5, 13 and 45 m, and the shader's new form for faces in a build.
2. **A cloak is there from one frame to the next.** Nobody is seen putting it on. It is stiff, bell-shaped and does not blow.
3. **Shelter is going home.** Nobody waits under an awning; some still sit on a bench in the rain. The day knows rain by the hour, so a short shower brings out cloaks and sends nobody in.
4. Past 45 m nobody shows a cloak, and whoever carries a load on the head shows none past 13 m. A few near bodies come through a cloak: lifted elbows, and the cave people's stiff collars most.
5. In the kept towns a worker's hands may move over nothing: the place says "works", not at what.
6. What is worked at stands where there is free ground before the worker; it may stand close to a bench or stall.
7. At 13 to 45 m a hand is a stump and faces are blank.

## What comes next

- The PC: one market by day, in rain and after dark, with and without `-city-clothes`; then `-town peak-hanging`. `CityFolk.NearTo`, `MiddleTo`, `LessTo` are the numbers to lower.
- Then waiting under awnings, and a cloak that is put on.

## How it is made

`unity/Assets/Boat/Scripts/People/CLAUDE.md`, "People alive", says which file does what and how to add a place or a wardrobe.

**Checked:** `core/Tests.People` (all 279), `Tests.Castlelived` (all), 292 tests of `Tests.Islandmaker` (the crowd, the talk, doors, towns, squares, the cave), the command line's and `SameWorld`'s, lint, and `unity-compile` with `CrowdPerson`. The older Windows and Mac compilers take the shader too. Not run: the islands' long tests.
