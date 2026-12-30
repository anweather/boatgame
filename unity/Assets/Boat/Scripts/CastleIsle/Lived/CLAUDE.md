# The castle island by the clock (`Boat.CastleIsleLived`, #1823)

- **Is:** `CastleIsleLit` (the one component, only with `-castle-isle`): at dusk it darkens the island (`ICastleStanding.Darkens`: windows and lanterns glow) and hangs its lamps as a village's are (`HomeVillageLamps`). `CastleDusk` is the hours. `CastleIsleHeard` (the other component) asks for the island's own sounds, ten times a second, by the rules in `../CastleHeard`.
- **Is not:** what stands there (`../Shown`), nor the people (`../Shown/CastleLively`).
- **May reference:** the world, the faces, the sky, the city's lamps, the castle island and what shows it (`tools/work/modules.txt`).
- **Prove a change:** `dotnet test core/Tests.Castleislelived`, and a look at the island at 18.4.
