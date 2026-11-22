# B250. No errors at Play start: Sky.NightSky

**Size:** S · **Milestone:** M1 · **Needs:** nothing · **Found by the Mac's batch (T39)**

## Goal

Play start logs a NullReferenceException from `Sky.NightSky` (`Sky.cs:138`, from `OnEnable`), beside URP's
`ReflectionProbeManager` one (B69).

## Build

1. Reproduce on the Mac and the PC; find what is not yet made when `OnEnable` reaches it (H03's pole star and
   pointers may be read before the night sky's plan exists).
2. Make it in order, or wait for it; the night sky drawn the same.

## Done when

- Play start with no exception from our code, in the Editor and a build; the night sky pictures as before.
- The check layers the change touches.
