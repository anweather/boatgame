# #1694: is the raft still there?

**Verdict: not now for the tide, though not because of the tide: run up on the sand and left, the raft is already gone from
about half of the landings today (31 of 66 within half an hour, 23 of them within five minutes), and the tide leaves that as
it is (26 of 61); what must be mended whatever the tide does is that a raft that goes never comes back.** Let her stone go at
her bow before you step off, which the game already lets one hand do in half a second, and she stays: none of 240 went, with
the tide or without it.

So the tide may come in as soon as crews know to drop the stone (its sign is below) or a lost raft can be found again
(`-left-safe`, built here, off).

## The question

A crew goes ashore on a wild island, walks for half an hour and comes back (Skip Novak trusts no anchor on its own; the
video note `boats-2026-12-23-novak-leaving-the-boat-safe.md`). Is the raft where they left her? How far off is she? Did she
break? Could they have known while they still stood beside her?

## The table

40 landings on 20 wild islands (high islands and cays) of worlds 1 to 3, each island's most sheltered beach and its most
open one. "Aground" is a raft that lay still on the sand for 3 s while a crew held her. A gone raft is over 60 m from where she lay.

| how she is left | trials | gone after 5 min | 15 min | 30 min | a night (11 min) |
|---|---|---|---|---|---|
| run up on the sand, today | 66 | 23 | 31 | **31** | 29 |
| the same with #1509's tide | 61 | 17 | 26 | **26** | 26 |
| run up on the sand, her sail left up, as the game was | 20 | 0 | 2 | **2** | 1 |
| the same, once an empty boat feels the wind (#1698) | 45 | 18 | 28 | **30** | 27 |
| lying 3 m further up the sand, with the tide | 37 | 2 | 3 | **3** | 2 |
| run up, her stone let go at her bow, 3 m of line, today | 120 | 0 | 0 | **0** | 0 |
| the same with the tide | 120 | 0 | 0 | **0** | 0 |
| on her stone in 3 m of water, 10 m of line, the lee side | 40 | 0 | 1 | **2** | 1 |
| the same, the open side | 40 | 0 | 0 | **1** | 0 |
| tied to the home dock's post | 9 | 0 | 0 | **0** | 0 |

- **The surf is a case of its own.** At 54 more of today's landings she never lay still for 3 s in a minute and a half: the surf
  kept hold of her. Left there all the same, 22 of 54 were gone (35 of 59 with the tide). Her stone's rows count these landings too.
- **How far:** half of those that go are 60 m off within 190 s. Followed on, twelve lost rafts were 0.5 to 2 km off after half an hour
  (but one, below).
- **Did she break?** Never on the sand: she is logs, awash, with no hold to flood, and a loose sail never used more than a fifth of her
  mast's strength. On her stone in a blow she turned over in 3 of 40, and once in the surf with her sail up.
- **The dock:** she stays, never more than her line from her post.

## Could they have known?

Yes, mostly, in the first minute, standing beside her:

| what they could see | gone |
|---|---|
| the wash lifts her or runs under her | 51 of 78 |
| she lies dry | 6 of 49 |
| the beach is steeper than 1 in 6 | 54 of 94 |
| it is gentler | 3 of 33 |
| a wind over 6 m/s blowing out to sea | 13 of 17 |
| a wind over 6 m/s blowing in | 4 of 12 |

The danger has its sign (D2): wet logs on a steep beach. On such a beach only her bow is aground, she floats 9 cm deep, and one
wash takes her. The lee side is no safer than the open one (37 of 77 against 20 of 50): the wind there blows her off.

## What becomes of a lost raft

Twelve followed over the open sea for an hour and a half (`adrift`): one was back on the same island in five minutes, **eleven
were still at sea, 1.2 to 4.2 km from where they had lain.** Nothing in the game brings the crew's raft back from there. The dock's bell
brings one of the village's, at home only. A swimmer who goes after her is lost after 90 s and washes up on the same island. So a crew
on a wild island with no other boat has lost the voyage, which D23 forbids.

**`-left-safe` (off, on `-all-new`'s list), built here:** once the raft is afloat with nobody aboard, held by nothing, 500 m from
everybody for a minute, and the whole crew is ashore, she is found washed up high on the sand of the island they are on, on the
side she went, her sail down (`RaftAshore`, `OwnRafts.LostRaft`). It costs the time she was gone and the walk round to her. All 104
high islands and cays asked in the three worlds have a place for her. Left there, she stayed for half an hour in 225 of 240 trials; the
rest would be found again the same way.

**Tried and not kept:** a raft that has lain still for ten seconds bedding into the sand, gripped twice as hard. About a third still went
(21 of 65). Her stone does the whole of it and is there already.

**The line to a palm (#1695), not built.** Her stone on the sand is that line's other half, so for safety nobody needs the rope. For the
rope as a pleasure the step from here is: the painter stays in the hand when one steps off (`Sailor.Leave` opens both hands), its length
goes from 6 m to about 36, and `Bollard.At` finds a palm by its place as it finds a quay's post; a save needs that place too.

## The ship, while we are there

42 made islands: the anchorage `ShipAccess` picks lies open. The usual sea is 1.5 to 2 m at 37 of them, under 0.5 m at one. It is 2 m
or more at one moment in five or oftener at 16 of 42 (38%), and at some moment of twenty at 40. At 11 of the 40 roughest the island has
another anchorage with under 1 m that day. It is picked by depth and room to swing, never by shelter. Not mended here.

## What was built and how far to trust it

`core/Experiments/E1694/`, nothing in the game reads it. The game's own `BoatStep`, `HullWater`, weight, wind, waves, far and storm swell,
currents, `ShoreField` and `Surf`; copied into it, `SeaSampler.Point`'s sums and a rigid body that can lie on the ground (`GroundedBody`:
sequential impulses, the hull's own grip 0.3).

- **Against play:** run in at 2.5 m/s and rowed full astern, she comes off home's beach in 4.5 to 9.5 s here; 4.2 s was measured in play
  (#360). Off the wreck's beach most runs never grounded in that day's 1.8 m surf, so that one (3.3 s) is not compared.
- **Made quicker, and checked:** a coarser hull, the sea asked on a grid under her and 40 steps a second for 80. Over 100 s near a beach
  she ends within 1.5 m of the slow way in a light wind (2.3 m at one); in a gale, after a drift of 70 to 160 m, within 13 m at three
  places and 48 m at the fourth.
- **Not exactly repeatable:** the same landing run again beside other rafts sometimes grounds a little differently (66 and 65 of 120
  aground today in two runs, 61 and 59 with the tide). Take the shares as good to about one in ten.
- **Not in it:** other boats, trees and rocks to fetch up against, the dock's piles, the wave a wake makes; islands of the island maker
  (`-made-islands`) for the raft; a raft over 400 m off is let go and counted as gone.
- **"A blow" is a windy hour, not a storm:** ten minutes before the strongest wind of the next six hours. No storm comes over most of
  these islands in twelve hours of play.

```sh
dotnet run --project core/Experiments/E1694 -c Release -- check                      # against play, the quick sums against the slow
dotnet run --project core/Experiments/E1694 -c Release -- run <folder> 40 30         # about 13 minutes on four cores
dotnet run --project core/Experiments/E1694 -c Release -- run <folder> 40 30 SandStone,WashedUp
dotnet run --project core/Experiments/E1694 -c Release -- adrift 12 1.5
dotnet run --project core/Experiments/E1694 -c Release -- ship 14
```

`numbers.txt` has every count, `dock.txt` the dock.

## To try by hand first, in Unity

1. A wild island's steep beach: run up, step off, watch five minutes. Does she go as often as here? This is the number to doubt first.
2. The same with the anchor's line held for half a second before stepping off: does the stone lie on the sand at her bow, and does she stay?
3. `-left-safe`: let her go, walk inland, and find her.
