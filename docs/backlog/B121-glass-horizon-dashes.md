# B121. No dark dashes on the glass near the horizon

**Size:** S · **Milestone:** M1 · **Needs:** B90

## Goal

Found by B90: on glass near the horizon there are short dark dashes a pixel high, more visible now the
water reflects more. The ripples bend the reflected view onto the dark band the sky draws just above
the horizon. Also: in a wide view the stars at the sides are fainter in the water.

## Build

1. Take the sky's picture for the reflection only from above that band (or fill it), so no dark dashes;
   keep the stars as bright at the sides of a wide view as in the middle where the sky is.

## Done when

- B90's pictures 3, 5 and 6 before and after, cropped at the horizon; the stars counted with
  `glass.mjs --reflect --moments 6`.
- Frame rate on the glass views (the 7% rule); the check layers the change touches.
