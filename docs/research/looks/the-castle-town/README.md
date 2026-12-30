# READY to judge: Pinehold, the castle town round Chambord (#1824, brief 526), second round

**Look first:** [the sheet](sheet.jpg), then walk in it: the page **castle-town** (`returns.json` has its link), or `node tools/castle-town/make.mjs`, which makes `pinehold.html` in its folder `build`, one file of 21 MB that opens by a double-click (W A S D to walk, drag to look, T the hour, B the drawbridges, H hides the words).

## In short

- **The curator's nine faults are each worked on;** the table below says how far.
- **It can stand in the game,** with `-castle-town` (off: nothing is read, made or asked). A pine island of its own, 18 to 40 km from home by the world's seed. **Nobody has seen it in Unity.** It compiles for the Editor, Windows and the Mac, and its sums are held by 13 tests of their own.
- **On foot from the quay one reaches** four of four gates, 42 of 42 wall towers, all 80 halls and rooms of the castle, and now the rooms of the inns, the smithy, the bakers and one noble house.
- **It is under the dearest city of today** (858 thousand triangles): 823 thousand at the dearest place on its streets in the page, 804 thousand as cut for the game; trees and people come on top in both. From 5 km: 53 thousand.

## The nine faults of the first round

| Fault | Now | Still short |
|---|---|---|
| 1 the cliff from the ocean | the game's own broken cliffs in beds, with buttresses, clefts, ledges, fallen blocks, stacks and surf ([ocean](01-from-the-ocean.jpg), [its foot](18-the-foot-of-the-cliff.jpg)) | in low sun it is very orange |
| 2 the castle's roof | much higher, with chimneys, dormers, turrets and lantern; cones taller; slate instead of blue paint ([garden side](15-the-castle-s-garden.jpg), [roof](14-the-roof.jpg)) | |
| 3 trees | the game's leafed trees: spruce, pine, young, aspen, snags, windfalls, fern, oak ([wood](16-in-the-wood.jpg)) | the floor of the wood is one green |
| 4 walls | hoardings, arrow slits, banners, damp and moss, ivy, smoke from the hearths ([dock gate](05-the-dock-gate.jpg)) | |
| 5 fields | long strips in ridge and furrow, hedges, corn with an edge, stooks, a windmill that turns, sheep ([fields](17-the-fields-and-the-windmill.jpg)) | from near by the standing corn's edge looks bitten |
| 6 streets | narrower, houses leaning, goods with shapes, carts, barrels, washing, dogs and hens; every door over a sloping lane has its stone steps ([High Street](07-the-high-street.jpg)) | alleys behind yards are long blank walls ([alley](08-an-alley.jpg)) |
| 7 people and horses | the game's own people walk, trade, stand guard; archers loose at the butts; grooms with horses ([archers](11-the-archers-line.jpg)) | the horses are my own shapes |
| 8 the bay side | the headland and roofs raised: the castle crowns the town ([bay](02-from-the-bay.jpg)) | that picture looks through a longer lens than the others (27 degrees); to the bare eye the castle is smaller |
| 9 rooms | [inn](21-in-the-inn.jpg), [smithy](22-in-the-smithy.jpg), [bakery](23-in-the-bakery.jpg), [a noble house](24-in-a-noble-house.jpg), with fires, tables and lamps | nobody is in them; the other noble houses are shut |

Beside them: cogs with hulls of lapped strakes and goods on [the quay](04-the-quay.jpg), and lamplight on [the evening market](20-the-market-in-the-evening.jpg).

## Rounds of this second round, the worst three of each

| Round | Worst | Mended by |
|---|---|---|
| 1 | the cliff dark and half hidden; no trees drawn; corn hanging in the sky | the ground opened where the rock stands; each picture its own unit; the frame set back |
| 2 | stone speckled; clothes black; a million triangles | one way a face; near colours joined; what is only seen at hand in small pieces |
| 3 | the raised castle's road too steep; an alley blocked; the boards of a hoarding across the wall walk | a new climb; kerb things off the alleys' mouths; no boards where one walks |
| 4 | fires like green teeth; walls over doors lit as outdoors; **nobody could get into the noble house** (its door hung a metre over the yard) | flames and embers; the inner face told apart; steps to every door, and a test that walks in |
| 5 | an empty quay with crude ships; a dark evening market; slate blue as paint | goods, people and cogs; the 16 nearest lamps light ground, walls and people; a greyer slate |

## In the game

All of it is `Scripts/CastleTown/InWorld/` (its `CLAUDE.md` says which file does what).

- **Its ground** is the page's, on the same grid of 2 m: held to 2 cm by a test. The game raises it, plants its own pines, and draws the ocean cliff as it draws its other broken cliffs. No tree stands in a street, no rock in the town.
- **Its stuffs** are looks of the building kit with the material library's kept paintings, in four tones each; the rest shares one palette of 256 colours. No shader of its own.
- **Drawn** in squares of 40 m at 24, 48, 170 and 950 m; at most 978 draws all the way round, before the camera leaves any out. From farther off one coarse shape beside the island's.
- **Solid** where the page is: each square's body is cooked off the main thread.
- **Not there yet:** its people, beasts and smoke, the turning mill, light from its lamps on the ground, and the bridges are drawn down for good.

**For the PC's builder:** start with `-castle-town`; the log says `CASTLE world 1: the castle town at ...`. Look first at (1) whether ground pokes through the paving in the middle distance, (2) grass on the paving, (3) the stuffs' scale and colour beside the page's, (4) frame time as the squares are hung (2 ms a frame allowed).

## Not right yet, worst first

1. What Unity shows and does not yet show right: [in-unity.md](in-unity.md), with its pictures and frame times.
2. How fast the page runs on a real graphics card I could not measure.
3. Rooms without anybody in them; the castle's own rooms are sparely furnished.
4. Its lines are written for this one island: there is one Pinehold, not one a seed.

## What comes next

1. The PC's builder sees it in Unity and mends what the sums could not show.
2. The town's people in the game, from the same list the page uses (`plan.folk`), through the crowd the cities have.
3. The drawbridges by the windlass, shared by all players; butts a thrown spear sticks in.

## Checked

- `core/Tests.Castletown` 18 of 18, `core/Tests.Castleinworld` 13 of 13, `core/Tests.World` 96 of 96 (a crew must be started alike with `-castle-town`: `SameWorld`). The lint: no errors. `unity-compile.mjs`: all 81 assemblies.
- `walked.mjs`: over the bridge that is down, not over the one that is up, stopped by a wall, up the stair to the roof, nothing thrown.
- `windows.mjs`: all 13 shaders draw by Direct3D 11. For the people's shader the checker (`tools/walk-page/windows/Host.c`, on `feature/walk-page-third`, not in this branch) had to be told of one more kind of picture, whole numbers (`0x8DCA`), or it lays two kinds on one unit, which the page does not. That one line is worth taking there.
- The [grey plan](grey-plan.jpg).
