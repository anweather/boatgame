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

## Whoever is held fast gets free again (brief 446)

One rule ends the traps in the list and the next ones, on foot anywhere and on decks (`People/HeldFast`, `FirmPlaces`, `SetFree`; `Play/SailorHeldFast`; `-nobody-set-back` turns it off): ten seconds of one's own trying, four clearly different ways, two jumps, not half a metre: the grey closes and one stands where one last walked freely, a few metres off, with what the hands held. Whoever comes free while the grey closes stays where they are.

**The list above, gone to again by seed and second.** Nine of the ten places above the clouds and all seven in the cave: free 12.7 to 14.4 s after they last came half a metre (`VisitorsTests` holds fifteen of them). They stand 3 to 8 m off, or on the ledge they fell from (14 and 42 m). Left as they were:

- Clouds 152.9, 167.5, 342.9 (seed 127): a pit wide enough to walk about in. One comes farther than half a metre there, so nobody is held fast by this rule. Twelve such places above the clouds, one in the cave: "no way back" in the tool's list.
- The ways into the cave (seed 1) and the crack under the sea (seed 124): one crawls or swims there, by those places' own rules, and this rule is silent. The hand comes in the sea; nothing comes in the ways.

**And the other way**, an hour each. Nobody was set back who had come half a metre in the ten seconds before.

| Where | Visitors | Set back | Of these, left alone, away by themselves within 12 s more |
|---|---|---|---|
| Clouds | 50 | 28 times | 8 |
| Cave | 50 | 4 | 3 |
| Sea | not sent: one swims there and the rule is silent | | |
| The home village | 20 | 12, at 8 places | 4 |
| The coastal village | 20 | once | 0 |

The last column is who had luck after ten seconds of finding nothing: a longer wait would spare them and keep the others longer. The home village's places are worth a look: 1298.7, 4, 881.9 (three times), 1271.7, 4, 860.8 and 1295.9, 3.8, 880.7 (twice each). Its ground is a 0.5 m grid of the land's heights here, not the game's own mesh.

**Not seen in Unity**: the player, the decks and the grey over the eyes are compiled there and not yet played; two players not tried.

What nobody came to in the two dry cities is 311 of 42,046 and 1,486 of 142,888 spots, strewn thinly over roofs and between furniture: no way, room or house whole. A step that looks like one and cannot be climbed was not looked for by itself.

## Not tried

The two ways into the cave (their body is `PassageBody`), the way up from the harbour, the wings, the chair, doors that shut, and people standing in the way. Friends are not there. Whether the eye looks into rock was only asked by whether the body is in it.

## Again

```sh
dotnet run --project core/Islands -c Release -- visitors above-the-clouds <folder> 200 14   # or in-the-cave, under-the-sea, into-the-cave: a list and what the map is drawn from
dotnet run --project core/Islands -c Release -- visitors again in-the-cave <folder> <seed> <second>
dotnet run --project core/Islands -c Release -- visitors freed in-the-cave <folder> <seed> <second> 10   # what the rule does there; home-village and other places of the list work too
dotnet run --project core/Islands -c Release -- visitors look above-the-clouds <folder> x y z half up
node tools/city/visitors-map.mjs <folder>/<city>.json <picture.jpg> <notes.json>
```
