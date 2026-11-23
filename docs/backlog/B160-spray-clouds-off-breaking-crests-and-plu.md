# B160. Spray clouds off breaking crests, and plumes where waves hit cliffs

**Size:** M · **Milestone:** M1 · **Needs:** B157

## Goal

From the storm sea study (`docs/studies/storm-sea-look.md`: the user's six reference pictures, the four-phase
plan, and the bench that measures and draws the game's sea without Unity, `core/SeaLook` and `tools/sealook/`). The references show big soft clouds of spray torn off crests and towers of spray where a wave meets a cliff; the game has small specks only. Phase 2.

## Build

1. Breaking crests in a gale (where the foam already finds them on the graphics card) throw soft lit spray clouds that drift downwind and fade; lit by the sun and by lightning.
2. Where a wave reaches a cliff or rocks (the surf knows when and which way each shore faces), a tall plume and a drifting mist, timed by the shared clock; the forest island's weather cliffs (B147) the first place to see it.

## Done when

- Pictures and a film of a gale from the raft and of the home island's rocks and the forest island's cliffs in a storm.
- Frame rate on the storm views and at the cliffs (the 7% rule).
