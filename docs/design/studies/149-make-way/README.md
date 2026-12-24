# People who make way (#149)

A town's people see a player coming: they step aside, wait where it is too narrow, call if they carry a load, draw in their feet if they sit, and
a few show that they saw you. Behind `-people-make-way`, off. **The Unity half has never been compiled by Unity.** The films are the kit
bench's, drawn from the same C# the game would use.

## See first

| | |
|---|---|
| [after.mp4](after.mp4), [before.mp4](before.mp4) | 20 seconds through the caps at dusk from a player's eyes, ten pictures a second, in two shots: against the stream through the market with one stop (12 s), then over the brook's stones to the mouth of the Crawl, the narrowest lane (8 s) |
| [market-from-above.png](market-from-above.png), [lane-from-above.png](lane-from-above.png) | The same two walks from above: everybody's path, a dot every two seconds, the player's in gold |

The Crawl is 40 m from the market, more than 20 seconds hold, so the film has a cut in it. The second shot ends as the lane begins.

## How it works

The clock says where everybody is, the same on every machine. What they do for you is worked out by each machine for its own eye and laid on top; nothing is sent.

- **Aside.** A person who sees you coming (or hears you behind) picks a side one to three seconds ahead, by where there is room, and gives you 0.6 to 1 m.
- **Behind.** One who had to wait is some seconds late on their own way, and walks up to 45% faster until they are not. The walk itself is never moved about, so the feet stay true.
- **Signs.** The table is `People/WaySigns.cs`: a glance, a nod, a raised hand, a look back, a hand on a child's head, a look up from work, a lamp lifted at night, a child running round you.
  Three at a time in a whole place at the most, nobody the same twice running; somebody who has met you twice shows it from farther off.
- **What a load calls** is in the town's own voice (`mind` in `voice.json`): the caps "Round me, not through me", the stilts "Mind left, mind right", the home village "Mind".
- **Where one can stand** is a small map of the town's ground made from the town as drawn (`WayGround`; the caps 316 kB, the stilts 35 kB).

There is no dog in the game, so no dog circles.

## The numbers

500 seeded walks (`MakeWayWalksTests`), by one player or four, walking, running at people, stopping, standing in the narrow, four abreast:

| | The caps, 200 | The stilts, 150 | The home village, 150 |
|---|---:|---:|---:|
| people met | 2,017 | 1,189 | 619 |
| stepped aside | 1,344 | 824 | 141 |
| came nearer than 0.45 m by their own steps | 0 | 0 | 0 |
| were walked into by a player | 88 | 266 | 95 |
| went into a wall | 0 | 0 | 0 |
| pairs that went through each other (by the clock alone) | 3 (426) | 6 (427) | 0 (37) |
| still aside two seconds after the player was gone | 27 | 16 | 4 |
| the longest anybody was late | 15 s | 10 s | 19 s |

- The tests' player walks straight on whatever is there, so "walked into" is the player's doing. Somebody caught between two players is not counted as too near.
- "Went into a wall" leaves out the few places where the clock itself sends people through a thing (a barrow, a log by the fire).
- The stilts have no people of their own yet: theirs are made up for the test.
- **Cost:** 0.04 ms a frame for 150 people and four players, 0.06 in the busiest hundredth, nothing allocated; in .NET on this machine, not in Unity, and
  without the clock's own sums for where everybody is. `make-way cost` measures it.

## What still looks like a machine

- **Late people.** "Back on their way within two seconds" is true of stepping aside, not of time: somebody held up in a crowd can stay up to 19 s late, walking fast to make it up.
- **The crowd's own ways.** At the end of a lane the clock turns people about on the spot. Farther than 8 m from a player they still walk through each other.
- **Two people side by side** choose the same side and cross in front of you together.
- **Small jerks** are left: 357 sudden changes of speed in 286,600 frames of whole crowds, mostly children at tag and people run at.
- **Hands and faces** do little beyond the signs: nobody turns a shoulder to squeeze by.
- The lamp, the children running round and the feet drawn in are tested, but none is in the film.

## What a builder with Unity does next

1. **Compile** (`node tools/make/compile.mjs build`) and play without the switch: nothing may differ.
2. **The caps:** `-cap-town -cap-town-start -people-make-way`. The stand-ins who walk should part round you. *Nobody does:* `CapTownMakeWay` must run before `CapFolkShown`
   (its order is -50), and `Resources/Ways/cap-landing` must load. The stand-ins show no signs, and those who stand are one mesh and cannot step aside.
3. **The home village:** `-people -people-make-way`, at the fire at 18:30. Walk through the ring where the children play.
4. **Two machines:** each sees its own; check that the other player's feet (`IShared.Feet`) part the crowd too.
5. **Measure** the cost line `CapTownMakeWay.Update` and `VillagePeople.Update` on the small machine.
6. **Give the call a sound:** `WayCalls.Say` has the words; nothing speaks them yet.
7. When a town changes, make its ground again: `dotnet run --project core/Islands -c Release -- make-way grounds` (90 s).

## Making it again

```
dotnet run --project core/Islands -c Release -- make-way film docs/design/studies/149-make-way/market.json out/market
python3 docs/design/studies/149-make-way/above.py out/market/paths.json above.png after 0.02
export BENCH_PEOPLE=$PWD/unity/Assets/Boat/People/Whole
node docs/design/studies/149-make-way/film.mjs market after 10 out
```
