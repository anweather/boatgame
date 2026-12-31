// The cirrus combed by the wind aloft (#1491, drawn anew in #1518, one of the game's own looks since D66; -not cirrus-combed leaves it out): fine curved threads of ice in loose bands high over the weather, none on a fair day, more of them through the day before a front till they are a veil, and a held sky's cirrus (a view's cirrus=) shown as held. Their threads (CirrusWisps) are drawn off the main thread as the game starts (CirrusWispsShown); until then the old sheet shows. CombedCirrus.hlsl lays them across the sky.
public static class CirrusCombed
{
    public const string Flag = "-cirrus-combed";

    public static readonly bool On = Strength(CommandLine.Given) > 0f;

    public static float Strength(string[] args) => AllLooks.Strength(args, Flag, most: 1f);
}
