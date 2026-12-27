# #1745: birds and trees as large as they are, and trees the wind keeps low (`-true-size`, off)

**Round four, the curator's choice: the closed roof belongs to the forest islands. Home keeps its wood as it was before the wind, and only 32 trees at the edge of its windward cape bend.**

Left before any wind, right now: [home's cape with its row](18-home-cape-its-row.jpg), [home's weather side, 1 km](19-home-weather-side-kept.jpg), [3 km](20-home-3-km-kept.jpg), [the ridge](21-the-ridge-kept.jpg),
[the forest island's weather side](22-forest-weather-side-final.jpg), [and close](23-forest-close-final.jpg).

| Two strangers told nothing | said |
|---|---|
| From where does the wind blow? (home's cape) | from the left, both, by the leaning trunks; 75% and 70% sure. It is from the left |
| Is this island green? (home, 1 km) | yes, both, "with a lot of bare rock" |
| What is this island like? (the forest island) | both: a low, dark, densely wooded island behind a sheer wall. Both say its crowns from near are "boulders or folded paper", the cliff a built sea wall |

- **Leaf on home's cape: 34.0% before, 32.0% now**, two points, all that was allowed; at 1 km 35.0% and 34.7%. That is why the row is 32 trees and not 40 to 60: 44 cost 2.2 points, 60 cost 2.6. (The script of round three was not kept; this one counts 34 where that one counted 33.)
- **Which trees** (`WindSign`): within 60 m of the shore, blown hard, the 32 nearest the one farthest to windward. Rows on the crest were tried first, as asked: at 200 to 350 m they sank behind the hill's edge and
  could not be seen. They are bent as the old ones of round three are (taller than round two's, leaning more), or they were too small to read.
- **In world 2 only 13 bend:** few trees stand on its windward capes. Worlds 1, 3 and 4 have 32.
- **Everything else on home is as without the switch:** no tree added, left out or moved, the palms, shore trees and undergrowth too. The low hill trees that filled gaps and the trunkless hill tree, candlenut and bamboo are taken out.
- **The forest island is unchanged:** 339,680 triangles from the bench (363,316 before the wind). A test holds the whole wood's far shapes at 680,208 (703,844 before).
- **Ordinary islands with a wood** close by the same rule, and their oak, hawthorn, birch, red pine and buttress tree now lose their buried trunks too. **It hardly shows there:** 34 of 4,217 trees on [a pine island](25-a-pine-island.jpg), 104 of 1,043
  on [a jungle island](24-a-jungle-island.jpg). Gaps are not filled. A roof like the forest island's would want the rule that each tree covers the next (`ShapeWood`), which only that island has: **a choice for the curator.**
- The eyes of round three were not written down but for the cape's, so the other five are close to its pictures, not the same. Nothing was seen in Unity; it compiles as Unity does.
- Not clean: the lint ends with 12 errors, none new, all on this branch before; and the same two tests of the Door's falls fail as in round two.

Home: `--eyes "-770:-430:3>-715:-140:28,-1800:-300:3>0:0:120,-3700:-200:3>0:0:120,-760:-330:3>-650:-190:40"`; forest: `--eyes "-1150:-420:3>0:0:60,-420:-300:3>-200:0:40"`; both `--plants [--truly] --fov 42 --size 1280x720`.

# Round three: the green (home's roof is taken back in round four)

**Round three, the green: leaf covers 50% of the slope on home's cape. It was 33% before the wind and 15% with single umbrellas. The price: the wind sign is weaker there.**

[Home's cape](12-home-cape-closed.jpg) (left before any wind, right now), [its weather side from 1 km](13-home-weather-side-1-km.jpg), [from 3 km](14-home-3-km.jpg),
[the high ridge](15-the-ridge.jpg), [the forest island's weather side](16-forest-weather-side.jpg), [and close](17-forest-close.jpg).

| Share of the slope's dots that are leaf | before the wind | single umbrellas | now | triangles before | now |
|---|---|---|---|---|---|
| home's cape | 33% | 15% | **50%** | 746,358 | 746,466 |
| home's weather side, 1 km | 37% | - | 46% | 988,635 | 979,717 |
| home from the village's side, 1 km | 41% | - | 42% | 979,723 | 973,355 |
| the high ridge, from the wood | 61% | - | **54%** | 798,765 | 796,995 |
| the forest island's weather side | 56% | 43% | **54%** | 363,316 | 339,680 |

- **Where it is not as green as before:** the high ridge and, by two points, the forest island. On the ridge the trees stand on rock too steep to close; the forest island's cliff was partly hidden by crowns that hung over it.
- **Is this island green?** Six of six strangers: yes. All six pictures were tries of the same view; only the last two saw this one.
- **From where does the wind blow?** The last two: from the left, but both call it a weak guess, for the slant "follows the hillside". Before the roof closed it was six of six, sure. A closed roof on a slope that
  itself rises to leeward cannot tell the two apart. I tried taller old trees, more of them, and leaning beach trees; none made strangers sure. **This wants the curator's choice**: more single bent trees on the cape
  (`WindCushion.OldOnes`, 0.86 now: lower is more) cost green.
- **They also say** the leaves are too large and look like flat cards smeared along the slope. That is the far shape: three sprays a tree, stretched over a broad crown. Finer ones cost triangles.

**The rule** (`WindCushion`): crowns 1.5 times as broad, at least 0.55 as high as wide; what is under the crown is sunk, without its trunk. The roof lies along the slope. A tree more than half hidden is left out and
gaps in a wood are filled with home's own hill tree, so meadows stay open. One tree in seven inside a wood stands out of it bent, most on a crest, all at a cliff's edge or by the water: on home 3,087 trees are roof and 1,627 stand alone, more than the "few" asked for, to save the sign. Beside paths (5 m), in kept sights and at the seat nothing closes.
Beach trees lean, and palms turn their own lean to leeward (their fronds stream already). The village's trees are only as bent as the wind there.

**Not done, not known:** the grass carpet is laid by the wind of the moment in its shader, with no number for the wind of the years, so it was left. On other islands trees close but gaps are not filled, and trees other than home's
hill tree, candlenut and bamboo keep their buried trunks; none was pictured. Who leaves the path on the weather side walks through leaves at eye height. A tree left out is also one trunk fewer. Beach trees' trunks lean, what a sailor bumps into stays upright.
Nothing was seen in Unity, milliseconds are not measured. The lint ends with the 12 errors of the stack below this branch, none of them from this round.

`node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants [--truly] --fov 42 --eyes "-770:-430:3>-715:-140:28"`; the leaf is what differs from the same picture with `--without plants`, on the dots that differ from `--without plants+ground`, sand left out.

**Round two, the wind: the sign works, the height does not.** Six strangers told nothing:

| | said | true |
|---|---|---|
| From where does the wind usually blow here? ([home's cape](10-home-cape.jpg), right) | from the left: **6 of 6**, by leaning trunks and flat crowns | from the left |
| How high is the Door, from 1 km? ([was, now](7-door-1-km-wind.jpg)) | 150, 150, 150, 150, 150, 300 m; **middle 150**, 250 was the goal | 285 m |

**Why the height still fails.** The rim's trees are no longer the ruler. Five of the six now measure by the grove at the island's *left foot*, which they take for trees of 6 to 10 m. It is 10 to 13 m
trees and palms, partly in the lee, that overlap into one clump. Several said that the tiny trees on top speak for 250 to 300 m, and still trusted the foot. The rule was not bent to get
the number. The next try is something of sure size at the foot (a boat, a hut, a person), not more work on trees.

## The rule

- `WindPruned` (plain C#) gives each place one number, how blown it is: the prevailing wind, the height over the sea, open water to windward, the rim, and what ground or wood stands to windward. From it come height, lean and crown.
- **On the Door's western top** the middle tree goes from 17.2 m to 5.5 m (they were 17 m, not the 22 the note took them for). Low down 14.5 m stays 14.3. 335 trees of 18 m or more still stand, of 571.
- **The wind it reads is new, and an old fault came out:** plants were combed by `WeatherSteering`, the way storms drift, which points anywhere against the wind that blows. Measured over eight worlds and three
  places, the wind belts' own wind is right within 27 degrees at the 19 places with a steady wind. At the other five (four of them the Door) the wind swings, so there the sign is weaker. Belts and trees now read one sum (`WindBands`).
- **No tree moves, and no kept print of a seed moves.** Without `-true-size` nothing changes at all.
- **Masts on twenty worlds:** the lying logs, which are what the game takes for timber, are untouched. Straight trees of 20 m within 250 m of the forest island's landing: 102 at the least, 845 at the most.
- On the forest island each tree covers the next: the seaward edge is low and the wood rises inward. Of about 2,400 mast trees a world, 587 to 1,752 are left; the timber looks thinner from the weather side.
- A reef gatherer in the near village now says: "A tree on a cape leans away from the wind it knows best. On a still day, ask the tree." It is said without the switch too.

## Round two: not done, and not known

- **The table mountain is not drawn:** it is on `feature/a-mountain-with-a-cave`, not in this branch.
- **The chalk cliffs from 400 m are not drawn.** The bench draws broken cliffs only where a gorge is. One chalk island was drawn from the sea and the top: it has almost no trees, and nothing can be seen to change.
- **Beach trees and home's palms** still stand upright beside the leaning ones; two strangers noticed. The drawn grass carpet is not pressed down either, only planted tufts and bushes.
- Home's woods and ordinary islands' do not cover each other as the forest island's do: 22% of home's trees are blown hard, most on the high western slopes.
- Belts set to another width by hand (`beltKm`) move the wind and not the trees.
- Nothing was seen in Unity, and milliseconds are not measured. It compiles as Unity does.
- The lint still ends with 12 errors, all from the stack this branch stands on; this branch's own (the world's statics) is paid back, 164 where the stack had 165.
- Two tests of the Door's falls fail (`TheWallBesideItIsTheRingsRock`, `TheRockIsWetWhereTheWaterFalls`), as they did before this work.

Pictures: [3 km](8-door-3-km-wind.jpg), [8 km](9-door-8-km-wind.jpg), [on the Door's rim](11-the-doors-rim.jpg). The home bench's fault "bad line: pass sky" is mended.
`node tools/ashore-bench/bench.mjs draw 1 home <folder> --plants --truly --fov 42 --eyes "-770:-430:3>-715:-140:28"`

# Round one: birds and crowns

**The answer: it does not make the Evening Door look higher.** Twelve strangers told nothing, six for each picture from 1 km ([old left, new right](1-door-1-km.jpg)): how high?

| | said, in metres | middle |
|---|---|---|
| old | 180, 150, 150, 150, 150, 150 | 150 |
| new | 120, 170, 150, 180, 150, 150 | 150 |
| it is | 285 | |

All twelve measured by the same thing: the clump of trees on the right-hand top, taken for trees of 8 to 20 m, mostly 10 to 12. They stand some 18 m in the picture. A finer crown did not make
anybody take them for taller trees. Only 0.14% of the picture's dots changed: a dozen trees carry the whole answer. Nobody named the birds as what told them. "About 100" of before was said of other
pictures, so 150 is not a gain of this work. Several said by themselves what is missing: a boat, a house or a person; and that rock with no haze looks near.

**What I would try next:** a ship or a hut at the foot, and the low haze of #1746, before more work on crowns. Many more trees on the rim, and true tall ones among them, are untried.

Pictures, old left and new right: [3 km](2-door-3-km.jpg), [8 km](3-door-8-km.jpg), [morning](4-door-morning.jpg), [evening](5-door-evening.jpg), [the rim close](6-the-rim-close.jpg).

## Birds: how large they were drawn, and are

At 1080 dots high and 60 degrees. "Share" is how much of one dot the bird covers.

| | life | was | at 300 m | at 1 km | at 2 km | at 5 km |
|---|---|---|---|---|---|---|
| tern | 0.75 m | 1.7 times life everywhere | 2.3 dots, share 0.55 | share 0.05 | not drawn | not drawn |
| booby, hawk | 1.5 m | 1.7 times | 4.7 dots | share 0.20 | share 0.05 | not drawn |
| frigatebird | 2.2 m | 1.7 times | 6.9 dots | share 0.42 | share 0.11 | not drawn |
| gull half way | 1.35 m | 1.7 times, 4.1 at 1 km, 5.7 at 2 | 4.2 dots | share 0.16 | share 0.04 | not drawn |
| a line going home | 1.4 m | 2.1 times at 100 m, 5.0 at 1 km, 6.9 at 2 | 4.4 dots | share 0.17 | share 0.04 | not drawn |

(The birds of an island's own colonies have bodies only within 1.5 km, as before. We have no swallow.)

- **No growing.** Under four dots from tip to tip a bird is a soft dot as dark as its share; under 2% it is not drawn.
- **How far must a crew read them?** The rules promise birds as a shore's sign from 8 and 12 km, but what is read is the line that flies home *past the boat*. At true size the big birds are still read
  in 60 of 60 looks toward the shore, noddies in 52 to 55, but **puffins (0.58 m) were lost: 40 of 60**, where 45 are asked. Mended by number: longer lines, higher, and closer together the smaller
  the bird. Now 52 to 55 of 60 (`TrueSizeTests`; "read" is three birds or more with a share of 0.15). Over a shoal 96 gulls in place of 38: a grain of 11 dots from the 1.2 km a fisher reads it.
- **The wheel over a bird mountain** was blobs 9 m wide. Now a faint grain of the same darkness with 420 single birds in it.
- **Set loose:** a colony has five times the birds, and a boat within 130 m, somebody on foot within 26 m or a swimmer calling within 160 m sends them up for a minute. On the forest island 591 of 705 are in
  the air after 12 s. A shout by voice does nothing yet: the game hands no loudness to the birds.

## Trees from 240 m on

| | triangles before | now | sky it covers: near tree | before | now |
|---|---|---|---|---|---|
| timber | 140 | 134 | 107 m2 | 145 | 91 |
| resin | 150 | 134 | 96 | 107 | 80 |
| pine | 100 | 94 | 52 | 44 | 40 |
| aspen | 98 | 86 | 23 | 31 | 21 |

The old far timber tree was a third larger than the tree it stood for. Now 16 small lumps with gaps, no larger than the near tree's own. One tall tree in eighteen is a bare trunk, near and far (128 and 38
triangles). In the farthest shapes, five triangles a tree as before, the edge is uneven. `perf/the-ground-looking-down` hands over fewer trees and changes no shape; both edit `ForestStand.cs`, so
joining them wants a hand.

**A person, a raft, a ship:** searched for anything that grows with distance: only lamps and fires do, as lights. Nothing changed there.

## Not done, and not known

- **The chalk and sandstone cliffs and the great mountain are not drawn.** Their benches lay no birds and none of the trees changed here, so old and new would be one picture. No stranger saw the mountain.
- **Home's wood from the sea is not drawn:** the ashore bench stops here at its own sky pass ("bad line: pass sky"), with the switch and without. So the uneven far crowns (`FarWoods`) are tested but seen by nobody. (The bench is mended in round two.)
- **An ordinary island's far trees** (five cut sprays as large as the crown) are as before: finer ones would cost triangles.
- **Heights in one wood, and palms on a rim,** are the plan's own, unchanged.
- In the Door's pictures the birds are the bench's: 84 large ones before, 420 true ones now, circling the front. The game's own were not drawn. The Door's trees are all drawn as the game's timber tree, in both.
- Nothing was seen in Unity; milliseconds are not measured. Both players must start with the same switch.

`node core/Experiments/E1625/pictures.mjs <folder> --as-game [--truly] --rock unity/Assets/StreamingAssets/EveningDoor --only coming:true1,coming:true3,coming:true8`
