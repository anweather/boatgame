# The great storm's shape, and its eye

#1648, after the study `../people-in-the-wind/`: "The storm has an edge but no middle." Now it has one. In plain C#, nothing begins
it in play, and never begun the weather is as before to the bit. Home island, seed 1, unless said.

![The storm from the side](storm-from-the-side.png)

![The island at seven moments](on-foot-in-the-storm.png)

The village before it, in its eye and after: `docs/design/studies/ruining-storm/before-after.png`. Tables: [numbers.md](numbers.md).

## Minute by minute, as a player lives it

Minutes from the moment the wall strikes the village. An hour of signs comes before it, as built.

| minute | what happens |
|---|---|
| -10 | A dark line on the sea, 6 km out. The others are already in the hollow. |
| -5 | It is a cliff of rain as wide as the horizon, white at its foot, 3 km off. |
| -1 | The air is a breeze still. One low note, growing. |
| 0 | The wall. From a breeze to 30 m/s in under a minute. The canoe shed goes at once; one house is bare within a minute, another soon after. |
| 1 to 3 | It climbs to 36 m/s. You lean, then crouch. The sea comes over the beach. |
| 4 to 7 | Three pushes, each about a minute, with a lull between. In a lull you can run bent over; the roar rises before the next. Two huts lose their thatch. |
| 7.5 | It grows light. The wind drops as if a door had shut. |
| 8 to 11 | The eye. No wind, blue overhead, cloud in a ring. Half the village is gone. Someone old calls from the hut with no thatch. You run. |
| 10 | The far side of the hill begins to roar. With your arm under theirs you are in the hollow with 13 seconds to spare. |
| 11 | The wind is back, from the land, at full strength in under a minute. The two leaning houses fall. The boatwright's roof goes. |
| 12 to 15 | A lull, then the last and longest push. Palms fall toward the sea. |
| 15 to 22 | The wind dies first, the rain after it. Then drips, and the surf. |

## The numbers behind it

| part | minutes | wind |
|---|---|---|
| the wall and the rise | 3 | 0.8 of full at once, then full (36 m/s, gusts 51) |
| the height | 5 | three pushes, lulls at 0.65 (23 m/s) |
| the eye | 3 | none; 1.8 km across |
| the second height | 4 | from the other side, two pushes |
| the tail | 7 | dies in 5; the rain lasts to the end |

22 minutes, 3 more than before. **The wall for whoever draws it** (`RuiningStorm.WallAt`): it stands at the storm's front edge, 5.7 km
ahead of its eye, moves at 10 m/s, and hangs from the cloud base 1.5 km up. It can be seen over the sea from 10 minutes before (6 km),
whole from 5 minutes (3 km). Each place has its own hour: the far shore gets everything about two and a half minutes later.

## The ruin in two halves

- **The first wind** takes the thatch, the canoe shed, the dock and the palms by the shore, and leaves some houses bare and leaning.
- **The second wind** throws down what leaned, sometimes takes a roof the first had only tired, and fells the palms behind the homes the
  other way.
- Two to four of the nine keep a roof on 58 of 60 seeds; five on the other two. Something goes in the second half on 57.

## The 24, and the one who is late

- **The hollow is poor for the second wind** on most islands, so in the eye they get up and go together to a place where it can be borne: 0 to 84 m,
  often just over the ridge. All 60 seeds have one. On seed 1 everyone there can keep their feet in both winds; on some seeds the best
  place is good for sitting, not for standing.
- **The late one** is always old, in a home that loses its thatch in the first half and still has its frame. The seed says who and where.
- **Three minutes, held to it:** by themselves they need 192 s or more. Fetched, but walking at their own pace, 205 to 238 s. With an arm under
  theirs (half as fast again) 151 to 176 s. The runner's way down is counted.
- **To hold that, their own pace (0.6 to 1.0 m/s) and the time to get them out (20 to 95 s) are fitted to how far their home is.** That is a choice, not a
  measurement.
- **If nobody comes** they set out alone, are caught just short, lie flat, and creep in as the wind dies. Nobody dies (D24).
- **8 of 60 seeds have no late one:** two lose no thatch from a home with someone old in it; on the others no home and lee lie the right distance apart.

## What is still soft

- **On seed 1 being caught is not very dangerous.** The lee they are walking into already hides the last stretch: a sailor played at the old
  one's pace is 45 s late and only crouches. The danger is the ridge and the open village, not the hollow's edge.
- The person's numbers are the study's, with its own doubts. The played sailors and the picture are seed 1 only.
- Nothing flies through the air, and no palm falls on anyone.
- The dock's boards and the canoes stay where the first wind and the sea left them.
- The tail on the hill: the storm crosses the island in three minutes, so the ridges are still dangerous when the village can be walked.

## Run it again

`dotnet run --project core/Experiments/PeopleInTheWind -c Release -- <folder>`, then `node core/Experiments/PeopleInTheWind/draw.mjs <folder> <out.png>`
and `draw-side.mjs` the same way. The village: `dotnet run --project core/Islands -c Release -- home-ruin <folder> [seed]`.

## For whoever builds it with Unity

- **Ask** `RuiningStorm.HereAt(place, systems.ruin)` for a place's hour: `blow` and `way`, `rain`, `open`, `roar`; `WallAt` for the wall.
- **Draw:** the wall (a rain curtain from cloud to sea, white water at its foot), the hole in the cloud over the eye with its ring, level rain
  that thickens in a push, palms swept and then falling both ways, each home in three states with some leaning (`HomeRuined.At`, `racked`), the late
  one in the stripped hut and an arm under theirs.
- **Sound:** a low note that leads each wall by about a minute and each push by about 25 seconds, the shut-door silence of the eye with drips and
  one voice, the roar starting behind the hill, rain outlasting the wind.
- **Look at in play:** the eye's cloud hole on the baked weather map, whose cells may be coarse for a hole 1.8 km wide, and the sea in the eye,
  which should heave with no wind on it.
