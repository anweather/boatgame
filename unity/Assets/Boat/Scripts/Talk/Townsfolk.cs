using System.Collections.Generic;
using UnityEngine;

// The people of a settlement (D50, K31): as many as the goals module counts there, each with a name in the world's syllables, a job by the settlement's shares (Settlement.JobsOf), an age by it (children, the grown, the old), a household in one of the town's homes (a shop's keeper in the home nearest the shop), a trade from their city's own (its compendium's days block, each with where it works) and a workplace that fits it, the nearest to home (a place its job's zone fits when the trade's own is farther than PeopleSettings.tradeFarMetres); the working grown of a household share a job, and the jobs (the town's shares kept) go to the households that live nearest their work, the job with the fewest places first, so that the fishers live by the quay and the shepherds by the fields; a shop's keeper is the person its sign names. All from the seed, the place and the person's number: the same seed gives the same people. Their days are Folk's. K35: in a city the big works by the water (the quay and its landings, the yard, the works by the water) take crews of crewFrom to crewTo by the seed and any other workplace at most mostAtAWorkplace; the nearest seats within reach are found by moving a chain of people; at most homeShareMost of the working work at home, each at their job's home craft. K39: the yard first takes the working people of the homes the plan lays by it (TalkHome.byYard, its boatwrights first), and they stay; last, while some big works has a lower share of its crew than another could spare one to and still have more, the one with the lowest share takes the nearest who fits it within the walk (Even), from a workplace of two or more or from their door. #1556: where every home hands over its household (TalkHome.household) the people are those, as they are: each one's age, job and trade, the trade's workplace by the voice, no share of jobs dealt over them; a trade done "home" is worked at their own door.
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
    public bool keeper, atDoor, lodger;
    public readonly List<Person> kin = new(), friends = new();
    public string[] cares;
    public Person owedBy;
    public int owed;

    public CityVoice CityVoice => town.CityVoice;

    public float U(int k) => Seeded.Unit(town.seed, town.place, index, Salt + k);

    public override string ToString() => $"{name}, {trade}";
}

public sealed class TownWays
{
    readonly StreetGraph graph;
    readonly Dictionary<TalkSpot, float[]> costs = new();
    readonly Dictionary<(float, float), int> nodes = new();

    public TownWays(StreetGraph graph) => this.graph = graph;

    int Node(Vector2 p)
    {
        if (nodes.TryGetValue((p.x, p.y), out int n)) return n;
        n = graph.Nearest(p);
        nodes[(p.x, p.y)] = n;
        return n;
    }

    public float Metres(TalkSpot to, Vector2 from)
    {
        if (graph == null || graph.nodes.Count == 0) return (to.at - from).magnitude;
        if (!costs.TryGetValue(to, out var c)) costs[to] = c = graph.Costs(Node(to.at), -1, out _);
        int n = Node(from);
        float along = c[n];
        if (float.IsPositiveInfinity(along)) return float.PositiveInfinity;
        return along + (graph.nodes[n] - from).magnitude + (graph.nodes[Node(to.at)] - to.at).magnitude;
    }
}

public static class Townsfolk
{
    public static List<Person> Of(TalkTown town, PeopleSettings ps = null, StreetGraph graph = null)
    {
        var all = Met(town, ps, graph);
        town.calls = all.ConvertAll(p => p.name).ToArray();
        return all;
    }

    static List<Person> Met(TalkTown town, PeopleSettings ps, StreetGraph graph)
    {
        if (HandedOver(town)) return Handed(town, ps ?? town.habits ?? PeopleSettings.Default, graph);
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
        var ways = new TownWays(graph ?? new StreetGraph(town, TalkSettings.Default));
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
        Homes(town, all, ps, ways);
        Jobs(town, all, ps, ways);
        foreach (var p in all)
        {
            if (p.keeper) continue;
            var (trade, work) = TradeOf(town, p, ps, p.home != null ? p.home.at : Centre(town), ways);
            p.trade = trade ?? (v != null ? v.Job(p.job) : p.job.ToString().ToLowerInvariant());
            p.work = work;
        }
        Spread(town, all, ps, ways);
        Lodgers(town, all, ps, book, taken);
        return all;
    }

    public const string AtHome = "home";

    public static bool HandedOver(TalkTown town) => town.homes.Count > 0 && town.homes.TrueForAll(h => h.household != null);

    static List<Person> Handed(TalkTown town, PeopleSettings ps, StreetGraph graph)
    {
        var all = new List<Person>();
        var book = new NameBook();
        var taken = new HashSet<string> { town.name };
        foreach (var sp in town.spots) taken.Add(FirstWord(sp.name));
        foreach (var nb in town.neighbours) taken.Add(nb.name);
        var ways = new TownWays(graph ?? new StreetGraph(town, TalkSettings.Default));
        for (int h = 0; h < town.homes.Count; h++)
            foreach (var m in town.homes[h].household)
            {
                int k = all.Count;
                string name = m.name ?? NameOf(town, k, book, taken);
                taken.Add(name);
                var p = new Person { town = town, index = k, name = name, age = m.age, job = m.job, trade = m.trade, household = h, home = town.homes[h] };
                if (m.age != AgeBand.Child) Employ(town, p, ps, ways);
                all.Add(p);
            }
        return all;
    }

    static string NameOf(TalkTown town, int person, NameBook book, HashSet<string> taken)
    {
        string name;
        int salt = 0;
        do name = book.Take(unchecked(town.seed * 1000003 + town.place * 7919 + person), Person.Salt + salt++);
        while (taken.Contains(name));
        return name;
    }

    static void Employ(TalkTown town, Person p, PeopleSettings ps, TownWays ways)
    {
        string[] where = WhereWorked(town.CityVoice, p.job, p.trade);
        p.atDoor = System.Array.IndexOf(where, AtHome) >= 0;
        p.work = WhereOf(town, where, p.home.at, ways) ?? NearestTo(town, p.home.at, s => ps.Fits(p.job, s.zone), ways) ?? NearestTo(town, p.home.at, _ => true, ways);
    }

    static string[] WhereWorked(CityVoice v, Job job, string trade)
    {
        if (v?.trades != null && v.trades.TryGetValue(job.ToString(), out var entries))
            foreach (var entry in entries)
            {
                var (word, where) = Entry(entry);
                if (word == trade) return where;
            }
        return new string[0];
    }

    public static int LodgersAt(TalkTown town, PeopleSettings ps)
    {
        if (town.kind != SettlementKind.City || town.Spot(TalkSpotKind.Inn) == null || CityDays.Of(town.voice).duskWhere == "inn") return 0;
        return ps.lodgersFrom + System.Math.Min(ps.lodgersTo - ps.lodgersFrom, (int)(Seeded.Unit(town.seed, town.place, 0, Person.Salt + 83) * (ps.lodgersTo - ps.lodgersFrom + 1)));
    }

    static void Lodgers(TalkTown town, List<Person> all, PeopleSettings ps, NameBook book, HashSet<string> taken)
    {
        int count = LodgersAt(town, ps);
        if (count <= 0) return;
        var inn = town.Spot(TalkSpotKind.Inn);
        var room = new TalkHome { at = inn.at, door = inn.door, front = inn.front, zone = inn.zone, quarter = inn.name };
        var v = town.CityVoice;
        int first = all.Count;
        for (int k = first; k < first + count; k++)
        {
            var job = GrownJobs[(int)(Seeded.Unit(town.seed, town.place, k, Person.Salt + 84) * GrownJobs.Length) % GrownJobs.Length];
            string name;
            int salt = 0;
            do name = book.Take(unchecked(town.seed * 1000003 + town.place * 7919 + k), Person.Salt + salt++);
            while (taken.Contains(name));
            taken.Add(name);
            all.Add(new Person { town = town, index = k, job = job, age = AgeBand.Grown, name = name, home = room, lodger = true, trade = v != null ? v.Job(job) : job.ToString().ToLowerInvariant() });
        }
    }

    public static Vector2 Centre(TalkTown town) => town.Spot(TalkSpotKind.Market)?.at ?? (town.homes.Count > 0 ? town.homes[0].at : Vector2.zero);

    public static bool Sized(TalkTown town, int n)
    {
        int sum = 0;
        foreach (var home in town.homes)
        {
            if (home.dwellers <= 0) return false;
            sum += home.dwellers;
        }
        return town.homes.Count > 0 && sum == n;
    }

    public static int[] Sizes(TalkTown town, int n)
    {
        int h = town.homes.Count;
        var size = new int[h];
        bool sized = Sized(town, n);
        for (int g = 0; g < h; g++) size[g] = sized ? town.homes[g].dwellers : (int)((long)(g + 1) * n / h - (long)g * n / h);
        return size;
    }

    public static void Homes(TalkTown town, List<Person> all, PeopleSettings ps, TownWays ways)
    {
        int h = town.homes.Count, n = all.Count;
        if (h == 0) return;
        var size = Sizes(town, n);
        bool bySize = Sized(town, n);
        var start = new int[h + 1];
        for (int g = 0; g < h; g++) start[g + 1] = start[g] + size[g];
        var seat = new int[n];
        for (int k = 0; k < n; k++) seat[k] = -1;
        int keepers = 0;
        for (int g = 0; g < h && keepers < n && all[keepers].keeper; g++) seat[start[g]] = keepers++;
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
        int grownKeepers = 0;
        for (int k = 0; k < keepers; k++)
            if (all[k].age == AgeBand.Grown) grownKeepers++;
        int gi = 0, ri = 0, G = grown.Count + (bySize ? grownKeepers : keepers), lived = 0;
        for (int g = 0; g < h; g++)
            if (size[g] > 0) lived++;
        long extraSeats = n - lived, extraGrown = System.Math.Max(0, G - lived), seen = 0;
        int firsts = 0;
        for (int g = 0; g < h; g++)
        {
            int wantGrown = !bySize ? (int)((long)(g + 1) * G / h - (long)g * G / h) : (firsts++ < G ? 1 : 0) + (extraSeats > 0 ? (int)((seen + size[g] - 1) * extraGrown / extraSeats - seen * extraGrown / extraSeats) : 0);
            seen += size[g] - 1;
            for (int k = start[g]; k < start[g + 1]; k++)
            {
                if (seat[k] >= 0)
                {
                    if (!bySize || all[seat[k]].age == AgeBand.Grown) wantGrown--;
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
            Vector2? at = null;
            for (int k = start[g]; k < start[g + 1] && at == null; k++)
                if (all[seat[k]].keeper) at = all[seat[k]].work.at;
            for (int k = start[g]; k < start[g + 1] && at == null; k++)
                if (all[seat[k]].age == AgeBand.Grown) at = TradeOf(town, all[seat[k]], ps, Centre(town), ways).work?.at;
            for (int k = start[g]; k < start[g + 1] && at == null; k++)
                if (all[seat[k]].age == AgeBand.Old) at = TradeOf(town, all[seat[k]], ps, Centre(town), ways).work?.at;
            if (at != null) anchors.Add((g, at.Value, Seeded.Unit(town.seed, town.place, g, Person.Salt + 77)));
            else loose.Add(g);
        }
        anchors.Sort((a, b) =>
        {
            bool ka = all[seat[start[a.g]]].keeper, kb = all[seat[start[b.g]]].keeper;
            if (ka != kb) return ka ? -1 : 1;
            int c = a.u.CompareTo(b.u);
            return c != 0 ? c : a.g.CompareTo(b.g);
        });
        var free = new bool[h];
        for (int k = 0; k < h; k++) free[k] = true;
        void Give(int g, int home)
        {
            free[home] = false;
            for (int k = start[g]; k < start[g + 1]; k++)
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
                if (!free[m] || bySize && size[m] != size[g]) continue;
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
            int at = bySize ? 0 : next;
            while (!free[at] || bySize && size[at] != size[g]) at++;
            if (!bySize) next = at;
            Give(g, at);
        }
    }

    public static readonly TalkSpotKind[] Workplaces = { TalkSpotKind.Quay, TalkSpotKind.Great, TalkSpotKind.Yard, TalkSpotKind.Inn, TalkSpotKind.Sacred, TalkSpotKind.Shop, TalkSpotKind.Works, TalkSpotKind.Store };

    public static bool BigWorks(TalkSpot s) => s.kind == TalkSpotKind.Quay || s.kind == TalkSpotKind.Yard || s.kind == TalkSpotKind.Works && s.zone == TalkZone.Waterfront;

    public static bool Capped(TalkSpot s) => s.kind != TalkSpotKind.Market && s.kind != TalkSpotKind.Quarter;

    public static string WorkAs(TalkTown town, Job job, TalkSpot s, PeopleSettings ps)
    {
        var v = town.CityVoice;
        string[] entries = v?.trades != null && v.trades.TryGetValue(job.ToString(), out var e) ? e : null;
        if (entries != null)
            foreach (var entry in entries)
            {
                var (word, where) = Entry(entry);
                if (System.Array.Exists(where, w => Matches(s, w))) return word;
            }
        if (s.kind == TalkSpotKind.Field || !ps.Fits(job, s.zone)) return null;
        return entries != null && entries.Length > 0 ? Entry(entries[0]).word : v != null ? v.Job(job) : job.ToString().ToLowerInvariant();
    }

    public static HomeCraft HomeCraftOf(Person p, PeopleSettings ps = null) => (ps ?? PeopleSettings.Default).CraftOf(p.job);

    public static int CrewOf(TalkTown town, TalkSpot s, PeopleSettings ps)
    {
        if (!BigWorks(s)) return ps.mostAtAWorkplace;
        int k = town.spots.IndexOf(s);
        return ps.crewFrom + System.Math.Min(ps.crewTo - ps.crewFrom, (int)(Seeded.Unit(town.seed, town.place, k, Person.Salt + 79) * (ps.crewTo - ps.crewFrom + 1)));
    }

    public static void Spread(TalkTown town, List<Person> all, PeopleSettings ps, TownWays ways)
    {
        if (ps.mostAtAWorkplace <= 0 || town.kind != SettlementKind.City) return;
        var at = new Dictionary<TalkSpot, List<Person>>();
        var most = new Dictionary<TalkSpot, int>();
        foreach (var s in town.spots)
        {
            at[s] = new List<Person>();
            most[s] = CrewOf(town, s, ps);
        }
        foreach (var p in all)
            if (p.work != null && p.age != AgeBand.Child && at.TryGetValue(p.work, out var l)) l.Add(p);
        float From(Person p, TalkSpot s) => p.home != null ? ways.Metres(s, p.home.at) : float.PositiveInfinity;
        void Move(Person p, TalkSpot to, string word)
        {
            if (!p.atDoor) at[p.work].Remove(p);
            p.atDoor = false;
            p.work = to;
            p.trade = word;
            at[to].Add(p);
        }
        (TalkSpot to, string word, float metres) Nearest(Person p, TalkSpot from, float within, System.Predicate<TalkSpot> may)
        {
            TalkSpot to = null;
            string toWord = null;
            float d = within;
            foreach (var o in town.spots)
            {
                if (o == from || !Capped(o) || at[o].Count >= most[o] || !may(o)) continue;
                var word = WorkAs(town, p.job, o, ps);
                if (word == null) continue;
                float e = From(p, o);
                if (e < d)
                {
                    d = e;
                    to = o;
                    toWord = word;
                }
            }
            return (to, toWord, d);
        }
        bool ByItsYard(Person p) => p.home != null && p.home.byYard && p.work != null && p.work.kind == TalkSpotKind.Yard && !p.atDoor;
        foreach (var yard in town.spots)
        {
            if (yard.kind != TalkSpotKind.Yard) continue;
            var by = all.FindAll(p => !p.keeper && p.home != null && p.home.byYard && p.work != null && p.age != AgeBand.Child && p.work != yard && ps.Fits(p.job, yard.zone) && WorkAs(town, p.job, yard, ps) != null);
            by.Sort((a, b) => a.job == Job.Boatwright != (b.job == Job.Boatwright) ? (a.job == Job.Boatwright ? -1 : 1) : From(a, yard) != From(b, yard) ? From(a, yard).CompareTo(From(b, yard)) : a.index.CompareTo(b.index));
            foreach (var p in by)
            {
                if (at[yard].Count >= most[yard]) break;
                Move(p, yard, WorkAs(town, p.job, yard, ps));
            }
        }
        foreach (var s in town.spots)
        {
            if (System.Array.IndexOf(Workplaces, s.kind) < 0 || at[s].Count > 0) continue;
            Person best = null;
            string bestWord = null;
            float d = float.PositiveInfinity;
            foreach (var p in all)
            {
                if (p.keeper || p.work == null || p.age == AgeBand.Child || at[p.work].Count < 2 || ByItsYard(p)) continue;
                var word = WorkAs(town, p.job, s, ps);
                if (word == null) continue;
                float e = From(p, s) - (at[p.work].Count > most[p.work] ? ps.spreadMetres : 0f);
                if (e < d)
                {
                    d = e;
                    best = p;
                    bestWord = word;
                }
            }
            if (best != null) Move(best, s, bestWord);
        }
        var crews = town.spots.FindAll(BigWorks);
        var near = new Dictionary<TalkSpot, int>();
        foreach (var s in crews)
            near[s] = all.FindAll(p => p.age != AgeBand.Child && From(p, s) <= ps.crewWalkMetres).Count;
        crews.Sort((a, b) => near[a] != near[b] ? near[a].CompareTo(near[b]) : town.spots.IndexOf(a).CompareTo(town.spots.IndexOf(b)));
        foreach (var s in crews)
        {
            while (at[s].Count < most[s])
            {
                Person best = null;
                string bestWord = null;
                float d = float.PositiveInfinity;
                foreach (var p in all)
                {
                    if (p.keeper || p.work == null || p.work == s || p.age == AgeBand.Child || at[p.work].Count < 2 || BigWorks(p.work) && at[p.work].Count <= most[p.work]) continue;
                    float e = From(p, s);
                    if (e > System.Math.Max(ps.crewWalkMetres, From(p, p.work)) || !ps.Fits(p.job, s.zone)) continue;
                    var word = WorkAs(town, p.job, s, ps);
                    if (word == null) continue;
                    e -= at[p.work].Count > most[p.work] ? ps.spreadMetres : 0f;
                    if (e < d)
                    {
                        d = e;
                        best = p;
                        bestWord = word;
                    }
                }
                if (best == null) break;
                Move(best, s, bestWord);
            }
        }
        var home = new List<Person>();
        foreach (var s in town.spots)
        {
            if (!Capped(s)) continue;
            while (at[s].Count > most[s])
            {
                Person far = null;
                foreach (var p in at[s])
                    if (!p.keeper && (far == null || From(p, s) > From(far, s) || From(p, s) == From(far, s) && p.index > far.index)) far = p;
                if (far == null) break;
                var (to, word, _) = Nearest(far, s, System.Math.Max(ps.spreadMetres, From(far, s)), _ => true);
                if (to != null) Move(far, to, word);
                else
                {
                    at[s].Remove(far);
                    far.atDoor = true;
                    home.Add(far);
                }
            }
        }
        var reach = new Dictionary<Person, List<(TalkSpot s, string word)>>();
        List<(TalkSpot s, string word)> Reach(Person p)
        {
            if (reach.TryGetValue(p, out var r)) return r;
            r = new List<(TalkSpot, string)>();
            var metres = new List<float>();
            float within = System.Math.Max(ps.spreadMetres, p.work == null ? 0f : From(p, p.work));
            foreach (var o in town.spots)
            {
                if (!Capped(o) || System.Array.IndexOf(Workplaces, o.kind) < 0 && o != p.work) continue;
                var word = o == p.work && !p.atDoor ? p.trade : WorkAs(town, p.job, o, ps);
                float e = From(p, o);
                if (word == null || e > (BigWorks(o) && ps.Fits(p.job, o.zone) ? System.Math.Max(within, ps.crewWalkMetres) : within)) continue;
                int k = metres.Count;
                while (k > 0 && metres[k - 1] > e) k--;
                metres.Insert(k, e);
                r.Insert(k, (o, word));
            }
            return reach[p] = r;
        }
        bool Seat(Person p, HashSet<TalkSpot> seen)
        {
            foreach (var (o, word) in Reach(p))
            {
                if (o == p.work && !p.atDoor || !seen.Add(o)) continue;
                if (at[o].Count < most[o])
                {
                    Move(p, o, word);
                    return true;
                }
                var sitting = new List<Person>(at[o]);
                sitting.Sort((a, b) => a.index.CompareTo(b.index));
                foreach (var q in sitting)
                {
                    if (q.keeper || ByItsYard(q) || !Seat(q, seen)) continue;
                    Move(p, o, word);
                    return true;
                }
            }
            return false;
        }
        home.Sort((a, b) => a.index.CompareTo(b.index));
        foreach (var p in home)
            if (Seat(p, new HashSet<TalkSpot>())) reach.Clear();
        home.RemoveAll(p => !p.atDoor);
        int working = 0;
        foreach (var p in all)
            if (p.work != null && p.age != AgeBand.Child) working++;
        int homeMost = (int)(working * ps.homeShareMost);
        while (home.Count > homeMost)
        {
            Person pick = null;
            TalkSpot pickTo = null;
            string pickWord = null;
            float d = float.PositiveInfinity;
            foreach (var p in home)
            {
                var (to, word, metres) = Nearest(p, null, float.PositiveInfinity, _ => true);
                if (to != null && (metres < d || metres == d && p.index < pick.index))
                {
                    d = metres;
                    pick = p;
                    pickTo = to;
                    pickWord = word;
                }
            }
            if (pick == null) break;
            Move(pick, pickTo, pickWord);
            home.Remove(pick);
        }
        Even(town, all, ps, crews, at, most, From, Move, ByItsYard, ps.crewWalkMetres);
        Even(town, all, ps, crews, at, most, From, Move, ByItsYard, ps.hireWalkMetres);
    }

    public static float ShareOf(int crew, int full) => full > 0 ? crew / (float)full : 1f;

    static void Even(TalkTown town, List<Person> all, PeopleSettings ps, List<TalkSpot> crews, Dictionary<TalkSpot, List<Person>> at, Dictionary<TalkSpot, int> most, System.Func<Person, TalkSpot, float> from, System.Action<Person, TalkSpot, string> move, System.Predicate<Person> anchored, float walk)
    {
        var dead = new HashSet<TalkSpot>();
        for (int guard = 0; guard < all.Count * 4; guard++)
        {
            TalkSpot s = null;
            foreach (var o in crews)
                if (!dead.Contains(o) && at[o].Count < most[o] && (s == null || ShareOf(at[o].Count, most[o]) < ShareOf(at[s].Count, most[s]))) s = o;
            if (s == null) return;
            float after = ShareOf(at[s].Count + 1, most[s]);
            Person best = null;
            string bestWord = null;
            float d = float.PositiveInfinity;
            foreach (var p in all)
            {
                if (p.keeper || p.work == null || p.work == s && !p.atDoor || p.age == AgeBand.Child || anchored(p) || !ps.Fits(p.job, s.zone)) continue;
                if (!p.atDoor)
                {
                    if (at[p.work].Count < 2) continue;
                    if (BigWorks(p.work) && ShareOf(at[p.work].Count - 1, most[p.work]) <= after) continue;
                }
                float e = from(p, s);
                if (e > System.Math.Max(walk, p.atDoor ? 0f : from(p, p.work)) || e >= d) continue;
                var word = WorkAs(town, p.job, s, ps);
                if (word == null) continue;
                d = e;
                best = p;
                bestWord = word;
            }
            if (best == null) dead.Add(s);
            else
            {
                move(best, s, bestWord);
                dead.Clear();
            }
        }
    }

    public static readonly Job[] GrownJobs = { Job.Fisher, Job.Grower, Job.Weaver, Job.Boatwright, Job.Gatherer, Job.Cook };

    public static float JobMetres(TalkTown town, Job job, Vector2 home, PeopleSettings ps, TownWays ways)
    {
        var v = town.CityVoice;
        float d = float.PositiveInfinity;
        if (v?.trades != null && v.trades.TryGetValue(job.ToString(), out var entries))
            foreach (var entry in entries)
            {
                var at = WhereOf(town, Entry(entry).where, home, ways);
                if (at != null) d = Mathf.Min(d, ways.Metres(at, home));
            }
        if (d > ps.tradeFarMetres)
        {
            var zoned = NearestTo(town, home, s => ps.Fits(job, s.zone), ways);
            if (zoned != null) d = Mathf.Min(d, ways.Metres(zoned, home));
        }
        return d;
    }

    static int PlacesFor(TalkTown town, Job job)
    {
        var v = town.CityVoice;
        int n = 0;
        if (v?.trades != null && v.trades.TryGetValue(job.ToString(), out var entries))
            foreach (var sp in town.spots)
            {
                if (sp.kind == TalkSpotKind.Quarter) continue;
                foreach (var entry in entries)
                    if (System.Array.Exists(Entry(entry).where, w => Matches(sp, w)))
                    {
                        n++;
                        break;
                    }
            }
        return n;
    }

    public static void Jobs(TalkTown town, List<Person> all, PeopleSettings ps, TownWays ways)
    {
        var quota = new Dictionary<Job, int>();
        var groups = new SortedDictionary<int, List<Person>>();
        foreach (var p in all)
        {
            if (p.keeper || p.age != AgeBand.Grown || p.home == null || System.Array.IndexOf(GrownJobs, p.job) < 0) continue;
            quota[p.job] = (quota.TryGetValue(p.job, out var q) ? q : 0) + 1;
            if (!groups.TryGetValue(p.household, out var g)) groups[p.household] = g = new List<Person>();
            g.Add(p);
        }
        if (groups.Count == 0) return;
        var cost = new Dictionary<(int, Job), float>();
        foreach (var h in groups.Keys)
            foreach (var j in GrownJobs) cost[(h, j)] = j == Job.Boatwright && town.homes[h].byYard ? 0f : JobMetres(town, j, town.homes[h].at, ps, ways);
        var jobs = new List<Job>(GrownJobs);
        jobs.RemoveAll(j => !quota.ContainsKey(j));
        var places = new Dictionary<Job, int>();
        foreach (var j in jobs) places[j] = PlacesFor(town, j);
        jobs.Sort((a, b) => places[a] != places[b] ? places[a].CompareTo(places[b]) : a.CompareTo(b));
        var done = new HashSet<int>();
        foreach (var j in jobs)
        {
            var order = new List<int>(groups.Keys);
            order.RemoveAll(done.Contains);
            order.Sort((a, b) =>
            {
                int c = cost[(a, j)].CompareTo(cost[(b, j)]);
                return c != 0 ? c : a.CompareTo(b);
            });
            foreach (int h in order)
            {
                if (quota[j] == 0) break;
                if (groups[h].Count > quota[j]) continue;
                foreach (var p in groups[h]) p.job = j;
                quota[j] -= groups[h].Count;
                done.Add(h);
            }
        }
        foreach (var kv in groups)
        {
            if (done.Contains(kv.Key)) continue;
            foreach (var p in kv.Value)
            {
                Job best = p.job;
                float d = float.PositiveInfinity;
                foreach (var j in jobs)
                    if (quota[j] > 0 && cost[(kv.Key, j)] < d)
                    {
                        d = cost[(kv.Key, j)];
                        best = j;
                    }
                p.job = best;
                quota[best]--;
            }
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

    public static TalkSpot NearestTo(TalkTown town, Vector2 p, System.Predicate<TalkSpot> fits, TownWays ways = null)
    {
        TalkSpot best = null;
        float d = float.PositiveInfinity;
        foreach (var s in town.spots)
        {
            if (s.kind == TalkSpotKind.Quarter || !fits(s)) continue;
            float e = ways != null ? ways.Metres(s, p) : (s.at - p).sqrMagnitude;
            if (e < d)
            {
                d = e;
                best = s;
            }
        }
        return best;
    }

    public static TalkSpot WhereOf(TalkTown town, string[] where, Vector2 near, TownWays ways = null)
    {
        foreach (var token in where)
        {
            var s = NearestTo(town, near, x => Matches(x, token), ways);
            if (s != null) return s;
        }
        return null;
    }

    public static (string trade, TalkSpot work) TradeOf(TalkTown town, Person p, PeopleSettings ps, Vector2 near, TownWays ways)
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
                var at = WhereOf(town, where, near, ways);
                if (at != null) fit.Add((word, at));
            }
            if (fit.Count > 0)
            {
                int pick = 0;
                float d = float.PositiveInfinity;
                for (int k = 0; k < fit.Count; k++)
                {
                    float m = ways.Metres(fit[k].at, near) + p.U(3 + k) * ps.tradeChoiceMetres;
                    if (m < d)
                    {
                        d = m;
                        pick = k;
                    }
                }
                float there = ways.Metres(fit[pick].at, near);
                if (there > ps.tradeFarMetres)
                {
                    var nearer = NearestTo(town, near, s => ps.Fits(p.job, s.zone), ways);
                    if (nearer != null && ways.Metres(nearer, near) < there) return (fit[pick].word, nearer);
                }
                return fit[pick];
            }
            var zoned = NearestTo(town, near, s => ps.Fits(p.job, s.zone), ways);
            if (zoned != null) return (Entry(entries[0]).word, zoned);
        }
        return (null, WorkOf(town, p.job, p.index));
    }

    static string FirstWord(string name) => string.IsNullOrEmpty(name) ? "" : name.Split(' ')[0];

    public static Person AskerOf(List<Person> people, Ask ask) => AskGivers.GiverOf(people, ask);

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
