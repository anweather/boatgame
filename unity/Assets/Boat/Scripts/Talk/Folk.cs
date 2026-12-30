using System.Collections.Generic;
using UnityEngine;

// A settlement's people with their days (K31): Townsfolk's people (a name, a job and trade, a home, a workplace) and, made on demand a household at a time and the same every time, each one's kin (the household), one or two friends from the homes nearest, two or three things they care about from their city's compendium, and whether a neighbour (of the homes nearest) owes them; who keeps the city's night watch (the share of its job who live nearest the post); each person's day on a day of the world under its sky, made the first time it is asked for and kept; where anyone is at an hour, who is near a spot, and the asks their needs make. A village whose people live a day written out for them hands that day in (lived), and it is each one's day whatever is asked. Nothing is stepped: a person's place is a function of the clock, their day and the seed.
public sealed class Folk
{
    public const int FriendSalt = 401, CareSalt = 433, OwedSalt = 467;

    public readonly TalkTown town;
    public readonly List<Person> people;
    public readonly PeopleSettings settings;
    public readonly TalkSettings talk;
    public readonly CityDay customs;
    public readonly TownRoutes routes;
    readonly List<Person>[] households;
    readonly bool[] made;
    readonly Dictionary<(int, int, string), PersonDay> days = new();
    readonly Dictionary<(int, int), PersonDay> fairDays = new();
    readonly object guard = new();
    public System.Func<string, bool> settled;
    public System.Func<Person, PersonDay> lived;

    public Folk(TalkTown town, PeopleSettings settings = null, TalkSettings talk = null, TownRoutes routes = null, CityDay day = null)
    {
        this.town = town;
        this.settings = settings ?? town.habits ?? PeopleSettings.Default;
        this.talk = talk ?? TalkSettings.Default;
        customs = day ?? CityDays.Of(town.voice);
        this.routes = routes ?? new TownRoutes(town, this.talk);
        this.routes.straightMetres = this.settings.straightWalkMetres;
        people = Townsfolk.Of(town, this.settings, this.routes.graph);
        answered = TownCalls.Answered(town, people);
        households = new List<Person>[town.homes.Count];
        made = new bool[town.homes.Count];
        for (int h = 0; h < households.Length; h++) households[h] = new List<Person>();
        foreach (var p in people)
            if (p.household >= 0) households[p.household].Add(p);
    }

    static readonly List<TownCall> Uncalled = new();
    readonly Dictionary<int, List<TownCall>> answered;

    public IReadOnlyList<TownCall> CallsOf(Person p) => answered.TryGetValue(p.index, out var calls) ? calls : Uncalled;

    public int Answered => answered.Count;

    public int Households => households.Length;

    public bool Settled(string askId) => settled != null && settled(askId);

    public List<Person> HouseholdOf(Person p) => p.household >= 0 ? households[p.household] : new List<Person> { p };

    public List<Person> Members(int household) => households[household];

    public float U(Person p, int salt) => Seeded.Unit(town.seed, town.place, p.index, Person.Salt + salt);

    public List<Person> Household(int h)
    {
        if (h < 0 || h >= households.Length) return null;
        lock (guard)
        {
            if (made[h]) return households[h];
            var members = households[h];
            var near = NearestHomes(h, settings.friendHomes);
            foreach (var p in members)
            {
                p.kin.Clear();
                foreach (var q in members)
                    if (q != p) p.kin.Add(q);
                Friends(p, near);
                p.cares = Cares(p);
                Owed(p, near);
            }
            made[h] = true;
            return members;
        }
    }

    List<int> NearestHomes(int h, int most)
    {
        var order = new List<int>();
        for (int k = 0; k < households.Length; k++)
            if (k != h && households[k].Count > 0) order.Add(k);
        var at = town.homes[h].at;
        order.Sort((a, b) =>
        {
            int c = (town.homes[a].at - at).sqrMagnitude.CompareTo((town.homes[b].at - at).sqrMagnitude);
            return c != 0 ? c : a.CompareTo(b);
        });
        if (order.Count > most) order.RemoveRange(most, order.Count - most);
        return order;
    }

    void Friends(Person p, List<int> near)
    {
        p.friends.Clear();
        var pool = new List<Person>();
        foreach (int h in near)
            foreach (var q in households[h])
                if (q.age == p.age) pool.Add(q);
        if (pool.Count == 0)
            foreach (int h in near) pool.AddRange(households[h]);
        int want = settings.friendsLeast + (int)(U(p, FriendSalt) * (settings.friendsMost - settings.friendsLeast + 1));
        for (int k = 0; k < want && pool.Count > 0; k++)
        {
            int pick = System.Math.Min(pool.Count - 1, (int)(U(p, FriendSalt + 1 + k) * pool.Count));
            p.friends.Add(pool[pick]);
            pool.RemoveAt(pick);
        }
    }

    string[] Cares(Person p)
    {
        var all = town.CityVoice?.cares;
        if (all == null || all.Length == 0) return new string[0];
        var pool = new List<string>(all);
        int want = System.Math.Min(pool.Count, settings.caresLeast + (int)(U(p, CareSalt) * (settings.caresMost - settings.caresLeast + 1)));
        var got = new List<string>();
        for (int k = 0; k < want; k++)
        {
            int pick = System.Math.Min(pool.Count - 1, (int)(U(p, CareSalt + 1 + k) * pool.Count));
            got.Add(pool[pick]);
            pool.RemoveAt(pick);
        }
        return got.ToArray();
    }

    void Owed(Person p, List<int> near)
    {
        p.owedBy = null;
        p.owed = 0;
        if (p.age == AgeBand.Child || near.Count == 0) return;
        float share = p.keeper ? settings.keeperOwedShare : settings.owedShare;
        if (U(p, OwedSalt) >= share) return;
        var pool = new List<Person>();
        foreach (int h in near)
            foreach (var q in households[h])
                if (q.age != AgeBand.Child) pool.Add(q);
        if (pool.Count == 0) return;
        p.owedBy = pool[System.Math.Min(pool.Count - 1, (int)(U(p, OwedSalt + 1) * pool.Count))];
        p.owed = settings.owedLeast + (int)(U(p, OwedSalt + 20) * (settings.owedMost - settings.owedLeast + 1));
    }

    float sunOfDays = float.NaN;

    void ForgottenWithTheSun()
    {
        float sun = WalkedTime.Sun;
        if (sunOfDays == sun) return;
        Forget();
        sunOfDays = sun;
    }

    public PersonDay Day(Person p, int day, DaySky sky = null, Settlement stock = null)
    {
        if (lived != null) return lived(p);
        ForgottenWithTheSun();
        if (sky == null && stock == null)
            lock (guard)
                if (fairDays.TryGetValue((p.index, day), out var fair)) return fair;
        if (sky != null && stock == null) return UnderSky(p, day, sky);
        var made = Made(p, day, sky ?? DaySky.Fair(), stock);
        if (sky == null && stock == null)
            lock (guard)
                fairDays[(p.index, day)] = made;
        return made;
    }

    const int SkiesKept = 3;
    readonly List<(DaySky sky, Dictionary<(int, int), PersonDay> days)> skies = new();

    Dictionary<(int, int), PersonDay> DaysUnder(DaySky sky)
    {
        foreach (var (kept, days) in skies)
            if (ReferenceEquals(kept, sky)) return days;
        if (skies.Count == SkiesKept) skies.RemoveAt(0);
        var made = new Dictionary<(int, int), PersonDay>();
        skies.Add((sky, made));
        return made;
    }

    PersonDay UnderSky(Person p, int day, DaySky sky)
    {
        lock (guard)
            if (DaysUnder(sky).TryGetValue((p.index, day), out var kept)) return kept;
        var made = Made(p, day, sky, null);
        lock (guard) DaysUnder(sky)[(p.index, day)] = made;
        return made;
    }

    PersonDay Made(Person p, int day, DaySky sky, Settlement stock)
    {
        var key = (p.index, day, sky.Key + (stock != null ? "s" + stock.place : ""));
        lock (guard)
            if (days.TryGetValue(key, out var d)) return d;
        Household(p.household);
        var made = DayPlanner.Make(this, p, day, sky, stock);
        lock (guard)
        {
            if (days.TryGetValue(key, out var d)) return d;
            days[key] = made;
            return made;
        }
    }

    public void Forget()
    {
        lock (guard)
        {
            days.Clear();
            fairDays.Clear();
            skies.Clear();
        }
    }

    public Vector2 At(Person p, int day, float hour, DaySky sky = null, Settlement stock = null) => Day(p, day, sky, stock).At(hour);

    public List<(Person who, Vector2 at, Doing doing)> Whereabouts(int day, float hour, DaySky sky = null, Settlement stock = null)
    {
        var all = new List<(Person, Vector2, Doing)>(people.Count);
        foreach (var p in people)
        {
            var part = Day(p, day, sky, stock).PartAt(hour);
            all.Add((p, part.At(hour), part.doing));
        }
        return all;
    }

    public List<(Person who, Vector2 at, Doing doing)> Near(Vector2 spot, float metres, int day, float hour, DaySky sky = null, Settlement stock = null)
    {
        var near = new List<(Person, Vector2, Doing)>();
        float r2 = metres * metres;
        foreach (var p in people)
        {
            var part = Day(p, day, sky, stock).PartAt(hour);
            var at = part.At(hour);
            if ((at - spot).sqrMagnitude <= r2) near.Add((p, at, part.doing));
        }
        return near;
    }

    readonly Dictionary<int, HashSet<Person>> watchers = new();

    public bool Watches(Person p, int k)
    {
        if (k < 0 || k >= customs.watches.Length) return false;
        var wa = customs.watches[k];
        if (p.job != wa.job) return false;
        lock (guard)
        {
            if (!watchers.TryGetValue(k, out var set))
            {
                var all = people.FindAll(q => q.job == wa.job && q.home != null);
                var far = new Dictionary<Person, float>();
                foreach (var q in all)
                {
                    var post = Townsfolk.WhereOf(town, wa.where.Split('|'), q.home.at);
                    far[q] = post != null ? DayPlanner.WalkHours(this, q.home.at, post.at) : 0f;
                }
                all.Sort((a, b) => far[a] != far[b] ? far[a].CompareTo(far[b]) : a.index.CompareTo(b.index));
                int want = System.Math.Min(all.Count, System.Math.Max(settings.watchLeast, (int)System.Math.Round(wa.share * all.Count)));
                set = new HashSet<Person>(all.GetRange(0, want));
                watchers[k] = set;
            }
            return set.Contains(p);
        }
    }

    public const int RankSalt = 491;

    readonly Dictionary<int, Dictionary<Person, (int rank, int of)>> ranks = new();

    public (int rank, int of) WorkRank(Person p, int day)
    {
        if (p.work == null) return (0, 1);
        lock (guard)
        {
            if (!ranks.TryGetValue(day, out var all))
            {
                all = new Dictionary<Person, (int, int)>();
                var by = new Dictionary<TalkSpot, List<Person>>();
                foreach (var q in people)
                {
                    if (q.work == null) continue;
                    if (!by.TryGetValue(q.work, out var l)) by[q.work] = l = new List<Person>();
                    l.Add(q);
                }
                foreach (var l in by.Values)
                {
                    var order = new List<(float u, Person q)>();
                    foreach (var q in l) order.Add((Seeded.Unit(town.seed, town.place, q.index, RankSalt + day), q));
                    order.Sort((a, b) => a.u != b.u ? a.u.CompareTo(b.u) : a.q.index.CompareTo(b.q.index));
                    for (int k = 0; k < order.Count; k++) all[order[k].q] = (k, order.Count);
                }
                ranks[day] = all;
            }
            return all.TryGetValue(p, out var r) ? r : (0, 1);
        }
    }

    Dictionary<Person, TalkBox> playPlaces;

    public int Holds(TalkBox green) => System.Math.Max(1, (int)(green.width * green.depth / settings.playSquareMetres));

    public TalkBox PlayPlace(Person p)
    {
        if (town.ground == null || p.home == null) return null;
        lock (guard)
        {
            if (playPlaces == null) playPlaces = Play();
            return playPlaces.TryGetValue(p, out var b) ? b : null;
        }
    }

    Dictionary<Person, TalkBox> Play()
    {
        var g = town.ground;
        var placed = new Dictionary<Person, TalkBox>();
        var count = new Dictionary<TalkBox, int>();
        foreach (var p in people)
        {
            if (p.age != AgeBand.Child || p.home == null || !DayPlanner.Plays(this, p)) continue;
            TalkBox best = null;
            float bestHours = float.PositiveInfinity;
            foreach (var green in g.greens)
            {
                if ((green.at - p.home.at).magnitude > settings.greenMetres || count.GetValueOrDefault(green) >= Holds(green)) continue;
                float h = DayPlanner.WalkHours(this, p.home.at, green.at);
                if (h <= settings.greenWalkMostHours && h < bestHours)
                {
                    best = green;
                    bestHours = h;
                }
            }
            if (best == null)
            {
                float d = float.PositiveInfinity;
                foreach (var open in g.open)
                {
                    float e = (open.at - p.home.at).magnitude;
                    if (e > settings.playMetres || e >= d || DayPlanner.WalkHours(this, p.home.at, open.at) > settings.playWalkMostHours) continue;
                    d = e;
                    best = open;
                }
            }
            if (best == null) continue;
            placed[p] = best;
            count[best] = count.GetValueOrDefault(best) + 1;
        }
        return placed;
    }

    public List<PersonAsk> Asks(int day, DaySky sky, Settlement stock) => Needs.Board(this, day, sky, stock);

    public string ReasonOf(Person p, DayPart part, int day) => Reasons.Line(p, part, day);
}
