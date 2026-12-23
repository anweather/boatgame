using System;
using System.Collections.Generic;
using UnityEngine;

// A ground cleared of the trees a town could not have left standing (#1028, the fjord town): the ground under it as it is, its trees taken out wherever their trunk stands on a way or within a step of one, or their crown would reach a building; the rest, in the yards, the churchyard and the slopes, stay. It is drawn as far as the town needs (size), past the edge the ground under it is drawn to, where its heights and looks hold but it has nothing scattered.
public sealed class ClearedGround : ITestGround
{
    public const float ByAWay = 1.2f, ByAWall = 0.6f;

    readonly ITestGround under;
    readonly Func<SettlementPlan> plan;

    public ClearedGround(ITestGround under, float size, Func<SettlementPlan> plan)
    {
        this.under = under;
        Size = size;
        this.plan = plan;
    }

    public string Key => under.Key;
    public float Size { get; }
    public float Water => under.Water;
    public float WaterAt(float x, float z) => under.WaterAt(x, z);
    public TestPalette Palette => under.Palette;
    public float Folded(float v) => BiomeGrounds.Fold(v, Size);
    public float FoldBand => under.FoldBand;
    public bool Granite => under.Granite;
    public float Ragged => under.Ragged;
    public bool Rippled => under.Rippled;
    public bool Littered => under.Littered;
    public float MeshStep => under.MeshStep;
    public float Height(float x, float z) => under.Height(x, z);
    public TestLook Look(float x, float z, float height, float slope, float hollow) => under.Look(x, z, height, slope, hollow);
    public KitMesh Built() => under.Built();
    public KitMesh Built(KitLevel level) => under.Built(level);

    public static bool Stands(TestTree t, SettlementPlan v)
    {
        var p = new Vector2(t.foot.x, t.foot.z);
        foreach (var (line, half) in v.ways)
            for (int i = 1; i < line.Length; i++)
                if (Off(line[i - 1], line[i], p) < half + ByAWay) return false;
        foreach (var b in v.buildings)
        {
            var d = p - b.at;
            float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, b.Across)) - b.wide * 0.5f), z = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(d, b.front)) - b.deep * 0.5f);
            if (Mathf.Sqrt(x * x + z * z) < t.crown * 0.5f + ByAWall) return false;
        }
        return true;
    }

    static float Off(Vector2 a, Vector2 b, Vector2 p)
    {
        var d = b - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / Mathf.Max(1e-6f, d.sqrMagnitude));
        return Vector2.Distance(p, a + d * t);
    }

    public TestGroundScatter Scatter()
    {
        var all = under.Scatter();
        var kept = new TestGroundScatter();
        kept.stones.AddRange(all.stones);
        kept.tufts.AddRange(all.tufts);
        var v = plan();
        foreach (var t in all.trees)
            if (Stands(t, v)) kept.trees.Add(t);
        return kept;
    }
}
