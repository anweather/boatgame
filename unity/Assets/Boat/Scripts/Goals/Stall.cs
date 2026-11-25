using System.Collections.Generic;

// A place's stall (D25): what it pays for a good and what it asks. What the island has is cheap there and what it lacks is dear, each island's leaning fixed by the seed (D2); every unit sold to it lowers what it pays for the next by a twentieth, and the glut wears off over days, so a hold full of one thing is worth less than a mixed one, and carrying goods to where they are wanted is the trade.
public sealed class Stall
{
    public const float Plenty = 0.6f, Wanted = 1.5f, Margin = 0.25f, GlutStep = 0.05f, GlutLeftAfterADay = 0.5f, Day = (float)GameDay.Seconds;

    public readonly int place, worldSeed;
    public readonly HashSet<string> local;
    readonly Dictionary<string, double> glut = new(System.StringComparer.Ordinal);
    readonly Dictionary<string, double> glutAt = new(System.StringComparer.Ordinal);

    public Stall(int worldSeed, int place, IEnumerable<string> localGoods)
    {
        this.worldSeed = worldSeed;
        this.place = place;
        local = new HashSet<string>(localGoods, System.StringComparer.Ordinal);
    }

    float Leaning(string good) => local.Contains(good) ? Plenty : UnityEngine.Mathf.Lerp(1f, Wanted, Seeded.Unit(worldSeed, place, Hash(good)));

    static int Hash(string s)
    {
        unchecked
        {
            int h = 17;
            foreach (char c in s) h = h * 31 + c;
            return h & 0x7FFFFFFF;
        }
    }

    public double Glut(string good, double now)
    {
        if (!glut.TryGetValue(good, out var g)) return 0;
        double days = (now - glutAt[good]) / Day;
        return g * System.Math.Pow(GlutLeftAfterADay, System.Math.Max(0, days));
    }

    public int Pays(string good, double now)
    {
        double price = Goods.Value(good) * Leaning(good) * (1f - Margin) * System.Math.Pow(1f - GlutStep, Glut(good, now));
        return System.Math.Max(Goods.Value(good) > 0 ? 1 : 0, (int)System.Math.Floor(price));
    }

    public int AsksFor(string good) => System.Math.Max(1, (int)System.Math.Ceiling(Goods.Value(good) * Leaning(good) * (1f + Margin)));

    public int Sell(Hoard from, string good, int count, double now)
    {
        int paid = 0;
        for (int k = 0; k < count && from.Take(good, 1); k++)
        {
            paid += Pays(good, now);
            glut[good] = Glut(good, now) + 1;
            glutAt[good] = now;
        }
        from.coins += paid;
        return paid;
    }

    public bool Buy(Hoard into, string good, int count)
    {
        if (!into.Spend(AsksFor(good) * count)) return false;
        into.Add(good, count);
        return true;
    }
}
