# B238. A low sun that glows, not a flat brown circle

**Size:** S · **Milestone:** M1 · **Needs:** B235 · **The user, on B235's pictures**

## Goal

B235 made the sinking sun orange-red, but the disc came out a flat, dull brown circle, darker than the glare
around it (`pictures/B238/the-user-funky-disc.jpg`, the lower half). The user: "The disk is a little funky. How
can we make this better and less circle."

## Build

1. Brighter than the sky around it, always: a hot pale-gold middle going to orange-red at the edge, never darker
   than the glare it sits in.
2. A soft edge that blooms into the glare, not a hard rim.
3. Squashed by the air near the horizon: about a third wider than tall at the horizon, round again by about
   6 degrees up; the lower edge a little redder and dimmer than the upper.
4. Cut off by the sea's horizon as it sets, not drawn over it.
5. The sun path on the sea takes the disc's warmth (B235 asked it; the picture shows it still white).

## Done when

- Sunrise and sunset before-above-after at 0.5, 2 and 5 degrees up (`tools/views/sky/sun-pole-views.txt`), in
  `pictures/B238/`, for the user.
- The check layers the change touches.
