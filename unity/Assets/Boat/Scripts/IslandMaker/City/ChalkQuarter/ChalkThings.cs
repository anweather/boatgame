using System;
using System.Collections.Generic;
using UnityEngine;

// What the chalk quarter's people make, use, sell and leave lying (docs/design/cities/chalk/furniture.md): furniture and tools as small recipes of their own, each with its front at z = 0 and its back at z = its depth, stood in a room by ChalkRoom or in the street by ChalkQuarterWorks; a shop's wares on its sill, its sign, a doorstep's clutter, the fire in a hearth, the mark of the white horse. Joined oak, heavy and square; ash for what moves; wool in white and blue; red only for what is the ship's or the hall's.
public static class ChalkThings
{
    const string White = ChalkParts.White, Flint = ChalkParts.Flint, Sarsen = ChalkParts.Sarsen, Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Grey = ChalkParts.GreyOak, Ash = ChalkParts.Ash, Iron = ChalkParts.Iron, Wool = ChalkParts.Wool, Blue = ChalkParts.Blue, Pale = ChalkParts.PaleBlue, Gold = ChalkParts.Gold, Linen = ChalkParts.Linen, Red = ChalkParts.Red, Straw = ChalkParts.Straw, Rope = ChalkParts.Rope, Clay = CityLooks.Cob;

    static float U(int seed, int k, int salt) => ChalkParts.U(seed, k, salt);

    public static KitRecipe Piece(string name, float wide, float deep, int seed, Action<KitRecipe> draw)
    {
        var r = new KitRecipe("chalk", name, BuildingRole.Street, true, wide, deep, seed);
        r.Begin(KitPart.Plank, Oak);
        draw(r);
        return r;
    }

    static void Box(KitRecipe r, string look, float x0, float y0, float z0, float x1, float y1, float z1) => r.Box(look, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));

    static void Round(KitRecipe r, string look, float x, float y, float z, float wide, float high) => r.Add(SolidShape.Round, look, new Vector3(x, y + high * 0.5f, z), new Vector3(wide, high, wide), Quaternion.identity);

    static void Dome(KitRecipe r, string look, float x, float y, float z, float wide, float high) => r.Add(SolidShape.Dome, look, new Vector3(x, y + high * 0.5f, z), new Vector3(wide, high, wide), Quaternion.identity);

    static void Laid(KitRecipe r, string look, Vector3 a, Vector3 b, float thick) => ChalkParts.Bar(r, look, a, b, thick);

    static void Legs(KitRecipe r, string look, float x0, float z0, float x1, float z1, float high, float thick, float splay = 0f)
    {
        foreach (int i in new[] { 0, 1 })
            foreach (int j in new[] { 0, 1 })
            {
                float x = i == 0 ? x0 + thick : x1 - thick, z = j == 0 ? z0 + thick : z1 - thick;
                ChalkParts.Bar(r, look, new Vector3(x + (i == 0 ? -splay : splay), 0f, z + (j == 0 ? -splay : splay)), new Vector3(x, high, z), thick, SolidShape.Box);
            }
    }

    public static void Fire(KitRecipe r, Vector3 at, int seed, float size = 1f)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = k * 1.26f + U(seed, k, 8701);
            var way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.26f * size;
            Laid(r, k % 2 == 0 ? Dark : CityLooks.Soot, at + way + Vector3.up * 0.04f, at - way * 0.4f + Vector3.up * 0.16f * size, 0.08f * size);
        }
        Dome(r, CityLooks.Ember, at.x, at.y, at.z, 0.34f * size, 0.1f * size);
        for (int k = 0; k < 6; k++)
        {
            float a = k * 1.05f, h = (0.3f - 0.03f * k + 0.1f * U(seed, k, 8702)) * size;
            var p = at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (0.03f + 0.018f * k) * size;
            r.Add(SolidShape.Cone, k < 2 ? CityLooks.HomeFlameHigh : CityLooks.HomeFlameLow, p + Vector3.up * (h * 0.5f + 0.06f), new Vector3(0.1f * size, h, 0.1f * size), Quaternion.Euler(6f * U(seed, k, 8703), 0f, 9f * (U(seed, k, 8704) - 0.5f)));
        }
    }

    static readonly Vector2[][] Strokes =
    {
        new Vector2[] { new(-66, 4), new(-46, 21), new(-33, 23), new(-16, 19), new(2, 18), new(15, 23), new(25, 31), new(38, 44) },
        new Vector2[] { new(37, 44), new(45, 42), new(57, 31) }, new Vector2[] { new(34, 45), new(36, 54) }, new Vector2[] { new(39, 45), new(44, 53) },
        new Vector2[] { new(13, 21), new(23, 13), new(35, 11), new(44, 3) }, new Vector2[] { new(6, 11), new(13, 3), new(10, -8) },
        new Vector2[] { new(-33, 21), new(-38, 11), new(-29, 3), new(-33, -8) }, new Vector2[] { new(-45, 14), new(-53, 7), new(-50, -4) },
    };

    public static void HorseMark(KitRecipe r, Vector3 at, float scale, Vector3 across, string look, float thick = 0.02f)
    {
        r.Begin(KitPart.Panel, look);
        var n = Vector3.Cross(across, Vector3.up).normalized;
        for (int s = 0; s < Strokes.Length; s++)
            for (int i = 1; i < Strokes[s].Length; i++)
            {
                Vector2 a = Strokes[s][i - 1], b = Strokes[s][i];
                ChalkParts.Slat(r, look, at + (across * a.x + Vector3.up * a.y) * scale - Vector3.up * scale * 20f, at + (across * b.x + Vector3.up * b.y) * scale - Vector3.up * scale * 20f, (s == 0 ? 6.4f : 3.2f) * scale, thick, n);
            }
    }

    public static void Ram(KitRecipe r, Vector3 at, float size, string look)
    {
        r.Begin(KitPart.Panel, look);
        r.Add(SolidShape.Dome, look, at + new Vector3(0f, 0.28f, 0f) * size, new Vector3(0.42f, 0.5f, 0.85f) * size, Quaternion.identity);
        r.Add(SolidShape.Box, look, at + new Vector3(0f, 0.12f, 0f) * size, new Vector3(0.34f, 0.26f, 0.78f) * size, Quaternion.identity);
        r.Add(SolidShape.Box, look, at + new Vector3(0f, 0.52f, -0.52f) * size, new Vector3(0.18f, 0.24f, 0.34f) * size, Quaternion.Euler(22f, 0f, 0f));
        foreach (int s in new[] { -1, 1 })
        {
            r.Add(SolidShape.Round, look, at + new Vector3(0.14f * s, 0.6f, -0.42f) * size, new Vector3(0.26f, 0.08f, 0.26f) * size, Quaternion.Euler(0f, 0f, 90f));
            foreach (float z in new[] { -0.28f, 0.28f }) r.Add(SolidShape.Box, look, at + new Vector3(0.11f * s, -0.12f, z) * size, new Vector3(0.09f, 0.34f, 0.09f) * size, Quaternion.identity);
        }
    }

    public static KitRecipe Settle(int seed, float wide = 1.7f) => Piece("oak settle", wide, 0.55f, seed, r =>
    {
        Box(r, Oak, 0f, 0.38f, 0.02f, wide, 0.46f, 0.5f);
        Box(r, Dark, 0.04f, 0.06f, 0.1f, wide - 0.04f, 0.38f, 0.46f);
        Box(r, Oak, 0f, 0f, 0.48f, wide, 1.42f, 0.55f);
        foreach (float x in new[] { 0f, wide - 0.07f }) Box(r, Dark, x, 0f, 0f, x + 0.07f, 1.3f, 0.5f);
        Box(r, U(seed, 1, 8711) < 0.5f ? Blue : Pale, 0.1f, 0.46f, 0.06f, wide - 0.1f, 0.51f, 0.44f);
        r.Rest(new Vector3(wide * 0.5f, 0.5f, 0.25f), 180f, RestPose.Seat, 2);
    });

    public static KitRecipe BoxBed(int seed, int takes = 2, string blanket = null)
    {
        blanket ??= U(seed, 1, 8712) < 0.4f ? Pale : U(seed, 1, 8712) < 0.75f ? Blue : Gold;
        const float w = 2.12f, d = 1.3f;
        return Piece("box bed", w, d, seed, r =>
        {
            Box(r, Dark, 0f, 0f, 0.05f, w, 0.38f, d);
            Box(r, Straw, 0.08f, 0.38f, 0.1f, w - 0.08f, 0.5f, d - 0.06f);
            Box(r, Wool, 0.1f, 0.5f, 0.1f, 0.5f, 0.62f, d - 0.12f);
            Box(r, blanket, 0.56f, 0.5f, 0.06f, w - 0.1f, 0.58f, d - 0.08f);
            Box(r, Linen, 0.56f, 0.505f, 0.05f, 0.78f, 0.59f, d - 0.08f);
            Box(r, Oak, 0f, 0f, d - 0.05f, w, 1.95f, d);
            Box(r, Oak, 0f, 1.88f, 0f, w, 1.98f, d);
            foreach (float x in new[] { 0f, w - 0.08f }) Box(r, Oak, x, 0f, 0f, x + 0.08f, 1.9f, d);
            Box(r, Dark, 0f, 1.7f, 0f, w, 1.9f, 0.05f);
            Box(r, Oak, 0.08f, 0.38f, 0f, 0.62f, 1.7f, 0.05f);
            Box(r, Dark, 0.17f, 0.9f, -0.012f, 0.53f, 1.3f, 0.01f);
            r.Rest(new Vector3(w * 0.5f, 0.58f, d * 0.5f), 90f, RestPose.Lying, takes);
        });
    }

    public static KitRecipe Cot(int seed, float wide = 1.9f, float deep = 0.82f, string blanket = null) => Piece(wide < 1.7f ? "child's bed" : "cot", wide, deep, seed, r =>
    {
        Legs(r, Oak, 0f, 0f, wide, deep, 0.36f, 0.09f);
        Box(r, Oak, 0f, 0.22f, 0f, wide, 0.34f, deep);
        Box(r, Straw, 0.05f, 0.34f, 0.04f, wide - 0.05f, 0.43f, deep - 0.04f);
        Box(r, Wool, 0.07f, 0.43f, 0.08f, 0.4f, 0.52f, deep - 0.08f);
        Box(r, blanket ?? (U(seed, 2, 8713) < 0.5f ? Pale : Wool), 0.44f, 0.43f, 0.01f, wide - 0.04f, 0.5f, deep - 0.01f);
        Box(r, Dark, 0f, 0.3f, 0f, 0.06f, 0.78f, deep);
        r.Rest(new Vector3(wide * 0.5f, 0.5f, deep * 0.5f), 90f, RestPose.Lying, 1);
    });

    public static KitRecipe Bunks(int seed) => Piece("bunks", 1.95f, 0.86f, seed, r =>
    {
        foreach (float x in new[] { 0f, 1.87f }) foreach (float z in new[] { 0f, 0.78f }) Box(r, Dark, x, 0f, z, x + 0.08f, 1.72f, z + 0.08f);
        foreach (float y in new[] { 0.32f, 1.12f })
        {
            Box(r, Oak, 0f, y - 0.08f, 0f, 1.95f, y, 0.86f);
            Box(r, Straw, 0.06f, y, 0.04f, 1.89f, y + 0.09f, 0.82f);
            Box(r, y < 1f ? Pale : Wool, 0.42f, y + 0.09f, 0.02f, 1.9f, y + 0.15f, 0.84f);
            r.Rest(new Vector3(0.97f, y + 0.14f, 0.43f), 90f, RestPose.Lying, 1);
        }
        for (int k = 0; k < 3; k++) Box(r, Ash, 1.45f, 0.44f + 0.28f * k, -0.04f, 1.8f, 0.48f + 0.28f * k, 0f);
    });

    public static KitRecipe Cradle(int seed) => Piece("cradle", 0.95f, 0.52f, seed, r =>
    {
        Box(r, Oak, 0.05f, 0.14f, 0.06f, 0.9f, 0.42f, 0.46f);
        Box(r, Wool, 0.1f, 0.42f, 0.1f, 0.86f, 0.47f, 0.42f);
        Box(r, Oak, 0.02f, 0.14f, 0.04f, 0.08f, 0.72f, 0.48f);
        foreach (float x in new[] { 0.16f, 0.78f }) Box(r, Dark, x, 0f, 0f, x + 0.06f, 0.14f, 0.52f);
        Box(r, Gold, 0.36f, 0.45f, 0.09f, 0.88f, 0.5f, 0.43f);
    });

    public static KitRecipe Table(int seed, float wide, float deep, string on = "supper") => Piece("trestle table", wide, deep, seed, r =>
    {
        Box(r, Oak, 0f, 0.7f, 0f, wide, 0.77f, deep);
        foreach (float x in new[] { wide * 0.16f, wide * 0.84f })
            foreach (float s in new[] { -0.28f, 0.28f }) ChalkParts.Bar(r, Ash, new Vector3(x + s * 0.3f, 0f, deep * 0.5f + s * deep), new Vector3(x, 0.7f, deep * 0.5f + s * 0.3f), 0.07f, SolidShape.Box);
        ChalkParts.Bar(r, Ash, new Vector3(wide * 0.16f, 0.35f, deep * 0.5f), new Vector3(wide * 0.84f, 0.35f, deep * 0.5f), 0.06f, SolidShape.Box);
        if (on != "supper") return;
        int bowls = Mathf.Max(1, Mathf.RoundToInt(wide / 0.55f));
        for (int k = 0; k < bowls; k++) r.Handled(HandWords.Cup, () => Round(r, k % 2 == 0 ? White : Clay, wide * (k + 0.5f) / bowls, 0.77f, deep * (k % 2 == 0 ? 0.24f : 0.76f), 0.2f, 0.06f));
        Round(r, Clay, wide * 0.42f, 0.77f, deep * 0.5f, 0.15f, 0.24f);
        r.Handled(HandWords.Bread, () => Dome(r, CityLooks.OchreBoard, wide * 0.64f, 0.77f, deep * 0.5f, 0.28f, 0.13f));
        r.Handled(HandWords.Cup, () => Round(r, White, wide * 0.24f, 0.77f, deep * 0.52f, 0.06f, 0.14f));
    });

    public static KitRecipe Stool(int seed) => Piece("stool", 0.42f, 0.36f, seed, r =>
    {
        Box(r, Oak, 0f, 0.4f, 0f, 0.42f, 0.46f, 0.36f);
        Legs(r, Ash, 0.05f, 0.04f, 0.37f, 0.32f, 0.4f, 0.05f, 0.03f);
        r.Rest(new Vector3(0.21f, 0.46f, 0.18f), 180f, RestPose.Seat);
    });

    public static KitRecipe Form(int seed, float wide = 1.5f) => Piece("oak form", wide, 0.34f, seed, r =>
    {
        Box(r, Oak, 0f, 0.41f, 0f, wide, 0.47f, 0.34f);
        foreach (float x in new[] { wide * 0.14f, wide * 0.86f }) Box(r, Ash, x - 0.04f, 0f, 0.04f, x + 0.04f, 0.41f, 0.3f);
        r.Rest(new Vector3(wide * 0.5f, 0.47f, 0.17f), 180f, RestPose.Seat, 2);
    });

    public static KitRecipe Hutch(int seed, float wide = 1.1f) => Piece("oak hutch", wide, 0.5f, seed, r =>
    {
        foreach (float x in new[] { 0f, wide - 0.1f }) foreach (float z in new[] { 0f, 0.4f }) Box(r, Dark, x, 0f, z, x + 0.1f, 0.9f, z + 0.1f);
        Box(r, Oak, 0.04f, 0.32f, 0.04f, wide - 0.04f, 0.86f, 0.46f);
        Box(r, Dark, -0.02f, 0.86f, -0.02f, wide + 0.02f, 0.92f, 0.5f);
        Box(r, Iron, wide * 0.5f - 0.05f, 0.62f, 0.02f, wide * 0.5f + 0.05f, 0.76f, 0.05f);
        if (U(seed, 3, 8714) < 0.6f) Round(r, Clay, wide * 0.25f, 0.92f, 0.25f, 0.18f, 0.22f);
        else Box(r, Wool, wide * 0.15f, 0.92f, 0.1f, wide * 0.6f, 1.02f, 0.4f);
    });

    public static KitRecipe Dresser(int seed, float wide = 1.3f) => Piece("dresser", wide, 0.42f, seed, r =>
    {
        Box(r, Oak, 0f, 0f, 0.02f, wide, 0.84f, 0.42f);
        Box(r, Dark, -0.02f, 0.84f, 0f, wide + 0.02f, 0.9f, 0.42f);
        foreach (float x in new[] { 0f, wide - 0.05f }) Box(r, Oak, x, 0.9f, 0.2f, x + 0.05f, 1.85f, 0.42f);
        foreach (float y in new[] { 1.28f, 1.62f }) Box(r, Oak, 0f, y, 0.2f, wide, y + 0.03f, 0.42f);
        int n = Mathf.RoundToInt(wide / 0.27f);
        for (int k = 0; k < n; k++)
        {
            float x = wide * (k + 0.5f) / n;
            r.Add(SolidShape.Round, k % 3 == 0 ? Pale : White, new Vector3(x, 1.43f, 0.36f), new Vector3(0.22f, 0.03f, 0.22f), Quaternion.Euler(78f, 0f, 0f));
            if (k % 2 == 0) Round(r, Clay, x, 1.65f, 0.31f, 0.12f, 0.15f);
            Round(r, k % 2 == 0 ? White : Clay, x, 0.9f, 0.24f, 0.14f, 0.08f);
        }
        foreach (float x in new[] { wide * 0.27f, wide * 0.73f }) Box(r, Dark, x - wide * 0.2f, 0.12f, 0.005f, x + wide * 0.2f, 0.74f, 0.03f);
    });

    public static KitRecipe WaterJar(int seed) => Piece("water jar", 0.56f, 0.56f, seed, r =>
    {
        Round(r, Oak, 0.28f, 0f, 0.28f, 0.5f, 0.1f);
        Round(r, Clay, 0.28f, 0.1f, 0.28f, 0.44f, 0.52f);
        Round(r, Clay, 0.28f, 0.62f, 0.28f, 0.28f, 0.1f);
        Round(r, Oak, 0.28f, 0.72f, 0.28f, 0.34f, 0.03f);
    });

    public static KitRecipe Logs(int seed) => Piece("wood pile", 0.9f, 0.42f, seed, r =>
    {
        for (int j = 0; j < 3; j++)
            for (int k = 0; k < 5 - j; k++) r.Add(SolidShape.Round, (j + k) % 2 == 0 ? Dark : Ash, new Vector3(0.12f + 0.08f * j + 0.165f * k, 0.08f + 0.14f * j, 0.21f), new Vector3(0.16f, 0.38f, 0.16f), Quaternion.Euler(90f, 0f, 0f));
    });

    public static KitRecipe Rug(int seed, float wide = 1.7f, float deep = 1.1f) => Piece("wool rug", wide, deep, seed, r =>
    {
        string a = U(seed, 1, 8715) < 0.5f ? Blue : Pale, b = U(seed, 2, 8715) < 0.6f ? Wool : Gold;
        Box(r, a, 0f, 0f, 0f, wide, 0.018f, deep);
        for (int k = 0; k < 4; k++) Box(r, k % 2 == 0 ? b : Linen, wide * (0.08f + 0.22f * k), 0.018f, 0.06f, wide * (0.2f + 0.22f * k), 0.024f, deep - 0.06f);
    });

    public static KitRecipe Loom(int seed, string cloth) => Piece("oak loom", 1.8f, 1.5f, seed, r =>
    {
        foreach (float x in new[] { 0f, 1.68f })
        {
            Box(r, Oak, x, 0f, 0.35f, x + 0.12f, 1.9f, 0.49f);
            Box(r, Oak, x, 0f, 1.35f, x + 0.12f, 1.5f, 1.49f);
            Box(r, Oak, x, 0.62f, 0.35f, x + 0.12f, 0.74f, 1.49f);
        }
        Laid(r, Oak, new Vector3(0f, 0.8f, 0.42f), new Vector3(1.8f, 0.8f, 0.42f), 0.16f);
        Laid(r, Oak, new Vector3(0f, 1.4f, 1.42f), new Vector3(1.8f, 1.4f, 1.42f), 0.2f);
        Box(r, Dark, 0f, 1.8f, 0.36f, 1.8f, 1.92f, 0.48f);
        ChalkParts.Slat(r, cloth, new Vector3(0.9f, 0.82f, 0.42f), new Vector3(0.9f, 0.98f, 0.82f), 1.4f, 0.02f, Vector3.up);
        for (int k = 0; k < 12; k++) ChalkParts.Bar(r, Linen, new Vector3(0.22f + 0.123f * k, 0.98f, 0.82f), new Vector3(0.22f + 0.123f * k, 1.45f, 1.4f), 0.014f, SolidShape.Box);
        foreach (float z in new[] { 0.86f, 0.98f }) Box(r, Ash, 0.16f, 0.72f, z, 1.64f, 1.3f, z + 0.03f);
        Box(r, cloth, 0.3f, 0.5f, 0.38f, 1.5f, 0.72f, 0.6f);
        Box(r, Oak, 0.25f, 0.42f, 0f, 1.55f, 0.48f, 0.28f);
        foreach (float x in new[] { 0.32f, 1.42f }) Box(r, Ash, x, 0f, 0.05f, x + 0.07f, 0.42f, 0.24f);
        r.Rest(new Vector3(0.9f, 0.48f, 0.14f), 0f, RestPose.Seat);
    });

    public static KitRecipe Wheel(int seed) => Piece("spinning wheel", 1.05f, 0.55f, seed, r =>
    {
        for (int k = 0; k < 10; k++)
        {
            float a = k * 0.6283f, b = a + 0.6283f;
            var c = new Vector3(0.36f, 0.72f, 0.27f);
            ChalkParts.Bar(r, Oak, c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.34f, c + new Vector3(Mathf.Cos(b), Mathf.Sin(b), 0f) * 0.34f, 0.05f, SolidShape.Box);
            if (k % 2 == 0) ChalkParts.Bar(r, Ash, c, c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.33f, 0.025f, SolidShape.Box);
        }
        ChalkParts.Slat(r, Oak, new Vector3(0.1f, 0.3f, 0.27f), new Vector3(1f, 0.5f, 0.27f), 0.16f, 0.06f, Vector3.up);
        foreach (var (x, z) in new[] { (0.12f, 0.08f), (0.12f, 0.46f), (0.95f, 0.27f) }) ChalkParts.Bar(r, Ash, new Vector3(x, 0f, z), new Vector3(x * 0.85f + 0.08f, 0.4f, 0.27f), 0.045f);
        ChalkParts.Bar(r, Ash, new Vector3(0.95f, 0.48f, 0.27f), new Vector3(0.95f, 1.15f, 0.27f), 0.04f);
        Dome(r, Wool, 0.95f, 1.02f, 0.27f, 0.2f, 0.3f);
    });

    public static KitRecipe CiderPress(int seed) => Piece("cider press", 1.5f, 1.2f, seed, r =>
    {
        Box(r, Sarsen, 0.1f, 0f, 0.1f, 1.4f, 0.4f, 1.1f);
        foreach (float x in new[] { 0f, 1.32f }) Box(r, Oak, x, 0f, 0.5f, x + 0.18f, 2.05f, 0.7f);
        Box(r, Dark, 0f, 1.75f, 0.46f, 1.5f, 2.05f, 0.74f);
        Laid(r, Ash, new Vector3(0.75f, 1.0f, 0.6f), new Vector3(0.75f, 2.2f, 0.6f), 0.15f);
        Laid(r, Ash, new Vector3(0.1f, 1.32f, 0.2f), new Vector3(1.4f, 1.32f, 1f), 0.07f);
        for (int k = 0; k < 4; k++) Box(r, k % 2 == 0 ? Straw : CityLooks.OchreBoard, 0.35f, 0.4f + 0.14f * k, 0.25f, 1.15f, 0.53f + 0.14f * k, 0.95f);
        Box(r, Oak, 0.3f, 0.96f, 0.2f, 1.2f, 1.04f, 1f);
        Round(r, Oak, 0.75f, 0f, 0f, 0.5f, 0.34f);
    });

    public static KitRecipe CheeseShelves(int seed, float wide = 1.8f) => Piece("cheese shelves", wide, 0.45f, seed, r =>
    {
        foreach (float x in new[] { 0f, wide - 0.12f }) Box(r, White, x, 0f, 0f, x + 0.12f, 1.9f, 0.45f);
        int n = Mathf.RoundToInt((wide - 0.3f) / 0.36f);
        for (int j = 0; j < 4; j++)
        {
            float y = 0.24f + 0.44f * j;
            Box(r, Oak, 0.12f, y, 0f, wide - 0.12f, y + 0.05f, 0.45f);
            for (int k = 0; k < n; k++) if (U(seed, j * 9 + k, 8716) < 0.88f) r.Handled(HandWords.Cheese, () => Round(r, U(seed, j * 9 + k, 8717) < 0.5f ? CityLooks.OchreBoard : Gold, 0.3f + (wide - 0.6f) * k / Mathf.Max(1f, n - 1f), y + 0.05f, 0.23f, 0.31f, 0.13f + 0.08f * U(seed, k, 8718)));
        }
    });

    public static KitRecipe Bench(int seed, string trade, float wide = 1.9f) => Piece("workbench, " + trade, wide, 0.72f, seed, r =>
    {
        Box(r, Oak, 0f, 0.76f, 0f, wide, 0.88f, 0.72f);
        Legs(r, Dark, 0f, 0f, wide, 0.72f, 0.76f, 0.13f);
        Box(r, Grey, 0.1f, 0.22f, 0.08f, wide - 0.1f, 0.26f, 0.64f);
        switch (trade)
        {
            case "caulker":
                for (int k = 0; k < 4; k++) Round(r, Rope, 0.3f + 0.4f * k, 0.88f, 0.4f, 0.26f, 0.12f);
                foreach (float x in new[] { 0.4f, 0.9f }) { Laid(r, Oak, new Vector3(x, 0.98f, 0.12f), new Vector3(x + 0.28f, 0.98f, 0.12f), 0.12f); Laid(r, Ash, new Vector3(x + 0.14f, 0.94f, 0.12f), new Vector3(x + 0.14f, 0.94f, 0.5f), 0.04f); }
                break;
            case "sawyer":
                Box(r, Iron, 0.2f, 0.9f, 0.3f, 1.6f, 0.92f, 0.48f);
                foreach (float x in new[] { 0.16f, 1.6f }) Laid(r, Ash, new Vector3(x, 0.9f, 0.1f), new Vector3(x, 0.9f, 0.6f), 0.06f);
                break;
            case "trenail maker":
                for (int k = 0; k < 14; k++) Laid(r, k % 3 == 0 ? Oak : Ash, new Vector3(0.12f + 0.08f * k, 0.91f, 0.2f), new Vector3(0.12f + 0.08f * k, 0.91f, 0.55f), 0.045f);
                ChalkParts.Basket(r, new Vector3(wide - 0.28f, 0.88f, 0.36f), 0.36f, 0.26f, Ash);
                break;
            case "master framer":
                Ship(r, new Vector3(wide * 0.5f, 0.9f, 0.36f), 1.1f);
                break;
            case "candle maker":
                Box(r, Iron, 0.15f, 0.88f, 0.15f, 0.75f, 1.05f, 0.57f);
                for (int k = 0; k < 7; k++) Round(r, Wool, 0.95f + 0.12f * k, 0.88f, 0.36f + 0.1f * (k % 2), 0.06f, 0.2f + 0.04f * (k % 3));
                break;
            case "glover":
                for (int k = 0; k < 4; k++) { Box(r, k % 2 == 0 ? CityLooks.OchreBoard : Gold, 0.2f + 0.4f * k, 0.88f, 0.2f, 0.44f + 0.4f * k, 0.91f, 0.55f); Round(r, Ash, 0.32f + 0.4f * k, 0.88f, 0.62f, 0.07f, 0.34f); }
                break;
            case "tailor":
                Box(r, Blue, 0.1f, 0.88f, 0.1f, wide * 0.6f, 0.92f, 0.65f);
                for (int k = 0; k < 4; k++) Laid(r, new[] { Pale, Wool, Gold, Blue }[k], new Vector3(wide * 0.66f, 0.95f + 0.02f * k, 0.12f + 0.14f * k), new Vector3(wide - 0.06f, 0.95f + 0.02f * k, 0.12f + 0.14f * k), 0.13f);
                break;
            case "map maker":
                Box(r, Linen, 0.2f, 0.88f, 0.08f, 1.3f, 0.89f, 0.64f);
                foreach (var (a, b) in new[] { (0.35f, 0.3f), (0.7f, 0.45f), (1.05f, 0.24f) }) Box(r, ChalkParts.Hedge, a, 0.89f, b, a + 0.16f, 0.896f, b + 0.12f);
                for (int k = 0; k < 5; k++) Laid(r, Linen, new Vector3(1.4f, 0.93f + 0.05f * (k / 3), 0.12f + 0.11f * k), new Vector3(1.84f, 0.93f + 0.05f * (k / 3), 0.12f + 0.11f * k), 0.09f);
                break;
            case "wool grader":
            case "wool merchant":
                for (int k = 0; k < 4; k++) Dome(r, k == 3 ? Grey : Wool, 0.28f + 0.44f * k, 0.88f, 0.36f, 0.4f, 0.18f);
                break;
            case "herb woman":
                for (int k = 0; k < 6; k++) Round(r, k % 3 == 0 ? Pale : Clay, 0.18f + 0.3f * k, 0.88f, 0.25f + 0.2f * (k % 2), 0.15f, 0.12f + 0.12f * U(seed, k, 8719));
                break;
            case "chandler":
                Round(r, Rope, 0.3f, 0.88f, 0.36f, 0.42f, 0.18f);
                Round(r, Iron, 0.85f, 0.88f, 0.36f, 0.24f, 0.3f);
                Box(r, Oak, 1.15f, 0.88f, 0.2f, 1.7f, 1.06f, 0.55f);
                break;
            default:
                for (int k = 0; k < 4; k++) Laid(r, k % 2 == 0 ? Iron : Ash, new Vector3(0.2f + 0.4f * k, 0.9f, 0.15f), new Vector3(0.36f + 0.4f * k, 0.9f, 0.56f), 0.045f);
                Box(r, Oak, wide - 0.5f, 0.88f, 0.2f, wide - 0.15f, 1.02f, 0.5f);
                break;
        }
    });

    public static void Ship(KitRecipe r, Vector3 at, float length)
    {
        r.Begin(KitPart.Plank, Oak);
        ChalkParts.Slat(r, Oak, at + new Vector3(-length * 0.4f, 0.02f, 0f), at + new Vector3(length * 0.4f, 0.02f, 0f), 0.04f, 0.04f, Vector3.up);
        for (int k = 0; k < 9; k++)
        {
            float s = k / 8f * 2f - 1f, half = length * 0.13f * Mathf.Sqrt(Mathf.Max(0.02f, 1f - s * s * 0.92f)), high = length * (0.16f + 0.06f * s * s);
            foreach (int e in new[] { -1, 1 })
            {
                var p = at + new Vector3(s * length * 0.42f, 0.03f, 0f);
                ChalkParts.Bar(r, Ash, p, p + new Vector3(0f, high * 0.35f, e * half * 0.9f), 0.022f, SolidShape.Box);
                ChalkParts.Bar(r, Ash, p + new Vector3(0f, high * 0.35f, e * half * 0.9f), p + new Vector3(0f, high, e * half), 0.022f, SolidShape.Box);
            }
        }
        foreach (int k in new[] { -1, 0, 1 }) ChalkParts.Bar(r, Ash, at + new Vector3(k * length * 0.22f, 0.03f, 0f), at + new Vector3(k * length * 0.22f, length * (0.62f - 0.06f * Mathf.Abs(k)), 0f), 0.025f);
        ChalkParts.Slat(r, Linen, at + new Vector3(0f, length * 0.26f, 0.02f), at + new Vector3(0f, length * 0.52f, 0.02f), length * 0.24f, 0.01f, Vector3.forward);
    }

    public static KitRecipe Oven(int seed) => Piece("bread oven", 1.7f, 1.35f, seed, r =>
    {
        Box(r, Flint, 0f, 0f, 0.1f, 1.7f, 0.75f, 1.35f);
        Dome(r, White, 0.85f, 0.75f, 0.74f, 1.22f, 0.95f);
        Box(r, Sarsen, 0.5f, 0.75f, 0.06f, 1.2f, 1.36f, 0.4f);
        Box(r, CityLooks.Soot, 0.64f, 0.78f, 0.03f, 1.06f, 1.2f, 0.08f);
        Box(r, CityLooks.HomeFlameHigh, 0.7f, 0.79f, 0.01f, 1f, 0.93f, 0.05f);
        Box(r, Sarsen, 0.4f, 0.72f, -0.12f, 1.3f, 0.78f, 0.12f);
        Laid(r, Ash, new Vector3(1.6f, 0.02f, 0f), new Vector3(1.55f, 1.9f, 0.18f), 0.05f);
    });

    public static KitRecipe DoughTrough(int seed) => Piece("dough trough", 1.4f, 0.6f, seed, r =>
    {
        Legs(r, Ash, 0f, 0f, 1.4f, 0.6f, 0.5f, 0.08f, 0.02f);
        Box(r, Oak, 0f, 0.5f, 0f, 1.4f, 0.8f, 0.6f);
        for (int k = 0; k < 4; k++) Dome(r, Linen, 0.2f + 0.33f * k, 0.8f, 0.3f, 0.3f, 0.12f);
    });

    public static KitRecipe Casks(int seed, int count = 3) => Piece("casks", 0.72f * count, 0.95f, seed, r =>
    {
        Box(r, Dark, 0f, 0.1f, 0.15f, 0.72f * count, 0.24f, 0.28f);
        Box(r, Dark, 0f, 0.1f, 0.68f, 0.72f * count, 0.24f, 0.81f);
        for (int k = 0; k < count; k++)
        {
            float x = 0.36f + 0.72f * k;
            r.Add(SolidShape.Round, Oak, new Vector3(x, 0.55f, 0.48f), new Vector3(0.58f, 0.92f, 0.58f), Quaternion.Euler(90f, 0f, 0f));
            r.Add(SolidShape.Round, Oak, new Vector3(x, 0.55f, 0.48f), new Vector3(0.66f, 0.46f, 0.66f), Quaternion.Euler(90f, 0f, 0f));
            foreach (float z in new[] { 0.14f, 0.82f }) r.Add(SolidShape.Round, Iron, new Vector3(x, 0.55f, z), new Vector3(0.62f, 0.05f, 0.62f), Quaternion.Euler(90f, 0f, 0f));
            Laid(r, Ash, new Vector3(x, 0.36f, 0.02f), new Vector3(x, 0.36f, -0.1f), 0.05f);
        }
    });

    public static KitRecipe HalfBarrel(int seed) => Piece("barrel in its hoops", 0.95f, 0.95f, seed, r =>
    {
        for (int k = 0; k < 11; k++)
        {
            float a = k * 0.5712f;
            var foot = new Vector3(0.475f + 0.27f * Mathf.Cos(a), 0f, 0.475f + 0.27f * Mathf.Sin(a));
            var head = new Vector3(0.475f + 0.42f * Mathf.Cos(a), 0.92f, 0.475f + 0.42f * Mathf.Sin(a));
            ChalkParts.Slat(r, k % 2 == 0 ? Oak : CityLooks.FreshPlank, foot, head, 0.17f, 0.03f, head - new Vector3(0.475f, 0.92f, 0.475f));
        }
        Round(r, Iron, 0.475f, 0.2f, 0.475f, 0.66f, 0.05f);
    });

    public static KitRecipe Anvil(int seed) => Piece("anvil", 0.75f, 0.6f, seed, r =>
    {
        Round(r, Dark, 0.375f, 0f, 0.3f, 0.52f, 0.52f);
        Box(r, Iron, 0.2f, 0.52f, 0.2f, 0.55f, 0.62f, 0.4f);
        Box(r, Iron, 0.08f, 0.66f, 0.19f, 0.6f, 0.82f, 0.41f);
        r.Add(SolidShape.Cone, Iron, new Vector3(0.7f, 0.75f, 0.3f), new Vector3(0.16f, 0.26f, 0.16f), Quaternion.Euler(0f, 0f, -90f));
        Laid(r, Ash, new Vector3(0.16f, 0.85f, 0.1f), new Vector3(0.5f, 0.85f, 0.42f), 0.04f);
    });

    public static KitRecipe Vat(int seed, string dye) => Piece("dye vat", 1.5f, 1.5f, seed, r =>
    {
        Round(r, Oak, 0.75f, 0f, 0.75f, 1.42f, 0.86f);
        Round(r, dye, 0.75f, 0.86f, 0.75f, 1.26f, 0.02f);
        for (int k = 0; k < 14; k++)
        {
            float a = k * 0.4488f;
            r.Add(SolidShape.Box, k % 2 == 0 ? Oak : Grey, new Vector3(0.75f + 0.69f * Mathf.Cos(a), 0.47f, 0.75f + 0.69f * Mathf.Sin(a)), new Vector3(0.1f, 0.94f, 0.32f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
        }
        foreach (float y in new[] { 0.2f, 0.7f }) Round(r, Iron, 0.75f, y, 0.75f, 1.52f, 0.05f);
        Laid(r, Ash, new Vector3(0.6f, 0.5f, 0.6f), new Vector3(1.3f, 1.7f, 1.0f), 0.05f);
    });

    public static KitRecipe Rack(int seed, string what, float wide = 1.4f) => Piece("rack of " + what, wide, 0.3f, seed, r =>
    {
        Box(r, Dark, 0f, 1.62f, 0.22f, wide, 1.72f, 0.3f);
        int n = Mathf.Max(3, Mathf.RoundToInt(wide / 0.2f));
        for (int k = 0; k < n; k++)
        {
            float x = wide * (k + 0.5f) / n, u = U(seed, k, 8721);
            switch (what)
            {
                case "oars": if (k % 2 == 0) { Laid(r, Ash, new Vector3(x, 0.02f, 0.12f), new Vector3(x, 1.95f, 0.25f), 0.05f); Box(r, k % 4 == 0 ? Pale : Ash, x - 0.07f, 1.5f, 0.2f, x + 0.07f, 2.05f, 0.24f); } break;
                case "saws": if (k % 2 == 0) Box(r, Iron, x - 0.09f, 0.75f, 0.2f, x + 0.09f, 1.6f, 0.215f); break;
                case "tools": Laid(r, k % 2 == 0 ? Ash : Oak, new Vector3(x, 1.05f + 0.2f * u, 0.19f), new Vector3(x, 1.62f, 0.2f), 0.035f); Box(r, Iron, x - 0.06f, 0.95f + 0.2f * u, 0.16f, x + 0.06f, 1.08f + 0.2f * u, 0.22f); break;
                case "herbs": r.Add(SolidShape.Cone, k % 3 == 0 ? Pale : k % 3 == 1 ? ChalkParts.Greens : ChalkParts.Hedge, new Vector3(x, 1.42f, 0.18f), new Vector3(0.16f, 0.4f, 0.16f), Quaternion.identity); break;
                case "nets": ChalkParts.Slat(r, CityLooks.Net, new Vector3(x, 1.6f, 0.18f), new Vector3(x + 0.05f, 0.6f + 0.3f * u, 0.14f), 0.2f, 0.05f, Vector3.back); break;
                case "ropes": r.Handled(HandWords.Rope, () => Round(r, Rope, x, 1.18f, 0.17f, 0.17f, 0.42f)); break;
                case "thread": for (int j = 0; j < 5; j++) Laid(r, new[] { Blue, Pale, Wool, Gold, Linen, Pale }[(k + j * 2) % 6], new Vector3(x - 0.06f, 0.75f + 0.2f * j, 0.2f), new Vector3(x + 0.06f, 0.75f + 0.2f * j, 0.2f), 0.13f); break;
                case "lamps": r.Handled(HandWords.Lamp, () => { Round(r, White, x, 1.3f, 0.17f, 0.13f, 0.05f); Round(r, Iron, x, 1.35f, 0.17f, 0.11f, 0.2f); }); break;
                case "coats": ChalkParts.Slat(r, new[] { Blue, Grey, Pale, Wool }[k % 4], new Vector3(x, 1.6f, 0.17f), new Vector3(x, 0.7f + 0.25f * u, 0.15f), 0.19f, 0.09f, Vector3.back); break;
                case "crooks": if (k % 2 == 0) { Laid(r, Ash, new Vector3(x, 0.02f, 0.14f), new Vector3(x, 1.8f, 0.22f), 0.035f); r.Add(SolidShape.Round, Grey, new Vector3(x + 0.07f, 1.8f, 0.22f), new Vector3(0.17f, 0.04f, 0.17f), Quaternion.Euler(90f, 0f, 0f)); } break;
                case "shears": Laid(r, Iron, new Vector3(x - 0.04f, 1.2f, 0.19f), new Vector3(x, 1.55f, 0.19f), 0.03f); Laid(r, Iron, new Vector3(x + 0.04f, 1.2f, 0.19f), new Vector3(x, 1.55f, 0.19f), 0.03f); break;
                case "hams": r.Add(SolidShape.Cone, CityLooks.Smoked, new Vector3(x, 1.36f, 0.18f), new Vector3(0.18f, 0.42f, 0.18f), Quaternion.identity); break;
                case "pipes": Laid(r, k % 2 == 0 ? Ash : Dark, new Vector3(x, 1.0f + 0.07f * k, 0.19f), new Vector3(x, 1.6f, 0.19f), 0.04f); break;
                case "bells": r.Handled(HandWords.Bell, () => r.Add(SolidShape.Cone, Gold, new Vector3(x, 1.4f, 0.17f), new Vector3(0.12f + 0.05f * u, 0.18f + 0.06f * u, 0.12f + 0.05f * u), Quaternion.identity)); break;
                default: Box(r, Iron, x - 0.04f, 1.1f, 0.17f, x + 0.04f, 1.6f, 0.21f); break;
            }
        }
    });

    public static KitRecipe Heap(int seed, string what) => Piece("heap of " + what, 1f, 0.8f, seed, r =>
    {
        switch (what)
        {
            case "fleeces": for (int k = 0; k < 6; k++) Dome(r, k == 4 ? Grey : Wool, 0.24f + 0.26f * (k % 3), 0.18f * (k / 3), 0.24f + 0.3f * (k % 2), 0.52f, 0.26f); break;
            case "baskets": ChalkParts.Basket(r, new Vector3(0.28f, 0f, 0.4f), 0.5f, 0.38f, Wool); ChalkParts.Basket(r, new Vector3(0.75f, 0f, 0.35f), 0.42f, 0.3f); ChalkParts.Basket(r, new Vector3(0.75f, 0.3f, 0.35f), 0.4f, 0.3f, Pale); break;
            case "pots": for (int k = 0; k < 4; k++) Round(r, k % 2 == 0 ? Clay : White, 0.25f + 0.4f * (k % 2), 0f, 0.22f + 0.36f * (k / 2), 0.32f, 0.36f + 0.1f * (k % 3)); break;
            case "crab pots": for (int k = 0; k < 2; k++) Pot(r, new Vector3(0.5f, 0.42f * k, 0.4f), 0.66f); break;
            case "rope": for (int k = 0; k < 3; k++) Round(r, Rope, 0.5f + 0.03f * k, 0.13f * k, 0.4f, 0.74f - 0.08f * k, 0.13f); break;
            case "sacks": ChalkParts.Sack(r, new Vector3(0.28f, 0f, 0.4f), 0.5f, 0.62f, 0.42f, Linen, 10f, seed); ChalkParts.Sack(r, new Vector3(0.76f, 0f, 0.42f), 0.46f, 0.56f, 0.42f, CityLooks.OchreBoard, -14f, seed + 1); break;
            case "lamb": Hurdles(r, 1f, 0.8f); Dome(r, Wool, 0.5f, 0.1f, 0.4f, 0.44f, 0.24f); Box(r, Flint, 0.26f, 0.2f, 0.36f, 0.36f, 0.32f, 0.46f); Box(r, Straw, 0.08f, 0f, 0.08f, 0.92f, 0.06f, 0.72f); break;
            case "wheel": r.Add(SolidShape.Round, Oak, new Vector3(0.5f, 0.52f, 0.55f), new Vector3(1.02f, 0.09f, 1.02f), Quaternion.Euler(78f, 0f, 0f)); r.Add(SolidShape.Round, Dark, new Vector3(0.5f, 0.52f, 0.52f), new Vector3(0.24f, 0.2f, 0.24f), Quaternion.Euler(78f, 0f, 0f)); break;
            case "chest": Box(r, Dark, 0.05f, 0f, 0.15f, 0.95f, 0.45f, 0.65f); Box(r, Oak, 0.03f, 0.45f, 0.13f, 0.97f, 0.6f, 0.67f); foreach (float x in new[] { 0.2f, 0.74f }) Box(r, Iron, x, 0f, 0.11f, x + 0.08f, 0.62f, 0.69f); break;
            case "scales": Laid(r, Iron, new Vector3(0.5f, 0f, 0.4f), new Vector3(0.5f, 1.3f, 0.4f), 0.06f); Laid(r, Iron, new Vector3(0.1f, 1.26f, 0.4f), new Vector3(0.9f, 1.32f, 0.4f), 0.05f); foreach (float x in new[] { 0.1f, 0.9f }) { Laid(r, Rope, new Vector3(x, 1.28f, 0.4f), new Vector3(x, 0.7f, 0.4f), 0.02f); Round(r, Gold, x, 0.66f, 0.4f, 0.34f, 0.04f); } break;
            case "horse board": Box(r, Flint, 0f, 0.7f, 0.7f, 1f, 1.5f, 0.75f); HorseMark(r, new Vector3(0.5f, 1.1f, 0.69f), 0.0068f, Vector3.right, White, 0.012f); Legs(r, Ash, 0f, 0.5f, 1f, 0.8f, 0.72f, 0.05f); break;
            case "harpoon": Laid(r, Ash, new Vector3(0.1f, 0.05f, 0.6f), new Vector3(0.9f, 1.8f, 0.72f), 0.045f); r.Add(SolidShape.Cone, Iron, new Vector3(0.95f, 1.92f, 0.73f), new Vector3(0.09f, 0.28f, 0.09f), Quaternion.Euler(0f, 0f, -25f)); Round(r, Rope, 0.4f, 0f, 0.35f, 0.5f, 0.2f); Dome(r, White, 0.8f, 0f, 0.25f, 0.34f, 0.2f); break;
            case "figurehead": Box(r, Dark, 0.3f, 0f, 0.3f, 0.7f, 0.2f, 0.7f); ChalkParts.Slat(r, White, new Vector3(0.5f, 0.15f, 0.6f), new Vector3(0.5f, 1.15f, 0.32f), 0.24f, 0.36f, Vector3.back); ChalkParts.Slat(r, White, new Vector3(0.5f, 1.22f, 0.42f), new Vector3(0.5f, 0.92f, 0.02f), 0.2f, 0.22f, Vector3.up); foreach (float x in new[] { 0.44f, 0.56f }) r.Add(SolidShape.Cone, White, new Vector3(x, 1.34f, 0.4f), new Vector3(0.07f, 0.18f, 0.07f), Quaternion.identity); ChalkParts.Slat(r, Red, new Vector3(0.5f, 0.4f, 0.74f), new Vector3(0.5f, 1.28f, 0.52f), 0.09f, 0.14f, Vector3.back); break;
            case "dummy": Round(r, Ash, 0.5f, 0f, 0.4f, 0.08f, 0.85f); Round(r, Blue, 0.5f, 0.62f, 0.4f, 0.52f, 0.36f); Round(r, Blue, 0.5f, 0.95f, 0.4f, 0.4f, 0.45f); Round(r, Gold, 0.5f, 0.95f, 0.4f, 0.43f, 0.07f); Dome(r, Oak, 0.5f, 1.4f, 0.4f, 0.2f, 0.1f); break;
            case "dips": Box(r, Oak, 0f, 1.3f, 0.36f, 1f, 1.36f, 0.42f); Legs(r, Ash, 0f, 0.2f, 1f, 0.6f, 1.3f, 0.06f); for (int k = 0; k < 9; k++) Laid(r, Wool, new Vector3(0.1f + 0.1f * k, 0.95f, 0.39f), new Vector3(0.1f + 0.1f * k, 1.3f, 0.39f), 0.05f); break;
            case "chart": Box(r, Linen, 0.02f, 0.85f, 0.72f, 0.98f, 1.6f, 0.74f); foreach (var (a, b) in new[] { (0.2f, 1.1f), (0.5f, 1.35f), (0.72f, 1f) }) Box(r, ChalkParts.Hedge, a, b, 0.71f, a + 0.14f, b + 0.1f, 0.72f); Laid(r, Dark, new Vector3(0f, 1.62f, 0.73f), new Vector3(1f, 1.62f, 0.73f), 0.05f); break;
            case "game": Round(r, Dark, 0.5f, 0f, 0.4f, 0.14f, 0.6f); Box(r, Oak, 0.2f, 0.6f, 0.12f, 0.8f, 0.65f, 0.7f); for (int k = 0; k < 8; k++) Round(r, k % 2 == 0 ? White : Flint, 0.28f + 0.14f * (k % 4), 0.65f, 0.26f + 0.24f * (k / 4), 0.07f, 0.05f); break;
            case "toys": Ram(r, new Vector3(0.3f, 0.15f, 0.4f), 0.4f, Wool); r.Add(SolidShape.Box, Oak, new Vector3(0.75f, 0.08f, 0.3f), new Vector3(0.3f, 0.1f, 0.12f), Quaternion.Euler(0f, 30f, 0f)); Laid(r, Ash, new Vector3(0.75f, 0.1f, 0.3f), new Vector3(0.75f, 0.42f, 0.3f), 0.02f); Dome(r, Pale, 0.62f, 0f, 0.62f, 0.16f, 0.14f); break;
            default: ChalkParts.Basket(r, new Vector3(0.5f, 0f, 0.4f), 0.55f, 0.4f, Wool); break;
        }
    });

    public static void Pot(KitRecipe r, Vector3 at, float wide)
    {
        r.Add(SolidShape.Round, Ash, at + Vector3.up * wide * 0.06f, new Vector3(wide, wide * 0.12f, wide), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.Net, at + Vector3.up * wide * 0.33f, new Vector3(wide * 0.84f, wide * 0.5f, wide * 0.84f), Quaternion.identity);
        for (int k = 0; k < 6; k++)
        {
            float a = k * 1.047f;
            var foot = at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * wide * 0.47f;
            ChalkParts.Bar(r, Ash, foot, at + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * wide * 0.3f + Vector3.up * wide * 0.5f, 0.035f, SolidShape.Box);
        }
        r.Add(SolidShape.Round, Grey, at + Vector3.up * wide * 0.6f, new Vector3(wide * 0.36f, wide * 0.14f, wide * 0.36f), Quaternion.identity);
    }

    public static void Hurdles(KitRecipe r, float wide, float deep, float high = 0.62f)
    {
        void Side(Vector3 a, Vector3 b)
        {
            int n = Mathf.Max(2, Mathf.RoundToInt((b - a).magnitude / 0.28f));
            for (int k = 0; k <= n; k++) { var p = Vector3.Lerp(a, b, (float)k / n); ChalkParts.Bar(r, Ash, p, p + Vector3.up * high, 0.04f); }
            for (int j = 0; j < 4; j++) ChalkParts.Slat(r, j % 2 == 0 ? Ash : Grey, a + Vector3.up * high * (0.16f + 0.24f * j), b + Vector3.up * high * (0.16f + 0.24f * j), 0.1f, 0.05f, Vector3.Cross(b - a, Vector3.up));
        }
        Side(new(0f, 0f, 0f), new(wide, 0f, 0f));
        Side(new(wide, 0f, 0f), new(wide, 0f, deep));
        Side(new(wide, 0f, deep), new(0f, 0f, deep));
        Side(new(0f, 0f, deep), new(0f, 0f, 0f));
    }

    public static KitRecipe Bales(int seed, int across, int up, int deep = 1) => Piece("wool bales", 1.15f * across, 0.85f * deep, seed, r =>
    {
        for (int j = 0; j < up; j++)
            for (int q = 0; q < deep; q++)
                for (int k = 0; k < across - (j == up - 1 && up > 1 ? 1 : 0); k++)
                {
                    int n = j * 31 + k * 7 + q * 3;
                    float x = 0.04f + 1.15f * k + (j % 2 == 0 ? 0f : 0.3f) * (across > 1 ? 1f : 0f), turn = 4f * (U(seed, n, 8731) - 0.5f);
                    var at = new Vector3(x + 0.53f, 0.38f + 0.76f * j, 0.42f + 0.85f * q);
                    r.Add(SolidShape.Box, U(seed, n, 8732) < 0.75f ? Wool : Linen, at, new Vector3(1.05f, 0.74f, 0.78f), Quaternion.Euler(0f, turn, 0f));
                    foreach (float s in new[] { -0.28f, 0.28f }) r.Add(SolidShape.Box, Rope, at + new Vector3(s, 0f, 0f), new Vector3(0.05f, 0.77f, 0.81f), Quaternion.Euler(0f, turn, 0f));
                    if (U(seed, n, 8733) < 0.5f) r.Add(SolidShape.Box, U(seed, n, 8734) < 0.6f ? Blue : Flint, at + new Vector3(0f, 0.05f, -0.395f), new Vector3(0.26f, 0.26f, 0.02f), Quaternion.Euler(0f, turn, 45f));
                }
    });

    public static void Wares(KitRecipe r, string trade, float x0, float x1, float y, float z, int seed)
    {
        r.Begin(KitPart.Tub, Ash);
        int n = Mathf.Max(2, Mathf.FloorToInt((x1 - x0) / 0.42f));
        for (int k = 0; k < n; k++)
        {
            float x = Mathf.Lerp(x0, x1, (k + 0.5f) / n), u = U(seed, k, 8741);
            switch (trade)
            {
                case "baker": r.Handled(HandWords.Bread, () => Dome(r, k % 3 == 1 ? CityLooks.OchreBoard : CityLooks.Smoked, x, y, z, 0.34f, 0.17f)); if (k % 2 == 0) r.Handled(HandWords.Bread, () => Dome(r, CityLooks.OchreBoard, x + 0.12f, y, z - 0.18f, 0.22f, 0.12f)); break;
                case "cheesemonger": r.Handled(HandWords.Cheese, () => Round(r, k % 2 == 0 ? Gold : CityLooks.OchreBoard, x, y, z, 0.33f, 0.15f)); if (k % 2 == 0) r.Handled(HandWords.Cheese, () => Round(r, Gold, x, y + 0.15f, z, 0.3f, 0.12f)); break;
                case "candle maker": for (int j = 0; j < 4; j++) Round(r, j == 2 ? Pale : Wool, x - 0.14f + 0.09f * j, y, z + 0.05f * (j % 2), 0.055f, 0.18f + 0.1f * U(seed, k * 4 + j, 8742)); break;
                case "tailor": case "glover": Box(r, new[] { Blue, Pale, Wool, Gold }[k % 4], x - 0.17f, y, z - 0.16f, x + 0.17f, y + 0.08f + 0.1f * u, z + 0.16f); break;
                case "cider maker": Round(r, k % 2 == 0 ? Clay : White, x, y, z, 0.18f, 0.28f); if (k % 3 == 0) ChalkParts.Basket(r, new Vector3(x + 0.2f, y, z - 0.08f), 0.26f, 0.16f, Gold); break;
                case "chandler": if (k % 3 == 0) Round(r, Rope, x, y, z, 0.32f, 0.16f); else if (k % 3 == 1) Round(r, Iron, x, y, z, 0.2f, 0.26f); else Box(r, Oak, x - 0.14f, y, z - 0.12f, x + 0.14f, y + 0.18f, z + 0.12f); break;
                case "herb woman": Round(r, k % 2 == 0 ? Clay : Pale, x, y, z, 0.16f, 0.18f); r.Add(SolidShape.Dome, k % 2 == 0 ? ChalkParts.Greens : ChalkParts.Hedge, new Vector3(x, y + 0.26f, z), new Vector3(0.26f, 0.2f, 0.26f), Quaternion.identity); break;
                case "smith": Laid(r, Iron, new Vector3(x - 0.1f, y + 0.03f, z - 0.14f), new Vector3(x + 0.08f, y + 0.03f, z + 0.15f), 0.05f); if (k % 2 == 0) r.Add(SolidShape.Round, Iron, new Vector3(x + 0.12f, y + 0.03f, z), new Vector3(0.2f, 0.05f, 0.2f), Quaternion.identity); break;
                default: ChalkParts.Basket(r, new Vector3(x, y, z), 0.28f, 0.18f, k % 2 == 0 ? Wool : null); break;
            }
        }
    }

    public static void Sign(KitRecipe r, Vector3 wall, string trade, int seed, float size = 1f)
    {
        r.Begin(KitPart.Panel, Dark);
        var out_ = wall + new Vector3(0f, 0f, -1.15f * size);
        ChalkParts.Bar(r, Iron, wall + Vector3.up * 0.4f * size, out_ + Vector3.up * 0.4f * size, 0.05f, SolidShape.Box);
        ChalkParts.Bar(r, Iron, wall, wall + new Vector3(0f, 0.4f * size, -0.6f * size), 0.035f, SolidShape.Box);
        var at = out_ + new Vector3(0f, -0.08f * size, 0.45f * size);
        foreach (float s in new[] { -0.28f, 0.28f }) ChalkParts.Bar(r, Iron, at + new Vector3(0f, 0.48f, s) * size, at + new Vector3(0f, 0.36f, s) * size, 0.02f, SolidShape.Box);
        r.Add(SolidShape.Box, White, at, new Vector3(0.09f, 0.72f, 0.78f) * size, Quaternion.identity);
        foreach (float y in new[] { -0.4f, 0.4f }) r.Add(SolidShape.Box, Dark, at + new Vector3(0f, y, 0f) * size, new Vector3(0.12f, 0.08f, 0.86f) * size, Quaternion.identity);
        void On(SolidShape shape, string look, float z, float y, float wide, float high, float turn = 0f) => r.Add(shape, look, at + new Vector3(0f, y, z) * size, shape is SolidShape.Round ? new Vector3(wide, 0.16f, high) * size : new Vector3(0.16f, high, wide) * size, shape is SolidShape.Round ? Quaternion.Euler(0f, 0f, 90f) * Quaternion.Euler(0f, turn, 0f) : Quaternion.Euler(turn, 0f, 0f));
        switch (trade)
        {
            case "baker": On(SolidShape.Round, CityLooks.OchreBoard, 0f, 0f, 0.36f, 0.5f); break;
            case "cider maker": On(SolidShape.Round, Gold, 0f, -0.04f, 0.4f, 0.4f); On(SolidShape.Box, ChalkParts.Hedge, 0.06f, 0.2f, 0.18f, 0.08f, 20f); break;
            case "cooper": On(SolidShape.Box, Oak, 0f, 0f, 0.34f, 0.46f); On(SolidShape.Box, Iron, 0f, 0.12f, 0.38f, 0.05f); On(SolidShape.Box, Iron, 0f, -0.12f, 0.38f, 0.05f); break;
            case "candle maker": On(SolidShape.Box, Pale, 0f, -0.08f, 0.13f, 0.4f); On(SolidShape.Box, Gold, 0f, 0.2f, 0.09f, 0.14f, 45f); break;
            case "tailor": On(SolidShape.Box, Blue, -0.02f, 0f, 0.4f, 0.12f, 50f); On(SolidShape.Box, Blue, 0.02f, 0f, 0.4f, 0.12f, -50f); break;
            case "glover": On(SolidShape.Box, Gold, 0f, -0.08f, 0.26f, 0.26f); foreach (int k in new[] { -1, 0, 1 }) On(SolidShape.Box, Gold, 0.09f * k, 0.13f, 0.06f, 0.2f); break;
            case "chandler": On(SolidShape.Box, Blue, 0.04f, 0.04f, 0.34f, 0.4f); On(SolidShape.Box, Dark, -0.17f, 0f, 0.05f, 0.56f); break;
            case "smith": On(SolidShape.Box, Iron, 0f, 0.14f, 0.36f, 0.16f); On(SolidShape.Box, Oak, 0f, -0.1f, 0.07f, 0.36f); break;
            case "cheesemonger": On(SolidShape.Round, Gold, 0f, 0f, 0.46f, 0.46f); On(SolidShape.Box, White, 0.12f, 0.12f, 0.2f, 0.2f); break;
            case "herb woman": On(SolidShape.Box, ChalkParts.Hedge, 0f, 0f, 0.08f, 0.5f); foreach (int k in new[] { -1, 1 }) On(SolidShape.Box, ChalkParts.Hedge, 0.1f * k, 0.08f, 0.24f, 0.1f, 35f * k); break;
            case "inn": On(SolidShape.Box, Gold, -0.04f, -0.02f, 0.3f, 0.4f); On(SolidShape.Box, Gold, 0.18f, -0.02f, 0.08f, 0.26f); On(SolidShape.Box, Linen, -0.04f, 0.22f, 0.34f, 0.1f); break;
            case "fleece": On(SolidShape.Box, Flint, 0f, 0f, 0.62f, 0.5f); On(SolidShape.Round, Wool, 0f, 0.02f, 0.4f, 0.3f); break;
            case "dye house": foreach (int k in new[] { -1, 0, 1 }) On(SolidShape.Box, new[] { Blue, Gold, Pale }[k + 1], 0.2f * k, 0f, 0.14f, 0.5f); break;
            default: On(SolidShape.Box, Blue, 0f, 0f, 0.44f, 0.34f); foreach (int k in new[] { -1, 0, 1 }) On(SolidShape.Box, Wool, 0.14f * k, 0f, 0.04f, 0.5f); break;
        }
    }

    public static void Doorstep(KitRecipe r, SettlementBuilding h, ChalkHole door, int seed)
    {
        float x = h.wide - 0.55f;
        switch (h.household.use)
        {
            case "fisher": Pot(r, new Vector3(x, 0f, -0.1f), 0.5f); break;
            case "net maker": Round(r, Rope, x, 0f, -0.05f, 0.42f, 0.18f); break;
            default: Round(r, Clay, x, -0.05f, -0.02f, 0.3f, 0.3f); ChalkParts.Bush(r, new Vector3(x, 0.2f, -0.02f), new Vector3(0.6f, 0.5f, 0.56f), seed, true); break;
        }
    }
}
