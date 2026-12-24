// Whether the islands cut in two stand in the world (brief 421): -cut-isles, off; every copy of the game in a crew is to be started alike, for they are land one walks into and wind one sails by.
public static class CutSwitch
{
    public const string Asked = "-cut-isles";

    public static readonly bool On = CommandLine.Has(Asked);
}
