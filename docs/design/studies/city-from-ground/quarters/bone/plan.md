# How the landing quarter is laid out, and how it was made

Its ground is the first study's (`Grounds/BoneLandingGround.cs`): a bay open to the north, a quay at 2 m, the market at 8 m, the
brow at 26 m. The plan from above is `plan.png`; the key map in flat colours is `town/key-map.png`.

## Two whales

- **The Old One** died on his back, his tail in the harbour. His backbone is the street from the quay to the market, goes on past
  the well as the Throat, and climbs the hill as the stair into his skull. His ribs stand on both sides.
- **The other whale** lies on her belly on the brow. Her ribs are the hall. She is the one who is heard.

## Its five

- **Ways, each for a reason.** Kevak Spine joins the landing and the market. The Throat, the Old One's stair and the brow stair
  join the market and the hall. Hata Road is the way round for carts, and leads to the hill gate. Salok strand carries the works' goods to
  the landing. Comb lane, Pos lane, the Needle and the Fish steps are the houses' lanes; Newa lane is the poor's. All come back into another way,
  or end at a gate, the hall or the shore.
- **Edges.** The quay, the rib wall on the land side running down to the water at both ends, the bank under the brow.
- **Quarters.** The landing with the inn; Salok works in the west; Newa's round huts beside it; the leaning
  houses between spine and lane; the market with the shops; the quiet row of the well-off on Hata Road.
- **Meeting places.** The landing, the market with its fire, the well at the Throat, two children's greens, the hall's yard.
- **Landmarks.** The sea gate, the skull, the hall: at least one is seen from 89% of all the ways.

## Rounds

Rounds 1 to 5 each took only the views in question; 6 to 10 took the whole set, 60 to 62 pictures.

1. **First 19 pictures.** The skull and every turned shape were inside out; the skull's floor had cut a cliff across the stair; lamps
   burned as white discs; the narrowest lane showed one house's side.
2. **Rooms.** Fourteen from inside: the light was moved off the lamps, furniture off the stairs.
3. **By day and by lamp again.** The kelp was one flat brown; the hall's sails were too bright; footings were missing.
4. **The lane.** Houses drawn closer until they lean over it, hides and fish hung across, a new place to stand.
5. **After the walk.** A body walked on what is drawn: in half the houses the upper floor had a hole at the stair's head, and a few doors were blocked.
   All mended, and the rooms and the hill taken again.
6. **Whole set.** The huts stood on air; Newa's picture was a hut's side.
7. **Whole set.** The market's middle was empty, the family's yard held no family, walls indoors were bare, a window burned white at dusk.
8. **Whole set.** Mats and sellers in the market, a fire and children in three yards, woven mats on every wall. Still wrong: gaps in the
   vertebra walls, the landing and works bare, a bare bank behind the hall.
9. **Whole set.** Walls packed close, goods and people on the landing and the works' road, ribs with red rags round the ear seat. Still wrong:
   the skull's inside bare, the huts' walls, nobody in the fields.
10. **Whole set, the one shown.** Banners in the skull, mats in the huts, people in the fields and before the hall.

## What is weak

- **The ground close to the feet** is the plainest thing in every picture, most of all on the green and before the hall.
- **The kelp thatch** is flat pieces when you stand beside it.
- **The skull from the sea** can be taken for a turtle's back until its eyes are lit. Inside, the rim of each eye shows its seam.
- **From the brow** the gardens take the front of the picture and the town lies small behind.
- **Most rooms have nobody in them.** People stand in the streets, the market, the yards, the hall and the skull only.
- **Comb lane at dusk** is the way most people take up to the hall: 39 pass in a lane two metres wide.
- **The light, smoke and snow are the bench's own.** Judge shapes and places by these pictures, not the game's look.
- **Whole it is heavy:** 1.86 million triangles.

## What holds it

`TownsWalkedTests` walks a body from the quay over every way, in at every door, up every stair and onto every floor, on what is drawn; it holds the town's
rules and the weight. `BoneLandingTests` holds the plan. Some checks of the first study went or were loosened: "the hall is hidden and shown
again" is gone; "rooms are clear" is replaced by the walk; a bed under a way may be off by 0.5 m (0.45); a stair may climb 0.46 (0.42); the skull
and the hall may cut deeper into the hill than a house may.
