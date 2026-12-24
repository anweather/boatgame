# What hands can do in a town

Made by the core's `town-hands` on 2026-12-23, with no Unity: `town-hands <folder> <place ...>`, then `town-hands together <folder>` for `things.json`
(every town's list, for the browser page) and this count, and `town-hands map <folder> <place>` for the drawing. Each thing comes from the recipe that draws it, so a town changed is gathered again
with nothing to keep by hand. How it is built and proved: `unity/Assets/Boat/Scripts/City/Scene/CLAUDE.md`.

![The town on stilts from above](stilt-quarter.jpg)

The town on stilts from above. **Orange** arrows: ladders, pointing up. **Red**: door leaves at their hinge, with the arc they swing. **Blue**: seats, the
tick the way one looks. **Violet**: beds. **Yellow**: what sounds. **Green**: what can be taken. **Grey**: there, but nobody can come to it.

## The count

"41 of 42" means one does not work; one number means all do.

| Town | Ladders climbed | Door leaves that open | Doorways with no leaf | Seats | Beds | What sounds | What can be taken | Of kinds |
|---|---|---|---|---|---|---|---|---|
| fjord-village | 0 | 0 | 0 | 61 of 70 | 23 of 24 | 0 | 61 of 62 | net float 40, basket 21 |
| coastal-village | 0 | 0 | 0 | 83 of 95 | 32 | 0 | 64 | net float 36, basket 28 |
| field-village | 0 | 0 | 0 | 70 of 84 | 28 of 30 | 0 | 24 of 27 | basket 24 |
| forest-village | 0 | 0 | 0 | 18 of 31 | 8 of 12 | 0 | 15 of 18 | basket 15 |
| mountain-village | 0 | 0 | 0 | 31 of 39 | 11 of 14 | 0 | 2 | basket 2 |
| tundra-village | 0 | 0 | 0 | 20 of 29 | 7 of 9 | 0 | 8 of 9 | basket 4, net float 4 |
| valley-quarter | 0 | 0 | 0 | 258 of 272 | 98 | 0 | 213 of 214 | basket 122, net float 91 |
| fjord-town | 0 | 126 | 0 | 10 of 12 | 0 | 0 | 910 of 1135 | fish 897, bread 6, cheese 4, basket 3 |
| stilt-quarter | 41 | 44 | 13 | 115 of 134 | 99 of 129 | 34 | 1048 of 1171 | basket 477, cup 412, fish 158, net float 1 |
| stilt-quarter-low | 40 of 41 | 44 | 13 | 118 of 134 | 103 of 129 | 15 of 34 | 1041 of 1179 | basket 483, cup 395, fish 162, net float 1 |
| cap-landing | 0 | 57 | 1 | 122 of 171 | 91 | 4 | 971 of 1017 | cup 596, bread 235, basket 137, net float 3 |
| home-village | 0 | 0 | 8 | 11 | 16 of 19 | 2 | 141 of 145 | fish 47, basket 44, coconut 33, net float 11, cup 6 |
| hulk-landing | 33 | 42 of 45 | 6 | 185 of 200 | 50 of 89 | 7 | 220 of 238 | cup 220 |
| giant-landing | 4 of 5 | 40 | 1 | 117 of 121 | 67 of 70 | 42 | 473 of 475 | cup 158, fish 131, rope 92, basket 92 |
| rookery-landing | 0 | 45 | 1 | 25 of 39 | 12 of 31 | 1 | 622 of 755 | basket 252, seabird egg 195, fish 139, rope 20, cup 16 |
| cone-landing | 0 | 0 | 46 | 46 of 48 | 112 | 10 | 352 of 570 | net float 185, cup 105, bread 60, basket 2 |
| chalk-quarter | 1 | 46 | 4 | 202 of 210 | 113 of 119 | 7 | 591 of 609 | cup 216, basket 163, bread 96, cheese 74, rope 21, lamp 21 |

The seven old villages (fjord, coastal, field, forest, mountain, tundra and the valley's quarter) are drawn with open doorways and no leaf: nothing to swing. So are the town on the cone
and the home village. A ship's ladders are climbed by the same rules (`ShipClimb.Line`, `LadderWalkTests`).

## What does not work, and why

- fjord-village: 6 seat, nobody can come to it
- fjord-village: 4 seat, something hangs # m over it
- fjord-village: 1 good, nobody can come near it
- coastal-village: 9 seat, nobody can come to it
- coastal-village: 3 seat, something hangs # m over it
- field-village: 12 seat, nobody can come to it
- field-village: 4 seat, something hangs # m over it
- field-village: 3 good, nobody can come near it
- forest-village: 17 seat, nobody can come to it
- forest-village: 3 good, nobody can come near it
- mountain-village: 10 seat, nobody can come to it
- mountain-village: 1 seat, something hangs # m over it
- tundra-village: 10 seat, nobody can come to it
- tundra-village: 1 seat, something hangs # m over it
- tundra-village: 1 good, nobody can come near it
- valley-quarter: 8 seat, nobody can come to it
- valley-quarter: 6 seat, something hangs # m over it
- valley-quarter: 1 good, hangs higher than an arm reaches
- fjord-town: 225 good, hangs higher than an arm reaches
- fjord-town: 2 seat, nobody can come to it
- stilt-quarter: 74 good, nobody can come near it
- stilt-quarter: 49 good, hangs higher than an arm reaches
- stilt-quarter: 46 seat, nobody can come to it
- stilt-quarter: 2 seat, something hangs # m over it
- stilt-quarter: 1 seat, no room for the knees
- stilt-quarter-low: 138 good, hangs higher than an arm reaches
- stilt-quarter-low: 39 seat, nobody can come to it
- stilt-quarter-low: 19 sound, hangs higher than an arm reaches
- stilt-quarter-low: 2 seat, something hangs # m over it
- stilt-quarter-low: 1 ladder, going up: it is not taken by walking into it
- stilt-quarter-low: 1 seat, no room for the knees
- cap-landing: 46 good, hangs higher than an arm reaches
- cap-landing: 38 seat, no room for the knees
- cap-landing: 8 seat, something hangs # m over it
- cap-landing: 3 seat, nobody can come to it
- home-village: 3 good, nobody can come near it
- home-village: 2 seat, nobody can come to it
- home-village: 1 seat, something hangs # m over it
- home-village: 1 good, hangs higher than an arm reaches
- hulk-landing: 52 seat, nobody can come to it
- hulk-landing: 18 good, nobody can come near it
- hulk-landing: 3 door, opens # degrees only, stopped by what grows beside it
- hulk-landing: 2 seat, something hangs # m over it
- giant-landing: 5 seat, something hangs # m over it
- giant-landing: 2 seat, nobody can come to it
- giant-landing: 1 ladder, no floor to stand on at its head
- giant-landing: 1 good, hangs higher than an arm reaches
- giant-landing: 1 good, nobody can come near it
- rookery-landing: 130 good, hangs higher than an arm reaches
- rookery-landing: 26 seat, nobody can come to it
- rookery-landing: 7 seat, no room for the knees
- rookery-landing: 3 good, nobody can come near it
- cone-landing: 211 good, hangs higher than an arm reaches
- cone-landing: 7 good, nobody can come near it
- cone-landing: 2 seat, nobody can come to it
- chalk-quarter: 14 seat, nobody can come to it
- chalk-quarter: 12 good, nobody can come near it
- chalk-quarter: 6 good, hangs higher than an arm reaches

- **Nobody can come to it** is mostly rooms the game's feet cannot reach yet (0.36 m wide, 1.68 m tall): stairs with a low head in the stilts and the cliff,
  half hulls that cannot be entered among the ships. They are the faults `../kept-towns/README.md` lists; the same rooms are walked by the slimmer body of `TownsWalkedTests`.
- **The three leaves of the ships** (the sail loft, the net loft, the rope walk) meet their own hull at 5 degrees. They stay open, as drawn.
- **The big family's ladder** on the giant ends under a roof with no floor a body can stand on.
- **The tide stair** in the stilts is not taken by walking into it at low water (why was not looked into); at mean water it is climbed.
- **A lit lamp is not taken:** its light would stay behind. Only the 21 unlit ones on the chalk city's racks can be.

## The rules, in short

- **Ladders** (`LadderWalk`): walk into one and you are on it; forward goes the way you look; step off at either end; one full hand slows, two forbid; a jump lets go.
- **Doors** (`TownDoorsHeld`): a push of a hand or the body. Shops, works and the inn stand open by day; a home is shut but not barred. At night all but the inn and what is
  everybody's are barred by who lives there, and open from inside. A home's and the inn's fall to after 3 seconds with nobody by. A leaf waits for whoever is in its way.
- **What sounds** (`TownStruck`): a house's bell brings somebody to the door, a mooring post's the ferry. The watch's bell, a square's drum and the storm's gong in a storm make the
  town take in and shelter. Struck for nothing: all who hear stop, look out to sea, then at you, and the keeper comes to ask; again within ten minutes, the keeper holds it still for ten.
- **What is taken** (`TownGoodsTaken`): the first food of the day off a home's table is a guest's. Else the owner holds out a hand and is paid in goods by the barter there is.
  Put back, all is well. Walked off with, they call once, then it is owed, and asked for first the next time.
