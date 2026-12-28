# The people of the three cities in the game: two speak, one has hands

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

## The city in the cave

Start: `-city-in-the-cave`. All 457 whom its file holds answer. Twenty-four of them have a name and lines of their own; the others say their city's, each line said by one person an evening. The file need not be made again.

| Where to stand (the hall's own metres) | What must be there |
|---|---|
| the foot of the long stair (-111, 46), the boats (-60, 34), the market from the water (1, 28), its far side (17, 14), the gate quay (84, -62), the first landing of the year stair (8, 56), the Shout (-117, 95) | whoever is nearest turns, a finger at the lips, and asks for your light: "May I see your light? There, now you've a face." At each place once a day, and nobody says it as the last one did |
| the smithy (30, -50) by lamp, and after lids down | Ember hammers and answers between two blows; later she is not there |
| the market from 11:24 to 12:36 | they speak of the Light, and at no other time |
| after 22:12 | lids down: 65 or so of 330 are about |

Those who gather round the chair in the Light are of another making (`ChairFolk`) and still say nothing but the old one's sentence.

## The city under the sea

Start: `-city-under-the-sea`. **Its people's file must be made again** for the new signs (`node tools/make/deep.mjs file`, two minutes; 13.8 MB, 1.3 more than before). With the old file they still answer, with the greeting and the colour of the skin.

Nobody speaks and no words are shown. In play a hand can now be raised under water; before, a swimmer had no free hands.

| What to do | What must be there |
|---|---|
| look at somebody within nine metres and raise a hand | they turn to you and give the whole greeting: both hands open, the skin lit |
| keep it up | every four seconds another sign: a hand on the breastbone, a finger toward the surface, lifted shoulders with lights hopping up the skin. None twice |
| keep it up until they have no more | they hang there and look at you |
| the same at dusk; under a storm | first the sign that the lamps are tired; first the one that listens, gone pale |
| the two who quarrel; a sleeper | no answer |

What each sign means stands in the book. **One question for the user:** the people's paper has thirty spoken lines, learnt from sailors ("You are dry inside? And you all just live with that?"). The brief says that nobody speaks there, so they are not used. They could be heard in one place only: in the grottos with air, where both kinds sit together. Our answer: yes, there, and nowhere else.

## What it costs, and what may be wrong

**What it costs** (counted here, without a graphics card): on the mountain 0.04 ms a step with four players, five steps a second; one or two more things drawn while somebody speaks; 1 ms once as a talk begins and ends, to take one person out of the crowd's shape; 11 MB for the mountain's seven parts of the day. In the cave one part of the day is laid at a time, as before; the fourth, after lids down, takes the workers about 0.2 s more as the game loads.
The town's people are not drawn by the shader that went missing in builds this week: they are plain shapes in one material.

**Most likely wrong in Unity, and where:**
1. The one spoken with flickers or stands twice: `TownFolkShown.Turns`, `LayBack`.
2. Words too high or low beside a head: `TownTalkInPlay.Mouth`, `SeatedMouth`.
3. Somebody does not answer who plainly stands there: a ray from the eye to their mouth decides who can be spoken to, so that nobody answers through a wall (`TownTalkInPlay.Reached`); it may stop at a rail or a cloth.
4. Nobody answers at all: the log says `TOWN TALK peak-hanging: 32 people` or `TOWN TALK hollow: 457 people` when the town is laid; without it the town's file was not read or `-not talk` is given.

Under the sea nothing more is drawn; choosing who answers is one look along a line for each person within nine metres, once as the hand goes up.

**Left open:** each machine under the sea answers its own player: a friend sees your hand up, and not the answer to it. two finds of the page (small wooden birds) are not spoken of, for the birds are not in the game's town. The lines for rain and fog are written and not heard yet: nothing tells the talk when cloud is in the street. The page's crown, with its bridges, does not stand in the game, so its people do not either. On a friend's machine a walker may stand a little elsewhere than on the host's, and is spoken to where the host has them.
