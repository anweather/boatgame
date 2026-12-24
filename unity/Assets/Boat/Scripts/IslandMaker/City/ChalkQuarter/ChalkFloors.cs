using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ChalkQuarterKit;

// What every kind of the chalk quarter's kit has inside: a floor with its opening for the stair, the way in through a wall, a hearth with its breast, and the dress a wall is given.
public static class ChalkFloors
{
    public const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Lime = ChalkParts.Lime, OldLime = ChalkParts.OldLime, Iron = ChalkParts.Iron;
    public const float T = ChalkParts.Thick;

    public static float U(int seed, int k, int salt) => ChalkParts.U(seed, k, salt);

    static readonly string[] ShopUses = { "chandler", "cider maker", "cooper", "candle maker", "tailor", "baker", "glover", "smith", "cheesemonger", "herb woman" };

    public static bool Shops(SettlementBuilding h) => h.kit == House && Array.IndexOf(ShopUses, h.household.use) >= 0;

    public static (ChalkDress lower, ChalkDress upper, string look) Dress(string wall) => wall switch
    {
        "chequer" => (ChalkDress.Flint, ChalkDress.Chequer, White),
        "flint" => (ChalkDress.Flint, ChalkDress.Flint, Flint),
        "bands" => (ChalkDress.Bands, ChalkDress.Bands, White),
        "diaper" => (ChalkDress.Flint, ChalkDress.Diaper, White),
        _ => (ChalkDress.Flint, ChalkDress.Plain, Lime),
    };

    public static void Entered(KitRecipe r, float x0, float z0, float x1, float z1, float top, ChalkHole door, float face, float leaf = T, float deep = 0.9f)
    {
        float b = KitRecipe.Body;
        r.Door(door.middle, door.wide, door.high, face, door.y);
        r.Threshold(new Vector3(door.Lo + 0.05f, door.y, face), new Vector3(door.Hi - 0.05f, door.y + door.high - 0.05f, face + leaf + deep), face);
        r.Room(new Vector3(x0 + b, door.y, z0 + b + 0.45f), new Vector3(x1 - b, door.y + top, z1 - b), false);
    }

    public static void Floored(KitRecipe r, string look, float x0, float z0, float x1, float z1, float y, float thick, (float x0, float z0, float x1, float z1)? gap = null, bool beams = true, bool alongX = true, bool within = true)
    {
        if (y == 0f) thick = 0.2f;
        bool was = r.Within;
        r.Within = within;
        r.Begin(KitPart.Floor, look);
        void Lay(float a, float b, float c, float d)
        {
            if (c - a < 0.02f || d - b < 0.02f) return;
            r.Box(look, new Vector3(a, y - thick, b), new Vector3(c, y, d));
        }
        if (gap is { } g)
        {
            Lay(x0, z0, x1, g.z0);
            Lay(x0, g.z1, x1, z1);
            Lay(x0, g.z0, g.x0, g.z1);
            Lay(g.x1, g.z0, x1, g.z1);
        }
        else Lay(x0, z0, x1, z1);
        if (look == Sarsen && within)
        {
            int across = Mathf.Max(2, Mathf.RoundToInt((x1 - x0) / 0.95f)), rows = Mathf.Max(2, Mathf.RoundToInt((z1 - z0) / 0.7f));
            float w = (x1 - x0) / across, d = (z1 - z0) / rows;
            for (int j = 0; j < rows; j++)
                for (int i = 0; i < across; i++)
                {
                    int k = i * 17 + j * 31;
                    float o = j % 2 == 0 ? 0f : w * 0.5f, a = x0 + i * w + o, b = Mathf.Min(x1, a + w), q = z0 + j * d;
                    string flag = U(k, r.seed, 8541) < 0.45f ? ChalkParts.OldLime : U(k, r.seed, 8542) < 0.6f ? CityLooks.Cob : Sarsen;
                    if (flag != Sarsen) ChalkParts.Quad(r, flag, new Vector3(a + 0.02f, y + 0.003f, q + 0.02f), new Vector3(b - 0.02f, y + 0.003f, q + 0.02f), new Vector3(b - 0.02f, y + 0.003f, q + d - 0.02f), new Vector3(a + 0.02f, y + 0.003f, q + d - 0.02f), Vector3.up, GrownShown.Whole, true);
                }
        }
        if (beams)
        {
            r.Begin(KitPart.Beam, Dark);
            float run = alongX ? z1 - z0 : x1 - x0;
            int n = Mathf.Max(2, Mathf.RoundToInt(run / 1.3f));
            for (int i = 1; i < n; i++)
            {
                float a = (alongX ? z0 : x0) + run * i / n;
                foreach (var (from, to) in Spans(alongX ? x0 : z0, alongX ? x1 : z1, a, gap, alongX)) 
                    if (alongX) r.Box(Dark, new Vector3(from, y - thick - 0.2f, a - 0.09f), new Vector3(to, y - thick, a + 0.09f));
                    else r.Box(Dark, new Vector3(a - 0.09f, y - thick - 0.2f, from), new Vector3(a + 0.09f, y - thick, to));
            }
            for (int k = 1; k < 6; k++)
                if (alongX)
                {
                    float z = Mathf.Lerp(z0, z1, k / 6f);
                    if (gap is not { } q || z < q.z0 || z > q.z1) ChalkParts.Quad(r, Dark, new Vector3(x0, y + 0.004f, z - 0.012f), new Vector3(x1, y + 0.004f, z - 0.012f), new Vector3(x1, y + 0.004f, z + 0.012f), new Vector3(x0, y + 0.004f, z + 0.012f), Vector3.up, GrownShown.Whole, true);
                }
        }
        r.Within = was;
    }

    static IEnumerable<(float, float)> Spans(float from, float to, float at, (float x0, float z0, float x1, float z1)? gap, bool alongX)
    {
        if (gap is { } g && (alongX ? at > g.z0 - 0.45f && at < g.z1 + 0.2f : at > g.x0 - 0.45f && at < g.x1 + 0.45f))
        {
            float a = alongX ? g.x0 : g.z0, b = alongX ? g.x1 : g.z1;
            if (a - from > 0.1f) yield return (from, a);
            if (to - b > 0.1f) yield return (b, to);
            yield break;
        }
        yield return (from, to);
    }

    public static void Hearth(KitRecipe r, float x, float z, float deep, float wide, bool facesRight, float top, KitStorey lit, int seed, float roof)
    {
        bool was = r.Within;
        r.Within = true;
        r.Begin(KitPart.Wall, Flint);
        const float cheek = 0.24f, high = 1.35f;
        r.Box(Flint, new Vector3(x, 0f, z), new Vector3(x + deep, high, z + cheek));
        r.Box(Flint, new Vector3(x, 0f, z + wide - cheek), new Vector3(x + deep, high, z + wide));
        r.Box(Flint, new Vector3(facesRight ? x : x + deep - 0.1f, 0f, z + cheek), new Vector3(facesRight ? x + 0.1f : x + deep, high, z + wide - cheek));
        r.Box(Sarsen, new Vector3(facesRight ? x : x - 0.42f, 0f, z), new Vector3(facesRight ? x + deep + 0.42f : x + deep, 0.1f, z + wide));
        r.Box(Dark, new Vector3(facesRight ? x + deep - 0.24f : x - 0.06f, high, z - 0.08f), new Vector3(facesRight ? x + deep + 0.06f : x + 0.24f, high + 0.24f, z + wide + 0.08f));
        r.Box(OldLimeLook, new Vector3(x + 0.02f, high + 0.24f, z + 0.06f), new Vector3(x + deep - 0.02f, 2.44f, z + wide - 0.06f));
        float fx = x + deep * 0.5f + (facesRight ? 0.05f : -0.05f), fz = z + wide * 0.5f;
        ChalkThings.Fire(r, new Vector3(fx, 0.1f, fz), seed);
        r.Within = was;
        float sw = Mathf.Min(1.1f, wide - 0.3f);
        ChalkParts.Stack(r, new Vector3(x + 0.02f, 2.44f, z + (wide - sw) * 0.5f), deep - 0.04f, sw, top, seed, White, roof);
        lit.fire = new Vector3(fx + (facesRight ? 0.25f : -0.25f), 0.45f, fz);
        lit.fireMost = 1f;
    }

    const string OldLimeLook = ChalkParts.OldLime;

    public static void Boards(KitRecipe r, ChalkFace f, float a0, float a1, float y0, float y1, List<ChalkHole> holes, int seed, string look = null, float leaf = 0.14f)
    {
        look ??= Grey;
        ChalkParts.Wall(r, f, a0, a1, y0, y1, holes, ChalkDress.Plain, seed, null, look, leaf);
        int n = Mathf.RoundToInt((a1 - a0) / 0.44f);
        for (int k = 0; k < n; k++)
        {
            float a = Mathf.Lerp(a0, a1, (k + 0.5f) / n);
            if (holes.Any(p => a > p.Lo - 0.12f && a < p.Hi + 0.12f && p.y < y1 && p.y + p.high > y0)) continue;
            ChalkParts.Patch(r, f, U(seed, k, 8521) < 0.35f ? Oak : U(seed, k, 8522) < 0.4f ? Dark : ChalkParts.Worn, a - 0.13f, a + 0.13f, y0 + 0.05f, y1 - 0.05f, 0.015f);
        }
    }
}
