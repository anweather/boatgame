# The stilt city's landing quarter, laid fresh (2026-12-23)

One quarter of the stilt city made on one hand-shaped ground, beside the old city and touching none of it: the landing, the
two rings of boardwalk nearest it, the water market in its pool between them, and the tide temple alone in a pool of its own.
**It has since been made to work as a town, 55 buildings with water, greens, works and a watch: [town/README.md](town/README.md).** What
follows is the quarter as first laid.

The guide (`../../../../cities/stilt/`) is the word on what the place is; `kinds.md` reads each building against it.

**41 buildings, 184 people in 37 households, 671 m of boardwalk.** Laid twice, at high and at low water, by two keys
(`stilt-quarter`, `stilt-quarter-low`): the same boards and houses, and everything that floats goes down with the tide.

![The plan](plan.png)

(0.2 m a pixel, north up. Yellow the temple, rust the market, violet the stores, orange the shops, cream to grey the houses by
standing, olive the rafts; a line on each ridge and a dot on the door's side.)

## Look at these first

`pictures/2-landing-low-sun.jpg` and `pictures/8b-lamps-on-the-channel.jpg`. Then `4-needle-lane-low-water-noon`,
`7-from-the-lookout-low-sun` and `6-temple-noon`. All are taken again by one command (below).

## Coming in and walking up

1. **From 300 m out** a low fringe of peaked roofs on red legs, two tall stores side by side like raised hands, and left of
   them the temple's round hat, higher than all, with a heron on its tip. Three long red pennants mark the landing.
2. **The Heron Quay.** A canoe stage slopes up out of the water; trading boats with nipa cabins lie along the piles. Under
   the store gables: jars, crab pots, nets on a rack, a canoe on trestles being mended. The gate carries the heron and the name.
3. **The Long Walk** squeezes between the two stores under strings of red cloth. The temple shows in the gap, ahead and left.
4. **The market** opens below: down a few treads into its pool: a low deck, four awnings, canoes tied alongside as stalls, the honey
   seller's spire on one side and the crab seller's shed on the other. The temple's crown stands over the awnings.
5. **Up again to the Lamp Ring**, houses to both sides, and the **Tide Walk** leaves it over open water to the temple.
6. **The temple:** a flight up to a round deck open on all sides, a steep stair in its middle, and the mark keepers' lookout
   between its two roofs, 11 m over high water. From there the whole quarter lies in front of you, doubled in the pool.

## Its five

- **Paths, in order.** The *Heron Quay* and the *Long Walk* (6 to 8.4 m, two pale runs of worn plank down the middle, lamps
  every 8 m); the *Kettle Ring* and the *Lamp Ring* (3.4 and 4 m, planks across, lamps every 11.5 m); *Honey*, *Crab* and
  *Net Lane* (2.2 to 2.7 m); *Needle Lane* (1.6 m); *Raft Lane* (1.5 m, pale, a metre lower than the rest).
- **Edges.** The quay's face to the harbour; the market pool's rim, where the ways stand 0.7 m over the deck; the channel
  outside the Lamp Ring; the drop to Raft Lane; the mangrove wall.
- **Districts.** The landing (big, tall, stores and cargo); the market (low, open, roofs with no walls); the sisters' lane
  (close, cloth and nets overhead); the ring houses (porches, wide water behind); the rafts (small, low, grey, afloat); the temple's
  pool (nothing else in it).
- **Nodes.** The gate; the Kettle Ring's crossing at the head of the market steps; the market deck; where the Tide Walk leaves the
  Lamp Ring; the lookout.
- **Landmarks.** The temple; the two stores; the honey seller's spire at the market; the three pennants from the sea.

## Why each way is there

The Long Walk and the market deck join the quay to the market, the Tide Walk the market to the temple: the guide's one main way. The
Kettle Ring joins the quay's two ends behind the stores, so cargo and canoes use the water inside it. Honey and Crab Lane
frame the market and carry its shops. Needle Lane is the short way from the quay's west end to the ring houses; three sisters and
their neighbours have built up to both its edges. Net Lane is the east side's, open to the wind, where nets dry. Raft Lane goes
to the shell pickers' rafts, downwind, and ends at the ferry post. The Lamp Ring's west end is the other ferry post.

## The ground

`StiltGround`: 480 m of mud, by hand, no seed. A fairway dredged to 3.3 m under high water; flats about 0.6 m under it; channels to
1.0 to 1.4 m that follow the rings; two pools; small runnels the ebb leaves; five banks of white shell; low hummocks inland.
**The tide is 1.1 m** (the guide's open question says "up to a metre or so"). High water is the game's sea level, so nothing
else in the game changes. At high water every channel carries a canoe; at low the market pool is mud with a few pans of water in it,
boats lie on their sides, and the pickers' sledges, rakes, baskets and footprints are out.

## The rules things are laid by

The first four are held by tests (`StiltQuarterTests`); the rest by how the code lays them, checked by eye.

- No building stands in another or in a way; every door opens on its own way, by a step, a flight of four, or (a raft) a gangplank.
- Every way is walked to from the quay, with no climb steeper than a stair, and ends at a way, a building or the water.
- Nothing is laid on a way's walked middle or before a door.
- Every stilt goes into the mud. The tide moves only what floats.
- A lamp every 8 m on the walks and 11.5 m on rings and lanes, never before a door.
- A canoe at the back of most houses, tied to the deck; eight stalls about the market.
- What dries (nets, cloth, fish) or a rail stands only on an open edge of a ring, where no house is.
- A porch holds its household's trade: a netter's nets, a carver's poles, a candle maker's wax.
- Over Needle Lane something every 3.3 m: cloth, cloth, a net, and a lamp between.

## Rounds

Rounds 1 to 7 each took the views being mended, looked at full size; the whole set of 26 was taken in round 8, looked over side by side,
and the lane, the dusk and the raft lane taken once more after it.

1. **First stand.** The outline and the reflections held. Wrong: thatch patched like camouflage, every pole the same red, wall
   wear in stair-steps, jars like robots, a bare market.
2. Two weathered thatch looks and a weathered pole added; roofs laid in leaves; pennants, trading boats, nets. Wrong: the
   lookout looked into its own roof, poles floated off the temple's thatch, the quay was empty in front.
3. The temple's lower roof steepened and the lookout raised. The landing seen from the canoe stage. Wrong: planks fought where decks
   cross, goods stood in tidy rows, the mud was mosaic.
4. Joints mended, goods heaped, the mud smooth and wet, people in place of orange pills, lamps lit. Wrong: lids floated off jars in
   boats at low water, lamps were pinpricks.
5. All works laid from one datum, so nothing shifts with the tide; the market seen from its steps, the temple over it. Wrong:
   the rafts' walls too loud, the gables stepped.
6. The tests written; they found goods on the quay's walked middle, crab pots standing in five rooms and houses touching. Mended.
7. Low sun lightened, roofs' slabs made longer (60,000 triangles saved whole, 47,000 plain).
8. The whole set of 26 taken; dusk brighter, the channel and the lane from better spots.

## What is weak

- **Too many triangles far off:** 1.35 million whole, 0.31 million plain, against D53's 0.15 million. It needs distance levels.
- **Thatch up close** still reads as broad leaves or shakes, not fine straw. Right at 10 m, coarse at 2 m.
- Rooms were empty but for the floor. They are furnished now: `inside/README.md`.
- The houses are all of one family. Two or three more outlines (a double house, a house with a kitchen hut) would help the rings.
- The market is busy at its edges and thin in its middle, and there are no people in it.
- The mangroves, the water, the sky and the haze are the bench's stand-ins. Judge the buildings, the boards and what lies on them.

## What in the guide the user may want to change

1. **The tide.** Say yes to it, at 1.1 m with high water at today's sea level. The two sets of pictures show what it gives.
2. **Widths.** The guide's 12 m spokes and 8 m rings would be squares of plank. Here 6 m and 4 m are boards, and the guide's
   numbers hold about from house front to house front. Recommended: write them so.
3. **The rings need not be perfect arcs 34 m apart.** Here they wander a little and stand 37 m apart, to give the market its pool.
4. **The market deck is 0.9 m over high water**, as its own guide page says, under the 1.5 m of "By the water (C41)". It lies
   behind the quay, where no surf comes. Recommended: say that rule is for the open shore.
5. **The temple's lookout** between two roofs is new; the guide has a visitor "look out over every ring and every channel", which
   the deck alone cannot give on flat mud. The temple is also bigger: 21 m across and 23 m from the mud to its roof's tip, for 16 and 15.4.
6. **Ridges that sag, with ends leaning out like a canoe's stem**, are ours; the guide says only high-peaked and steep.
7. **"The five" in the city's `plan.md` is still "not yet".** The section above could be its start.

## What a builder with Unity does next

1. Compile, then picture both keys at noon and golden hour:
   `node tools/measure/city/ground.mjs <folder> --biome stilt-quarter`, then `--biome stilt-quarter-low` (views in
   `tools/measure/city/ground-views-stilt-quarter.txt` and `-low.txt`). Nothing here has been compiled by Unity.
2. **Mangroves:** the ground's trees are of a new species (`TestSpecies.Mangrove`); Unity's `TestGroundTrees` will draw them
   as broadleaf trees until it is given the plant kit's red mangrove (prop roots, dome crown).
3. **Walking:** the ground under a walker is mud. `SettlementPlan.decks` holds every boardwalk with its level (`DeckAt`); make
   colliders from them, the market's deck, the porches, the temple's deck, its stair and its lookout.
4. **Distance levels**, then its draws counted.
5. **Lamps and windows:** each lamp and window has a glow in its recipe (`KitRecipe.glows`); light them at dusk.
6. The rooms: `inside/README.md`, its own list of what comes next.

## Taking the pictures again

```sh
node tools/kit-bench/scenes.mjs docs/design/studies/city-from-ground/quarters/stilt/views.json <folder> [--only 2-landing]
dotnet run --project core/Islands -c Release -- stilt-quarter <plan png> [low]
```
