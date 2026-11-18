# B86. Waist-deep water does not flip between wading and swimming

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: B80 found that at waist depth each passing wave lifts the player past the swimming depth, so they switch between wading and swimming several times in ten seconds (the speed and floating flicker; the sound was fixed in B80).

## Build

1. A margin (hysteresis) between starting to swim and finding your feet again, so a wave crest does not switch a wader to swimming and back.

## Done when

- By script, standing and walking at 0.8 to 1.2 m deep with waves: switches between wading and swimming in 30 s (before and after; after, none unless the depth truly changes).
- The check layers the change touches.
