using System;
using System.Collections.Generic;
using UnityEngine;

// The work in the stilt quarter's rooms, by who lives there (docs/design/cities/stilt/people.md, goods.md): each trade's bench or frame with its thing half made and its tools (Work), what else of the trade stands or hangs about the room (Extras), and the one thing in a home that is only theirs (Own), said in words for the study (Said). Pieces in the frame of StiltThings: x along the front, z back to the wall, y up from the floor.
public static class StiltTrades
{
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Mud = StiltParts.Mud, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Wax = StiltParts.Wax, Mat = StiltParts.Mat, Grey = StiltParts.GreyPole, Pale = StiltParts.Pale, GreyNipa = StiltParts.GreyNipa, Rope = CityLooks.Rope, Fresh = CityLooks.FreshPlank;

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    static void Bar(KitRecipe r, string look, Vector3 a, Vector3 b, float thick) => StiltParts.Bar(r, look, a, b, thick);

    static void Slab(KitRecipe r, string look, Vector3 middle, Vector3 size, float turn = 0f, float tip = 0f, float roll = 0f) => StiltThings.Slab(r, look, middle, size, turn, tip, roll);

    static KitRecipe Bench(string name, float wide, float deep, float high, int seed)
    {
        var r = StiltThings.New(name, wide, deep, seed);
        r.Begin(KitPart.Plank, Black);
        for (int k = 0; k < 2; k++) Slab(r, k == 0 ? Pale : Black, V(wide * 0.5f, high - 0.03f, deep * (0.27f + 0.46f * k)), V(wide, 0.06f, deep * 0.44f));
        foreach (float x in new[] { 0.16f, wide - 0.16f })
            foreach (float z in new[] { 0.1f, deep - 0.1f }) Bar(r, Mangrove, V(x + (x < 0.5f ? -0.06f : 0.06f), 0f, z), V(x, high - 0.05f, z), 0.08f);
        return r;
    }

    static void Shavings(KitRecipe r, Vector3 middle, float wide, float deep, int count, int seed, string look = Fresh)
    {
        for (int k = 0; k < count; k++)
        {
            var p = middle + V(wide * (U(seed, k, 7201) - 0.5f), 0.012f, deep * (U(seed, k, 7203) - 0.5f));
            Slab(r, look, p, V(0.05f + 0.09f * U(seed, k, 7205), 0.012f, 0.022f), 180f * U(seed, k, 7207), 0f, 20f * (U(seed, k, 7209) - 0.5f));
        }
    }

    static void Axe(KitRecipe r, Vector3 foot, Vector3 head, float size)
    {
        Bar(r, Mangrove, foot, head, 0.035f);
        var way = (head - foot).normalized;
        StiltParts.Slat(r, CityLooks.Slate, head - way * 0.04f, head - way * 0.04f + Vector3.Cross(way, Vector3.forward).normalized * size, 0.1f, 0.03f, Vector3.forward);
    }

    static void Rack(KitRecipe r, float x0, float x1, float up, float z)
    {
        r.Box(Grey, V(x0, up - 0.03f, z - 0.05f), V(x1, up + 0.03f, z));
    }

    static void Tools(KitRecipe r, float x0, float x1, float up, float wall, int count, int seed)
    {
        Rack(r, x0, x1, up, wall);
        for (int k = 0; k < count; k++)
        {
            float x = Mathf.Lerp(x0, x1, (k + 0.5f) / count), l = 0.24f + 0.16f * U(seed, k, 7211), z = wall - 0.07f;
            Bar(r, k % 2 == 0 ? Mangrove : Pale, V(x, up + 0.05f, z), V(x, up - l * 0.55f, z), 0.034f);
            Slab(r, CityLooks.Slate, V(x, up - l * 0.8f, z), V(k % 3 == 0 ? 0.09f : 0.035f, l * 0.5f, 0.016f));
        }
    }

    public static KitRecipe Work(string use, int seed)
    {
        switch (use)
        {
            case "stilt driver":
            {
                var r = StiltThings.New("a stilt being pointed", 1.9f, 0.6f, seed);
                foreach (float x in new[] { 0.35f, 1.5f })
                {
                    Bar(r, Black, V(x, 0f, 0.1f), V(x, 0.42f, 0.42f), 0.07f);
                    Bar(r, Black, V(x, 0f, 0.5f), V(x, 0.42f, 0.18f), 0.07f);
                }
                Bar(r, Mangrove, V(0.05f, 0.42f, 0.3f), V(1.45f, 0.42f, 0.3f), 0.2f);
                r.Add(SolidShape.Cone, Fresh, V(1.63f, 0.42f, 0.3f), V(0.19f, 0.4f, 0.19f), Quaternion.Euler(0f, 0f, -90f));
                Bar(r, Shell, V(0.2f, 0.42f, 0.3f), V(0.26f, 0.42f, 0.3f), 0.24f);
                Shavings(r, V(1.6f, 0f, 0.3f), 0.55f, 0.5f, 26, seed);
                r.Add(SolidShape.Round, Black, V(0.75f, 0.68f, 0.32f), V(0.26f, 0.36f, 0.26f), Quaternion.Euler(0f, 20f, 90f));
                Bar(r, Mangrove, V(0.74f, 0.7f, 0.3f), V(1.2f, 0.56f, 0.05f), 0.045f);
                Axe(r, V(1.72f, 0.02f, 0.5f), V(1.78f, 0.7f, 0.57f), -0.14f);
                return r;
            }
            case "net maker":
            case "net weaver":
            case "netter":
            {
                var r = StiltThings.New("a net on its frame", 1.7f, 0.56f, seed);
                foreach (float x in new[] { 0.06f, 1.64f }) Bar(r, Mangrove, V(x, 0f, 0.42f), V(x, 1.85f, 0.46f), 0.07f);
                Bar(r, Mangrove, V(0f, 1.78f, 0.45f), V(1.7f, 1.78f, 0.45f), 0.06f);
                StiltParts.Netted(r, V(0.1f, 1.74f, 0.43f), V(1.6f, 1.74f, 0.43f), use == "netter" ? 1.35f : 0.95f, 0.02f, seed, 0.115f);
                for (int k = 0; k < 9; k++) Bar(r, Tannin, V(0.18f + 0.16f * k, 0.82f, 0.42f), V(0.2f + 0.16f * k, 0.62f - 0.05f * (k % 3), 0.41f), 0.011f);
                Slab(r, Shell, V(0.95f, 0.8f, 0.4f), V(0.16f, 0.035f, 0.015f), 0f, 0f, 30f);
                StiltParts.Basket(r, V(0.42f, 0f, 0.2f), 0.36f, 0.24f, null, seed);
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Dome, k % 2 == 0 ? Tannin : Rope, V(0.35f + 0.12f * (k % 2), 0.27f + 0.03f * k, 0.14f + 0.1f * (k / 2)), V(0.15f, 0.14f, 0.15f), Quaternion.identity);
                for (int k = 0; k < 5; k++) StiltThings.Disc(r, k % 2 == 0 ? Pale : Shell, V(1.05f + 0.11f * k, 0f, 0.16f + 0.05f * (k % 3)), 0.1f, 0.07f, SolidShape.Round);
                return r;
            }
            case "mark keeper":
            case "pilot":
            {
                var r = Bench("the water's reckoning", 1.5f, 0.56f, 0.4f, seed);
                Slab(r, Pale, V(0.75f, 1.35f, 0.53f), V(1.4f, 0.95f, 0.05f));
                Slab(r, Black, V(0.75f, 1.84f, 0.52f), V(1.5f, 0.06f, 0.09f));
                for (int row = 0; row < 6; row++)
                    for (int k = 0; k < 16; k++)
                        if (U(seed, row * 16 + k, 7221) < 0.86f) Slab(r, k == 7 || (row * 16 + k) % 13 == 0 ? Shell : Black, V(0.15f + 0.08f * k, 0.98f + 0.145f * row, 0.5f), V(0.02f, 0.05f + 0.06f * U(seed, row * 16 + k, 7223), 0.012f));
                Bar(r, Black, V(1.3f, 0.4f, 0.3f), V(1.3f, 0.92f, 0.3f), 0.07f);
                for (int k = 0; k < 5; k++) StiltThings.Disc(r, k == 3 ? Tannin : Shell, V(1.3f, 0.45f + 0.09f * k, 0.3f), 0.1f, 0.025f);
                StiltThings.Bowl(r, V(0.32f, 0.4f, 0.26f), 0.17f, Black, Shell);
                Slab(r, Fresh, V(0.72f, 0.415f, 0.24f), V(0.42f, 0.025f, 0.15f), 8f);
                for (int k = 0; k < 7; k++) Slab(r, Black, V(0.56f + 0.05f * k, 0.43f, 0.23f), V(0.01f, 0.008f, 0.08f), 8f);
                Bar(r, CityLooks.Slate, V(0.95f, 0.42f, 0.2f), V(1.08f, 0.42f, 0.32f), 0.016f);
                return r;
            }
            case "candle maker":
            {
                var r = StiltThings.New("candles being dipped", 1.8f, 0.72f, seed);
                foreach (float x in new[] { 0.06f, 1.74f }) Bar(r, Mangrove, V(x, 0f, 0.5f), V(x, 1.7f, 0.5f), 0.065f);
                foreach (float y in new[] { 1.62f, 1.05f })
                    foreach (float z in new[] { 0.42f, 0.58f })
                    {
                        Bar(r, Grey, V(0f, y, z), V(1.8f, y, z), 0.035f);
                        for (int k = 0; k < 13; k++)
                        {
                            float l = 0.17f + 0.13f * U(seed, k + (int)(y * 40f + z * 90f), 7231);
                            Bar(r, Rope, V(0.16f + 0.122f * k, y, z), V(0.16f + 0.122f * k, y - 0.09f, z), 0.01f);
                            r.Add(SolidShape.Round, U(seed, k, 7233) < 0.8f ? Wax : CityLooks.Linen, V(0.16f + 0.122f * k, y - 0.09f - l * 0.5f, z), V(0.045f, l, 0.045f), Quaternion.identity);
                        }
                    }
                StiltThings.Pot(r, V(0.42f, 0f, 0.28f), 0.46f, 0.44f, CityLooks.Soot, seed);
                StiltThings.Disc(r, Wax, V(0.42f, 0.43f, 0.28f), 0.22f, 0.015f);
                StiltParts.Basket(r, V(1.02f, 0f, 0.26f), 0.4f, 0.22f, Wax, seed + 1);
                for (int k = 0; k < 5; k++) Slab(r, Wax, V(1.42f + 0.1f * (k % 3), 0.05f + 0.09f * (k / 3), 0.25f), V(0.13f, 0.09f, 0.17f), 14f * k);
                return r;
            }
            case "canoe builder":
            case "shipwright":
            {
                var r = StiltThings.New("a canoe half hollowed", 3.1f, 0.9f, seed);
                foreach (float x in new[] { 0.65f, 2.4f })
                {
                    Slab(r, Black, V(x, 0.14f, 0.45f), V(0.16f, 0.28f, 0.8f));
                    foreach (float z in new[] { 0.12f, 0.78f }) Slab(r, Mangrove, V(x, 0.34f, z), V(0.13f, 0.16f, 0.1f));
                }
                StiltParts.Canoe(r, V(1.55f, 0.28f, 0.45f), 90f, 3f, seed, false, Fresh, false, 0f, 0.86f);
                for (int k = 0; k < 6; k++) Slab(r, Fresh, V(1.9f + 0.16f * k, 0.62f - 0.012f * k, 0.45f), V(0.15f, 0.12f, 0.52f - 0.035f * k), 4f * (k % 2), 0f, 5f * (k % 3 - 1));
                Shavings(r, V(1.5f, 0f, 0.45f), 2.7f, 0.86f, 70, seed);
                Axe(r, V(1.35f, 0.56f, 0.2f), V(1.8f, 0.78f, 0.38f), -0.13f);
                return r;
            }
            case "paddle carver":
            {
                var r = Bench("a paddle on the shaving bench", 1.7f, 0.6f, 0.46f, seed);
                Bar(r, Fresh, V(0.08f, 0.5f, 0.28f), V(1.1f, 0.5f, 0.3f), 0.045f);
                StiltParts.Slat(r, Fresh, V(1.05f, 0.5f, 0.3f), V(1.64f, 0.5f, 0.31f), 0.19f, 0.035f, Vector3.up);
                Slab(r, Black, V(0.72f, 0.56f, 0.29f), V(0.12f, 0.08f, 0.26f));
                Slab(r, CityLooks.Slate, V(1.2f, 0.53f, 0.24f), V(0.24f, 0.012f, 0.035f), 15f);
                foreach (float s in new[] { -1f, 1f }) Bar(r, Mangrove, V(1.2f + 0.13f * s, 0.53f, 0.24f - 0.03f * s), V(1.2f + 0.2f * s, 0.55f, 0.16f - 0.05f * s), 0.028f);
                for (int k = 0; k < 6; k++) Slab(r, k % 2 == 0 ? Fresh : Pale, V(0.75f, 0.04f + 0.045f * k, 0.44f), V(1.25f, 0.04f, 0.17f), 2f * (k % 3 - 1));
                Shavings(r, V(1.0f, 0f, 0.2f), 1.3f, 0.5f, 46, seed);
                Tools(r, 0.2f, 1.5f, 1.35f, 0.6f, 7, seed);
                return r;
            }
            case "canoe mender":
            {
                var r = StiltThings.New("a stem being mended", 1.6f, 0.76f, seed);
                foreach (float x in new[] { 0.45f, 1.2f }) Slab(r, Black, V(x, 0.12f, 0.38f), V(0.12f, 0.24f, 0.66f));
                StiltParts.Canoe(r, V(0.8f, 0.24f, 0.4f), 90f, 1.55f, seed, true, Black, false, 0f, 0.8f);
                Slab(r, Fresh, V(0.95f, 0.46f, 0.02f), V(0.42f, 0.17f, 0.03f), 3f);
                for (int k = 0; k < 6; k++) Slab(r, Rope, V(0.76f + 0.075f * k, 0.46f, 0f), V(0.02f, 0.2f, 0.02f), 0f, 0f, 24f);
                StiltThings.Pot(r, V(1.42f, 0f, 0.14f), 0.24f, 0.2f, CityLooks.Soot, seed);
                Bar(r, Mangrove, V(1.42f, 0.18f, 0.14f), V(1.53f, 0.42f, 0.2f), 0.025f);
                StiltThings.Disc(r, Rope, V(0.15f, 0f, 0.15f), 0.26f, 0.12f, SolidShape.Round);
                Tools(r, 0.3f, 1.3f, 1.4f, 0.76f, 5, seed);
                return r;
            }
            case "ferry keeper":
            {
                var r = Bench("the ferry's lamps and fares", 1.4f, 0.5f, 0.52f, seed);
                for (int k = 0; k < 4; k++)
                {
                    var p = V(0.2f + 0.3f * k, 0.52f, 0.32f);
                    StiltThings.Disc(r, Shell, p, 0.2f, 0.03f);
                    r.Add(SolidShape.Round, Wax, p + Vector3.up * 0.12f, V(0.1f, 0.18f, 0.1f), Quaternion.identity);
                    if (k % 2 == 0) r.Add(SolidShape.Cone, GreyNipa, p + Vector3.up * 0.29f, V(0.28f, 0.13f, 0.28f), Quaternion.identity);
                }
                StiltThings.Bowl(r, V(1.22f, 0.52f, 0.14f), 0.18f, Black, Wax);
                Slab(r, Black, V(0.7f, 1.45f, 0.48f), V(1.25f, 0.08f, 0.05f));
                for (int k = 0; k < 7; k++)
                {
                    float x = 0.15f + 0.183f * k, l = 0.16f + 0.05f * (k % 3);
                    Bar(r, Rope, V(x, 1.42f, 0.45f), V(x, 1.42f - l, 0.45f), 0.012f);
                    r.Add(SolidShape.Dome, Shell, V(x, 1.4f - l, 0.45f), V(0.11f, 0.09f, 0.08f), Quaternion.identity);
                }
                return r;
            }
            case "pot hauler":
            {
                var r = StiltThings.New("a crab pot half woven", 1.55f, 0.66f, seed);
                StiltParts.CrabPot(r, V(1.18f, 0f, 0.35f), 0.56f, 20f, seed);
                StiltParts.CrabPot(r, V(1.2f, 0.36f, 0.36f), 0.5f, 50f, seed + 1);
                for (int k = 0; k < 14; k++)
                {
                    float a = 6.283f * k / 14f;
                    Bar(r, GreyNipa, V(0.45f + 0.24f * Mathf.Cos(a), 0.05f, 0.32f + 0.24f * Mathf.Sin(a)), V(0.45f + 0.27f * Mathf.Cos(a), 0.36f + 0.1f * U(seed, k, 7241), 0.32f + 0.27f * Mathf.Sin(a)), 0.016f);
                }
                for (int k = 0; k < 3; k++) StiltThings.Disc(r, Mat, V(0.45f, 0.02f + 0.07f * k, 0.32f), 0.5f + 0.012f * k, 0.05f, SolidShape.Round);
                for (int k = 0; k < 9; k++) Bar(r, k % 2 == 0 ? GreyNipa : Mat, V(0.02f, 0.02f + 0.016f * (k / 3), 0.62f - 0.03f * (k % 3)), V(0.95f, 0.02f + 0.016f * (k / 3), 0.6f - 0.03f * (k % 3)), 0.018f);
                return r;
            }
            case "hive climber":
            {
                var r = StiltThings.New("a hive log opened", 1.6f, 0.68f, seed);
                foreach (float x in new[] { 0.3f, 1.25f })
                {
                    Bar(r, Black, V(x, 0f, 0.14f), V(x, 0.44f, 0.48f), 0.065f);
                    Bar(r, Black, V(x, 0f, 0.56f), V(x, 0.44f, 0.22f), 0.065f);
                }
                Bar(r, Mangrove, V(0.05f, 0.5f, 0.35f), V(1.5f, 0.5f, 0.35f), 0.34f);
                Slab(r, Black, V(0.82f, 0.665f, 0.35f), V(0.72f, 0.02f, 0.2f));
                for (int k = 0; k < 6; k++) Slab(r, Wax, V(0.54f + 0.11f * k, 0.665f, 0.35f), V(0.04f, 0.1f, 0.18f), 0f, 0f, 6f);
                StiltThings.Bowl(r, V(0.3f, 0f, 0.1f), 0.26f, Black, Wax);
                StiltThings.Pot(r, V(1.45f, 0f, 0.12f), 0.24f, 0.3f, Wax, seed);
                Bar(r, Mangrove, V(1.08f, 0.02f, 0.05f), V(1.14f, 0.5f, 0.1f), 0.03f);
                r.Add(SolidShape.Cone, CityLooks.Soot, V(1.15f, 0.58f, 0.11f), V(0.13f, 0.2f, 0.13f), Quaternion.Euler(180f, 0f, 0f));
                return r;
            }
            case "weaver":
            {
                var r = StiltThings.New("cloth on the loom", 1.7f, 0.86f, seed);
                foreach (float x in new[] { 0.06f, 1.64f })
                {
                    Bar(r, Mangrove, V(x, 0f, 0.78f), V(x, 1.75f, 0.78f), 0.085f);
                    Bar(r, Mangrove, V(x, 0f, 0.16f), V(x, 0.55f, 0.16f), 0.075f);
                    Bar(r, Mangrove, V(x, 0.5f, 0.12f), V(x, 0.62f, 0.8f), 0.065f);
                }
                Bar(r, Black, V(0f, 1.68f, 0.76f), V(1.7f, 1.68f, 0.76f), 0.1f);
                Bar(r, Black, V(0f, 0.55f, 0.18f), V(1.7f, 0.55f, 0.18f), 0.11f);
                Vector3 On(float x, float t) => V(x, Mathf.Lerp(0.58f, 1.64f, t), Mathf.Lerp(0.2f, 0.74f, t));
                for (int k = 0; k < 34; k++) Bar(r, k % 6 < 2 ? CityLooks.Madder : CityLooks.Linen, On(0.2f + 0.04f * k, 0.36f), On(0.2f + 0.04f * k, 1f), 0.009f);
                string[] bands = { Tannin, CityLooks.Madder, Tannin, Wax, Tannin, CityLooks.Linen, CityLooks.Madder };
                for (int k = 0; k < 7; k++) StiltParts.Slat(r, bands[k], On(0.86f, k * 0.054f), On(0.86f, (k + 1f) * 0.054f), 1.36f, 0.014f, Vector3.back);
                Bar(r, Pale, On(0.1f, 0.42f), On(1.62f, 0.42f), 0.035f);
                Bar(r, Pale, On(0.1f, 0.66f), On(1.62f, 0.66f), 0.03f);
                StiltParts.Basket(r, V(0.5f, 0f, 0.5f), 0.42f, 0.24f, null, seed);
                for (int k = 0; k < 6; k++) r.Add(SolidShape.Dome, bands[k], V(0.38f + 0.12f * (k % 3), 0.26f, 0.42f + 0.14f * (k / 3)), V(0.14f, 0.13f, 0.14f), Quaternion.identity);
                for (int k = 0; k < 3; k++) StiltThings.Roll(r, bands[k + 1], V(1.2f, 0.09f + 0.13f * (k / 2), 0.4f + 0.18f * (k % 2)), 0.16f, 0.6f, 0f, SolidShape.Smooth);
                return r;
            }
            case "pole cutter":
            case "bark cutter":
            case "tannery crew":
            {
                bool bark = use == "bark cutter";
                var r = StiltThings.New(bark ? "bark being stripped" : "poles being trimmed", 1.8f, 0.6f, seed);
                foreach (float x in new[] { 0.4f, 1.4f })
                {
                    Bar(r, Black, V(x, 0f, 0.1f), V(x, 0.5f, 0.4f), 0.06f);
                    Bar(r, Black, V(x, 0f, 0.5f), V(x, 0.5f, 0.2f), 0.06f);
                }
                Bar(r, Mangrove, V(0.02f, 0.5f, 0.3f), V(0.95f, 0.5f, 0.3f), 0.13f);
                Bar(r, Fresh, V(0.95f, 0.5f, 0.3f), V(1.78f, 0.5f, 0.3f), 0.115f);
                for (int k = 0; k < 7; k++) StiltParts.Slat(r, k % 2 == 0 ? Tannin : Mangrove, V(0.85f + 0.12f * k, 0.03f + 0.02f * (k % 3), 0.12f + 0.05f * (k % 4)), V(1.15f + 0.1f * k, 0.03f, 0.3f - 0.04f * (k % 3)), 0.07f, 0.016f, Vector3.up);
                for (int k = 0; k < (bark ? 9 : 3); k++) StiltThings.Roll(r, Tannin, V(0.35f + 0.02f * (k % 3), 0.09f + 0.15f * (k / 3), 0.08f + 0.17f * (k % 3)), 0.17f, 0.6f, 0f);
                Axe(r, V(1.6f, 0.02f, 0.44f), V(1.66f, 0.72f, 0.56f), -0.15f);
                return r;
            }
            case "smoker":
            {
                var r = StiltThings.New("crabs for the smoke", 1.7f, 0.6f, seed);
                foreach (float x in new[] { 0.05f, 1.65f })
                    foreach (float z in new[] { 0.06f, 0.54f }) Bar(r, Grey, V(x, 0f, z), V(x, 1.5f, z), 0.06f);
                foreach (float y in new[] { 0.45f, 0.85f, 1.25f })
                {
                    foreach (float z in new[] { 0.1f, 0.3f, 0.5f }) Bar(r, Grey, V(0f, y, z), V(1.7f, y, z), 0.032f);
                    for (int k = 0; k < 6; k++)
                    {
                        if (U(seed, k + (int)(y * 20f), 7251) < 0.15f) continue;
                        if (y > 1.2f) StiltParts.Fish(r, V(0.2f + 0.26f * k, y, 0.3f), 0.34f, 90f, CityLooks.Smoked);
                        else StiltThings.Crab(r, V(0.2f + 0.26f * k, y + 0.015f, 0.22f + 0.14f * (k % 2)), 0.2f, 70f * k, y < 0.6f ? Black : Tannin);
                    }
                }
                Shavings(r, V(0.8f, 0f, 0.3f), 1.3f, 0.4f, 24, seed, Tannin);
                return r;
            }
            case "lamp keeper":
            case "watch keeper":
            {
                var r = Bench("the ring's lamps being filled", 1.7f, 0.56f, 0.5f, seed);
                for (int k = 0; k < 6; k++)
                {
                    var p = V(0.17f + 0.27f * k, 0.5f, 0.34f + 0.05f * (k % 2));
                    StiltThings.Disc(r, Shell, p, 0.2f, 0.035f);
                    if (k != 3) r.Add(SolidShape.Round, Wax, p + Vector3.up * 0.13f, V(0.12f, 0.2f, 0.12f), Quaternion.identity);
                    for (int j = 0; j < 4; j++) Bar(r, Mangrove, p + V(0.085f * (j % 2 * 2 - 1), 0.02f, 0.085f * (j / 2 * 2 - 1)), p + V(0.085f * (j % 2 * 2 - 1), 0.28f, 0.085f * (j / 2 * 2 - 1)), 0.018f);
                    if (k % 2 == 0) r.Add(SolidShape.Cone, GreyNipa, p + Vector3.up * 0.35f, V(0.34f, 0.15f, 0.34f), Quaternion.identity);
                }
                for (int k = 0; k < 4; k++) r.Add(SolidShape.Cone, GreyNipa, V(1.38f, 0.07f + 0.05f * k, 0.28f), V(0.36f, 0.14f, 0.36f), Quaternion.identity);
                StiltThings.Pot(r, V(0.4f, 0f, 0.28f), 0.34f, 0.36f, Wax, seed);
                Bar(r, Grey, V(0.05f, 1.5f, 0.52f), V(1.68f, 1.62f, 0.52f), 0.035f);
                r.Add(SolidShape.Cone, CityLooks.Soot, V(1.66f, 1.66f, 0.52f), V(0.09f, 0.16f, 0.09f), Quaternion.identity);
                foreach (float x in new[] { 0.35f, 1.3f }) Bar(r, Mangrove, V(x, 1.5f + 0.07f * x, 0.56f), V(x, 1.53f + 0.07f * x, 0.46f), 0.03f);
                return r;
            }
            case "ropemaker":
            {
                var r = StiltThings.New("a rope being laid", 2f, 0.56f, seed);
                foreach (float x in new[] { 0.07f, 1.93f })
                {
                    Slab(r, Black, V(x, 0.04f, 0.28f), V(0.12f, 0.08f, 0.54f));
                    Slab(r, Mangrove, V(x, 0.42f, 0.28f), V(0.06f, 0.72f, 0.4f));
                }
                for (int k = 0; k < 3; k++) Bar(r, Rope, V(0.1f, 0.62f, 0.15f + 0.13f * k), V(1.15f, 0.52f, 0.28f), 0.026f);
                Bar(r, Rope, V(1.15f, 0.52f, 0.28f), V(1.9f, 0.52f, 0.28f), 0.06f);
                for (int k = 0; k < 7; k++) Slab(r, Tannin, V(1.2f + 0.1f * k, 0.52f, 0.28f), V(0.02f, 0.066f, 0.066f), 0f, 0f, 35f);
                r.Add(SolidShape.Cone, Pale, V(1.12f, 0.53f, 0.28f), V(0.17f, 0.22f, 0.17f), Quaternion.Euler(0f, 0f, 90f));
                for (int k = 0; k < 8; k++) StiltParts.Slat(r, k % 2 == 0 ? GreyNipa : Rope, V(0.35f, 0.03f + 0.02f * k, 0.12f + 0.04f * (k % 3)), V(1f, 0.03f + 0.02f * k, 0.18f + 0.03f * (k % 4)), 0.05f, 0.03f, Vector3.up);
                foreach (float x in new[] { 0.5f, 0.95f, 1.45f })
                    for (int j = 0; j < 7; j++) Bar(r, Rope, V(x + 0.14f * Mathf.Cos(0.9f * j), 1.35f + 0.19f * Mathf.Sin(0.9f * j), 0.52f), V(x + 0.14f * Mathf.Cos(0.9f * j + 0.95f), 1.35f + 0.19f * Mathf.Sin(0.9f * j + 0.95f), 0.52f), 0.05f);
                Bar(r, Grey, V(0.2f, 1.53f, 0.54f), V(1.75f, 1.53f, 0.54f), 0.04f);
                return r;
            }
            case "dyer":
            {
                var r = StiltThings.New("the dye vats", 1.9f, 0.7f, seed);
                for (int k = 0; k < 2; k++)
                {
                    var p = V(0.36f + 0.66f * k, 0f, 0.35f);
                    r.Add(SolidShape.Smooth, Black, p + Vector3.up * 0.24f, V(0.6f, 0.48f, 0.6f), Quaternion.identity);
                    foreach (float y in new[] { 0.1f, 0.38f }) r.Add(SolidShape.Smooth, Rope, p + Vector3.up * y, V(0.63f, 0.04f, 0.63f), Quaternion.identity);
                    StiltThings.Disc(r, k == 0 ? Tannin : CityLooks.Madder, p + Vector3.up * 0.475f, 0.52f, 0.012f);
                }
                Bar(r, Mangrove, V(0.3f, 0.3f, 0.3f), V(0.55f, 1.05f, 0.55f), 0.035f);
                Bar(r, Grey, V(0f, 1.78f, 0.45f), V(1.9f, 1.78f, 0.45f), 0.05f);
                foreach (float x in new[] { 0.03f, 1.87f }) Bar(r, Grey, V(x, 0f, 0.6f), V(x, 1.85f, 0.46f), 0.06f);
                StiltThings.Draped(r, Tannin, V(0.75f, 1.78f, 0.45f), V(1.25f, 1.78f, 0.45f), 0.95f, seed, 0f);
                StiltThings.Draped(r, CityLooks.Madder, V(1.32f, 1.78f, 0.45f), V(1.82f, 1.78f, 0.45f), 1.15f, seed + 1, 0f);
                for (int k = 0; k < 4; k++) StiltThings.Roll(r, Tannin, V(1.58f, 0.09f + 0.14f * (k / 2), 0.2f + 0.18f * (k % 2)), 0.16f, 0.5f);
                return r;
            }
            case "basket maker":
            {
                var r = StiltThings.New("a basket on its ribs", 1.6f, 0.7f, seed);
                for (int k = 0; k < 18; k++)
                {
                    float a = 6.283f * k / 18f;
                    var way = V(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    Bar(r, GreyNipa, V(0.36f, 0.02f, 0.32f) + way * 0.18f, V(0.36f, 0.62f + 0.09f * U(seed, k, 7261), 0.32f) + way * (0.29f + 0.05f * U(seed, k, 7263)), 0.015f);
                }
                for (int k = 0; k < 6; k++) StiltThings.Disc(r, k % 2 == 0 ? CityLooks.Plait : Mat, V(0.36f, 0.05f * k, 0.32f), 0.4f + 0.025f * k, 0.045f);
                for (int k = 0; k < 4; k++) StiltParts.Basket(r, V(0.95f, 0.17f * k, 0.42f), 0.44f - 0.03f * k, 0.24f, null, seed + k);
                StiltParts.Basket(r, V(1.38f, 0f, 0.4f), 0.36f, 0.5f, null, seed + 9);
                for (int k = 0; k < 9; k++) Bar(r, k % 2 == 0 ? GreyNipa : Mat, V(1.38f, 0.1f, 0.4f), V(1.38f + 0.16f * (U(seed, k, 7265) - 0.5f), 0.95f + 0.2f * U(seed, k, 7267), 0.4f + 0.16f * (U(seed, k, 7269) - 0.5f)), 0.018f);
                for (int k = 0; k < 8; k++) Bar(r, Mat, V(0.62f, 0.015f, 0.04f + 0.02f * k), V(1.3f, 0.015f + 0.01f * (k % 2), 0.02f + 0.025f * k), 0.018f);
                return r;
            }
            case "shell burner":
            {
                var r = StiltThings.New("shell to burn, and lime", 1.7f, 0.7f, seed);
                r.Add(SolidShape.Dome, Shell, V(0.42f, 0.14f, 0.38f), V(0.78f, 0.3f, 0.6f), Quaternion.identity);
                for (int k = 0; k < 18; k++) r.Add(SolidShape.Dome, k % 4 == 0 ? CityLooks.Damp : Shell, V(0.1f + 0.68f * U(seed, k, 7271), 0.06f + 0.2f * (1f - Mathf.Abs(U(seed, k, 7271) - 0.5f) * 2f), 0.1f + 0.4f * U(seed, k, 7273)), V(0.12f, 0.07f, 0.09f), Quaternion.Euler(40f * k, 70f * k, 0f));
                r.Add(SolidShape.Smooth, Black, V(1.08f, 0.2f, 0.4f), V(0.46f, 0.4f, 0.46f), Quaternion.identity);
                r.Add(SolidShape.Dome, CityLooks.Limewash, V(1.08f, 0.43f, 0.4f), V(0.42f, 0.12f, 0.42f), Quaternion.identity);
                Bar(r, Mangrove, V(1.12f, 0.4f, 0.36f), V(1.3f, 1.0f, 0.6f), 0.034f);
                r.Add(SolidShape.Smooth, Mat, V(1.46f, 0.07f, 0.2f), V(0.42f, 0.09f, 0.36f), Quaternion.identity);
                StiltThings.Disc(r, CityLooks.Limewash, V(1.46f, 0.1f, 0.2f), 0.3f, 0.02f);
                foreach (float x in new[] { 1.38f, 1.56f }) StiltThings.Pot(r, V(x, 0f, 0.56f), 0.2f, 0.26f, CityLooks.OldLimewash, seed);
                return r;
            }
            case "harbour keeper":
            {
                var r = Bench("the harbour's tally", 1.5f, 0.56f, 0.52f, seed);
                Slab(r, CityLooks.Linen, V(0.7f, 0.525f, 0.3f), V(0.9f, 0.012f, 0.4f), 3f);
                for (int k = 0; k < 9; k++) Slab(r, k % 3 == 0 ? Tannin : Black, V(0.42f + 0.07f * k, 0.535f, 0.26f + 0.06f * Mathf.Sin(k * 1.7f)), V(0.09f, 0.004f, 0.014f), 40f * k);
                for (int k = 0; k < 4; k++) Slab(r, new[] { Tannin, Black, Shell, Wax }[k], V(0.45f + 0.16f * k, 0.55f, 0.34f - 0.05f * (k % 2)), V(0.09f, 0.03f, 0.03f), 30f * k);
                StiltThings.Bowl(r, V(1.32f, 0.52f, 0.36f), 0.18f, Black, Shell);
                Bar(r, Grey, V(0.05f, 1.72f, 0.54f), V(1.45f, 1.72f, 0.54f), 0.04f);
                for (int k = 0; k < 12; k++)
                {
                    float x = 0.12f + 0.115f * k, l = 0.35f + 0.38f * U(seed, k, 7281);
                    Bar(r, k % 4 == 0 ? Tannin : Rope, V(x, 1.7f, 0.52f), V(x, 1.7f - l, 0.52f), 0.014f);
                    for (int j = 0; j < 4; j++) r.Add(SolidShape.Dome, j % 2 == 0 ? Shell : Rope, V(x, 1.62f - l * 0.24f * j, 0.52f), V(0.035f, 0.035f, 0.035f), Quaternion.identity);
                }
                return r;
            }
            case "midwife":
            {
                var r = StiltThings.New("the birthing stool and clean cloth", 1.6f, 0.62f, seed);
                Slab(r, Pale, V(0.42f, 0.34f, 0.34f), V(0.62f, 0.05f, 0.4f));
                foreach (float x in new[] { 0.14f, 0.7f }) Slab(r, Mangrove, V(x, 0.34f, 0.36f), V(0.06f, 0.68f, 0.44f));
                Slab(r, Mangrove, V(0.42f, 0.62f, 0.58f), V(0.6f, 0.5f, 0.05f), 0f, -8f);
                Slab(r, CityLooks.Linen, V(0.42f, 0.375f, 0.33f), V(0.48f, 0.03f, 0.4f), 2f);
                for (int k = 0; k < 6; k++) Slab(r, k % 3 == 2 ? CityLooks.OldLimewash : CityLooks.Linen, V(1.15f, 0.06f + 0.06f * k, 0.38f), V(0.42f, 0.055f, 0.34f), 5f * (k % 3 - 1));
                StiltThings.Bowl(r, V(1.12f, 0.42f, 0.36f), 0.3f, Shell, CityLooks.Slate);
                Bar(r, Grey, V(0.1f, 1.7f, 0.56f), V(1.55f, 1.7f, 0.56f), 0.035f);
                for (int k = 0; k < 9; k++)
                    for (int j = 0; j < 4; j++) StiltParts.Slat(r, j % 2 == 0 ? CityLooks.Turf : k % 3 == 0 ? Wax : GreyNipa, V(0.2f + 0.155f * k, 1.68f, 0.52f), V(0.2f + 0.155f * k + 0.03f * (j - 1.5f), 1.38f - 0.05f * (j % 2), 0.52f - 0.02f * j), 0.035f, 0.014f, Vector3.back);
                return r;
            }
            case "letter carver":
            {
                var r = Bench("a name board being cut", 1.5f, 0.56f, 0.5f, seed);
                Slab(r, Fresh, V(0.72f, 0.53f, 0.26f), V(1.2f, 0.05f, 0.28f), 2f);
                for (int k = 0; k < 9; k++) Slab(r, k < 6 ? CityLooks.Madder : Mangrove, V(0.22f + 0.12f * k, 0.56f, 0.26f), V(0.026f, 0.012f, 0.15f), 0f, 0f, 0f);
                for (int k = 0; k < 9; k += 2) Slab(r, k < 6 ? CityLooks.Madder : Mangrove, V(0.26f + 0.12f * k, 0.56f, 0.2f + 0.03f * (k % 4)), V(0.07f, 0.012f, 0.026f));
                Shavings(r, V(0.8f, 0f, 0.26f), 1.1f, 0.4f, 22, seed);
                StiltThings.Pot(r, V(1.36f, 0.5f, 0.16f), 0.13f, 0.12f, CityLooks.Madder, seed);
                Tools(r, 0.25f, 1.25f, 1.45f, 0.54f, 6, seed);
                return r;
            }
            case "gardener":
            {
                var r = Bench("seedlings in their shells", 1.5f, 0.56f, 0.48f, seed);
                for (int k = 0; k < 10; k++)
                {
                    var p = V(0.16f + 0.28f * (k % 5), 0.48f, 0.15f + 0.24f * (k / 5));
                    StiltThings.Bowl(r, p, 0.18f, Shell, CityLooks.Damp);
                    for (int j = 0; j < 3; j++) StiltParts.Slat(r, CityLooks.Turf, p + V(0f, 0.08f, 0f), p + V(0.07f * Mathf.Cos(2.1f * j + k), 0.17f + 0.05f * U(seed, k, 7295), 0.07f * Mathf.Sin(2.1f * j + k)), 0.035f, 0.012f, Vector3.up);
                }
                StiltParts.Basket(r, V(0.42f, 0f, 0.28f), 0.42f, 0.28f, CityLooks.Turf, seed);
                Tools(r, 0.3f, 1.2f, 1.4f, 0.54f, 4, seed);
                return r;
            }
            case "widow":
            {
                var r = Bench("shells being strung", 1.2f, 0.5f, 0.34f, seed);
                for (int k = 0; k < 4; k++) StiltThings.Bowl(r, V(0.18f + 0.26f * k, 0.34f, 0.34f), 0.19f, Black, new[] { Shell, Wax, Tannin, CityLooks.Slate }[k]);
                for (int k = 0; k < 16; k++) r.Add(SolidShape.Dome, k % 4 == 0 ? Tannin : Shell, V(0.15f + 0.055f * k, 0.355f, 0.14f + 0.03f * Mathf.Sin(k * 0.8f)), V(0.04f, 0.03f, 0.04f), Quaternion.identity);
                for (int k = 0; k < 5; k++)
                    for (int j = 0; j < 7; j++) r.Add(SolidShape.Dome, (j + k) % 3 == 0 ? Wax : Shell, V(0.2f + 0.2f * k, 1.6f - 0.075f * j, 0.47f), V(0.05f, 0.045f, 0.05f), Quaternion.identity);
                Bar(r, Grey, V(0.08f, 1.63f, 0.48f), V(1.12f, 1.63f, 0.48f), 0.035f);
                return r;
            }
            case "shell picker":
            {
                var r = StiltThings.New("shell sorted in trays", 1.15f, 0.5f, seed);
                for (int k = 0; k < 2; k++)
                {
                    r.Box(Pale, V(0.02f + 0.58f * k, 0f, 0.02f), V(0.54f + 0.58f * k, 0.05f, 0.48f));
                    foreach (float z in new[] { 0.03f, 0.47f }) Slab(r, Grey, V(0.28f + 0.58f * k, 0.07f, z), V(0.54f, 0.12f, 0.025f));
                    foreach (float x in new[] { 0.03f, 0.53f }) Slab(r, Grey, V(x + 0.58f * k, 0.07f, 0.25f), V(0.025f, 0.12f, 0.46f));
                    for (int j = 0; j < 12; j++) r.Add(SolidShape.Dome, k == 0 ? Shell : j % 2 == 0 ? CityLooks.Damp : Tannin, V(0.1f + 0.12f * (j % 4) + 0.58f * k, 0.08f, 0.12f + 0.13f * (j / 4)), V(0.12f, 0.07f, 0.1f), Quaternion.Euler(15f * (j % 3), 50f * j, 0f));
                }
                return r;
            }
            default:
            {
                var r = Bench("fish being split", 1.4f, 0.54f, 0.44f, seed);
                for (int k = 0; k < 4; k++) Slab(r, k % 2 == 0 ? CityLooks.Stockfish : Shell, V(0.3f + 0.17f * k, 0.46f, 0.28f), V(0.12f, 0.04f, 0.36f), 8f * (k - 1));
                Slab(r, CityLooks.Slate, V(1.02f, 0.455f, 0.24f), V(0.05f, 0.012f, 0.26f), 24f);
                Bar(r, Mangrove, V(1.08f, 0.46f, 0.1f), V(1.13f, 0.46f, 0f), 0.03f);
                StiltParts.Basket(r, V(1.18f, 0f, 0.3f), 0.38f, 0.26f, CityLooks.Stockfish, seed);
                StiltThings.Bowl(r, V(1.24f, 0.44f, 0.38f), 0.2f, Shell, CityLooks.OldLimewash);
                Bar(r, Grey, V(0.05f, 1.66f, 0.5f), V(1.35f, 1.66f, 0.5f), 0.035f);
                for (int k = 0; k < 6; k++) StiltParts.Fish(r, V(0.18f + 0.21f * k, 1.65f, 0.5f), 0.36f + 0.1f * U(seed, k, 7291), 0f, k % 3 == 1 ? CityLooks.Smoked : CityLooks.Stockfish);
                return r;
            }
        }
    }

    public static IEnumerable<KitRecipe> Extras(string use, int seed)
    {
        switch (use)
        {
            case "stilt driver": yield return StiltThings.Leaned(seed, 4, Mangrove, 2.1f, false); yield return StiltThings.Coils(seed, 3); break;
            case "pole cutter": yield return StiltThings.Leaned(seed, 5, Fresh, 2.1f, false); yield return StiltThings.Coils(seed, 2); break;
            case "bark cutter": yield return StiltThings.Leaned(seed, 3, Mangrove, 2f, false); break;
            case "net weaver":
            case "net maker": yield return StiltThings.WallNet(seed, 1.7f); yield return StiltThings.Coils(seed, 3); break;
            case "netter": yield return StiltThings.WallNet(seed, 1.5f); yield return StiltThings.Leaned(seed, 2, Mangrove, 1.7f, true); break;
            case "mark keeper": yield return StiltThings.Leaned(seed, 2, Shell, 2f, false); break;
            case "candle maker": yield return StiltThings.Stores(seed, 1.1f, true); break;
            case "shipwright":
            case "canoe builder": yield return StiltThings.Leaned(seed, 4, Fresh, 1.8f, true); yield return StiltThings.Coils(seed, 2); break;
            case "paddle carver": yield return StiltThings.Leaned(seed, 6, Fresh, 1.75f, true); break;
            case "canoe mender": yield return StiltThings.Leaned(seed, 3, Mangrove, 1.7f, true); break;
            case "ferry keeper": yield return StiltThings.Leaned(seed, 3, Mangrove, 1.8f, true); yield return StiltThings.Coils(seed, 3); break;
            case "pot hauler": yield return StiltThings.Pots(seed, 6); yield return StiltThings.Coils(seed, 4); break;
            case "hive climber": yield return StiltThings.Coils(seed, 5); yield return StiltThings.Stores(seed, 0.9f, true); break;
            case "weaver": yield return StiltThings.Hanging(seed, 1.2f, 1.3f); break;
            case "smoker": yield return StiltThings.Pots(seed, 4); yield return StiltThings.Wood(seed + 5); break;
            case "watch keeper":
            case "lamp keeper": yield return StiltThings.Leaned(seed, 2, Grey, 2.2f, false); break;
            case "ropemaker": yield return StiltThings.Coils(seed, 6); yield return StiltThings.Coils(seed + 3, 4); break;
            case "dyer": yield return StiltThings.Hanging(seed, 1.3f, 1.35f); break;
            case "basket maker": yield return StiltThings.Leaned(seed, 3, GreyNipa, 1.7f, false); break;
            case "shell burner": yield return StiltThings.Leaned(seed, 3, Grey, 1.8f, false); break;
            case "harbour keeper": yield return StiltThings.Coils(seed, 4); yield return StiltThings.Leaned(seed, 2, Black, 2f, false); break;
            case "midwife": yield return StiltThings.Water(seed + 9); break;
            case "widow": yield return StiltThings.Leaned(seed, 1, Black, 1.8f, true); break;
            case "canoe": break;
            default: yield return StiltThings.Leaned(seed, 3, Mangrove, 1.7f, true); yield return StiltThings.Coils(seed, 2); break;
        }
    }

    enum Form { Heron, Float, Stone, Tail, Drum, Mask, Plant, Boat, Bird, Bell, Coins, Doll, Cup, Eel, Star, Row }

    static readonly Dictionary<string, (Form form, string look, string said)> owns = new()
    {
        { "the stilt driver's", (Form.Drum, Tannin, "the drum the pile gang keeps time by, its skin worn pale in the middle") },
        { "the net maker's", (Form.Star, Shell, "a dried sea star as wide as a plate, found in the first net the net maker tied") },
        { "the old mark keeper's", (Form.Stone, CityLooks.Slate, "a stone from dry land, on a red cloth: a present from a captain, and the only stone in the lane") },
        { "the candle maker's", (Form.Heron, Wax, "a heron poured in wax, never lit") },
        { "the canoe builder's", (Form.Boat, Fresh, "a model of the first canoe built here, every plank of it right") },
        { "the ferry keeper's", (Form.Bell, Wax, "a brass bell off a ship that never came back for it") },
        { "the pot hauler's", (Form.Mask, Tannin, "the claw of a crab bigger than any since, nailed up as a face") },
        { "the hive climber's", (Form.Plant, CityLooks.Turf, "a green orchid in a pot, carried down from the canopy") },
        { "the weaver's", (Form.Bird, CityLooks.Woad, "a kingfisher sewn from the only blue cloth in the quarter") },
        { "the pole cutter's", (Form.Tail, Black, "a crocodile's tail, stuffed, over the door it once came to") },
        { "the crab smoker's", (Form.Cup, Shell, "one white cup from the grid, never drunk from") },
        { "the lamp keeper's", (Form.Star, Wax, "a star of candle ends, one for every lamp that went out") },
        { "the ropemaker's", (Form.Row, Rope, "a board with every knot the ropemaker knows, and one nobody else can untie") },
        { "the dyer's", (Form.Float, CityLooks.Woad, "a jar of blue the dyer has never got twice") },
        { "the basket maker's", (Form.Doll, Mat, "a family of straw people, one for each child, sitting in a row") },
        { "the shell burner's", (Form.Coins, Shell, "a great spiral shell that came whole out of the fire") },
        { "the paddle carver's", (Form.Eel, Mangrove, "an eel carved out of one root, as long as an arm") },
        { "the harbour keeper's", (Form.Boat, Tannin, "a chalk city ship in little, with a cloth sail") },
        { "the midwife's", (Form.Row, Shell, "a string of shells, one for every child caught in this quarter") },
        { "the eldest sister's", (Form.Float, StiltParts.Shell, "a net float of glass that drifted in from nobody knows where") },
        { "the second sister's", (Form.Drum, CityLooks.Madder, "a little drum the seven of them quarrel over") },
        { "the canoe mender's", (Form.Bird, Shell, "a tern carved from a broken paddle") },
        { "the youngest sister's", (Form.Doll, CityLooks.Madder, "a doll in a red skirt, on the window side where she can see the lane") },
        { "the widow's", (Form.Heron, Black, "the prow heron of a canoe that came home empty") },
        { "the bark cutter's", (Form.Mask, Mangrove, "a face cut in bark to keep the snakes off") },
        { "the netter's", (Form.Eel, Shell, "the jaw of an eel, wide as a door latch") },
        { "the inn", (Form.Row, Wax, "a row of cups left by captains, each with its ship's knot") },
        { "the fishmonger's", (Form.Tail, Shell, "the tail of a barramundi as long as the fishmonger") },
        { "the honey seller's", (Form.Coins, Wax, "the first comb of every year, in a row of ten") },
        { "the tanner's", (Form.Star, Tannin, "a boot from the terraced cone, tanned black, and nobody knows its other") },
        { "the crab seller's", (Form.Bell, Shell, "a shell horn that calls the pickers home") },
        { "the pilot's", (Form.Boat, Tannin, "the first ship the pilot brought in through the shoals, in little, her sail set") },
        { "the letter carver's", (Form.Row, CityLooks.Madder, "every letter there is on one board, and a round one of the carver's own") },
        { "the watch keeper's", (Form.Bell, Shell, "the horn that was blown the night of the great water") },
        { "the shipwright's", (Form.Eel, Fresh, "a plank shaving as long as a boat, never broken") },
        { "the gardener's", (Form.Plant, CityLooks.Turf, "a rose from the chalk city that has not flowered yet") },
        { "the net weaver's", (Form.Bird, Rope, "a gull knotted out of net twine") },
        { "the duck keeper's raft", (Form.Bird, CityLooks.Linen, "a white duck carved for a child who feared the real ones") },
        { "the smokers' long house", (Form.Mask, Black, "a face the smoke made on a board, which nobody painted") },
        { "the tanners' long house", (Form.Drum, Tannin, "the first hide the two crews tanned together, on a drum") },
        { "the first raft", (Form.Plant, CityLooks.Turf, "a mangrove seedling in a crab shell, floating with them") },
        { "the crab picker's raft", (Form.Coins, Shell, "a row of claws by size") },
        { "the old man's raft", (Form.Boat, Black, "the canoe he means to build, a hand long") },
        { "the wide raft", (Form.Drum, Black, "an upturned pot with six pairs of small hand marks") },
        { "the twins' raft", (Form.Doll, CityLooks.Linen, "two dolls tied together at the wrist") },
        { "the last raft", (Form.Float, Wax, "a bottle with a letter in it none of them can read") },
    };

    public static string Said(string name) => owns.TryGetValue(name, out var o) ? o.said : null;

    public static KitRecipe Own(string name, int seed)
    {
        if (!owns.TryGetValue(name, out var o)) return null;
        var r = StiltThings.New("only theirs", 0.62f, 0.3f, seed);
        const float up = 1.28f;
        var c = V(0.31f, up, 0.16f);
        r.Box(Black, V(0.02f, up - 0.035f, 0.02f), V(0.6f, up, 0.3f));
        foreach (float x in new[] { 0.1f, 0.52f }) Bar(r, Mangrove, V(x, up - 0.22f, 0.29f), V(x, up - 0.03f, 0.06f), 0.035f);
        r.Box(CityLooks.Madder, V(0.12f, up, 0.03f), V(0.5f, up + 0.008f, 0.29f));
        r.Box(CityLooks.Madder, V(0.12f, up - 0.11f, 0.014f), V(0.5f, up + 0.008f, 0.022f));
        switch (o.form)
        {
            case Form.Heron: StiltParts.Heron(r, c, 0.46f, 70f, o.look); break;
            case Form.Float:
                r.Handled(o.said.Contains("net float") ? HandWords.Float : null, () =>
                {
                    r.Add(SolidShape.Dome, o.look, c + Vector3.up * 0.16f, V(0.24f, 0.12f, 0.24f), Quaternion.identity);
                    r.Add(SolidShape.Dome, o.look, c + Vector3.up * 0.05f, V(0.24f, 0.1f, 0.24f), Quaternion.Euler(180f, 0f, 0f));
                    StiltThings.Disc(r, Rope, c + Vector3.up * 0.09f, 0.255f, 0.025f);
                    Bar(r, Rope, c + Vector3.up * 0.22f, c + Vector3.up * 0.3f, 0.02f);
                });
                break;
            case Form.Stone: r.Add(SolidShape.Dome, o.look, c + Vector3.up * 0.09f, V(0.28f, 0.2f, 0.18f), Quaternion.Euler(0f, 25f, 6f)); break;
            case Form.Tail:
                for (int k = 0; k < 8; k++)
                {
                    float w = 0.17f - 0.018f * k;
                    Slab(r, o.look, c + V(-0.24f + 0.065f * k, 0.07f + 0.014f * k * (k % 2 == 0 ? 1f : 0.9f), 0f), V(0.07f, w * 0.7f, w));
                    r.Add(SolidShape.Prism, o.look, c + V(-0.24f + 0.065f * k, 0.1f + w * 0.42f + 0.012f * k, 0f), V(0.06f, 0.06f, 0.02f), Quaternion.identity);
                }
                break;
            case Form.Drum:
                r.Handled(HandWords.Drum, () =>
                {
                    StiltThings.Disc(r, o.look, c, 0.27f, 0.2f);
                    StiltThings.Disc(r, CityLooks.Linen, c + Vector3.up * 0.2f, 0.28f, 0.02f);
                    for (int k = 0; k < 8; k++) Bar(r, Rope, c + V(0.137f * Mathf.Cos(0.785f * k), 0.02f, 0.137f * Mathf.Sin(0.785f * k)), c + V(0.137f * Mathf.Cos(0.785f * k + 0.4f), 0.2f, 0.137f * Mathf.Sin(0.785f * k + 0.4f)), 0.012f);
                });
                break;
            case Form.Mask:
                r.Add(SolidShape.Dome, o.look, c + V(0f, 0.2f, 0.06f), V(0.26f, 0.12f, 0.36f), Quaternion.Euler(-90f, 0f, 0f));
                foreach (float s in new[] { -1f, 1f })
                {
                    r.Add(SolidShape.Dome, Shell, c + V(0.06f * s, 0.25f, -0.02f), V(0.05f, 0.03f, 0.05f), Quaternion.Euler(-90f, 0f, 0f));
                    Bar(r, Wax, c + V(0.12f * s, 0.32f, 0.04f), c + V(0.2f * s, 0.44f, 0.05f), 0.03f);
                }
                Slab(r, Black, c + V(0f, 0.12f, -0.01f), V(0.11f, 0.03f, 0.03f));
                break;
            case Form.Plant:
                StiltThings.Pot(r, c, 0.17f, 0.14f, CityLooks.Cob, seed);
                for (int k = 0; k < 9; k++)
                {
                    float a = 0.7f * k;
                    var way = V(Mathf.Cos(a), 0f, Mathf.Sin(a) * 0.6f);
                    StiltParts.Slat(r, o.look, c + Vector3.up * 0.13f, c + Vector3.up * (0.24f + 0.03f * (k % 4)) + way * 0.09f, 0.035f, 0.01f, Vector3.up);
                    StiltParts.Slat(r, o.look, c + Vector3.up * (0.24f + 0.03f * (k % 4)) + way * 0.09f, c + Vector3.up * (0.2f + 0.05f * (k % 3)) + way * 0.2f, 0.045f, 0.01f, Vector3.up);
                }
                foreach (float x in new[] { -0.04f, 0.03f, 0.08f }) r.Add(SolidShape.Dome, CityLooks.Madder, c + V(x, 0.4f - 0.6f * Mathf.Abs(x), 0f), V(0.05f, 0.04f, 0.05f), Quaternion.identity);
                Bar(r, o.look, c + Vector3.up * 0.13f, c + V(0.02f, 0.38f, 0f), 0.012f);
                break;
            case Form.Boat:
                StiltParts.Canoe(r, c + Vector3.up * 0.05f, 90f, 0.56f, seed, false, o.look, false, 0f, 0.24f);
                foreach (float x in new[] { -0.14f, 0.14f }) Slab(r, Mangrove, c + V(x, 0.03f, 0f), V(0.03f, 0.06f, 0.14f));
                if (o.look != Tannin) break;
                Bar(r, Mangrove, c + Vector3.up * 0.1f, c + Vector3.up * 0.46f, 0.014f);
                Slab(r, CityLooks.Linen, c + V(0.02f, 0.31f, 0f), V(0.26f, 0.2f, 0.01f));
                break;
            case Form.Bird:
                r.Add(SolidShape.Dome, o.look, c + Vector3.up * 0.12f, V(0.22f, 0.1f, 0.1f), Quaternion.Euler(0f, 0f, 12f));
                r.Add(SolidShape.Dome, CityLooks.Linen, c + Vector3.up * 0.06f, V(0.2f, 0.06f, 0.09f), Quaternion.Euler(180f, 0f, 0f));
                r.Add(SolidShape.Dome, o.look, c + V(-0.1f, 0.2f, 0f), V(0.09f, 0.09f, 0.08f), Quaternion.identity);
                Bar(r, Black, c + V(-0.13f, 0.195f, 0f), c + V(-0.25f, 0.19f, 0f), 0.02f);
                foreach (float s in new[] { -1f, 1f }) StiltParts.Slat(r, o.look, c + V(-0.02f, 0.14f, 0.04f * s), c + V(0.18f, 0.2f, 0.12f * s), 0.09f, 0.014f, Vector3.up);
                Bar(r, Mangrove, c, c + Vector3.up * 0.09f, 0.02f);
                break;
            case Form.Bell:
                r.Handled(o.said.Contains("horn") ? HandWords.Horn : HandWords.Bell, () =>
                {
                    r.Add(SolidShape.Cone, o.look, c + Vector3.up * 0.2f, V(0.24f, 0.3f, 0.24f), Quaternion.identity);
                    StiltThings.Disc(r, o.look, c + Vector3.up * 0.04f, 0.27f, 0.04f);
                    StiltThings.Disc(r, Rope, c + Vector3.up * 0.34f, 0.07f, 0.05f, SolidShape.Round);
                });
                break;
            case Form.Coins:
                for (int k = 0; k < 7; k++) r.Add(SolidShape.Dome, o.look, c + V(-0.24f + 0.08f * k, 0.035f + 0.008f * k, 0.02f), V(0.05f + 0.008f * k, 0.07f + 0.016f * k, 0.06f + 0.01f * k), Quaternion.Euler(0f, 30f * k, 0f));
                break;
            case Form.Doll:
                for (int k = 0; k < (o.look == Mat ? 4 : 2); k++)
                {
                    var p = c + V(o.look == Mat ? -0.21f + 0.14f * k : -0.08f + 0.16f * k, 0f, 0f);
                    float s = o.look == Mat ? 0.8f + 0.12f * (k % 3) : 1.2f;
                    r.Add(SolidShape.Cone, o.look, p + Vector3.up * (0.08f * s), V(0.12f, 0.16f * s, 0.1f), Quaternion.identity);
                    r.Add(SolidShape.Dome, CityLooks.Cob, p + Vector3.up * (0.19f * s), V(0.065f, 0.07f, 0.065f), Quaternion.identity);
                    r.Add(SolidShape.Cone, Black, p + Vector3.up * (0.225f * s), V(0.08f, 0.04f, 0.08f), Quaternion.identity);
                    Bar(r, CityLooks.Cob, p + V(-0.08f, 0.1f * s, -0.01f), p + V(0.08f, 0.1f * s, -0.01f), 0.02f);
                }
                break;
            case Form.Cup:
                r.Handled(HandWords.Cup, () =>
                {
                    r.Add(SolidShape.Dome, o.look, c + Vector3.up * 0.13f, V(0.2f, 0.16f, 0.2f), Quaternion.Euler(180f, 0f, 0f));
                    StiltThings.Disc(r, o.look, c, 0.12f, 0.05f);
                });
                break;
            case Form.Eel:
                for (int k = 0; k < 9; k++)
                {
                    Vector3 P(int j) => c + V(-0.27f + 0.06f * j, 0.06f + 0.035f * Mathf.Sin(j * 1.1f), 0.05f * Mathf.Sin(j * 0.9f));
                    Bar(r, o.look, P(k), P(k + 1), 0.06f - 0.005f * k);
                }
                break;
            case Form.Star:
                for (int k = 0; k < 5; k++)
                {
                    float a = 1.2566f * k + 1.571f;
                    var mid = c + V(0f, 0.24f, 0.09f);
                    StiltParts.Slat(r, o.look, mid, mid + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.12f, 0.085f, 0.035f, Vector3.back);
                    StiltParts.Slat(r, o.look, mid + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.1f, mid + V(Mathf.Cos(a), Mathf.Sin(a), 0f) * 0.22f, 0.045f, 0.025f, Vector3.back);
                }
                break;
            default:
                Slab(r, Pale, c + V(0f, 0.22f, 0.1f), V(0.56f, 0.4f, 0.03f));
                for (int k = 0; k < 15; k++) r.Add(SolidShape.Dome, k % 5 == 2 ? Tannin : o.look, c + V(-0.21f + 0.105f * (k % 5), 0.34f - 0.12f * (k / 5), 0.075f), V(0.06f, 0.03f, 0.06f), Quaternion.Euler(-90f, 0f, 0f));
                break;
        }
        return r;
    }
}
