# One kind of stream (#1756, #1819; briefs 531, 542, 551)

With `-river-to-follow` every island's running water is of one kind: its longest streams are rivers one can follow, from a mouth to a spring,
and its small ones are brooks, with the same stones, the same water and the same wet edge. One switch brings both; off, every island is what it
was. The pictures are the bench's (the game's own shaders and its own laying); what Unity showed is under "In the game". No page this round.

**Look first at** `22-a-gorge-today-and-with-the-switch.jpg`: the same place today and with the switch.

| Picture | What one meets |
|---|---|
| `22-a-gorge-today-and-with-the-switch.jpg` | a gorge on a pine island: today's painted water left, the brook right |
| `20-a-brook-over-the-beach.jpg` | a brook spread thin over wet sand, and the same from above |
| `21-a-jungle-brook-joined.jpg` | a jungle brook where it used to break off |
| `14-from-above-before-after-and-close.jpg` | from the air: the old blue lines, the new ones, and one close by |
| `15-` to `17-` | the mushroom wood, the red island with its beetles, the geode with its shrimps |
| `18-under-a-wall-of-rock.jpg`, `19-pine-island-spring.jpg` | a river under a rock wall; the spring without its dark scraps |
| `1-` to `8-` | the Valley Island, mouth to spring (last round) |
| `9-` to `13-` | the pine island 538116144, and who lives at the water (last round) |

## What Unity showed, and what became of it

1. **114 frames a second at the first cut bank.** The cost was in the two shaders, not in how much is drawn. Counted at that very view, a dot of
   the bank now takes 2,941 sums where it took 4,960, and a dot of water 4,511 where it took 6,390: two in five and three in ten fewer. The
   picture is the same and not a stone or plant is gone. Sums are not frames: **only the PC can say whether it is over 120 now.**
2. **From the mouth to the spring** a body like the game's walks it, both ways, with no jump: 669 m up in 3.5 minutes. A test holds it
   (`RiverWalkedByABodyTests`). A trunk lay in the way; its thin end lies on the gravel now, low enough to step over.
3. **Sound.** Nothing in the code makes the river silent: its voices are made in under a second, and a test hears them at four places. One fault
   that could silence it is mended (an island raised a second time forgot its river). The game now writes `RIVER HEARD` in its log when a voice
   starts, so the PC can tell a silent river from a check that listened wrongly.
4. **Stones in the air, dark scraps:** the stones sit in the bank's face now, some 35 of 1,750 loose where 140 were; the scraps are gone.
5. **The water at eye height** is clear with the PC's change: every stone of the bed can be seen. It was too clear: from the bank a knee-deep
   reach read as dry gravel. The bed under water is darker now, as wet stones are.

## The brooks

- **Joined:** a gap of up to 12 m is bridged, and a scrap under 30 m is left out unless it reaches the sea. The jungle island that had seven has
  two, the longer 675 m. Island 537460720 of world 1, the worst, had fifteen and has ten: it stands in steps with rock walls of 30 to 80 m
  between, and each step has its own.
- **Over a beach** it is two to four metres wide and a hand's breadth deep, parted by bars, on sand that dries away from it. The raised rims are gone.
- **Beside a river** the old painted stream still showed as bare pale ground wherever a brook had taken its place. It is turf now, with a test.

## The wait

Seconds more until one stands on the island, rivers and brooks together, the better of two runs on this container (world 1):

| Island | without | more | river | brook |
|---|---|---|---|---|
| 537198432 | 4.4 | 0.42 to 0.56 | 3.3 km | 1.5 km |
| 537198736 | 2.8 | 0.46 | 3.3 km | 1.3 km |
| 539164688 | 4.6 | 0.40 | 2.9 km | 2.0 km |
| 534314976 | 3.1 | 0.36 | 1.5 km | 2.3 km |
| 537984912 | 2.6 | 0.30 | 3.1 km | 1.3 km |
| 537722912 | 2.5 | 0.28 | 3.2 km | 1.0 km |
| 538116144 | 1.1 | 0.24 | 1.3 km | none |
| 539295696 | 1.6 | 0.18 | 3.0 km | none |
| 537460770 | 0.8 | 0.09 | 0.2 km | 0.3 km |
| 537460720 | 0.7 | 0.04 | none | 0.6 km |

Last round it was 3 to 5.5 s for the long rivers and up to 2.5 s for the brooks. The Valley Island takes about 0.3 s more. Water, stones and
beds are laid as one comes near and no longer count in the wait. To stay near the half second an island has 5 km of running water at most, its
shortest brooks left out first; where one was left out there is turf.

## Twenty worlds

Every stream of worlds 1 to 20, on every island over 90 m that is no great city's, counted with this very code:

| | last round | now |
|---|---|---|
| made rivers | 1,616 | 1,337, on 658 islands |
| walked from the mouth to the head | 1,467 | **1,287** (96 in a hundred) |
| a fall one cannot climb stands in the way | not told apart | 32 |
| steps too steep, by a wall of rock | not told apart | 8 |
| other places one cannot pass | 149 in all | 10, seven of them in the deep water at the lower end itself |
| a bank heaped over 3 m | 56 | 2 (3.1 and 3.4 m) |
| more than one bank in fifty lower than the water | 32 | 0 |
| cut deeper than 15 m | 58 | 0 |

Fewer are made because 689 streams lie where nothing would live and 170 would have broken one of these rules; those stay brooks or go. The last
round's "149" was in part a fault of the measure, which began some walks in deep water.

**What an unwalkable river ends in:** the 32 end below a fall 2.4 to 4.6 m high, which is a sight to
come to, so they stay. The 8 end in white steps under a rock wall, a small gorge: a sight too. The 10 are no sight; seven only begin in deep
water and are walked from the beach beside it, three are real faults, on the moor (two) and the red island.

**Moved, started lower or left out:** a bank that would be heaped is taken off its ridge; a stream over a cliff begins at the cliff's foot; a
stream that ran the whole way at the height of the sea is no river. A river under rock keeps its wall of rock and a ledge to walk on.

**The strange islands:** the mushroom wood has mushrooms at the water and newts in it, the red island beetles on the bank, the geode shrimps in the
slack pools. Where nothing would live (glass, salt, whale bones, dry reef, the giant, ice, ash) there is no river.

**From afar** an island shows its new rivers and brooks and not the old blue lines, to where the near ones take over.

## In the game (the PC, 29 December 2026)

Opened in a Windows build in world 538116144, seen from above and at eye height with the switch and without. Mended on this branch for it:

- The fine ground round a river and round every village was never told that the island has the made look, so it lay in dark green squares. This
  shows in today's game too, and the mend holds with the switch off (`GroundStep`, `GroundLookStep`).
- The gentler beach dug a trench behind the Valley Island's coast cliff; it now spares hills (`IsleFileBeaches`, with a test).
- The water is drawn to 2600 m, not 1600: from 600 m up the rivers and lakes were dry beds (`RiverNear.WaterWithin`).
- From above, clear water over gravel read as a dirt road; it now hides more of its bed the farther the eye is (`RiverWater.shader`).
- The squares are laid ahead of the work that can wait: beside a river at the start of the game it lay dry for the first minute (`RiverNear`).

## The worst faults now

1. **Not opened in Unity since these mends:** the frame at the cut bank, the sound and the beach are the bench's word.
2. **A brook over a cliff** goes under stones at the top and comes out at the foot; it does not fall. On stepped islands that is most brooks.
3. **The edge of the thin water on a beach is cornered** close by: the sand is drawn in half metres.
4. The bank just behind a fall is a slab of gravel a hand wide at each side of the water.
5. The steep rock beside the steps stands in smooth columns. The tide does not move a mouth. Each player sees their own birds and fish, and bed
   and bank are solid only round one's own feet and not round a friend far off.

## What it changes on the isle

D55 says the valley plays as its file has it. With the switch on it does not, near the river: the valley floor is filled by up to about 9 m, the
lake stands at 2.7 m, and the rock at the valley's head is a crag 116 m wide. That is for the user to say yes or no to before it is on for all.

## What was read

By search, in words: no photograph was looked at, so the pictures are judged against what these say a river looks like.

- Pools five to seven widths apart, step pools one to four, and which bed goes with which slope: Montgomery and Buffington,
  <https://fs.usda.gov/rm/pubs_journals/1995/rmrs_1995_montgomery_d001.pdf>; Buffington and Montgomery,
  <https://www.fs.usda.gov/rm/pubs_other/rmrs_2013_buffington_j001.pdf>; the Forest Service's stream simulation guide, appendix A,
  <https://www.fs.usda.gov/biology/nsaec/fishxing/publications/PDFs/AOP_PDFs/AppendixA.pdf>.
- A mouth turned along the beach behind a spit, with a lagoon: a Canterbury thesis,
  <https://ir.canterbury.ac.nz/server/api/core/bitstreams/23f4631e-3293-4881-9682-dc179600be69/content>, and Coastal Wiki, "Morphology of estuaries".
- Plants in bands by height above the water: Hoag,
  <https://www.riversedgewest.org/sites/default/files/resource-center-documents/Riparian_Planting_Zones_Intermountain_West.pdf>.
- Not found, so made by judgement: how far apart log jams lie, which plants take a gravel bar, where ferns stand.

Last round and this one looked nothing up: banks, foam, animals, and the brook on the beach are by judgement.

## Checked

Passed: `BrooksTests` and the streams on ordinary islands (20), `RiverToFollowTests` with the fine ground's, the gravel's and the isle file's (35),
`IslandRiversTests`, `RiverNearTests` and home's fine ground (26), `RiverWalkedByABodyTests` (2), the runnels' and what water left (27), and
`RaisedTheSameTests` with its long ones (60): with the switch off every island, home and city is what it was, to the bit. All 79 assemblies and
both shaders compile as Unity compiles them; the whole lint, "no errors". `tools/walk-code/turner.test.mjs` fails one of its four on this
container, with and without this branch (`ConcurrentDictionary` in `Learnt.cs`), so the two calls taught to the turner here are not yet held
against .NET: the PC should run it.

## Next

1. The PC, with `-river-to-follow`: frames at the first cut bank (world 1, the Valley Island), the log's `RIVER HEARD`, the beach on 537067472 of
   world 2, the gorge on 537460770 of world 1.
2. A brook that falls over a cliff, as the river does.
3. The Valley Island's floor, ledges and lake are worker 558's; nothing of them is touched here.
