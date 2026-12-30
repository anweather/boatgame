// Who this machine plays as through the network's port (B171, #1385): together and crew only once joined (the shared world spawned here), so a machine still joining, its client started and listening while the connection and the scene's sync are under way (up to a minute to a host that never answers), plays as alone and keeps its own world, sending nothing. Plain C#, built in the core.
public static class SharedRoles
{
    public static bool Together(bool joined, bool listening) => joined && listening;

    public static bool Crew(bool joined, bool listening, bool host) => Together(joined, listening) && !host;

    public static bool Keeper(bool joined, bool host) => !joined || host;

    public static bool MaySkipAhead(bool keeper) => keeper;

    public static bool TakesTheRaftBackFirst(bool keeper, bool raftRunHere) => MaySkipAhead(keeper) && !raftRunHere;
}

public sealed class BetweenHeard
{
    public System.Action<int, float[]> heard;
    public System.Func<string> text;
    public string loaded;
}
