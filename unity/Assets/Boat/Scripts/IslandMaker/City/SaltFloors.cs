using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// What every kind of the white salt city's kit has: the form of its walls, slabs with their openings, joists, a paved floor and a door's leaf.
public static class SaltFloors
{
    public const float Under = 0.18f;
    public const string Glass = SaltParts.Glass, Block = SaltParts.Block, Pillar = SaltParts.Pillar, Sand = SaltParts.Sand, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Old = SaltParts.Old, Rose = SaltParts.Rose, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Blue = SaltParts.Blue, Bush = SaltParts.Bush, Frond = SaltParts.Frond;

    public static float U(int seed, int k, int salt) => SaltParts.U(seed, k, salt);

    public static Vector3 V(float x, float y, float z) => new(x, y, z);

    public static SaltWalling Form(int seed, float thick, string inside = Block) => new() { seed = seed, thick = thick, inside = inside };

    public static void Leaf(KitRecipe r, float mid, float wide, float high, float wall, bool pair = false) => TimberParts.Hang(r, U(r.seed, 9, 8201) < 0.5f ? Grey : CityLooks.WornPlank, mid, wall + 0.01f + TimberParts.LeafThick, wide, high, 0f, 0f, 1, pair);

    public static void Slab(KitRecipe r, float x0, float z0, float x1, float z1, float y0, float y1, string look, params (float x0, float z0, float x1, float z1)[] gaps)
    {
        r.Begin(KitPart.FlatRoof, look);
        var xs = new SortedSet<float> { x0, x1 };
        var zs = new SortedSet<float> { z0, z1 };
        foreach (var g in gaps)
        {
            xs.Add(g.x0);
            xs.Add(g.x1);
            zs.Add(g.z0);
            zs.Add(g.z1);
        }
        var xa = xs.ToArray();
        var za = zs.ToArray();
        for (int i = 1; i < xa.Length; i++)
            for (int j = 1; j < za.Length; j++)
            {
                float mx = (xa[i] + xa[i - 1]) * 0.5f, mz = (za[j] + za[j - 1]) * 0.5f;
                if (gaps.Any(g => mx > g.x0 && mx < g.x1 && mz > g.z0 && mz < g.z1)) continue;
                r.Box(look, V(xa[i - 1], y0, za[j - 1]), V(xa[i], y1, za[j]));
            }
    }

    public static void Joists(KitRecipe r, float x0, float x1, float z0, float z1, float y, bool acrossX, int seed)
    {
        r.Within = true;
        r.Begin(KitPart.Beam, Palm);
        float run = acrossX ? z1 - z0 : x1 - x0;
        int n = Mathf.Max(2, Mathf.RoundToInt(run / 0.62f));
        for (int k = 0; k < n; k++)
        {
            float at = (acrossX ? z0 : x0) + run * (k + 0.5f) / n, thick = 0.13f + 0.04f * U(seed, k, 8203);
            SaltParts.Bar(r, k % 4 == 1 ? Grey : Palm, acrossX ? V(x0 - 0.05f, y - thick * 0.5f, at) : V(at, y - thick * 0.5f, z0 - 0.05f), acrossX ? V(x1 + 0.05f, y - thick * 0.5f, at) : V(at, y - thick * 0.5f, z1 + 0.05f), thick);
        }
        r.Box(Frond, V(x0, y - 0.012f, z0), V(x1, y, z1));
        r.Within = false;
    }

    public static void Paved(KitRecipe r, float x0, float z0, float x1, float z1, float y, int seed, string a, string b, float tile = 0.62f)
    {
        var s = new SaltParts.Shape(r, GrownShown.Whole);
        int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / tile)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / tile));
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                float xa = Mathf.Lerp(x0, x1, (float)i / nx) + 0.014f, xb = Mathf.Lerp(x0, x1, (i + 1f) / nx) - 0.014f, za = Mathf.Lerp(z0, z1, (float)j / nz) + 0.014f, zb = Mathf.Lerp(z0, z1, (j + 1f) / nz) - 0.014f, up = y + 0.012f + 0.006f * U(seed, i * 41 + j, 8205);
                s.Face(U(seed, i * 41 + j, 8207) < 0.24f ? b : a, Vector3.up, V(xa, up, za), V(xb, up, za), V(xb, up, zb), V(xa, up, zb));
            }
    }
}
