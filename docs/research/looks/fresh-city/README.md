# A great city from scratch, land first (#1792, brief 505)

**Look first:** the page on the branch `pages/fresh-city` (`index.html`; it needs a web server, nothing is online): press "Watch it grow", then walk from "The landing". Or [today's way beside this one, by day](pairs-noon.jpg) and [at dusk](pairs-evening.jpg), and [the city from above](above.jpg).

## The verdict

**Easier: yes. Better: yes, by eye and by nearly every number.** I would make new great cities of the land kinds this way. All pictures are the test bench's. Nobody has seen it in Unity, and only the chalk city is made.

**Why it is easier.** Each step finds the last one finished. The ground is made for the houses before a house stands, so no step mends an earlier one. The whole planner is 2,254 lines in 13 files. In today's planner the files that lay a city and correct it are 43, with 8,944 lines. Those serve nine kinds of city, mine one, so the true gap is smaller.

**Why it is better.** Streets follow the hill and hold you between houses. The hall is seen from almost every street. The hill between the rows stays green, because levelling it was not worth the work. The first drawing at eye height already looked like a town.

## The two ways on the same worn island and harbour (seed 18)

| | today | land first |
|---|---|---|
| homes | 120 | 113 |
| homes over 1 m from their street's edge (today aims at 2 m) | 119 | 0 |
| retaining wall | 1,523 m | **2,108 m** |
| earth dug, raised | 901,000 and 53,000 m³ | 16,000 and 16,000 m³ |
| street steeper than 1 in 5; steeper than 1 in 2.2 | 556 m; 360 m | 117 m; 0 |
| dead ends with nothing there | 3 of 7 | 0 of 3 |
| corners with nothing there | 40 of 95 | 1 of 29 |
| street with houses on both sides; on one at least | 8%; 27% | 19%; 58% |
| from a door to water, the worst | 190 m, 2.4 min | 62 m, 0.8 min |
| from a door to the market, the worst (the middle one) | 427 m, 5.5 min (112 m) | 284 m, 3.6 min (**187 m**) |
| triangles in a picture, mean of eight, ground left out | 454,000 | 262,000 |
| seconds to lay | 12 | 2.8 |

Today's way is better in two rows, in bold: it needs less wall, and half its homes lie nearer the market. Almost all its digging is its first step, which levels the whole hill in terraces. How each was counted, and the town checklist line by line: [measured.md](measured.md).

## Parts that could not be used as they are

1. **The island's shape** took no worn ground. It has one small opening now (`IslandShape.given`, `givenWet`), off for everybody else.
2. **The plan record** (`CityPlan`) is what the paving, squares, houses and people read. I fill it by hand; that worked without a change.
3. **The squares' shelves and today's laying of street beds** want the finished plan first. I level the courts myself and hand over street beds and walls ready made.
4. **The cut faces** came out spiked where a terrace is cut. I hold every cut with a wall instead.

## Let go, or keep

- **Could go**, once every kind is made this way: those 43 files. Cities already in saves would lie elsewhere, so somebody must decide that.
- **Keep:** the plan record, the wall, paving, squares, houses, people.

## The seven other kinds that have streets, and the hulks

Steps 1, 2 and 4 are the same for all with ground of their own. Each kind needs its own reasons for districts, its own form of row, and its own look at the pictures.

- **Nearest:** the cone (the terraces are nearly its own), the caps, the bone city (one spine street).
- **More work:** the cliff city (galleries), the white grid (dikes on flat ground, little to wear).
- **Another first step:** the giant's back is not worn by rain, and the stilt city stands in water.
- **The hulks** have no land. Today's way is right for them.

This took me an hour and a half for the first, the page included. From that I guess half an hour to an hour of a worker's time for each near one, twice that for the harder ones. Unity, and the user's own eye, come on top.

## Not right yet

- **The city's wall** is in the plan (1,051 m, one gate), but I see it in no picture. I did not find out why.
- **Nobody has been indoors.** No room was looked at and no body was walked through the doors. On the page, feet get along every street.
- The children's greens are bare brown earth on the bench.
- Small gaps of grass where some ways meet; loose slabs by the wall beside the hall; bushes in the shallow streams; palms on a chalk island, as today.
- The poor rows and the works are one street deep, and Quay Street has few houses: the slope there is steep.
- The streams' water is drawn by the bench and the page only.
- **One other island was drawn, a third only tested.** On seed 23 today's way chose another harbour, 475 m off, so only seed 18 is compared.
- Two tests fail that failed before this work, on the joined branches: `OnlyTheChalkCityIsPavedSoFar`, and `EveryStreetLiesLevelAcrossAndNoGroundStandsAboveOne` for the chalk city.

**For the user to decide:** is this the way for new great cities? If yes, which kind next (I would take the cone), and do the cities already in the world stay as they are?

**Make it again:** `node tools/fresh-city-page/make.mjs <folder>`; pictures: `node tools/ashore-bench/bench.mjs draw 18 fresh <folder> --city lived --houses --plants --eyes f1,f2,f3,f4,f5,f6,f7,f8` (`freshtoday` for today's way).
