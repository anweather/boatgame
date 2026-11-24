# What lands first

Made from each task's needs in `docs/backlog/tasks.json` by `node tools/backlog.mjs render` (or `order`): change the
needs there, not this file. A task lands in the wave after the last of the open tasks it needs; a wave's tasks can be
worked side by side. "Holds back" counts the open tasks that wait on a task, directly or through others.

## Land these first

Open tasks that need nothing open and hold the most back.

| Task | Status | Holds back | What it holds back directly |
|---|---|---|---|
| B284 (#67) The water damps a boat's roll: eddies off the hull, not one fixed damping for ev | ready | 8 | B285 (#68) |
| K03 (#211) Site interiors as plans: rooms, passages and levels for every site kind (caves,  | decide | 7 | K04 (#212) |
| F15 (#19) One table of distance bands (near, middle, far, sky) and one distance: from the  | later | 6 | F16 (#20), F17 (#21), F18 (#25), F19 (#22), F20 (#23), F22 (#26) |
| R03 (#153) Two-player tests and debug rows register themselves, not listed in shared files  | blocked | 6 | W13 (#91) |
| W12 (#90) Sailors, boats and loose things are moved across the world's seam with no jump ( | later | 6 | W13 (#91), W02 (#89) |
| B294 (#114) Held weapons: a boat hook and an oar fend off and strike, by the swing of the ha | doing | 5 | B297 (#119), B298 (#120), B299 (#116), K20 (#246) |
| B289 (#107) Chance moments: one shared draw that every player sees the same, shown while it' | doing | 4 | B290 (#108), B291 (#109), B292 (#110), B293 (#111) |
| K01 (#207) The world's layout decided: seascapes' shares and pattern, the world radius (600 | decide | 4 | K07 (#228), K08 (#225) |
| K22 (#257) The closed economy in the core: settlements make and use goods by their people's | ready | 4 | K23 (#258), K24 (#259), K25 (#260), K26 (#261) |
| F11 (#4) The sea reflects the sky from the sky itself, and at night is never brighter tha | doing | 3 | F12 (#14), F13 (#15) |
| I01 (#199) The island maker in play: MadeIslands installed as the islands' plan's source (K | later | 3 | I04 (#209), I05 (#210), I06 (#220) |
| B18 (#149) A player figure of our own in place of the dressed robot | decide | 2 | B32 (#99) |
| B263 (#60) Many oars worked from one rowing place on the lower deck; more players add power | ready | 2 | B267 (#63), G06 (#262) |
| I09 (#202) Generated islands' plants by biome (forest height, palms, open grass) and their  | ready | 2 | I10 (#203), K18 (#244) |
| B12 (#129) Something to hold a heading by (the sun, the pole star) | later | 1 | B24 (#130) |
| B151 (#94) The waterfall and the stream (the second island) | ready | 1 | B154 (#95) |
| B228 (#137) A wave master for each domain: far apart, each player masters their own sea (D19 | ready | 1 | B229 (#138) |
| B262 (#59) The wheel on the wheel deck steers the ship and holds where it is left (the user | ready | 1 | G06 (#262) |
| B264 (#61) Rope ladders up the masts and a crow's nest to stand in (the user) | ready | 1 | T63 (#57) |
| B265 (#56) The ship's inside: no sea within the hull, light below, the cabin's beds and por | ready | 1 | T63 (#57) |
| B272 (#41) In fog, how far the village fire and the reef's surf are heard: the fire is sile | decide | 1 | B67 (#40) |
| B295 (#118) Ramming: a boat struck by another's bow is holed and left sinking, never sunk ou | doing | 1 | B298 (#120) |
| F08 (#11) Boats, players, palms and sails take the same air as the land and sea: one fog l | ready | 1 | F27 (#12) |
| F25 (#5) The far haze and the sky are one set of sums, not two copies; storms, rain and n | ready | 1 | R15 (#156) |
| K12 (#231) Sights that shape the ground: a sea arch, a sinkhole, a crater rim, a stair of f | later | 1 | K13 (#232) |
| L11 (#256) Birds fish where the fish schools are: the birds' fishing grounds and the school | later | 1 | G03 (#222) |
| R04 (#154) The weather is read by those who need it, not pushed into them by the sky's one  | ready | 1 | R07 (#159) |

## The longest chains

Weighted by size (S 1, M 2, L 4): the work that must land one after another.

- 18: K03 (#211) → K04 (#212) → K06 (#219) → K09 (#226) → K10 (#227)
- 16: K03 (#211) → K04 (#212) → B32 (#99) → S02 (#126)
- 13: B284 (#67) → B285 (#68) → B286 (#69) → B287 (#70) → B288 (#71) → B307 (#236) → B309 (#237) → B310 (#253)
- 8: I01 (#199) → I04 (#209)
- 8: I01 (#199) → I06 (#220)
- 7: R03 (#153) → W13 (#91) → W02 (#89) → W03 (#83) → W05 (#84)
- 7: R03 (#153) → W13 (#91) → W02 (#89) → W04 (#86) → W06 (#87)
- 6: B294 (#114) → B297 (#119) → B300 (#121)
- 6: B294 (#114) → K20 (#246)
- 6: F15 (#19) → F18 (#25) → F22 (#26)
- 6: I01 (#199) → I05 (#210)
- 6: K22 (#257) → K24 (#259) → K26 (#261)

## The waves

### Wave 1 (94)

- **doing:** F11 (#4), B289 (#107), B294 (#114), B295 (#118), B296 (#115)
- **ready:** R04 (#154), R06 (#158), T70 (#167), T65 (#164), F29 (#6), F25 (#5), F30 (#194), F08 (#11), F09 (#9), F23 (#8), B305 (#195), B306 (#196), B262 (#59), B263 (#60), B264 (#61), B265 (#56), B237 (#77), B116 (#35), B238 (#43), B118 (#36), B162 (#103), B159 (#30), B160 (#31), B161 (#32), B163 (#104), B111 (#39), B128 (#46), B121 (#45), B69 (#47), B71 (#48), B228 (#137), T10 (#160), B135 (#33), B151 (#94), H04 (#131), B284 (#67), I17 (#255), I09 (#202), K22 (#257)
- **blocked:** R03 (#153), B274 (#66), T46 (#169), B28 (#141)
- **decide:** T57 (#163), B272 (#41), B40 (#78), B31 (#98), B18 (#149), X01 (#79), G01 (#215), G02 (#216), G04 (#217), G05 (#223), I02 (#205), I03 (#206), K01 (#207), K03 (#211), K15 (#230), K17 (#241), K21 (#243)
- **later:** R11 (#155), T72 (#193), F15 (#19), F21 (#27), T04 (#168), B271 (#139), T67 (#165), W12 (#90), X04 (#105), L03 (#173), C02 (#174), B46 (#170), B117 (#37), B72 (#44), B34 (#74), B33 (#73), B13 (#97), B12 (#129), B23 (#133), B25 (#145), B26 (#146), B29 (#148), B308 (#235), I01 (#199), L10 (#254), L11 (#256), K12 (#231), K14 (#233), K19 (#245)

### Wave 2 (39)

- **doing:** B290 (#108), B291 (#109), B293 (#111)
- **ready:** R07 (#159), F27 (#12), F12 (#14), T63 (#57), B229 (#138), B154 (#95), B285 (#68), B297 (#119), B299 (#116), I10 (#203), K23 (#258), K24 (#259), G06 (#262)
- **blocked:** B67 (#40)
- **decide:** G03 (#222), I04 (#209), I05 (#210), I06 (#220), K04 (#212), K07 (#228), K08 (#225)
- **later:** R15 (#156), F13 (#15), F16 (#20), F17 (#21), F18 (#25), F19 (#22), F20 (#23), B267 (#63), W13 (#91), B24 (#130), B298 (#120), K13 (#232), K18 (#244), K20 (#246), K25 (#260)

### Wave 3 (9)

- **ready:** B286 (#69)
- **decide:** K05 (#218), K06 (#219)
- **later:** F14 (#16), F22 (#26), W02 (#89), B32 (#99), B300 (#121), K26 (#261)

### Wave 4 (6)

- **ready:** W03 (#83), W04 (#86), B287 (#70), B292 (#110)
- **decide:** K09 (#226)
- **later:** S02 (#126)

### Wave 5 (4)

- **ready:** W05 (#84), W06 (#87), B288 (#71)
- **decide:** K10 (#227)

### Wave 6 (1)

- **doing:** B307 (#236)

### Wave 7 (1)

- **later:** B309 (#237)

### Wave 8 (1)

- **later:** B310 (#253)

