# Game Maker's Toolkit: The Two Types of Random in Game Design

- **Link:** https://youtu.be/dwI5b-wRLic
- **Channel:** Game Maker's Toolkit (Mark Brown; 1.75M followers).
- **Numbers:** 3.64M views, 113k likes (3.1% of views), 3,700 comments, 19 min, uploaded 2020-01-14.
- **Why picked:** the third `play` note, the theme with the fewest. Three searches (input and output randomness, luck
  against skill, risk and uncertainty) found Keith Burgun's three-minute episode, Richard Garfield's "Luck in Games"
  talks (63k and 96k, an hour each, on card and board games), Design Doc's "What Makes A Good Luck Mechanic?" (163k)
  and GDC's "Luck and Skill in Games" (36k); this one leads them all by far and is the standard reference on the one
  question our rules settle hardest: chance (D2, D23, D40). Our only `play` tag never compared with a reference was
  `chance-moments`. The channel was read once before (`world-2026-12-16-gmtk-zelda-landmarks.md`), on another
  question.
- **Tags:** chance-moments, storm-signs, masts-and-damage

## What it teaches

- **Why games use chance at all (1:35 to 6:05).** Variety (a level made fresh each run), balance between players of
  different skill (Mario Kart's kinder item boxes at the back), the thrill of a rare reward, and the **information
  horizon** (Keith Burgun): how far ahead a player can know. Too much knowledge gives analysis paralysis and airtight
  plans; drama needs plans to be broken. Four ways to cap it: complexity, execution uncertainty (the hand's skill),
  hidden information (fog of war) and chance.
- **Input and output randomness (6:10 to 8:40).** Input: chance settles before the player decides (a dealt hand, a
  generated level). Output: the player decides, then chance says what happened (XCOM's hit chance). Geoff Engelstein:
  input supports strategy, output undercuts it. FTL was full of output chance; Into the Breach, by the same studio,
  is almost all input. Slay the Spire moved the enemies' intents to the start of the turn: "output became input".
- **Input chance can still decide a run (9:00 to 10:20).** A Spelunky crate with a jetpack early makes the run; runners
  restart until it comes. Slay the Spire's fix: a starting bonus only if you reached the first boss last time.
- **Tame chance with a bag (10:23 to 12:05).** Pandemic shuffles one epidemic into each quarter of the deck so they
  come evenly; Tetris deals all seven pieces before any repeats; Diablo 3 favours your class's loot; Spelunky never
  gives a dark level to a fast runner.
- **Spiky information flow (12:24 to 13:32).** Ethan Hoeppner: high-impact news gathered into spikes at fairly
  regular intervals, a slow trickle between, as XCOM's new enemy pods break a plan that had held for a few turns.
- **Output chance done better (13:32 to 15:00).** It stands in for mistakes where you order rather than act, and it
  tests risk management: the best XCOM player has a plan for the miss, since the miss becomes the next turn's input.
  Graded outcomes beat all-or-nothing: Phoenix Point simulates each bullet, so some hit. Show the odds so the choice
  is informed.
- **People read odds badly (15:00 to 15:50).** Fire Emblem's 90% is nearer 99%; Civilization's third 33% fight always
  wins; Hearthstone has a pity timer.
- **Chance you can hold (15:51 to 17:07).** Zach Gage: "we understand things that we can hold in our hand". Tharsis
  and Armello roll dice with physics; cards, unlike dice, change the next draw.
- **Chance only on your side (17:08 to 17:50).** Into the Breach's one output chance: a building may shrug off an
  attack. Justin Ma: where players expect something bad and get something good, "no one ever ever complains".

## Against ours

Ours is D2 (no chance: the unknown fixed by the seed and only hidden, every danger with a sign), D23 (chance moments:
seen while undecided, readable odds, rare, never the whole loss, never a hand's skill), D40 (a shuffle by a player's
hand in a game they choose), and `World/ChanceBook.cs` with its four kinds (B290 to B293).

- **Ahead (the world is all input, and hidden not rolled):** Brown's best case, Into the Breach, is the game cut down
  to input chance. D2 goes further: the world is made once from the seed, the same for every crew and every reload,
  and the information horizon is held back by hiding (fog of war, his third way) and by distance, not by a roll. His
  Spelunky problem (restart until lucky) has no hold here: a world can't be re-rolled into a better one.
- **Ahead (output chance with a hedge built in):** a chance moment is output chance turned half into input: the sign
  shows while it is undecided, for 5 s at least, its strength is the odds, and the crew can act while it lasts. Taking
  sail in halves lightning's odds and dims the glow (`MastLightning.TakenIn`, the user, 2026-11-24); getting off the
  mast avoids the throw-down. That is his "show the odds" and "plan for the miss" made into the world.
- **Ahead (chance you can hold):** D40's shuffle is Zach Gage's lesson exactly: tallies riffled and dealt by a
  player's hand in view, the order fixed by the moment the hands let go.
- **Level (no hand's skill is rolled):** D23 and D24 keep execution uncertainty, his "the hand's skill", as the only
  uncertainty in a throw or a stroke.
- **Level (a gap between moments):** `ChanceBook.Gap` (10 minutes from one moment's start to the next) does part of
  Pandemic's job: no cluster of moments. It does not do the other part (see the experiment below).
- **Level (one on your side):** a bite on the line is good chance only (a fish, or the bait taken); the other three
  are bad, as weather at sea is.
- **Behind, perhaps (signs that pass harmless):** each sign is drawn every 5 s, memoryless, at its odds; at 1 in 6 a
  minute a two-minute glow passes harmless about seven times in ten. Nothing keeps a crew from seeing the glow come and
  go many times with nothing, which would teach them to ignore it, the opposite of D2's "a sign you learn to read".
  Brown's bag (Tetris, Pandemic) and the pity timer are the known fixes. Experiment #1341.
- **Behind (all-or-nothing harm):** furling pays only in the odds; a strike that comes splits the tallest mast
  whatever the crew did. Phoenix Point's lesson is that a graded outcome galls less, and here it could also reward the
  hedge. Experiment #1342.
- **Level, to be measured (spiky flow on a crossing):** the news of a crossing is a new island in sight, a storm on
  the horizon, a sign in the water. Whether it comes in spikes with a trickle between is what #1272 measures; a comment
  there names this video.
- **Not for us (balance by chance, loot odds, massaged numbers):** chance never favours the weaker player (D2's
  "getting better means knowing more"), the world's finds are placed, not dropped, and lying about odds breaks D23's
  "readable odds": if a sign seems to lie, the sign is changed, not the number.

## Experiments

- **#1341:** do the chance moments' signs come true often enough to be believed? Over many seeds, the share of signs
  that strike, the wait, and the longest run of harmless signs in a session; then the same with a bag that raises the
  odds after each harmless sign. Outside Unity. S.
- **#1342:** would a lightning strike's harm grow with the charge and the sail carried (scorched, cracked, split), so
  taking sail in pays off even when struck? Core first, then pictures. S.
- Commented on **#1272** (how often a crossing brings a new island into sight) with the spiky information flow.
