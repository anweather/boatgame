// Whether the tilted islands stand in the world (brief 441): -tilt-isles, off; every copy of the game in a crew is to be started alike, for they are land one walks on and wind one hangs in.
public static class TiltSwitch
{
    public const string Asked = "-tilt-isles";

    public static readonly bool On = CommandLine.Has(Asked);
}
