using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The city in the cave as its people's talk knows it (TownTold): the twenty-four who have a name and lines of their own (docs/design/cities/hollow/says/town.txt), each found in the city's kept file as whoever stands nearest to their place there, and everybody else, who have their city's; its places and its named ways (HollowPlan); the edges where a stranger is asked for their light; and its day, which has no sun but for the Light: lids up, the Light, the talking half, lids down, when one in five is about.
public static class HollowTold
{
    const int Walkers = 100000;
    public const float LidsUp = 5.6f, LightFrom = 11.4f, LightTo = 12.6f, LidsDown = 22.2f, AboutByNight = 0.2f;
    public const int Wick = 0, Sorrel = 1, Ember = 2, Moss = 3, Linnet = 4, Flint = 5, Quill = 6, Nib = 7, Pebble = 8, Tallow = 9, Hush = 10, Brindle = 11, Sedge = 12, Loach = 13, Dew = 14, Cobb = 15, Fennel = 16, Barm = 17, Marl = 18, Tansy = 19, Pike = 20, Umber = 21, Lint = 22, Noon = 23;

    public static readonly (string name, Job job, string trade, AgeBand age, Vector3 at)[] Named =
    {
        ("Wick", Job.Fisher, "lake hand", AgeBand.Grown, new(84.2f, 1.6f, -60.6f)), ("Sorrel", Job.Elder, "chair in the Light", AgeBand.Old, new(13.8f, 3.4f, 8.8f)), ("Ember", Job.Boatwright, "smith", AgeBand.Grown, new(29.8f, 9.1f, -50.3f)),
        ("Moss", Job.Grower, "mushroom grower", AgeBand.Grown, new(166f, 7f, 11.6f)), ("Linnet", Job.Grower, "cress grower", AgeBand.Grown, new(159.6f, 7f, 6.4f)), ("Flint", Job.Gatherer, "crystal cutter", AgeBand.Grown, new(44f, 3.9f, -42f)),
        ("Quill", Job.Weaver, "teacher", AgeBand.Grown, new(40.4f, 9f, 47.4f)), ("Nib", Job.Child, "knot child", AgeBand.Child, new(55f, 7.6f, 24.7f)), ("Pebble", Job.Child, "knot child", AgeBand.Child, new(47.6f, 7f, 18.4f)),
        ("Tallow", Job.Cook, "lamp filler", AgeBand.Grown, new(-1.9f, 3f, 8.7f)), ("Hush", Job.Cook, "baker", AgeBand.Grown, new(0f, 12.4f, 79.8f)), ("Brindle", Job.Fisher, "net mender", AgeBand.Grown, new(61.4f, 7.5f, 15.4f)),
        ("Sedge", Job.Weaver, "quilter", AgeBand.Grown, new(39.2f, 3.6f, 0.1f)), ("Loach", Job.Fisher, "lake hand", AgeBand.Grown, new(-66.6f, 1.7f, -2.2f)), ("Dew", Job.Weaver, "washer", AgeBand.Grown, new(-60.4f, 3f, 55.2f)),
        ("Cobb", Job.Gatherer, "seller", AgeBand.Grown, new(20f, 3f, 14.1f)), ("Fennel", Job.Cook, "soup guest", AgeBand.Grown, new(-7.9f, 3.4f, 36.5f)), ("Barm", Job.Gatherer, "porter", AgeBand.Grown, new(-121f, 7f, 99.4f)),
        ("Marl", Job.Boatwright, "board mender", AgeBand.Grown, new(-80.9f, 2.2f, 45f)), ("Tansy", Job.Weaver, "quilter", AgeBand.Grown, new(-8.3f, 3.4f, 31.5f)), ("Pike", Job.Fisher, "lake hand", AgeBand.Grown, new(-3.6f, 3f, 31.1f)),
        ("Umber", Job.Elder, "chair in the Light", AgeBand.Old, new(-33.2f, 7.4f, 64.4f)), ("Lint", Job.Child, "knot child", AgeBand.Child, new(45.5f, 7f, 14.2f)), ("Noon", Job.Cook, "keeper of the Light", AgeBand.Grown, new(60.3f, 7.2f, 27.6f)),
    };

    static readonly (int who, Job job, string trade)[] Trades = { (1, Job.Fisher, "lake hand"), (2, Job.Grower, "cress grower"), (4, Job.Gatherer, "crystal cutter"), (5, Job.Grower, "mushroom grower"), (7, Job.Boatwright, "board mender"), (8, Job.Weaver, "quilter") };

    static readonly TownTold.Edge[] Edges =
    {
        new("the long stair's foot", new(-111f, 1.6f, 46f)), new("where the boats lie", new(-60f, 1.6f, 34f)), new("the market by the water", new(1f, 3f, 28f)), new("the market's far side", new(17f, 3f, 14f)),
        new("the gate quay", new(84f, 1.6f, -62.5f), Wick), new("the year stair's first landing", new(8f, 7f, 56f)), new("the Shout", new(-117f, 7f, 95.5f)),
    };

    static readonly TownDay Day = new(new int[0],
        new TownStretch("lids down", 0f, PlaceHour.Dusk) { share = AboutByNight, byNameOnly = Named.Length, also = new[] { (Wick, PlaceHour.Dusk), (Umber, PlaceHour.Dusk), (Hush, PlaceHour.Dawn), (Noon, PlaceHour.Noon), (Fennel, PlaceHour.Dusk), (Tallow, PlaceHour.Dusk), (Loach, PlaceHour.Dusk) } },
        new TownStretch("lids up, by lamp", LidsUp, PlaceHour.Dawn) { also = new[] { (Quill, PlaceHour.Noon), (Noon, PlaceHour.Noon) } },
        new TownStretch("the Light", LightFrom, PlaceHour.Noon),
        new TownStretch("the talking half", LightTo, PlaceHour.Dusk) { also = new[] { (Noon, PlaceHour.Noon), (Hush, PlaceHour.Dawn) } }) { firstAgainFrom = LidsDown };

    public static SpokenPart PartAt(float hour) => hour < LidsUp || hour >= LidsDown ? SpokenPart.Night : hour < LightFrom ? SpokenPart.Work : hour < LightTo ? SpokenPart.Noon : SpokenPart.Evening;

    static int Key(PlacePerson p, bool walks) => walks ? Walkers + p.number / HollowWardrobe.Twelve : HollowWardrobe.Own(p.number);

    static bool Young(PlacePerson p) => p.number % HollowWardrobe.Twelve is 3 or 9;

    static bool Old(PlacePerson p) => p.number % HollowWardrobe.Twelve is 6 or 10 or 11;

    static PlacePerson AsksForTheLight(PlacePerson p) => new(p.at, p.turn, PlacePose.Stand, HollowWardrobe.Number(p.number % HollowWardrobe.Twelve, "hushing, standing", HollowWardrobe.Own(p.number)), p.tall, p.cloth, p.old, p.dress);

    public static TownTold Of(IReadOnlyList<TownPerson>[] kept)
    {
        var all = kept.SelectMany(h => h).ToList();
        var known = new Dictionary<int, int>();
        for (int i = 0; i < Named.Length; i++)
        {
            float least = float.PositiveInfinity;
            int key = -1;
            foreach (var p in all)
            {
                float far = (p.who.at - Named[i].at).sqrMagnitude;
                if (p.Walks || far >= least || known.ContainsKey(Key(p.who, false))) continue;
                (least, key) = (far, Key(p.who, false));
            }
            if (key >= 0) known[key] = i;
        }
        var people = Named.Select(n => new TownTold.One(n.name, n.job, n.trade, n.age)).ToList();
        foreach (var p in all)
        {
            int key = Key(p.who, p.Walks);
            if (known.ContainsKey(key)) continue;
            known[key] = people.Count;
            var trade = Trades.FirstOrDefault(t => t.who == p.who.number % HollowWardrobe.Twelve);
            people.Add(Young(p.who) ? new TownTold.One(null, Job.Child, "knot child", AgeBand.Child) : Old(p.who) ? new TownTold.One(null, Job.Elder, "chair in the Light", AgeBand.Old) : new TownTold.One(null, trade.trade == null ? Job.Cook : trade.job, trade.trade ?? "soup cook"));
        }
        return new TownTold
        {
            village = 4, seed = 373, key = "hollow", cast = PeopleLines.InTheCave, voice = "hollow", name = "the city in the cave", people = people.ToArray(), edges = Edges, day = Day, partAt = PartAt, handOut = AsksForTheLight,
            ids = (p, walks) => known.TryGetValue(Key(p, walks), out int id) ? id : -1, waysMeetWithin = 2.6f,
            spots = new (TalkSpotKind, Vector2)[] { (TalkSpotKind.Market, new(8f, 22f)), (TalkSpotKind.Quay, new(-50f, 32f)), (TalkSpotKind.Well, new(-1f, 9f)), (TalkSpotKind.Yard, new(28f, -46f)), (TalkSpotKind.Gate, new(112f, -80f)) },
            streets = HollowPlan.Ways.Select(w => (w.name, w.wide * 0.5f, w.at.Select(p => new Vector2(p.x, p.z)).ToArray())).ToArray(),
            settings = new TalkSettings { handHolds = true, saysWhereTheyLive = false, ownLines = 3, hearMetres = 9f, callMetres = 7f },
        };
    }
}
