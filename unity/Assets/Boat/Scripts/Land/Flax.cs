using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

// Flax (GLOSSARY): where its stands grow, from each high island's seed and never on the home island or the starting island; how many bundles a stand has left by the world's clock (each pull grows back in a day); the bundle's own numbers; and the jump to the first island it grows on.
[System.Serializable]
public struct FlaxPull : INetworkSerializeByMemcpy, System.IEquatable<FlaxPull>
{
    public long island;
    public int stand;
    public double at;

    public bool Equals(FlaxPull o) => island == o.island && stand == o.stand && at == o.at;
}

public static class Flax
{
    public const int Bundles = 4, MostStands = 12;
    public const float BundleMass = 8f, BundleLength = 1.1f, BundleThick = 0.13f, StandsApart = 14f;

    public static readonly List<FlaxPull> Pulls = new();
    public static bool Hidden { get; set; }

    public static long Island(IslandPlan p) => ((long)Mathf.RoundToInt(p.centre.x) << 32) ^ (uint)Mathf.RoundToInt(p.centre.y);

    public static bool Grows(IslandPlan p) => p != null && p.kind == IslandKind.High && p.villageRound <= 0f && p.radius > 0f;

    public static List<Vector3> Stands(IslandPlan plan)
    {
        var stands = new List<Vector3>();
        if (!Grows(plan)) return stands;
        const float cell = 7f;
        float reach = plan.half - 60f, landTo = plan.radius * plan.stretch * (1f + plan.rough * 1.45f) + 20f;
        var found = new List<(float order, Vector3 at)>();
        int index = 0;
        for (float z = -reach; z < reach; z += cell)
            for (float x = -reach; x < reach; x += cell, index++)
            {
                var xz = plan.centre + new Vector2(x + (Seeded.Unit(plan.seed, 310000 + index) - 0.5f) * cell, z + (Seeded.Unit(plan.seed, 350000 + index) - 0.5f) * cell);
                if ((xz - plan.centre).magnitude > landTo) continue;
                float h = plan.Shape(xz, out _, out float rock, out float ashore);
                if (h < 0.8f || h > 4f || ashore < 6f || ashore > 45f || rock > 0.2f) continue;
                float dx = plan.Height(xz + new Vector2(1.5f, 0f)) - plan.Height(xz - new Vector2(1.5f, 0f));
                float dz = plan.Height(xz + new Vector2(0f, 1.5f)) - plan.Height(xz - new Vector2(0f, 1.5f));
                if (Mathf.Sqrt(dx * dx + dz * dz) / 3f > 0.35f) continue;
                found.Add((Seeded.Unit(plan.seed, 390000 + index), new Vector3(xz.x, h, xz.y)));
            }
        found.Sort((a, b) => a.order.CompareTo(b.order));
        foreach (var (_, at) in found)
        {
            bool apart = true;
            foreach (var s in stands) apart &= (new Vector2(s.x - at.x, s.z - at.z)).magnitude >= StandsApart;
            if (!apart) continue;
            stands.Add(at);
            if (stands.Count >= MostStands) break;
        }
        return stands;
    }

    public static int Left(long island, int stand)
    {
        int left = Haul.Lumps(stand, Bundles);
        foreach (var p in Pulls)
            if (p.island == island && p.stand == stand && GameClock.World - p.at < Pace.DaySeconds) left--;
        return Mathf.Max(left, 0);
    }

    public static void Prune() => Pulls.RemoveAll(p => GameClock.World - p.at >= Pace.DaySeconds);

    public static IslandPlan FirstIsland(int seed)
    {
        var home = IslandPlan.Home(seed);
        var near = new List<IslandPlan>();
        IslandPlan.Near(seed, home.centre, 12000f, near);
        IslandPlan best = null;
        foreach (var p in near)
            if (Grows(p) && (best == null || (p.centre - home.centre).sqrMagnitude < (best.centre - home.centre).sqrMagnitude)) best = p;
        return best;
    }

    public static bool Landing(IslandPlan plan, out Vector3 stand, out Vector3 water)
    {
        stand = water = Vector3.zero;
        if (plan == null) return false;
        float shortest = float.MaxValue;
        foreach (var at in Stands(plan))
        {
            var xz = new Vector2(at.x, at.z);
            var dir = (xz - plan.centre).normalized;
            for (float r = 0f; r < 160f && r < shortest; r += 1f)
            {
                var q = xz + dir * r;
                if (plan.Height(q) > -1.4f) continue;
                shortest = r;
                stand = at;
                water = new Vector3(q.x, 0.2f, q.y);
                break;
            }
        }
        return shortest < float.MaxValue;
    }

    static Mesh shape;

    public static Mesh Shape()
    {
        if (shape != null) return shape;
        const int blades = 18;
        var verts = new List<Vector3>();
        var tris = new List<int>();
        for (int i = 0; i < blades; i++)
        {
            float a = i * 2.39996f, lean = Mathf.Lerp(0.18f, 0.55f, Seeded.Unit(7, i)), tall = Mathf.Lerp(1.4f, 2.1f, Seeded.Unit(11, i));
            var out_ = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
            var across = Vector3.Cross(Vector3.up, out_);
            var foot = out_ * Mathf.Lerp(0.05f, 0.22f, Seeded.Unit(13, i));
            var tip = foot + out_ * lean + Vector3.up * tall;
            int b = verts.Count;
            verts.Add(foot - across * 0.035f);
            verts.Add(foot + across * 0.035f);
            verts.Add(Vector3.Lerp(foot, tip, 0.55f) + across * 0.02f);
            verts.Add(Vector3.Lerp(foot, tip, 0.55f) - across * 0.02f);
            verts.Add(tip);
            tris.AddRange(new[] { b, b + 3, b + 1, b + 1, b + 3, b + 2, b + 3, b + 4, b + 2 });
            for (int k = 0; k < 5; k++) verts.Add(verts[b + k]);
            int back = b + 5;
            tris.AddRange(new[] { back, back + 1, back + 3, back + 1, back + 2, back + 3, back + 3, back + 2, back + 4 });
        }
        shape = new Mesh { name = "Flax stand", hideFlags = HideFlags.DontSave };
        shape.SetVertices(verts);
        shape.SetTriangles(tris, 0);
        shape.RecalculateNormals();
        shape.RecalculateBounds();
        return shape;
    }
}
