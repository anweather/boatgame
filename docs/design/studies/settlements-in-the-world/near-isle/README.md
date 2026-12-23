# The near isle and the near village (#1571, D61)

A second village on an isle of its own, 7.4 km from home at 335 degrees, in every world. Plain C# only: nothing raises it
in play yet. `sheet.png` is the one sheet for the user; the other pictures are its parts. Made again by
`dotnet run --project core/Islands -c Release -- near-isle <folder> [seed]`; the search for its place by `near-isle-place`.
The pictures are the core's plain shapes, not the game's look.

## What a Unity builder must do to raise it

After the one drawer (#1032) and its distance levels (#1033), in the shape of #1036:

1. Call `NearIsleHanded.HandIn(IslandWorld.Current)` before the scene loads, beside `ValleyIsleInPlay`. The isle's plan is
   then `IslandWorld.NearIsle(seed)`, handed out by `Near`; no other island moves.
2. Lay the village with `NearIsle.Isle.Village(seed)`: huts, posts, ways, things and beds as the starting village's plan
   has them (`HomeVillagePlan`), so `HomeVillageDrawn`'s hut, long house, shore and thing drawing can take it once it no
   longer reads `HomeVillageData`'s indexes. `NearVillage.Settlement(plan)` is its one settlement plan; it holds a round
   hut as its square, and the flax plot's fence and gate.
3. Places are in the village's own frame: `NearIsle.Isle.site.ToIsland(p)`, then add `IslandPlan.NearIsleCentre`; turn
   headings by `site.turn` (`IslandWay`).
4. Cut the one pad (the stall-keeper's, `plan.works`) into the isle's heights, and hand its ground map to the ground and
   grass, by the seam #1032 widens (`IslandPlan.VillageWorks`, `VillageGroundOf` read the home island's village only).
5. Draw what has no recipe yet: the ask board, the stall, the salt pans, the flax plot and its fence (the pieces
   `AskBoard`, `Stall`, `SaltPans`, `FlaxPlot`).
6. Keep the isle's palms off the village (`NearIsleTool.Palms` has the rule used in the pictures), and settle whether they
   give coconuts: picked there and sold there, they would pay four times home's price for no crossing.
7. A boat's way in is straight up the bearing of home's side, 155 degrees from the isle's middle, through the reef's gap.
8. Trade: `Settlement.Near(seed, place)` in the economy; `Settlement.Make` would give it the biome's coconuts.
9. Check: compile, the EditMode tests, `IslandSeedsTests`, the quick scripted run's hash, two players, the frame at landing.

## What it shares with a village laid by rules (#1595, #1616)

Both are laid on a ground handed to them (`ISettlementGround`, its prevailing weather with it) and come out as one kind of
plan (`SettlementPlan`), with the same gates and the same check that no way goes through a wall. The near village's ways are
still the starting village's own, not `WornNet`'s; they are now held to the same steepness, measured the same way
(`WornNet.Steepest`, at most 1 in 3): every way to a home, the landing and the shore is under it, and the way to the salt pans
is not (1 in 2.5 at its steepest metre).
