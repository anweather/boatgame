# The sea lion on your oars

Brief 548, issue #1782. In the game, off, behind `-sea-lion` (it wants `-animals-ashore`, whose islands they live on). No page: the
pictures say it. It is compiled by Unity's own compiler and proved in plain C#; **nobody has played it, and it has not run in Unity**.

![Noon: asleep on both oars, risen and barking, after a friend, one shoved over, out of breath, going into the sea](noon.jpg)

## What a crew meets

1. Sea lions lie at the water's edge of about half the islands with a shore: a dark bull and three to six smaller, paler ones. They sleep,
   scratch, yawn and bark; they rear up when one comes near, and go into the sea when one comes close.
2. On about every second day of such an island, for some six hours of it, one's head stands in the water off the landing and looks ashore. That
   is the sign. The day and the hours are fixed by the world, never drawn (D2).
3. Leave the raft on the sand on such a day and go 30 m off for 20 s: it comes up, and lies down on the raft's two oars beside her.
4. Come back. It minds noise and nearness: creeping up to three steps off is all right for as long as one likes, a walk is not, a raised arm, a run, a
   jump or a shout is worse. It lifts its head, then rears and barks for 1.3 s. Then it comes.
5. It follows the loudest. It is quicker than a walk and slower than a run, for ten metres; then it sits and blows for 4.5 s and goes back to lie on
   what is left. Meanwhile the other takes an oar, and the noise of the wood turns its mind to them. Then the other way round.
6. Reached, one is shoved and lies for 1.8 s, nothing more, and it has forgotten them. It does not climb the hill.
7. A thrown thing is looked at, each thing once. A fish is eaten, and it goes home content.

**Nobody is stuck with it.** It goes by itself after four minutes, sooner each time it is roused, and at the latest after the sixth time. An oar let go of
on the raft or beside her, or carried to her, is on its pins again. One left behind or lost at sea, with nobody near it, is back on them too.

![Dusk, and the company at the water's edge](dusk.jpg)

## Played by script

| | |
|---|---|
| Two friends who take turns, 100 runs | both oars in all 100, 22 s in the middle; shoved 0.8 times a run; got from under it, not by waiting |
| One to three who blunder about at random, 60 runs | it is gone after 40 s on average, 57 at most; at most 6 shoves |
| One alone who waits 14 m off | it leaves inside 5 minutes and touches nobody |
| One alone with a fish | eaten and gone inside 40 s |
| A friend who hears of it 0.15 s late | sees it at most 0.46 m from where the host does |

The scripted friends know the way and hardly differ from one another (22 to 24 s), so people will take several times as long.

## Held against real ones

![Real ones above, ours below](beside-real-ones.jpg)

Copied from them: the neck as thick as the chest, upright on straight fore flippers over flat hips, the pale brow of a bull, hind flippers turned
forward ashore and trailing asleep, a back paler than the belly, near black when wet. Not there: gloss on a wet coat, folds in the neck, fur.

Three rounds and a last: the first was a straight cone (left below); the second stood its chest up and got its colours; the third stopped it chasing
people up the hill, which only the pictures showed; the last kept the others off the grass and made the scratching flipper seen.

![Round one and round two](rounds.jpg)
![Scratching, yawning, the head in the water that is the sign, the company at noon](small-things.jpg)

Photographs, all CC BY, from iNaturalist: Trey Philips (observation 327489215), Cricket Raspet (163606537), Justin Diaz (85156306).
Cropped. Wikimedia Commons answered "too many requests" and was left alone.

## How it is made

| Part | Where |
|---|---|
| The rule: what it minds, does and gives up | `Life/SeaLion/SeaLionRule.cs`, stepped ten times a second by the machine that keeps the world |
| What it is doing, as one line of text: sent, kept in a save, given to a late friend | `SeaLionSaid.cs`; every machine works out the place from it |
| Its poses and barks; its bed; its days; the oars' way home; those on the rocks | `SeaLionMoves`, `SeaLionBed`, `SeaLionDays`, `SeaLionOars`, `SeaLionRocks` |
| Its body, at most 690 triangles near and 434 far | `Look/AshoreShapesSeaLion.cs`, drawn in the animals' own material |
| In play | `Play/SeaLionInPlay.cs` |
| Tests | `core/Tests.Life/SeaLionTests.cs`, `SeaLionRocksTests.cs` |

Pictures: `node tools/ashore-bench/bench.mjs draw 1 537460692 out/ --plants --animals lion --eyes risen4@25,chasing6@200 --hour 18.2`. They run the
game's own rule until the moment asked for. The friends, raft and oars there are plain painted shapes; the sea is the bench's stand-in.

**Checked:** the lint has no errors; the Editor, Windows and Mac players compile; every core test project was run to its end (the islands' own in
twelve parts, since one process runs out of 16 GB). Two tests are red, and are red without this work too:
`NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` and `TheRowStandsUnderAWallBesideTheWayWithOnePegFree(90210)`. Two of the tools' tests are red
for paths that were missing already on the branch this was cut from.

**Two things to know before a merge.** The network's number goes from 16 to 17 for the one new message, so a build with this and one without cannot
play together, switch or no switch. The save has one new line, only while there is something to keep, and its version is not raised.

## What is not right

1. **It has not run in Unity**, alone or with two players: taking the oars off the raft's pins and back, the fall, the voice and a save loaded with it asleep are
   compiled, not tried.
2. **The host must be near.** If the host is on another island, none comes to a friend's raft.
3. **Shouting works only in an online session**, by the voice chat's level; its limits are guesses. On one network, or alone, a raised arm does it.
4. Only the crew's own raft, not the small rafts of single players, and only its oars, not other things left lying there.
5. They lie on sand and shingle by the water, not up on boulders: the animals' ground does not know a boulder's top.
6. No splash as it goes in and no tracks in the sand. The bark was measured (heard to 223 m by day, 309 by night), and nobody has listened to it.
7. Being shoved darkens the view for its 1.8 s, as every fall in the game does; that may be too much for a joke.

## What comes next

1. Two friends on one beach, in Unity: does the one with the oar shout?
2. Then the numbers that make it funny, all at the top of `SeaLionRule.cs`: how quick, how long it blows, how soon it minds.
3. A splash, tracks, and one asleep on a boulder.
