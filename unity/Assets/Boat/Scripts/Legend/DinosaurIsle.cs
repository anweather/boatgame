using System.Collections.Generic;
using UnityEngine;

// The island of dinosaurs as it stands in play (K44): settled on a worker while the island is made, from its shape and its rocks: the herds' streets and what must be left clear along them, then, the wood once planted, what the herds have done to it (every giant tree about a stand stripped to where they can reach, a tree set before each place they browse from, some leaning and some pushed over beside the streets), and the pack's own ground between the trunks. It is the wood's own animal (IWildWood).
public sealed class DinosaurIsle : IWildWood
{
    public const float StrippedRound = 62f, TailHalf = 4.2f, NeckHalf = 4f, LairRound = 5f, PackCell = 2.5f, PackGirth = 1.35f, LeansWithin = 14f, WallowRound = 8f, StreetWorn = 2.3f, StreetWear = 0.92f;
    public const float NestClear = 2.8f, CampClear = 4.4f, CampRound = 60f, CampFarthest = 300f;
    public const float WoodRound = 56f, WoodApart = 7.2f, OpenFar = 135f, SeenFrom = 800f, EyeAtSea = 3.4f;
    public const int Leaning = 7, Felled = 6, WoodTries = 64;

    public static PaceSettings Pace = PaceSettings.Default;
    public static float HourShift;

    public readonly int worldSeed, key;
    public readonly IslandShape shape;
    public readonly DinosaurRange range;
    public readonly LongNecks herds;
    public RaptorPack pack;
    public Vector2 nest;
    public Vector2? camp;
    public System.Func<Vector2, float> height;
    public readonly List<Vector3> trunks = new();
    readonly List<Vector3> rocks = new();
    readonly System.Func<Vector2, bool> gone;

    public DinosaurIsle(int worldSeed, int key, Vector2 centre, IslandShape shape, List<Vector3> solids, System.Func<Vector2, bool> gone = null)
    {
        this.gone = gone;
        this.worldSeed = worldSeed;
        this.key = key;
        this.shape = shape;
        height = shape.Height;
        foreach (var s in solids)
            if (s.z >= 0.6f) rocks.Add(s);
        var s0 = LegendSettings.Default;
        var wide = LegendGround.Of(shape, DinosaurRange.LongNeckCell, s0.longNeckSteepest, rocks, 1.5f, gone);
        var landings = new List<Vector2>();
        foreach (var l in IslandCheck.Landings(shape)) landings.Add(l.shore);
        range = new DinosaurRange(worldSeed, key, centre, wide, null, landings, ShipAccess.Best(shape)?.at, Pace, HourShift, s0);
        herds = new LongNecks(range);
    }

    public static IWildWood Settle(int worldSeed, Vector2 centre, IslandShape shape, List<Vector3> solids, System.Func<Vector2, bool> gone) => new DinosaurIsle(worldSeed, shape.recipe.seed, centre, shape, solids, gone);

    PlantedIsland wood;
    int ownWays;

    public float OnAWay(Vector2 p)
    {
        float best = 99f;
        for (int k = 0; wood != null && k < ownWays; k++)
        {
            var l = wood.lines[k];
            var ab = l.b - l.a;
            best = Mathf.Min(best, (l.a + ab * Mathf.Clamp01(Vector2.Dot(p - l.a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)) - p).magnitude - l.half);
        }
        return best;
    }

    public void Clear(PlantedIsland planted)
    {
        if (planted.streets.Count > 0) return;
        wood = planted;
        ownWays = planted.lines.Count;
        for (int h = 0; h < herds.Herds; h++)
        {
            var ways = herds.Ways(h);
            foreach (var way in ways.ways) Street(planted, way, HerdWays.StreetHalf, StreetWorn);
            for (int k = 0; k < ways.places.Count; k++)
                foreach (var spot in ways.places[k].spots)
                {
                    foreach (var line in spot.Lines) Street(planted, line, HerdWays.StreetHalf, StreetWorn * 0.7f);
                    planted.Add(spot.at - spot.facing * HerdWays.TailReach, spot.at + spot.facing * 9f, TailHalf);
                }
            planted.rounds.Add(new PlantedIsland.Round { at = ways.places[0].at, reach = ways.stream ? 5f : WallowRound });
        }
    }

    static void Street(PlantedIsland planted, List<Vector2> line, float half, float worn)
    {
        for (int k = 1; k < line.Count; k++) planted.Add(line[k - 1], line[k], half);
        if (line.Count > 1) planted.streets.Add(new PlantedIsland.Street { line = line, half = worn, wear = StreetWear });
    }

    float U(int k, int salt) => Seeded.Unit(range.Mix(300 + salt), key, k);

    public void Grown(List<PlantedPiece> pieces, System.Func<Vector2, float> height)
    {
        this.height = height;
        var before = new List<(Vector2 from, Vector2 tree)>();
        var stands = new List<Vector2>();
        for (int h = 0; h < herds.Herds; h++)
            for (int k = 1; k < herds.Ways(h).places.Count; k++)
            {
                stands.Add(herds.Ways(h).places[k].at);
                foreach (var spot in herds.Ways(h).places[k].spots)
                    if (spot.tree.HasValue) before.Add((spot.at, spot.tree.Value));
            }
        pieces.RemoveAll(p => p.kind is IslandPlant.ButtressTree or IslandPlant.TreeFern && InAWay(p, before));
        var beside = new List<int>();
        for (int k = 0; k < pieces.Count; k++)
        {
            var p = pieces[k];
            if (p.kind != IslandPlant.ButtressTree) continue;
            float near = float.MaxValue;
            foreach (var s in stands) near = Mathf.Min(near, (s - p.Local).magnitude);
            if (near > StrippedRound * (0.8f + 0.4f * U(k, 1))) continue;
            p.kind = IslandPlant.BrowsedTree;
            p.high = p.size = Mathf.Lerp(0.72f, 1f, U(k, 2));
            p.stem = 0.85f * p.size;
            pieces[k] = p;
            if (herds.OffTheStreets(p.Local) < LeansWithin) beside.Add(k);
        }
        beside.Sort((a, b) => U(a, 3).CompareTo(U(b, 3)));
        for (int k = 0; k < Mathf.Min(beside.Count, Leaning + Felled); k++) pieces[beside[k]] = Pushed(pieces[beside[k]], k < Felled, beside[k]);
        foreach (var s in stands) Wooded(pieces, s, before);
        for (int h = 0; h < herds.Herds; h++)
            for (int k = 1; k < herds.Ways(h).places.Count; k++)
                if (range.SeenFromTheSea(herds.Ways(h).places[k].cell)) Opened(pieces, herds.Ways(h).places[k].at);
        int nth = 0;
        foreach (var (_, tree) in before)
        {
            if (range.wide.Gone(tree)) continue;
            float size = 0.97f + 0.07f * U(nth, 5);
            pieces.Add(new PlantedPiece { kind = IslandPlant.BrowsedTree, shape = (byte)(U(nth, 6) * 2.99f), at = new Vector3(tree.x, height(tree) - 0.25f, tree.y), size = size, high = size, turn = U(nth, 7) * 360f, stem = 0.85f * size, up = Vector3.up });
            nth++;
        }
        foreach (var p in pieces)
            if (p.stem > 0.3f) trunks.Add(new Vector3(p.at.x, p.at.z, p.stem));
        var solid = new List<Vector3>(rocks);
        solid.AddRange(trunks);
        range.narrow = LegendGround.Of(shape, PackCell, range.settings.packSteepest, solid, PackGirth, gone);
        pack = new RaptorPack(range, herds, OnAWay);
        nest = pack.lair;
        pack.fire = camp = CampAt();
        pieces.RemoveAll(p => (p.Local - nest).magnitude < NestClear || camp.HasValue && (p.Local - camp.Value).magnitude < CampClear);
        trunks.RemoveAll(t => (new Vector2(t.x, t.y) - nest).magnitude < NestClear || camp.HasValue && (new Vector2(t.x, t.y) - camp.Value).magnitude < CampClear);
    }

    void Wooded(List<PlantedPiece> pieces, Vector2 stand, List<(Vector2 from, Vector2 tree)> before)
    {
        var near = new List<Vector2>();
        foreach (var p in pieces)
            if (p.stem > 0.3f && (p.Local - stand).magnitude < WoodRound + WoodApart) near.Add(p.Local);
        int salt = Mathf.RoundToInt(stand.x) * 131 + Mathf.RoundToInt(stand.y);
        for (int k = 0; k < WoodTries; k++)
        {
            float a = k * 2.39996f, r = 13f + (WoodRound - 13f) * Mathf.Sqrt((k + U(salt + k, 11)) / WoodTries);
            var at = stand + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r + new Vector2(U(salt + k, 12) - 0.5f, U(salt + k, 13) - 0.5f) * 5f;
            float h = height(at);
            if (h < 1.6f || range.wide.Gone(at) || range.wide.SlopeAt(at, 3f) > 0.62f || range.wide.fresh(at) || range.wide.InASolid(at, 1.6f) || !range.OffTheLandings(at, 45f) || herds.OffTheStreets(at) < HerdWays.StreetHalf + 1.5f) continue;
            float size = Mathf.Lerp(0.74f, 1.02f, U(salt + k, 14));
            var piece = new PlantedPiece { kind = IslandPlant.BrowsedTree, shape = (byte)(U(salt + k, 15) * 2.99f), at = new Vector3(at.x, h - 0.25f, at.y), size = size, high = size, turn = U(salt + k, 16) * 360f, stem = 0.85f * size, up = Vector3.up };
            bool clear = !InAWay(piece, before) && !UnderATail(at);
            foreach (var n in near) clear &= (n - at).magnitude > WoodApart;
            if (!clear) continue;
            near.Add(at);
            pieces.Add(piece);
        }
    }

    public Vector2 FromTheSea(Vector2 stand)
    {
        var way = Vector2.up;
        float best = float.MinValue, here = height(stand);
        for (int k = 0; k < 48; k++)
        {
            var on = new Vector2(Mathf.Cos(k * Mathf.PI / 24f), Mathf.Sin(k * Mathf.PI / 24f));
            float over = 60f;
            for (float d = 20f; d < SeenFrom; d += 8f)
            {
                float line = Mathf.Lerp(here + 20f, EyeAtSea, d / SeenFrom);
                over = Mathf.Min(over, line - height(stand + on * d) - (d > OpenFar && height(stand + on * d) > 2f ? 15f : 0f));
                if (d < 420f) over = Mathf.Min(over, 25f + here + 20f + (here + 20f - EyeAtSea) * d / SeenFrom - height(stand - on * d));
            }
            if (height(stand + on * SeenFrom) > -2f) over -= 200f;
            if (over <= best) continue;
            best = over;
            way = on;
        }
        return way;
    }

    void Opened(List<PlantedPiece> pieces, Vector2 stand)
    {
        var way = FromTheSea(stand);
        for (int k = 0; k < pieces.Count; k++)
        {
            var p = pieces[k];
            if (p.kind is not (IslandPlant.ButtressTree or IslandPlant.BrowsedTree) || p.up.y < 0.97f || p.shape > 2 && p.kind == IslandPlant.BrowsedTree) continue;
            var off = p.Local - stand;
            float along = Vector2.Dot(off, way), aside = Mathf.Abs(off.x * way.y - off.y * way.x);
            if (along < -6f || along > OpenFar || aside > 26f + 0.2f * Mathf.Max(0f, along) || U(k, 21) < 0.08f) continue;
            p.kind = IslandPlant.BrowsedTree;
            p.shape = (byte)(U(k, 22) < 0.5f ? 3 : 4);
            p.high = Mathf.Lerp(0.55f, 1.12f, U(k, 23));
            p.size = Mathf.Lerp(0.72f, 0.95f, U(k, 24));
            p.stem = 0.75f * p.size;
            pieces[k] = p;
        }
    }

    bool UnderATail(Vector2 at)
    {
        for (int h = 0; h < herds.Herds; h++)
            foreach (var place in herds.Ways(h).places)
                foreach (var spot in place.spots)
                    if (HerdWays.Off(new List<Vector2> { spot.at - spot.facing * HerdWays.TailReach, spot.at + spot.facing * 9f }, at) < TailHalf + 1.4f) return true;
        return false;
    }

    Vector2? CampAt()
    {
        for (float round = CampRound; round <= CampFarthest; round += CampRound)
            if (CampWithin(round) is Vector2 found) return found;
        return null;
    }

    Vector2? CampWithin(float round)
    {
        Vector2? best = null;
        float least = float.MaxValue;
        var from = range.anchor ?? Vector2.zero;
        foreach (var l in range.landings)
            for (float x = 4f - round; x <= round - 4f; x += 4f)
                for (float y = 4f - round; y <= round - 4f; y += 4f)
                {
                    var p = l + new Vector2(x, y);
                    float h = height(p), rough = 0f;
                    if (h < 0.75f || h > 6f || (p - l).magnitude > round - 2f || range.wide.Gone(p) || OnAWay(p) < 4f) continue;
                    for (int k = 0; k < 8; k++) rough = Mathf.Max(rough, Mathf.Abs(height(p + new Vector2(Mathf.Cos(k * 0.785f), Mathf.Sin(k * 0.785f)) * 4f) - h));
                    float score = (l - from).magnitude * 0.2f + (p - l).magnitude + Mathf.Abs(h - 1.8f) * 8f + rough * 45f + (range.wide.InASolid(p, 3.5f) ? 90f : 0f);
                    foreach (var t in trunks)
                        if ((new Vector2(t.x, t.y) - p).magnitude < 8f) score += 14f;
                    if (score >= least) continue;
                    least = score;
                    best = p;
                }
        return best;
    }

    static bool InAWay(PlantedPiece p, List<(Vector2 from, Vector2 tree)> before)
    {
        bool giant = p.kind != IslandPlant.TreeFern;
        float wide = giant ? NeckHalf : NeckHalf * 0.6f;
        foreach (var (from, tree) in before)
        {
            var ab = tree - from;
            float t = Vector2.Dot(p.Local - from, ab) / ab.sqrMagnitude, off = (from + ab * Mathf.Clamp01(t) - p.Local).magnitude;
            if (off < wide || giant && (tree - p.Local).magnitude < 5.5f) return true;
        }
        return false;
    }

    PlantedPiece Pushed(PlantedPiece p, bool felled, int k)
    {
        var at = p.Local;
        Vector2 away = Vector2.up;
        float best = -1f;
        for (int turn = 0; turn < 12; turn++)
        {
            var way = new Vector2(Mathf.Cos(turn * 0.5236f), Mathf.Sin(turn * 0.5236f));
            float off = herds.OffTheStreets(at + way * 6f) - (felled ? Mathf.Abs(height(at + way * 20f) - height(at)) * 0.6f : 0f);
            if (off <= best) continue;
            best = off;
            away = way;
        }
        float lean = felled ? 0f : Mathf.Lerp(0.95f, 0.8f, U(k, 8)), run = Mathf.Sqrt(1f - lean * lean);
        if (felled)
        {
            float drop = Mathf.Clamp((height(at + away * 20f) - height(at)) / 20f, -0.6f, 0.6f);
            p.up = new Vector3(away.x, drop + 0.035f, away.y).normalized;
            p.at.y += 0.75f * p.size;
            p.stem = 0f;
        }
        else p.up = new Vector3(away.x * run, lean, away.y * run);
        return p;
    }
}
