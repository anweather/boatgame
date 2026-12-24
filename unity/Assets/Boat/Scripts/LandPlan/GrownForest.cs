using System.Collections.Generic;
using UnityEngine;

// The grown home island's forest (C159), as numbers from its plan and the world's seed (D2): broadleaf trees close on the wet side, the stream banks and the montane slopes, stunted and mossy in the cloud forest, few and low in the dry lee, bushes and ferns under them (no conifer saplings: those are the forest island's), none on today's kept ground, the strand, the gardens or a stream's bed; drawn as the forest island's trees are (ForestStand).
public static class GrownForest
{
    public const float Cell = 8f, UnderCell = 5f, KeptClear = 24f, StreamClear = 4f, Steepest = 1.1f, Lowest = 3f, OffGround = 0.6f, Sink = 0.3f;
    public const float TallShortest = 14f, TallTallest = 24f, CloudShortest = 6f, CloudTallest = 11f, LeeShortest = 7f, LeeTallest = 12f;
    public const float BushHigh = 1.4f, FernHigh = 0.8f;
    public const float VillageClear = 120f, VillageThin = 170f;
    public const int Most = 9000, MostUnder = 16000;

    public static float TreeShare(GrownZone z) => z switch
    {
        GrownZone.Lowland => 0.55f,
        GrownZone.StreamBank => 0.7f,
        GrownZone.Montane => 0.6f,
        GrownZone.CloudForest => 0.65f,
        GrownZone.DryLee => 0.08f,
        _ => 0f,
    };

    public static float UnderShare(GrownZone z) => z switch
    {
        GrownZone.Lowland => 0.35f,
        GrownZone.StreamBank => 0.5f,
        GrownZone.Montane => 0.45f,
        GrownZone.CloudForest => 0.7f,
        GrownZone.DryLee => 0.15f,
        GrownZone.Top => 0.3f,
        _ => 0f,
    };

    public sealed class Ground
    {
        public float[] heights;
        public int n;
        public float step, half;

        public float At(Vector2 local)
        {
            float x = (local.x + half) / step, y = (local.y + half) / step;
            int i = Mathf.Clamp((int)x, 0, n - 2), j = Mathf.Clamp((int)y, 0, n - 2);
            float fx = Mathf.Clamp01(x - i), fy = Mathf.Clamp01(y - j);
            float a = Mathf.Lerp(heights[j * n + i], heights[j * n + i + 1], fx), b = Mathf.Lerp(heights[(j + 1) * n + i], heights[(j + 1) * n + i + 1], fx);
            return Mathf.Lerp(a, b, fy);
        }

        public Vector2 Downhill(Vector2 local) => new Vector2(At(local - new Vector2(2f, 0f)) - At(local + new Vector2(2f, 0f)), At(local - new Vector2(0f, 2f)) - At(local + new Vector2(0f, 2f))) / 4f;
    }

    public static List<ForestTrees.Tree> Place(IslandPlan plan, float[] heights, int n, float step)
    {
        var trees = new List<ForestTrees.Tree>();
        var g = plan.Grown;
        if (g == null) return trees;
        var ground = new Ground { heights = heights, n = n, step = step, half = plan.half };
        var zones = new Zones(plan);
        var tall = Scatter(plan, ground, zones, Cell, 0, MostTreeShare, 1, (xz, zone, index) =>
        {
            if (U(plan, index, 1) >= TreeShare(zone)) return null;
            if (ClearedByTheVillage(plan, xz, index)) return null;
            float height = zone switch
            {
                GrownZone.CloudForest => Mathf.Lerp(CloudShortest, CloudTallest, U(plan, index, 2)),
                GrownZone.DryLee => Mathf.Lerp(LeeShortest, LeeTallest, U(plan, index, 2)),
                _ => Mathf.Lerp(TallShortest, TallTallest, U(plan, index, 2)),
            };
            float girth = height * Mathf.Lerp(0.09f, 0.13f, U(plan, index, 3)) * (zone == GrownZone.CloudForest ? 1.3f : 1f);
            float lean = Mathf.Lerp(1f, zone == GrownZone.CloudForest ? 14f : 6f, U(plan, index, 4));
            return Tried(plan, ground, ForestTrees.Kind.Timber, xz, height, girth, lean, index);
        });
        KeepTheFirst(tall, Most, trees);
        var under = Scatter(plan, ground, zones, UnderCell, 1, MostUnderShare, 11, (xz, zone, index) =>
        {
            if (U(plan, index, 11) >= UnderShare(zone)) return null;
            float pick = U(plan, index, 12);
            var kind = zone == GrownZone.Top || zone == GrownZone.DryLee ? ForestTrees.Kind.Bush
                : pick < (zone == GrownZone.CloudForest || zone == GrownZone.StreamBank ? 0.6f : 0.45f) ? ForestTrees.Kind.Fern : ForestTrees.Kind.Bush;
            float height = kind == ForestTrees.Kind.Bush ? BushHigh : FernHigh;
            return Tried(plan, ground, kind, xz, height, height * 0.1f, U(plan, index, 13) * 6f, index);
        });
        KeepTheFirst(under, MostUnder, trees);
        HomePlaces.OffThePlaces(plan, trees, t => new Vector2(t.foot.x, t.foot.z), t => t.girth * 0.5f);
        if (plan.Places != null) trees.RemoveAll(t => plan.Places.InTheStarsWay(t.foot, t.height));
        WindGrown.Over(p => plan.Height(plan.centre + p), plan.wind)?.ShapeWood(trees);
        return trees;
    }

    static void KeepTheFirst(ForestTrees.Tree?[] tried, int most, List<ForestTrees.Tree> into)
    {
        int kept = 0;
        foreach (var t in tried)
        {
            if (t == null) continue;
            if (kept >= most) return;
            into.Add(t.Value);
            kept++;
        }
    }

    const float MostTreeShare = 0.7f, MostUnderShare = 0.7f, ZoneCell = 16f;

    public sealed class Zones
    {
        readonly IslandPlan plan;
        readonly int cells;
        readonly sbyte[] known;
        readonly bool[] nearStream;

        public Zones(IslandPlan plan)
        {
            this.plan = plan;
            cells = Mathf.CeilToInt(2f * plan.half / ZoneCell) + 1;
            known = new sbyte[cells * cells];
            for (int k = 0; k < known.Length; k++) known[k] = -1;
            nearStream = new bool[cells * cells];
            int reach = Mathf.CeilToInt((StreamClear + 2f * ZoneCell) / ZoneCell);
            foreach (var s in plan.Grown.streams)
                for (int p = 0; p < s.at.Count; p++)
                {
                    var a = s.at[p];
                    var b = p + 1 < s.at.Count ? s.at[p + 1] : a;
                    int steps = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / (ZoneCell * 0.5f)));
                    for (int q = 0; q <= steps; q++) Mark(Vector2.Lerp(a, b, (float)q / steps), reach);
                }
        }

        void Mark(Vector2 xz, int reach)
        {
            Cells(xz, out int ci, out int cj);
            for (int j = Mathf.Max(0, cj - reach); j <= Mathf.Min(cells - 1, cj + reach); j++)
                for (int i = Mathf.Max(0, ci - reach); i <= Mathf.Min(cells - 1, ci + reach); i++) nearStream[j * cells + i] = true;
        }

        void Cells(Vector2 xz, out int i, out int j)
        {
            var local = xz - plan.centre;
            i = Mathf.Clamp(Mathf.FloorToInt((local.x + plan.half) / ZoneCell), 0, cells - 1);
            j = Mathf.Clamp(Mathf.FloorToInt((local.y + plan.half) / ZoneCell), 0, cells - 1);
        }

        public bool InStream(Vector2 xz)
        {
            Cells(xz, out int i, out int j);
            return nearStream[j * cells + i] && plan.Grown.StreamDistance(xz) < StreamClear;
        }

        public GrownZone At(Vector2 xz)
        {
            Cells(xz, out int i, out int j);
            int k = j * cells + i;
            if (known[k] < 0) known[k] = (sbyte)plan.Grown.Zone(plan.centre + new Vector2(-plan.half + (i + 0.5f) * ZoneCell, -plan.half + (j + 0.5f) * ZoneCell));
            return (GrownZone)known[k];
        }
    }

    static ForestTrees.Tree?[] Scatter(IslandPlan plan, Ground ground, Zones zones, float cell, int salt, float mostShare, int rollSalt, System.Func<Vector2, GrownZone, int, ForestTrees.Tree?> each)
    {
        var g = plan.Grown;
        int cells = Mathf.CeilToInt(2f * plan.half / cell);
        var tried = new ForestTrees.Tree?[cells * cells];
        GridRows.Each(cells, j =>
        {
            for (int i = 0; i < cells; i++)
            {
                int index = (j * cells + i) * 2 + salt;
                if (U(plan, index, rollSalt) >= mostShare) continue;
                var xz = plan.centre + new Vector2(-plan.half + (i + U(plan, index, 5)) * cell, -plan.half + (j + U(plan, index, 6)) * cell);
                if (ground.At(xz - plan.centre) < Lowest) continue;
                if (OnKeptGround(g, xz, KeptClear)) continue;
                var zone = zones.At(xz);
                if (zone == GrownZone.Strand || zone == GrownZone.Gardens || zone == GrownZone.SaltScrub) continue;
                if (zones.InStream(xz)) continue;
                tried[j * cells + i] = each(xz, zone, index);
            }
        });
        return tried;
    }

    public static void OutOfTheStreams<T>(IslandPlan plan, Zones zones, List<T> pieces, System.Func<T, Vector2> localOf)
    {
        if (plan.Grown == null) return;
        pieces.RemoveAll(p =>
        {
            var xz = plan.centre + localOf(p);
            return !OnKeptGround(plan.Grown, xz, 0f) && zones.InStream(xz);
        });
    }

    public static bool ClearedByTheVillage(IslandPlan plan, Vector2 xz, int index)
    {
        if (plan.villageRound <= 0f) return false;
        float from = (xz - plan.village).magnitude;
        if (from < VillageClear) return true;
        return from < VillageThin && U(plan, index, 7) < Mathf.InverseLerp(VillageThin, VillageClear, from);
    }

    public static bool OnKeptGround(GrownHome g, Vector2 xz, float clear)
    {
        foreach (var p in g.kept)
            if (p.Outside(xz) < clear) return true;
        return false;
    }

    static ForestTrees.Tree? Tried(IslandPlan plan, Ground drawnGround, ForestTrees.Kind kind, Vector2 xz, float height, float girth, float lean, int index)
    {
        var local = xz - plan.centre;
        var downhill = drawnGround.Downhill(local);
        if (downhill.magnitude > Steepest) return null;
        float h = plan.Shape(xz, out _, out float rock, out _);
        if (h < Lowest || rock > ForestTrees.MostRock) return null;
        float ground = drawnGround.At(local);
        if (Mathf.Abs(h - ground) > OffGround) return null;
        float any = U(plan, index, 30) * 360f;
        float leanTurn = downhill.sqrMagnitude > 1e-4f ? Mathf.Repeat(Mathf.Atan2(downhill.x, downhill.y) * Mathf.Rad2Deg + (U(plan, index, 31) - 0.5f) * 80f, 360f) : any;
        var foot = xz - plan.centre;
        float y = ground - Sink;
        float r = lean * Mathf.Deg2Rad, a = leanTurn * Mathf.Deg2Rad;
        var tip = new Vector3(foot.x + Mathf.Sin(a) * Mathf.Sin(r) * height, y + Mathf.Cos(r) * height, foot.y + Mathf.Cos(a) * Mathf.Sin(r) * height);
        return new ForestTrees.Tree { kind = kind, foot = new Vector3(foot.x, y, foot.y), tip = tip, turn = any, height = height, girth = girth, lean = lean, leanTurn = leanTurn };
    }

    static float U(IslandPlan plan, int index, int salt) => Seeded.Unit(plan.seed * 53 + salt * 15485863, 9100000 + index);
}
