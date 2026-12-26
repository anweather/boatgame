# Every great city in its own colours (482)

**No great city is drawn in the stand-in's brown roof and cream wall any more, on any ground it can be laid on, from the street or from far out at sea.** No draw, no corner and no shader is added.
Seen on the kit bench only; the code compiles as Unity compiles it. **No build has been seen or timed.**

Look first at `grid.jpg`, `hulks.jpg` and `tonos.jpg` (before beside now, 1280x720 each), then `caps.jpg`, `cliff.jpg`; `all-noon.jpg`, `all-dusk.jpg`, `all-night.jpg` have every street.

## The mend

One rule (`CityColours`) in place of two copies of the faulty one: **the skyline from 12 km had the same fault.** It looks by the kit the catalog gives the city, then among the stones and plants of
the city's island, then the looks all cities share, then the island's wrecks (the hulks' walls are named for a wreck). A name found nowhere is said in the log. The test lays all nine on every ground they fit.

## By eye, beside the guides

- **White grid:** white walls, brown palm roofs, as asked. Off its home its plain houses are its island's stone (here rust red) beside salt-white shops; that is the older rule that a city builds of its own island.
- **Cliff city:** white fronts under pale tussock. On the organ pipes it is dark stone, roofs too, as its guide says.
- **The hulks, brought back twice:** black hulls (`Tarred` is a red-brown), and awnings of old dun sailcloth, for the new cloth was near white at noon.
- **Tonos, brought back:** its sunlit thatch is 10 % darker in the picture, near and far. It is a look of the great city's own: the straw itself is worn by the chalk homes on the islands, which may not change.
- **Cap city, for you to judge:** roofs and walls are one pale buff. Its table of materials says so; its line on colour says "red-brown caps". Left as the table has it.
- Dusk and night: nothing glares. Dark walls on dark ground hide their doorways (`all-night.jpg`).

## Far houses

They are painted from the recipes, so they follow. Colour off the near house, mean of the four sides at the line (`levels.mjs`, inn, workshop and where there is one the fishmonger; Tonos's windmill too):

| | 150 m, before | now | 600 m, before | now |
|---|---|---|---|---|
| Hulks | 6.1 % | 6.0 % | 12.4 % | **13.9 %** |
| Tonos | 2.8 % | **3.8 %** | 4.2 % | 4.2 % |
| Salt, cap, cliff (recipes untouched) | 2.6, 12.2, 2.5 % | the same | 7.4, 5.8, 2.3 % | the same |

The two that rose are darker surfaces: the difference itself is 26 before and 27 now of 255 for the hulks, 2 and 3 for Tonos.

## The flames and the ship

- **A town's flames: left.** By the code, near and far flames are both at the same 55 %, the level the towns' pictures were judged at. Mending one would make them jump. No new picture was taken.
- **The made ship: mended from afar.** Her plain cloths (furled sails, old canvas, a pennant) were at 55 % close to and at full light past 40 m. Close to in full light they glare, so the near ship is as
  it was and the far one now matches. Held by a test; the bench does not draw her far shape as the game does, so **there is no picture of it**. Her set sails are drawn by another shader and are untouched.

## What was proved

All 59 places of the list (the home village, the islands' villages, the towns) lay the same shapes in the same colours to the bit. The nine kinds' tests, the kit's, the ship's, and the city's classes touched;
the lint; Unity's compilers. **Seven tests fail, as they do on the branch this was cut from, with the same prints:** `SettlementMeshesKeptTests`, whose kept villages are out of date. The rest of the core set was not run.

The bench's ground is plain colours with no people or trees; `city-<kind>-<1 to 3>-home` is new and finds a world with the city on its home ground.
