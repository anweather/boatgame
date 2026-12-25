# The fjord town's plan (C152)

`plan.png`: the plan from above on the fjord ground's hillshade, 0.5 m a pixel, x 255..565, z 295..895 (north up; the
fall's mill on its fan at the bottom right). The village is drawn grey beside it. Buildings by use: wharf stores
orange, wharf houses and fire houses amber, town houses red, cottages pink, farmhouses pale pink, the market's houses
yellow, the church, rectory and school white, lofts, barns, byres and woodsheds violet, boathouses blue, the smithy,
smokehouse and tar house dark brown, the mills cyan; a black ridge line on each and a white dot at its door; magenta
outlines where a pad asks for a cut or a fill of 0.5 m or more. Plots tinted by kind (yards tan, fields green,
terraces brown, the churchyard dark green, the market grey); bounds: dry-stone walls pale grey, retaining walls white,
picket fences cream, round-pole fences brown; openings as dots: gates green, stiles blue, steps magenta. The red line
is the section's.

`section.png`: the section along the red line, true scale, 0.2 m a pixel, heights -16 to 72 m with a line every 10 m:
from the fjord's water south of the delta, over the tidal flat, the holm's wharf rows (stores orange, their back houses
amber), the swale, a shore cottage, then up the terrace steps through six treads held by white retaining walls, and on
up the scree past the two cotters' houses to the wall.

Made by `dotnet run --project core/Islands -c Release -- fjord-town <plan png> [section png]`, which also prints every
building, way, wall, opening and earthwork. The guide it follows: `guide.md`.

## The town in plain words

A trading and fishing town of **481 people in 99 households, 111 buildings**, on the fjord ground's delta west and
north of the fishing village and across the river from it, which it leaves exactly as it is (its 39 buildings) and
joins by a timber bridge onto the village's shore lane. The town proper spans about 265 by 350 m (x 279..543,
z 519..869); the mill stands apart on the fall's fan 175 m south across the water.

- **The wharf** (24 buildings, 127 people): on the holm between the river and the delta's silted old channel, six
  rows of two stores each stand gable to a timber quay along the river's bank, 2 or 3 storeys under steep board roofs,
  painted red, ochre, white or left bare, a crane at each row, a passage between each pair running inland to the holm
  lane. Behind the stores, where the holm is wide enough, each row's merchant's house and its hands' lodging; two fire
  houses on the lane's far side. The quay's north end is the holm bridge's start.
- **The market** (5 buildings, 22 people): a square at the holm's head with a well, the merchant's white house and his
  warehouse, the inn, the customs house and the bakery; the river bridge to the village leaves it east.
- **The street** (43 buildings, 217 people): north from the market, town houses on lots of 11 to 16 m behind picket
  fences, gable or long side to the street by a fixed hash, each with a loft, woodshed or barn behind; the rectory and
  the school; a back street behind the west lots with fishermen's and labourers' cottages under the scree.
- **The church** in its walled churchyard west of the street, entered by a gate from the street.
- **The shore** (16 buildings, 51 people): seven boathouses gable to the fjord, each with its hard; four fish racks and
  a net rack on the flat; the smokehouse and tar house; seven fishermen's cottages in round-pole fenced yards along the
  shore lane, which runs from the boathouses to the market and crosses the swale to the holm by a footbridge.
- **The scree** (2 buildings, 7 people): six potato terraces stepped up the west scree cone's toe on dry-stone
  retaining walls (the lowest 1 m, the rest 2 m), stone steps straight up through them, and above, a cotters'
  zig-zag of five legs climbing 15 m to two cotters' houses cut into the scree, each with a few steps to its door.
- **The farms** (17 buildings, 54 people): on the east bank north of the village, a farm track along the bank's top,
  three farm yards each of a farmhouse, a loft, a barn, a byre and a cotter's cottage, their walled home fields behind
  with hay racks, three walled meadows between, and the smithy and the smith's house by the bridge.
- **The mill** (3 buildings, 9 people): the fall's mill beside its stream on the fan with a race off it, a saw mill
  below, the miller's house, and a landing for boats.

Every home names its household and trade (16 trades: skipper, boatwright, cooper, sailmaker, ropemaker, pilot, tailor,
shoemaker, carter, net maker, widow taking lodgers ...), so the furniture by household (RULINGS 2026-12-09) can follow.
Every building's pad is chosen from the ground under it (on the flat its highest point and a footing; on the scree and
the fan balanced, cut and filled); every row, lot, terrace and path is measured from the ground's own edges (the
river's bank, the holm's top, the scree's contours, the fan's stream) and every choice of size, paint, roof and trade
is a fixed hash of the place. No seed.

## The rule: no way through a wall or fence

Every way meets a wall, fence or retaining wall only at an opening the plan holds (RULINGS 2026-12-10): a way that
ends inside a plot gets a gate (a yard), a stile (a field or a terrace) where it crosses that plot's bound; the
terrace steps pass each retaining wall by steps built into it; nothing else may cross. The plan holds 40 gates,
5 stiles and 6 steps. `FjordTownTests.NoWayCrossesAWallOrFenceButAtAGapGateStileOrSteps` checks every crossing of
every way with every bound, the village's walls and fences included, and that each opening stands on its bound where
its way passes.

## Rounds

1. **First plan.** The wharf, the market, one street, the shore, the terraces, the farms and the mill laid; no breach
   of a wall. Worst: 394 people, the street thin (14 town houses); the miller's house cut 8.5 m into the rock at the
   fan's edge; the cotters' zig-zag straight legs across a cone climbing 1 in 1.1 between its corners; the holm lane
   and three shore cottages on the swale's soft edge; the bridges starting below the bank tops.
2. **A back street and the ground's own lines.** A back street behind the west lots with its cottages; the zig-zag's
   legs follow the contours in eighths, 3 m a leg (1 in 3.1 at worst); the cotters' houses turned along the contour
   and set where the cut is under 2.5 m; the shore cottages moved off the swale; the bridges begun on the bank tops.
   Worst left: the farm track ran along the river's edge (the river is wider there than it looked).
3. **The bank's top.** The farm track follows the bank's top, 4.5 m in; the farm yards narrowed to fit; the miller's
   house set where its cut is under 1.6 m on the fan; people a household 3 to 7.
4. **The holm as it is.** The holm is narrower and lower at its south end than the first rows assumed (the river's
   edge at x 390, not 400): the back lane follows the holm's top 2.2 m in from its edge, each row's store and back
   house are sized to the room the holm has there (the two southern rows' stores only), the stores stand from their
   own stretch of bank so the row staggers with the river, and the holm bridge leaves from the quay's north end (as
   Bryggen's quay is its main way). The mill path routed round the saw mill; the smith's house off the smithy.

5. **Whole streets, and a walk to every door (2026-12-23, on develop's settlement plan).** Two new checks found what the
   centre lines had hidden: ten stores stood up to 0.8 m into the quay where the bank bends, eight wharf houses in the
   holm lane, the bakery in the shore lane; the terrace steps began 3 m short of the shore lane and the farms' field paths
   in the middle of their yards. Each store row now takes the nearest bank across its whole width, the holm lane is 2.6 m,
   and every way but the mill's (come to by boat) is walked to from the quay. The stores' paints are given out row by row,
   so the front has red, ochre, white and bare boards side by side.

6. **The town lived in (2026-12-23, `kinds.md`).** The church's west tower; every building of the town of its own kind; doors
   aside of the middle, porches, houses set back or a few degrees askew, red the commonest paint; and the things out of doors
   (`FjordTownLife`): a cargo boat and rowing boats at the quay, fish racks, nets, hay, six stalls, goods, washing, firewood.
   One street barn had no room for its ramp to run out and is a woodshed now.

## Critique against the bar

- From the water the wharf should read as the town: twelve stores 2 and 3 storeys, gable on, staggered with the bank,
  over a quay. It does (`from-the-water.jpg`, 2026-12-23), and the church's tower and spire stand over them from 300 m and
  1 km out (`church-from-300m.jpg`, `church-from-1km.jpg`).
- The street is a single row each side; real towns of this size had a few lanes off it (*veiter*) to the river. A
  next round could cut two lanes east to a river path with boathouses on the river.
- The back street's cottages and the shore cottages are near alike in size; their difference is turn, paint and roof.
- 481 people is the low end of 400 to 1,500; the holm's south end is too narrow for back houses, and the plain north
  of z 880 (past the ground's grid) was left alone.
- Left for later: the steps' own shapes; a well or
  spring on the street; the scree's second cone (north of the church) is unused.

## The earthworks the PC's earthwork (C144) must make

- **Terraces**: six treads at 4, 6, 8, 10, 12 and 14 m, each cut about 1.2 m into the scree behind and filled about
  1.0 m in front, held by dry-stone retaining walls 1 m (the lowest) and 2 m high along the scree's 3, 5, 7, 9, 11 and
  13 m contours, z 612 to 676; stone steps up through every wall at z 641.
- **The cotters' houses**: cut 2.3 and 2.1 m into the scree, filled 2.3 and 2.1 m, each fill held by a retaining wall
  0.8 m off its downhill long side.
- **The mill, saw mill and miller's house**: cut and filled 1.1 to 1.4 m on the fan.
- **The wharf**: the stores' front ends stand on the bank's slope, filled 0.6 to 1.1 m (timber cribs and stone
  footings); the quay is a crib along the river's bank, its deck about 1 m, its foot 2.5 m down.
- **Small fills of 0.5 to 0.9 m**: the customs house 1.8 m (on the holm's tip bank), the church 0.9, the smokehouse
  0.8, the merchant's house, two street houses and a shore cottage 0.5 to 0.6.
- Everything else stands on the flat on a 0.15 m footing over its highest ground.

## What the PC must do to draw it on the fjord test ground

The plan and its drawing are plain C# in the core, on the one settlement plan (`FjordTown.Settlement`, ground key **`fjord-town`**
in `TestGrounds`): the fjord village as it is and the town beside it, its pads and terrace treads levelled, eleven kinds
of building from their own recipes (`kinds.md`), its boats, racks, stalls and yard things, its walls, fences, gates, racks, quay, cranes,
bridges and well. Its trees are cleared from the ways and walls (`ClearedGround`), and its test ground is drawn to 900 m, not
800: 44 of its buildings stand north of 800 m, where the fjord's heights hold (the fjord island keeps them to 910 m) but no
stones, tufts or trees are scattered yet.

1. Pull `feature/1028-fjord-town-b` with the Editor closed, open it and `node tools/make/compile.mjs build`.
2. `node tools/measure/city/ground.mjs <folder> --biome fjord-town` (views in `tools/measure/city/ground-views-fjord-town.txt`;
   `--film` for the walk), noon and golden hour, beside `street.jpg`, `from-the-water.jpg` and `quay.jpg` here.
3. Look first at what no picture here could judge: the three board paints on the game's own light (the white was made
   lighter for the bench), the ground and its edge at 900 m, the turf on gables that face the street, and whether doors, floors and the quay's
   deck can be walked.
4. Count its draws and triangles in view, near and at each distance: its shapes are 126,000 triangles plain and 8,100 far
   (`kinds.md`), its whole ones 1.34 million, which the drawer's cells must cut to D53's 150,000 near by; draws are not counted.
