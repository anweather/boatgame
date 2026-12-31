# READY to judge: the people, seen from close by (#562)

**Look first:** [who sells fish in the chalk city](street-chalk-2.jpg), [the giant's back](street-giant-1.jpg), [the stilt city](street-stilt-1.jpg), [the chalk city's market](street-chalk-1.jpg): today above, new below. Then twelve of each city at 3 m: [salt](twelve-salt.jpg), [bone](twelve-bone.jpg), [birds](twelve-rookery.jpg), [hulks](twelve-hulks.jpg), [chalk](twelve-chalk.jpg), [cone](twelve-cone.jpg), [giant](twelve-giant.jpg), [stilts](twelve-stilt.jpg), [caps](twelve-cap.jpg), [the castle](twelve-castle.jpg); and [hands and faces at 2 m](at-two-metres.jpg).

**Every picture is the test bench's. Nothing was opened, timed or walked in Unity.** The code compiles as Unity would compile it.

**Start it:** `-city-clothes`, with any great city (`-city -city-at chalk:6 -squares-lived-in`). Off by default; without it the cities are as today. The castle's change has no switch.

## The pegs were the game's own

The bench was right. `CityPeople` draws plain pegs in one cloth in all nine cities. The people made for them on an earlier day (`149-nine-peoples`: 71 outfits by trade) lay in the repository and nothing in the cities read them. Two things the bench had wrong are mended: it gave everybody one skin, and it left out the tools workers hold.

## What was wrong, and what is now

| Worst first | Now |
|---|---|
| White hats floating over the hair | They were **fleeces**: a third of the castle's women were the chalk city's fleece carrier, whose load is part of her figure. Taken off. In the cities a load is shown only while it is carried |
| One city, one person | 7 or 8 outfits a city, by trade and age, each in 8 looks: other skin, hair, shade of cloth. The poor wear it faded. One in four does not wear their trade's clothes. The castle has 13 kinds of dress, was 8 |
| Empty hands, eyes on nothing | Rake, crook, paddle, pail, rope, lamp, plank, basket, tray or a load on the head, by trade. Those who stand together turn to each other and talk; some look at you. A new thing to do every 11 s |
| Hands and faces at 2 m | The whole figures, with faces; fingers shut round what they hold |
| Feet | A step is as long as the way gone (a test holds it). Boots and sandals stand on their soles: they sank 1 to 3 cm |
| Rows | At work and at stalls each keeps their own distance and turn; two in wide hats make room |

## What it costs, counted, not timed

One person in the nine cities: a peg is about 520 triangles to 45 m, then 48. New: 5,200 to 7,900 for the nearest six within 5.5 m, 1,500 to 2,000 to 13 m, **430 to 45 m, 44 beyond**; what the hands hold is 60 at most from 13 m on. So at 30 m nobody costs more than today.

| View, everybody in 150 m | Triangles today | New | Draws today | New |
|---|---:|---:|---:|---:|
| Chalk, the stalls | 20,652 | 25,950 | 138 | 25 |
| Chalk, the fish stall | 17,828 | 41,518 | 155 | 32 |
| Stilts, by the wall | 20,524 | 32,696 | 158 | 31 |
| Giant's back, the ropes | 17,678 | 52,659 | 128 | 29 |

**A whole view has more triangles than today**, all of it from those within 13 m; draws fall to a fifth. Shadows are not in the table. A city's people are one file of 0.7 MB (6.3 MB for the nine), read when the city is laid. In the castle a person at 30 m is 1,643 triangles in the middle, was 1,646; five more kinds of dress are up to five more draws and five more sets of moves in memory.

## Not right yet, worst first

1. **Not seen in Unity:** the fading in and out, the shadows, the frame.
2. **Faces are still.** Nobody in the nine cities blinks or moves the mouth, though they talk. The villages' near people do.
3. **The castle's people at 30 m cost four times a city's.** They, and the villages, could use the 430-triangle figure.
4. **One trade at one place is still much alike**: three of the giant's rope walkers side by side wear one cut in three shades. Each outfit has one face.
5. Hammers strike and ropes are paid out where there is nothing to strike or tie.
6. **Weather changes nothing they wear or do**: the cities' people are given fair weather every day.
7. The castle's and villages' booted people still sink 1 to 2 cm.
8. The hollow, the peak and the towns kept in files (`TownFolkMade`) were not touched; those towns' plain figures remain.

## What comes next

- The PC: one market with and without `-city-clothes`, by day and after dark; the frame, and whether anybody pops at 5.5, 13 or 45 m (`CityFolk.NearTo`, `MiddleTo`, `LessTo` are the numbers to lower).
- Then blinking and talking mouths for the nearest six, and the light figure for the castle.

## How it is made

`CityWardrobe` (a city's file), `CityActs` (who wears and does what: a row an outfit), `CityFolk` (where, turned to whom, how near), `CityFolkDrawn` (the drawing); `core/PeoplePosed city-kept <near shapes> <cities>` packs the files, the near shapes by `city_game.py near`; `making/city_sheet.py` draws the sheets; the streets are the ashore bench's `--city lived --clothes`.

**Checked:** `core/Tests.People` (all), `core/Tests.Castlelived` (all), `CommandLine` and `SameWorld`'s tests, lint, and `unity-compile` with the crowd's shader. `core/Tests.Castletown` too. Not run: the islands' long tests.
