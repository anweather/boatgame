# Walked: can a person walk the lashed ships? (2026-12-23)

The user, 2026-12-22: "Check that things like ladders don't end or start in walls." A person 0.30 m wide and 1.62 m tall was sent over all of the
town as it is drawn on this branch (`walked hulk-landing`, `core/Islands/TownWalk*.cs` on `chore/walked-towns`; merge or copy those files to run it here,
with a folder after the key for a small picture of each fault). The places are x, height, z in the ground's metres.

| What | Walked | Wrong |
|---|---|---|
| door | 45 | 30 |
| home | 44 | 15 |
| walk | 1 | 1 |
| way | 95 | 9 |

The body sees a ladder only where a recipe says so (`KitPart.Stair`, or `KitRecipe.climbs` on chore/walked-towns). A place under "Cut off" that has a ladder of yours drawn as plain parts is walked once the ladder is named; one with none needs a way.

## Cut off

- way 26 (a raft of Pump Lane): not come to from where the walk began; set down on it, a person walks 562 m2 more (at 326.5, 1.5, 271.0)
- way 56 (the tar boiler): not come to from where the walk began; set down on it, a person walks 202 m2 more (at 352.9, 2.1, 267.0)
- way 24 (a raft of the breakers' float): not come to from where the walk began; set down on it, a person walks 105 m2 more (at 344.9, 1.8, 201.1)
- way 61 (the eel woman's half hull): not come to from where the walk began; set down on it, a person walks 92 m2 more (at 331.4, 1.4, 242.0)
- way 58 (the ferry boys' half hull): not come to from where the walk began; set down on it, a person walks 79 m2 more (at 330.0, 1.4, 217.3)
- way 69 (the driftwood man's half hull): not come to from where the walk began; set down on it, a person walks 62 m2 more (at 333.2, 1.5, 338.3)
- way 16 (a raft of the net green): not come to from where the walk began; set down on it, a person walks 24 m2 more (at 330.7, 1.5, 263.8)
- way 68 (the crab man's half hull): not come to from where the walk began; set down on it, a person walks 20 m2 more (at 333.6, 1.3, 347.3)
- way 60 (the mussel woman's half hull): not come to from where the walk began; set down on it, a person walks 19 m2 more (at 330.8, 1.5, 234.4)
- way 17 (the watch): not come to from where the walk began; set down on it, a person walks 13 m2 more (at 249.6, 1.9, 204.3)
- way 15 (a raft of the washing raft): not come to from where the walk began; set down on it, a person walks 3 m2 more (at 331.2, 1.4, 313.2)
- way 20 (the grass ship): not come to from where the walk began; set down on it, a person walks 0 m2 more (at 317.5, 2.3, 242.9)
- way 19 (a raft of Pump Lane): not come to from where the walk began; set down on it, a person walks 0 m2 more (at 325.3, 1.9, 228.2)

## Homes

- the rag sorter's half hull: nobody can come to its door (at 334.3, 1.8, 284.5)
- the bilge boys' half hull: nobody can come to its door (at 335.4, 1.7, 309.5)
- the pump mender's half hull: nobody can come to its door (at 335.2, 1.7, 292.2)
- the pilot's stern: its floor 2.8 m up: 0.0 of 33.7 m2 reached (at 262.4, 5.3, 273.3)
- the bilge boys' half hull: its floor: 0.0 of 9.8 m2 reached (at 337.3, 1.6, 306.5)

## Ways not walked their whole length

- way 1 (a raft of the finger): not walked for 18.4 m, from 290.4, 183.2 to 290.4, 201.6 (at 290.4, 0.8, 192.4)
- way 20 (the grass ship): not walked for 17.0 m, from 318.9, 241.8 to 318.9, 225.0 (at 318.9, 0.8, 233.4)
- way 67 (the bilge boys' half hull): not walked for 4.9 m, from 335.3, 309.6 to 332.9, 313.9 (at 334.1, 0.8, 311.8)
- way 60 (the mussel woman's half hull): not walked for 4.3 m, from 330.1, 234.3 to 325.8, 234.3 (at 328.0, 0.8, 234.3)
- way 60 (the grass ship): not walked for 4.3 m, from 323.0, 234.3 to 318.9, 234.3 (at 321.0, 0.8, 234.3)
- way 72 (the gangway): not walked for 3.8 m, from 308.7, 309.8 to 306.9, 312.4 (at 307.8, 0.8, 311.1)
- way 65 (the pump mender's half hull): not walked for 1.9 m, from 335.0, 292.1 to 333.2, 291.6 (at 334.1, 0.8, 291.9)
- way 18 (a raft of the grass ship's step): not walked for 1.6 m, from 318.9, 244.8 to 318.9, 243.4 (at 318.9, 0.8, 244.1)
- way 19 (a lean-to): not walked for 1.6 m, from 324.4, 229.0 to 323.0, 229.0 (at 323.7, 0.8, 229.0)
- way 64 (the rag sorter's half hull): not walked for 1.6 m, from 334.1, 284.5 to 332.6, 284.0 (at 333.4, 0.8, 284.2)

## Door leaves that swing into something

- the ferry boys' half hull: its door leaf, 113 degrees open, goes into the ferry boys' half hull (kit.oldplank) (at 331.3, 0.9, 216.6)
- the oar maker's hull: its door leaf, 143 degrees open, goes into the oar maker's hull (kit.hulloldtar indoors) (at 273.9, 1.7, 230.4)
- the tar boiler: its door leaf, 143 degrees open, goes into the tar boiler (kit.oldplank indoors) (at 353.3, 1.7, 267.4)
- the rope walk: its door leaf, 0 degrees open, goes into the rope walk (kit.oldplank) (at 296.0, 1.8, 361.6)
- the net loft: its door leaf, 0 degrees open, goes into the net loft (kit.oldplank) (at 336.8, 1.8, 324.3)
- the sail loft: its door leaf, 0 degrees open, goes into the sail loft (kit.oldplank) (at 262.7, 1.5, 322.5)
- the ferrywoman's stern: its door leaf, 135 degrees open, goes into the ferrywoman's stern (kit.oldsail indoors) (at 302.9, 3.1, 241.5)
- the net mother's stern: its door leaf, 113 degrees open, goes into the net mother's stern (kit.rope indoors) (at 285.5, 2.8, 277.0)
- the figure carver's stern: its door leaf, 135 degrees open, goes into the figure carver's stern (kit.hullbrown indoors) (at 310.4, 1.8, 241.5)
- the knot judge's stern: its door leaf, 143 degrees open, goes into the knot judge's stern (kit.hullbrown indoors) (at 272.8, 2.6, 311.7)
- the cooper's hull: its door leaf, 173 degrees open, goes into the cooper's hull (kit.oldsail indoors) (at 275.9, 3.0, 267.2)
- the rope seller's hull: its door leaf, 143 degrees open, goes into the rope seller's hull (kit.oldplank indoors) (at 284.1, 1.8, 299.8)
- the bell ringer's hull: its door leaf, 158 degrees open, goes into the bell ringer's hull (kit.oldsail indoors) (at 272.4, 2.7, 266.3)
- the block maker's stern: its door leaf, 135 degrees open, goes into the block maker's stern (kit.hullbrown indoors) (at 312.7, 1.7, 276.6)
- the cook's hull: its door leaf, 158 degrees open, goes into the cook's hull (kit.hulloldtar indoors) (at 284.1, 2.0, 330.2)
- the widow's half hull: its door leaf, 113 degrees open, goes into the widow's half hull (kit.oldplank) (at 332.0, 1.1, 224.1)
- the smokehouse: its door leaf, 143 degrees open, goes into the smokehouse (kit.oldplank indoors) (at 361.8, 1.5, 267.4)
- the eel woman's half hull: its door leaf, 113 degrees open, goes into the eel woman's half hull (kit.oldplank) (at 333.7, 1.0, 242.0)
- the bilge boys' half hull: its door leaf, 113 degrees open, goes into the bilge boys' half hull (kit.oldplank) (at 335.3, 1.0, 308.6)
- the old pumper's half hull: its door leaf, 113 degrees open, goes into the old pumper's half hull (kit.oldplank) (at 336.0, 0.9, 301.1)
- the pump mender's half hull: its door leaf, 113 degrees open, goes into the pump mender's half hull (kit.oldplank) (at 336.0, 1.1, 291.9)
- the rag sorter's half hull: its door leaf, 113 degrees open, goes into the rag sorter's half hull (kit.oldplank) (at 335.2, 1.1, 284.2)
- the twins' half hull: its door leaf, 113 degrees open, goes into the twins' half hull (kit.oldplank) (at 335.6, 0.8, 258.1)
- the driftwood man's half hull: its door leaf, 113 degrees open, goes into the driftwood man's half hull (kit.oldplank) (at 335.5, 1.0, 338.2)
- the inn: its door leaf, 180 degrees open, goes into the inn (kit.wornplank indoors) (at 277.9, 1.9, 204.1)
- the fire watcher's half hull: its door leaf, 113 degrees open, goes into the fire watcher's half hull (kit.oldplank) (at 356.0, 0.9, 277.7)
- the crab man's half hull: its door leaf, 113 degrees open, goes into the crab man's half hull (kit.oldplank) (at 336.0, 0.9, 347.3)
- the oakum pickers' half hull: its door leaf, 113 degrees open, goes into the oakum pickers' half hull (kit.oldplank) (at 339.5, 0.9, 196.6)
- the ferryman's half hull: its door leaf, 113 degrees open, goes into the ferryman's half hull (kit.oldplank) (at 333.6, 1.1, 250.1)
- the mussel woman's half hull: its door leaf, 113 degrees open, goes into the mussel woman's half hull (kit.oldplank) (at 333.2, 0.9, 234.1)

## Windows with something across them

- the rope walker's hull: the block maker's stern (kit.hulloldtar) stands across its window outside (at 318.1, 2.9, 266.8)
- the knot judge's stern: the wreck broker's stern (kit.hulltar) stands across its window outside (at 270.6, 2.8, 306.6)
- the rope seller's hull: the knot judge's stern (kit.freshplank) stands across its window outside (at 278.3, 3.0, 303.3)
- the rope seller's hull: the knot judge's stern (kit.freshplank) stands across its window outside (at 278.3, 2.9, 301.0)
- the salvage seller's hull: the block maker's stern (kit.oldplank) stands across its window outside (at 309.3, 3.0, 267.1)
- the salvage seller's hull: the block maker's stern (kit.hulloldtar) stands across its window outside (at 309.3, 3.0, 269.4)
- the block maker's stern: the salvage seller's hull (kit.hullbrown) stands across its window outside (at 310.5, 2.6, 271.5)
- the rope walker's hull: the block maker's stern (kit.hulltar) stands across its window outside (at 318.1, 2.9, 264.5)
- the block maker's stern: the salvage seller's hull (kit.hulltar) stands across its window outside (at 310.6, 5.7, 271.3)
- the wreck broker's stern: the old captain's stern (kit.oldplank) stands across its window outside (at 262.7, 2.6, 306.6)
- the wreck broker's stern: the old captain's stern (kit.hullbrown) stands across its window outside (at 262.7, 5.5, 305.4)
- the old captain's stern: the wreck broker's stern (kit.hulloldtar) stands across its window outside (at 261.2, 2.7, 307.4)
- the sail patcher's hull: the wreck finder's stern (kit.freshplank) stands across its window outside (at 264.2, 2.8, 233.9)
- the sail patcher's hull: the wreck finder's stern (kit.freshplank) stands across its window outside (at 264.4, 2.8, 236.2)
- the wreck finder's stern: the sail patcher's hull (kit.hulloldtar) stands across its window outside (at 263.1, 2.7, 237.3)
- the wreck finder's stern: the sail patcher's hull (kit.hulltar) stands across its window outside (at 263.0, 5.7, 238.1)
- the chandler's hull: the ferrywoman's stern (kit.hulltar) stands across its window outside (at 299.3, 2.8, 233.3)
- the chandler's hull: the ferrywoman's stern (kit.hulloldtar) stands across its window outside (at 299.3, 2.8, 235.6)
- the ferrywoman's stern: the chandler's hull (kit.freshplank) stands across its window outside (at 300.6, 2.9, 234.3)
- the ferrywoman's stern: the chandler's hull (kit.freshplank) stands across its window outside (at 300.7, 2.9, 236.7)
- the lamp trimmer's hull: the oar maker's hull (kit.hullbrown) stands across its window outside (at 280.7, 3.0, 229.4)
- the lamp trimmer's hull: the oar maker's hull (kit.hullbrown) stands across its window outside (at 280.7, 3.0, 231.8)
- the oar maker's hull: the lamp trimmer's hull (kit.oldplank) stands across its window outside (at 279.4, 2.8, 230.8)
- the oar maker's hull: the lamp trimmer's hull (kit.hulloldtar) stands across its window outside (at 279.4, 2.8, 233.2)
- the oar maker's hull: the lamp trimmer's hull (kit.hulloldtar) stands across its window outside (at 279.3, 2.8, 235.5)
- the cooper's hull: the net mother's stern (kit.hulltar) stands across its window outside (at 281.8, 2.9, 267.5)
- the cooper's hull: the net mother's stern (kit.hulloldtar farthest indoors) stands across its window outside (at 281.8, 2.9, 269.8)
- the bell ringer's hull: the pilot's stern (kit.hullbrown) stands across its window outside (at 266.6, 2.7, 269.5)
- the figure carver's stern: the ferrywoman's stern (kit.wornplank farthest indoors) stands across its window outside (at 308.2, 2.8, 234.3)
- the net mother's stern: the cooper's hull (kit.hulltar) stands across its window outside (at 283.0, 2.8, 271.6)
- the figure carver's stern: the ferrywoman's stern (kit.hulloldtar) stands across its window outside (at 308.2, 2.8, 236.7)
- the figure carver's stern: the ferrywoman's stern (kit.hulloldtar) stands across its window outside (at 308.5, 5.4, 236.3)
- the lasher's hull: the net mother's stern (kit.hulltar) stands across its window outside (at 290.5, 2.6, 268.8)
- the lasher's hull: the net mother's stern (kit.hulltar) stands across its window outside (at 290.6, 2.6, 271.1)
- the lasher's hull: the net mother's stern (kit.hulltar) stands across its window outside (at 290.5, 2.6, 266.5)

## Rooms something else passes through

- the net loft: the driftwood man's half hull comes through its room (at 341.7, 3.0, 327.1)

Not judged, for the checker found no floor at the height their rooms are said to be at: the upper floors of the berth reeve's stern, the cooper's hull, the ferrywoman's stern, the figure carver's stern, the flagship, the inn, the lantern maker's hull, the oar maker's hull, the pump mender's half hull, the rag sorter's half hull, the sail loft, the salvage seller's hull, the wreck finder's stern.

## To look at

68 pieces of furniture or cloth read as coming out through their own wall. The checker may be reading an open wall; look only where something shows from outside.
