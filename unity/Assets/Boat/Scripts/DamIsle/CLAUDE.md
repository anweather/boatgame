# The island with a dam (`Boat.DamIsle`, 701)

A ring of hills with one gap to the south, a bowed wall of fitted stone across it, and a lake behind with a drowned street under it. Plain sums; no Unity component. The game shows it by `Shown/` (`-dam-isle`); its page is `tools/dam-page/`; what is right and what is not: `docs/design/places/the-dam/README.md`.

- **May reference:** `Boat.World` (`Seeded`) and `Boat.CastleIsle` (`CastleShape`, `CastlePlants`, `CastleSolid`, `CastleWalker`: its strokes, plants and feet).
- **In this order, each asking the one before:** `DamSite` the measures and the bow, `DamLand` the ground (`DamWay` the ways, `DamSpill` where the overflow goes), `DamWall`, `DamOverflow`, `DamGatehouse`, `DamDrowned`, `DamBoats`, `DamCover` what lies on each metre, `DamLeft` what lies on the bed, `DamWoods`; `DamIsle` is all of it.
- **The water:** `DamWater` is a store in cubic metres: what the spring brings, the overflow and the two mouths take. The level is read from the store, never set by hand. `DamBelow` is the stream, whom it lifts and the barge; `DamBody` one body walking, swimming and borne. `DamKept` is the crew's one lake as text, `DamWheel` the hands on the rim, `DamSheets` the waters as sheets. The first three are also the page's, turned to JavaScript.
- **A place on the wall** is `s` along the crest and `off` toward the lake (`DamSite.At`, `On`); its dry face is at `Face(high)`.
- **Tests:** `core/Tests.Damisle/`. **Prove a change:** they, then `node tools/dam-page/make.mjs` and `look.mjs`.
