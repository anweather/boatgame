# What breaks far from the middle of the world (443, 24 December 2026)

A place in the world is a 32-bit number to the graphics card. It steps by 0.5 mm at 8 km from the middle, by 4 mm at 40 km and by 8 mm at 120.
A pattern asked with it every few millimetres comes out in teeth, rows and blocks. This page says what was found, what was mended and what stays.

**How it was looked for.** The sea bench and the ashore bench draw one scene twice, at home and with land, eye and sea carried far off
(`--far 49152,0`, `--far 114688,-49152`: whole steps of the mended corner, so home's own foam must come back). No Unity, no real card and no
walk in the game: the pictures are the game's own shaders on a software driver. What was only read is marked so.

## What was found

| What | Seen from | Mended |
|---|---|---|
| Rows of light dots on far ground and rock at a low sun (the gaps in the shade) | 38 km (the user's find); in the sums from 10 km on more gaps, from 40 km rows of 6 | yes: the lattice begins again every 1024 gaps, on rock as on ground: without gaps in home's peak the village lost its evening light |
| Foam before the eye, a hull's wake, foam lying in a gale: edges in teeth, threads in rags, blocks at 115 km | 40 km, within some metres of the eye | yes (pictures below) |
| The sparks and shreds of the sea's own light at night | the same sums as the foam | yes, with the foam; the night picture was too dark to judge |
| Foam seen from under the water | the same sums | yes; none lay in the picture drawn |
| The dark cliff by the falls (`CliffRock`): its grit in blocks, its flat faces turned by up to 8 degrees at 40 km and 18 at 120, from 20 m off (sums) | 40 km | yes: its place and its faces come from its island; compiled and tested, **no bench draws this shader, so not seen** |
| The whole near picture stands 2 to 4 dots off (960 across, eye 1.6 m over the water), and so may tremble as one moves | measured at 49 and 115 km | no: the eye and every corner of a triangle are places in the world |
| Wet stone and wet walls: grain of 11 cm in stripes 8 mm wide; soot's edge a little noisy (sums) | about 115 km, face against the wall | no: see "What did not help" |
| Drifting ice's finest grain (6 cm), a fire's shimmer, burnt ground on the valley isle (read) | 100 km and more; read only | no |
| Flat faces worked out from the place: drifting ice, footprints, smoke, the city's leaves (read) | near by, 100 km and more; read only | no |
| Sand, grass, wood, plants, other rock | nothing seen at 49 or 115 km | nothing to mend: they ask with a place in their own island |
| The sea's small waves and sparkle, the surface from under water | nothing but the 2 to 4 dots | nothing to mend: asked from the sea's own middle |
| Stars, flames, lamps, falling rain (read) | their patterns ask by direction or their own place | nothing found |
| Clocks after 40 days (read) | none found that grows: `EffectClock` wraps at 600 s, the falls' and the rain's at 3600 s, the small waves' at 120 s, the big waves' turns are worked out in 64 bits | nothing to mend |

The fine scratches in the sand of `ashore.jpg` at 115 km are the bench's own coarse shadow: they go when its shadow is off, and so do the ripples at home.

![Foam close by](foam-close.jpg)
![A raft's wake](wake.jpg)
![A gale](foam-gale.jpg)

Nothing broken, nothing changed: ![Ashore](ashore.jpg) ![From under the water](under-water.jpg)
Not mended, drawn from the same 32-bit sums and not by the game: ![Soot and wet](walls.jpg)

## How the sea was mended, and its price

`SeaNear` (`World/Shaders/NearCorner.hlsl`) counts a place from a corner that steps by 16384 m. The corner is taken off the sea's origin first,
and the wave's own fine place is added after. Within 8 km of the middle the corner is the middle: six scenes drawn before and after there are the same,
five to the last dot and the one under water within 1 of 255.

**The price:** crossing a line every 16 km (8 km out, then 24, 40 ...) changes the foam's pattern once, in one frame. Where foam lies and the waves
do not change. It was not looked at in motion.

**What did not help.** The same corner taken off a finished place of the world mends nothing, as the place is rounded already. It was tried on the houses'
walls, the ice and the fire's shimmer and taken out again. They would need their own place handed from corner to dot, which costs every wall a little.

## What moves on the processor: a list only (read, not measured)

Unity keeps these as 32-bit places, so at 120 km each stands up to 0.4 cm off, in steps of 0.8 cm (0.4 at 40 km).

| What | At 120 km |
|---|---|
| Boats' bodies, floes, loose things | steps of 0.8 cm; at 3 m/s and 60 frames a second a frame's way is 5 cm, so up to a sixth uneven |
| People, hands, the eye | 0.8 cm; walking at 1.5 m/s a frame's way is 2.5 cm, up to a third uneven: likely the first thing felt |
| Ropes, the painter, the anchor's line (`BoatRope`, `BoatLines`; 3 cm thick) | their ends step by 0.8 cm |
| Waves that carry a boat | asked 0.4 cm aside: about 0.1 cm in height on a steep wave; their turns are 64-bit |

One thing would mend all of these and the trembling picture: moving the world so that the crew stays near its middle (`World.ShiftTo`, as the
city's own scene does). That is a task of its own.

## The rule for the next shader

Ask a pattern with the thing's own place (`positionOS`, the sea's `local`), not the world's. If it must be the world's, take the corner off the
**origin** and add the small place after. Wrap a lattice's cell before its noise, and any clock on the processor in 64 bits before it becomes a float.
Then draw it with `--far 114688,-49152` beside home.
