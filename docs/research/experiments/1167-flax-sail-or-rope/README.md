# #1167: flax with two uses, the bigger sail or a rope that holds a lashing

**The question:** every stuff the crew gathers makes one thing (twelve bundles of flax are the loom's woven sail).
Would one stuff with two uses for the boat give a crew a choice they argue over: flax woven into the bigger sail, or
twisted into rope that keeps a lashed pair's beams from snapping in a blow, so the crew picks between a faster raft
and a lashed pair that holds in bigger seas? Or is a plain second use just bookkeeping?

**Verdict: don't**, not as the game stands. On paper (the kit P12) the choice is real but narrow: the rope wins only
when a blow comes within two turns and lasts two or more; the woven sail wins 22 of the 30 blows the weather lore
allows. And in the game itself the rope would have nothing to do: lashed with today's beams, two dugouts and two log
rafts held in a sea up to the strongest wind (level 6) never strained a beam past half its strength (0.49 at most,
the rafts 0.31). Nothing snaps, so rope that stops it snapping is bookkeeping. A second use for flax would need a
weakness the game really has; the one these runs found is the lashed dugouts going over (4 of 6 at level 5), which
rope does not mend.

## What was built

`core/Experiments/E1167` is a console program that reads the core (`World.csproj`) and changes nothing in the game.
It takes `paper`, `pairs`, `sail` or `all`, and a folder.

- **P12 played out by search** (`PaperKit.cs`). The paper kit already written for this question
  (`docs/design/paper/P12-flax-sail-or-rope.md`) is played by a program that tries every craft and what the flax
  makes, both lanes, the cut-through, and every crew member's job each turn (reef, shake out, keep the goods dry,
  bail), for the most coins a crossing can earn with the whole forecast known. Its rules as the page has them; where
  the page leaves it open, read so: a raft keeps its goods dry at sea 4 but loses one at 5 even then; the
  catamaran's beams and its shipping both count the south lane's sea 2 lower; past turn 10 the wind is 2. Run on
  the kit's three strips, for crews of 2, 3 and 4, and on blows of wind 5 (and 4) that start at turns 2 to 7 and last
  1 to 6 turns, which is the range the kit's weather lore ("a blow in 1 to 4 turns that lasts several") leaves open.
- **Two hulls lashed side by side in a sea** (the game's numbers for the rope's job). Two dugouts, and two log rafts,
  lashed as `CoreBoat.Lash` lashes them with four beams, each beam's strength `LashPlan.Strength(800, ...)` as the
  game sets it (800 N m for the dugouts, 5,887 N m for the rafts, B340). Held 180 s at abeam, on the quarter and
  astern to the swell, sail down, one bailing, at wind levels 3 to 6, from two starts. The most strain on a beam as
  a share of its strength (1 snaps it, `CoreBoat.BeamSnapped`), and whether the pair went over.
- **The raft running before the wind** with her own sail and the woven one (`CoreBoat.Fit`, `SailCloth.Woven`,
  1.5 times the area and its stronger mast), wind levels 1 to 6, two starts: her speed, whether her mast broke and
  whether she went over.

Every number comes from the world's seed and the kit's fixed strips. Nothing is drawn by chance.

## P12 by search

The most coins each choice earns (a crew of 3; crews of 2 and 4 earn the same):

| strip | raft, own sail | raft, woven sail (12 flax) | catamaran, cord | catamaran, flax rope (6 flax) | best |
|---|---|---|---|---|---|
| A (one use) | 4 | **8** | 4 | 4 | the woven sail |
| B (a blow at turn 3 for 4 turns) | 4 | 4 | 0 (apart at turn 3) | **8** | the rope |
| C (steady) | 4 | **8** | 4 | 4 | the woven sail |

This is the kit's own claim, checked: "neither use is best in both". The wrong choice halves the coins.

When the blow comes and how long it lasts (a crew of 3; the woven sail's coins / the rope's):

| blow of wind 5 from turn | lasts 1 | lasts 2 | lasts 3 | lasts 4 | lasts 6 |
|---|---|---|---|---|---|
| 2 | 6 / 4: sail | 4 / 8: rope | 2 / 8: rope | 0 / 8: rope | 0 / 8: rope |
| 3 | 6 / 4: sail | 4 / 8: rope | 4 / 8: rope | 4 / 8: rope | 4 / 8: rope |
| 4 | 6 / 4: sail | 6 / 4: sail | 6 / 4: sail | 6 / 4: sail | 6 / 4: sail |
| 5 to 7 | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail | 8 / 4: sail |

- The rope wins 8 of 30; the woven sail 22. With a lesser blow (wind 4) the rope never wins (it ties from turn 2 or 3).
- At the dock the crew sees turns 1 and 2. If a sign is seen there, the lore puts the blow at turns 3 to 6: the rope
  is right only if it comes at turn 3. So the argument the kit hopes for is "will it come next turn or later?", a
  real one, but only for one onset in four; on most strips one answer is plainly better.
- The woven sail is a gamble (0 to 8 coins), the rope a hedge (4 or 8): a cautious crew and a bold one could
  disagree. That is the only argument the numbers leave room for, and it is the kit's paper play that would show it,
  with people, not Unity.

## The game's own numbers: what the rope would mend

**Two hulls lashed and held in a sea** (the most strain on a beam, as a share of its strength):

| pair | wind 3 | wind 4 | wind 5 | wind 6 | went over |
|---|---|---|---|---|---|
| two dugouts (beams 800 N m) | 0.18 | 0.28 | 0.23 | 0.49 | 1 of 6 at wind 4, 4 of 6 at 5, 5 of 6 at 6 |
| two log rafts (beams 5,887 N m) | 0.25 | 0.24 | 0.31 | 0.29 | never |

- **No beam came near snapping**, in either pair, at any wind the game has. The kit's card ("cord snaps at wind 4")
  is not the game's: in the game the beams already hold, at less than half their strength, as B340 tuned them.
  A rope that "lifts a beam from snapping at wind 5 to wind 7" would change nothing a crew can see.
- What does go wrong is the lashed dugouts **going over** at wind 4 and up: two narrow hulls at the gap the game
  lashes them at. Rope at the lashing does not change that (the beams are not where it fails).

**The raft running before the wind:**

| wind level | own sail | woven sail | woven over own | mast broken (own / woven, of 2) | went over (own / woven) |
|---|---|---|---|---|---|
| 1 | 3.7 kn | 4.1 kn | +11% | 0 / 0 | 0 / 0 |
| 2 | 7.6 kn | 8.0 kn | +5% | 0 / 0 | 0 / 0 |
| 3 | 10.7 kn | 11.8 kn | +10% | 0 / 0 | 1 / 1 |
| 4 | 10.3 kn | 15.0 kn | +45% | 1 / 0 | 1 / 2 |
| 5 | 7.4 kn | 0.2 kn | | 2 / 0 | 0 / 2 |
| 6 | 7.7 kn | 3.9 kn | | 2 / 0 | 0 / 2 |

- The woven sail is the faster raft (5 to 11% in light and fresh winds, 45% at wind 4), as the kit's card says.
- **Found on the way:** the woven sail's mast is five times as strong as her own (34,506 N m against 6,665), so in a
  strong wind it never breaks, and the raft run hard before it went over in every run at wind 4 and up. Her own
  sail's mast breaks first and saves her (she kept going at 7 to 8 knots under the broken rig). The kit's card has
  the woven sail's mast breaking at wind 5 unless reefed; the game's does not, and nothing reefs it. These runs hold
  her heading fixed and her sail full, with nobody easing the sheet, so the game's raft with a hand on the sheet
  may fare better: that is for a builder with Unity to look at.

## What it would cost

Nothing to build, on this verdict. Taken anyway, it would be M: flax rope as a stuff (twisted where the loom is), a
lashing's beams made with it (`BoatLashing`, `LashPlan.Strength` by the rope), the cord beams made weaker so the
rope has something to do (which changes B340's tuning, and the outrigger canoe's booms with it), its save and its
words. A second use for flax that answers a weakness the game really has (the woven raft over in a strong wind, the
lashed dugouts going over) is a different question, for the curator.

## What a builder with Unity must still do

Nothing for this verdict. Two things found on the way are worth a look in play:

1. The woven-sail raft run before a wind of level 4 and up, a hand on the sheet: does she go over where her own
   sail's mast would have broken first? If she does, the woven sail wants its warning sign and a reef (P12's card
   has both; the game has neither).
2. Two dugouts lashed in a wind of level 4 and up: do they go over in play as in the core, and is there a sign first?

The paper play P12 itself (two pairs of players, the three crossings) still answers the question as asked ("do they
argue?"), with people and paper, no Unity; but whatever it shows, the game's beams do not snap today.

## Files

- `core/Experiments/E1167/`: `Program.cs` (the lashed pairs and the raft's sails), `PaperKit.cs` (P12 by search).
- `numbers.md`: every table, the best play on strips B and C turn by turn, and the blows at wind 4.
