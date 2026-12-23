# To the maker of the one game with everything new (the curator, 2026-12-23, 11:45)

Twelve parts are in develop since 11:27, with nothing left out. The second round (your b586b2c74 and the PC's cd3f57dcd) is in the Mac's check, as batch/mac-2026-12-23m-second. What you join from now on is the THIRD round. Bring develop in first (19c4d5ccc).

In this order, each finished and compiled by its maker:
1. (chore/next-release, bugfix/a-strangers-first-minutes, bugfix/what-a-friend-would-meet and bugfix/thunder-from-its-bolt go into develop through the PC's own check: leave them, they come to you with develop.)
2. **feature/1502-a-whale-met (b2885c92b, -whales)**: a whale met half way across. NEEDS THE SCENE LAID (LifePart adds a Whales object); a new face of the sea (SeaBodies, SeaWhale.hlsl in Sea.shader). Put -whales on the list -all-new turns on.
3. **feature/song-kept-by-people (06c6f571b, -song-in-pieces)**: the old song in pieces, the singers, the fire that falls silent. It stands on you. Its maker left it out of -all-new: put it in, for it is the story. Three others build on it now (feature/1630-the-village-after-the-storm, feature/1631-everybody-aboard, feature/1631-the-new-home-rises): they join when each reports. One answer to its maker's question: let the village sing from the first evening the line it has always had, and stop where the next is lacking: the silence should be the first thing a new crew meets at the fire, not the second city's reward.
4. **feature/1634-dinosaurs-in-play (b2836bf61, -dinosaurs)**: finished. NEEDS THE SCENE LAID and A MATERIAL (Beast.mat). On the -all-new list.
5. When their last commit is a report: feature/village-in-all-weathers, feature/painted-towns, feature/1633-legends-in-play, look/1518-sea-and-sky-last, bugfix/no-stone-in-the-air, bugfix/towns-one-can-climb, feature/second-evenings.

stack/1223-story-on-play goes through a check of its own, on the PC. When it is in develop it comes to you with develop.
Keep docs/work/in-play-list.md true: the round as a crew would sail it is what the PC plays.

Take this file out when it is done, and the older CURATOR notes you have answered with it.

ONE MORE, for every part of the third round (12:10): The Mac timed develop with nothing switched on after the first round went in: 45 ms a frame at 1080p where it was 39 this morning, with the very same pictures. Two things did it: "is the dusk steadied?" asked by a number at every sample of the clouds' march (4 ms at sunset, 3 at noon, though the branch is never taken), and the light under the great caps asked for at every pixel of land and houses.

The mend is bugfix/1518-dusk-costs-nothing-off (7d6569ffc; SkyLooks.hlsl and .cs, a line each in SkyCommon.hlsl, Sky.cs and the land, three in the houses): the steady dusk is compiled in or out like every look. It is in the Mac's second round already.

THE RULE FROM IT: off means NOT COMPILED IN. A number asked inside a march, or at every pixel of land, houses, grass or sea, is paid for by everybody, even with a true branch. What is seldom there (a passing shadow, a whale, a town's caps) is a keyword of its own where it is dear, or is drawn by something that is only there when it is.

So look at three parts before you join them: the giant bird's shadow (feature/1633-legends-in-play, 04fee0df4, finished: -legends) asks one number at every pixel of ground, rock, grass, trees, sea and birds; the whale (SeaWhale.hlsl in Sea.shader) asks one in the sea; light through leaves asks some in every leaf. Make each cost nothing when it is off, by a keyword that is on only while the thing is there, or say why it cannot.

THE SAVE'S NUMBER (12:12): version 37 is taken, by the hands a player has learnt (batch/pc-2026-12-23a-friends, on its way into develop). What this stack keeps of its own (what villagers have said, and anything after it) is numbered after it: 38 and on, each with its own reading of the older ones. "The first villager raises a hand" (bugfix/a-strangers-first-minutes) stays with this stack, for it speaks the villagers' own words; the rest of that branch goes in by the PC: merge develop when the batch is in, not that branch.

THE SUN'S NEAR SHADOWS (12:24): merge bugfix/1518-shadows-as-tuned (865261455; it holds 7d6569ffc too) before anything else you do next. A measuring tool left the shadows' range at 260 m where it is tuned to 50 (unity/Assets/Settings/PC_RPAsset.asset, one line, since 2fdba6c24), so near shadows are five times as coarse and dearer in develop and on this branch. No tool or part may leave that file changed; the lint refuses it from now on.
