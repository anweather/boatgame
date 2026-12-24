# A thousand clumsy visitors walk through the three cities (brief 436)

Visitors with simple wills (along walls, to the farthest thing seen, somewhere and back, hopping, backwards, at ladders and doors, off edges, into corners) sent through each city on the shapes the game's own body meets there. No Unity: the character controller is written again in plain C# (`core/Islands/Visitors/VisitorMover.cs`) and stands in for Unity's; the rest is the game's own code.

![The city above the clouds](above-the-clouds.jpg)
![The city in the cave](in-the-cave.jpg)
![The city under the sea](under-the-sea.jpg)

## Mended, each with a test

| Where | What happened | Now |
|---|---|---|
| Clouds, 146.4, 4, 89.6, a few steps from the lift | A gap 0.4 m wide between a house and the boards, rock two metres down: whoever fell in could not get out | The boards reach the house |
| Clouds, 121.1, 18, 111.8, beside the cleft stair's landing | A crack in which 8 of 200 were wedged for good | Boards over it |
| Cave, the rocks under the ledge one begins on, and every rock at the shore | The water set one back on the last thing stood on, which was the same rock, for ever | It sets one back on the last of the city's ways one stood on (`HollowFooting`) |
| Sea, any side and the bottom | Running, looking down and pressing down added up to twice the pace, past what turns one back: 45 of 200 swam out of the city | Two keys together are no faster than one |

## Still there

| City | Place (x, up, z) | What | To see it again |
|---|---|---|---|
| Clouds | 181.1, 141.8, 164.2 | a pit in the crown's rock: none of 16 came out | seed 21 second 460 |
| Clouds | 146.5, 101.4, 131.4; 183.6, 157.7, 186.1; 132.7, 98, 113.4; 188.4, 154.6, 177.9 | narrow crevices off the ways, one is wedged | seeds 33, 10, 30, 117 |
| Clouds | 129 to 131, 103.4, 121 to 123, the ladder way's head; 136, 79, 106.9 | the body sinks into boards or rock there; may be the stand-in's own fault, to be tried in Unity | seeds 43, 47 |
| Clouds | the ladder way | a fall of 20 to 70 m onto a lower way does nothing to one | seed 15 second 1739 |
| Cave | 79.2, 12.7, 34.6; -25.9, 12.7, 91.4; 22.9, 12.9, 72.8; -16.8, 8, 64.6 | wedged beside things that stand close | seeds 18, 85, 59, 107 |
| Cave | 21, -0.6, -42 | rocks with no way up: one must wade out until the water sets one back | seed 72 |
| Sea | -53.6, -34, -3.4 | a crack holds one until breath ends and the hand comes | seed 124 second 789 |
| Sea | the nest at -38, -27.1, -1 | nobody found its door | |

## Not tried

The two ways into the cave (their body is `PassageBody`), the way up from the harbour, the wings, the chair, doors that shut, and people standing in the way. Friends are not there. Whether the eye looks into rock was only asked by whether the body is in it.

## Again

```sh
dotnet run --project core/Islands -c Release -- visitors above-the-clouds <folder> 200 14   # or in-the-cave, under-the-sea: a list and what the map is drawn from
dotnet run --project core/Islands -c Release -- visitors again in-the-cave <folder> <seed> <second>
dotnet run --project core/Islands -c Release -- visitors look above-the-clouds <folder> x y z half up
node tools/city/visitors-map.mjs <folder>/<city>.json <picture.jpg> <notes.json>
```
