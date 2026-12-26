# The great cities' houses from far off (#477)

**Past 600 m a city's houses now read as the houses they are: an arch an arch, a dome a dome, two huts two huts, every doorway dark. Their outlines meet the
aim (0.92); their colours do for about half the ordinary houses of the other cities, and not yet for the bone city's (9 to 10 % off, not 6).** Seen on the kit
bench only (the game's own kit shader, no Unity); the code compiles as Unity compiles it. **No build has been seen or timed.**

Look first at `street-600-m-four-times.png`: twenty houses of the bone city's kinds at the line, whole, now and before (`-life-size` at true size).
`street-150-m-life-size.png` is the nearer line, `bone-city-twice.png` five houses, `other-cities-four-times.png` the other eight cities.

| From the four sides, three suns | outlines overlap, before | now | a side's mean colour off, before | now |
|---|---|---|---|---|
| Bone city's houses, huts, workshops, past 600 m | 0.85 | **0.95** | 15 % | **10 %** |
| The other cities' inns, workshops and shops, past 600 m | 0.80 | **0.94** | 34 % | **6.5 %** |
| Bone city's, 150 to 600 m | 0.98 | 0.98 | 14 % | 10 % |
| The others', 150 to 600 m | 0.96 | 0.96 | 15 % | 8 % |

Houses weighed as Mawas has them; "others" leaves out the hulks and the fish landings. From above: 0.93, and 10 % and 7 % off.

## Which miss the aim past 600 m

- **Both met (12 of the 55 measured):** chalk inn, workshop, fishmonger; cone workshop; salt inn; giant inn; stilt workshop, fishmonger; cap inn; rookery inn, workshop,
  fishmonger. The bone baleen maker misses by a hair (6.1 %).
- **Outline met, colour not:** every rib house (7 to 13 %), one kelp hut (9 %), the bone workshop, oil store, screen-house and bone store; chalk wool hall; salt, giant
  and cap workshops; stilt inn (6.2 %).
- **Outline just under (0.88 to 0.91):** three kelp huts (their thin awning posts are gone; the twin huts are also 14 and 18 % off), bone inn, oil seller, bone carver, cone inn, cone fishmonger.
- **Neither, and sixty triangles will not do it:** what is mostly air. The spine slip (0.15), the bone garden, rib hall, drying racks, rib market, try-works, open
  fishmongers, every fish landing, the windmill, everything of the hulks. All but the garden's outline (0.43 to 0.33) are better than they were.
- The other cities' remaining kinds (about 110) are never laid from their recipes in the game: those cities' houses are plain blocks at every distance.

## The rest

- **Doorways:** the game's dark squares are counted in, in the measure and in the paint. Painted ones blurred to grey, so each is two triangles of its own.
- **Price of Mawas past 600 m:** 13,330 triangles (2,700 before), at most 66 a house, one draw a tile. The town walls, stairs and farms come on top: only Unity lays them.
- **Pictures:** 2.7 MB at most for the one city in play (Mawas, or the chalk city Tonos); all nine kinds together 9 MB, never held at once.
- **Making it:** 21 s of one core the first time a city is laid, against 13 before, on this machine (5 to 7 s on four cores; Unity is slower). It is then **kept on
  the disk** (3 MB) and read in 0.1 s. All on workers: the main thread never waits, and only hands the picture to the card.
- **The village** is the same to the bit.

## Found on the way, not changed

The cities' near walls carry no texture places, so mats, sails and cloth are drawn at 55 % of their colour, dock boards at 36 %, tarred wood at 3 %. The far houses now match
what is drawn. Mending the near walls would brighten every city: worth a task, and `KitFirstDots.cs` goes with it.

## What was proved

`Tests.Kit` whole (199), the city's and the kit's classes of `Tests.Islandmaker` (49), `HomeAfarTests`, the lint, Unity's compilers. The whole core set does not fit this machine
(it ran out of memory, and out of time). Nine tests of `Tests.Integration.Islands` (the inland plants, `OnOtherSeedsToo`) fail when run after the home village's, the same nine on
the branch this was cut from; the plants' four pass alone. One tools' test fails there too (`views/flying/film.mjs:41`).
