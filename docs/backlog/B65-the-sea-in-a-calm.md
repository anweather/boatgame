# B65. The sea in a calm: glass, with only the swell

**Size:** S · **Milestone:** M1 · **Needs:** B59 (calm, as weather)

## Goal

In a calm (B59) the sea turns to glass: the wind's small waves and the
foam die away, the swell moves under it, and the sky, the clouds and an
island stand in the water. Split from the first calm spec by D02.

## Build

1. As the wind dies, the small waves (`SmallWaves`) and the foam go to
   nothing, passing through smooth, oily patches first; the wave set's
   wind sea dies as it remembers the wind (D12, unchanged); the swell
   stays. Reflections sharpen as the surface smooths.
2. The wind's return shows as dark ruffled water coming from one side.

## Done when

- In a calm's middle: the small waves under 2 cm, no foam, the swell
  within 10% of before (numbers).
- Pictures for the user (`docs/backlog/pictures/B65/`): calm coming, glass
  with the island reflected, the wind coming back.
- The check layers the change touches (frame rate: the views it changes).
