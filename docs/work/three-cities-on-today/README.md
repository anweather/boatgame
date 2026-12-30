# The three great cities brought up to today (#1735, #1736, #1737; brief 529)

Branch `stack/three-cities-on-today`, 30 December 2026. What the PC looks at, and in which order: [the-order-to-look.md](the-order-to-look.md).

**In short: the stack was already in develop. From the ledge in the cave one sees the town again; it was hidden by the way in's own rock. Friends see the same goods and hear the same bells. The rope, the thread and the chair's day are saved. Nobody has seen any of it in Unity.**

## 1 and 2. The merges were made before this branch began

On 28 December develop took in the cities (23de77597). Asked of git: `stack/three-cities-in-the-game` and all five others (a77fc7084, eb74f6000, 81e7a4bee, 1d8e19674 of the PC's walk, and `whoever-is-there-decides`, 678459b09) are ancestors of develop. So there was no clash to solve and no list of them to give. This branch is cut from develop (341d2ced4), and four later commits of develop were merged without a clash.

## 3. Does everything stand?

| Asked | Answer |
|---|---|
| All 79 assemblies, for the Editor, Windows and the Mac | compile, at the branch's tip |
| The lint | no errors, with `inside-known.txt` lower than before |
| The core's tests, **switches off** | about 11,490 pass, 5 are red: the same five, with the same numbers, on develop untouched |
| The core's tests, **all three cities' switches on** | about 11,830 pass, 6 are red: those five, and one that says nobody has asked for the sleeping hills |
| The worlds of today, switches off | the same to the bit: the islands of worlds 1 to 20 match develop's kept prints, which this branch did not touch, and two worlds side by side agree |
| The tools' tests | some 1,300 pass, 10 are red. Nine are red on develop in the same place; `guard-wrapped` is red there in another of its cases. `sky-bench/flight.test.mjs` did not finish in seven minutes and is not judged; `updates.test.mjs` is for Windows and was not run |

- **How on was asked:** in a copy, never committed, the command line also read a variable, and the whole set ran with the words of all three cities at once. The game itself gives one city a game.
- **The five:** the cliff city's streets with no landmark, the bone island's spot like sea bed, the chalk market's terrace fronted 78% where 80 is asked, the island of pools' row of pegs, and the landing in the caps' file over 60 MB (`cap-landing`).
- **What ran where:** the whole set ran on 3799c4f95. After it came the laid stone and develop's four commits; for those the kit's, the cave city's, the sky's, the look's and the dark places' tests ran again, all green.
- **No shader was changed.** Neither the older compiler nor any page was asked again.
- The biggest project ran out of memory here in one piece, so it ran in parts; one timing test (`TheStepCostsLittleForTheShips...`) was red beside other work and is green alone.


## 4. What is mended

| What was wrong | Why | Now | Held by |
|---|---|---|---|
| **From the ledge, the first sight, all was black** | The rock laid round the crack went on before the ledge and closed it like a lid, 5 to 9 m off. The bench had only ever drawn the ledge without the ways | The whole town, [before and now](1-from-the-ledge-before-and-now.jpg). **`hollow-ways.town` must be made again** | a test looks from the ledge over the whole town; it fails on the old rock |
| The market's shaft a third of the page's | The bench and the page had a sun of 3.4; the game's is 1.25 | The hall weighs its sun 2.72 times while one's eye is in it, [before and now](2-the-shaft-under-the-games-sun-before-and-now.jpg); the bench reads the game's numbers | a test of the two numbers |
| Some people green and white in facets | Windows gives a mesh with no laid light its texture coordinates | Develop's mend of 26 December cures it: the fault imitated on the bench [looks the same, and goes](3-the-people-as-windows-read-them-before-and-now.jpg) | the bench alone |
| A white slab by the lamp house | Most likely the bare lime wall beside it, burnt out by its lamp: the page has laid stone there, the game's "rubble" was painted as lime | [Laid stone](4-laid-stone-for-bare-lime-before-and-now.jpg), on about half the houses | the bench alone |
| The yards round the lamps faint | **Not found.** The bench shows them as the page does. Part of it may be the eye: it was photographed 10 s after a jump, two thirds open | The scripted player waits 30 s | |
| Goods and bells each player's own | No message existed | One rule out of stamped deeds: of two hands on one loaf the first has it; who comes late asks the host once. The network's number is 17 | 6 tests |
| The rope's three days, threads and chair's day in no save | | Kept, as long as the rules already say: the gutter three days, a thread for good under its player's lasting number, the chair its day | 3 tests |
| Something laid beside its table could not be taken again, and stayed there the next day | Found on the way | It can, and the table is laid again in the morning | a test |

**The count limits (#1752), partly.** Five long files of the cities are cut at their seams, so files over 400 lines are again what they were before the cities: land plan 9 to 7, city 16 to 15, player 5 to 3.
Still over: long methods (land plan 115, was 105; player 13, was 10), changing statics (land plan 36, was 34; city 87, was 81), the command line's one long file, which the lint wants in one piece, and the browser's shares.

## What is not right yet, worst first

1. Nothing here was run in Unity, and no two copies of the game have been in a city yet.
2. The faint yards round the lamps.
3. In the city above the clouds nobody answers a friend while the host has not been there. Not touched.
4. What is owed at a stall is each machine's own memory. While the host is away, a loaf held by a friend who has gone is missing from its table until the host comes or the morning.
5. Not touched, from the reviews: small dark dashes on rock the sun grazes, the sun's disc before the pillar in the cloud, pits off the ways in the crown, and the rule for new kinds of island that does not know a city's own isle.

## What comes next

The PC's hour and a half, in the order given. Then the rest of #1752, and #1751 before anybody sails to 38 km.

## Tried and dropped

The kit's flint painting for the rubble walls: under lamplight it looks like a leopard.
