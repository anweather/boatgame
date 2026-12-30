// Which rock the valley isle's worn mountains are of (#1770, -worn-valley with -river-to-follow): great calm walls of the older rock, broken aslant at the crag over the spring (BrokenCrag, RockAslant), at the falls and by the river (RiverRock); or by a word each two ways before it, until they are let go: -valley-rock-plain, the older rock as it was with small facets at the falls, and -valley-rock-flows, columns in flows of unlike thickness everywhere (LayerPage.UnlikeFlows).
public enum ValleyRock { Broken, Flows, Plain }

public static class ValleyRockSwitch
{
    public const string AskedFlows = "-valley-rock-flows", AskedPlain = "-valley-rock-plain";

    public static ValleyRock In(string[] args) => args == null ? ValleyRock.Broken : System.Array.IndexOf(args, AskedFlows) >= 0 ? ValleyRock.Flows : System.Array.IndexOf(args, AskedPlain) >= 0 ? ValleyRock.Plain : ValleyRock.Broken;
}
