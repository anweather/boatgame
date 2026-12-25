# The game's analyzers (`Boat.Analyzers`)

The game's own Roslyn analyzers (R17): `Boat.Checks.dll`, built from `tools/analyzers/`, run on every `Boat.*` assembly,
each of which references `Boat.Analyzers`. Nothing here is game code; `AnalyzersScope.cs` only gives the assembly a file.

- **May reference:** nothing.
- **Change it** in `tools/analyzers/`, never the DLL by hand; how to build and prove it: `../../../../tools/CLAUDE.md`, "The analyzers".
- **Gotchas:** a cut assembly without `Boat.Analyzers` in its references fails the lint (R17).
