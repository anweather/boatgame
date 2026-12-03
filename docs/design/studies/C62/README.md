# C62. A door on every entered building, opened by a hand when it is unlocked

The owner, 2026-11-28: "We need doors on the houses that opens if you interact and it's unlocked." Every entered bone
building had a real doorway, floor and room since C59, with a rye mat rolled over the lintel standing for its door.
It now has a real door leaf, and the core knows from its people's days when that leaf is open, shut or locked. The
Unity half (a hand swinging it, its collider, its sound, two players) is not built: its list is at the end.

## The rules (proposed for the owner)

`unity/Assets/Boat/Scripts/Talk/CityDoors.cs`, tested by `core/Tests.Islandmaker/CityDoorsTests.cs`. A door is **open**, **shut**
or **locked**, read at any moment from the game clock and the people's days (`Folk`, K31), which come from the seed:
nothing is stepped, nothing is rolled, so every machine sees the same door.

- **A home** (all the households at one door together) is **unlocked while one of its people is in and awake**: at
  home, sheltering, resting at home, or at a home craft at their own door. It is **locked when all are out or all are
  asleep**. *Proposed.*
- **Its people open and shut it passing through:** for a game minute either side of a walk leaving home or coming
  home, the door stands open (`PassHours`), then is shut again (or locked behind the last one out).
- **A shop, the inn, a works with a door** stands **open while one who works there is at work in it** (its keeper's or
  its crew's day: the bone city's spans are 9 to 13 and 14 to 18, a rest at work counting), else it is **locked**.
  *Proposed:* "a shop is unlocked in its open hours", the open hours being when someone is in it, so a keeper who goes
  home at noon shuts the shop for that hour.
- **The two stores** (the oil store, the bone store) are **always locked**. The oil store is laid by the plan as a works;
  the caller says it is a store (`CityDoors`' `store`, from the kit: every leaf it hangs is a store's).
- **The sign from outside** (the bone guide's stuff): an unlocked leaf has its **latch cord** of rope hanging out on its
  street face by its free edge; locked with nobody in, a **rib bar** lies across the doorway outside in two rope loops;
  locked with its people asleep inside, the cord is **drawn in** and there is no bar. A store is always barred. So a
  player reads, before touching it: cord out, it opens; bar across, nobody is in; no cord and no bar, they are asleep.
- A door with no leaf (the workshop's open end, the fishmonger, the try-works, the hall, the market) has nothing to lock.

## Mawas (bone, seed 13) through a day

`dotnet run --project core/Islands -c Release -- doors` (`core/Islands/DoorsTool.cs`; [the table alone](doors-bone-seed13.md)).
At the middle of each hour of a fair day, by kind: unlocked of all; of the unlocked, how many stand open (`o`); of the
locked, how many barred (`b`) or with the cord drawn in (`c`). The bone city wakes at 8 and sleeps at 23:30.

| Hour | kelp hut (homes) (74) | rib house (homes) (222) | baleen maker (1) | bone carver (1) | oil seller (1) | inn (1) | baleen screen-house (1) | bone store (1) | oil store (1) |
|---|---|---|---|---|---|---|---|---|---|
| 00:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 01:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 02:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 03:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 04:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 05:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 06:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 07:30 | 0/74 (74 c) | 2/222 (220 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 08:30 | 34/74 (2 o, 40 b) | 135/222 (6 o, 87 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 09:30 | 17/74 (57 b) | 74/222 (147 b, 1 c) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 10:30 | 10/74 (64 b) | 55/222 (166 b, 1 c) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 11:30 | 9/74 (65 b) | 55/222 (166 b, 1 c) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 12:30 | 10/74 (64 b) | 69/222 (152 b, 1 c) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 13:30 | 30/74 (1 o, 44 b) | 136/222 (4 o, 86 b) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 14:30 | 18/74 (56 b) | 88/222 (133 b, 1 c) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 15:30 | 12/74 (62 b) | 70/222 (152 b) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 16:30 | 12/74 (62 b) | 70/222 (152 b) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 17:30 | 12/74 (62 b) | 70/222 (152 b) | 1/1 (1 o) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) | 1/1 (1 o) | 0/1 (1 b) | 0/1 (1 b) |
| 18:30 | 48/74 (26 b) | 130/222 (1 o, 92 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 19:30 | 48/74 (26 b) | 129/222 (93 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 20:30 | 48/74 (26 b) | 128/222 (94 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 21:30 | 48/74 (26 b) | 128/222 (94 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 22:30 | 74/74 | 222/222 | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |
| 23:30 | 0/74 (74 c) | 0/222 (222 c) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) | 0/1 (1 b) |

What it shows: the whole city asleep and locked from 23:30 to 08:00 (cords in); at 08:30 more than half the homes open
as people wake, and a few doors stand open as people leave; by 09:30 two thirds of the homes are barred (all out at
work, the market or play) and every shop, the inn and the screen-house stand open; at 13:30 the noon brings people home
(136 rib houses unlocked); from 18:30 the workplaces are barred and about 60% of homes are unlocked, the rest out (half the
city goes to the rib hall at dusk); at 22:30, all home and awake, every home unlocked. The bone store has
nobody who works in it, and both stores stay barred.

## The leaves

`unity/Assets/Boat/Scripts/IslandMaker/City/KitLeaf.cs` (any city: a leaf as its own recipe, hung at one jamb, how far
it swings clear, how it is drawn) and `BoneDoors.cs` (the bone city's leaves), tested by `core/Tests.Islandmaker/KitDoorTests.cs`.

- **In the guide's stuff:** a house's, a shop's and the inn's leaf is **baleen plates** edge to edge on a rib frame
  (two stiles, three rails), their tops a little uneven as the ends' are; the kelp hut's a **rye mat** lashed on a rib
  frame; a store's **driftwood planks** (the kit's shared worn plank: the city has no tree and buys its planks, as the
  yard does) on two rib ledges and a brace. The guide names no hide, so there is no hide leaf (a question below).
- **Hung at one jamb**, the hinge on the leaf's inner face, swinging **inward** so it never passes over the street; it
  opens to the widest angle (to 180 degrees, folded flat against the inside of the wall) whose whole swing touches
  nothing the recipe draws, worked out from the finished recipe the first time its leaves are asked for (a few ms a
  building). Each doorway is offered its ways in turn (`KitLeaf.Choice`): one leaf at the seed's jamb, at the other, or
  a **pair** of leaves meeting in the middle or a little to one side, each a little lower at the top if none folds
  flat; the first whose every leaf folds back flat wins, a way counting only where each leaf at rest stands clear of
  every room's walking space (a body's width round it), every threshold and the plot's edges.
- **Where each kind's leaf goes:** the rib house's end, the bone carver's workroom: behind the end's rye mat, so it folds
  flat against the mat (the room now starts 7 cm further in, `BoneDoors.Folded`); the oil seller, the baleen maker, the
  screen-house and the inn: at the wall's inner face, folding flat against it (the oil seller's narrow vault takes a
  pair of unequal leaves); the side-on rib house: a pair swinging in under the hood to 107.5 degrees; the **kelp hut**
  has no room inside to swing a leaf (its room is a small square in the round), so its pair of rye-mat leaves **swings
  out under its own porch** to 72.5 degrees, never past the plot's street edge.
- **The rolled mat over the lintel is gone** wherever a leaf hangs (`Entry` and `EnterBy` in `BoneKit.cs` now call
  `BoneDoors.InAFrame` and `InAWall`); the stores' doors get a barred driftwood leaf before their dark opening.
- `KitMesh` draws every leaf (near only, as the rooms' floors): open by default, shut with its cord out, or shut and
  barred (`KitMesh.leaves`), a store's always barred.

**Proved:** `KitRoomTests` (every bone kind entered or shut, every room clear to a head and a body in, every threshold
clear) passes with each leaf drawn open and with it shut and unlocked (the room clear, the threshold clear but for its
own leaf, which swings open clear of all drawn); `KitDoorTests`: every walled kind has a leaf in its doorway and each
store one barred one; every leaf swings clear at every 2.5 degrees, never over the street, rests out of the rooms'
walking space, the thresholds and where one sits; a leaf shut fills its doorway, its bar outside reaching past both
jambs and its cord on its street face; each leaf a recipe of the bone city's looks; the same recipe hangs the same
leaves; the mesh draws them near, not far.

### Each kind's leaves shut and open

`dotnet run --project core/Islands -c Release -- kind bone "<kind>" --doors <folder>` (`core/Islands/DoorPicture.cs`,
the kind tool with no Unity, as C58 drew its turret): the four variations a row each (the rib house's and the kelp hut's
four blueprints); the columns from the street shut (cord out), shut and barred, open, and open from inside the room
looking out; below, each leaf's recipe alone from its street face and its back. Each sheet's `.md` lists every leaf
(stuff, jamb, in or out, size, how far it opens).

| Kind | Sheet | What hangs |
|---|---|---|
| rib house | [sheet](bone-rib-house-doors.png), [leaves](bone-rib-house-doors.md) | baleen, one leaf folding flat behind the end mat; side-on a pair to 107.5; the double a leaf at each household's door |
| kelp hut | [sheet](bone-kelp-hut-doors.png), [leaves](bone-kelp-hut-doors.md) | rye mat, a pair swinging out under the porch to 72.5; the pair of huts a pair at each hut's door |
| bone carver | [sheet](bone-bone-carver-doors.png), [leaves](bone-bone-carver-doors.md) | baleen, a pair into the workroom, folding flat |
| oil seller | [sheet](bone-oil-seller-doors.png), [leaves](bone-oil-seller-doors.md) | baleen, a pair of unequal leaves in the narrow vault |
| baleen maker | [sheet](bone-baleen-maker-doors.png), [leaves](bone-baleen-maker-doors.md) | baleen, one leaf 1.06 m |
| baleen screen-house | [sheet](bone-baleen-screen-house-doors.png), [leaves](bone-baleen-screen-house-doors.md) | baleen, one leaf 1.16 m |
| inn | [sheet](bone-inn-doors.png), [leaves](bone-inn-doors.md) | baleen, one leaf 1.36 m |
| oil store | [sheet](bone-oil-store-doors.png), [leaves](bone-oil-store-doors.md) | driftwood, barred, 1 x 1.18 m |
| bone store | [sheet](bone-bone-store-doors.png), [leaves](bone-bone-store-doors.md) | driftwood, barred, 2.2 x 2.58 m |

## What the Unity half must do

1. Draw each leaf as its own body pivoting on its hinge (`KitLeaf.hinge`, `Turn(degrees)`, its solids `At(degrees,
   cordOut)`), not merged into the building's mesh, with its cord and its bar (`bar`) shown by the door's state; the
   city's mesh (`KitMesh`) now draws the leaves fixed open as a stand-in until then.
2. Ask `CityDoors.At(door, day, hour)` from the game clock for each door near a player (matching `CityDoor.door` to the
   building's leaves): swing an open leaf to `opens`, a shut or locked one to 0; draw the bar when locked with nobody in,
   the cord when unlocked.
3. A hand that touches a shut, unlocked leaf and pushes swings it open (D7: no new button; the hand's touch and the way
   it moves say it), the leaf following the hand to `opens`; a locked one moves a finger's width and stops, with a
   rattle of the bar or the latch. Shut again by pulling from inside or pushing from outside.
4. A collider for a shut leaf in its doorway (the shell's threshold is open for it), none (or a thin one along its wall)
   open; a swing pushes a player aside, never through.
5. Its sound: the creak of baleen on rib, the rye mat's soft slap, the plank's knock; the bar dropped into its loops.
6. Two players: the host owns each door's state; a door a player has swung is the host's until the people's day next
   changes it (the townsfolk passing through it shut it behind them).

## Questions for the owner

- Are the lock rules right: a home unlocked only while someone is in and awake, a shop only while someone works in it
  (so it shuts for its keeper's noon), the stores always locked?
- The sign: a rope **latch cord** hung out to say "unlocked", a **rib bar** across outside for "nobody in", and the cord
  drawn in at night: does it read, or would you rather one sign?
- The brief named a **hide on a bone frame**: the bone guide has no hide (its people build of rib, vertebra, baleen,
  kelp and rye). The houses' leaves are baleen plates and the hut's a rye mat. Should the guide gain a hide (a seal's or
  a whale's skin)?
- The kelp hut's door **swings out** onto its porch, as the hut has no room inside for it. Is that right for the hut?
- Several doors are a **pair of narrow leaves** (the side-on house, the bone carver, the oil seller, the hut), as one
  leaf would not fold back clear. Are double doors fine, or should those doorways be widened in their walls instead?
- Leaves a little lower than their doorway (by up to 0.18 m, where the kelp lining comes low over it) leave a gap at the
  top: acceptable?

## Checks run (cloud, no Unity)

`node tools/check/picked.mjs d4634c04 --run`: every test project (the change touches `core/GameModules.props`, so the
picked set is all 21), all passed (`Tests.Islandmaker` 150 tests), and the tools' tests (269 pass, 20 skipped, 0 fail);
`node tools/work/lint.mjs`: no errors. Not run here: the Editor's compile and EditMode tests, `kit.mjs` on the
workbench and the walk-in in play (a Unity machine's, at the merge).
