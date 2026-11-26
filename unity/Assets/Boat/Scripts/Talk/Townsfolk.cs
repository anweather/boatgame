using System.Collections.Generic;
using UnityEngine;

// The people of a settlement (D50): as many as the goals module counts there, each with a name in the world's syllables, a job by the settlement's shares (Settlement.JobsOf) said as their city's trade, a home among the town's homes, and a place they work; a shop's keeper is the person its sign names. All from the seed, the place and the person's number: the same seed gives the same people, and a person is where their hour puts them.
public sealed class Person
{
    public const int Salt = 5011;

    public TalkTown town;
    public int index;
    public string name, trade;
    public Job job;
    public TalkHome home;
    public TalkSpot work;
    public bool keeper;

    public CityVoice CityVoice => town.CityVoice;

    public float U(int k) => Seeded.Unit(town.seed, town.place, index, Salt + k);

    public Vector2 At(float hour, TalkSettings s)
    {
        var homeAt = home != null ? home.at : work != null ? work.at : Vector2.zero;
        if (hour < s.dawnHour || hour >= s.bedHour) return homeAt;
        if (hour >= s.duskHour)
        {
            var inn = town.Spot(TalkSpotKind.Inn);
            return inn != null && U(1) < 0.4f ? inn.at : homeAt;
        }
        if (!keeper && hour >= s.marketHour && hour < s.noonHour && U(2) < 0.5f)
        {
            var market = town.Spot(TalkSpotKind.Market);
            if (market != null) return market.at;
        }
        return work != null ? work.at : homeAt;
    }

    public override string ToString() => $"{name}, {trade}";
}

public static class Townsfolk
{
    public static List<Person> Of(TalkTown town)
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
        for (int k = 0; k < n; k++)
        {
            var p = new Person { town = town, index = k, job = slots[order[k] % slots.Count] };
            if (k < keepers.Count)
            {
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
                p.trade = v != null ? v.Job(p.job) : p.job.ToString().ToLowerInvariant();
                p.work = WorkOf(town, p.job, k);
            }
            if (town.homes.Count > 0) p.home = town.homes[(int)((long)k * town.homes.Count / n)];
            all.Add(p);
        }
        return all;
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
