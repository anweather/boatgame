using System.Text.RegularExpressions;

// Which clouds a machine draws when nobody says (#1647): the light ones on Apple's graphics, on a card with no memory of its own (a laptop's, sharing the machine's) and on one with less than 6 GB of it, the full ones on the rest. On a Mac (M2 Pro) every new look costs 111 ms a picture with the full clouds and 43 with the light ones, 1080p at sunset. The menu overrules it: low detail is light, high is full, and so is a detail given on the command line, as the tools that take pictures give it.
public static class CloudsChoice
{
    public const int EnoughMegabytes = 5600, WholeFromMegabytes = 11000;

    static readonly Regex Nvidia = new(@"nvidia|geforce|quadro|\b[rg]tx\b", RegexOptions.IgnoreCase),
        Amd = new(@"\brx\s*\d{3}|\brx vega(?!\s+\d+\s+graphics)|radeon vii|radeon pro", RegexOptions.IgnoreCase),
        Intel = new(@"\barc\b.*\b[ab]\d{3}", RegexOptions.IgnoreCase);

    public static bool OwnMemory(string card) => Nvidia.IsMatch(card) || Amd.IsMatch(card) || Intel.IsMatch(card);

    public static bool LightOn(string vendor, string card, int megabytes) =>
        vendor.Contains("Apple") || !OwnMemory(card) || megabytes < EnoughMegabytes;

    public static int MostRows = 720;

    public static float Share(float share, int rows) => System.Math.Min(share, MostRows / (float)System.Math.Max(rows, 1));

    public static bool BeginsWhole(string vendor, string card, int megabytes) => !LightOn(vendor, card, megabytes) && megabytes >= WholeFromMegabytes;
}
