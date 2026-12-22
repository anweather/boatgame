# 1131: foam round still things

## The question

Would a ring of foam where the sea meets something standing in it (a dock's piles, a post, a rock
off a shore, a still hull) make the waterline read, lifting and draining with each wave, where now
the sea meets such a thing with a clean edge?

## What was built

The cheapest form, not the issue's: no pass in the wake's square, only the sea's own pixel. A
switch, off by default: `-still-foam` (`Sea/StillFoam.cs`) sets the global `_StillFoam`.
`StillFoamAt` in `Sea/Shaders/SeaNear.hlsl` takes the water's depth along the eye's ray to whatever
is behind it (`along`, which `SeenThrough` already works out). It also reads the scene's normals
there (`_CameraNormalsTexture`, which the depth-and-normals prepass makes for the screen's shade).
Where the thing behind stands upright (its normal's height under about 0.5) and is within a band of
the surface, the sea whitens. That foam is broken by the foam's own lace and holes and fades over the
band. `Sea.shader` takes it with the other foams. The sand, the reef and the shore's slope are
not upright, so the surf's wash is untouched. With the switch off, the pixel skips it on one
uniform.

Two rounds: a 0.35 m band, then a 0.12 m band broken up more by the holes.

## What was seen

The dock's piles looked down on and from the water beside them, at wind 2 and wind 5, without and
with, on the same build (`unity/Builds/pictures/E1131/`, not kept).

![the dock's piles from the water and from above, without (left) and with (right)](piles-without-with.jpg)

- **The waterline reads.** Without it a pile's dark wet sleeve meets the sea's blue with nothing
  between, so the far piles look stood on the water, not in it. With a white line at each foot,
  every pile, near and far, plainly stands in the sea. That answers the question: yes.
- **But the cheap form can only whiten the water in front of the pile, never the water round it.**
  The screen knows the solid only where the solid is behind the sea's pixel. So the foam is a collar
  drawn across the pile's own silhouette: a white sock, even all round, with no ring spreading on
  the open water beside or behind the post, no trail down the drift, and no build-up from one frame
  to the next. Round 1's 0.35 m band was a thick painted band. Round 2's 0.12 m band is a thin
  bright line, better, but still a collar.
- It rises and falls with the surface, since `along` is measured from the moving water, but it does
  not gather when the water climbs or thin when it drains. Nothing remembers the last wave.
- Looking steeply down, the band shows on the pile's sunk part just under the surface, through the
  water, where real foam would sit on top.
- The cove view found no rock at the waterline in frame (the first eye was under the swell), so a
  rock off a shore was not seen; it would behave as a pile does, since it is the same test.

## The cost

`tools/measure/bench.mjs 2560 1440`, two sea views, three rounds each, the same build without
and with `-still-foam`:

| view | without: fps (GPU ms) by round | with: fps (GPU ms) by round | median fps |
|---|---|---|---|
| fair-sea | 258 (3.18), 260 (3.19), 256 (3.25) | 254 (3.29), 261 (3.14), 255 (3.35) | 258 against 255 |
| surf | 244 (3.53), 244 (3.56), 243 (3.56) | 243 (3.62), 246 (3.49), 243 (3.58) | 244 against 243 |

Nothing beyond the run's noise: a pixel more than about half a metre of water from a solid stops
before it reads the normals. Neither view has piles in it, so this is the cost of the open sea, not
of a dock filling the screen; the read there is one texture sample.

## The verdict

**Take it, but as the issue's pass, not this.** The question is answered yes: a foam line where a
pile meets the sea makes it stand in the water, and the dock reads better at once. But the
screen-only form cannot make the ring, which is the part that looks like the sea. It draws a collar
on the solid's silhouette, even and clean, with no foam on the water round it, no trail and no
memory of the last wave. Keeping it would give every pile a white sock. So don't keep this shader
code; it stays on its branch as the proof.

The real task: the issue's own pass (M). Each frame, in the wake's square round the view, compare the
sea's surface height in each texel with the solids there (drawn from above into a height texture,
or the kit's and the land's solids as a list for the dock and the rocks). Where a solid stands within
a few centimetres of the water, add foam to the wake's foam, by how fast the water climbs against
it. Then the wake's own drift and fading carry it down-current and break it up over a second or two,
as the hull's foam already does. Judge it on the dock's piles at wind 2 and wind 5 and a rock off
the forest island's cove (an eye above the swell), with the frame time of the pass; Sea of Thieves
does it in under 0.1 ms.
