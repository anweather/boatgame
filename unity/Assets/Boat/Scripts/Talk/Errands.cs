using System.Collections.Generic;

// What some of a village's people ask from their own hands on a day (#1567): two or three, each one person's own lack in their own words (SpokenLine.lacks), never of a good the day's board asks for already, no good twice and no person twice while there is another, and always one that can be done without leaving the island. Who and what is a sum of the seed and the day. The pay is small and fixed by the thing (Pays), out of the asker's purse (HandAsks); what lies near is wanted by the next day's end, what grows on another island a day later.
public static class Errands
{
    public const string TorchGood = "torch";
    public const int Salt = 1567, Least = 2, Most = 3;
    public const float NearDays = 2f, FarDays = 7f;

    public static readonly string[] Near = { "coconut", "fish", TorchGood };

    public static int Pays(string good) => good switch { "coconut" => 3, TorchGood => 4, "fish" => 8, "flax" => 8, "resin" => 12, _ => 0 };

    public static bool IsNear(string good) => System.Array.IndexOf(Near, good) >= 0;

    static float U(Folk folk, int day, int k) => Seeded.Unit(folk.town.seed, folk.town.place * 131 + k, Salt, day);

    public static List<Ask> Of(Folk folk, int day, double dawns, double daySeconds, ICollection<string> onTheBoard, System.Func<int, bool> busy = null)
    {
        var may = new List<(Person who, SpokenLine line, float u)>();
        foreach (var p in folk.people)
        {
            if (p.age == AgeBand.Child || busy != null && busy(p.index)) continue;
            foreach (var l in OwnWords.Of(p))
                if (l.lacks != null && Pays(l.lacks) > 0 && !onTheBoard.Contains(l.lacks)) may.Add((p, l, U(folk, day, p.index * 64 + l.index)));
        }
        may.Sort((a, b) => a.u != b.u ? a.u.CompareTo(b.u) : a.who.index != b.who.index ? a.who.index.CompareTo(b.who.index) : a.line.index.CompareTo(b.line.index));
        var asks = new List<Ask>();
        int count = Least + (int)(U(folk, day, -1) * (Most - Least + 1));
        while (asks.Count < count && may.Count > 0)
        {
            int pick = asks.Count == 0 ? may.FindIndex(m => IsNear(m.line.lacks)) : -1;
            if (pick < 0) pick = may.FindIndex(m => !asks.Exists(a => a.steps[0].what == m.line.lacks));
            if (pick < 0) pick = 0;
            var (who, line, _) = may[pick];
            asks.Add(Made(who, line, day, dawns, daySeconds));
            may.RemoveAll(m => m.who == who);
        }
        return asks;
    }

    static Ask Made(Person who, SpokenLine line, int day, double dawns, double daySeconds)
    {
        var ask = new Ask
        {
            id = HandId(day, who.index),
            archetype = "hand",
            by = who.name,
            giver = who.town.place,
            offered = dawns,
            until = dawns + (IsNear(line.lacks) ? NearDays : FarDays) * daySeconds,
            words = OwnWords.Words(who, line),
        };
        ask.steps.Add(new AskStep { kind = DeedKind.Gave, what = line.lacks, where = who.town.place, need = line.lacking });
        ask.reward.coins = Pays(line.lacks) * line.lacking;
        ask.reward.standing = 1;
        return ask;
    }

    public static string HandId(int day, int person) => $"hand/{day}/{person}";
}
