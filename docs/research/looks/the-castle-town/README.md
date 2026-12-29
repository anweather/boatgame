# READY to judge: Pinehold, the castle town round Chambord (#1824, brief 524), first round

**Look first:** [the sheet](sheet.jpg), then walk in it: `node tools/castle-town/make.mjs` makes `pinehold.html` in its folder `build` in ten seconds, one file of 16 MB that opens by a double-click (W A S D to walk, drag to look, T the hour, B the drawbridges, H hides the words).

## In short

- **It stands as asked:** a pine island 1.4 km long, the castle on a cliff 70 m over the ocean, the docks on the other side, one winding road between them, market, crossroads, districts, two walls, alleys behind and under the houses.
- **On foot from the quay one reaches** all four gates, all 42 wall towers by the walls' own stairs, all 80 halls, rooms and towers on the castle's four floors, its roof, the stables, the range and both gardens. That is asked of the very faces that are drawn, and the page walks by the same answer.
- **The walls are shut:** with the gates closed nobody gets in, from outside the town or from the town into the castle.
- **It is light:** 549 thousand triangles at the dearest place on its streets, counted all the way round, ground and pines left out (the pines add up to 76 thousand in a picture). The bone city, the dearest of today's near by, has 858 thousand. From 5 km: 38 thousand.
- **Not seen by anybody in Unity.** Everything here is the page's. It compiles for the Editor, Windows and the Mac.

## Where it differs from the brief

1. **283 homes, not some 130.** A wall long enough for this plan, with towers every 40 to 60 m, stood half empty with 130; and alleys are only narrow where houses stand on both sides. Fewer is two numbers in `CastlePlots` (`Garden`).
2. **Its lines are given, not found.** Shore, streets and walls are written in the recipe for this one island. The planner levels, digs, grades the road and finds the plots, but it cannot yet look at another island and find its own headland. So there is one Pinehold, not one a seed.
3. **A kit of its own means its own shapes too:** they are laid by a small mesh maker (`CastleMason`), not as the building kit's recipes.

## Twelve places, and three more

[The ocean](01-from-the-ocean.jpg), [the bay](02-from-the-bay.jpg), [above](03-from-above.jpg), [the quay](04-the-quay.jpg), [the dock gate](05-the-dock-gate.jpg), [the market](06-the-market.jpg), [the High Street](07-the-high-street.jpg), [an alley](08-an-alley.jpg), [before the castle](09-before-the-castle.jpg), [the court](10-the-castle-s-court.jpg), [the double stair](13-the-double-stair.jpg), [the roof](14-the-roof.jpg); [the archers' line](11-the-archers-line.jpg), [the stables](12-the-stables.jpg), [the market in the evening](17-the-market-in-the-evening.jpg). The [grey plan](grey-plan.jpg) beside [chalk's, the cone's and the stilt city's](../city-recipes/grey-plans.jpg): I cannot take it for one of them.

## Five rounds, the worst three of each

| Round | Worst | Mended by |
|---|---|---|
| 1 | the cliff black and striped; the wall's end towers ran down to the sea; paving like great flags | faces turned, buttresses and blocks; towers stand on the brow; small setts in rows |
| 2 | the castle's court one bare lawn; the wall's foot scalloped by the ditch; black patches on the cliff | drive, avenue, yards; the ditch cut to the wall; the far shape casts no shade on the near one |
| 3 | the stair's hall dark; its banisters a saw; round trees like lollipops | light falls from the lantern; one running line; crowns of six lumps |
| 4 | alleys wide and green; blank gables on the quay; rubble like a giraffe's hide | yard walls, small houses, rooms overhead; windows; rough courses |
| 5 | a cottage half buried by the High Street; the cliff like cut paper; upright streaks in the sky | none stands where the bank is higher than its sill; roughness in the rock; the high cloud laid across |

After the fifth the quay's ground was raised to its edge, and an archer put behind his rope.

## Not right yet

- **People and horses are stiff stand-ins** made of a few cones. The game has its own people.
- **Houses are shut.** One goes into the castle, the church, the guildhall's open floor and the market hall; no common or noble house has a room behind its door.
- **From the bay the castle is small:** its towers and lantern show over the roofs, no more. From the ocean it is all one sees.
- The castle's rooms are sparely furnished, and the same few pieces come back. The user's own stairs inside two of the towers are not made.
- Some alleys west of the crossroads are still broad. Garden beds are rows of green cones.
- The two drawn states of a bridge are there; nothing turns the windlass.
- Shadows and corners are the page's own drawing, not the game's.
- How fast the page runs on a real graphics card I could not measure here.

## What the game needs to take it

In this order, each a task of its own:

1. **The user's word** on the page, and on the 283 homes.
2. **A place in the world:** a switch, off, and an island of its own. It brings its whole ground with it (`CastleGround`), as the ships' city brings its decks; the land-first door (`ILandFirst`) must take a second sort of plan.
3. **Its stuffs as the game's:** 23 stuffs (`CastleStuff`) set to materials of the library that are kept as files. The faces hand over position, normal, colour; the winding should be asked by a test first, for the page draws both sides.
4. **Drawn by distance:** 64 m pieces at 48, 170 and 950 m, as `CastleWeight` counts them. Where a person stands comes from the same faces (`solid`).
5. **The range:** butts that a thrown spear sticks in. They are solid straw, 2.3 m wide.
6. **The drawbridges** moved by a hand on the windlass, shared by all players.
7. **Its people:** the rest of its guide, then doors, work and days.

## Checked

- `core/Tests.Castletown`: 17 tests pass. The lint has no errors. `tools/check/unity-compile.mjs`: all 80 assemblies compile.
- The page walked by its keys (`walked.mjs`): over a bridge that is down, not over one that is up, stopped by a wall, up one flight from the ground to the roof. Its ten shaders draw by Direct3D 11 (`windows.mjs`).
- Two small moves outside: the recipe reader's common part is a file of its own now (`FreshCity/RecipeFields.cs`, `RecipeMistake.cs`), used by the ships' city too.

The two tests of the docs and tools paths are red here as on `develop`, none of it from this work.
