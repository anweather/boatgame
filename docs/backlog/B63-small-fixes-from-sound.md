# B63. Small fixes found by sound

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: B05 found these (its `VoiceMeter` part was done by B64).

## Build

1. Starting a new game after the storm skip point lets the forced storm go, as the other skip points do.
2. Birds fishing far from a distant island cry too (B05 searched only colonies within 2.5 km to keep the storm skip point cheap): find a cheap way.

## Done when

- By script: a new game begun after F8 has no storm overhead (`Storming` false, rain 0); a bird fishing 6 km from its island is heard near it.
- The check layers the change touches.
