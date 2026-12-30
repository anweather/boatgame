// Whether a castle town stands in the world (#1824): -castle-town, off; every copy of the game in a crew is to be started alike, for it is land one walks into.
public static class CastleSwitch
{
    public const string Asked = "-castle-town";

    public static readonly bool On = CommandLine.Has(Asked);
}
