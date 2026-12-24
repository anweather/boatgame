// Whether the islands of pools stand in the world (brief 419): -pool-isles, off; every copy of the game in a crew is to be started alike, for they are land one walks into. -pool-start opens the game off the landing of the one nearest home.
public static class PoolSwitch
{
    public const string Asked = "-pool-isles", StartFlag = "-pool-start";

    public static readonly bool On = CommandLine.Has(Asked);
}
