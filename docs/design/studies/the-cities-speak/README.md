# The people of the three cities speak in the game

Brief 415. **Every line to read, by city and person: [book.html](book.html)**, about ten minutes. A blue edge marks a line written since the web pages: a draft, to strike or keep.

## The city above the clouds

Start: `-city-above-the-clouds` (it brings the rope at the street's head too; whoever has it in the way, old Ismer, stands a few steps on in the market). Its thirty-two people answer a raised hand, in the words of their web page, and turn to whoever they speak with.

| Where to stand (the town's own metres) | What must be there |
|---|---|
| where the basket stops (154, 87) | Orrel turns and holds a hand out before you are near; no words. A step closer: "You're up. Stand a moment, everybody does." |
| any other edge: the first landing (134, 92), the market's rim (101, 83), the goats' ledge (123, 94), the hanging rows, the ends of the two bridges | the same from whoever keeps it, once a day. A raised hand after it: up to three things, each once; an open hand toward the lift: "Down the plank street to the lift's head." |
| the end of the Lip (24, 111), then speak to anybody | "You stood right out on the Lip, and you only held my sleeve twice." |
| the market at noon (12:00) | whoever works sits; they answer half asleep |
| anywhere after 20:30, and after midnight | eleven people out, then five: the watchers, the one who walks the ropes, the old ones, the grandmother with the blue door |

**What it costs** (counted here, without a graphics card): 0.04 ms a step with four players, five steps a second; one or two more things drawn while somebody speaks; 1 ms once as a talk begins and ends, to take one person out of the crowd's shape; 11 MB for the seven parts of the day.
The town's people are not drawn by the shader that went missing in builds this week: they are plain shapes in one material.

**Most likely wrong in Unity, and where:**
1. The one spoken with flickers or stands twice: `TownFolkShown.Turns`, `LayBack`.
2. Words too high or low beside a head: `TownTalkInPlay.Mouth`, `SeatedMouth`.
3. Nobody answers: the log says `TOWN TALK peak-hanging: 32 people` when the town is laid; without it the town's file was not read or `-not talk` is given.

**Left open:** two finds of the page (small wooden birds) are not spoken of, for the birds are not in the game's town. The lines for rain and fog are written and not heard yet: nothing tells the talk when cloud is in the street. The page's crown, with its bridges, does not stand in the game, so its people do not either. On a friend's machine a walker may stand a little elsewhere than on the host's, and is spoken to where the host has them.
