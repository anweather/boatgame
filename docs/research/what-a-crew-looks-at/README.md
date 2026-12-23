# What a crew looks at in its first ten hours

**The question:** where do a crew's eyes go, minute by minute, and so where should the last work before a rest go?

**The answer on one page:** [sheet.jpg](sheet.jpg). The pictures of each thing today, beside the better one waiting:
[state.jpg](state.jpg).

Five crews (one careful player, two, four; two in a hurry; two who wander) played ten hours of the story on worlds 1 to 5 by
the crews' program: 25 plays, 15,000 minutes. A game's day passes in 20 minutes, so ten hours hold many nights.

## The ten

Minutes are of 600, by the first guess of where eyes rest. "Far" is how far the thing stands from the best in this game: 0 the
best, 1 nothing there. It is a judgement from the pictures. The hours are estimates of a builder's work, not measured.

| | What | Minutes | Far | Work | A player on seeing it |
|---|---|---|---|---|---|
| 1 | The far islands' ground and plants | 53 | 0.8 | 35 h with Unity (#202: woods, grass and paths by the island's kind) | "Every island is its own place. I want to see the next one." |
| 2 | The ship, seen from on board | 73 | 0.5 | 10 h with Unity (`feature/ship-made`; its patched sails are only in the bench) | "This is our ship. Look at the patches." |
| 3 | The open sea | 69 | 0.4 | 5 h with Unity (`-all-looks`; white water in a storm is still missing) | "It is blue, and I can see down into it." |
| 4 | Fog | 34 | 0.7 | 3 h without (why it holds so long, #1334), 3 h with (`-fog-drifts`) | "The sun is over there. We can steer." |
| 5 | The night sky | 45 | 0.5 | 5 h with Unity (`-all-looks`; moonless nights under broken cloud stay black) | "Leave the lamp off a minute." |
| 6 | The shallows | 53 | 0.4 | 8 h without (sea bench), 4 h with. Nothing waits | "I can see the bottom come up." |
| 7 | Bare sand | 41 | 0.5 | 8 h without, 4 h with: ripples, a wet edge, a line of wrack. Nothing waits | "Somebody walked here before us." |
| 8 | The day sky | 49 | 0.4 | 4 h with Unity (`-all-looks` with `-clouds-light`) | "Those clouds are miles off." |
| 9 | The towns' streets and houses | 28 | 0.7 | 25 h with Unity (`stack/1223-places-all`: nine towns) | "We sailed in under a whale's jaw." |
| 10 | The raft, seen from on board | 35 | 0.4 | 5 h with Unity (`-raft-made`; already seen in play) | "She has a roof now, and our fish on the line." |

**The cheapest day:** 3, 5 and 8 are one switch, `-all-looks`, already in develop and off. They hold 163 minutes of the 600.
It costs 80 ms a frame in the Editor against 28 with nothing on, and 30 with the light clouds. Turning a look on by default
is the user's to say, and its tidy-up is owed first.

**Just under the ten:** the far islands' homes and people (12 minutes, nothing drawn), your friends (16), the home
village's people (7, nothing drawn), the towns' people (10).

## How much the list leans on guesses

Where eyes rest is the soft part. No one was watched. Three guesses, with the same turning of heads:

1. **The middle of the look:** 7 parts in 10 within about 10 degrees of where the head points, 3 parts spread evenly.
2. **The whole picture evenly.**
3. **What draws an eye:** people and creatures count 8, fire 6, land far off and boats 5, homes 3, a sail or a held thing 2,
   plain sea and sky a half; twice as much when not seen for 8 minutes.

| | 1 | 2 | 3 |
|---|---|---|---|
| Of the ten, kept | all | all, in another order | six |
| First three | far islands' ground, ship, open sea | far islands' ground, night sky, ship | **your friends (83 minutes)**, ship, far islands' ground |
| Comes in | | nothing | your friends, the far islands' homes and people, the home village's people, the towns' people |
| Falls out | | nothing | the shallows, sand, the night sky, fog |

In all three: the far islands' ground, the ship, the raft, the open sea, the day sky, the towns. If eyes go to people, as many
would say, `-people` (in develop, off) and `feature/149-villages-alive` belong at the top.

The "far" column is soft too. With each judgement moved up to 0.2 either way, 2,000 times over, nine of the ten stay in 89
times in 100 or more. The raft stays in 65 in 100. The far islands' ground is first in 68 and the ship in 27.

## What holds the eyes

The full table is [counts.json](counts.json): the three guesses, near (to 30 m), middle (to 300 m) and far, each crew.

| Thing | Guess 1, 2, 3 | Near, middle, far | Today, in a line |
|---|---|---|---|
| Open sea | 69, 68, 33 | 42, 22, 5 | Grey-green, flat white patches. A blue sea waits, off |
| Grass and open ground | 64, 62, 37 | 53, 10, 1 | Good at home. On far islands, their own colour with none of their own plants |
| Shallows and reef | 53, 48, 30 | 46, 7, 0 | Good over coral by the dock; nothing newer waits |
| Night sky | 45, 64, 25 | far | Dim, few clouds with shape. Waits, off |
| Ship's deck; her sails | 42, 46, 28; 30, 17, 55 | near | Plain planks (last pictured 2026-11-23). A far better ship waits, never compiled |
| Sand | 41, 40, 25 | 40, 2, 0 | One smooth yellow. Nothing waits |
| Day sky: grey, fair, low sun | 49, 72, 37 | far | Streaked, ragged heaps. Waits, off |
| Fog | 34, 38, 17 | far | One flat grey inside. Drifts wait, off |
| Raft's sail; deck; oar | 28, 22, 35; 6, 6, 3; 1, 2, 2 | near | Good patched cloth and lashed logs. A lived-in raft waits, seen in play |
| Towns' streets; houses | 22, 22, 14; 6, 5, 10 | 22, 6, 0 | The old kits. Nine towns made again wait |
| Friends | 16, 14, 83 | near | A brown robot in a hat. Sailors wait, off |
| Chart; things held | 10, 6, 18; 5, 9, 12 | near | A fine bark-cloth chart; the robot's hands |
| Towns' people | 10, 5, 25 | near | Walking stand-ins. People of nine cities wait on a branch |
| Home: works and dock; huts; fire | 10, 7, 14; 4, 3, 6; 0.3, 0.2, 1 | 12, 1, 0 | Good. A better village waits, seen in play |
| Home's people | 7, 3, 18 | near | **Nobody is drawn.** 24 wait, never compiled |
| Far islands' people; homes | 7, 3, 16; 5, 4, 7 | near | **Nothing is drawn** and nothing waits |
| Rocks; fields; bushes; trees; palms | 6, 6, 5; 6, 5, 4; 5, 5, 4; 4, 5, 5; 4, 4, 3 | mixed | Good at home and on the forest island. Broken cliffs for far islands wait |
| Your boat from the shore | 5, 3, 18 | 4, 1, 0 | As aboard |
| Islands on the horizon | 1, 1, 6 | far | They change shape at 12 km. Mended on `feature/1672-its-own-shape` |
| Wreck and logs | 1, 1, 3 | near | The first ten minutes only. Logs, no hull |
| Beach plants | under 1 | near | Good |
| The near isle | 0 | | In no crew's world: nothing raises it in play yet |
| Creatures | 0 | | Not counted: the crews' program knows none |

- **Where:** peopled far islands 136 minutes, home 133, towns 128, open sea 79, empty islands 71, the wreck cay 29, the forest
  island 24. The time beside a place in a boat counts as there.
- **Light:** day 289 minutes, no moon 158, moonlit 98, low sun 55. Fog over the crew for 73, though it is set to every third day.
- **Doing:** sailing 243, landing and walking in 94, talk 76, gathering 61, loading 45, fishing 26, hilltops 19.

## Surprises

1. **Far islands take 335 of the 600 minutes, home 133.** The made islands are still off by default (`-made-islands`), their
   homes and people are drawn by nothing, and I found no picture of one taken on foot.
2. **Your own boat fills more of the eye than any place:** 108 minutes of deck, sail and oar. All the houses of all the towns
   get 6. The village fire gets 20 seconds.
3. **Four hours in ten are night, and fog sits on 73 minutes.** Yet the island on the horizon that one sails for gets 1 minute.

## The dull stretches

New means a thing, an island, a kind of ground or plant, a town or a kind of sky never seen before in that play. The longest
is **184 minutes**: one player on world 2, from 6:20 to 9:24, all in and round one town (Wolo), gathering cider, fishing and
talking, 83 of them in fog. Next are 169 and three of 160 or near it. In the middle play the longest within each hour grows
from 15 minutes to 48.

| Hour | Longest stretch in it, middle play | Where it is dull | What exists already that it could hold |
|---|---|---|---|
| 1 | 15 min | home, gathering | the home places and the cave by the falls (built, off) |
| 2 | 27 | home, sailing round it | home's 24 people and their evening at the fire |
| 3 | 30 | home, the crossing | fish schooling as one body; the sea's glow at night |
| 4 | 33 | half of it sailing | trade ships on their timetable, seen and met (#1572) |
| 5 | 37 | the first town | a town's market at dusk in its own clothes |
| 6 | 39 | the town, sailing | towns known by their lights from the sea (#1671) |
| 7 | 36 | sailing, landing | smoke, birds and cloud that tell of land before it is seen (#1675) |
| 8 | 43 | landing, sailing | the giant bird's shadow (`Boat.Legend`, drawn by nothing) |
| 9 | 48 | landing on islands already known | farmsteads and small villages drawn, so a landing meets someone |
| 10 | 48 | half of it sailing | the old song in pieces, one line a town (`-song-in-pieces`) |

## How it was counted

`core/Experiments/MostSeen` plays the crews of the three studies before it (`FirstEvenings`, `EveningsToTheShip`,
`ShipToTheDoor`). For the middle of each minute it lays the real place from the game's own plans (heights, palms, trees, rocks,
the village, the town), asks the game's weather for the sky and the fog, and turns heads by the table in `Eyes.cs`: at the helm
45 in 100 ahead, 20 at the nearest land, 13 at a friend, 12 up at the sail, 10 round; and so on for each job. Each look is a
small picture 92 degrees across. [eyes.png](eyes.png) shows some, a colour a thing.

```sh
dotnet build -c Release core/Experiments/MostSeen
for s in 1 2 3 4 5; do dotnet core/Experiments/MostSeen/bin/Release/net8.0/most-seen.dll watch .cache/eyes $s; done
python3 core/Experiments/MostSeen/count.py .cache/eyes
python3 core/Experiments/MostSeen/ranked.py .cache/eyes
```

About 5 minutes on 4 cores.

**What it cannot say**

- The crews choose as the program thinks a sensible crew does; nobody real was watched.
- It counts the story's whole world, as if the made islands were on.
- Farmsteads and villages on far islands are stand-ins, so many homes in a ring. The ship's sails are a guess (7 by 8 m).
- The raft's sail blocks the view here. In the game it thins as you look through it, so what lies behind is seen a little more.
- The chart is taken to be up for a twentieth of the time aboard. Birds, fish and menus are left out.
- A cell is 1.25 degrees, so a small far island counts for a little less than it should.
- The state of the ship and the far islands is judged from month-old pictures. Neither bench draws them as the game does today.
- The clashes with the development line were settled for this study: where both had drawn a sky or sea shader, develop's stands.
