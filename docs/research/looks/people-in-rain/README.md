# READY to judge: the people in the rain, and villages with people in them (#578)

**Look first:** [one market before, at the first drops, in the rain and after](market-through-a-shower.jpg): the old woman gets up, runs, waits with two others and sits down again; [cloaks, today, last round and now](cloaks-chalk.jpg); [five villages](villages-1.jpg) and [the rest with the landings](villages-2.jpg), by day and at supper. Then [the market today, last round and now](market-in-the-rain.jpg), [a cloak put on](putting-a-cloak-on.jpg), [in the wind](cloak-in-the-wind.jpg), [feet](feet.jpg), [near bodies before and after thinning](near-chalk.jpg).

**Every picture is the test bench's. Nothing was opened, timed or walked in Unity.** The code and the changed shader compile as Unity would compile them. The bench draws no falling drops; its pictures in the rain are lightened so that one can see them.

**Start it:** `-city-clothes`, off by default. Without it nothing here is made or drawn, but one thing: the six villages and three landings then have today's plain figures in them, where they had nobody.

## What is new

- **Cloaks are cloth.** They hang from the shoulders, fall in folds, lie close where the arms are down, darken from the shoulders as they soak, and move with the step and the wind. Somebody puts one on in three seconds, standing, sitting or walking. Whoever has a cape of their own keeps to that.
- **At the first drops people run for a roof,** each at their own moment: an arcade, eaves, an awning, the market hall, a tree. They wait with their face to the rain, arms folded, a hand out, a look up; some run with a board, a basket or a bale over the head. When it stops they go back to what they were at. A shower of a minute is enough.
- **Nobody goes on sitting in the open:** with no roof near, whoever sits gets up. One who is about to go anyway may not.
- **A stall is covered.** The keeper rolls a cloth over the goods, for any city's stall, laid over what really lies on it, and takes it off again after.
- **Boots and bare feet** have a round toe and a sole. No more triangles than before.
- **The villages are lived in.** Coast, fields, fjord, forest, mountain, tundra, valley, and the stilt, hulk and rookery landings: 6 to 21 people out at first light, 12 to 34 by day, 11 to 26 at supper, most with somebody by them, each at something: scraping a hull, hanging fish, twisting cord, carrying, talking, children playing, supper in a ring on the ground. In their place's clothes, the same for every player. Home's own village is not touched.

## What it costs, counted, not timed

| View in the chalk market, people within 120 m | Last round, times today's | Now, times today's | Triangles now | Draws today | Now |
|---|---:|---:|---:|---:|---:|
| Among the stalls | 2.3 | 1.8 | 47,533 | 172 | 37 |
| By the notice stone | 1.5 | 1.6 | 41,053 | 168 | 36 |
| By the hall, five people close | 2.6 | 1.8 | 44,786 | 162 | 35 |
| Outside the hall, among the stalls | 2.1 | 1.8 | 48,758 | 172 | 39 |

All in the rain. The worst of twenty-four counts, at the first drops, is 1.9 times. Last round had 70 people about in the rain, now 108: a short shower sends them under roofs and not home.

- A body close to had about 6,500 triangles and has 4,100; from 5 to 13 m it had about 1,650 and has about 1,300 with what it holds. What went first is what nobody can see: legs in trousers, a shirt under a cape. Faces keep theirs.
- A covered stall adds 384 triangles and one draw within 45 m; the table leaves that out.
- **When it rains** the folds of an outfit are worked out once on a worker, about 1.5 s and 1.6 MB each, six or so to a city. The dry places of the chalk city took 5 to 9 s on a worker, once, soon after the city stands.

## Not right yet, worst first

1. **Not seen in Unity.** The frame when the first cloaks come to the card, and the memory, want measuring.
2. **Most wait alone.** Of 66 who went under a roof in the whole chalk city in one shower, 16 had company. In the market it is twos and threes; in the streets each takes their own eaves, as each has only half a minute before their day calls them on.
3. **In the villages and the kept towns nobody runs for a roof.** They have cloaks, and go on as they were.
4. **Supper has nothing in the middle:** they eat round bare ground, no pot and no fire.
5. A sleeve or a wrist still comes through a cloak now and then, most in a hard wind or with a hammer in the hand.
6. Two players see the same people run to the same places only if both saw the rain begin. One who joins in the middle of a shower sees some waiting who for the other are not.
7. The tundra village has no picture: the bench worked on it alone for over a quarter of an hour, twice, and was stopped. Its people are counted and tested like the rest.

## What comes next

- The PC: one market with and without `-city-clothes`, dry and through a shower; then a village by day and at supper.
- A pot and a fire in the middle of supper, and the villages' people under their own eaves when it rains.

## How it is made

`unity/Assets/Boat/Scripts/People/CLAUDE.md`, "People in the rain", says which file does what.

**Checked:** all of `core/Tests.People` (324); of `Tests.Islandmaker` the crowd, towns kept, walked and with their hands, the villages' and landings' own, places and squares (358), and on the final code the new ones (`OrdinaryDayTests`, `UnderCoverTests`, `StallClothTests`, 22). Lint, and `unity-compile` for Windows and Mac, with `CrowdPerson`. **One fails, and failed before this work, to the byte:** `TownKeptTests` for `cap-landing`, whose file is 63.6 MB where the test allows 60.
