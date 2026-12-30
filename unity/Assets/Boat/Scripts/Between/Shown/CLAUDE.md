# The first two things between two players (`Boat.BetweenShown`)

The hot coal and the long mast on the home island (#1782, `-between-two`, off), over the rule in `../CLAUDE.md`. Compiled, never seen in Unity.

## As a module (R25)

- **Is:** `BetweenInPlay` (the one object: hands in, answers out), `BetweenDrawn` (what one sees), `GroundBetween` (colliders and the sea), and in
  `Plain/` what the core tests: `CoalByHand`, `MastByTwo`, `BetweenSites` (where they stand), `HomeSites` (home handed to it), `HandsAt` (chest and palms from the eyes).
- **Faces:** it fills `Shared.Between` (what is heard, the text a save keeps), and says its hands by `CarriedElse` (`Fills` one hand, `Carries` both, `Steps` the
  feet). Named by none. **May reference:** its `.asmdef`.
- **Shaders:** none. **Tests:** `core/Tests.Betweenshown/`.
- **Prove a change:** `dotnet test core/Tests.Betweenshown`, the lint, `node tools/check/unity-compile.mjs`; in play, two of them with the switch.

## How it goes

- **The coal:** a fire on the sand some 40 m from the village, a bare cone of poles 56 m on. A hand holds it 2.3 s; one over half hot takes nothing (it glows
  red and shakes). On the ground it dies in 1.8 s, in the sea at once, and another glows in the fire. Within 1.5 m of the poles they burn, for good (saved).
- **The mast:** 5 m, in a grove of the island's own palms, to two crutches 26 m on. Alone it drags at 0.3 of walking, by two 0.75. Walked into a trunk
  at over 0.5 m/s it brings a nut down, towards the nearer of the two; a head it hits lies 1.3 s. A fallen nut may be thrown.
- **Hands:** closing one takes; a small thing stays in the hand, a tap drops it, a longer hold throws, the other hand takes it over. The mast is held as
  long as a hand is closed. Boarding, swimming, hanging on and a knock let go of everything.
- **The menu's debug rows** "Between two: to the coal", "... to the long mast" put one there.

## Gotchas

- Everybody must start with the switch. The places are worked out on a low worker (about 1 to 2 s); until then nothing is there.
- `PalmGroves.Palm.at` is in the island's own frame, not the world's: `HomeSites` adds the middle.
- `PalmStand.Lift` takes the palm nearest a foot: the first knock lifts it out of the drawn-many palms for good.
- A log line of each: `BETWEEN ...`.
