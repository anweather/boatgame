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

FINISHED SINCE, all judged and kept (13:30). Join them in this order, each compiled and its quick tests run before you push:
1. feature/1633-legends-in-play (04fee0df4, -legends): the shadow and the tracks. Hold the shadow to the rule above: nothing asked while it does not pass.
2. feature/painted-towns (9f6bb813e): six towns painted, not built: half the triangles. It is cut from develop and touches every town's drawing (KitDrawn.Sheeted, KitSheet, TownLight, TownFooting): the lashed ships' own light version (feature/hulks-light) is in it on the same one sheet. Seven of the island maker's tests fail there as they did before it.
3. feature/village-in-all-weathers (a173ffa4b, -village-weather): the home village in rain, fog and the hour before a storm; nobody through anybody; its sounds. It stands on island homes and trodden ground, which you have, and on the storm branch (#1648), whose great storm it changes for everybody once it begins: say so in the list for the PC. Where it and the painted home village meet (mats, lids, fish, shutters), what can be taken in or barred stays a thing of its own, unpainted.
After those, as they report: the coins and a hand, the animals, somebody always knows a shore, words that stand out, the ship on the slip, the storm over home, the landing (feature/1631-they-land, which holds the crossing and the new home).
When the PC has taken stack/1223-story-on-play into develop, merge develop here before the next part.

CHANGED (13:55): **take feature/words-that-stand-out (52b15a409) in place of feature/village-in-all-weathers.** It holds the village's weather already, 31 files merged by hand, and on top of it the words that stand out and the arm's length: one join for two. If you have joined the weather by yourself already, keep yours and merge this one after it.
Watch one thing in any case: light through leaves and wet walls both used one hidden slot of the kit's material (_ClearCoatMask). The leaves have _DetailNormalMapScale there now. With both on one slot wet towns glow like leaves.
And two decisions: -whales goes on the list that -all-new turns on. The somebody-knows branch (feature/second-evenings-in-play, b69cea09b) and the ship on the slip stand on stack/1223-story-on-play, not on this one: leave them; they are joined there, after the PC has taken that one.

READY (13:55): feature/1563-coins-and-a-hand (bc9c32ce6): purses, coins in an open palm, a job from somebody's hand. It needs no scene and no material. After the words.

DEVELOP IS AT 25c6bcac2 (14:00): the Mac's second round is in, 14 pieces, all of what this stack held at b586b2c74 among them, with the sky's cost and the near shadows mended. Merge develop into this branch NOW, before the next part, so that what the Mac takes next is only the third round. #1691: four island homes the trodden ground does not know yet (three landings, a second fire) are marked as known there: if it is small, mend it on the way.

READY (14:10): bugfix/towns-one-can-climb (c99473240): 8,433 doors, stairs, ladders, gangways and ways of the ten towns tried as they are drawn, 17 failed, none now. Join it right AFTER the painted towns, for both touch the same towns, and run its walk once more over the painted ones: a painted post or rail must stop a body where the built one did. It mends #1681, #1682 and #1683: say so when it is in.

READY (14:45): **feature/one-set-of-rules (55c1cafef) holds feature/words-that-stand-out and with it the village's weather**: merge this one in their place, one join for three. New beside them: FolkManners.cs and WalkedLine.cs (a walker slows before you), tools/walk-code (the page runs the game's own C#). bugfix/1688-drifts-with-the-raft goes in by the Mac's small batch, leave it.

TWO MORE STAND ON IT (15:15), tools and docs only once the rules are in: after feature/one-set-of-rules merge **feature/browser-first-held (24cd72af7)**: `node tools/make/new-rule.mjs`, `node tools/see.mjs`, the lint's warning about a component that decides, the list of plain files that run in a browser; every plain file you add goes on that list or on cannot.txt with its reason, the lint says how. Then **feature/browser-first-kit** (its tip): the skill and its starter, .claude/skills only. Their six failing tools' tests are one-set-of-rules' own: mend them if they are small, or name them with an issue.

A FAULT TO MEND HERE (15:45), before the Mac takes this round: a line of the old song (SungLines, -song-in-pieces) is made up to 13 times too loud for its clip and half its samples are over full, so it must break up in the ears. The maker of feature/the-voyage-by-ear (9be135f73) found it and mended it only with -ears; bring the made line down to a peak of 0.8 here, off -ears too, with a test that no made line of any song goes over full.

THE MAC'S SMALL BATCH (15:50) is frozen at batch/mac-2026-12-23r-small, 1637b6243, and in its gate: see-through things by night, one home island (the last tenth), a swimmer and a raft drifting alike, the clouds' choice, the finer golden check. **Merge that branch, not develop**, so that one clash is settled once: the choice between two home islands is gone; the planted home and the made cay hung on the same class. MakeGrownHome is now MakeHome, the small one MakeKeptHome, GrowHome is gone; the planted home and the made cay keep their own switches. Take the Mac's side there.
New for everybody in it: a weak card gets the light clouds by itself (the menu overrules; a detail given on the command line keeps the full ones, so the tools' pictures stay).
