using System.Collections.Generic;

// Who each of the castle town's people is and from what hour to what hour they are at it (#1824), by their number and what they are: a row of Resources/CastleFolk/people.txt that fits, no two of a kind near by the same, whether they wear their hat, and when they come out and go in. The bakers are up before anybody and the inn is last to shut; of the guards every other one has the night. The same for the game and the town's page.
public static class CastleCast
{
    public const string Folder = "CastleFolk", Kind = "castle";
    const int Salt = 18240;

    static readonly Dictionary<PeopleRows, Dictionary<string, List<int>>> sorted = new();

    static List<int> Fits(PeopleRows rows, CastleRole role)
    {
        lock (sorted)
        {
            if (!sorted.TryGetValue(rows, out var by))
            {
                sorted.Clear();
                sorted[rows] = by = Sorted(rows);
            }
            return by[role.ToString()];
        }
    }

    static Dictionary<string, List<int>> Sorted(PeopleRows rows)
    {
        var by = new Dictionary<string, List<int>>();
        for (int k = 0; k < rows.All.Count; k++)
        {
            string name = rows.All[k].name, what = name.Substring(0, name.IndexOf(' '));
            if (!by.TryGetValue(what, out var of)) by[what] = of = new List<int>();
            of.Add(k);
        }
        return by;
    }

    public static (int row, bool hat) Row(PeopleRows rows, CastlePerson p, int n)
    {
        var fits = Fits(rows, p.role);
        bool armed = p.role is CastleRole.Guard or CastleRole.Archer, bare = armed || p.indoors && p.role != CastleRole.Woman || p.act.StartsWith("a jar on the head");
        return (fits[(n * 7 + (int)(Seeded.Unit(Salt, n, 1) * 3f)) % fits.Count], !bare && Seeded.Unit(Salt, n, 2) < 0.8f);
    }

    public static bool AtNight(CastlePerson p, int n) => p.role == CastleRole.Guard && p.act == CastleFolk.Guarding && n % 2 == 0;

    public static (float from, float to) Hours(CastlePerson p, int n)
    {
        float a = Seeded.Unit(Salt, n, 3), b = Seeded.Unit(Salt, n, 4);
        if (p.to > 0f) return (p.from + 0.3f * (a - 0.5f), p.to + 0.3f * (b - 0.5f));
        if (AtNight(p, n)) return (0f, 24f);
        return p.role switch
        {
            CastleRole.Guard => (5.4f + 0.5f * a, 20.6f + 0.6f * b),
            CastleRole.Archer => (8f + 0.4f * a, 17.4f + 0.4f * b),
            CastleRole.Child => (7.2f + 1.2f * a, 18.4f + 1.1f * b),
            CastleRole.Old => (7.6f + 1.4f * a, 18f + 1.6f * b),
            _ => (5.7f + 1.7f * a * a, 18.2f + 2.6f * b * b),
        };
    }
}
