// What the islands and the settlements are called (H10): a name a place, fixed by the world's seed and the place, in the sounds of a seafaring people, written on the chart once the crew has landed there or visited it (the user, 2026-11-26: words that belong in the world are welcome, interface text is not).
public static class ChartNames
{
    static readonly string[] Starts = { "k", "m", "n", "p", "r", "t", "v", "h", "l", "f", "ng", "w" };
    static readonly string[] Vowels = { "a", "e", "i", "o", "u", "a", "o", "au", "ai" };
    public const int FewestSyllables = 2, MostSyllables = 3;

    public static string Of(int worldSeed, long place)
    {
        int key = (int)(place ^ (place >> 32));
        float U(int k) => Seeded.Unit(worldSeed, key, 400 + k);
        int syllables = FewestSyllables + (int)(U(0) * (MostSyllables - FewestSyllables + 0.999f));
        var sb = new System.Text.StringBuilder();
        for (int s = 0; s < syllables; s++)
        {
            if (s > 0 || U(1) < 0.8f) sb.Append(Starts[(int)(U(2 + s * 2) * Starts.Length * 0.999f)]);
            sb.Append(Vowels[(int)(U(3 + s * 2) * Vowels.Length * 0.999f)]);
        }
        var name = sb.ToString();
        return char.ToUpperInvariant(name[0]) + name.Substring(1);
    }
}
