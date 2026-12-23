using System;
using System.Collections.Generic;
using UnityEngine;

// The crew's ship on her slip in the five states she is paid for (docs/design/adr/0021, #1655): her keel, her ribs, her planks, her deck and masts, her sails and name; 28 m long and 7 m broad on the ship's own lines (HulkKit.Ship, read off the ship's hull), a fore castle and a higher stern castle. Drawn in the slip's frame: z up the slip from her stern, x across it, y up from the ground ways, all of it leaning with the slip's grade. With her stand what holds her up and what is wanted at each state: keel blocks, bilge shores, ribbands, staging with its ladders, and the great sheer legs over her.
public static class ChalkShip
{
    public const float Length = 28f, Blocks = 1.1f, Foot = 9.5f, LegsAt = 12.5f, LegsHigh = 29f, Head = 39.5f;
    const string Oak = ChalkParts.Oak, Dark = ChalkParts.DarkOak, Fresh = CityLooks.FreshPlank, Ash = ChalkParts.Ash, Rope = ChalkParts.Rope, Tar = CityLooks.Tarred, Linen = ChalkParts.Linen, Red = ChalkParts.Red, White = ChalkParts.White, Gold = ChalkParts.Gold;
    const float Grade = ChalkQuarterGround.SlipGrade, Squared = 2.7f;

    static float U(int k, int salt) => ChalkParts.U(91, k, salt);

    static float Station(float[] of, float s)
    {
        float t = Mathf.Clamp(s / Length * 8f, 0f, 8f);
        int i = Mathf.Min((int)t, 7);
        float P(int k) => of[Mathf.Clamp(k, 0, 8)];
        float u = t - i;
        return Mathf.Max(0f, 0.5f * (2f * P(i) + (P(i + 1) - P(i - 1)) * u + (2f * P(i - 1) - 5f * P(i) + 4f * P(i + 1) - P(i + 2)) * u * u + (3f * P(i) - P(i - 1) - 3f * P(i + 1) + P(i + 2)) * u * u * u));
    }

    public static float Half(float s) => Mathf.Max(0.05f, Station(HulkKit.Ship.half, s) * HulkKit.Ship.beam * 0.5f);

    static float Sheer(float s)
    {
        float u = s / Length * 2f - 1f;
        return Blocks + 0.5f + 4.6f + 0.4f * u * u;
    }

    static float Bottom(float s) => Sheer(s) - Station(HulkKit.Ship.height, s);

    static float Castle(float s) => s < 5.6f ? 2.6f : s > 22.4f ? 2.0f : 0f;

    public static float Top(float s) => Sheer(s) + Castle(s) + 0.9f;

    public static Vector3 At(float s, float side, float t)
    {
        float low = Bottom(s), high = Sheer(s), h = Half(s);
        if (t > 1f) return On(side * h * (1f + 0.03f * (t - 1f)), high + (t - 1f), s);
        return On(side * h * Mathf.Pow(1f - Mathf.Pow(1f - t, Squared), 1f / Squared), Mathf.Lerp(low, high, t), s);
    }

    static Vector3 On(float x, float y, float s) => new(x, y + Grade * s, s);

    static KitRecipe Made(string name) => new("chalk", name, BuildingRole.Street, true, 1f, 1f, 91);

    public static IEnumerable<KitRecipe> Of(int state)
    {
        yield return Held(state);
        yield return Keel();
        if (state >= 2) yield return Ribs(state);
        if (state >= 3) yield return Planks(state);
        if (state >= 4) yield return Decked(state);
        if (state >= 5) yield return Rigged();
        yield return Legs(state);
        if (state is 2 or 3 or 4) yield return Staging(state);
    }

    static KitRecipe Keel()
    {
        var r = Made("her keel");
        r.Begin(KitPart.Beam, Oak);
        for (int k = 0; k < 5; k++) ChalkParts.Slat(r, k % 2 == 0 ? Oak : Dark, On(0f, Blocks + 0.25f, 0.8f + 4.9f * k), On(0f, Blocks + 0.25f, 0.8f + 4.9f * (k + 1) + (k < 4 ? 0.3f : 0f)), 0.42f, 0.5f, Vector3.up);
        Vector3 last = On(0f, Blocks + 0.3f, 25f);
        for (int k = 1; k <= 7; k++)
        {
            float a = Mathf.PI * 0.5f * k / 7f;
            var p = On(0f, Blocks + 0.3f + 6.6f * (1f - Mathf.Cos(a)), 25f + 4.1f * Mathf.Sin(a));
            ChalkParts.Slat(r, k % 2 == 0 ? Oak : Dark, last, p, 0.36f, 0.52f, Vector3.right);
            last = p;
        }
        ChalkParts.Slat(r, Oak, On(0f, Blocks + 0.1f, 1.1f), On(0f, Sheer(0f) + 0.6f, -0.35f), 0.4f, 0.55f, Vector3.right);
        ChalkParts.Slat(r, Dark, On(0f, Blocks + 0.7f, 1.4f), On(0f, Blocks + 2.6f, 0.55f), 0.34f, 0.5f, Vector3.right);
        return r;
    }

    static KitRecipe Ribs(int state)
    {
        var r = Made("her ribs");
        r.Begin(KitPart.Beam, Oak);
        int n = 27;
        for (int k = 0; k < n; k++)
        {
            float s = Mathf.Lerp(0.3f, 26.6f, k / (n - 1f)), over = Castle(s) + 0.9f;
            if (state >= 3 && k % 2 == 1) continue;
            string look = k % 4 == 3 ? Oak : k % 3 == 1 ? Ash : Fresh;
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3 last = At(s, side, 0.02f);
                foreach (float t in state >= 3 ? new[] { 0.55f, 1f, 1f + over } : new[] { 0.1f, 0.24f, 0.45f, 0.72f, 1f, 1f + over })
                {
                    var p = At(s, side, t);
                    ChalkParts.Slat(r, look, last, p, 0.26f, t > 0.8f ? 0.3f : 0.38f, Vector3.right * side);
                    last = p;
                }
            }
            if (k is > 0 and < 26 && state == 2) ChalkParts.Slat(r, look, At(s, -1f, 0.03f) + Vector3.up * 0.12f, At(s, 1f, 0.03f) + Vector3.up * 0.12f, 0.24f, 0.34f, Vector3.up);
            if (state == 2 && k % 4 == 2) ChalkParts.Slat(r, Ash, At(s, -1f, 0.98f), At(s, 1f, 0.98f), 0.16f, 0.12f, Vector3.up);
        }
        if (state != 2) return r;
        foreach (float t in new[] { 0.3f, 0.66f, 1f })
            for (int side = -1; side <= 1; side += 2)
                for (int k = 0; k < 12; k++)
                {
                    float a = Mathf.Lerp(0.2f, 26.8f, k / 12f), b = Mathf.Lerp(0.2f, 26.8f, (k + 1f) / 12f);
                    ChalkParts.Slat(r, Ash, At(a, side, t) + Vector3.right * side * 0.16f, At(b, side, t) + Vector3.right * side * 0.16f, 0.16f, 0.07f, Vector3.right * side);
                }
        return r;
    }

    static KitRecipe Planks(int state)
    {
        var r = Made("her planks");
        var g = new Grown(r);
        const int strakes = 12, along = 26;
        for (int side = -1; side <= 1; side += 2)
        {
            int e = side;
            float S(int j) => Mathf.Lerp(0f, 27.9f, j / (float)along);
            Vector3 P(int i, int j)
            {
                float s = S(j), t = i / (float)strakes;
                var p = At(s, e, t) + Vector3.right * e * 0.13f;
                if (s > 26.6f) p.x *= Mathf.Clamp01((27.95f - s) / 1.35f) * 0.9f + 0.1f;
                return p;
            }
            g.Sheet(strakes, along, P, (i, j) => i < 6 ? Tar : i == 9 ? Dark : (i + j / 5) % 3 == 0 ? Fresh : (i * 3 + j / 4) % 4 == 0 ? Dark : Oak, false, e > 0);
            var inner = new Grown(r) { shown = GrownShown.Whole };
            inner.Sheet(6, along / 2, (i, j) => { var p = P(i * 2, j * 2); return p - Vector3.right * e * 0.1f; }, (_, _) => Dark, false, e < 0);
            foreach (var (from, to) in new[] { (0f, 5.6f), (22.4f, 27.6f) })
                for (int k = 0; k < 5; k++)
                    for (int q = 0; q < 6; q++)
                    {
                        float a = Mathf.Lerp(from, to, q / 6f), b = Mathf.Lerp(from, to, (q + 1f) / 6f), h = Castle((from + to) * 0.5f) + 0.75f, y = 1f + h * (k + 0.5f) / 5f;
                        if (state == 3 && k > 2) continue;
                        ChalkParts.Slat(r, (k + q) % 3 == 0 ? Fresh : k == 4 ? ChalkParts.PaleBlue : Oak, At(a, e, y) + Vector3.right * e * 0.15f, At(b, e, y) + Vector3.right * e * 0.15f, h / 5f - 0.02f, 0.09f, Vector3.right * e);
                    }
        }
        float hs = Half(0f);
        r.Begin(KitPart.Plank, Oak);
        for (int k = 0; k < 9; k++)
        {
            float t = 0.36f + 0.07f * k;
            var a = At(0f, -1f, t);
            var b = At(0f, 1f, t);
            ChalkParts.Slat(r, k < 3 ? Tar : k % 2 == 0 ? Oak : Fresh, a + Vector3.back * 0.12f, b + Vector3.back * 0.12f, 0.32f, 0.12f, Vector3.back);
        }
        if (state >= 4)
            for (int k = 0; k < 8; k++) ChalkParts.Slat(r, k % 3 == 0 ? Fresh : Oak, On(-hs, Sheer(0f) + 0.2f + 0.42f * k, -0.14f - 0.05f * k), On(hs, Sheer(0f) + 0.2f + 0.42f * k, -0.14f - 0.05f * k), 0.41f, 0.12f, Vector3.back);
        return r;
    }

    static KitRecipe Decked(int state)
    {
        var r = Made("her deck and masts");
        r.Begin(KitPart.Decking, Fresh);
        void Deck(float from, float to, float up)
        {
            int n = Mathf.RoundToInt((to - from) / 1.4f);
            for (int k = 0; k < n; k++)
            {
                float a = Mathf.Lerp(from, to, (float)k / n), b = Mathf.Lerp(from, to, (k + 1f) / n), h = Mathf.Min(Half(a), Half(b)) - 0.05f;
                r.Add(SolidShape.Box, k % 2 == 0 ? Fresh : Oak, (On(0f, Sheer(a) + up, a) + On(0f, Sheer(b) + up, b)) * 0.5f, new Vector3(h * 2f, 0.14f, b - a + 0.02f), Quaternion.Euler(-Mathf.Atan(Grade) * Mathf.Rad2Deg, 0f, 0f));
            }
        }
        Deck(5.4f, 22.6f, -0.6f);
        Deck(0f, 5.6f, 2f);
        Deck(22.4f, 27.2f, 1.6f);
        foreach (float s in new[] { 5.5f, 22.5f })
            for (int k = -3; k <= 3; k++)
                if (k != 0) r.Add(SolidShape.Box, Mathf.Abs(k) % 2 == 0 ? Oak : Fresh, On(k * 0.86f, Sheer(s) + 0.6f, s), new Vector3(0.84f, 2.6f, 0.1f), Quaternion.identity);
        for (int side = -1; side <= 1; side += 2)
        {
            for (int k = 0; k < 12; k++)
            {
                float a = 5.6f + 1.4f * k;
                ChalkParts.Bar(r, Oak, At(a, side, 1f), At(a, side, 1.95f), 0.09f, SolidShape.Box);
                ChalkParts.Slat(r, Dark, At(a, side, 1.95f), At(a + 1.4f, side, 1.95f), 0.16f, 0.1f, Vector3.up);
            }
            for (int k = 0; k < 12; k++)
            {
                float s = 7.4f + 1.2f * k;
                r.Add(SolidShape.Box, CityLooks.Soot, At(s, side, 0.56f) + Vector3.right * side * 0.13f, new Vector3(0.1f, 0.3f, 0.26f), Quaternion.identity);
            }
        }
        foreach (var (s, high, thick) in new[] { (14.75f, 22f, 0.62f), (20.75f, 19f, 0.56f), (8.75f, 17f, 0.52f) })
        {
            var foot = On(0f, Sheer(s) - 0.6f, s);
            r.Add(SolidShape.Round, Oak, foot + Vector3.up * high * 0.3f, new Vector3(thick, high * 0.6f, thick), Quaternion.identity);
            r.Add(SolidShape.Round, Fresh, foot + Vector3.up * high * 0.79f, new Vector3(thick * 0.66f, high * 0.42f, thick * 0.66f), Quaternion.identity);
            r.Add(SolidShape.Round, Dark, foot + Vector3.up * high * 0.6f, new Vector3(thick * 1.5f, 0.3f, thick * 1.5f), Quaternion.identity);
            for (int side = -1; side <= 1; side += 2) foreach (float b in new[] { -1.4f, 0f }) ChalkParts.Bar(r, Rope, At(s + b, side, 1.9f), foot + Vector3.up * high * 0.62f, 0.05f, SolidShape.Box);
        }
        var nest = On(0f, Sheer(14.75f) + 10.6f, 14.75f);
        r.Add(SolidShape.Round, Oak, nest, new Vector3(2.4f, 0.2f, 2.4f), Quaternion.identity);
        for (int k = 0; k < 10; k++)
        {
            float a = k * 0.628f;
            var p = nest + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 1.15f;
            ChalkParts.Bar(r, Oak, p, p + Vector3.up, 0.08f, SolidShape.Box);
            float b = a + 0.628f;
            ChalkParts.Bar(r, Oak, p + Vector3.up, nest + new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * 1.15f + Vector3.up, 0.09f, SolidShape.Box);
        }
        ChalkParts.Bar(r, Oak, On(0f, Sheer(26f) + 1.9f, 25.4f), On(0f, Sheer(26f) + 4.2f, 34.2f), 0.34f);
        return r;
    }

    static KitRecipe Rigged()
    {
        var r = Made("her sails and name");
        r.Begin(KitPart.Beam, Ash);
        foreach (var (s, low, wide, up, narrow) in new[] { (14.75f, 9.6f, 12.4f, 16.4f, 9f), (20.75f, 8.6f, 11f, 14.6f, 8.2f), (8.75f, 7.8f, 9.6f, 13f, 7.2f) })
        {
            float deck = Sheer(s) - 0.6f, z = s - 0.55f;
            foreach (var (y, w) in new[] { (low, wide), (up, narrow) }) ChalkParts.Bar(r, Ash, On(-w * 0.5f, deck + y, z), On(w * 0.5f, deck + y, z), 0.26f);
            var g = new Grown(r);
            float foot = s == 14.75f ? 3.4f : 3.8f;
            ChalkParts.TwoSided(g, 6, 4, (i, j) =>
            {
                float t = j / 4f, a = i / 6f * 2f - 1f;
                return On(a * Mathf.Lerp(wide, wide * 1.02f, t) * 0.47f, deck + Mathf.Lerp(low - 0.1f, foot, t) + 0.5f * a * a * t, z - 0.2f - 1.1f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 0.9f)) * (1f - a * a * 0.6f));
            }, Linen);
            ChalkParts.TwoSided(g, 6, 3, (i, j) =>
            {
                float t = j / 3f, a = i / 6f * 2f - 1f;
                return On(a * Mathf.Lerp(narrow, wide * 0.94f, t) * 0.47f, deck + Mathf.Lerp(up - 0.1f, low + 0.5f, t), z - 0.2f - 0.8f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, t * 0.9f)) * (1f - a * a * 0.6f));
            }, ChalkParts.Wool);
        }
        ChalkThings.HorseMark(r, On(0f, Sheer(14.75f) + 6f, 12.6f), 0.034f, Vector3.right, ChalkParts.Blue, 0.05f);
        ChalkParts.Cloth(r, Red, On(0f, Sheer(14.75f) + 21.3f, 14.6f), On(0.6f, Sheer(14.75f) + 20.9f, 8.4f), 1.1f, 7, 0.7f, 8);
        ChalkParts.Cloth(r, Red, On(0f, Sheer(20.75f) + 18.2f, 20.6f), On(0.5f, Sheer(20.75f) + 18f, 16.8f), 0.8f, 8, 0.5f, 6);
        ChalkParts.Cloth(r, Red, On(0f, Sheer(8.75f) + 16.2f, 8.6f), On(0.5f, Sheer(8.75f) + 16f, 4.8f), 0.8f, 9, 0.5f, 6);
        r.Begin(KitPart.Panel, White);
        r.Add(SolidShape.Box, White, On(0f, Sheer(0f) + 1.1f, -0.36f), new Vector3(3.2f, 0.62f, 0.1f), Quaternion.identity);
        for (int k = 0; k < 8; k++)
        {
            float x = -1.25f + 0.36f * k;
            r.Add(SolidShape.Box, Dark, On(x, Sheer(0f) + 1.1f, -0.43f), new Vector3(0.07f, 0.4f, 0.04f), Quaternion.identity);
            if (k % 3 != 1) r.Add(SolidShape.Box, Dark, On(x + 0.1f, Sheer(0f) + (k % 2 == 0 ? 1.26f : 0.96f), -0.43f), new Vector3(0.2f, 0.07f, 0.04f), Quaternion.identity);
        }
        foreach (float x in new[] { -1.1f, 0f, 1.1f })
        {
            r.Add(SolidShape.Box, Gold, On(x, Sheer(0f) + 2.4f, -0.46f), new Vector3(0.8f, 0.96f, 0.06f), Quaternion.identity);
            r.Add(SolidShape.Box, CityLooks.Soot, On(x, Sheer(0f) + 2.4f, -0.5f), new Vector3(0.62f, 0.78f, 0.04f), Quaternion.identity);
        }
        for (int side = -1; side <= 1; side += 2) ChalkParts.Lamp(r, On(side * 1.7f, Sheer(0f) + 4.4f, -0.7f), 0.2f, 1.3f);
        ChalkThings.Ram(r, On(0f, Sheer(28f) + 2.1f, 29.3f), 1.5f, White);
        return r;
    }

    static KitRecipe Held(int state)
    {
        var r = Made("keel blocks and shores");
        r.Begin(KitPart.Footing, Dark);
        for (int k = 0; k < 14; k++)
        {
            float s = 1.2f + 1.9f * k;
            for (int j = 0; j < 3; j++) r.Add(SolidShape.Box, (k + j) % 3 == 0 ? Oak : Dark, On(0f, 0.18f + 0.36f * j, s), new Vector3(1.5f - 0.32f * j, 0.35f, 0.6f), Quaternion.Euler(0f, 5f * (U(k * 3 + j, 8901) - 0.5f), 0f));
        }
        foreach (float x in new[] { -2.1f, 2.1f })
            for (int k = 0; k < 6; k++) ChalkParts.Slat(r, k % 2 == 0 ? Dark : Oak, On(x, 0.1f, -9f + 8f * k), On(x, 0.1f, -9f + 8f * (k + 1)), 0.55f, 0.36f, Vector3.up);
        for (int k = 0; k < 17; k++) r.Add(SolidShape.Box, ChalkParts.GreyOak, On(0f, -0.04f, -8f + 2.6f * k), new Vector3(7f, 0.2f, 0.42f), Quaternion.identity);
        if (state < 2) return r;
        for (int k = 0; k < 8; k++)
            for (int side = -1; side <= 1; side += 2)
            {
                float s = 2.6f + 3.1f * k;
                var up = At(s, side, 0.62f) + Vector3.right * side * 0.12f;
                ChalkParts.Bar(r, k % 2 == 0 ? Ash : Oak, On(side * (Half(s) + 2.6f), 0f, s), up, 0.24f);
                r.Add(SolidShape.Box, Dark, On(side * (Half(s) + 2.7f), 0.08f, s), new Vector3(0.7f, 0.2f, 0.5f), Quaternion.identity);
            }
        return r;
    }

    static KitRecipe Legs(int state)
    {
        var r = Made("the sheer legs");
        r.Begin(KitPart.Tower, Ash);
        float s = LegsAt + 6f * (state >= 4 ? 0.4f : 0f);
        var head = On(0f, LegsHigh, s - 1.6f);
        for (int side = -1; side <= 1; side += 2)
        {
            var foot = On(side * 6.9f, 0.2f, s);
            var mid = Vector3.Lerp(foot, head, 0.52f);
            ChalkParts.Bar(r, Ash, foot, mid, 0.8f);
            ChalkParts.Bar(r, Ash, mid, Vector3.LerpUnclamped(foot, head, 1.05f), 0.6f);
            foreach (float t in new[] { 0.3f, 0.52f, 0.75f }) r.Add(SolidShape.Round, Rope, Vector3.Lerp(foot, head, t), new Vector3(0.72f, 0.5f, 0.72f), Quaternion.FromToRotation(Vector3.up, (head - foot).normalized));
            r.Add(SolidShape.Box, ChalkParts.Sarsen, On(side * 6.9f, 0.15f, s), new Vector3(1.3f, 0.6f, 1.3f), Quaternion.identity);
            ChalkParts.Bar(r, Rope, head, On(side * 5f, 0.5f, 44f), 0.09f);
        }
        ChalkParts.Slat(r, Ash, Vector3.Lerp(On(-6.9f, 0.2f, s), head, 0.62f), Vector3.Lerp(On(6.9f, 0.2f, s), head, 0.62f), 0.26f, 0.26f, Vector3.up);
        ChalkParts.Bar(r, Rope, head, On(-2f, -1.2f, -12f), 0.09f);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Round, Rope, head + Vector3.down * (0.1f + 0.25f * k), new Vector3(1f - 0.1f * k, 0.26f, 0.9f), Quaternion.identity);
        r.Add(SolidShape.Round, Oak, head + Vector3.down * 1.5f, new Vector3(0.8f, 0.36f, 0.8f), Quaternion.Euler(0f, 0f, 90f));
        ChalkParts.Cloth(r, Red, head + Vector3.up * 1.6f, head + new Vector3(0.6f, 1.2f, -5.4f), 1.5f, 5, 0.7f, 8);
        ChalkParts.Bar(r, Ash, head, head + Vector3.up * 1.8f, 0.1f);
        float low = state switch { 1 => 6.2f, 2 => 14f, 3 => 13f, 4 => 19f, _ => 17f };
        var hook = On(state == 2 ? 0.4f : 0f, low, s - 1.4f);
        foreach (float x in new[] { -0.16f, 0.16f }) ChalkParts.Bar(r, Rope, head + new Vector3(x, -1.6f, 0f), hook + new Vector3(x, 0.4f, 0f), 0.06f);
        r.Add(SolidShape.Round, Oak, hook + Vector3.up * 0.2f, new Vector3(0.6f, 0.3f, 0.6f), Quaternion.Euler(0f, 0f, 90f));
        if (state == 1) ChalkParts.Slat(r, Oak, hook + new Vector3(-0.2f, -1.3f, -3.4f), hook + new Vector3(0.2f, -1.1f, 3.4f), 0.45f, 0.5f, Vector3.up);
        if (state == 2)
        {
            Vector3 last = Vector3.zero;
            for (int k = 0; k <= 10; k++)
            {
                float t = k / 5f - 1f;
                var p = hook + new Vector3(Mathf.Sign(t) * 3.2f * Mathf.Pow(1f - Mathf.Pow(1f - Mathf.Abs(t), Squared), 1f / Squared), -5.6f + 4.6f * Mathf.Abs(t), 0.5f * t);
                if (k > 0) ChalkParts.Slat(r, Fresh, last, p, 0.22f, 0.3f, Vector3.forward);
                last = p;
            }
            foreach (int side in new[] { -1, 1 }) ChalkParts.Bar(r, Rope, hook, hook + new Vector3(side * 3f, -1.8f, 0.3f * side), 0.05f);
        }
        if (state == 1) foreach (int side in new[] { -1, 1 }) ChalkParts.Bar(r, Rope, hook, hook + new Vector3(0f, -1.1f, 2.4f * side), 0.05f);
        var post = On(-4.6f, 0f, 42f);
        r.Add(SolidShape.Round, Oak, post + Vector3.up * 0.75f, new Vector3(0.8f, 1.5f, 0.8f), Quaternion.identity);
        foreach (float a in new[] { 20f, 110f }) r.Add(SolidShape.Box, Ash, post + Vector3.up * 1.15f, new Vector3(4.4f, 0.13f, 0.13f), Quaternion.Euler(0f, a, 0f));
        r.Add(SolidShape.Round, Rope, post + Vector3.up * 0.6f, new Vector3(1.05f, 0.6f, 1.05f), Quaternion.identity);
        ChalkParts.Bar(r, Rope, post + Vector3.up * 0.6f, On(-6.9f, 1.4f, s + 0.4f), 0.07f);
        ChalkParts.Bar(r, Rope, On(-6.9f, 1.4f, s + 0.4f), head + Vector3.down * 1.4f, 0.06f);
        return r;
    }

    public const float LadderAt = 24.2f, StageOut = 1.15f;

    public static float StageUp(int state, int tier) => state == 4 ? 5.2f + 0f * tier : 2.9f + 2.6f * tier;

    static KitRecipe Staging(int state)
    {
        var r = Made("the staging");
        r.Begin(KitPart.Decking, Ash);
        for (int side = -1; side <= 1; side += 2)
            for (int tier = 0; tier < (state == 4 ? 1 : 2); tier++)
            {
                float up = StageUp(state, tier);
                for (int k = 0; k < 6; k++)
                {
                    float a = 3.4f + 3.6f * k, b = a + 3.6f, xa = side * (Half(a) + StageOut), xb = side * (Half(b) + StageOut);
                    foreach (float o in new[] { -0.42f, 0f, 0.42f }) ChalkParts.Slat(r, (k + tier) % 2 == 0 ? ChalkParts.GreyOak : Ash, On(xa + o, up, a), On(xb + o, up, b), 0.4f, 0.07f, Vector3.up);
                    if (tier == 0) foreach (float o in new[] { -0.55f, 0.6f }) ChalkParts.Bar(r, Ash, On(xa + side * o, 0f, a), On(xa + side * o, state == 4 ? 6.4f : 8.6f, a), 0.15f);
                    ChalkParts.Bar(r, Ash, On(xa - side * 0.7f, up - 0.12f, a), On(xa + side * 0.75f, up - 0.12f, a), 0.11f);
                    ChalkParts.Bar(r, Ash, On(xa + side * 0.62f, up + 1f, a), On(xb + side * 0.62f, up + 1f, b), 0.08f);
                }
                float x = side * (Half(25f) + StageOut + 1.25f * tier), from = 31f + 5f * tier;
                ChalkParts.Flight(r, On(x, 0f, from), On(x, up, 25.02f), 1.05f, ChalkParts.GreyOak, Ash);
                if (tier == 1) for (int q = 0; q < 2; q++) ChalkParts.Slat(r, ChalkParts.GreyOak, On(x - side * 1.9f, up, 24.8f - 0.44f * q), On(x + side * 0.55f, up, 24.8f - 0.44f * q), 0.42f, 0.08f, Vector3.up);
            }
        return r;
    }
}
