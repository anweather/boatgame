# A storm far off at noon is a tower, not a stain (#1518, brief 358)

All pictures are the sea bench's (the game's own shaders and weather, no Unity); nothing here has been seen in Unity.

![Before beside after: 25, 43 and 80 km at noon, and the seed's own sky](before-after.jpg)
![Sailing up to one: 80, 43, 25, 20, 17, 12 km](approach.jpg)
![Four o'clock, ten from the mast, 60 m up, a grey sky, ten minutes later](more.jpg)

Every round was drawn at 1600 by 900; [the seed's own sky through the four rounds and the last pass](rounds.jpg). The befores at 25, 43 and 80 km look along bearing 90 and the afters along 124, where no heap
stands before the storm: the storm is the same size and as far, the heaps round it are others.

## 1. How one looks to a sailor

- **What is seen first is the top.** Squalls are "easy to identify from a distance by their tall, towering clouds", and "the heavy rain underneath is clearly visible from a distance"
  ([Yachting World](https://www.yachtingworld.com/cruising/squalls-and-gusts-how-to-predict-and-cope-with-them-131625)). One is judged by its bearing: steady, it comes
  ([the same, on tactics](https://www.yachtingworld.com/weather/squall-tactics-how-to-use-radar-as-a-squall-tracker-and-when-to-use-mark-one-eyeball-162665)).
- **The edge is hard and the base dark.** A growing tower is solid, sharp-edged and cauliflowered, over a dark level base: as a search summarised the American weather service's
  [spotters' guide](https://www.weather.gov/media/unr/SpottersGuide2011_fielduse.pdf), which was not itself read.
- **Far off the foot goes before the top.** People who chase storms see towers from over 100 miles (160 km) and anvils from 100 to 200, but on many storms not the base from 47 miles (76 km); by day "the blue sky color
  tends to mix into the white cloud color and blur the contours" ([Stormtrack](https://stormtrack.org/threads/just-how-away-far-can-you-see-a-storm.31514)). These are forum accounts, over land.
- Not found: a sailor's account that gives angles, or one that says how the sea's line looks under a far storm. That the line is lost under the rain is the brief's word and plain optics, not a source's.

**How high ours stand**, from a raft (eye 1.7 m) on our world of 2,000 km radius: a grown storm's top is 10,050 m, a young one's about 5,350, the base 1,500, a great one 9.5 km wide.

| km off | top, degrees | a young one's | base | width | it moves, degrees a minute (4 m/s, across) |
|---|---|---|---|---|---|
| 12 | 39.8 | 23.9 | 6.9 | 43 | 1.15 |
| 25 | 21.6 | 11.7 | 3.1 | 21.5 | 0.55 |
| 43 | 12.6 | 6.5 | 1.4 | 12.6 | 0.32 |
| 57 | 9.2 | 4.5 | 0.7 | 9.5 | 0.24 |
| 80 | 6.0 | 2.7 | under the line | 6.8 | 0.17 |

A fist at arm's length is about 10 degrees. So a storm 43 km off moves its own width in some 40 minutes: seen against a mast in two or three minutes, not by staring.

## 2. What the smear was

- **It is not the storm 43 km off.** That one bears 16 degrees, out of the picture. The smear is two storms, one behind the other, 57 and 62 km off at 103 and 110 degrees: with the list of storms emptied it goes, with
  only the two nearest it goes.
- **The walked far shape draws it** (`StormAfar.hlsl`), and the near heap hides everything of it over some 5 degrees: what is left is the foot, the part made to dissolve. It faded over 2.2 km of height, its rain was at
  most 0.7 thick and gone before the line, and the air left it 0.58 of its red and 0.36 of its blue against a white haze: pale blue.
- **The holes** were far heaps before it, mostly haze and still painted as solid.
- **The small stubs** are another part: the marched rain (`RainWithin`) of storms not among the four the list holds. Their heaps melt into the haze from 24 to 50 km, their rain did not.
- At 80 km nothing was drawn at all: the list ended at 76.

## 3. What was done

By day alone (`AfarDay`): a white top lit through, a slate foot, a base with an edge, rain as wide as the base and down to the sea, a stouter tower with its anvil drawn out downwind, seen to 90 km with the foot lost in the
air past 50. A heap gone to haze lets the storm behind it through. Rain whose heap has melted melts too. Under a grey deck its rain shows, for it falls before the deck. A dark line across every tower at the height
where the light's probes crossed the anvil's middle was a fault in the anvil's distance, and is gone by day. The near storm (12 to 22 km) is the same body, so its form changed by day with it.

**Sunset and night:** 36 to 2,732 of 1,440,000 pixels differ, by 5 levels of 255 at most: rounding, the same sums compiled in another order. Not to the byte.

## 4. Cost

Texture reads of a ray's trace, the mean over a 1280 by 720 picture (`sky-bench --count`), before to after: the seed's sky from 60 m 2064.9 to 2064.9; a storm at 12 km 1088.6 to 1085.4; 25 km 1946.4 to 1948.4 (the most, 0.10%; the far storm's own share of it 9 to 11); 43 km 1438.5 to 1438.9;
80 km 1292.1 to 1293.0; a grey sky 781.5 to 781.6; sunset 1383.5 to 1383.5. The worst ray 7133 to 7137.
Compiled for AMD (`cost.mjs`): the clouds' trace 131,900 to 129,831 cycles, the same registers (256), spills and reads. **It is a count of work, not a time**: no graphics card has run it. A tenth of a percent of the clouds' pass is far
under the 0.1 ms allowed, whatever the card. Low detail draws by the same code (`--light`, looked at once at 43 km).

## 5. The horizon's rule

The rule did not trip on the storm. In the seed's view it counted the bright open haze between the sea and the grey base of the far cloud bank, to both sides of the storm; the storm's own columns counted near nothing.
It now tells them apart (`horizon_rules.py`, `cloud_over_it`): by day, haze that darkens softly up into a cloud's base is no block; an edge, a dull band with brighter sky over it (F24) and clipped white still are. The seed's
view reads 0.47 before and 0.02 now, on the same old picture. The nine noon lines marked noisy in `horizon-known.txt` can likely go once a machine with the game has taken the views: that is the curator's to do.
Still failing on the bench, before and after alike: four o'clock looking 124 degrees (0.27, haze clipped white).

## 6. Strangers

Four fresh agents, not people, told nothing; two after round 3, two after round 4. After round 4, for 43 km: "clearly a thunderstorm ... I'd watch which way it moves and go round"; "dark base plus rain means wind and trouble".
For the seed's own sky: "a rain shower or squall a long way off", where round 3's was "a ghost ship, an oil rig, a floating city". For 25 km: "I'd turn away now". **At 80 km it failed:** "a tree stump, a chess
rook, an iceberg". The last pass (foot lost in haze, wider ice, softer rain) answers that and nobody has been asked since.

Their guesses of distance are far too short: 8 to 15 km for 43, 2 to 5 for 25.

**Against it still:** under a grey deck, 43 km off, it is only a faint darkening on the line, hard to point at (nothing before); the mushroom ("bomb", "volcano", for a second); rain in flat strips; the storm crisper than the heaps beside it; and from all four, **the sea before a storm stays a sunny blue**, which is not this branch's.

## 7. Merged with the round (2026-12-24)

![The sheets as judged, their code drawn again, the merged branch](merged.jpg)

The seven after pictures (25, 43 and 80 km and the seed's own sky; 80, 43, 25, 20, 17 and 12 km) drawn at 1280 by 720 from the judged code and from the merge with `stack/1224-after`: not one pixel differs. The sheets'
own cameras were not written down: here all look level, where the sheets' at 20, 17 and 12 km tip up a little, and the sea's moment is another. Drawn by `sea-bench draw --hour 12 --foam-seconds 4 --yaw 124 --weather storm=<km>@124:0.8,humidity=0.3,wind=2`; the seed's with `--yaw 100 --eye 60` and no weather.
With the round's `--storm-sea` as well (on for everybody) the storm is the same at 43 and 12 km, with the round's slate water and pale foot under the near one.
