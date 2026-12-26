# Far houses that look like the near ones (#1766, part B)

**The village at home meets the eye's bar; a city's houses are better but do not, least of all from 600 m.** Nothing here has been seen in a
build: the pictures are the kit bench's (the game's own kit shader, no Unity), the code compiles as Unity compiles it.

Look at `home-twice.png` first: each row is the whole house, what stood for it before, and what does now, under three suns, twice as large as on a
2560x1440 screen. `home-life-size.png` is the same at its true size, all ten houses; `bone-city-*.png` three houses of the bone city;
`what-lies-between-round-house.png` whole, now, and three times the difference.

## What was wrong, worst first

1. **From 300 to 600 m the five round huts had no walls at all**: the old village's cone of thatch hung in the air. Their old walls are taken away
   when the new houses are laid, and nothing had been put in their place. The same cones, 4,728 triangles each, were drawn unseen inside the new roofs.
2. The canoe shed and the sail house were a floating ridge, no posts; the houses on stilts stood on nothing.
3. In the city from 150 m the doorways were pale walls; from 600 m an arch was a tent.

## The measure (`node tools/kit-bench/levels.mjs home <folder>`, a minute)

| From its four sides, three suns | outlines overlap, before | now | a side's mean colour off, before | now |
|---|---|---|---|---|
| Home at 300 m | 0.42 | **0.92** | 52 % | **4.8 %** |
| Home at 600 m | 0.58 | **0.92** | 56 % | **6.2 %** |
| Bone city, plain at 150 m | 0.97 | 0.97 | 24 % | **13 %** |
| Bone city, block at 600 m | 0.76 | **0.86** | 32 % | **13 %** |

- **The 3 % asked for is not reached everywhere:** at 300 m about a third of the village's sides are within 3 %, two thirds within 5 %. The most is 20 %,
  the open houses, whose hung sails and loom are left out.
- From 35 degrees above, the village is 10 % too dark (15 % off in colour): near thatch shows a flying eye its bright tops and a sailing eye its shaded
  ends, and one face can only do one. It is weighed for the sea and the ground.
- The city was measured without the dark squares the game lays in its doorways. "Before" for the round huts' thatch is drawn by the kit's light, not
  the trees' it has in the game, so its colour is a guess there; its outline is not.

## What is done

A cheap shape comes from the same recipe (rim, roof, posts), and is **painted from the whole house**: both are looked at from all round, and each dot gets the
colour that throws back what the whole one does, over twelve suns. The village wears one picture (512 by 512, 1.4 MB with its smaller sizes); a
city's faces take tones from one table, so its levels are one draw a tile as before.

| Triangles | before | now |
|---|---|---|
| Home's houses and great tree, 300 to 600 m | 43,472 | 22,162 |
| the same, past 600 m | 20,152 | 22,162 (+10 %) |
| the houses alone, past 600 m (the tree is the other 19,756) | 396 | 2,406 |
| Bone city, plain / block | 425,838 / 2,494 | 425,838 / 2,726 (+9 %) |

The tenth is kept by the level as it is drawn, not by each house. Making it costs a worker about 2 s of one core at the start (ten houses side by side) and a
bone city about 9 s of one core as it is laid; the main thread waits for the village's shapes, so **the start should be timed in a build**.

## The lines

None changed. At home both farther levels are now one mesh, so nothing changes at 600 m. The village measures as well at 150 m as at 300, so its line could
come in to 150 m and save some 250,000 triangles between; the city's block line is the one that is wrong. Worth deciding: some 60 triangles a house there
(15,000 a city, within the 20,000 `lod-standins.md` allows) in place of ten would let it wear a picture and an arch as home does.
