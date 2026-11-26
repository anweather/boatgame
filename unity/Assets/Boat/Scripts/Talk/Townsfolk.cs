using System.Collections.Generic;
using UnityEngine;

// The people of a settlement (D50, K31): as many as the goals module counts there, each with a name in the world's syllables, a job by the settlement's shares (Settlement.JobsOf), an age by it (children, the grown, the old), a household in one of the town's homes (a shop's keeper in the home nearest the shop), a trade from their city's own (its compendium's days block, each with where it works) and a workplace that fits it, the nearest to home; the working grown of a household share a job, and the household lives as near as it can to its first worker's work; a shop's keeper is the person its sign names. All from the seed, the place and the person's number: the same seed gives the same people. Their days are Folk's.
public sealed class Person
{
    public const int Salt = 5011;

    public TalkTown town;
    public int index;
    public string name, trade;
    public Job job;
    public AgeBand age;
    public TalkHome home;
    public int household = -1;
    public TalkSpot work;
    public bool keeper;
    public readonly List<Person> kin = new(), friends = new();
    public string[] cares;
    public Person owedBy;
    public int owed;

    public CityVoice CityVoice => town.CityVoice;

    public float U(int k) => Seeded.Unit(town.seed, town.place, index, Salt + k);

    public override string ToString() => $"{name}, {trade}";
}

public static class Townsfolk
{
    public static List<Person> Of(TalkTown town, PeopleSettings ps = null)
    {
        var all = new List<Person>();
        int n = System.Math.Max(1, town.people);
        var book = new NameBook();
        var keepers = town.spots.FindAll(s => s.owner != null);
        var taken = new HashSet<string>();
        foreach (var k in keepers) taken.Add(k.owner);
        taken.Add(town.name);
        foreach (var sp in town.spots) taken.Add(FirstWord(sp.name));
        foreach (var st in town.streets) taken.Add(FirstWord(st.name));
        foreach (var nb in town.neighbours) taken.Add(nb.name);
        var counts = Settlement.JobsOf(n);
        var slots = new List<Job>();
        for (int j = 0; j < counts.Length; j++)
            for (int c = 0; c < counts[j]; c++) slots.Add((Job)j);
        var order = new List<int>();
        for (int k = 0; k < n; k++) order.Add(k);
        order.Sort((a, b) =>
        {
            int c = Seeded.Unit(town.seed, town.place, a, Person.Salt).CompareTo(Seeded.Unit(town.seed, town.place, b, Person.Salt));
            return c != 0 ? c : a.CompareTo(b);
        });
        var v = town.CityVoice;
        ps ??= PeopleSettings.Default;
        for (int k = 0; k < n; k++)
        {
            var p = new Person { town = town, index = k, job = slots[order[k] % slots.Count] };
            p.age = p.job == Job.Child ? AgeBand.Child : p.job == Job.Elder ? AgeBand.Old : AgeBand.Grown;
            if (k < keepers.Count)
            {
                if (p.job == Job.Child) p.job = Job.Cook;
                p.age = p.job == Job.Elder ? AgeBand.Old : AgeBand.Grown;
                p.name = keepers[k].owner;
                p.trade = keepers[k].trade ?? v.Job(p.job);
                p.work = keepers[k];
                p.keeper = true;
            }
            else
            {
                string name;
                int salt = 0;
                do name = book.Take(unchecked(town.seed * 1000003 + town.place * 7919 + k), Person.Salt + salt++);
                while (taken.Contains(name));
                taken.Add(name);
                p.name = name;
            }
            all.Add(p);
        }
        Homes(town, all, ps);
        foreach (var p in all)
        {
            if (p.keeper) continue;
            var (trade, work) = TradeOf(town, p, ps, p.home != null ? p.home.at : Centre(town));
            p.trade = trade ?? (v != null ? v.Job(p.job) : p.job.ToString().ToLowerInvariant());
            p.work = work;
        }
        return all;
    }

    public static Vector2 Centre(TalkTown town) => town.Spot(TalkSpotKind.Market)?.at ?? (town.homes.Count > 0 ? town.homes[0].at : Vector2.zero);

    public static void Homes(TalkTown town, List<Person> all, PeopleSettings ps)
    {
        int h = town.homes.Count, n = all.Count;
        if (h == 0) return;
        var seat = new int[n];
        for (int k = 0; k < n; k++) seat[k] = -1;
        int keepers = 0;
        for (int g = 0; g < h && keepers < n && all[keepers].keeper; g++) seat[(int)((long)g * n / h)] = keepers++;
        var grown = new List<int>();
        var rest = new List<int>();
        for (int k = keepers; k < n; k++) (all[k].age == AgeBand.Grown ? grown : rest).Add(k);
        grown.Sort((a, b) =>
        {
            int c = all[a].job.CompareTo(all[b].job);
            if (c != 0) return c;
            c = Seeded.Unit(town.seed, town.place, a, Person.Salt + 78).CompareTo(Seeded.Unit(town.seed, town.place, b, Person.Salt + 78));
            return c != 0 ? c : a.CompareTo(b);
        });
        int gi = 0, ri = 0, G = grown.Count + keepers;
        for (int g = 0; g < h; g++)
        {
            int from = (int)((long)g * n / h), to = (int)((long)(g + 1) * n / h);
            int wantGrown = (int)((long)(g + 1) * G / h - (long)g * G / h);
            for (int k = from; k < to; k++)
            {
                if (seat[k] >= 0)
                {
                    wantGrown--;
                    continue;
                }
                if ((wantGrown > 0 || ri >= rest.Count) && gi < grown.Count)
                {
                    seat[k] = grown[gi++];
                    wantGrown--;
                }
                else if (ri < rest.Count) seat[k] = rest[ri++];
                else seat[k] = grown[gi++];
            }
        }
        var anchors = new List<(int g, Vector2 at, float u)>();
        var loose = new List<int>();
        for (int g = 0; g < h; g++)
        {
            int from = (int)((long)g * n / h), to = (int)((long)(g + 1) * n / h);
            Vector2? at = null;
            for (int k = from; k < to && at == null; k++)
                if (all[seat[k]].keeper) at = all[seat[k]].work.at;
            for (int k = from; k < to && at == null; k++)
                if (all[seat[k]].age == AgeBand.Grown) at = TradeOf(town, all[seat[k]], ps, Centre(town)).work?.at;
            for (int k = from; k < to && at == null; k++)
                if (all[seat[k]].age == AgeBand.Old) at = TradeOf(town, all[seat[k]], ps, Centre(town)).work?.at;
            if (at != null) anchors.Add((g, at.Value, Seeded.Unit(town.seed, town.place, g, Person.Salt + 77)));
            else loose.Add(g);
        }
        anchors.Sort((a, b) =>
        {
            bool ka = all[seat[(int)((long)a.g * n / h)]].keeper, kb = all[seat[(int)((long)b.g * n / h)]].keeper;
            if (ka != kb) return ka ? -1 : 1;
            int c = a.u.CompareTo(b.u);
            return c != 0 ? c : a.g.CompareTo(b.g);
        });
        var free = new bool[h];
        for (int k = 0; k < h; k++) free[k] = true;
        void Give(int g, int home)
        {
            free[home] = false;
            int from = (int)((long)g * n / h), to = (int)((long)(g + 1) * n / h);
            for (int k = from; k < to; k++)
            {
                all[seat[k]].household = home;
                all[seat[k]].home = town.homes[home];
            }
        }
        foreach (var (g, at, _) in anchors)
        {
            int best = -1;
            float d = float.PositiveInfinity;
            for (int m = 0; m < h; m++)
            {
                if (!free[m]) continue;
                float e = (town.homes[m].at - at).sqrMagnitude;
                if (e < d)
                {
                    d = e;
                    best = m;
                }
            }
            Give(g, best);
        }
        int next = 0;
        foreach (int g in loose)
        {
            while (!free[next]) next++;
            Give(g, next);
        }
    }

    public static (string word, string[] where) Entry(string entry)
    {
        int a = entry.IndexOf('@');
        return a < 0 ? (entry.Trim(), new string[0]) : (entry.Substring(0, a).Trim(), entry.Substring(a + 1).Split('|'));
    }

    public static bool Matches(TalkSpot s, string token)
    {
        token = token.Trim();
        if (s.building == token) return true;
        return token switch
        {
            "market" => s.kind == TalkSpotKind.Market,
            "quay" => s.kind == TalkSpotKind.Quay,
            "great" => s.kind == TalkSpotKind.Great,
            "yard" => s.kind == TalkSpotKind.Yard,
            "well" => s.kind == TalkSpotKind.Well,
            "gate" => s.kind == TalkSpotKind.Gate,
            "inn" => s.kind == TalkSpotKind.Inn,
            "sacred" => s.kind == TalkSpotKind.Sacred,
            "fields" => s.kind == TalkSpotKind.Field,
            "store" => s.kind == TalkSpotKind.Store,
            "works" => s.kind == TalkSpotKind.Works,
            "shop" => s.kind == TalkSpotKind.Shop,
            _ => false,
        };
    }

    public static TalkSpot NearestTo(TalkTown town, Vector2 p, System.Predicate<TalkSpot> fits)
    {
        TalkSpot best = null;
        float d = float.PositiveInfinity;
        foreach (var s in town.spots)
        {
            if (s.kind == TalkSpotKind.Quarter || !fits(s)) continue;
            float e = (s.at - p).sqrMagnitude;
            if (e < d)
            {
                d = e;
                best = s;
            }
        }
        return best;
    }

    public static TalkSpot WhereOf(TalkTown town, string[] where, Vector2 near)
    {
        foreach (var token in where)
        {
            var s = NearestTo(town, near, x => Matches(x, token));
            if (s != null) return s;
        }
        return null;
    }

    public static (string trade, TalkSpot work) TradeOf(TalkTown town, Person p, PeopleSettings ps, Vector2 near)
    {
        var v = town.CityVoice;
        string[] entries = v?.trades != null && v.trades.TryGetValue(p.job.ToString(), out var e) ? e : null;
        if (p.job == Job.Child) return (entries != null && entries.Length > 0 ? Entry(entries[0]).word : null, null);
        if (entries != null && entries.Length > 0)
        {
            var fit = new List<(string word, TalkSpot at)>();
            foreach (var entry in entries)
            {
                var (word, where) = Entry(entry);
                var at = WhereOf(town, where, near);
                if (at != null) fit.Add((word, at));
            }
            if (fit.Count > 0)
            {
                int pick = 0;
                float d = float.PositiveInfinity;
                for (int k = 0; k < fit.Count; k++)
                {
                    float m = (fit[k].at.at - near).magnitude + p.U(3 + k) * ps.tradeChoiceMetres;
                    if (m < d)
                    {
                        d = m;
                        pick = k;
                    }
                }
                return fit[pick];
            }
            var zoned = NearestTo(town, near, s => ps.Fits(p.job, s.zone));
            if (zoned != null) return (Entry(entries[0]).word, zoned);
        }
        return (null, WorkOf(town, p.job, p.index));
    }

    static string FirstWord(string name) => string.IsNullOrEmpty(name) ? "" : name.Split(' ')[0];

    public static Person AskerOf(List<Person> people, Ask ask)
    {
        var grown = people.FindAll(p => p.job != Job.Child);
        if (grown.Count == 0) grown = people;
        if (grown.Count == 0) return null;
        var t = grown[0].town;
        int key = 17;
        foreach (char c in ask.id ?? "") key = unchecked(key * 31 + c);
        float u = Seeded.Unit(t.seed, t.place, key, Person.Salt + 9);
        return grown[System.Math.Min(grown.Count - 1, (int)(u * grown.Count))];
    }

    static TalkSpot WorkOf(TalkTown town, Job job, int k)
    {
        TalkSpotKind[] want = job switch
        {
            Job.Fisher => new[] { TalkSpotKind.Quay },
            Job.Boatwright => new[] { TalkSpotKind.Yard, TalkSpotKind.Quay },
            Job.Grower => new[] { TalkSpotKind.Market },
            Job.Weaver => new[] { TalkSpotKind.Works, TalkSpotKind.Market },
            Job.Gatherer => new[] { TalkSpotKind.Store, TalkSpotKind.Market },
            Job.Cook => new[] { TalkSpotKind.Inn, TalkSpotKind.Market },
            Job.Elder => new[] { TalkSpotKind.Great, TalkSpotKind.Sacred, TalkSpotKind.Market },
            _ => new[] { TalkSpotKind.Market, TalkSpotKind.Well },
        };
        foreach (var w in want)
        {
            var all = town.spots.FindAll(s => s.kind == w);
            if (all.Count > 0) return all[k % all.Count];
        }
        return town.spots.Count > 0 ? town.spots[k % town.spots.Count] : null;
    }
}
