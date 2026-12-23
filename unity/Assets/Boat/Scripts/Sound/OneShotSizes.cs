// How many clips short sounds go round in with -ears, and how long each is (OneShots): the shorter the more; the last holds the longest roll of thunder.
public static class OneShotKept
{
    public const int Samples = 3 * 512 * 1024;
    public const double Megabytes = Samples * 2.0 / (1024 * 1024);
}

public static class OneShotSizes
{
    public static readonly (float seconds, int many)[] All = { (1f, 20), (2.4f, 12), (8.3f, 4), (17.6f, 2) };
}
