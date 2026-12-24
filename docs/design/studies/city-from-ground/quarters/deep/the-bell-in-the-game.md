# The bell in the game: how one comes down to the city under the sea

The question: one comes down in a diving bell let down from the raft or the ship, on a rope, by a capstan, with a round of water at one's feet. What of it does the game have?

The rules of the whole round (air that fouls, a rope that wears, a barrel of air, pulls on a cord, three mates) are made and tested on `feature/the-diving-bell`
([its study](https://github.com/anweather/boatgame/blob/feature/the-diving-bell/docs/design/studies/the-diving-bell/README.md)); nothing of the game runs them yet.

## What one can ride now

`node tools/make/deep.mjs play <a folder>` begins on the bell's bench, just under a ship's bottom. After two seconds those on deck let it down, a pull at a time, 27 seconds to the
first roofs; the water climbs a little in it. Dive and one is out under its rim. It hangs there, and its air is good.

**Up again:** back in the bell, hold the jump for most of a second with your head at the top: that is one pull on the cord, and they heave you up in 36 seconds. A pull while it moves stops
it; the next sends it the other way. No new button. In the menu, *Go to the city under the sea* begins the ride again.

The rule is `DeepRide` (plain C#, `LandPlan/Deep`), held by two tests: a body sits dry from top to bottom and up again, the rim never within a metre of rock, and a jump into the bell is not taken for a pull.
Off it costs nothing; in the deep, two transforms a frame. Nobody has ridden it in Unity: **look** whether the eye shakes as the bell swings (up to 10 cm), and whether the hold is found by itself.

## What the game has, and what it lacks

| Piece | The game has | It lacks | About |
|---|---|---|---|
| The bell | its shape, bench, lamp, cord and glass; its air; it moves and carries whoever is in it | its lamp's light does not know the depth | 1 h |
| The round of water | the disc, its light, the water climbing as it sinks | rings where one dives in; froth as it is let down (the page has it) | 3 h |
| The ship or raft over it | **a ship's bottom that stands still**, no deck, no mast; the raft and the ship as boats that sail | the bell hung from a boat one came in: her place in place of `DeepRide.Over`, her lift and roll handed to the bell, her anchor to hold her there | 16 h |
| A yard that swings out | the sail's yard, no other | a boom on the ship; on the raft two legs and a block | 8 h |
| The rope | drawn as a stiff pole 16 m long that goes with the bell, and so stands out of the sea; `BoatRope`, a rope with give, and the anchor's line, let out and hauled by a hand | the rope from the block to the bell at its true length | 3 h |
| The capstan | the windlass one stands at for the anchor; no drum that hands walk round | its shape, a grip on a bar, walking it: `BellRope` says what the hands do | 12 h |
| The cord | the pull, by the jump | a hand on the wooden grip (a grip of its own), and the deck hearing it: `BellCord` | 5 h |
| Bad air, worn rope, swell, the barrel | the rules and their tests, on their own branch | everything seen and heard | 30 h |
| Friends | boats are shared by one machine stepping them (`ISharedBoat`) | **the bell is each player's own now:** two friends would see two bells. The round stepped by one machine, as its page does | 10 h |
| Sound | the dull ear | the creak, the knock, water under one's feet | 5 h |

## The next step, if it is wanted

The rope at its length, and the bell hung from the crew's own ship at anchor, each player still riding alone: about 20 hours. Then the capstan, the cord in a hand and the sharing,
for that is what the study found good: every diver's best moment was the race back to the lit bell, and on deck a rope that jerks because a friend has caught what one sent.

**For the user:** does the bell belong to the crew's own ship, or does it hang at the reef and is worked by the people who live above it? The first needs a boom and a capstan aboard; the second only a place to moor.

The page's own ride (`tools/deep-page/page/ride.js`) says the same sums a second time; it has no way up.
