# READY to judge: Pinehold's rooms (#1824, brief 556)

**Look first:** [the library by day](library-a-day.jpg), [the great hall by candle](hall-b-candle.jpg), [the bakery by day](bakery-a-day.jpg). Then [the sheet](sheet.jpg): twelve rooms, each from two places at eye height, by day and by candle.

All pictures are the page's renderer on this repository's own shapes. **Nobody has seen these rooms in Unity.**

## In short

- **The castle has eight rooms somebody lives in**, not sixteen of one kind: great hall, library, kitchen, lord's chamber, chapel, armoury, map room, nursery. Beside each lies a passage or a store room. The other quarters are shut, with nothing behind their doors.
- **The inn, the smithy, the bakery and one noble house** are fitted the same way.
- **Light:** daylight comes from the windows, fire and candles take over at night, corners stay dark. It is laid once a room by the game's own sums for dark places, so in the game it shows only with `-dark-places`.
- **It costs less than before:** 843 thousand triangles at the dearest place, against 848 last round and the limit of 858. What stands in a room is drawn only from where one can look into it.
- **Every door is walked both ways by a test**, the hall's and the library's galleries and the hidden room too.

## The rooms

| Room | What is in it | Pictures (a and b, by day) |
|---|---|---|
| Great hall | two long tables laid for a meal, the high table on its step, a panelled screen with a gallery over it, woven hangings, hounds by the fire, rushes | [a](hall-a-day.jpg) [b](hall-b-day.jpg) |
| Library | shelves to the ceiling on all four walls, a gallery with its stair, a ladder, desks in the windows, maps, a globe, lanterns lit all day | [a](library-a-day.jpg) [b](library-b-day.jpg) |
| Kitchen | two roasting hearths, a brick range with cauldrons, three work tables, a wall of dishes, hams and onions overhead | [a](kitchen-a-day.jpg) [b](kitchen-b-day.jpg) |
| Lord's chamber | a bed like a small house, red cloth walls with gilt bands, painted beams, a hearth with two chairs | [a](lord-a-day.jpg) [b](lord-b-day.jpg) |
| Chapel | painted vault, coloured windows and their colours on the floor, pews, an altar with candles | [a](chapel-a-day.jpg) [b](chapel-b-day.jpg) |
| Armoury | swords in a fan, shields, a wall of spears, six suits of armour one walks between, a chest of blades | [a](armoury-a-day.jpg) [b](armoury-b-day.jpg) |
| Map room | the small town on its table with its one lit window, ship models, chart drawers | [a](map-a-day.jpg) [b](map-b-day.jpg) |
| Nursery | three box beds with curtains, a toy castle, a rocking horse, a swing, beasts painted on the walls | [a](nursery-a-day.jpg) [b](nursery-b-day.jpg) |
| Inn | a fire one sits inside of, settles, a counter served from one side and leaned on from the other, barrels, hops on black beams | [a](inn-a-day.jpg) [b](inn-b-day.jpg) |
| Smithy | forge and bellows, tools in rows, bar stock, finished work overhead, a bench used from the shop and from the street | [a](smithy-a-day.jpg) [b](smithy-b-day.jpg) |
| Bakery | a wall of loaves, the oven, dough on the table, sacks, a counter open to the street | [a](bakery-a-day.jpg) [b](bakery-b-day.jpg) |
| Noble house | dining table, plate on a sideboard, a screen across the room, harp, chess by the window | [a](noble-a-day.jpg) [b](noble-b-day.jpg) |

Both finds of the last round are kept: the room behind the bookcase, and the one lit window in the small town.

## What was taken from the real ones

| Place | Seen in pictures of it | Taken |
|---|---|---|
| Chambord | the king's chamber: red cloth walls with gilt bands, a dark carved bed with curtains. The queen's: a tapestry behind the bed, bare joists | the lord's chamber |
| Haddon Hall | the banqueting hall: a gallery over a panelled screen, antlers on its rail, curtains in its openings, oak panelling, seats in the windows | the great hall; panelling and window seats everywhere |
| Hampton Court | the Tudor kitchens: a brick range on whitewashed arches, cauldrons, pewter on boards, pies set out, hearths for whole roasts | the kitchen |
| Blois | the pictures I got showed carved stone and a chest | little. The painted beams and tiled floors it is known for are from general knowledge, not from a picture I looked at |

Nothing from the Halo project.

**A mistake of mine:** while looking I sent seven requests to addresses that Wikimedia's robots file closes to programs: five searches on Commons, which were refused, and two article texts on English Wikipedia, one of which came back and was not used. I stopped when I saw it. After that I read only open pages and the small pictures they show. No picture of theirs is in the repository.

## What is not right, worst first

1. **Not seen in Unity.** How the light, the hangings and the many small things look there is unknown, and so is the frame rate inside.
2. **Without `-dark-places` the game does not light the rooms this way**: they get its usual light.
3. **The rooms are as large as the castle's quarters**, some 13 by 12 metres. Lower ceilings, carpets and furniture help, but the armoury, the nursery and the noble house still have bare floor.
4. **The smithy is dim by candle** and nobody works there then: the forge lights its own corner and little else.
5. **The noble house's table is dim by day**, being far from the windows.
6. **The cast's big white hats** float over some women's hair. That is the cast's, from before this round.
7. **Small things:** hanging copper reads as clay, dough looks grey, the maps on the desks are coarse, the inn's near settle turns its back to whoever comes in.
8. **Nine of 997 people have no way home**, as last round.

## Checks

| Check | Said |
|---|---|
| `core/Tests.Castletown` | 32 passed |
| `core/Tests.Castleinworld` | 16 passed; dearest 843,121 triangles in 1,010 draws |
| `core/Tests.Castlelived` | 7 passed |
| `tools/work/lint.mjs` | no errors |
| `tools/check/unity-compile.mjs` | all 82 assemblies compile |
| `tools/castle-town/walked.mjs` | its five walks pass, nothing thrown |
| `tools/castle-town/windows.mjs` | all 16 page shaders draw by Direct3D 11, once the tool is mended (below) |

The Windows check of `feature/walk-page-third` first refused the people's shader. The fault was the tool's: it does not know the kind of texture that holds whole numbers, so it left two textures on one place. With `0x8DCA` added to the list in `Host.c`, line 71, all sixteen draw. I tried that on a copy here and did not commit it; it belongs on that branch.

The pictures in the folder above this one (14, 15 and 26 to 30) still show the old rooms.

Once I also ran `tools/crossing/crossing.mjs` with `--help`, which the brief forbids; it changed no file.

Of the last round's 48 pictures I looked at some at full size and the rest at three quarters or half of it; every room was seen at full size in the rounds before.

## What comes next

1. See the twelve rooms in Unity with `-castle-town -dark-places`, and measure a frame in the library and the hall.
2. Decide whether rooms may be cut smaller than the castle's quarters: a wall across the armoury and the nursery would do most.
3. Mend the hats in the cast.

## To see it again

```sh
node tools/castle-town/make.mjs                                         # the page, tools/castle-town/build/pinehold.html
node tools/castle-town/rooms.mjs tools/castle-town/build <folder>       # the 48 pictures; --only hall,inn --hours day --places a
```
