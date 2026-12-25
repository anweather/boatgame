# The iceberg (X25, #864)

The user, 2026-11-30: "create an iceberg in the water, floating iceberg in the water that you can collide with. It
should be large like bigger than the ship. Let's say three times bigger than the ship."

## The ship, measured, and the berg against her

The ship (`ShipPlan`, B260): 28 m long, 7 m across, 4.6 m from gunwale to bottom with her waterline 2.9 m under the
gunwale (about 2 m of draft with her keel), 143 t, her main mast's truck 21 m up. The raft is 4 by 2.4 m.

**The berg: 84 m long and 40 m across at the waterline (three times her length), its top 24 m over the sea (over her
mainmast's truck, so it looms over her), reaching 40 m down.** A real berg that tall would reach about 100 m down
(ice floats with nine tenths under); the game's floats higher, so it can drift into bays. On one side, fixed by the
cast, a **spur**: a shelf of ice 1.5 m under the surface reaching 12 m out from the cliff. The ship strikes it; the
raft and the canoes float over it.

## What the player sees and feels

- **The cast:** hold the iceberg charm and look; a white outline of the berg's waterline lies on the sea where it
  will rise (up to 150 m off), grey and refused where a boat or a swimmer is within 15 m of it, or on land.
- **The rise, 8 s:** the water over the outline bulges and whitens, a blue-white glow comes up under it, a groan;
  then the berg shoulders up out of the sea, water pouring off its sides, and a ring wave goes out from it (the
  meteor's ring: 1 m high at its waterline, 30 m long; about 0.4 m at the ship 100 m off).
- **Afloat:** white and faceted above, blue in its cracks, the pale turquoise of its underwater bulk showing through
  the water round it to about 20 m deep (the sea's own see-through), and brightest over the spur. It heaves slowly
  with the waves longer than itself (about a metre in a gale, tilting under a degree), with foam slapping at its foot.
  Twenty **growlers** (lumps of ice 1 to 3 m) float within 100 m of it downwind: they knock on a hull (a thunk) and
  harm nothing.
- **It drifts** down the wind at 2% of the wind's speed: 0.18 m/s in a fresh breeze (650 m an hour, 220 m over its
  life), 0.56 m/s in a storm. Where any part of its keel meets the bed it is **aground** and stops.
- **Striking it** is striking rock (`Boat.Touch`, as on a reef): faster than 1.2 m/s the hull is holed by half the
  square of the rest, `Bilge.HoledBy`, laid on her patches as **broken** ones at the contact (one patch leaks 3.9 L/s
  wholly under; the new state shared with the lightning, `README.md`). She comes off it at 0.3 of her closing speed.
  - **At 3 knots** (1.54 m/s): 0.06 L/s, under one patch's worth: a scrape, scuffed planks, no hole.
  - **At 8 knots** (4.12 m/s): 4.3 L/s, one broken patch at the contact, about a bucket every 2 s to keep up with;
    she stops dead and comes back at 1.2 m/s, and anyone standing is thrown (a new check below). On the spur the
    hole is certain to be under the sea; on the cliff above it may be over her waterline and leak only as she heels.
  - Its holes count with a fight's (`Bilge.fought`, capped so a crew bailing hard keeps her up): a charm never sinks
    a boat by itself (D24).
- **How long:** 20 minutes of the world's clock. From 15 minutes cracks open down its faces and it groans (the sign);
  at 20 it **calves** into three pieces, each falling sends a ring wave (0.8 m), and the pieces sink and melt away in
  a minute. A meteor on it melts a crater (the burst's 6.75 m) in a cloud of steam; a lightning bolt cracks it; a
  cracked berg struck again calves at once.

## Its warning sign (D24)

The berg itself, 24 m tall and white, seen by day from kilometres and at night by its pale glow under starlight and
the fog that hangs round it; close, the growlers knocking on the hull; under the water, the spur's turquoise shelf by
day and its own surf by night (the waves break white over it). The rise's 8 s of bulging, glowing water clears a
boat that hesitates; a boat on the outline is refused outright.

## The sea

- **Not in the height sum:** the berg stands in the sea; the sea is drawn round it, and its mesh, drawn solid before
  the sea, hides the water inside its footprint. The ring waves are masked within its footprint; it casts no lee and
  reflects no wave (later, if wanted).
- **Its own ring waves** (the rise, the calving) are the meteor's, in `SeaHeightSources` (`rogue-wave.md`).
- **Buoyancy:** not floated by the hull sums (it is too big to tip): it is a kinematic body, placed on the clock, its
  heave and tilt the sea's height averaged at nine points over its waterline, so it rides the long waves only.
- **Foam:** its waterline is drawn into the wake's texture as a body (`Wake`, within 64 m), so the sea foams at its
  foot; a foam collar beyond 64 m is new.
- **Net (D19):** where it is at any tick is sums of the cast (its place, tick and shape from `Seeded`), its drift (the
  wind's past, which every machine works out alike, D11) and the strikes on it: every peer has the same berg to the
  millimetre. Each wave master puts it in its own physics; a boat strikes it on her master's machine.

## The patches (D38)

- **Breaking:** a strike's harm is laid on the hull as broken patches at the contact, nearest first, as many as
  `HoledBy` over one patch's leak (rounded to the nearest; none under half). They leak as X16's holes do, and a
  broken deck patch opens onto the deck below (X20), so nothing new is needed past the broken state itself.
- **Seen (B375, the user's pick of four looks: "pieces"):** a broken hull patch is a jagged hole along the planks'
  grain with torn plank ends, a rim of bare splintered wood and a few small splinters standing round it; through it her
  hold's dark, wet shadow and a frame or two. The inside is **painted** on her outer face by the kit's shader, not seen
  through a cut: her hull is never opened, so the sea and the sky can never show through her. From inside her hold no
  hole is drawn, and the sea coming in is drawn only outside her, a white stream into the hole at B373's rate while
  the sea stands over it (a crest over a hole above her waterline gives a short burst).
- **Heat and burning:** none from the berg. A fire aboard alongside it burns as anywhere.

## The chemistry

- **Rows that exist:** the material `ice` (`shatter: cracks`), the reactions `fire-ice` and `heat-ice` (melt),
  `lightning-ice` (insulates and shatters), and the meteor's burst (its heat melts a crater, with `fire-water`'s
  steam). All counted, no draw.
- **New, the game's own:** an `iceberg` block in `strikes.json` (`reach` 150, `length` 84, `width` 40, `top` 24,
  `keel` 40, `spurDepth` 1.5, `spurReach` 12, `riseSeconds` 8, `clearOf` 15, `driftShare` 0.02, `lastsSeconds`
  1200, `cracksFrom` 900, `pieces` 3, `growlers` 20, the rise's and the calving's rings). The berg's surface is `ice`;
  a meteor bite or a crack is a strike on it, kept in its list.
- **Later:** D26's ice wall to the north could calve bergs of its own by the seed, the same berg.

## Net

`Shared.Send.Charm(Iceberg, from, aim, tick, landedOn, 0)`: the keeper checks at the rise's tick that the outline is
clear (its boats are its own) and sends it again risen or refused; every peer then makes the same berg. A meteor or
bolt on it goes as its own strike, `landedOn` the berg. Not saved (as the charms are not); one who joins gets each
live berg's cast and strikes in the join snapshot.

## Cost on the Mac, and its stand-ins (D53)

Made from its recipe on a worker at the cast (5 to 7 lumps, a cut top, the spur): **whole** within 300 m (about
6,000 triangles, one draw and its shadow), **plain** to 600 m (about 1,500), **block** to 2.5 km (its lumps as 8
boxes), **far** past that in `FarShapes` beside the islands' far shapes, to the horizon or the haze (its top is seen
from a deck to about 20 km). Colliders: one convex hull a lump and a box for the spur, kinematic, moved once a
physics step. The growlers: one instanced draw. A berg's whole life is a few sums a frame; the cap is three bergs at
once (a fourth calves the oldest). Measured with `bench.mjs` with a berg in view at 100 m, 1 km and 5 km.

## What's new to build

1. **The berg's recipe and place** in plain C#: its shape from `Seeded`, its drift from the wind's past, its heave,
   its life and calving, the strikes on it. *Done when:* tests: the same cast gives the same shape and place on two
   threads; after 20 minutes in a fresh breeze it has moved 220 m; aground it stays.
2. **The berg in the world:** its mesh and the four levels, its look, the see-through bulk, the growlers, the
   colliders and `Boat.Touch` on ice, the broken patches at the contact (from X24), the thrown crew (a deck stopping
   faster than about 1 g knocks down those standing, B296; a new check). *Done when:* stills of the berg beside the
   ship, from her deck and from above, its size against hers measured; the hull's harm logged at 3 and 8 knots.
3. **The iceberg charm** on X22's pegboard (a berg's symbol, the outline), the rise and its ring. *Done when:* a film of
   the ship striking it, `unity/Builds/pictures/X25/`.
4. **Two players** (`make/net.mjs ... iceberg`): *Done when* both have it in the same place at the same tick.

## Questions for the user

1. **Its size:** 84 m long, 40 m across, its top 24 m over the sea (over her masts), 40 m down (a real one would be
   100 m)? *Recommended: yes,* three times her length; tall enough to loom over her mainmast.
2. **How long it lasts:** 20 minutes, cracking from 15, then calving and sinking? *Recommended: 20 minutes;* long enough
   to sail round and play with, short enough that the sea clears.
3. **Raised where a boat is:** refused (the outline goes grey within 15 m of a boat or swimmer), or it rises and
   shoves her aside? *Recommended: refused;* a berg rising under a ship gives no warning a crew could act on.

## Decided (the user, 2026-11-30)

1. **Its size:** yes: 84 m long and 40 m across at its waterline (about three times the ship), its top 24 m over the
   sea, 40 m deep, with the hidden spur under the waterline on one side.
2. **How long it lasts:** 20 minutes, cracking from 15, then it calves and sinks.
3. **Raised where a boat is:** refused: the outline goes grey and the cast does nothing within 15 m of any boat (and of a
   swimmer, and on land).
4. **Other crews:** all charms can harm any crew's boat (`README.md`): the berg meets every boat alike.

## As built (X25)

- **The sums** (`Scripts/Meteor/Iceberg.cs`, `core/Tests/IcebergTests.cs`): in the meteor module, not the strike's,
  since its shape comes from `Seeded` (`Seeded.Berg`, on the aim to the metre), which the strike module may not use.
  5 to 7 lumps along its long way, one of them its 24 m top, in 3 pieces; its waterline measured in play 86 to 90 m by
  35 to 40 m. The drift is steps of 10 s at 2% of the last wind leg, to the millimetre; aground for good where its
  middle or waterline has less water than its 40 m keel. A fresh breeze of 9 m/s moves it 216 m in its 20 minutes.
  Numbers: `strikes.json`'s `iceberg` block (22 rows, with `sinkSeconds` 60, `growlersWithin` 100, `ringHeight` 1 and
  `ringLength` 30, `calveHeight` 0.8, `bounce` 0.3, `throwsDownOver` 2 m/s and `most` 3 added).
- **In play** (`Icebergs`, `IcebergBody`, `IcebergShape`): drawn whole within 300 m (about 1,300 triangles, not the
  6,000 guessed), plain to 600 m, a box a lump past that; one convex collider a lump and one for the spur on a
  kinematic body. Its heave and tilt are the sea's height at nine points over its waterline (under a degree).
- **Striking it:** on the keeper, `Bilge.HoledBy` of the closing speed toward its middle from the contact; that many patches
  broken nearest the contact (X24's broken state) and the leak let in as a fight's holes (`Bilge.Fought`, capped).
  Broken hull patches do not leak by themselves in play yet (`BoatFire` is not stepped by `PatchesShown`), so the leak
  is the bilge's, the patches its mark. Faster than the hull holds (1.2 m/s) she stops dead and comes off at 0.3 of her
  closing speed (a set velocity, not PhysX's bounce). Those standing on her deck are thrown down for 4 s where it loses
  2 m/s in half a second near a berg, each peer for its own player.
- **Not built:** the far stand-in in `FarShapes` (D53's doc is not on this branch; past 600 m it is boxes, drawn to the
  far clip), the see-through bulk (the sea does not show it), its fog, its own foam collar (`Wake` only splashes at the
  rise and the strikes), the growlers' knock on a hull (they have no colliders), a meteor's crater and a bolt's crack
  on it, the join snapshot (one who joins later does not see a live berg), and the sounds' own design (the groan is
  the gong pitched down, the strike a peg's knock).
