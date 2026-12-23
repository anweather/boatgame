# The giant alive

`GiantBreath.cs` holds all of it as sums of the clock, the same every day: nothing is rolled. A place asks it how far it is lifted
(`Lift(x, z, time)`), how it leans (`TiltAt`), how a lamp hangs (`LampSways`), and where the spout's water is (`Spout`).

## The films (`alive/`)

| Film | What it shows | Shown |
|---|---|---|
| `shoulder-breathes.gif` | the shoulder's great knots and the girths' houses, one breath | 26 s in 3.3 s. **The eye hangs still in the air**: standing there you would rise too, and see only the lamps lean and the sea's line move |
| `market-spouts.gif` | the garlands lean in, the spout, the garlands thrown out | 14 s in 4.7 s |
| `eye-from-a-boat.gif` | the lashes stir, the eye opens, looks from one side to the other, shuts | 38 s in 5 s |

`node tools/kit-bench/film.mjs docs/design/studies/city-from-ground/quarters/giant/views.json out/`, their eyes and seconds in that file under `films`.

## The breath

One breath is 26 s: in for 10, held 2, out for 11, still 3. The back rises 0.8 m at the most, at 12 cm a second at the fastest: one can stand, carry
water and pour through it.

| Where | Rises |
|---|---|
| the Drum, on the Spine Walk | 0.79 m |
| the Shoulder | 0.72 m |
| the elbow of the arm | 0.55 m |
| the market | 0.07 m |
| the hand, the quay, the brow | nothing |

- **The ropes.** The longest girth has 76 cm farther to go round a full chest. So a girth is never drawn tight on the empty breath: it lies slack on its
  pads, and creaks as it fills. This is why the city's sound is creaking.
- **The houses** ride up with their rope. The middle house leans a third of a degree at full breath, the worst (the water carrier's hut) 0.8.
- **The lamps** stay plumb while their posts lean, so every lamp in a street leans the same way together, by the same third of a degree, on top of
  its own small swing.
- **The quay** floats and does not move. The hand hardly breathes, so the gangway needs no hinge for it.

## The spout

Every 14th breath (six minutes), from the blowhole, its nostril; 15 m high for 5 s. **Its sign, 16 s before (D2):** the back rises a third higher than it
should and stays there. In the last 6 s the water in the well sinks 0.7 m, and in the last 5 the garlands and cloths lean in toward the well.
Whoever is under the guard has time to walk out. It goes up through the open middle of the guard and falls round the well.
It wets; it harms nobody.

## The eye

Once a day, at the giant's hour (half past one in the afternoon here; the guide lets the world's seed set it between one and four). **Its sign, 8 s
before:** the lashes stir three times. It opens in 7 s, looks from one side to the other for 13 (long enough to feel looked at) and shuts in 10.
It never opens while it spouts: a test holds that.

The guide's hour also turns the whole city a little under your feet. **That turn is not here yet.**

## What a builder with Unity does next

1. Move the ground and all that stands on it by `Lift` in the vertex stage (one texture of `Share`, one number a frame): never by moving objects.
   What stands on it with a collider (the player, a loose thing) is carried by the same sum.
2. The lamps' lean, the garlands' lean and the well's drop are small transforms by the same clock.
3. The spout is particles: `Spout` gives where the drops are, but the game's own spray will look better.
4. The sound is half of it: a girth's creak on the in-breath, a low hum in the last 6 s before the spout, every house's shell bell when it stirs.
