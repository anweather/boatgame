# The strike

Code in `Assets/Boat/Scripts/Strike/`: a cast's strike as plain sums (D41): where a meteor lands, its splash, steam and
ring wave in the sea (`MeteorStrike`, `WaveGroup`), a lightning bolt's (`LightningStrike`), a rogue wave's (`RogueWave`), a great storm's rogue waves (`StormRogues`, B163),
what a strike may hit (`StrikeTargets`) and the rules they share (`StrikeRules`). How a cast plays is in
`../Meteor/CLAUDE.md`.

## As a module (R25)

- **Is:** `Boat.Strike` (R23): the strike's sums, using no other module and no package, so another game can take it with
  the spell chemistry's piece. Not the cast in play, its looks or its sends (`../Meteor/`, `Boat.Meteor`).
- **Faces:** none; what it needs comes in as arguments. **May reference:** nothing but `Boat.Analyzers`.
- **Shaders:** none. **Tests:** its core tests (`MeteorStrikeTests`, `RogueWaveTests`, `StormRogueTests`, `LightningStrikeTests`) in `core/Tests/`, run by the chemistry project (`core/Tests.Chemistry/`); no
  Unity tests.
- **Prove a change:** `node tools/work/lint.mjs`, `node tools/make/compile.mjs`, `node tools/check/picked.mjs --run`,
  `node tools/measure/meteor/meteor.mjs`.
- **Gotchas:** it is a leaf: a `using` of any game type fails the compile, as it should.
