using System;
using System.Collections.Generic;
using UnityEngine;

// The things of the new village's life as recipes (#1631, 206; NewHomeLife says which, when and where), from the home village's own parts: a garden dug, planted and green inside its stick fence; washing; split fish; a swing; young palms, the stumps of the first ones and the block; a canoe that grows from a log on its blocks to a painted hull; a bench; a stone to look out from; gourds on a frame; the ship's bell on a post; the plank of the old board with what they brought on it; a house of leaves with its shells for sale; the five sails sewn into one shade; a cradle; a frame for nets; white stones; a lamp. Each in its own frame, x across, z out of its front, y up from the ground under its middle (under). While it is being made only its sticks lie there (Making).
public static class NewLifeThings
{
    public const float SwingSeat = 0.45f, BenchSeat = 0.45f, SwingBar = 2.35f;
    public static readonly Vector3 LampHook = new(0.42f, 2.02f, 0f);

    static float U(int k, int salt) => HomeParts.U(206, k, salt);

    static Vector3 On(Func<Vector2, float> under, float x, float z, float up = 0f) => new(x, under(new Vector2(x, z)) + up, z);

    public static void Making(KitRecipe r, LifeThing t, Func<Vector2, float> under)
    {
        if (t.kind == LifeKind.Garden)
        {
            Beds(r, t.half, under, 2);
            return;
        }
        if (t.timber) RisingHome.Heap(r, Vector3.zero, 9, under, 60 + (int)t.kind, 1.7f);
        else HomeParts.Basket(r, On(under, 0.2f, 0f), 0.44f, 0.3f, CityLooks.LeafLight, 61 + (int)t.kind);
    }

    public static void Lay(KitRecipe r, LifeThing t, int stage, Func<Vector2, float> under)
    {
        switch (t.kind)
        {
            case LifeKind.Garden: Garden(r, t.half, stage, under); break;
            case LifeKind.WashingLine: Washing(r, t.half.x, stage, under); break;
            case LifeKind.FishRacks: Racks(r, t.half, under); break;
            case LifeKind.Swing: Swing(r, under); break;
            case LifeKind.Canoe: Canoe(r, stage, under); break;
            case LifeKind.OldBench: Bench(r, under); break;
            case LifeKind.Lookout: Lookout(r, under); break;
            case LifeKind.Gourds: Gourds(r, t.half, stage, under); break;
            case LifeKind.Bell: Bell(r, under); break;
            case LifeKind.OldBoard: Board(r); break;
            case LifeKind.Den: Den(r, under); break;
            case LifeKind.Shade: Shade(r, t.half, under); break;
            case LifeKind.Cradle: Cradle(r, under); break;
            case LifeKind.NetFrame: Nets(r, t.half.x, under); break;
            case LifeKind.WayLamp: Lamp(r, On(under, 0f, 0f), 2.3f, 74); break;
        }
    }

    static void Beds(KitRecipe r, Vector2 half, Func<Vector2, float> under, int rows)
    {
        var g = new Grown(r);
        const int along = 14, over = 4;
        for (int j = 0; j < rows; j++)
        {
            float z = -half.y + 0.65f + j * 1.08f;
            int own = j;
            g.Leaf(along, over, (i, k) =>
            {
                float t = (float)i / along, v = k / (float)over * 2f - 1f, round = Mathf.Sqrt(Mathf.Clamp01(1f - Mathf.Pow(Mathf.Abs(2f * t - 1f), 6f)));
                float x = Mathf.Lerp(-half.x + 0.25f, half.x - 0.25f, t) + 0.1f * (U(i + 20 * own, 8601) - 0.5f), wide = (0.36f + 0.16f * U(i + 20 * own, 8603)) * Mathf.Max(0.25f, round);
                return On(under, x, z + wide * v + 0.08f * (U(i + 20 * own, 8605) - 0.5f), round * (1f - v * v) * (0.11f + 0.09f * U(i * 5 + k + 90 * own, 8607)) - 0.02f);
            }, CityLooks.EarthFloor);
        }
        r.Begin(KitPart.Tub, CityLooks.TreeBark);
        for (int k = 0; k < rows * 11; k++)
        {
            float s = 0.07f + 0.1f * U(k, 8609);
            r.Add(SolidShape.Smooth, k % 3 == 0 ? CityLooks.TreeBark : CityLooks.EarthFloor, On(under, (half.x - 0.3f) * (2f * U(k, 8611) - 1f), -half.y + 0.65f + k % rows * 1.08f + 0.9f * (U(k, 8613) - 0.5f), 0.05f), new Vector3(s, s * 0.6f, s * 0.8f), Quaternion.Euler(0f, 70f * k, 0f));
        }
    }

    static void Garden(KitRecipe r, Vector2 half, int stage, Func<Vector2, float> under)
    {
        Beds(r, half, under, 4);
        if (stage < 5) HomeParts.Bar(r, CityLooks.Drift, On(under, half.x - 0.5f, half.y - 0.35f, -0.1f), On(under, half.x - 0.35f, half.y - 0.3f, 1.25f), 0.06f);
        if (stage > 0)
            for (int j = 0; j < 4; j++)
                for (int i = 0; i < 6; i++)
                {
                    int own = i * 11 + j;
                    var foot = On(under, -half.x + 0.6f + i * (half.x * 2f - 1.2f) / 5f + 0.16f * (U(own, 8603) - 0.5f), -half.y + 0.65f + j * 1.08f + 0.12f * (U(own, 8605) - 0.5f), 0.12f);
                    float high = Mathf.Lerp(0.12f, 0.78f, (stage - 1) / 4f) * (0.8f + 0.4f * U(own, 8607));
                    if (stage > 2 && (own * 7 + stage) % 24 == 0) continue;
                    if (stage < 3) Sprout(r, foot, high, own);
                    else HomeParts.Taro(r, foot, high, own);
                }
        if (stage < 2) return;
        float w = half.x, d = half.y;
        Fence(r, new[] { new Vector2(0.75f, d), new Vector2(w, d), new Vector2(w, -d), new Vector2(-w, -d), new Vector2(-w, d), new Vector2(-0.45f, d) }, under);
    }

    static void Sprout(KitRecipe r, Vector3 foot, float high, int seed)
    {
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int k = 0; k < 3; k++) HomeParts.Blade(g, k == 0 ? CityLooks.Leaf : CityLooks.LeafLight, foot, HomeParts.Way(120f * k + 70f * U(seed, 8609)) * 0.7f + Vector3.up, high + 0.1f, high * 0.5f, 0.2f, 2);
    }

    static void Fence(KitRecipe r, Vector2[] line, Func<Vector2, float> under)
    {
        r.Begin(KitPart.Post, CityLooks.Drift);
        for (int i = 1; i < line.Length; i++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((line[i] - line[i - 1]).magnitude / 0.42f));
            for (int k = 0; k <= n; k++)
            {
                var p = Vector2.Lerp(line[i - 1], line[i], (float)k / n);
                int own = i * 40 + k;
                HomeParts.Bar(r, k % 4 == 0 ? CityLooks.TreeBark : CityLooks.Drift, On(under, p.x, p.y, -0.12f), On(under, p.x + 0.06f * (U(own, 8611) - 0.5f), p.y + 0.06f * (U(own, 8613) - 0.5f), 0.46f + 0.2f * U(own, 8615)), 0.05f, SolidShape.Box);
            }
            HomeParts.Bar(r, CityLooks.Rope, On(under, line[i - 1].x, line[i - 1].y, 0.36f), On(under, line[i].x, line[i].y, 0.36f), 0.035f, SolidShape.Box);
        }
    }

    static readonly string[] cloths = { CityLooks.Linen, CityLooks.Indigo, CityLooks.Saffron, CityLooks.FlameDeep, CityLooks.Pandanus, CityLooks.Linen, CityLooks.Indigo };

    static void Washing(KitRecipe r, float half, int day, Func<Vector2, float> under)
    {
        Vector3 a = On(under, -half, 0f, 2.05f), b = On(under, half, 0f, 2.05f);
        foreach (var p in new[] { a, Vector3.Lerp(a, b, 0.5f), b }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(p.x, under(new Vector2(p.x, 0f)) - 0.3f, 0f), p + Vector3.up * 0.1f, 0.1f);
        StiltParts.Line(r, a, b, 0.07f);
        int n = 7;
        for (int k = 0; k < n; k++)
        {
            int own = k + day * 9;
            if (U(own, 8617) < 0.16f) continue;
            float small = k % 3 == day ? 0.55f : 1f;
            StiltParts.Hung(r, Vector3.Lerp(a, b, 0.03f + 0.138f * k), Vector3.Lerp(a, b, 0.03f + 0.138f * k + 0.11f * (0.5f + 0.5f * small)), (0.7f + 0.45f * U(own, 8619)) * small, cloths[(k + day * 2) % cloths.Length], own, 0.04f, 4);
        }
        HomeParts.Basket(r, On(under, half * 0.45f, 0.3f), 0.5f, 0.3f, CityLooks.Linen, 62);
    }

    static void Racks(KitRecipe r, Vector2 half, Func<Vector2, float> under)
    {
        for (int row = -1; row <= 1; row += 2)
        {
            float z = row * (half.y - 0.25f);
            foreach (float x in new[] { -half.x + 0.1f, 0f, half.x - 0.1f })
                foreach (float s in new[] { -0.22f, 0.22f }) HomeParts.Bar(r, CityLooks.Drift, On(under, x, z + s, -0.2f), On(under, x, z - s * 0.3f, 1.95f), 0.08f);
            Vector3 a = On(under, -half.x, z, 1.8f), b = On(under, half.x, z, 1.8f);
            HomeParts.Bar(r, CityLooks.Drift, a, b, 0.07f);
            HomeParts.Fishes(r, a, b, 11, 130 + row);
        }
    }

    static void Swing(KitRecipe r, Func<Vector2, float> under)
    {
        const float w = 1.2f;
        r.Begin(KitPart.Post, CityLooks.TreeBark);
        foreach (float s in new[] { -1f, 1f })
        {
            foreach (float z in new[] { -0.72f, 0.72f }) HomeParts.Bar(r, CityLooks.TreeBark, On(under, s * (w + 0.12f), z, -0.3f), new Vector3(s * w, SwingBar + 0.12f, -z * 0.08f), 0.13f);
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(s * w, SwingBar, 0f), new Vector3(0.28f, 0.2f, 0.28f), Quaternion.identity);
            HomeParts.Bar(r, CityLooks.Rope, new Vector3(s * 0.27f, SwingBar, 0f), new Vector3(s * 0.25f, SwingSeat - 0.02f, 0f), 0.03f, SolidShape.Box);
        }
        HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(-w - 0.25f, SwingBar, 0f), new Vector3(w + 0.25f, SwingBar, 0f), 0.15f);
        StiltParts.Slat(r, CityLooks.ShipOakPale, new Vector3(-0.32f, SwingSeat - 0.03f, 0f), new Vector3(0.32f, SwingSeat - 0.03f, 0f), 0.24f, 0.04f, Vector3.up);
        r.Rest(Vector3.up * SwingSeat, 0f, RestPose.Seat, 1);
    }

    public static void Palms(KitRecipe r, IReadOnlyList<Vector2> palms, IReadOnlyList<Vector2> stumps, int stage, Func<Vector2, float> under)
    {
        for (int k = 0; k < stumps.Count; k++)
        {
            float wide = 0.34f + 0.1f * U(k, 8621), high = 0.24f + 0.2f * U(k, 8623);
            var p = On(under, stumps[k].x, stumps[k].y);
            HomeParts.Bar(r, CityLooks.TreeBark, p - Vector3.up * 0.2f, p + new Vector3(0.03f, high, 0.02f), wide);
            r.Add(SolidShape.Round, CityLooks.HomeStraw, p + new Vector3(0.03f, high + 0.005f, 0.02f), new Vector3(wide * 0.92f, 0.03f, wide * 0.92f), Quaternion.Euler(4f, 40f * k, 3f));
        }
        for (int k = 0; stage >= 0 && k < palms.Count; k++)
        {
            float high = (0.5f + 0.17f * stage) * (0.85f + 0.3f * U(k, 8625));
            RisingPalm(r, On(under, palms[k].x, palms[k].y), high, k + 5);
            for (int s = 0; s < 3; s++)
            {
                var way = HomeParts.Way(120f * s + 30f * k) * 0.42f;
                HomeParts.Bar(r, CityLooks.Drift, On(under, palms[k].x + way.x, palms[k].y + way.z, -0.1f), On(under, palms[k].x + way.x, palms[k].y + way.z, 0.5f), 0.045f, SolidShape.Box);
            }
        }
    }

    public static void RisingPalm(KitRecipe r, Vector3 foot, float high, int seed)
    {
        var g = new Grown(r);
        var top = foot + new Vector3(0.03f, high * 0.32f, -0.02f);
        HomeParts.Bar(r, CityLooks.TreeBark, foot - Vector3.up * 0.1f, top, 0.06f + 0.035f * high);
        for (int k = 0; k < 7; k++) HomeParts.Blade(g, k % 3 == 0 ? CityLooks.LeafLight : CityLooks.Leaf, top, HomeParts.Way(51f * k + 25f * U(seed + k, 8627)) + Vector3.up * (0.8f + 0.9f * U(seed + k, 8629)), high * 0.85f, high * 0.17f, 0.5f, 4);
    }

    static void Canoe(KitRecipe r, int stage, Func<Vector2, float> under)
    {
        const float lng = 6.4f, up = 0.42f;
        float g = under(Vector2.zero);
        foreach (float z in new[] { -2f, 0f, 2f })
        {
            HomeParts.Bar(r, CityLooks.TreeBark, On(under, -0.8f, z, 0.1f), On(under, 0.8f, z, 0.1f), 0.26f);
            foreach (float s in new[] { -0.55f, 0.55f }) HomeParts.Bar(r, CityLooks.Drift, On(under, s * 1.25f, z, -0.05f), new Vector3(s * 0.72f, g + up + 0.3f, z), 0.07f);
        }
        if (stage < 2)
        {
            r.Begin(KitPart.Beam, CityLooks.TreeBark);
            HomeParts.Bar(r, CityLooks.TreeBark, new Vector3(0f, g + up + 0.12f, -lng * 0.5f), new Vector3(0f, g + up + 0.12f, lng * 0.5f), 0.62f);
            if (stage == 1) StiltParts.Slat(r, CityLooks.HomeStraw, new Vector3(0f, g + up + 0.42f, -lng * 0.4f), new Vector3(0f, g + up + 0.42f, lng * 0.4f), 0.42f, 0.06f, Vector3.up);
        }
        else
        {
            float share = stage >= 5 ? 1f : 0.62f;
            var c = new KitRecipe("plain", "a canoe", BuildingRole.Street, true, 0f, 0f, 63) { floor = 0f };
            HomeParts.Canoe(c, Vector3.zero, 0f, lng, 63, stage >= 8 ? CityLooks.Saffron : null, stage >= 9, stage >= 6);
            foreach (var s in c.near)
                if (share >= 1f || s.at.y < 0.42f) r.Add(s.shape, s.look, s.at + Vector3.up * (g + up - 0.02f), s.size, s.turn);
            foreach (var skin in c.grown)
            {
                var into = new GrownSkin(skin.look, skin.shown, skin.within);
                for (int i = 0; i < skin.vertices.Count; i++)
                {
                    into.vertices.Add(skin.vertices[i] + Vector3.up * (g + up - 0.02f));
                    into.normals.Add(skin.normals[i]);
                    if (skin.uvs.Count > 0) GrownSkin.Lay(into.uvs, i, skin.UvOf(i));
                }
                into.triangles.AddRange(skin.triangles);
                r.grown.Add(into);
            }
        }
        int chips = stage >= 9 ? 5 : 26;
        for (int k = 0; k < chips; k++) r.Add(SolidShape.Box, k % 3 == 0 ? CityLooks.ShipOakPale : CityLooks.HomeStraw, On(under, 2.4f * (U(k, 8631) - 0.5f), 6f * (U(k, 8633) - 0.5f), 0.015f), new Vector3(0.05f, 0.015f, 0.13f), Quaternion.Euler(0f, 360f * U(k, 8635), 0f));
        HomeParts.Seat(r, On(under, -1.3f, -2.9f), 90f, 0.35f, 0.42f, 64);
    }

    static void Bench(KitRecipe r, Func<Vector2, float> under)
    {
        float g = under(Vector2.zero);
        StiltParts.Slat(r, CityLooks.ShipOak, new Vector3(-1.15f, g + BenchSeat - 0.04f, 0f), new Vector3(1.15f, g + BenchSeat - 0.04f, 0f), 0.42f, 0.08f, Vector3.up);
        r.Rest(new Vector3(0f, g + BenchSeat, 0f), 0f, RestPose.Seat, 2);
        foreach (float x in new[] { -0.85f, 0.85f }) HomeParts.Stone(r, On(under, x, 0f, 0.13f), new Vector3(0.22f, 0.26f, 0.22f), 40f * x, 65, CityLooks.Coral);
        HomeParts.Bar(r, CityLooks.Drift, On(under, 1.35f, 0.12f, 0f), On(under, 1.2f, 0.1f, 0.95f), 0.04f);
    }

    static void Lookout(KitRecipe r, Func<Vector2, float> under)
    {
        float g = under(Vector2.zero);
        HomeParts.Stone(r, new Vector3(0f, g + 0.36f, 0f), new Vector3(0.95f, 0.5f, 0.8f), 20f, 66, CityLooks.OldCoral);
        HomeParts.Stone(r, On(under, -0.95f, 0.35f, 0.12f), new Vector3(0.4f, 0.24f, 0.36f), 70f, 67, CityLooks.OldCoral);
        HomeParts.Bar(r, CityLooks.Drift, On(under, 0.95f, -0.3f, -0.3f), On(under, 1f, -0.3f, 2.5f), 0.07f);
        StiltParts.Hung(r, On(under, 1f, -0.3f, 2.42f), On(under, 1f, -0.95f, 2.36f), 0.42f, CityLooks.FlameDeep, 68, 0.05f, 4);
    }

    static void Gourds(KitRecipe r, Vector2 half, int stage, Func<Vector2, float> under)
    {
        float w = half.x - 0.1f, d = half.y - 0.1f;
        const float top = 1.95f;
        foreach (float x in new[] { -w, w })
            foreach (float z in new[] { -d, d }) HomeParts.Bar(r, CityLooks.Drift, On(under, x, z, -0.3f), On(under, x, z, top + 0.1f), 0.09f);
        float g = under(Vector2.zero);
        for (int k = 0; k < 5; k++) HomeParts.Bar(r, CityLooks.Drift, new Vector3(-w - 0.15f, g + top, -d + d * 0.5f * k), new Vector3(w + 0.15f, g + top, -d + d * 0.5f * k), 0.05f);
        foreach (float x in new[] { -w, w }) HomeParts.Bar(r, CityLooks.Drift, new Vector3(x, g + top - 0.05f, -d - 0.1f), new Vector3(x, g + top - 0.05f, d + 0.1f), 0.07f);
        var skin = new Grown(r) { shown = GrownShown.Whole };
        for (int v = 0; v < 4 && stage > 0; v++)
        {
            float x = v % 2 == 0 ? -w : w, z = v < 2 ? -d : d, rise = Mathf.Min(1f, stage / 2.5f);
            var foot = On(under, x, z);
            for (int k = 0; k < 3 + 3 * stage; k++)
            {
                float t = (k + 0.5f) / (3f + 3f * stage);
                var at = foot + Vector3.up * (top * rise * Mathf.Min(1f, t * 1.6f)) + new Vector3(-Mathf.Sign(x), 0f, -Mathf.Sign(z) * 0.6f) * (Mathf.Max(0f, t - 0.6f) * 2f * w * (stage >= 3 ? 1f : 0.2f));
                HomeParts.Blade(skin, k % 3 == 0 ? CityLooks.LeafLight : CityLooks.Leaf, at, HomeParts.Way(97f * k + 50f * v) + Vector3.up * 0.15f, 0.36f, 0.34f, 0.4f, 3);
            }
        }
        for (int k = 0; stage >= 3 && k < (stage - 2) * 3; k++)
        {
            float x = w * (1.5f * U(k, 8637) - 0.75f), z = d * (1.6f * U(k, 8639) - 0.8f), l = 0.2f + 0.22f * U(k, 8641), s = 0.17f + 0.07f * U(k, 8643);
            HomeParts.Bar(r, CityLooks.Leaf, new Vector3(x, g + top, z), new Vector3(x, g + top - l, z), 0.02f, SolidShape.Box);
            HomeParts.Ball(r, k % 3 == 2 ? CityLooks.GourdSkin : CityLooks.LeafLight, new Vector3(x, g + top - l - s * 0.5f, z), new Vector3(s, s * 1.25f, s));
        }
    }

    static void Bell(KitRecipe r, Func<Vector2, float> under)
    {
        float g = under(Vector2.zero);
        HomeParts.Bar(r, CityLooks.ShipOak, new Vector3(-0.45f, g - 0.4f, 0f), new Vector3(-0.45f, g + 2.4f, 0f), 0.17f, SolidShape.Box);
        HomeParts.Bar(r, CityLooks.ShipOak, new Vector3(-0.6f, g + 2.3f, 0f), new Vector3(0.5f, g + 2.36f, 0f), 0.13f, SolidShape.Box);
        HomeParts.Bar(r, CityLooks.ShipOak, new Vector3(-0.42f, g + 1.75f, 0f), new Vector3(0.08f, g + 2.28f, 0f), 0.08f, SolidShape.Box);
        r.Handled(HandWords.Bell, () =>
        {
            r.Add(SolidShape.Dome, CityLooks.GourdSkin, new Vector3(0.28f, g + 1.92f, 0f), new Vector3(0.38f, 0.42f, 0.38f), Quaternion.identity);
            r.Add(SolidShape.Smooth, CityLooks.GourdSkin, new Vector3(0.28f, g + 1.9f, 0f), new Vector3(0.46f, 0.07f, 0.46f), Quaternion.identity);
        });
        HomeParts.Bar(r, CityLooks.Rope, new Vector3(0.28f, g + 1.92f, 0f), new Vector3(0.28f, g + 1.3f, 0f), 0.03f, SolidShape.Box);
    }

    static void Board(KitRecipe r)
    {
        r.Begin(KitPart.Plank, CityLooks.WornPlank);
        r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(0f, 1.96f, 0.13f), new Vector3(1.75f, 0.24f, 0.06f), Quaternion.Euler(0f, 0f, 2.4f));
        r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(-0.1f, 0.68f, 0.12f), new Vector3(1.6f, 0.2f, 0.05f), Quaternion.Euler(0f, 0f, -1.5f));
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Dome, CityLooks.Coral, new Vector3(-0.6f + 0.21f * k, 1.98f, 0.17f), new Vector3(0.12f, 0.06f, 0.14f), Quaternion.Euler(90f, 0f, 30f * k));
        HomeParts.Bar(r, CityLooks.FlameDeep, new Vector3(0.25f, 2.06f, 0.18f), new Vector3(0.3f, 1.62f, 0.19f), 0.035f, SolidShape.Box);
        r.Add(SolidShape.Box, CityLooks.Indigo, new Vector3(0.62f, 1.9f, 0.175f), new Vector3(0.28f, 0.22f, 0.02f), Quaternion.Euler(0f, 0f, -6f));
        r.Add(SolidShape.Dome, CityLooks.HomeStraw, new Vector3(-0.98f, 1.72f, 0.1f), new Vector3(0.42f, 0.16f, 0.42f), Quaternion.Euler(80f, 0f, 14f));
    }

    static void Den(KitRecipe r, Func<Vector2, float> under)
    {
        var den = On(under, 0f, 0f);
        const float round = 0.9f, high = 1.6f;
        for (int k = 0; k < 9; k++) HomeParts.Bar(r, CityLooks.Drift, On(under, HomeParts.Way(40f * k + 20f).x * round, HomeParts.Way(40f * k + 20f).z * round, -0.1f), den + HomeParts.Way(40f * k + 200f) * 0.1f + Vector3.up * (high + 0.1f), 0.045f);
        var g = new Grown(r);
        for (int k = 0; k < 44; k++)
        {
            float a = 32.7f * k + 9f * (k / 11);
            if (Mathf.Abs(Mathf.DeltaAngle(a, 0f)) < 32f && k >= 11) continue;
            HomeParts.Blade(g, k % 3 == 0 ? CityLooks.LeafLight : k % 3 == 1 ? CityLooks.Leaf : CityLooks.HomeStraw, den + Vector3.up * (high - 0.38f * (k / 11)) + HomeParts.Way(a) * (0.04f + 0.21f * (k / 11)), HomeParts.Way(a) * 0.6f + Vector3.down, 0.8f, 0.4f, 0.05f, 3);
        }
        StiltParts.Slat(r, CityLooks.WornPlank, On(under, 0.72f, 0.98f, 0.26f), On(under, 1.38f, 0.98f, 0.26f), 0.24f, 0.04f, Vector3.up);
        foreach (float x in new[] { 0.8f, 1.3f }) HomeParts.Stone(r, On(under, x, 0.98f, 0.08f), new Vector3(0.13f, 0.17f, 0.13f), 50f * x, 69, CityLooks.OldCoral);
        for (int k = 0; k < 7; k++) r.Add(SolidShape.Dome, k % 3 == 1 ? CityLooks.FlameGold : CityLooks.Coral, On(under, 0.78f + 0.09f * k, 0.98f + 0.06f * (k % 2), 0.29f), new Vector3(0.08f, 0.05f, 0.1f), Quaternion.Euler(0f, 60f * k, 0f));
    }

    static void Shade(KitRecipe r, Vector2 half, Func<Vector2, float> under)
    {
        float w = half.x, d = half.y;
        Vector3 a = On(under, -w, -d, 2.7f), b = On(under, w, -d, 2.45f), c = On(under, -w, d, 2.35f), e = On(under, w, d, 2.6f);
        r.Begin(KitPart.Post, CityLooks.ShipOakPale);
        foreach (var p in new[] { a, b, c, e })
        {
            HomeParts.Bar(r, CityLooks.ShipOakPale, new Vector3(p.x, under(new Vector2(p.x, p.z)) - 0.35f, p.z), p + Vector3.up * 0.2f, 0.1f);
            r.Add(SolidShape.Round, CityLooks.Rope, p, new Vector3(0.17f, 0.13f, 0.17f), Quaternion.identity);
        }
        const int n = 10, m = 8;
        Vector3 P(int i, int j)
        {
            float u = (float)i / n, v = (float)j / m;
            return Vector3.Lerp(Vector3.Lerp(a, b, u), Vector3.Lerp(c, e, u), v) + Vector3.down * (0.42f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * v));
        }
        new Grown(r).Sheet(n, m, P, (i, j) => (i / 2) switch { 0 => CityLooks.ShipCanvasOld, 1 => CityLooks.ShipCanvas, 2 => CityLooks.Pandanus, 3 => CityLooks.ShipCanvasOld, _ => CityLooks.ShipCanvas }, false);
        for (int i = 2; i < n; i += 2)
            for (int j = 0; j < m; j += 2) HomeParts.Bar(r, CityLooks.Rope, P(i, j) + Vector3.up * 0.01f, P(i, j + 2) + Vector3.up * 0.01f, 0.02f, SolidShape.Box);
        r.canopies.Add(new KitCanopy(new Vector3(0f, 2.2f, 0f), Mathf.Max(w, d)));
        var g = new Grown(r);
        g.Leaf(4, 3, (i, j) => On(under, -1.1f + 0.55f * i, -0.8f + 0.53f * j, 0.03f), CityLooks.Pandanus, CityLooks.OldPlait);
        HomeParts.Basket(r, On(under, 1.55f, -0.7f), 0.46f, 0.34f, CityLooks.LeafLight, 70);
    }

    static void Cradle(KitRecipe r, Func<Vector2, float> under)
    {
        float g = under(Vector2.zero);
        foreach (float z in new[] { -0.36f, 0.36f })
        {
            foreach (float s in new[] { -0.3f, 0.3f }) HomeParts.Bar(r, CityLooks.Drift, On(under, s, z, -0.15f), new Vector3(-s * 0.12f, g + 1.02f, z), 0.05f);
            HomeParts.Bar(r, CityLooks.Rope, new Vector3(0f, g + 0.98f, z), new Vector3(0f, g + 0.62f, z * 0.85f), 0.025f, SolidShape.Box);
        }
        HomeParts.Bar(r, CityLooks.Drift, new Vector3(0f, g + 0.99f, -0.45f), new Vector3(0f, g + 0.99f, 0.45f), 0.055f);
        new Grown(r).Sheet(8, 4, (i, j) =>
        {
            float a = Mathf.PI * j / 4f, l = i / 8f * 2f - 1f, open = Mathf.Sqrt(Mathf.Max(0.05f, 1f - l * l * 0.8f));
            return new Vector3(0.22f * Mathf.Cos(a) * open, g + 0.62f - 0.22f * Mathf.Sin(a) * open, 0.36f * l);
        }, (i, j) => (i + j) % 2 == 0 ? CityLooks.Pandanus : CityLooks.OldPlait, false);
        r.Add(SolidShape.Smooth, CityLooks.Indigo, new Vector3(0f, g + 0.56f, 0.02f), new Vector3(0.32f, 0.08f, 0.52f), Quaternion.identity);
    }

    static void Nets(KitRecipe r, float half, Func<Vector2, float> under)
    {
        foreach (float x in new[] { -half, half }) HomeParts.Bar(r, CityLooks.Drift, On(under, x, 0f, -0.35f), On(under, x, 0f, 2f), 0.1f);
        Vector3 a = On(under, -half, 0f, 1.85f), b = On(under, half, 0f, 1.85f);
        HomeParts.Bar(r, CityLooks.Drift, a - Vector3.right * 0.2f, b + Vector3.right * 0.2f, 0.07f);
        HomeParts.Net(r, a, b, 1.35f, 0.1f, 71);
        for (int k = 0; k < 6; k++) r.Add(SolidShape.Round, k % 3 == 0 ? CityLooks.Saffron : CityLooks.Drift, On(under, -half * 0.6f + 0.13f * k, -0.2f + 0.05f * (k % 2), 0.06f), new Vector3(0.11f, 0.16f, 0.11f), Quaternion.Euler(90f, 50f * k, 0f));
    }

    public static void Stones(KitRecipe r, IReadOnlyList<Vector2> at, Func<Vector2, float> under)
    {
        r.Begin(KitPart.Footing, CityLooks.Coral);
        for (int k = 0; k < at.Count; k++)
        {
            float s = 0.24f + 0.13f * U(k, 8645);
            r.Add(SolidShape.Smooth, k % 5 == 3 ? CityLooks.OldCoral : CityLooks.Coral, On(under, at[k].x, at[k].y, 0.05f), new Vector3(s, s * 0.62f, s * 0.86f), Quaternion.Euler(0f, 70f * k, 0f));
        }
    }

    public static void Lamp(KitRecipe r, Vector3 foot, float high, int seed)
    {
        HomeParts.Bar(r, CityLooks.Drift, foot - Vector3.up * 0.35f, foot + Vector3.up * high, 0.09f);
        HomeParts.Bar(r, CityLooks.Drift, foot + Vector3.up * (high - 0.12f), foot + new Vector3(0.46f, high + 0.02f, 0f), 0.05f);
        HomeParts.Lamp(r, foot + new Vector3(LampHook.x, high, 0f), 0.24f, seed, 1f);
    }

    public static void Plant(KitRecipe r, Vector3 foot, int kind, int stage, int seed)
    {
        float grown = 0.35f + 0.13f * stage;
        switch (kind)
        {
            case 0: HomeParts.Banana(r, foot, 0.8f + 0.48f * stage, seed); break;
            case 1: HomeParts.Ti(r, foot, 0.5f + 0.2f * stage, seed); break;
            case 2: HomeParts.Bush(r, foot, new Vector3(1.05f, 0.9f, 1.05f) * grown, seed % 2 == 0 ? CityLooks.FlameGold : CityLooks.Coral, seed); break;
            default: HomeParts.Fern(r, foot, 0.35f + 0.13f * stage, seed); break;
        }
    }
}
