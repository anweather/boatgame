// The boat game's own Roslyn analyzers (R17, tools/analyzers/): Unity hands Boat.Checks.dll beside this assembly to the assemblies that stand on Boat.Analyzers, and the analyzers check only ours (Boat.*); each cut assembly lists it; this class makes the assembly real.
static class AnalyzersScope
{
}
