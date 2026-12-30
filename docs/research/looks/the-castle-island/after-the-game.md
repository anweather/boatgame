# The castle island, mended after it was seen in the game (#1823, brief 554)

30 December 2026. What the PC's builder saw in the game ([in-unity.md](in-unity.md)) was mended without Unity: a new bench draws the island by its own shaders and the game's leaf shader
as they stand, in the game's sky, light and tone curve (`tools/castle-bench/`). **None of this has been seen or timed in Unity yet.** It compiles for the Editor, Windows and the Mac.

## What was mended

| | What was wrong | What it is now | Picture |
|---|---|---|---|
| 1 | At dusk the cherries glowed and the woods stayed green | The leaf shader gives every wood of the game about twice the sky's light once the sun is down. This island's plants now have a form of that shader of their own: they darken with the sky, and take warm light from the two lanterns nearest each. | ![](after-the-game/dusk-at-the-pond.jpg) |
| 2 | No banners in the game | Each cloth had one face and it looked inward; the page drew backs, the game does not. Banners, shop curtains, the paper strips at the shrine and the raft's sail now have two. | ![](after-the-game/banners-at-the-keep.jpg) |
| 3 | Steps almost buried | Stones 9 to 14 cm high in two or three pieces, hollow in the middle, with the earth held behind each up to the foot of the next. They are firm, and the people walk on them, not through them. | ![](after-the-game/red-gates.jpg) |
| 4 | Blossom grey-violet from below | Daylight comes through a petal: pale pink in its own shade. | ![](after-the-game/under-the-cherries.jpg) |
| 5 | Torn earth by the rice bridge, a dark stone in the red gates' steps | The laid earth stopped short of every bridge and showed the bare ground; it now runs to the boards. The ground is kept 14 cm under the boards. The dark stone was most likely a step of the temple's way lying across this one where they meet: no step is laid where two ways meet now. | ![](after-the-game/rice-bridge.jpg) |
| 6 | No sound of its own | Canes that knock when the wind leans on them, a spout by the tea room that is seen to tip and knock, the temple's bell seven times at dusk, frogs in the rice, crows on the high trees. Each from its place; the game's own ears dull it by hill and wall. | ![](after-the-game/the-spout.jpg) |
| 7 | Fifteen seconds until it stands | Everything firm was laid one by one: 9,135 boxes and wedges, each an object with its own collider. They are joined into 155 shapes, cooked beside the game. The leaves are painted from the moment one comes near, not after all else. | |

In the pictures of dusk (18.25) and of the low way, both halves are the bench under one sky, the old leaf light on the left. In the others the left half is the game on 29 December and the right half is the bench: the hour, the clouds and the sea differ.
[A minute at dusk by the tea room](after-the-game/a-minute-at-dusk-by-the-tea-room.ogg): the island's own sounds alone, without the sea, the wind, or what hills and walls take away.

## Other islands are as they were

- `node tools/castle-bench/others-alike.mjs` puts the same questions to this branch and to the commit where it left develop, on one machine: the eight sheets of leaves, where every island stands in two worlds, six made islands with their
  ground, plants, rocks and what lies underfoot, a far shape with its rock. **All 37 parts are the same to the bit.**
- The project's own kept prints agree too: twenty worlds' plans (`IslandSeedsTests`, `IslandWorldTests`) and their near isles as raised (`RaisedTheSameTests`). They had gone red on this branch, unnoticed: a print counts every field of a plan,
  and the branch had added an empty one. It is now passed over while empty, as the other later fields are.
- The leaf shader's other three forms compile to the same bytes as before; `tools/castle-bench/alike.test.mjs` keeps the garden's lines out of them.

## What is not right, worst first

1. **Not seen in Unity.** Dusk was judged on the bench, whose sky at 18.4 is darker than the game's was in the pictures. If the cherries are too dim or too bright there, it is two numbers in `Look/Shaders/GardenLight.hlsl` (`GardenPetalDusk`, `GardenDusk`).
2. **The time until it stands is not measured.** On this machine the sums take about 0.5 s beside each other and the leaves 1.3 s; the laying has some 400 short steps where it had 9,300. Under eight seconds is expected, not shown. The log now says both times:
   `CASTLE ISLE laid in ... s, ... s after somebody came near`.
3. **Nobody has judged the sounds by ear.** They were looked at as pictures of their tones and held by tests. The frogs are the most even of them.
4. **The crows are heard and not seen,** and no water is drawn running from the pipe into the spout.
5. The game's own grass and bushes between the trees still have the game's light at dusk, so they may look too green under the darker trees.
6. People close by are still coarse, and the change from far to near can still be seen: not touched.

## What was run

- Every plain test project of the core, a project or a few classes at a time: over ten thousand tests, green but for the two below. The long tests of the islands' kept prints were run too (twenty worlds of plans, twenty of near isles), the other long ones were not.
- Two tests are red and were red before this branch, on this Linux machine, with the same numbers at the commit where it began: `NoGroundDrawnOverTheSeaOnTheBoneCitysIslandLooksLikeTheSea` (one place at (-25, 26)) and
  `TheRowStandsUnderAWallBesideTheWayWithOnePegFree(90210)` (20 cm). They may be green on the PC.
- The tools' tests: one red, not this branch's (the kite page's weather). Three were this island's and are mended: the file of its people had no licence row (they are shaped on MakeHuman's body, CC0), and the bench had no door in `tools/see.mjs`.
- The leaf shader also through the older compiler Unity uses, with Windows' and the Mac's words: all 80 forms.
- The page was made again here for its own test (all green), but not put up: there the steps stand without the earth behind them, as only the game draws that.

## What comes next

1. The PC's builder looks at the pond at 18.4 and the street at noon, walks the red gates and the street, and reads the new log line.
2. Somebody listens: the pond at 17.5, the rice at 20.
3. For the curator: `tools/work/modules.txt` lets `castleislelived` use the faces now (the sounds and the wind are asked there).
