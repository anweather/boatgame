// The small things that lie on a far shore and nowhere else (-our-shelf), one a place, each good for nothing but to be carried home and hung on the crew's wall: which place has which (a great city's is named in its own record, CityKind.lying; the castle town's, the castle island's and the ice's here), how large and heavy each is, its length along +z, and what it is called. A place that already has something a hand can hold and keep has none here (docs/work/reviews/the-shelf-at-home-second). Their shapes are FarFindPieces'.
public enum FarFind { None, HoledFlint, GlassTear, ScratchedTooth, LongFeather, PulleyBlock, HorseShoe, RoofTile, IceTusk }

public static class FarFinds
{
    public const int Many = 8;
    public const FarFind OfTheCastleTown = FarFind.HorseShoe, OfTheCastleIsle = FarFind.RoofTile, OfTheIce = FarFind.IceTusk;
    public const string Ice = "ice";

    static readonly string[] names = { nameof(FarFind.None), nameof(FarFind.HoledFlint), nameof(FarFind.GlassTear), nameof(FarFind.ScratchedTooth), nameof(FarFind.LongFeather), nameof(FarFind.PulleyBlock), nameof(FarFind.HorseShoe), nameof(FarFind.RoofTile), nameof(FarFind.IceTusk) };

    public static FarFind Named(string name)
    {
        for (int k = 1; k < names.Length; k++)
            if (names[k] == name) return (FarFind)k;
        return FarFind.None;
    }

    public static (float wide, float high, float length, float mass) Size(FarFind find) => find switch
    {
        FarFind.HoledFlint => (0.12f, 0.075f, 0.16f, 0.7f),
        FarFind.GlassTear => (0.075f, 0.065f, 0.13f, 0.3f),
        FarFind.ScratchedTooth => (0.075f, 0.065f, 0.19f, 0.5f),
        FarFind.LongFeather => (0.085f, 0.024f, 0.46f, 0.03f),
        FarFind.PulleyBlock => (0.15f, 0.09f, 0.24f, 1.2f),
        FarFind.HorseShoe => (0.13f, 0.024f, 0.145f, 0.4f),
        FarFind.RoofTile => (0.17f, 0.065f, 0.17f, 1.3f),
        _ => (0.085f, 0.09f, 0.46f, 1.1f),
    };

    public static string Said(FarFind find) => find switch
    {
        FarFind.HoledFlint => "a black stone with a hole the sea made",
        FarFind.GlassTear => "a drop of dark glass from a mountain that burned",
        FarFind.ScratchedTooth => "a great tooth with a ship scratched in it",
        FarFind.LongFeather => "a long white feather, black at the tip",
        FarFind.PulleyBlock => "a ship's wooden block with its wheel still in it",
        FarFind.HorseShoe => "an iron shoe, worn thin on one side",
        FarFind.RoofTile => "the round end of a roof tile, three leaves on it",
        FarFind.IceTusk => "a tusk the ice let go of",
        _ => "nothing",
    };
}
