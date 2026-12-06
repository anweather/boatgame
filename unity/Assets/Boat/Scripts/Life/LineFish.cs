using System.Collections.Generic;

// The fish taken on a line (G03, D25's study section 5), by the names the biomes list: each a family's way of living (the water it keeps, how deep, at which hours it feeds, how hard it pulls and how long it lasts) and its own weight; a name the line cannot take (a clam, a shrimp) has no kind. Plain C#, built in the core.
public enum FishFamily { Forage, Reef, Hunter, Bottom, Roamer, Night }

public readonly struct FeedHours
{
    public readonly float from, to;

    public FeedHours(float from, float to)
    {
        this.from = from;
        this.to = to;
    }

    public bool Holds(float hour)
    {
        float h = ((hour % 24f) + 24f) % 24f, a = ((from % 24f) + 24f) % 24f, b = ((to % 24f) + 24f) % 24f;
        return a <= b ? h >= a && h < b : h >= a || h < b;
    }
}

public sealed class FishWays
{
    public FishFamily family;
    public float bedFrom, bedTo;
    public bool edge;
    public float share, radius;
    public bool nearBed;
    public float feedingDepth, restingDepth;
    public FeedHours[] feeds;
    public float wait;
    public float pull, runSpeed, runFor, stamina;

    public static readonly FishWays Forage = new()
    {
        family = FishFamily.Forage,
        bedFrom = 6f,
        bedTo = 1000f,
        share = 0.08f,
        radius = 30f,
        feedingDepth = 1f,
        restingDepth = 7f,
        feeds = new[] { new FeedHours(6.5f, 10f), new FeedHours(15f, 18.5f) },
        wait = 8f,
        pull = 14f,
        runSpeed = 2.5f,
        runFor = 1.5f,
        stamina = 5f,
    };
    public static readonly FishWays Reef = new()
    {
        family = FishFamily.Reef,
        bedFrom = 2f,
        bedTo = 18f,
        edge = true,
        share = 0.5f,
        radius = 15f,
        nearBed = true,
        feedingDepth = 1.2f,
        restingDepth = 0.6f,
        feeds = new[] { new FeedHours(7f, 17f) },
        wait = 15f,
        pull = 16f,
        runSpeed = 2f,
        runFor = 2f,
        stamina = 9f,
    };
    public static readonly FishWays Hunter = new()
    {
        family = FishFamily.Hunter,
        bedFrom = 6f,
        bedTo = 1000f,
        share = 0.05f,
        radius = 35f,
        feedingDepth = 2f,
        restingDepth = 6f,
        feeds = new[] { new FeedHours(5f, 8f), new FeedHours(17f, 20f) },
        wait = 12f,
        pull = 20f,
        runSpeed = 3.5f,
        runFor = 3f,
        stamina = 12f,
    };
    public static readonly FishWays Bottom = new()
    {
        family = FishFamily.Bottom,
        bedFrom = 8f,
        bedTo = 80f,
        share = 0.15f,
        radius = 25f,
        nearBed = true,
        feedingDepth = 1f,
        restingDepth = 0.5f,
        feeds = new[] { new FeedHours(10f, 16f), new FeedHours(22f, 4f) },
        wait = 25f,
        pull = 12f,
        runSpeed = 1.2f,
        runFor = 2.5f,
        stamina = 14f,
    };
    public static readonly FishWays Roamer = new()
    {
        family = FishFamily.Roamer,
        bedFrom = 25f,
        bedTo = 10000f,
        share = 0.02f,
        radius = 50f,
        feedingDepth = 3f,
        restingDepth = 15f,
        feeds = new[] { new FeedHours(5.5f, 8.5f), new FeedHours(16.5f, 19.5f) },
        wait = 30f,
        pull = 18f,
        runSpeed = 4.5f,
        runFor = 4f,
        stamina = 22f,
    };
    public static readonly FishWays Night = new()
    {
        family = FishFamily.Night,
        bedFrom = 10f,
        bedTo = 10000f,
        share = 0.12f,
        radius = 25f,
        feedingDepth = 4f,
        restingDepth = 20f,
        feeds = new[] { new FeedHours(20f, 5f) },
        wait = 14f,
        pull = 10f,
        runSpeed = 1.8f,
        runFor = 1.5f,
        stamina = 6f,
    };

    public static FishWays Of(FishFamily f) => f switch
    {
        FishFamily.Forage => Forage,
        FishFamily.Reef => Reef,
        FishFamily.Hunter => Hunter,
        FishFamily.Bottom => Bottom,
        FishFamily.Roamer => Roamer,
        _ => Night,
    };
}

public sealed class LineFishKind
{
    public readonly string name;
    public readonly FishWays ways;
    public readonly float kgFrom, kgTo;

    public LineFishKind(string name, FishFamily family, float kgFrom, float kgTo)
    {
        this.name = name;
        ways = FishWays.Of(family);
        this.kgFrom = kgFrom;
        this.kgTo = kgTo;
    }

    public FishFamily Family => ways.family;

    public bool FeedsAt(float hour, float shift)
    {
        foreach (var f in ways.feeds)
            if (new FeedHours(f.from + shift, f.to + shift).Holds(hour)) return true;
        return false;
    }

    public bool Suits(float bedDepth, bool dropOff) => bedDepth >= ways.bedFrom && bedDepth <= ways.bedTo && (!ways.edge || dropOff);

    public static readonly LineFishKind[] All =
    {
        new("anchovy", FishFamily.Forage, 0.05f, 0.1f),
        new("flying fish", FishFamily.Forage, 0.2f, 0.5f),
        new("herring", FishFamily.Forage, 0.2f, 0.4f),
        new("sand eel", FishFamily.Forage, 0.05f, 0.15f),
        new("mullet", FishFamily.Forage, 0.5f, 2f),
        new("needlefish", FishFamily.Forage, 0.3f, 1f),
        new("parrotfish", FishFamily.Reef, 1f, 3f),
        new("reef snapper", FishFamily.Reef, 1f, 4f),
        new("grouper", FishFamily.Reef, 2f, 12f),
        new("red bream", FishFamily.Reef, 0.5f, 2f),
        new("river snapper", FishFamily.Reef, 1f, 4f),
        new("jack", FishFamily.Hunter, 2f, 8f),
        new("mangrove jack", FishFamily.Hunter, 1f, 5f),
        new("trevally", FishFamily.Hunter, 2f, 10f),
        new("barramundi", FishFamily.Hunter, 2f, 12f),
        new("bass", FishFamily.Hunter, 1f, 5f),
        new("mackerel", FishFamily.Hunter, 0.3f, 1.5f),
        new("pollock", FishFamily.Hunter, 1f, 5f),
        new("skipjack", FishFamily.Hunter, 2f, 8f),
        new("salmon", FishFamily.Hunter, 2f, 8f),
        new("pilot fish", FishFamily.Hunter, 0.3f, 1f),
        new("cod", FishFamily.Bottom, 2f, 12f),
        new("halibut", FishFamily.Bottom, 3f, 25f),
        new("char", FishFamily.Bottom, 0.5f, 3f),
        new("hagfish", FishFamily.Bottom, 0.3f, 1f),
        new("blind eel", FishFamily.Bottom, 0.5f, 3f),
        new("warm-water ray", FishFamily.Bottom, 3f, 20f),
        new("tuna", FishFamily.Roamer, 8f, 30f),
        new("lantern fish", FishFamily.Night, 0.05f, 0.1f),
        new("squid", FishFamily.Night, 0.3f, 2f),
    };

    static Dictionary<string, LineFishKind> byName;

    public static LineFishKind Of(string name)
    {
        if (byName == null)
        {
            var d = new Dictionary<string, LineFishKind>(System.StringComparer.Ordinal);
            foreach (var k in All) d[k.name] = k;
            byName = d;
        }
        return name != null && byName.TryGetValue(name, out var kind) ? kind : null;
    }

    public static List<LineFishKind> OnALine(IReadOnlyList<string> names)
    {
        var kinds = new List<LineFishKind>();
        if (names == null) return kinds;
        foreach (var n in names)
        {
            var k = Of(n);
            if (k != null && !kinds.Contains(k)) kinds.Add(k);
        }
        return kinds;
    }
}
