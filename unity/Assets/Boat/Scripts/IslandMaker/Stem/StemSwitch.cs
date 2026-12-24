// Whether the islands on a stem stand in the world (brief 420): -stem-isles, off; every copy of the game in a crew is to be started alike, for they are land one walks on. -stem-start opens the game under the brim of the nearest.
public static class StemSwitch
{
    public const string Asked = "-stem-isles", StartFlag = "-stem-start";

    public static readonly bool On = CommandLine.Has(Asked), Starts = On && CommandLine.Has(StartFlag);
}
