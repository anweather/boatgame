// The cirrus combed by the wind aloft (experiment #1491, on since D65; -not cirrus-combed leaves it out): mares' tails of very different sizes in loose groups with open sky between, all swept the same way, more of them as the cover thickens ahead of a front, and a held sky's cirrus (a view's cirrus=) shown as held. Their shapes (CirrusWisps) are drawn off the main thread the first time the switch is on, which takes under a second; until then the old sheet shows. SkyCommon.hlsl CombedCirrus lays them across the sky.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static bool On = Strength(CommandLine.Given) > 0f;

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag, most: 1f);
}
