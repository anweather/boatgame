// Whether the ring with one gap stands in the world (brief 440): -ring-isles, off; every copy of the game in a crew is to be started alike, for it is land one walks into and wind one sails by.
public static class RingSwitch
{
    public const string Asked = "-ring-isles";

    public static readonly bool On = CommandLine.Has(Asked);
}
