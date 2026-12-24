# The Evening Door in every world (#1625, D64)

The island the old song leads to, chosen by the user from three (`../new-home/by-hand/README.md`), put into every world:
the plain half. The look of its cliffs is not here (#1660).

- `coming-home.jpg`: the steps of coming home, from the ship's deck, the boat and the village.
- `charts/seed-1.png` to `seed-4.png`: home (sand, left) and the Door (gold) in four worlds; pale islands are the ones
  nobody lives on, white rings are cities, bright lines the trade ships' lanes, the two circles its empty and its quiet water.

## Where, and what gives way

42,000 m due east of home. Over seeds 1 to 60: no island within 3 km of its middle or in the 10 km of sea west of it; no
city, great site, lane or settler within 18 km. For that 117 islands of about 32,000 are gone and 36 stand a little aside;
a city stands elsewhere on seeds 6, 22, 33, 34 and 58; the most a lane grows is to 1.17 times its line. On seed 1 three
islands go; no city and no other island anywhere moves but one. `evening-door place 1 60` prints the rows, `evening-door chart
<folder> <seeds>` the charts.

"Nobody has it in sight" is kept to 18 km, where it stands 0.86 degrees high, not to the horizon (40 km), which no place in
the world could give: 53 of the 60 worlds had a city within 42 km of here. Nobody speaks of it anywhere.

## Its numbers, held by tests

| | |
|---|---|
| land, highest | 65 ha, 299 m |
| landing to camp; to the high place on the arch | 54 m; 13.5 minutes (1,216 m, up 266 m, steepest 0.64 over 8 m) |
| the row; water at her anchor | 203 m; 13 m, with room to swing |
| fresh water | a fall of 111 m; its stream a minute from the camp |
| level ground, for the village and as much again | over 90% of each |
| what grows | about 1,100 palms under 40 m, woods above, an open glade where the village will stand |
| the arch | 95 m over the water at its crown, at least 73 m of stone over the whole way in, 13 m of water |
| the ship under it | her truck is 23 m up; in the highest sea the game makes (crests of 12 m) 58 m to spare on the middle line; heeled 35 degrees she may be 25 m off it either side with 5 m to spare |
| the arch as shells | drawn 65,996 faces; the collider's 43,796, under 0.8 m off it, under 0.3 m where a person walks; far 8,396 |

## The wind (D2: a sum, with its sign)

Under the arch the wind along the way in blows 1.4 times as hard, the game's own most for a gust, and runs on as a tongue
240 m past the far end. The wind across it is stopped: with the wind from north or south the gap is still, and a ship
carries her way through or rows. Inside, the ring leaves a quarter of the wind at her anchor, but from the east, where the
neck is low, it comes in whole. The signs are the sea's own: dark ruffled water in the gap and the tongue, smooth water
behind the ring, both seen before a crew is in them. With an east wind she cannot sail in: row, or wait for the sea breeze.
Off the arch the wind has enough west in it to sail her in 0.78 of the evenings' hours (15 to 18 h; seed 2 only 0.42) and
0.87 of the dawns' (seeds 1 to 6, 30 days).

## The light

There are no seasons: the sun rises due east and sets due west every day, so every day is the day. The local hour is 4.2
hours ahead of home's (D57). A day is twenty minutes, so it is quick:

| from | the sun is in the arch | |
|---|---|---|
| 8 km west, on deck | 5.89 to 6.13 h | 12 s of play; the sun is wider than the arch, which is one bright hole |
| 2 km | 5.90 to 6.25 h | 18 s, over half the sun |
| 1 km | 5.90 to 6.41 h | 25 s, the whole sun |
| the landing | 17.24 to 18.11 h | 43 s, the whole sun |
| the village's fire | 17.40 to 18.11 h | 35 s, the whole sun |

At dawn it is seen only from a lane due west of the arch: 240 m either side of the line at 8 km, 80 m at 2 km, 60 m at 1 km.
A crew must have the arch open before them. The sky shows the sun about half of the dawns and two thirds of the evenings. The island itself is over the
sea's edge from 40 km on the clearest day; its opening is a speck at 16 km and plain at 8.

## The song's four lines

> Sail to the morning until you see / the sun come up inside a stone.

True: due east of home, and the sun does. Two cautions: the crew must be in the lane due west of the arch, and it is a matter of seconds.

> Lower no sail: the door is high.

True, by 58 m. With the wind from the side she loses it in the gap, but nothing need be lowered.

> Go in with the evening, and be home.

True on most evenings: the sea breeze blows in through the arch until 20 h, the sun goes in behind her. On an evening with
the wind in the east she must row.

## The village on its ground

Laid by #1629's maker on seeds 1 to 5 with no faults: everyone a mat, every home reached from the landing. Its fire was
moved 46 m north of the study's mark, (300, -58) to (300, -12): from the old mark a tenth of the sun was in the arch for
three seconds, from the new one the whole of it for half a minute. The first night's camp is by the beach, its fire hidden
by no tree from about a third of the arch's inner mouth; its smoke, and the village's fire, from all of it.

## How the pictures were made, and what stands in

`node core/Experiments/E1625/pictures.mjs <folder> --only coming`, then `python3 tools/make/coming-home.py <folder>
<out.jpg>`; the machine as `tools/sea-bench/README.md` says. The sea, sky, sun, haze and tone are the game's own shaders;
where the palms, woods, homes, camp and people stand is the game's own plans. Stand-ins: the rock and ground's shading, the
plants' and huts' look, the smoke, the fire and its light, the ship's sails furled. The faint upright lines where the arch
meets the cliffs are the stand-in's too: two meshes, two shadings.
