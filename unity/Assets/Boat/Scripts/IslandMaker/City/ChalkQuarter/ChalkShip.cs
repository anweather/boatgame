using System;
using System.Collections.Generic;
using UnityEngine;

// The crew's ship on her slip in the five states she is paid for (docs/design/adr/0021-the-ship-is-the-boat-the-game-is-played-from.md, #1655): her keel, her ribs, her planks, her deck and masts, her sails and name; 28 m long and 7 m broad on the ship's own lines (HulkCityHulls.Ship, read off the ship's hull), a fore castle and a higher stern castle. Drawn in the slip's frame: z up the slip from her stern, x across it, y up from the ground ways, all of it leaning with the slip's grade. With her stand what holds her up and what is wanted at each state: keel blocks, bilge shores, ribbands, staging with its ladders, and the great sheer legs over her.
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

    public static float Half(float s) => Mathf.Max(0.05f, Station(HulkCityHulls.Ship.half, s) * HulkCityHulls.Ship.beam * 0.5f);

    static float Sheer(float s)
    {
        float u = s / Length * 2f - 1f;
        return Blocks + 0.5f + 4.6f + 0.4f * u * u;
    }

    static float Bottom(float s) => Sheer(s) - Station(HulkCityHulls.Ship.height, s);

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

    public const float Middle = 14f, Gunwale = 6.2f;

    public static PlaceShip Stands(int state)
    {
        var up = ChalkQuarterGround.SlipUp;
        var at = ChalkQuarterGround.OnSlip(Foot, 0f);
        var turn = Quaternion.Euler(0f, Mathf.Atan2(up.x, up.y) * Mathf.Rad2Deg, 0f);
        return new PlaceShip(new Vector3(at.x, ChalkQuarterGround.SlipLevel(Foot), at.y) + turn * On(0f, Gunwale, Middle), turn * Quaternion.Euler(-Mathf.Atan(Grade) * Mathf.Rad2Deg, 0f, 0f), state);
    }

    public static IEnumerable<KitRecipe> Of(int state)
    {
        yield return Held(state);
        yield return Legs(state);
        if (state is 2 or 3 or 4) yield return Staging(state);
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
