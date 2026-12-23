# The hulk landing (the city of lashed hulks, one quarter from the water)

Made fresh beside the old city code, which is untouched. `plan.md`: the quarter in plain words, its five, its rounds and what is
weak. `kinds.md`: the six kinds of building against the guide. `insides.md`: the rooms, and who lives in them. `town.md`: how it works as a town, with
its key map, where people walk, and every home's walks. The pictures stand here, the kinds' sheets in `kinds/`.

- **Code** (all in `unity/Assets/Boat/Scripts/`): the plan `IslandMaker/City/Villages/HulkLanding.cs`, the ground
  `IslandMaker/City/Grounds/HulkLandingGround.cs`, the kinds `IslandMaker/City/HulkLandingKit.cs`, what stands between them
  `HulkLandingWorks.cs`, a hull's planks, rails, ropes and sails `HulkShapes.cs`, the rooms `HulkCabins.cs`, `HulkFurniture.cs` and `HulkHomes.cs`,
  what the people share `HulkLandingGreens.cs`, the town's sums `HulkTown.cs`. Ground keys `hulk-landing` (calm water),
  `hulk-landing-crest` and `hulk-landing-trough` (the same quarter lifted and dropped by a swell).
- **The plan sheet:** `dotnet run --project core/Islands -c Release -- hulk-landing <plan.png>`.
- **A picture:** e.g. the landing in a low sun:
  `node tools/kit-bench/bench.mjs scene hulk-landing landing out/ --eye 290.4,2.8,184.6 --at 290.6,7.2,214 --fov 68 --sun 13,250 --sun-colour 1,0.72,0.46 --sun-strength 1.95 --high 0.32,0.42,0.62 --low 0.95,0.72,0.55 --glow 0.9,0.5,0.25 --haze 1000,60 --lit 0.6 --whole 95 --reach 420 --size 1600x900`.

## What a builder with Unity does next

1. Compile (nothing here has been compiled by Unity), then picture ground key `hulk-landing` with `tools/measure/city/ground.mjs`.
2. **Make it move.** Each hull already stands by one place and turn (`HulkLanding.Stand`) and each street is a row of short rafts, so
   both can ride the game's own waves. The crest and trough are two still poses; the brows and deck planks are proved to reach in both.
3. Give the game what the bench stands in for: the lamps (`KitRecipe.glows`), dark water between the hulls, the smokehouse's smoke.
4. Walk it: brows, the gangway, the deck planks, the stairs inside and round the mast, and the ladders have no colliders of their own yet.
5. Distance levels: 2.0 million triangles whole and 178,000 plain, against 150,000 for a settlement (D53). The street rafts (360,000)
   and the things in the streets (295,000) come first: both are a few shapes over and over and want instancing. The rooms (about 390,000) need
   drawing only when their door is near.

## For the user to decide (the guide is not changed)

- **The hulls are bigger than the guide's:** 21 to 27 m ships' hulls, not 14 m longships; at 14 m a door in the side and a room behind it
  do not fit, and the streets have no walls. Keep?
- **The flagship is bigger too:** 50 m by 13, her mast 41 m over the water; the guide has 39 m by 9 and 12.7 m high, cut down to stumps.
- **Doors are in the ships' sides, on the street,** for the middling hulls; the guide has a plank to the stern and a deckhouse.
- **Streets are 1.8 to 6.8 m wide,** not 12, 8 and 4: a wide street of planks stops being a crack between ships.
- **The Ring runs about 4 m from the flagship's side,** not 12, so she towers over it.
- **Red is the rare colour,** kept for the flagship and the posts that lead to her; some hulls are bleached and never tarred. The guide
  has neither.
- **A causeway to the island** joins the Ring to the beach; the guide does not say how people get ashore.
- **The five** in the guide's `plan.md` say "not yet": this quarter's could be its first.
- **Where people get fresh water and children play** was not in the guide: rain caught in sails over butts, and rafts kept for play.
- **Left for other quarters:** the drowned bell, the great hull (the store), the breaking yard whole (here only one wreck being broken).
