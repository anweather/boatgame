// How what stands on an island is laid (C155; GLOSSARY: dressing's anchor): the grids and rays that place its palms, plants, rocks, coral and wash-up places are counted from the plan's anchor and its half, today's middle for the grown home, so a thing on the kept ground is the same thing in the same place whichever shape the island has; the plan's own ground is read in the anchor's frame to the bit.
using System.Collections.Generic;
using UnityEngine;

public sealed class Laying
{
    public const float RayStep = 4f;

    public readonly IslandPlan plan;
    public readonly Vector2 anchor, shift;
    public readonly float half;
    public readonly bool moved;
    readonly float[] heights;
    readonly int n, oi, oj;
    readonly float step;

    public Laying(IslandPlan plan, float[] heights, int n, float step)
    {
        this.plan = plan;
        this.heights = heights;
        this.n = n;
        this.step = step;
        anchor = plan.Anchor;
        shift = plan.AnchorShift;
        half = plan.AnchorHalf;
        moved = shift != Vector2.zero || half != plan.half;
        if (moved)
        {
            oi = Mathf.RoundToInt((shift.x - half + plan.half) / step);
            oj = Mathf.RoundToInt((shift.y - half + plan.half) / step);
        }
    }

    public Vector2 World(Vector2 local) => anchor + local;

    public Vector2 ToPlan(Vector2 local) => moved ? local + shift : local;

    public Vector2 FromPlan(Vector2 local) => moved ? local - shift : local;

    public Vector3 ToPlan(Vector3 at) => moved ? new Vector3(at.x + shift.x, at.y, at.z + shift.y) : at;

    public List<Vector2> FromPlan(List<Vector2> locals)
    {
        if (!moved || locals == null) return locals;
        var into = new List<Vector2>(locals.Count);
        foreach (var l in locals) into.Add(l - shift);
        return into;
    }

    public List<BeachPlants.Piece> FromPlan(List<BeachPlants.Piece> beach)
    {
        if (!moved || beach == null) return beach;
        var into = new List<BeachPlants.Piece>(beach.Count);
        foreach (var b in beach)
        {
            var q = b;
            q.at = new Vector3(b.at.x - shift.x, b.at.y, b.at.z - shift.y);
            into.Add(q);
        }
        return into;
    }

    public bool Kept(Vector2 local) => plan.Grown != null && plan.Grown.KeptBy(anchor + local) != null;

    public List<PalmPlan.Standing> FromPlan(List<PalmPlan.Standing> palms)
    {
        if (!moved || palms == null) return palms;
        var into = new List<PalmPlan.Standing>(palms.Count);
        foreach (var p in palms)
        {
            var q = p;
            q.foot -= shift;
            q.crown -= shift;
            into.Add(q);
        }
        return into;
    }

    public float Ground(Vector2 local)
    {
        if (!moved) return BeachPlants.GroundAt(heights, n, step, half, local);
        float fx = (local.x + half) / step, fz = (local.y + half) / step;
        int fi = Mathf.FloorToInt(fx), fj = Mathf.FloorToInt(fz);
        float u = fx - fi, v = fz - fj;
        int i = fi + oi, j = fj + oj;
        if (i < 0) { i = 0; u = 0f; }
        if (i > n - 2) { i = n - 2; u = 1f; }
        if (j < 0) { j = 0; v = 0f; }
        if (j > n - 2) { j = n - 2; v = 1f; }
        float a = heights[j * n + i], b = heights[j * n + i + 1], c = heights[(j + 1) * n + i], d = heights[(j + 1) * n + i + 1];
        return IslandPlan.Between(a, b, c, d, u, v);
    }

    public Vector3 Normal(Vector2 local)
    {
        if (!moved) return BeachPlants.NormalAt(heights, n, step, half, local);
        float dx = (Ground(local + new Vector2(step, 0f)) - Ground(local - new Vector2(step, 0f))) / (2f * step);
        float dz = (Ground(local + new Vector2(0f, step)) - Ground(local - new Vector2(0f, step))) / (2f * step);
        return new Vector3(-dx, 1f, -dz).normalized;
    }

    public GroundLayers.Layers Layers(GroundLayers.Map map, Vector2 local)
    {
        if (map == null) return new GroundLayers.Layers();
        if (!moved) return map.At(local);
        float corner = -half - map.texel * 0.5f;
        int i = Mathf.Clamp(Mathf.RoundToInt((local.x - corner) / map.texel - 0.5f) + oi, 0, map.width - 1);
        int j = Mathf.Clamp(Mathf.RoundToInt((local.y - corner) / map.texel - 0.5f) + oj, 0, map.height - 1);
        int k = (j * map.width + i) * 4;
        return new GroundLayers.Layers { lush = map.rgba[k] / 255f, dry = map.rgba[k + 1] / 255f, patch = map.rgba[k + 2] / 255f, worn = map.rgba[k + 3] / 255f };
    }

    public readonly struct Cell
    {
        public readonly int x, z, index;

        public Cell(int x, int z, int index)
        {
            this.x = x;
            this.z = z;
            this.index = index;
        }
    }

    HeightBlocks blocks;

    public List<Cell> CellsBetween(int cells, float size, float atLeast, float atMost)
    {
        blocks ??= new HeightBlocks(heights, n);
        var within = new List<Cell>();
        foreach (var c in Cells(plan, half, cells, size))
        {
            var corner = new Vector2(-half + c.x * size, -half + c.z * size);
            if (blocks.May(OnTheGrid(corner), OnTheGrid(corner + new Vector2(size, size)), atLeast, atMost)) within.Add(c);
        }
        return within;
    }

    Vector2 OnTheGrid(Vector2 local) => new Vector2((local.x + half) / step + oi, (local.y + half) / step + oj);

    public static IEnumerable<Cell> Cells(IslandPlan plan, float reach, int cells, float size)
    {
        if (plan.Grown == null)
        {
            int index = 0;
            for (int cz = 0; cz < cells; cz++)
                for (int cx = 0; cx < cells; cx++, index++)
                    yield return new Cell(cx, cz, index);
            yield break;
        }
        var anchor = plan.Anchor;
        var kept = new bool[cells * cells];
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells; cx++)
                kept[cz * cells + cx] = plan.Grown.KeptBy(anchor + new Vector2(-reach + (cx + 0.5f) * size, -reach + (cz + 0.5f) * size)) != null;
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells; cx++)
                if (kept[cz * cells + cx]) yield return new Cell(cx, cz, cz * cells + cx);
        for (int cz = 0; cz < cells; cz++)
            for (int cx = 0; cx < cells; cx++)
                if (!kept[cz * cells + cx]) yield return new Cell(cx, cz, cz * cells + cx);
        var lo = plan.centre - anchor - Vector2.one * plan.half;
        var hi = plan.centre - anchor + Vector2.one * plan.half;
        int x0 = Mathf.FloorToInt((lo.x + reach) / size), x1 = Mathf.CeilToInt((hi.x + reach) / size);
        int z0 = Mathf.FloorToInt((lo.y + reach) / size), z1 = Mathf.CeilToInt((hi.y + reach) / size);
        int beyond = cells * cells;
        for (int cz = z0; cz < z1; cz++)
            for (int cx = x0; cx < x1; cx++)
            {
                if (cx >= 0 && cx < cells && cz >= 0 && cz < cells) continue;
                yield return new Cell(cx, cz, beyond++);
            }
    }

    public static void Patches(IslandPlan plan, float patch, float margin, out int x0, out int x1, out int z0, out int z1)
    {
        var lo = plan.centre - plan.Anchor - Vector2.one * plan.half - Vector2.one * margin;
        var hi = plan.centre - plan.Anchor + Vector2.one * plan.half + Vector2.one * margin;
        x0 = Mathf.FloorToInt(lo.x / patch);
        z0 = Mathf.FloorToInt(lo.y / patch);
        x1 = Mathf.CeilToInt(hi.x / patch);
        z1 = Mathf.CeilToInt(hi.y / patch);
    }

    public static Vector2 PatchCorner(IslandPlan plan, float patch, int x, int z) => plan.Anchor + new Vector2(x * patch, z * patch);

    public static int Most(IslandPlan plan, int most) => plan.Grown == null ? most : Mathf.CeilToInt(most * plan.Grown.LandShare);

    public static float Inward(float from, int beyond, System.Func<float, bool> land)
    {
        float r = from + RayStep * beyond;
        for (int j = -beyond; r > 0f && !(land(r) && land(r - 6f) && land(r - 12f)); j++) r = from - RayStep * (j + 1);
        if (r <= 0f) return -1f;
        float sea = r + RayStep;
        for (int i = 0; i < 10; i++)
        {
            float mid = (r + sea) * 0.5f;
            if (land(mid)) r = mid; else sea = mid;
        }
        return r;
    }
}
