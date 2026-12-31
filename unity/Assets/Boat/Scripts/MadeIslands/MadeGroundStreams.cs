using System.Collections.Generic;
using UnityEngine;

// What a made island says of its streams for the gravel along them (#1819, -gravel-streams): how broad the gravel lies, a bar inside a bend and a hand's breadth outside it, no two reaches alike; where a stream comes out on the beach, or crosses a lake, and is left as it is drawn today; which ground gives way to gravel. The lines are those kept with an island made land first, and no others: an ordinary island's streams are brooks (IslandBrooks). With the switch off, or on an island with no stream, it says nothing.
public sealed partial class MadeGround : IStreamBanks, IDryGround
{
    public const float ShoreEnds = 14f, ShoreOver = 0.5f, HeadGrows = 24f, Narrowest = 0.5f, Broadest = 3f, InsideABend = 1.5f, OutsideABend = 0.75f, QuickFrom = 0.04f, QuickTo = 0.2f;

    public bool gravel = GravelStreams.On;
    StreamStation[] stations;
    HashSet<(int, int)> beside;

    public bool Graveled => gravel && shape.Runs != null;

    public MadeLook DryAt(Vector2 local) => UnderAt(local, out _) is not MadeLook.River and var look ? look : LookOf(shape.WithNoStream(local));

    public IReadOnlyList<StreamStation> Stations => Graveled ? Lines : null;

    StreamStation[] Lines
    {
        get
        {
            if (stations == null) System.Threading.Interlocked.CompareExchange(ref stations, Stationed(shape.Runs), null);
            return stations;
        }
    }

    const float BedSquare = 8f, BedBeside = 0.35f, BedReach = 5f;

    Dictionary<(int, int), List<int>> bedsIn;

    Dictionary<(int, int), List<int>> BedsIn()
    {
        var by = new Dictionary<(int, int), List<int>>();
        var all = Lines;
        for (int k = 1; k < all.Length; k++)
        {
            if (all[k].first || all[k].inland <= 0f) continue;
            float reach = all[k].half + BedReach;
            Vector2 lo = Vector2.Min(all[k - 1].at, all[k].at) - Vector2.one * reach, hi = Vector2.Max(all[k - 1].at, all[k].at) + Vector2.one * reach;
            int i0 = Mathf.FloorToInt(lo.x / BedSquare), j0 = Mathf.FloorToInt(lo.y / BedSquare), across = Mathf.FloorToInt(hi.x / BedSquare) - i0 + 1, many = across * (Mathf.FloorToInt(hi.y / BedSquare) - j0 + 1);
            for (int o = 0; o < many; o++)
            {
                var at = (i0 + o % across, j0 + o / across);
                if (!by.TryGetValue(at, out var here)) by[at] = here = new List<int>();
                here.Add(k);
            }
        }
        return by;
    }

    public bool InABed(Vector2 p)
    {
        if (shape.Runs == null) return false;
        if (bedsIn == null) System.Threading.Interlocked.CompareExchange(ref bedsIn, BedsIn(), null);
        if (!bedsIn.TryGetValue((Mathf.FloorToInt(p.x / BedSquare), Mathf.FloorToInt(p.y / BedSquare)), out var near)) return false;
        foreach (int k in near)
        {
            StreamStation a = Lines[k - 1], b = Lines[k];
            Vector2 ab = b.at - a.at, off = p - a.at;
            float t = Mathf.Clamp01(Vector2.Dot(off, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), broad = ab.x * off.y - ab.y * off.x < 0f ? Mathf.Lerp(a.right, b.right, t) : Mathf.Lerp(a.left, b.left, t);
            if ((off - ab * t).magnitude < Mathf.Lerp(a.half, b.half, t) + broad * BedBeside) return true;
        }
        return false;
    }

    bool Shore(Vector2 p)
    {
        var look = UnderAt(p, out float sand);
        return sand > 0f || look is MadeLook.Beach or MadeLook.Sea;
    }

    float Broad(int stream, int k, int side)
    {
        float Slow(float every, int salt)
        {
            float t = k / every;
            int i = (int)t;
            return Mathf.SmoothStep(Seeded.Grain(shape.recipe.seed + salt, stream * 2 + side, i), Seeded.Grain(shape.recipe.seed + salt, stream * 2 + side, i + 1), t - i);
        }
        return Mathf.Lerp(Narrowest, Broadest, Slow(9f, 191) * 0.65f + Slow(3f, 192) * 0.35f);
    }

    StreamStation[] Stationed(StreamRuns runs)
    {
        var made = new StreamStation[runs.Many];
        for (int s = 0; s < runs.first.Length; s++)
        {
            int from = runs.first[s], to = s + 1 < runs.first.Length ? runs.first[s + 1] : runs.Many, dry = from;
            for (int k = from; k < to; k++) made[k] = Station(runs, s, from, k, k > from ? made[k - 1] : default);
            while (dry < to && !OnTheShore(runs, dry, from, to)) dry++;
            for (int k = from; k < to; k++) made[k].inland = dry == to ? 1f : Mathf.Clamp01((dry - 1 - k) * 2f / ShoreEnds);
            StopsAtLakes(made, from, to);
        }
        return made;
    }

    public const int ScrapStations = 12;

    void StopsAtLakes(StreamStation[] made, int from, int to)
    {
        int dry = from;
        for (int k = from; k < to; k++)
        {
            if (UnderAt(made[k].at, out _) != MadeLook.Lake) continue;
            made[k].inland = 0f;
            if (dry > from && k - dry < ScrapStations)
                for (int o = dry; o < k; o++) made[o].inland = 0f;
            dry = k + 1;
        }
    }

    static Vector2 At(StreamRuns runs, int k) => new(runs.x[k], runs.z[k]);

    bool OnTheShore(StreamRuns runs, int k, int from, int to)
    {
        float top = runs.bed[k] + runs.bank[k];
        if (top >= BeachUpTo) return false;
        var at = At(runs, k);
        var way = (At(runs, Mathf.Min(k + 1, to - 1)) - At(runs, Mathf.Max(k - 1, from))).normalized;
        var side = new Vector2(-way.y, way.x) * (runs.half[k] + 3f);
        return top < ShoreOver || Shore(at + side) || Shore(at - side);
    }

    static float Bent(float bend) => 1f + (bend > 0f ? bend * InsideABend : bend * OutsideABend);

    StreamStation Station(StreamRuns runs, int stream, int from, int k, StreamStation before)
    {
        float bend = Mathf.Clamp(runs.bend[k] * 1.6f, -1f, 1f), comes = Mathf.Clamp01((k - from) * 2f / HeadGrows), broad = Mathf.Lerp(0.4f, 1f, comes);
        return new StreamStation
        {
            at = At(runs, k), first = k == from, along = k > from ? before.along + (At(runs, k) - before.at).magnitude : 0f,
            half = runs.half[k] * Mathf.Lerp(0.15f, 1f, comes), left = Broad(stream, k - from, 0) * Bent(-bend) * broad, right = Broad(stream, k - from, 1) * Bent(bend) * broad,
            top = runs.bed[k] + runs.bank[k], quick = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(QuickFrom, QuickTo, runs.slope[k])),
        };
    }

    public const float BeachUpTo = 6f, OpenRound = 1.4f;

    static bool Gives(MadeLook look) => look is MadeLook.Low or MadeLook.Mid or MadeLook.High or MadeLook.River;

    public float OpenToGravel(Vector2 local)
    {
        float open = 0f;
        for (int k = 0; k < 4; k++)
            if (Gives(UnderAt(local + new Vector2(k % 2 - 0.5f, k / 2 - 0.5f) * (2f * OpenRound), out float sand)) && sand <= 0f) open += 0.25f;
        return open;
    }

    public float InlandAt(Vector2 local)
    {
        if (Stations is not { } all) return 0f;
        if (beside == null)
        {
            var near = new HashSet<(int, int)>();
            foreach (var s in all)
                for (int o = 0; s.inland >= 1f && o < 9; o++) near.Add((Mathf.FloorToInt(s.at.x / 8f) + o % 3 - 1, Mathf.FloorToInt(s.at.y / 8f) + o / 3 - 1));
            System.Threading.Interlocked.CompareExchange(ref beside, near, null);
        }
        return beside.Contains((Mathf.FloorToInt(local.x / 8f), Mathf.FloorToInt(local.y / 8f))) ? 1f : 0f;
    }

    static readonly Color StreamPebbles = new(0.8f, 0.755f, 0.66f);

    Color StreamStone => shape.recipe.biome.id switch
    {
        PlantFields.ConeBiome => new Color(0.235f, 0.225f, 0.23f),
        "whalefall" => new Color(0.9f, 0.875f, 0.8f),
        "mangrove" => new Color(0.56f, 0.49f, 0.4f),
        PlantFields.SaltBiome => new Color(0.88f, 0.81f, 0.77f),
        "birdmount" => new Color(0.76f, 0.76f, 0.73f),
        PlantFields.GiantBiome => new Color(0.5f, 0.5f, 0.43f),
        "fungus" => new Color(0.6f, 0.5f, 0.43f),
        _ => StreamPebbles,
    };

    float OwnStone => shape.recipe.biome.id is PlantFields.ConeBiome or "whalefall" ? 0.94f : 0.75f;

    public const float StainPale = 0.5f;

    public float PointsApart => cell;

    public Color TurfAt(Vector2 local)
    {
        var look = UnderAt(local, out _);
        if (look == MadeLook.River) look = LookOf(shape.WithNoStream(local));
        var colour = Look(look, local);
        bool grained = MadeLooks.Grained(look, colour) && !Bare(look);
        var c = grained ? MadeLooks.Toned(colour) : colour.linear;
        c.a = grained ? 2f : 1f;
        return c;
    }

    public void Looks(out Color gravel, out Color stain)
    {
        gravel = Color.Lerp(Look(MadeLook.Cliff), StreamStone, OwnStone).linear;
        stain = Color.Lerp(Look(MadeLook.River).linear, gravel, StainPale);
    }
}
