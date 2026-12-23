using System.Collections.Generic;
using UnityEngine;

// Where the beach and strand's new plants stand (F60, docs/design/studies/island-flora/ B5 to B8), as numbers from the island's plan, its ground, its layers and its seed alone: the naupaka's hedge just above where the grass meets the sand all round every beach (lower and wider where the weather dries it), a few tree heliotropes on the beach top and the rocky points, tropical almonds behind the hedge and beach mahoganies at the top of the sand leaning out over it, every one clear of the village, its way to the dock, the hill path, the palms, the wrack and each other. The morning glory has no planner of its own: the beach's vines are drawn as it.
public static class ShoreFlora
{
    public const float HedgeCell = 1.5f, TreeCell = 5f, UprightFrom = 0.78f, HedgeGreenLow = 0.4f, HedgeGreenHigh = 0.97f, HedgeRise = 2.6f;
    public const float TreeFrom = 0.3f, TreeTo = 4.5f, HedgeFrom = 0.15f;
    public const float ClearOfStem = 1f, TreeClearOfStem = 3f, ClearOfWrack = 0.6f, VillageClear = 1.6f, DockClear = 10f;
    public const float HedgeKept = 0.97f, HedgeOverlap = 0.4f;
    public const int Most = 3000, MostHeliotropes = 14, MostAlmonds = 8, MostMahoganies = 10;

    public static List<FloraPiece> Build(IslandPlan plan, float[] heights, int n, float step, GroundLayers.Map layers, List<PalmPlan.Standing> palms, List<BeachPlants.Piece> beach, List<Vector2> stems)
    {
        var pieces = new List<FloraPiece>();
        if (plan.tall != null || (plan.radius <= 0f && plan.kind != IslandKind.Atoll)) return pieces;
        var laid = new Laying(plan, heights, n, step);
        float half = laid.half;
        float Ground(Vector2 l) => laid.Ground(l);
        Vector3 Normal(Vector2 l) => laid.Normal(l);
        palms = laid.FromPlan(palms);
        stems = laid.FromPlan(stems);
        beach = laid.FromPlan(beach);
        var near = new Dictionary<long, List<int>>();
        var wrack = new WithinReach<BeachPlants.Piece>();
        if (beach != null)
            foreach (var b in beach)
                if (BeachPlants.IsWrack(b.kind)) wrack.Add(b.Local, WrackClear(b), b);
        var stemsNear = WithinReach.Of(stems, TreeClearOfStem);
        var counts = new int[3];
        var candidates = new List<(float key, FloraPiece piece)>();
        int cells = Mathf.FloorToInt(half * 2f / TreeCell);
        var treeCells = laid.CellsBetween(cells, TreeCell, LandLook.HighWaterLowest + TreeFrom, LandLook.HighWaterHighest + TreeTo);
        var trees = new (float key, FloraPiece piece)?[treeCells.Count];
        GridRows.Each(treeCells.Count, k =>
        {
            int cx = treeCells[k].x, cz = treeCells[k].z, index = treeCells[k].index;
            var local = new Vector2(-half + (cx + 0.5f + (U(plan, index, 1) - 0.5f) * 0.8f) * TreeCell, -half + (cz + 0.5f + (U(plan, index, 2) - 0.5f) * 0.8f) * TreeCell);
            float h = Ground(local);
            if (LandLook.SurelyOutside(h, TreeFrom, TreeTo)) return;
            var normal = Normal(local);
            if (normal.y < UprightFrom) return;
            if (!ChooseTree(laid, local, h, normal, U(plan, index, 3), out var kind)) return;
            var piece = MakeTree(plan, index, kind, local, h, normal);
            if (!Clear(plan, laid.anchor, piece, stemsNear, palms, wrack)) return;
            trees[k] = (U(plan, index, 9) - (laid.Kept(local) ? 1f : 0f), piece);
        });
        foreach (var t in trees) if (t.HasValue) candidates.Add(t.Value);
        candidates.Sort((a, b) => a.key.CompareTo(b.key));
        foreach (var (_, piece) in candidates)
        {
            int slot = piece.kind == FloraKind.TreeHeliotrope ? 0 : piece.kind == FloraKind.TropicalAlmond ? 1 : 2;
            int most = Laying.Most(plan, slot == 0 ? MostHeliotropes : slot == 1 ? MostAlmonds : MostMahoganies);
            if (counts[slot] >= most) continue;
            if (!Apart(pieces, near, piece)) continue;
            Keep(pieces, near, piece);
            counts[slot]++;
        }
        cells = Mathf.FloorToInt(half * 2f / HedgeCell);
        int mostHedge = Laying.Most(plan, Most);
        var hedgeCells = laid.CellsBetween(cells, HedgeCell, LandLook.HighWaterLowest + HedgeFrom, LandLook.HighWaterHighest + HedgeRise);
        var hedges = new FloraPiece?[hedgeCells.Count];
        GridRows.Each(hedgeCells.Count, k =>
        {
            int cx = hedgeCells[k].x, cz = hedgeCells[k].z, index = hedgeCells[k].index;
            var local = new Vector2(-half + (cx + 0.5f + (U(plan, index, 11) - 0.5f) * 0.9f) * HedgeCell, -half + (cz + 0.5f + (U(plan, index, 12) - 0.5f) * 0.9f) * HedgeCell);
            float h = Ground(local);
            if (LandLook.SurelyOutside(h, HedgeFrom, HedgeRise)) return;
            var normal = Normal(local);
            if (normal.y < UprightFrom) return;
            if (!InTheHedge(laid, local, h, normal.y, U(plan, index, 13))) return;
            var l = laid.Layers(layers, local);
            var piece = MakeHedge(plan, index, local, h, l.dry);
            if (!FitsTheHedge(piece, Ground)) return;
            if (!Clear(plan, laid.anchor, piece, stemsNear, palms, wrack)) return;
            hedges[k] = piece;
        });
        foreach (var hedge in hedges)
        {
            if (pieces.Count >= mostHedge) break;
            if (!hedge.HasValue) continue;
            if (!Apart(pieces, near, hedge.Value)) continue;
            Keep(pieces, near, hedge.Value);
        }
        if (laid.moved)
            for (int k = 0; k < pieces.Count; k++)
            {
                var p = pieces[k];
                p.at = laid.ToPlan(p.at);
                pieces[k] = p;
            }
        return pieces;
    }

    public static bool IsTree(FloraKind k) => k == FloraKind.TreeHeliotrope || k == FloraKind.TropicalAlmond || k == FloraKind.BeachMahogany;

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 43 + salt * 1733, 2300000 + index);

    public static bool InTheHedgeBand(Vector2 local, float h, float upright)
    {
        float water = LandLook.HighWaterAt(local);
        if (h < water + HedgeFrom || h > water + HedgeRise) return false;
        float green = LandLook.GreenAt(local, h, upright);
        return green >= HedgeGreenLow && green <= HedgeGreenHigh;
    }

    static bool InTheHedge(Laying laid, Vector2 local, float h, float upright, float roll)
    {
        if (!InTheHedgeBand(local, h, upright)) return false;
        var world = laid.World(local);
        float gaps = Mathf.Clamp01(IslandPlan.Noise(world * 0.03f + new Vector2(311f, 89f)) * 0.8f + 0.95f);
        return roll < HedgeKept * gaps;
    }

    static bool ChooseTree(Laying laid, Vector2 local, float h, Vector3 normal, float roll, out FloraKind kind)
    {
        kind = FloraKind.TreeHeliotrope;
        float water = LandLook.HighWaterAt(local);
        float green = LandLook.GreenAt(local, h, normal.y);
        float bare = LandLook.BareAt(local, h, normal.y);
        var world = laid.World(local);
        float pick = IslandPlan.Noise(world * 0.05f + new Vector2(613f, 271f)) + 0.5f;
        if (h >= water + TreeFrom && h < water + 2.2f && (green >= 0.3f && green <= 0.9f || bare > 0.35f))
        {
            if (pick < 0.6f || bare > 0.35f)
            {
                kind = FloraKind.TreeHeliotrope;
                return roll < 0.45f;
            }
            kind = FloraKind.BeachMahogany;
            return roll < 0.6f;
        }
        if (h >= water + 2.2f && h < water + TreeTo && green > 0.7f)
        {
            kind = FloraKind.TropicalAlmond;
            return roll < 0.08f;
        }
        return false;
    }

    static FloraPiece MakeTree(IslandPlan plan, int index, FloraKind kind, Vector2 local, float h, Vector3 normal)
    {
        float a = U(plan, index, 4), b = U(plan, index, 5), c = U(plan, index, 6), d = U(plan, index, 7);
        var downhill = new Vector2(normal.x, normal.z);
        float down = downhill.sqrMagnitude > 1e-6f ? Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg : d * 360f;
        float high, spread, trunk, turn = d * 360f;
        switch (kind)
        {
            case FloraKind.TreeHeliotrope:
                high = Mathf.Lerp(3f, 6f, a);
                spread = 1.5f;
                trunk = 0.12f + 0.03f * high / 6f;
                break;
            case FloraKind.TropicalAlmond:
                high = Mathf.Lerp(10f, 16f, a);
                spread = 1.1f;
                trunk = 0.25f + 0.1f * a;
                break;
            default:
                high = Mathf.Lerp(8f, 14f, a);
                spread = 1.2f;
                trunk = 0.2f + 0.08f * a;
                turn = down + (d - 0.5f) * 40f;
                break;
        }
        float wide = high * spread * Mathf.Lerp(0.85f, 1.15f, b);
        var size = new Vector3(wide, high, wide * Mathf.Lerp(0.9f, 1.1f, c));
        return new FloraPiece { kind = kind, at = new Vector3(local.x, h, local.y), size = size, turn = Mathf.Repeat(turn, 360f), trunk = trunk, shape = Mathf.Min((int)(U(plan, index, 8) * ShoreShapes.ShapesOf(kind)), ShoreShapes.ShapesOf(kind) - 1) };
    }

    static FloraPiece MakeHedge(IslandPlan plan, int index, Vector2 local, float h, float dry)
    {
        float a = U(plan, index, 14), b = U(plan, index, 15), c = U(plan, index, 16), d = U(plan, index, 17);
        float high = Mathf.Lerp(1f, 3f, a * a) * Mathf.Lerp(1f, 0.55f, dry);
        high = Mathf.Max(1f, high);
        float wide = Mathf.Lerp(1.6f, 3.6f, b) * Mathf.Lerp(1f, 1.3f, dry);
        var size = new Vector3(wide, high, wide * Mathf.Lerp(0.8f, 1.2f, c));
        return new FloraPiece { kind = FloraKind.Naupaka, at = new Vector3(local.x, h, local.y), size = size, turn = Mathf.Repeat(d * 360f, 360f), trunk = 0f, shape = high < 1.6f ? 1 : 0 };
    }

    static bool FitsTheHedge(FloraPiece p, System.Func<Vector2, float> ground)
    {
        float low = float.MaxValue, high = float.MinValue;
        foreach (var q in Footprint(p))
        {
            float g = ground(q);
            low = Mathf.Min(low, g);
            high = Mathf.Max(high, g);
        }
        return low > LandLook.HighWaterAt(p.Local) - 0.1f && high - low < 0.9f;
    }

    public static List<Vector2> Footprint(FloraPiece p)
    {
        var at = p.Local;
        if (IsTree(p.kind)) return new List<Vector2> { at };
        var way = new Vector2(Mathf.Sin(p.turn * Mathf.Deg2Rad), Mathf.Cos(p.turn * Mathf.Deg2Rad));
        var across = new Vector2(way.y, -way.x);
        float along = p.size.z * 0.45f, side = p.size.x * 0.45f;
        return new List<Vector2> { at, at + way * along, at - way * along, at + across * side, at - across * side };
    }

    static float WrackClear(BeachPlants.Piece w) => ClearOfWrack + 0.45f * Mathf.Max(w.size.x, w.size.z);

    static bool Clear(IslandPlan plan, Vector2 origin, FloraPiece p, WithinReach<Vector2> stems, List<PalmPlan.Standing> palms, WithinReach<BeachPlants.Piece> wrack)
    {
        bool tree = IsTree(p.kind);
        float stemClear = tree ? TreeClearOfStem : ClearOfStem;
        foreach (var q in Footprint(p))
        {
            var world = origin + q;
            if (plan.bare != null && plan.bare(q) || plan.built != null && plan.built.Kept(q)) return false;
            if (plan.villageRound > 0f)
            {
                var v = world - plan.village;
                if (v.magnitude < plan.villageRound * VillageClear + (tree ? p.Reach * 0.5f : 0f)) return false;
                float along = Vector2.Dot(v, plan.villageWay);
                float toDock = Vector2.Dot(plan.dockFrom - plan.village, plan.villageWay) + 12f;
                if (along > 0f && along < toDock && (v - plan.villageWay * along).magnitude < DockClear + (tree ? p.Reach * 0.4f : 0f)) return false;
                if (IslandPlan.VillageStandsOn != null && IslandPlan.VillageStandsOn(plan, world)) return false;
            }
            if (plan.path != null && (plan.path.From(world) < HillPath.Worn + 0.8f + (tree ? 1f : 0f) || (world - plan.path.Top).magnitude < HillPath.Pad * 1.6f)) return false;
            foreach (var s in stems.At(q))
                if ((s - q).sqrMagnitude < stemClear * stemClear) return false;
            foreach (var w in wrack.At(q))
                if ((w.Local - q).magnitude < WrackClear(w)) return false;
        }
        if (tree && palms != null)
            foreach (var pa in palms)
            {
                if ((pa.foot - p.Local).magnitude < TreeClearOfStem + pa.footReach) return false;
                if ((pa.crown - p.Local).magnitude < 0.35f * (pa.crownReach + p.Reach)) return false;
            }
        return true;
    }

    const float BucketSize = 8f;

    static long Bucket(int x, int z) => ((long)x << 32) ^ (uint)z;

    static bool TooNear(FloraPiece o, FloraPiece p)
    {
        float d = (o.Local - p.Local).magnitude;
        bool ot = IsTree(o.kind), pt = IsTree(p.kind);
        if (ot && pt) return d < 0.6f * (o.Reach + p.Reach);
        if (ot) return d < o.trunk + 0.6f * p.Reach + 0.3f;
        if (pt) return d < p.trunk + 0.6f * o.Reach + 0.3f;
        return d < HedgeOverlap * (o.Reach + p.Reach);
    }

    static bool Apart(List<FloraPiece> pieces, Dictionary<long, List<int>> near, FloraPiece p)
    {
        int bx = Mathf.FloorToInt(p.at.x / BucketSize), bz = Mathf.FloorToInt(p.at.z / BucketSize);
        for (int z = bz - 2; z <= bz + 2; z++)
            for (int x = bx - 2; x <= bx + 2; x++)
            {
                if (!near.TryGetValue(Bucket(x, z), out var list)) continue;
                foreach (int k in list)
                    if (TooNear(pieces[k], p)) return false;
            }
        return true;
    }

    static void Keep(List<FloraPiece> pieces, Dictionary<long, List<int>> near, FloraPiece p)
    {
        long key = Bucket(Mathf.FloorToInt(p.at.x / BucketSize), Mathf.FloorToInt(p.at.z / BucketSize));
        if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
        list.Add(pieces.Count);
        pieces.Add(p);
    }
}
