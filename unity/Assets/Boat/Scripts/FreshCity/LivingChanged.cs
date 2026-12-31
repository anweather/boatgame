using System.Collections.Generic;
using UnityEngine;

// What the city's people made of the living land round them (#1807), told into what is kept of it (GrownLand): the wood cut back, bare near the doors and thicker with the walk out to it, but for steep banks nobody clears, with stumps where it was cut last; the grass near the city cropped by the flocks; reeds cut for thatch; hedges along the field plots' edges with gaps to go through; orchards on deep sunny soil a short walk from the doors; the herds' tracks gone where streets and houses lie. The great old trees stay, wherever they stand.
public sealed class LivingChanged
{
    public const float Reach = 460f, Bare = 24f, Thin = 110f, Whole = 330f, ThinShare = 0.38f, Bank = 0.3f, BankKeeps = 0.6f, FuelFrom = 30f, FuelTo = 170f, FlocksTo = 280f, FlocksCrop = 0.92f, ThatchTo = 160f, ThatchLeft = 0.45f, UphillMinds = 4f;
    public const float StumpEvery = 8.5f, StumpFrom = 34f, StumpTo = 260f, StumpShare = 0.5f, StumpSunk = 1.1f, HedgeEvery = 1.2f, HedgeStep = 0.6f, HedgeGap = 0.07f, HedgeSize = 0.58f, HedgeSunk = 1.3f, OffTheStreet = 1.4f, OffAHouse = 2.2f;
    public const float RowApart = 7f, TreeApart = 6f, OrchardLong = 46f, OrchardWide = 32f, OrchardSlope = 0.19f, OrchardSoil = 0.42f, OrchardFrom = 22f, OrchardTo = 150f, OrchardsApart = 90f, OrchardGap = 0.08f, OrchardSize = 0.46f, TrackEnds = 5f;
    public const int Orchards = 3, TrackLeast = 8;

    readonly FreshCity city;
    readonly LivingLand living;
    readonly LandLife life;
    readonly LandField land;
    readonly Grows[] grows;
    readonly float[] left, grazed;
    readonly List<LivingStood> stood;
    readonly List<GrownTrack> tracks = new();
    readonly LandField walk;
    readonly List<Vector2> orchards = new();

    LivingChanged(FreshCity city)
    {
        this.city = city;
        living = city.read.living.living;
        life = living.life;
        land = living.Land;
        grows = (Grows[])living.grows.Clone();
        left = new float[grows.Length];
        System.Array.Fill(left, 1f);
        grazed = LivingTold.Grazed(living);
        stood = LivingTold.Trees(living);
        stood.RemoveAll(s => !s.old && !Free(s.at, 0.5f));
        if (life.RoundTheOld is { } ring) stood.RemoveAll(s => s.kind == ring.kind && (OnAStreet(s.at, s.stem + 0.4f) || InAHouse(s.at, 0.8f)));
        walk = FromTheDoors();
        Cut();
        Stumps();
        Tracks();
        Hedges();
        for (int k = 0; k < Orchards && life.Orchard != null; k++) Orchard();
    }

    public static GrownLand Of(FreshCity city) => city.read.living.Any ? new LivingChanged(city).Told() : null;

    GrownLand Told()
    {
        var to = new GrownLand(land, living.Seed, grows, left, grazed);
        to.stood.AddRange(stood);
        to.tracks.AddRange(tracks);
        return to;
    }

    LandField FromTheDoors()
    {
        var starts = new List<(int, float)>();
        foreach (var p in city.Plan.plots) starts.Add((land.CellOf(p.at), 0f));
        return land.Walked(starts, (a, b, step) => land.v[b] <= 0.4f ? float.MaxValue : step + Mathf.Abs(land.v[b] - land.v[a]) * UphillMinds, null, Reach);
    }

    static float S(float from, float to, float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - from) / (to - from)));

    void Cut()
    {
        for (int c = 0; c < grows.Length; c++)
        {
            float far = walk.v[c];
            if (far > Reach) continue;
            left[c] = Left(living.grows[c], far, living.read.slope.v[c]);
            grazed[c] = Mathf.Max(grazed[c], FlocksCrop * (1f - S(FlocksTo * 0.4f, FlocksTo, far)));
            if (living.grows[c] is Grows.Wood or Grows.Scrub && far < Bare) (grows[c], left[c]) = (Grows.Meadow, 1f);
        }
    }

    static float Left(Grows grows, float far, float slope)
    {
        float wood = far < Thin ? ThinShare * S(Bare, Thin, far) : Mathf.Lerp(ThinShare, 1f, S(Thin, Whole, far));
        float share = grows switch { Grows.Wood => wood, Grows.Scrub => S(FuelFrom, FuelTo, far), Grows.Reed => Mathf.Lerp(ThatchLeft, 1f, S(ThatchTo * 0.4f, ThatchTo, far)), _ => 1f };
        return slope > Bank && far > Bare ? Mathf.Max(share, BankKeeps) : share;
    }

    float U(Vector2 at, int salt) => Seeded.Unit(living.Seed, Mathf.RoundToInt(at.x * 8f), Mathf.RoundToInt(at.y * 8f), salt);

    public bool Free(Vector2 p, float room)
    {
        if (land[p] < 1.2f || living.read.toStream[p] < 2.5f || living.read.living.OnRoots(p, room) || living.At(p) == Grows.Bed) return false;
        if (InAHouse(p, room + OffAHouse)) return false;
        foreach (var a in city.Plan.areas)
            if (a.Off(p) < room + 1f && (a.at - p).magnitude < Mathf.Max(a.radius, a.width + a.depth) + room + 1f) return false;
        return !OnAStreet(p, room + OffTheStreet);
    }

    bool InAHouse(Vector2 p, float off)
    {
        foreach (var h in city.Plan.plots)
            if ((h.at - p).sqrMagnitude < 900f && new SquareOblong(h.at, h.front, h.width, h.depth).Off(p) < off) return true;
        return false;
    }

    bool OnAStreet(Vector2 p, float off)
    {
        foreach (var s in city.Plan.streets)
            if (s.way.Near(p) && s.way.Nearest(p, out _) < s.way.halfWidth + off) return true;
        return false;
    }

    void Stumps()
    {
        if (life.Stump is not { } stump) return;
        int n = Mathf.CeilToInt(land.wide * land.cell / StumpEvery);
        for (int k = 0; k < n * n; k++)
        {
            var at = land.from + new Vector2(k % n, k / n) * StumpEvery;
            at += new Vector2(U(at, 1831) - 0.5f, U(at, 1832) - 0.5f) * StumpEvery * 0.9f;
            if (!land.Holds(at) || living.At(at) != Grows.Wood) continue;
            float far = walk[at], cut = 1f - left[land.CellOf(at)];
            if (far < StumpFrom || far > StumpTo || U(at, 1833) > cut * StumpShare || !Free(at, 0.6f)) continue;
            float size = Mathf.Lerp(stump.small, stump.large, U(at, 1834));
            stood.Add(new LivingStood { kind = stump.kind, shape = (byte)(U(at, 1835) * stump.shapes), at = at, size = size, high = size, turn = U(at, 1836) * 360f, stem = stump.stem, sunk = size * stump.sunk });
        }
    }

    void Hedges()
    {
        fields.AddRange(city.districts.FieldsRound(city.Plan, living.Seed));
        hedge = life.Hedge;
        if (hedge == null) return;
        foreach (var f in fields)
            for (float y = -f.radius * 1.35f; y <= f.radius * 1.35f; y += HedgeStep)
                for (float x = -f.radius * 1.35f; x <= f.radius * 1.35f; x += HedgeStep) Hedge(f, f.at + new Vector2(x, y));
    }

    PeoplePlant hedge;
    readonly List<FieldPatch> fields = new();
    readonly Dictionary<(int, int), Vector2> hedged = new();

    void Hedge(FieldPatch f, Vector2 p)
    {
        if (!f.Plot(p, out _, out bool edge) || !edge || fields.Exists(o => o.radius < f.radius && o.Inside(p)) || tracks.Exists(t => t.line.Exists(q => (q - p).sqrMagnitude < 6f)) || living.read.slope[p] > FieldPatch.SteepestField) return;
        var bin = (Mathf.FloorToInt(p.x / HedgeEvery), Mathf.FloorToInt(p.y / HedgeEvery));
        for (int k = 0; k < 9; k++)
            if (hedged.TryGetValue((bin.Item1 + k % 3 - 1, bin.Item2 + k / 3 - 1), out var near) && (near - p).sqrMagnitude < HedgeEvery * HedgeEvery) return;
        if (GrownLand.Drift(living.Seed + 5, p, 9f) < HedgeGap + 0.12f || !Free(p, 0.6f) || walk[p] < OffAHouse) return;
        hedged[bin] = p;
        float size = Mathf.Lerp(hedge.small, hedge.large, U(p, 1841));
        stood.Add(new LivingStood { kind = hedge.kind, shape = (byte)(U(p, 1842) * hedge.shapes), at = p, size = size, high = size, turn = U(p, 1843) * 360f, stem = hedge.stem, sunk = size * hedge.sunk });
    }

    void Orchard()
    {
        float best = 0f;
        Vector2 at = default, along = Vector2.right;
        for (int c = 0; c < land.v.Length; c += 3)
        {
            if (walk.v[c] < OrchardFrom || walk.v[c] > OrchardTo || living.soil.v[c] < OrchardSoil) continue;
            var p = land.At(c);
            if (orchards.Exists(o => (o - p).magnitude < OrchardsApart)) continue;
            var up = living.read.smooth.Uphill(p, 12f);
            var way = up.magnitude > 0.02f ? new Vector2(up.y, -up.x).normalized : Vector2.right;
            float worth = living.soil.v[c] + living.sun.v[c] + living.read.shelter.v[c] * 0.5f - living.salt.v[c] - walk.v[c] * 0.002f;
            if (worth <= best || !Holds(p, way)) continue;
            (best, at, along) = (worth, p, way);
        }
        if (best <= 0f) return;
        orchards.Add(at);
        Planted(at, along);
    }

    static Vector2 On(Vector2 at, Vector2 along, float x, float y) => at + along * x + new Vector2(-along.y, along.x) * y;

    bool Holds(Vector2 at, Vector2 along)
    {
        for (float x = -OrchardLong * 0.5f; x <= OrchardLong * 0.5f; x += OrchardLong * 0.25f)
            for (float y = -OrchardWide * 0.5f; y <= OrchardWide * 0.5f; y += OrchardWide * 0.25f)
            {
                var p = On(at, along, x, y);
                if (!land.Holds(p) || living.read.slope[p] > OrchardSlope || living.At(p) is not (Grows.Meadow or Grows.Scrub or Grows.Wood) || !living.read.Dry(p) || fields.Exists(f => f.Inside(p)) || tracks.Exists(t => t.line.Exists(q => (q - p).sqrMagnitude < 12f)) || !Free(p, 1.5f)) return false;
            }
        return true;
    }

    void Planted(Vector2 at, Vector2 along)
    {
        stood.RemoveAll(s => life.Stump is { } cut && s.kind == cut.kind && Mathf.Abs(Vector2.Dot(s.at - at, along)) < OrchardLong * 0.5f + 4f && (s.at - at).magnitude < OrchardLong);
        var tree = life.Orchard;
        int row = 0;
        for (float y = -OrchardWide * 0.5f; y <= OrchardWide * 0.5f; y += tree.rows, row++)
            for (float x = -OrchardLong * 0.5f + (row % 2) * tree.apart * 0.5f; x <= OrchardLong * 0.5f; x += tree.apart)
            {
                var p = On(at, along, x, y);
                p += new Vector2(U(p, 1851) - 0.5f, U(p, 1852) - 0.5f) * 1.3f;
                if (U(p, 1853) < OrchardGap) continue;
                float size = Mathf.Lerp(tree.small, tree.large, U(p, 1854));
                stood.Add(new LivingStood { kind = tree.kind, shape = (byte)(U(p, 1855) * tree.shapes), at = p, size = size, high = size * tree.high, turn = U(p, 1856) * 360f, stem = tree.stem, crown = tree.crown * size, sunk = tree.sunk });
            }
        for (float x = -OrchardLong * 0.5f - 4f; x <= OrchardLong * 0.5f + 4f; x += land.cell)
            for (float y = -OrchardWide * 0.5f - 4f; y <= OrchardWide * 0.5f + 4f; y += land.cell)
            {
                int c = land.CellOf(On(at, along, x, y));
                (grows[c], left[c], grazed[c]) = (Grows.Meadow, 1f, 1f);
            }
    }

    void Tracks()
    {
        foreach (var t in LivingTold.Tracks(living))
        {
            var part = new GrownTrack { half = t.half };
            foreach (var p in FreshLines.Even(t.line, 3f))
            {
                if (Free(p, t.half + 0.4f) || living.read.toStream[p] < 2.5f && walk[p] > TrackEnds) part.line.Add(p);
                else part = Ended(part);
            }
            Ended(part);
        }
    }

    GrownTrack Ended(GrownTrack part)
    {
        if (part.line.Count > TrackLeast) tracks.Add(part);
        return new GrownTrack { half = part.half };
    }
}
