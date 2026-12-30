// Whether a castle town stands in the world (#1824): -castle-town, off; every copy of the game in a crew is to be started alike, for it is land one walks into. -castle-town-start opens the game in the bay before its quay.
public static class CastleSwitch
{
    public const string Asked = "-castle-town", StartFlag = "-castle-town-start";

    public static readonly bool On = CommandLine.Has(Asked), Starts = On && CommandLine.Has(StartFlag);
}
