using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What lies on the made starting cay is laid by this hand (CayPlan, -cay-made): one building kit recipe in the island's own metres, grown skins in shared looks, each thing set on the drawn ground by a place in the cay's frame (side, ahead), and the plain boxes a body or a hand meets (CaySolid). Its small shapes are here: a lump of stone or coral, a slab, a dry palm leaf, a cord and the clover knot, the three-looped knot whoever was here before tied and the landfall's stall must show again. CayWreck, CayCamp and CayShore use it.
public readonly struct CaySolid
{
    public readonly string what;
    public readonly Vector3 at, size;
    public readonly Quaternion turn;

    public CaySolid(string what, Vector3 at, Vector3 size, Quaternion turn)
    {
        this.what = what;
        this.at = at;
        this.size = size;
        this.turn = turn;
    }
}

public sealed class CayLaid
{
    public readonly CayPlan cay;
    public readonly KitRecipe recipe = KitRecipe.Thing("home", "the cay", 0f, 0f, 1);
    public readonly Grown g;
    public readonly List<CaySolid> solids = new();
    readonly Func<Vector2, float> high;
    readonly int seed;
    public int world;
    int drawn;

    public CayLaid(CayPlan cay, Func<Vector2, float> high, int seed)
    {
        this.cay = cay;
        this.high = high;
        this.seed = seed;
        g = new Grown(recipe);
    }

    public int Triangles => recipe.grown.Sum(s => s.triangles.Count / 3);

    public float U() => Seeded.Short(seed, drawn++);

    public float Vary(float from, float to) => Mathf.Lerp(from, to, U());

    public float High(float side, float ahead) => high(cay.Local(new Vector2(side, ahead)));

    public Vector3 On(float side, float ahead, float up = 0f)
    {
        var l = cay.Local(new Vector2(side, ahead));
        return new Vector3(l.x, high(l) + up, l.y);
    }

    public Vector3 Way(float turn) => Quaternion.Euler(0f, cay.Bearing(turn), 0f) * Vector3.forward;

    public Quaternion Lies(Vector3 at, float turn)
    {
        const float d = 0.4f;
        float H(float x, float z) => high(new Vector2(at.x + x, at.z + z));
        var up = new Vector3(H(-d, 0f) - H(d, 0f), 2f * d, H(0f, -d) - H(0f, d)).normalized;
        return Quaternion.FromToRotation(Vector3.up, up) * Quaternion.Euler(0f, cay.Bearing(turn), 0f);
    }

    public void Solid(string what, Vector3 at, Vector3 size, Quaternion turn) => solids.Add(new CaySolid(what, at, size, turn));

    public void Lump(string look, Vector3 at, Vector3 size, float turn, int sides = 6, int rings = 3)
    {
        int own = drawn;
        drawn += 40;
        var q = Quaternion.Euler(Seeded.Short(seed, own) * 30f - 15f, turn, Seeded.Short(seed, own + 1) * 30f - 15f);
        var p = new Vector3[sides, rings + 1];
        for (int j = 0; j <= rings; j++)
            for (int i = 0; i < sides; i++)
            {
                float a = 2f * Mathf.PI * (i + 0.5f * (j % 2)) / sides, b = Mathf.PI * j / rings, k = j == 0 || j == rings ? 1f : 0.88f + 0.24f * Seeded.Short(seed, own + 2 + j * sides + i);
                p[i, j] = at + q * new Vector3(Mathf.Cos(a) * Mathf.Sin(b) * size.x * 0.5f * k, Mathf.Cos(b) * size.y * 0.5f, Mathf.Sin(a) * Mathf.Sin(b) * size.z * 0.5f * k);
            }
        for (int j = 0; j < rings; j++)
            for (int i = 0; i < sides; i++)
            {
                int n = (i + 1) % sides;
                Round(p[i, j], p[n, j], p[n, j + 1], at, q, size, look);
                Round(p[i, j], p[n, j + 1], p[i, j + 1], at, q, size, look);
            }
    }

    void Round(Vector3 a, Vector3 b, Vector3 c, Vector3 from, Quaternion turn, Vector3 size, string look)
    {
        var face = Vector3.Cross(b - a, c - a);
        if (face.sqrMagnitude < 1e-12f) return;
        if (Vector3.Dot(face, a + b + c - from * 3f) < 0f) (b, c) = (c, b);
        var skin = g.Of(look);
        var painting = KitPaintings.Of(look);
        var middle = Quaternion.Inverse(turn) * ((a + b + c) / 3f - from);
        float facing = Mathf.Atan2(middle.z, middle.x);
        foreach (var p in new[] { a, b, c })
        {
            var own = Quaternion.Inverse(turn) * (p - from);
            var way = (turn * new Vector3(own.x / (size.x * size.x), own.y / (size.y * size.y), own.z / (size.z * size.z))).normalized;
            skin.triangles.Add(skin.vertices.Count);
            if (painting != null) GrownSkin.Lay(skin.uvs, skin.vertices.Count, new Vector2(2f * (Mathf.Atan2(own.z, own.x) + 2f * Mathf.PI * Mathf.Round((facing - Mathf.Atan2(own.z, own.x)) / (2f * Mathf.PI))) / (2f * Mathf.PI), own.y * 1.6f));
            skin.vertices.Add(g.Placed(p));
            skin.normals.Add(g.turn * way);
        }
    }

    public Vector3 WindFrom => -new Vector3(cay.ahead.x, 0f, cay.ahead.y);

    public void Out(Vector3 a, Vector3 b, Vector3 c, Vector3 from, string look)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), a + b + c - from * 3f) < 0f) (b, c) = (c, b);
        g.Facet(a, b, c, look);
    }

    public void Slab(string look, Vector3 at, float wide, float deep, float thick, Quaternion turn, int sides = 7)
    {
        var top = new Vector3[sides];
        var low = new Vector3[sides];
        for (int i = 0; i < sides; i++)
        {
            float a = 2f * Mathf.PI * i / sides + 0.4f * (U() - 0.5f), k = 0.8f + 0.35f * U();
            var rim = new Vector3(Mathf.Cos(a) * wide * 0.5f * k, thick * 0.5f, Mathf.Sin(a) * deep * 0.5f * k);
            top[i] = at + turn * rim;
            low[i] = at + turn * new Vector3(rim.x * 1.05f, -thick * 0.5f, rim.z * 1.05f);
        }
        var crown = at + turn * new Vector3(0f, thick * 0.5f, 0f);
        for (int i = 0; i < sides; i++)
        {
            int n = (i + 1) % sides;
            Out(crown, top[i], top[n], at - turn * Vector3.up, look);
            Out(top[i], low[i], low[n], at, look);
            Out(top[i], low[n], top[n], at, look);
        }
    }

    public void Staghorn(string look, Vector3 at, float size, float turn)
    {
        var q = Quaternion.Euler(78f + 20f * U(), turn, 0f);
        var foot = at;
        var mid = at + q * new Vector3(0f, size * 0.45f, 0f);
        RigShapes.Spar(g, foot, mid, size * 0.16f, size * 0.12f, look, 4);
        for (int k = 0; k < 2; k++) RigShapes.Spar(g, mid, mid + q * Quaternion.Euler(0f, 0f, (k * 2 - 1) * (28f + 16f * U())) * new Vector3(0f, size * (0.4f + 0.2f * U()), 0f), size * 0.12f, size * 0.05f, look, 4);
    }

    public void PalmLeaf(string look, Vector3 foot, Vector3 way, Vector3 up, float length, float wide, float droop, int leaflets = 11)
    {
        way = way.normalized;
        var across = Vector3.Cross(up, way).normalized;
        up = Vector3.Cross(way, across).normalized;
        Vector3 Rib(float t) => foot + way * (length * t) - up * (droop * t * t);
        for (int k = 0; k < leaflets; k++)
        {
            float t = 0.12f + 0.86f * k / (leaflets - 1f), reach = wide * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.16f + 0.8f * t)) * (0.8f + 0.35f * U()), step = length / leaflets * 0.34f;
            foreach (float s in new[] { -1f, 1f })
            {
                if (U() < 0.1f) continue;
                Vector3 a = Rib(t) - way * step, b = Rib(t) + way * step, tip = Rib(t) + across * (s * reach) + way * (reach * 0.55f) - up * (0.03f + 0.05f * U());
                g.Facet(a, b, tip, look);
                g.Facet(b, a, tip, look);
            }
        }
        RigShapes.Spar(g, foot, Rib(0.5f), 0.035f, 0.022f, look, 4);
        RigShapes.Spar(g, Rib(0.5f), Rib(1f), 0.022f, 0.008f, look, 4);
    }

    public void Clover(Vector3 at, Quaternion facing, float round) => CloverKnot.Tie(g, at, facing, round);

    public void Turns(Vector3 at, Vector3 axis, float round, float cord, int count, string look)
    {
        axis = axis.normalized;
        var u = Vector3.Cross(axis, Mathf.Abs(axis.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
        var v = Vector3.Cross(axis, u);
        var path = new List<Vector3>();
        for (int i = 0; i <= count * 10; i++)
        {
            float a = 2f * Mathf.PI * i / 10f;
            path.Add(at + axis * (cord * 1.05f * (i / 10f - count * 0.5f)) + (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * (round + cord * 0.4f));
        }
        g.Tube(path, _ => cord * 0.5f, 5, (_, _) => look);
    }
}
