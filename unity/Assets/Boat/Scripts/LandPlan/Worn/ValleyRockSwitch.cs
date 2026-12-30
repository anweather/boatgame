// Which rock the valley isle's worn mountains are of (#1770, -worn-valley with -river-to-follow), until the user has chosen: great calm walls of the older rock with a harder one in columns pushed up through it at the fall and over the spring (RockKnot), or by a word each the two ways before it: -valley-rock-flows, columns in flows of unlike thickness everywhere (LayerPage.UnlikeFlows), and -valley-rock-plain, the older rock alone.
public enum ValleyRock { Mixed, Flows, Plain }

public static class ValleyRockSwitch
{
    public const string AskedFlows = "-valley-rock-flows", AskedPlain = "-valley-rock-plain";

    public static ValleyRock Now = In(CommandLine.Given);

    public static ValleyRock In(string[] args) => args == null ? ValleyRock.Mixed : System.Array.IndexOf(args, AskedFlows) >= 0 ? ValleyRock.Flows : System.Array.IndexOf(args, AskedPlain) >= 0 ? ValleyRock.Plain : ValleyRock.Mixed;
}
