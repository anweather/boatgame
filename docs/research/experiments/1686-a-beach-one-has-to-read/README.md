# #1686: would surf that runs out through a gap make a crew read a beach?

**No: a crew reads the gap and uses it, but it hardly pays.** The raft is rowed at two to three times the speed the
issue took, so the way out by the gap takes 17 s in a fresh sea, as today, and 33 s for 40 in a strong one. A swimmer
who holds the swim-harder key gets straight back in against the stream about as fast as one who goes aside. One who only
floats does not come ashore. Three of the issue's four conditions fail.

![the tracks](tracks.jpg)

*From above, a dot each ten seconds; dark blue in the surf is the gap. A set of big waves is not running at the start.*

## 1. The count: enough beaches

The sea that comes in to each beach over 48 moments of 15 days of its own world's weather (worlds 1 to 5), after
`Surf.Lee` and the reef:

| | beaches | usually 0.5 m or more | with surf 15 m wide or more |
|---|---|---|---|
| #1280's sixty islands (no reef) | 110 | **110** | 83 |
| islands with a reef, chosen the same way | 121 | **0** | 1 |
| the wreck's cay | 5 | 5 | 0 |
| the forest island's cove | 5 | 5 | 2 |

Seven beaches in ten in those worlds have no reef (2,626 of 3,739), so the count passes. But the open beaches are steeper than #1685's
trial beach (a middle one is 1 in 14, not 1 in 22), so their surf is narrower and a gap matters less than below. On the
wreck's cay, on the side facing home, the bed drops at 1 in 1.3 to 1 in 3: no room for a gap at the first launch. Each beach: `beaches.txt`.

## 2 and 3. The gap and the stream

#1685's strip, 15 m wide and 0.7 m deeper, on its trial beach. The stream is one number a point on the shore's 2 m cells
(`RipFlow`): in over two widths of the surf on each side, along to the gap, out, and closed again before two widths of the
surf from the sand. No water is made up (held by a test). It runs out at 0.76, 0.88 and 1.14 m/s in a light, fresh and
strong sea (0.92, 1.24, 2.08 m), doubled for half a minute in every four.

## 4. The tracks

Seconds, the middle of twelve starts spread through a set's four minutes. **The raft's speed is the game's own**
(`QuickRun`, one at the oars, the wind on the beach): 2.65, 2.21 and 1.81 m/s out, 3.1 to 3.9 in. The issue took 0.9.

| | light | fresh | strong |
|---|---|---|---|
| raft out, today | 9 | **17** | **40** |
| raft out by the gap | 11 | **17** | **33** |
| raft out 40 m beside it | 10 | 18 | 42 |
| raft in, today and 40 m beside | 8, 7 | 11, 11 | 18, 18 |
| raft in by the gap | 13 | 17 | 25 |
| swimmer from the breakers, today | 10 | 20 | 46 |
| swimmer straight back in the gap | 40 | 66 | **515** |
| the same, swimming hard | 25 | 38 | **84** |
| swimmer 20 m aside first | 26 | 36 | **80** |
| floating: ashore within six minutes | 24 of 60 | 0 of 60 | 0 of 60 |

(By the gap the raft starts about 9 m nearer the sand, where it is deep enough to float her: part of what the stream saves goes on that.)

| the issue's condition, in a strong wind | |
|---|---|
| the gap gets a raft out in half the time or less | **no**: 33 s for 40. Even at 0.9 m/s, 53 for 81 |
| straight back still out after two minutes, aside in about one | **only if nobody swims hard**: 515 and 80 s; hard, 84 s |
| who floats comes back within six minutes most times | **no**: none do. They go round slowly past the breakers |
| nobody taken past two widths of the surf | yes: 144 m at most, of 154 |

Drawing the water in from one width of the surf each side in place of two, for a quicker way round, helps no more: still
nobody floats ashore. Today nobody does either: the surf's sway goes nowhere.

## 5. The eyes

Sixteen agents told nothing, one beach each, five pictures a second apart with planks and coconuts drifting (for the
swimmer, four seconds apart, the forward key held). "Luck" is the same answers swapped between the beaches of that eye.

| | did it | luck |
|---|---|---|
| launch from the sand: by the gap | **4 of 4** | 0.7 |
| launch from the rise: by the gap | **3 of 4**; the fourth aimed for it from the bay beside it | 0.3 |
| land from the raft: beside the gap | 4 of 4, but one alone because of the gap | 3.3 |
| swim, carried out: go aside | **1 of 2** (strong yes, fresh no) | none of 2 with no stream |

![what the eyes saw](eyes.jpg)

*Red marks the gap; the agents' pictures had no mark.*

- **The moving water is seen.** Seven of the eight launchers saw things drift along the beach towards the gap; one clearly
  saw them go out. But #1685's launchers chose the gap nine times in ten with nothing moving: the flow adds a reason,
  not a new choice.
- **All four swimmers reached for the swim-harder key**, the one who went aside too. That key is what undoes the lesson.
- In a fresh sea the swimmer still gains on the sand, a little, so nothing tells them to turn.

![the swimmer](swimmer.jpg)

They were agents, who have read about rips, and few. A person may well do worse. There were also more things adrift (one
each 11 m) than a real beach would have.

## What would change the answer

- **Slower rowing.** If the raft is ever made slow again, run `tracks` with her new speed first. At 0.9 m/s the gap saves
  28 s in a strong sea, still not half.
- **A tiring swimmer.** If swimming hard could not be held for a minute and a half, going aside would be the only quick
  way in. That is a change to swimming, to be wanted for its own sake.
- The bed's gap without the stream is not worth laying either: the raft then takes 4 to 6 s longer than today.

**Not tried:** beaches as steep as most of ours, a gap beside rocks, sails, a raft gathering way from a stand (the tracks
give her full speed at once), wind on what floats.

## Doing it again

`dotnet run --project core/Experiments/E1686 -c Release -- count 1`, `reefs 1`, `rows`, `flow 3`, `tracks 3 1.81 3.89 2 plan.svg`; the
pictures: `core/Experiments/E1686/pictures.mjs`, whose first line says how. Every answer: `answers.txt`. Nothing in
`unity/` changed.
