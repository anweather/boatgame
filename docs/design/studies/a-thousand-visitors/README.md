# A thousand clumsy visitors walk through the three cities (brief 436)

Visitors with simple wills (along walls, to the farthest thing seen, somewhere and back, hopping, backwards, at ladders and doors, off edges, into corners) sent through each city on the shapes the game's own body meets there. No Unity: the character controller is written again in plain C# (`core/Islands/Visitors/VisitorMover.cs`) and stands in for Unity's; the rest is the game's own code. 200, 300 and 600 visitors an hour each, and 100 of them twenty minutes each in the two ways into the cave (`PassageBody`).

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
| Clouds | 181, 141.5, 164.5; 152.9, 167.5, 342.9; 198.1, 114.4, 198.2 | pits in the crown's rock and cliff, off the ways: none of 16 came out | seed 21 second 460; seed 127 second 3138; seed 133 second 2689 |
| Clouds | 126 to 129, 24.2, 101.2 | the slot between the back of a house on the goats' ledge and the rock | seed 197 second 610 |
| Clouds | 183.6, 157.7, 186.1; 132.7, 98, 113.4; 146.5, 101.4, 131.4; 134.6, 105.1, 151.1; 188.4, 154.6, 177.9; 204.2, 159.4, 191.4 | narrow crevices, one is wedged | seed 10 second 796; 15, 666; 10, 1517; 19, 1431; 5, 1564; 24, 2851 |
| Clouds | the ladder way and the crown | a fall of up to 84 m onto a lower way or a ledge does nothing to one: one stands there and walks on | seed 1 second 2202 |
| Cave | 79.2, 12.7, 34.6; 128.4, 7.9, 8.1; -25.9, 12.7, 91.4; 22.9, 12.9, 72.8; -16.8, 8, 64.6; -86.9, 4.8, 74.6; -8.6, 3.9, 39.9 | wedged beside things that stand close | seed 18 second 1554; 227, 494; 85, 426; 59, 1605; 107, 1498; 154, 2386; 198, 2266 |
| Cave's ways | -6.2, -0.8, -13.4 (the ways' own metres) | held fast lying down in the water | into-the-cave, seed 1 second 577 |
| Sea | -53.6, -34, -3.4 | a crack holds one until breath ends and the hand comes | seed 124 second 789 |

One rule would end every one of them: who has been held fast for some ten seconds is set back as after a fall. That is a choice, so it is not made.

What nobody came to in the two dry cities is 311 of 42,046 and 1,486 of 142,888 spots, strewn thinly over roofs and between furniture: no way, room or house whole. A step that looks like one and cannot be climbed was not looked for by itself.

## Not tried

The two ways into the cave (their body is `PassageBody`), the way up from the harbour, the wings, the chair, doors that shut, and people standing in the way. Friends are not there. Whether the eye looks into rock was only asked by whether the body is in it.

## Again

```sh
dotnet run --project core/Islands -c Release -- visitors above-the-clouds <folder> 200 14   # or in-the-cave, under-the-sea, into-the-cave: a list and what the map is drawn from
dotnet run --project core/Islands -c Release -- visitors again in-the-cave <folder> <seed> <second>
dotnet run --project core/Islands -c Release -- visitors look above-the-clouds <folder> x y z half up
node tools/city/visitors-map.mjs <folder>/<city>.json <picture.jpg> <notes.json>
```
