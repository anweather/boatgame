using UnityEngine;
using static ChalkCityParts;
using static ChalkKit;

// What stands before and between the chalk city's houses: flint yard walls, quickset hedges, chalk steps, wheat, cabbages, hurdle fences, dung heaps, an oak seesaw and the dry flint wall round a field.
public static class ChalkCityFronts
{
    const string Hedge = "chalk.hedge", Greens = "chalk.greens";

    public static void FlintYardWall(KitRecipe r)
    {
        float l = r.frontage, d = r.depth;
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(l, 0.28f, d));
        KitBuildings.Slab(r, KitPart.Wall, Flint, new Vector3(0f, 0.28f, 0.05f), new Vector3(l, 1.44f, d - 0.05f));
        for (float x = 0.2f; x < l; x += 2f)
            KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(Mathf.Max(0f, x - 0.2f), 0.28f, 0.02f), new Vector3(Mathf.Min(l, x + 0.2f), 1.44f, d - 0.02f));
        r.Begin(KitPart.Wall, Chalk);
        r.Add(SolidShape.Prism, Chalk, new Vector3(l * 0.5f, 1.52f, d * 0.5f), new Vector3(d, 0.16f, l), Quaternion.Euler(0f, 90f, 0f));
        r.Shut("a wall between yards: walked along, not entered");
    }

    public static void QuicksetHedge(KitRecipe r)
    {
        foreach (float x in new[] { 0.3f, 1f, 1.7f })
            KitParts.Post(r, Ash, new Vector3(x, 0f, 0.45f), 0.5f, 0.07f);
        r.Begin(KitPart.Panel, Hedge);
        r.Add(SolidShape.Box, Hedge, new Vector3(1f, 0.8f, 0.45f), new Vector3(2.02f, 1.1f, 0.78f), Quaternion.identity);
        for (int i = 0; i < 3; i++)
            r.Add(SolidShape.Dome, Hedge, new Vector3(0.4f + i * 0.6f, 1.28f, 0.45f), new Vector3(0.78f, 0.44f, 0.84f - i % 2 * 0.06f), Quaternion.identity);
        r.Shut("a hedge between plots: walked along, not entered");
    }

    public static void ChalkStep(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(0f, 0f, 0f), new Vector3(2f, 0.12f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(0f, 0.12f, 0.04f), new Vector3(0.98f, 0.36f, 0.6f));
        KitBuildings.Slab(r, KitPart.Wall, Chalk, new Vector3(1.02f, 0.12f, 0.02f), new Vector3(2f, 0.35f, 0.6f));
        KitBuildings.Slab(r, KitPart.Plank, Flint, new Vector3(0f, 0.34f, 0f), new Vector3(2f, 0.4f, 0.12f));
    }

    public static void WheatTuft(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Straw);
        float high = Mathf.Lerp(0.5f, 0.85f, Seeded.Unit(r.seed, 300));
        int n = 7 + Mathf.FloorToInt(Seeded.Unit(r.seed, 301) * 5f);
        var foot = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        for (int i = 0; i < n; i++)
        {
            float a = Seeded.Unit(r.seed, 310 + i) * 360f, lean = Seeded.Unit(r.seed, 330 + i), h = high * Mathf.Lerp(0.7f, 1f, Seeded.Unit(r.seed, 350 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(3f + lean * 9f, 0f, 0f);
            var at = foot + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, lean * 0.08f);
            r.Add(SolidShape.Pyramid, Straw, at + turn * new Vector3(0f, h * 0.5f, 0f), new Vector3(0.04f, h, 0.03f), turn);
            r.Add(SolidShape.Round, Straw, at + turn * new Vector3(0f, h * 0.9f, 0f), new Vector3(0.05f, h * 0.16f, 0.05f), turn);
        }
    }

    public static void Cabbages(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Greens);
        var foot = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        r.Add(SolidShape.Round, Greens, foot + Vector3.up * 0.14f, new Vector3(0.3f, 0.26f, 0.3f), Quaternion.identity);
        int n = 5 + Mathf.FloorToInt(Seeded.Unit(r.seed, 400) * 3f);
        for (int i = 0; i < n; i++)
        {
            float a = (i + Seeded.Unit(r.seed, 410 + i) * 0.6f) * 360f / n, lean = Mathf.Lerp(45f, 70f, Seeded.Unit(r.seed, 430 + i)), leaf = Mathf.Lerp(0.24f, 0.36f, Seeded.Unit(r.seed, 450 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(lean, 0f, 0f);
            r.Add(SolidShape.Box, Greens, foot + turn * new Vector3(0f, leaf * 0.5f, 0f), new Vector3(leaf * 0.8f, leaf, 0.02f), turn);
        }
    }

    public static void HurdleFence(KitRecipe r)
    {
        float z = r.depth * 0.5f, l = r.frontage;
        int panels = Mathf.Max(1, Mathf.RoundToInt(l / 2f));
        KitParts.Screen(r, Ash, Ash, new Vector3(0.05f, 0.05f, z - 0.03f), true, l - 0.1f, 0.95f, panels * 4, 2, 0.05f);
        for (int i = 0; i <= panels; i++)
            KitParts.Post(r, Oak, new Vector3(Mathf.Lerp(0.06f, l - 0.06f, i / (float)panels), 0f, z), 1.1f, 0.08f);
        r.Shut("a fence along a yard's edge: walked along, not entered");
    }

    public static void DungHeap(KitRecipe r)
    {
        r.Begin(KitPart.Footing, Straw);
        r.Add(SolidShape.Dome, Straw, new Vector3(r.frontage * 0.5f, 0.32f, r.depth * 0.5f), new Vector3(r.frontage - 0.2f, 0.64f, r.depth - 0.2f), Quaternion.Euler(0f, 20f, 0f));
        KitParts.Footing(r, Chalk, new Vector3(r.frontage * 0.5f, 0.35f, r.depth * 0.5f), 0.55f, 0.2f, 5, 4);
        KitParts.Beam(r, Ash, new Vector3(r.frontage * 0.7f, 0.3f, r.depth * 0.3f), new Vector3(r.frontage * 0.75f, 1.4f, r.depth * 0.4f), 0.05f);
    }

    public static void OakSeesaw(KitRecipe r)
    {
        KitBuildings.Slab(r, KitPart.Footing, Sarsen, new Vector3(1.3f, 0f, 0.12f), new Vector3(1.7f, 0.38f, 0.48f));
        r.Begin(KitPart.Plank, Oak);
        r.Add(SolidShape.Box, Oak, new Vector3(1.5f, 0.6f, 0.3f), new Vector3(2.9f, 0.06f, 0.3f), Quaternion.Euler(0f, 0f, 9f));
        foreach (float x in new[] { 0.35f, 2.65f })
            KitParts.Post(r, Ash, new Vector3(x, x < 1.5f ? 0.45f : 0.7f, 0.3f), 0.35f, 0.04f);
        r.Rest(new Vector3(0.4f, 0.45f, 0.3f), 90f, false);
    }

    const float PierHalf = 0.21f, PierOver = 0.1f, Fallen = 0.13f, Open = 0.05f;
    const int PierEvery = 3, BlockEvery = 8, FieldSalt = 9800;

    static float Between(System.Collections.Generic.IReadOnlyList<float> rise, float at)
    {
        int k = Mathf.Clamp(Mathf.FloorToInt(at - 0.5f), 0, Mathf.Max(0, rise.Count - 2));
        return rise.Count == 1 ? rise[0] : Mathf.LerpUnclamped(rise[k], rise[k + 1], at - 0.5f - k);
    }

    static float StandsAt(int seed, int k) => Seeded.Unit(seed, FieldSalt + 400 + k) is var u && u < Open ? 0f : u < Open + Fallen ? 0.22f : FieldHigh * Mathf.Lerp(0.88f, 1.08f, Seeded.Unit(seed, FieldSalt + k));

    static void Leaning(KitRecipe r, string look, float x0, float y0, float x1, float y1, float high, float wide, bool block = false)
    {
        Vector3 a = new(x0, y0, FieldWide * 0.5f), b = new(x1, y1, FieldWide * 0.5f), mid = (a + b) * 0.5f + Vector3.up * ((high - FieldSunk) * 0.5f);
        var turn = Quaternion.Euler(0f, 0f, Mathf.Atan2(y1 - y0, x1 - x0) * Mathf.Rad2Deg);
        var size = new Vector3((b - a).magnitude + 0.06f, high + FieldSunk, wide);
        if (block) r.block.Add(new KitSolid(SolidShape.Box, look, -1, mid, size, turn, KitCost.Block(SolidShape.Box)));
        else r.Add(SolidShape.Box, look, mid, size, turn);
    }

    static void Rounded(GrownSkin cap, float x0, float y0, float x1, float y1, float high)
    {
        float[] across = { -0.5f, -0.3f, 0.3f, 0.5f }, up = { -0.03f, 0.12f, 0.12f, -0.03f };
        for (int k = 0; k < 3; k++)
        {
            Vector3 P(float x, float y, int i) => new(x, y + high + up[i], FieldWide * (0.5f + across[i] * 0.94f));
            EarthworkFace.Quad(cap, P(x0, y0, k), P(x0, y0, k + 1), P(x1, y1, k + 1), P(x1, y1, k));
        }
    }

    public const float YardLong = 2f, YardHigh = 1.12f;

    public static KitRecipe YardWallAlong(float fallsBefore, float fallsAfter, int seed)
    {
        var r = new KitRecipe(Id, YardWallName, BuildingRole.Furniture, true, YardLong, FieldWide, seed);
        r.Begin(KitPart.Wall, Flint);
        float own = Seeded.Unit(seed, FieldSalt + 1), h = own < Fallen ? YardHigh * 0.5f : YardHigh * Mathf.Lerp(0.95f, 1.04f, own);
        var cap = new GrownSkin(Flint, GrownShown.Always, false);
        Leaning(r, Flint, 0f, fallsBefore, YardLong, fallsAfter, h, FieldWide * 0.92f);
        Rounded(cap, -0.02f, fallsBefore, YardLong + 0.02f, fallsAfter, h);
        cap.uvs.Clear();
        r.grown.Add(cap);
        if (h > YardHigh * 0.9f && Seeded.Unit(seed, FieldSalt + 2) < 0.4f) r.Box(Chalk, new Vector3(0f, fallsBefore - FieldSunk, -0.03f), new Vector3(PierHalf * 2f, fallsBefore + h + PierOver, FieldWide + 0.03f));
        r.Shut("a flint wall between yards: walked along, not entered");
        return r;
    }

    public static KitRecipe FieldWall(System.Collections.Generic.IReadOnlyList<float> rise, int seed)
    {
        var r = new KitRecipe(Id, FieldWallName, BuildingRole.Furniture, true, rise.Count * FieldStep, FieldWide, seed);
        r.Begin(KitPart.Wall, Flint);
        var cap = new GrownSkin(Flint, GrownShown.Always, false);
        for (int k = 0; k < rise.Count; k++)
        {
            float h = StandsAt(seed, k), y0 = Between(rise, k), y1 = Between(rise, k + 1);
            if (h > 0f)
            {
                Leaning(r, Flint, k * FieldStep, y0, (k + 1) * FieldStep, y1, h, FieldWide * 0.92f);
                Rounded(cap, k * FieldStep - 0.02f, y0, (k + 1) * FieldStep + 0.02f, y1, h);
            }
            r.Fine();
            if (h < FieldHigh * 0.8f)
                for (int i = 0; i < 2; i++)
                {
                    float at = k + 0.25f + 0.5f * i, size = Mathf.Lerp(0.2f, 0.34f, Seeded.Unit(seed, FieldSalt + 700 + k * 2 + i));
                    r.Add(SolidShape.Box, Flint, new Vector3(at * FieldStep, Between(rise, at) + size * 0.2f, i == 0 ? -0.22f : FieldWide + 0.18f), Vector3.one * size, Quaternion.Euler(24f, 70f * Seeded.Unit(seed, FieldSalt + 900 + k * 2 + i), 17f));
                }
            if (k % PierEvery == 0 && h > FieldHigh * 0.8f || k == rise.Count - 1 && h > FieldHigh * 0.8f)
            {
                float at = k == rise.Count - 1 && k % PierEvery != 0 ? (k + 1) * FieldStep - PierHalf : k * FieldStep + PierHalf, y = Between(rise, at / FieldStep);
                Vector3 lo = new(at - PierHalf, y - FieldSunk, -0.03f), hi = new(at + PierHalf, y + h + PierOver, FieldWide + 0.03f);
                r.Box(Chalk, lo, hi);
                r.PlainBox(Chalk, lo, hi);
            }
            r.FineTo();
        }
        cap.uvs.Clear();
        r.grown.Add(cap);
        for (int k = 0; k < rise.Count; k += BlockEvery)
        {
            int to = Mathf.Min(rise.Count, k + BlockEvery);
            Leaning(r, Flint, k * FieldStep, Between(rise, k), to * FieldStep, Between(rise, to), FieldHigh, FieldWide, true);
        }
        r.Shut("a low flint wall in the open between fields: walked along or stepped over, not entered");
        return r;
    }
}
