# The last small things on the ground (#1709)

Six mends, a commit each, before beside after at 1600 by 900. They are laid on `stack/1224-after` (f7ce41ced) and differ from it by themselves alone.

| | Mend | What it was |
|---|---|---|
| [1](1-near-meets-far.jpg) | What lies near the eye is drawn only near the eye: cells of 32 m within 46 m, let go at 54 m, by a material of their own | the ground's one word was on for a whole island, and most islands' ground is one mesh |
| [2](2-grass-and-stones.jpg) | No grass through the white stones along the village street; a tuft against the side of some | the map that keeps grass off was half a metre a cell and knew of no stone |
| [3](3-dry-reef.jpg) | The dry reef is broken coral, bleached and sharp, sand in the gaps, few hard tufts | the turf's sums painted its three patches mint green |
| [4](4-landing.jpg) | A landing is tracks from the shore to the path, ragged, half grown over | one strip, nearly four metres wide |
| [5](5-hill.jpg) | A hillside is green, and grey rock where it is steepest | earth was painted on every slope over thirty degrees |
| [6](6-glow.jpg) | No dark line across the glow in the surf | the curator guessed right: two waters that overlap. The sheet of wash ended seaward in a step of four in one and hid the roller behind it |

## What it costs

- **Far ground: nothing for the look.** It is drawn by the same shader form as with the look off. Near and far meet without a line: whole pictures drawn both ways do not differ by one pixel.
- **No time is given.** On this machine's software renderer the same program took 353 and then 321 ms, so its timings prove nothing today. A card should time it.
- One mesh of ground becomes at most five parts while one stands on it, so a few draws more, in the sun's shadow too.
- The hill's sums are on every slope steeper than about 22 degrees of an island with green grass, near and far: a new cost, for everybody, not timed.
- The village's map of where no grass grows is sixteen times as many bytes.
- **A build holds more forms of the land's shader:** sand running without what lies near the eye was left out as never drawn, and is drawn now. Its compile takes longer.

## What two strangers said

Told nothing, six places by day. Neither named the oval, the burnt hill, the mint paint or the grass through the stones. Both called the village the best. Both saw broken coral, "or possibly bones or twigs".

- One called the reef the worst: "printed on", "nothing to walk towards". The bench had lost that island's low plants (mended since), and the flakes' blurred edges were sharpened after. Not shown again.
- The other's worst was the jungle's bank: grass "like scales", all leaning one way.
- Both: mud or water in the mangrove, they could not tell; grass blades like jagged wedges close by; dark star-shaped tufts on bare sand; cloud harps "like a glitch"; the waterfall ends without a splash; a tan band along the cliff's foot. The marbled water, the solid fire and the grass through mats are the bench's.

## Not proved

- Nothing was seen in Unity. It compiles there, with every shader touched, for D3D11 and Metal.
- The parts of a mesh changing as one walks was tested as plain sums only. **Look for a flicker or a hole in the ground while walking.**
- The sea's height near a beach changed where boats and swimmers stand as well, a few metres offshore while the wash runs up. Not played.
- From 2.4 km the far shape of an island still has its old colours: brown may turn green as one comes near.
- Towns' own ground still has the look's word on for its far parts.

## For whoever merges

- With `chore/fewer-shader-forms`: in `RunningSand.EverDrawn` and its test, sand running **must be kept without** what lies near the eye (`LAND_UNDERFOOT` off), or the far beach has no form to be drawn by in a build while the wind blows.
- `MadeLookTests.NothingOnTheFirstCrossingsAndCitiesIsDrawnWithoutItsLook` fails (467 rocks), as the ten mends' report says it did before them. `BigIslandTests` and the island maker's tests of trails, biomes and grounds ran out of time here and gave no answer.
- Home's paintings: `PlainGrain`, a class of this branch's first merge, is gone; the stack's own settling stands.
