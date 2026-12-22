using System.Collections.Generic;

// Crew for hire (D25): a hireling has a knack (rowing, bailing, fishing, diving, lookout, mending), a day's wage, and is paid up to a time. Wages are owed as the days pass; at a dock they are paid from the strongbox (into the port's chest, where they spend it, in the closed economy: K22), and a hireling owed more than two days' wages leaves at the next dock. A ship needs more hands than the players are, so the ship is what makes coins matter.
public enum Knack
{
    Rows,
    Bails,
    Fishes,
    Dives,
    Lookout,
    Mends,
}

public sealed class Hireling
{
    public string name;
    public Knack knack;
    public int wage;
    public double paidTo;

    const double Slack = 1e-9;

    public int Owed(double now) => now <= paidTo ? 0 : (int)System.Math.Floor((now - paidTo) / Stall.Day * wage + Slack);

    public void Paid(int bronze) => paidTo += bronze * Stall.Day / wage;
}

public sealed class Crewing
{
    public const double MostDaysOwed = 2.0;

    public readonly List<Hireling> hands = new();

    public static Hireling ForHire(int worldSeed, int place, int day, int slot)
    {
        float U(int k) => Seeded.Unit(worldSeed, place, day * 16 + slot, k);
        var knack = (Knack)(int)(U(1) * 5.999f);
        string[] names = { "Aru", "Tama", "Hine", "Kele", "Mosi", "Rua", "Sefa", "Ira", "Nalu", "Pita", "Oma", "Lagi" };
        return new Hireling { name = names[(int)(U(2) * names.Length * 0.999f)], knack = knack, wage = 3 + (int)(U(3) * 4f) + (knack == Knack.Dives ? 2 : 0) };
    }

    public void Hire(Hireling h, double now)
    {
        h.paidTo = now;
        hands.Add(h);
    }

    public int Owed(double now)
    {
        int sum = 0;
        foreach (var h in hands) sum += h.Owed(now);
        return sum;
    }

    public List<Hireling> PayDay(Hoard strongbox, double now, Hoard port = null)
    {
        var left = new List<Hireling>();
        foreach (var h in hands)
        {
            int owed = h.Owed(now);
            if (owed == 0)
                continue;
            if (port != null ? strongbox.MoveCoins(port, owed) : strongbox.Spend(owed))
            {
                h.Paid(owed);
                continue;
            }
            if ((now - h.paidTo) / Stall.Day > MostDaysOwed) left.Add(h);
        }
        foreach (var h in left) hands.Remove(h);
        return left;
    }

    public int Can(Knack knack)
    {
        int n = 0;
        foreach (var h in hands)
            if (h.knack == knack) n++;
        return n;
    }
}
