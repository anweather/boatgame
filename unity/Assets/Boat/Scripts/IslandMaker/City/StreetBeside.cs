using System;
using UnityEngine;
using static SquareForms;

// The small things that lie along a great city's worn streets (#1790, brief 503), each a kit recipe in the city's own stuffs (SquareStuff): stones kicked or set aside, a log to sit on, a pot, a basket, a mat before a door. StreetSides says where each lies.
public static class StreetBeside
{
    public const string Stones = "stones aside", Log = "sitting log", Pot = "door pot", Basket = "door basket", Mat = "door mat";
    const float Round = 2f * Mathf.PI;

    public static KitRecipe Make(SquareStuff of, string kind, int seed)
    {
        var (wide, deep) = kind switch { Stones => (1.1f, 0.8f), Log => (2.2f, 0.5f), Mat => (1.05f, 0.7f), Pot => (0.6f, 0.6f), _ => (0.55f, 0.55f) };
        var r = new KitRecipe(of.city, kind, BuildingRole.Furniture, false, wide, deep, seed);
        switch (kind)
        {
            case Stones: Rocks(r, of.rock ?? CityLooks.Stone, seed); break;
            case Log: Logged(r, of, seed); break;
            case Mat: Woven(r, of, seed); break;
            case Pot: Potted(r, of, seed); break;
            default: Basketed(r, of, seed); break;
        }
        return r;
    }

    static void Rocks(KitRecipe r, string look, int seed)
    {
        r.Begin(KitPart.Footing, look);
        int many = 1 + Of(seed, 1, 3);
        for (int k = 0; k < many; k++)
        {
            float size = (k == 0 ? 0.36f : 0.2f) * (0.75f + 0.7f * U(seed, 10 + k)), a = Round * U(seed, 20 + k), off = k == 0 ? 0f : 0.3f + 0.12f * U(seed, 30 + k);
            Rock(r, new Vector3(0.55f + Mathf.Cos(a) * off, 0f, 0.4f + Mathf.Sin(a) * off * 0.7f), size, look, seed + 7 * k);
        }
    }

    static void Rock(KitRecipe r, Vector3 at, float size, string look, int seed)
    {
        const int around = 6, up = 3;
        float high = size * (0.42f + 0.25f * U(seed, 40)), turn = Round * U(seed, 41);
        var way = Quaternion.Euler(0f, 360f * U(seed, 42), 0f);
        new Grown(r).Sheet(around, up, (i, j) =>
        {
            float a = turn + Round * (i % around) / around, ring = j == 0 ? 0.92f : j == 1 ? 1f : j == 2 ? 0.62f : 0f, lump = 0.78f + 0.44f * U(seed, 50 + i % around + 6 * j);
            float y = j == 0 ? -0.12f * size : j == 1 ? 0.45f * high : j == 2 ? high * (0.86f + 0.2f * U(seed, 80 + i % around)) : high;
            return at + way * new Vector3(Mathf.Cos(a) * ring * lump * size * 0.62f, y, Mathf.Sin(a) * ring * lump * size * 0.44f);
        }, (_, _) => look, true);
    }

    static void Logged(KitRecipe r, SquareStuff of, int seed)
    {
        r.Begin(KitPart.Beam, of.post);
        float half = 0.8f + 0.25f * U(seed, 1), thick = 0.17f + 0.05f * U(seed, 2), bend = 0.07f * (U(seed, 3) - 0.5f);
        var line = new Vector3[5];
        for (int k = 0; k < line.Length; k++)
        {
            float t = k / 2f - 1f;
            line[k] = new Vector3(1.1f + t * half, 0.05f + thick, 0.25f + bend * (1f - t * t) * 2f);
        }
        new Grown(r).Tube(line, t => thick * (1.05f - 0.16f * t), 8, (_, _) => of.post);
        foreach (float x in new[] { -0.6f, 0.62f }) Rock(r, new Vector3(1.1f + x * half, 0f, 0.13f), 0.24f, of.rock ?? CityLooks.Stone, seed + 5);
        r.Rest(new Vector3(1.1f, 0.05f + thick * 2f, 0.25f), 180f, false);
    }

    static void Woven(KitRecipe r, SquareStuff of, int seed)
    {
        r.Begin(KitPart.Panel, of.weave);
        const int strips = 5;
        for (int k = 0; k < strips; k++)
        {
            float x0 = 0.05f + 0.95f * k / strips, x1 = 0.05f + 0.95f * (k + 1) / strips, past = 0.03f * U(seed, k);
            r.Box(k % 2 == 1 ? of.rim : of.weave, new Vector3(x0, -0.03f, 0.05f - past), new Vector3(x1, 0.022f + 0.004f * (k % 2), 0.65f + past));
        }
    }

    static void Potted(KitRecipe r, SquareStuff of, int seed)
    {
        r.Begin(KitPart.Panel, of.clay);
        int many = 1 + Of(seed, 1, 2);
        for (int k = 0; k < many; k++)
        {
            float big = (k == 0 ? 1f : 0.66f) * (0.8f + 0.35f * U(seed, 5 + k)), belly = 0.19f * big, high = 0.46f * big * (0.85f + 0.4f * U(seed, 9 + k));
            var foot = new Vector3(k == 0 ? 0.24f : 0.5f, 0f, k == 0 ? 0.34f : 0.2f);
            Turned(r, foot, 10, (_, _) => of.clay, (-0.02f, belly * 0.62f), (high * 0.14f, belly * 0.82f), (high * 0.5f, belly), (high * 0.76f, belly * 0.8f), (high * 0.88f, belly * 0.52f), (high, belly * 0.66f), (high * 0.985f, belly * 0.5f), (high * 0.82f, belly * 0.42f));
            r.Add(SolidShape.Round, CityLooks.Opening, foot + Vector3.up * (high * 0.84f), new Vector3(belly * 0.86f, 0.01f, belly * 0.86f), Quaternion.identity);
        }
    }

    static void Basketed(KitRecipe r, SquareStuff of, int seed)
    {
        r.Begin(KitPart.Panel, of.weave);
        float wide = 0.17f + 0.06f * U(seed, 1), high = 0.2f + 0.12f * U(seed, 2);
        var foot = new Vector3(0.275f, 0f, 0.275f);
        Turned(r, foot, 10, (_, j) => j == 3 ? of.rim : of.weave, (-0.02f, wide * 0.76f), (high * 0.3f, wide * 0.9f), (high * 0.65f, wide), (high * 0.94f, wide * 1.04f), (high, wide * 1.08f), (high * 0.97f, wide * 0.94f), (high * 0.6f, wide * 0.86f));
        r.Add(SolidShape.Round, CityLooks.Opening, foot + Vector3.up * (high * 0.62f), new Vector3(wide * 1.76f, 0.01f, wide * 1.76f), Quaternion.identity);
    }
}
