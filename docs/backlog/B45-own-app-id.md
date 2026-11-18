# B45. The game has its own app ID on the Mac

**Size:** S · **Milestone:** M1

## Goal

Found on the way, `docs/backlog/LOG.md`: the Mac build shares Unity's template app ID with Punchy, so their saved settings collide.

## Build

1. Give the game its own company and product identifiers (Mac and Windows), so its saves and settings live in their own place. Say where saves now go, and carry an existing save over if one is found in the old place.

## Done when

- A Mac build's save and settings in their own folder (the path, in the log), Punchy's untouched; a Windows build's too.
- The check layers the change touches (build and two players).
