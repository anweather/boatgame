# The castle town lived in (`Boat.CastleLived`, #1824)

Pinehold's people, beasts, drawbridges, smoke and lamps in the played world, only with `-castle-town` (off: `CastleLived` returns at once and nothing is read or made). Who stands where is `../`'s (`CastlePlan.folk`), what they look like the villages' crowd's.

| File | Gives |
|---|---|
| `CastleLived` | the root: the bridges from the start, the rest while the town stands on its raised isle |
| `CastleCast` | each person's body, hat and hours, the same for the game and the page |
| `CastleAlive` | their day: the way out, the work, the way home, a wait at a bridge that is up, fewer in rain. A `LiveVillage`, plain |
| `CastleGates` | where a bridge's leaf lies, and whether somebody is on it |
| `CastlePeople` | the crowd that draws them (`VillagePeople` with files of its own), helmets, quivers, arrows |
| `CastleHerd` | sheep, dogs and hens on the free spots about them |
| `CastleBridgesInPlay` | the windlass by the hands, the leaf solid, told to friends and saved |

- **Its files:** `Resources/CastleFolk/`: the bodies and rows by `tools/make/castle-folk.py`, the ways by `core/Experiments/E1824` (`folk`).
- **May reference:** what its `.asmdef` lists. **Its faces:** none; nobody uses it. It fills `Shared.Bridges`. **Shaders:** none of its own.
- **Prove a change:** `core/Tests.Castlelived` (nobody in two places at once, nobody on a leaf as it rises), `core/Tests.Castletown` (the bridges' rule), `node tools/check/unity-compile.mjs`.
- **Gotchas:** the leaf has no Rigidbody: feet in open country pass through whatever has one (`SolidsFelt`), and one fell into the moat. nothing of the people is sent: everybody has them from the seed and the clock, and from the bridges' text. A hand waits while somebody stands on the leaf, asked on the machine of whoever turns it, for only there the town surely stands; it is said as a hand that waits (`../CastleWindlass`), never as no hand, or the bridge turns about. A bridge that starts, stops or turns is told at once (`CastleBridges.ToTell`). People in the castle's rooms sleep in its towers.
- **Doc:** `docs/research/looks/the-castle-town/README.md`.
