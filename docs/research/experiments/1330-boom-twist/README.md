# #1330: each boom takes its own share of the float's twist

**The question:** if each of the outrigger's two booms took its own share of the float's twist (its bow lifted on a
crest, its stern in a trough), would a quartering sea become the heading that strains them most, as catamaran
designers find? Now a twist loads neither boom.

**Verdict: don't.** Both halves of the bar fail.

- **The quartering headings do not rise to the top.** Held at wind level 2.5, the heavier boom's largest strain is 0.64
  to 0.69 at all eight headings. Lying straight into the swell (0.67) strains her more than either quarter (0.64).
- **A safe crossing stops being safe.** Close-hauled at wind level 3 with the float to weather, the aft boom goes from
  0.61 of its strength to 1.03, and snaps.
- **The twist is not small.** It is about 0.8 of the lift on average, and the waves swing it 2 to 8 times as much as they
  swing the lift. But nearly all of what it adds on average, and about two fifths of what it adds at the largest, is
  only the paddler's seat in the stern. The rest is much the same whichever way she lies.

There is no game half and no switch: nothing the game runs has changed.

## The bar, written before the first run

The village canoe is held at each heading to the swell for 3 minutes at wind levels 2.5 and 3, from 3 starts a minute
apart. A boom's strain is its load over its strength: it creaks from 0.5 and snaps at 1.

- **Take it** if both hold:
  1. At both winds the quartering headings (45 and 135 degrees off the swell) are at the top by the heavier boom's
     largest strain, each heading's averaged over its starts, and they are not already at the top by the game's sum.
  2. No hold, and no 3 minutes sailed at the same winds, that stays under 1 by the game's sum reaches 1 by the new one.
- **Drop it** if the twist is small beside the float's lift, or if either of the two fails. Say by how much.

## What was built

`core/Experiments/E1330` is a console program that reads the core and changes nothing in it.

- `BoomTwistTrial.cs` works out the float's push on its two booms: the up-and-down push shared as the game shares it,
  plus the pitching moment over the 2.16 m between the booms, plus on one and minus on the other. The moment is what is
  left after the float's own turning, about the middle of the booms.
- `HullWater.Torque` could not be used as it stands. For a lashed float it is taken about the whole craft's middle, and
  it leaves out the slams. So the float's water is stepped a second time on a body that only writes the pushes down.
- **The checks:** the second float's push is the game's to the last digit, the copied sum gives the game's strain
  exactly, and a hold rolls as `QuickRun.HeldInACrossing`'s does (3.9296 degrees rms both ways).

It holds the canoe at five headings to the swell, and at three more with the float on the other side (48 holds of 3
minutes). It also sails her at seven headings for 3 minutes, with the wind along the swell.

## What was measured

Held, the largest strain over 3 starts (the mean in brackets):

| heading to the swell | level 2.5, the game's sum | level 2.5, aft boom with the twist | level 3, the game's sum | level 3, aft boom with the twist |
|---|---|---|---|---|
| ahead | 0.31 (0.23) | 0.70 (0.39) | 0.35 (0.24) | 0.68 (0.39) |
| bow, float to lee | 0.32 (0.23) | 0.71 (0.40) | 0.30 (0.23) | 0.70 (0.40) |
| bow, float to weather | 0.39 (0.23) | 0.68 (0.39) | 0.31 (0.24) | 0.67 (0.39) |
| abeam, float to lee | 0.28 (0.22) | 0.66 (0.36) | 0.32 (0.22) | 0.66 (0.37) |
| abeam, float to weather | 0.27 (0.22) | 0.65 (0.37) | 0.27 (0.22) | 0.65 (0.36) |
| quarter, float to lee | 0.29 (0.22) | 0.66 (0.37) | 0.38 (0.22) | 0.67 (0.36) |
| quarter, float to weather | 0.29 (0.22) | 0.66 (0.37) | 0.29 (0.21) | 0.67 (0.36) |
| astern | 0.33 (0.21) | 0.66 (0.37) | 0.30 (0.21) | 0.62 (0.35) |

- **The warning would lose its meaning.** The booms creak from 0.5. Today they never creak in any of these holds. With
  the twist they creak for 20 to 42 seconds of every 3 minutes, at every heading, so the creak would say "you are at
  sea" and not "turn away".
- **Why the aft boom:** the paddler sits in the stern, so she floats 2.2 degrees bow up and holds the float's stern
  under. In still water that alone puts the aft boom at 0.38 against 0.22 for the game's sum. With the paddler moved
  amidships the still-water twist is nothing, and in the sea the aft boom's largest strain is 0.51 to 0.62, again with
  no quartering peak (bow 0.62, abeam 0.56, ahead 0.55, quarter 0.51).
- **Why no heading stands out:** the likely reason is that the float is 3.6 m long and the wind's own short waves come
  from a spread of directions, so some wave always has its crest at one end of her. This was not tested by itself.

Sailed (one start each), the headings that matter:

| heading to the wind and swell | wind level | the game's sum, largest | aft boom with the twist, largest | seconds creaking in 3 minutes, game / twist |
|---|---|---|---|---|
| bow, float to weather | 2.5 | 0.49 | 0.86 | 0 / 142 |
| bow, float to weather | 3 | 0.61 | **1.03** | 30 / 165 |
| abeam, float to weather | 3 | 0.50 | 0.92 | 0 / 117 |
| abeam, float to lee | 3 | 0.46 | 0.90 | 0 / 14 |

The game's own sum already has a lesson a crew can read under sail: the float to weather, close to the wind, is the
hard side. Dividing the booms' strain by a stronger boom would keep her safe, but would not make the quarter stand out.

## Not checked

- Only the village canoe's outrigger was measured, not two canoes or two rafts lashed together. Their hulls are longer
  and heavier and might twist differently.
- The sailing runs are one start a heading, in a steady wind with no gusts. Nothing was looked at in Unity.

## Files

`numbers.md` has every table, `held.csv` and `sailed.csv` a row a run. The runs take about 25, 9 and 5 minutes on 4 cores:
`dotnet run --project core/Experiments/E1330 -c Release -- <held|sailed|parts> <folder> <starts>`.
