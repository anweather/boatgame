// The money (D23): metal coins minted by the great cities, bronze, silver and gold, ten of each to one of the next. Every price and every hoard is counted in bronze; Say puts a sum in the coins a hand would count out.
public static class Coins
{
    public const int Bronze = 1, Silver = 10, Gold = 100;

    public static int Of(int gold, int silver, int bronze) => gold * Gold + silver * Silver + bronze * Bronze;

    public static string Say(int sum)
    {
        if (sum == 0) return "no coins";
        var parts = new System.Collections.Generic.List<string>();
        int g = sum / Gold, s = sum % Gold / Silver, b = sum % Silver;
        if (g > 0) parts.Add($"{g} gold");
        if (s > 0) parts.Add($"{s} silver");
        if (b > 0) parts.Add($"{b} bronze");
        return string.Join(", ", parts);
    }
}
