// The beach from knee-deep water to the first palms (-beach <s> turns it on, s its strength from 0 to 1, 1 when no number follows; off by default): the sand's own marks, the bottom seen through the shallows and the wash's lace; Sea.cs hands both the land's BeachSand.hlsl and the sea's SeaShallows.hlsl its strength as _BeachLook.
public static class BeachLook
{
    public const string Flag = "-beach";

    public static float Shown = Strength(CommandLine.Given);

    public static float Strength(string[] args) => CommandLine.Strength(args, Flag, 0f, 1f);
}
