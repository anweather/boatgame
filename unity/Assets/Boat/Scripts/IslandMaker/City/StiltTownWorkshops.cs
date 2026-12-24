using System;
using UnityEngine;

// The stilt quarter's tannery and its canoe yard (StiltTownKit).
public static class StiltTownWorkshops
{
    const string Mangrove = StiltParts.Mangrove, Black = StiltParts.Black, Nipa = StiltParts.Nipa, Shell = StiltParts.Shell, Tannin = StiltParts.Tannin, Grey = StiltParts.GreyPole, Pale = StiltParts.Pale;

    static float U(int seed, int k, int salt) => StiltParts.U(seed, k, salt);

    internal static void TanneryOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, zr = 7.8f, top = h.eaves, x0 = 0.4f, x1 = w - 0.4f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, d - 0.05f, 0f, below, sea, seed, 2.4f, 0.26f, false, 0.2f);
        StiltParts.Deck(r, 0f, 0f, w, d, 0f, true, seed, 0.2f);
        TanneryFrame(r, h, mid, zr, x0, x1);
        var f = new StiltParts.Roof(true, x0, x1, 0.5f, zr, top, h.rise, 0.75f, 0.7f, 0.6f, 0.3f, 1.4f, 0.8f);
        StiltParts.Gabled(r, f, seed, 0.55f);
        StiltParts.Gable(r, f, zr - 0.1f, top, seed, true);
        for (int k = 0; k < 7; k++)
        {
            float x = mid + (k - 3) * 0.8f, high = f.HalfAt(top + 0.5f, f.TAt(0.5f));
            if (Mathf.Abs(x - mid) + 0.4f < high) StiltParts.Slat(r, k % 3 == 1 ? CityLooks.Madder : Tannin, new Vector3(x, top + 0.45f + 1.1f * (1f - Mathf.Abs(k - 3) / 3.6f), 0.42f), new Vector3(x, top - 0.15f, 0.36f), 0.72f, 0.03f, Vector3.back);
        }
        TanningTubs(r, h);
        BarkRolls(r);
        DryingHides(r, h, mid, zr);
        StiltParts.Lamp(r, new Vector3(mid - 1.4f, top, 0.5f), 0.55f, seed);
        StiltParts.Lamp(r, new Vector3(mid, top, zr), 0.6f, seed + 1);
        StiltTownKit.Entered(r, mid, 2.2f, 2.3f, 0f, new Vector3(mid - 0.75f, 0f, 0.5f), new Vector3(mid + 0.75f, 2.2f, zr - 0.3f), false);
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.3f, top - 0.3f, 0f), new Vector3(w + 0.3f, top + h.rise, zr + 0.6f));
        r.Block(SolidShape.Box, Tannin, new Vector3(0.4f, 1f, zr + 1f), new Vector3(w - 0.4f, 4f, d - 0.6f));
    }

    static void TanneryFrame(KitRecipe r, SettlementBuilding h, float mid, float zr, float x0, float x1)
    {
        float w = h.wide, top = h.eaves;
        foreach (float x in new[] { x0, x1 })
            for (int k = 0; k < 4; k++)
            {
                float z = Mathf.Lerp(0.5f, zr, k / 3f);
                KitParts.Post(r, Mangrove, new Vector3(x, 0f, z), top, 0.22f);
                StiltParts.Bar(r, Mangrove, new Vector3(x, top - 0.8f, z), new Vector3(x + (x < mid ? 0.7f : -0.7f), top, z), 0.1f);
            }
        r.Begin(KitPart.Beam, Mangrove);
        foreach (float x in new[] { x0, x1 }) StiltParts.Bar(r, Mangrove, new Vector3(x, top, 0f), new Vector3(x, top, zr + 0.4f), 0.19f);
        for (int k = 0; k < 4; k++) StiltParts.Bar(r, Mangrove, new Vector3(0f, top + 0.02f, Mathf.Lerp(0.5f, zr, k / 3f)), new Vector3(w, top + 0.02f, Mathf.Lerp(0.5f, zr, k / 3f)), 0.17f);
    }

    static void TanningTubs(KitRecipe r, SettlementBuilding h)
    {
        int seed = h.seed;
        float w = h.wide;
        for (int s = 0; s < 2; s++)
            for (int k = 0; k < 3; k++)
            {
                var p = new Vector3(s == 0 ? 1.75f : w - 1.75f, 0f, 1.9f + 2.2f * k);
                float wide = 1.75f + 0.2f * U(seed, k + s * 3, 7221);
                r.Begin(KitPart.Tub, Black);
                int staves = 18;
                for (int j = 0; j < staves; j++)
                {
                    float a = 2f * Mathf.PI * j / staves;
                    r.Add(SolidShape.Box, U(seed + k + s * 7, j, 7223) < 0.35f ? Mangrove : Black, p + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (wide * 0.5f) + Vector3.up * 0.42f, new Vector3(0.08f, 0.84f, Mathf.PI * wide / staves * 1.04f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
                }
                r.Add(SolidShape.Smooth, (k + s) % 2 == 0 ? Tannin : CityLooks.Madder, p + Vector3.up * 0.66f, new Vector3(wide * 0.95f, 0.06f, wide * 0.95f), Quaternion.identity);
                r.Add(SolidShape.Smooth, CityLooks.Rope, p + Vector3.up * 0.3f, new Vector3(wide * 1.1f, 0.08f, wide * 1.1f), Quaternion.identity);
                if (k != 1) StiltParts.Bar(r, Grey, p + new Vector3(0.2f, 0.5f, -0.3f), p + new Vector3(-0.5f, 1.9f, 0.5f), 0.07f);
                else
                {
                    StiltParts.Bar(r, Grey, p + new Vector3(0f, 1.55f, -1.1f), p + new Vector3(0f, 1.55f, 1.1f), 0.08f);
                    foreach (float e in new[] { -1.1f, 1.1f }) KitParts.Post(r, Grey, p + new Vector3(0f, 0f, e), 1.6f, 0.1f);
                    StiltParts.Hung(r, p + new Vector3(0f, 1.53f, -0.75f), p + new Vector3(0f, 1.53f, 0.7f), 0.85f, Tannin, seed + s, 0.02f, 3);
                }
            }
    }

    static void BarkRolls(KitRecipe r)
    {
        for (int k = 0; k < 11; k++)
        {
            int row = k < 5 ? 0 : k < 9 ? 1 : 2;
            r.Add(SolidShape.Round, k % 3 == 1 ? Mangrove : Tannin, new Vector3(0.85f + 0.36f * (k - (row == 0 ? 0 : row == 1 ? 4.5f : 8f)), 0.18f + 0.31f * row, 0.72f), new Vector3(0.35f, 1.0f, 0.35f), Quaternion.Euler(90f, 0f, 0f));
        }
    }

    static void DryingHides(KitRecipe r, SettlementBuilding h, float mid, float zr)
    {
        int seed = h.seed;
        float w = h.wide;
        for (int j = 0; j < 3; j++)
        {
            float z = zr + 1.1f + 1.75f * j, high = 4.6f - 0.35f * j;
            foreach (float x in new[] { 0.35f, mid - 1.15f, mid + 1.15f, w - 0.35f })
            {
                KitParts.Post(r, Grey, new Vector3(x, 0f, z), high, 0.15f);
                r.Add(SolidShape.Cone, Shell, new Vector3(x, high + 0.12f, z), new Vector3(0.2f, 0.26f, 0.2f), Quaternion.identity);
            }
            foreach (var (a, b, n) in new[] { (0.35f, mid - 1.15f, 0), (mid + 1.15f, w - 0.35f, 1) })
            {
                r.Begin(KitPart.Beam, Grey);
                StiltParts.Bar(r, Grey, new Vector3(a - 0.2f, high - 0.12f, z), new Vector3(b + 0.2f, high - 0.12f, z), 0.1f);
                for (int k = 0; k < 2; k++)
                {
                    float l = (b - a) / 2f;
                    StiltParts.Hung(r, new Vector3(a + l * k + 0.12f, high - 0.15f, z), new Vector3(a + l * (k + 1f) - 0.08f, high - 0.15f, z), high - 1.2f - 0.7f * U(seed + j, k + n * 2, 7225), (j + k + n) % 3 == 0 ? CityLooks.Madder : (j * 2 + k + n) % 5 == 4 ? CityLooks.OldLimewash : Tannin, seed + j * 7 + k + n * 3, 0.03f, 4);
                }
            }
        }
    }

    internal static void YardOf(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep, mid = w * 0.5f, stage = 4.4f, side = 1.55f, top = h.eaves, bed = -0.95f;
        StiltParts.Under(r, 0.05f, 0.05f, w - 0.05f, stage, 0f, below, sea, seed, 2.3f, 0.28f, false, 0.35f);
        StiltParts.Deck(r, 0f, 0f, w, stage, 0f, true, seed, 0.3f);
        foreach (float x in new[] { 0f, w - side })
        {
            StiltParts.Under(r, x + 0.05f, stage + 0.4f, x + side - 0.05f, d - 0.05f, 0f, below, sea, seed + (int)x, 2.6f, 0.24f, false, 0.35f);
            StiltParts.Deck(r, x, stage, x + side, d, 0f, true, seed + 1 + (int)x, 0.3f);
        }
        YardFrame(r, h, mid);
        var f = new StiltParts.Roof(true, 0.7f, w - 0.7f, 1.7f, d - 0.6f, top, h.rise, 0.95f, 1.1f, 1.1f, 0.42f, 2f, 2f);
        StiltParts.Gabled(r, f, seed, 0.38f, true, 0.52f, 1.7f);
        StiltParts.Gable(r, f, 1.72f, top + h.rise * 0.45f, seed, false);

        float len = 13.4f, cz = 12f;
        float keel = CanoeOnTheSlip(r, h, below, sea, mid, stage, bed, len, cz);
        r.Begin(KitPart.Beam, Mangrove);
        for (int k = 0; k < 11; k++)
        {
            float t = (k + 0.5f) / 11f, e = Mathf.Abs(2f * t - 1f), beam = 1.12f * Mathf.Pow(1f - Mathf.Pow(e, 2.6f), 0.75f) + 0.05f, z = cz + (t - 0.5f) * len * 0.92f, high = keel + 1.22f + 0.6f * Mathf.Pow(e, 3f) + (k < 5 ? 0.45f : 0.1f);
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, k % 2 == 0 ? Mangrove : Pale, new Vector3(mid + s * beam * 0.72f, keel + 0.3f, z), new Vector3(mid + s * beam, high, z), 0.09f);
        }
        foreach (float z in new[] { cz - 3.2f, cz + 3f })
        {
            StiltParts.Bar(r, CityLooks.Rope, new Vector3(mid, top + 0.6f, z), new Vector3(mid, keel + 2.2f, z), 0.05f);
            r.Add(SolidShape.Round, Black, new Vector3(mid, keel + 2.3f, z), new Vector3(0.34f, 0.16f, 0.34f), Quaternion.Euler(0f, 0f, 90f));
        }
        YardStores(r, h, mid);
        StiltParts.Lamp(r, new Vector3(mid - 1.6f, top + 0.6f, 1.7f), 1.5f, seed);
        StiltParts.Lamp(r, new Vector3(0.9f, top, d * 0.55f), 0.8f, seed + 1);
        StiltParts.Lamp(r, new Vector3(w - 0.9f, top, d - 1.6f), 0.8f, seed + 2);
        foreach (var (a, b) in new[] { (side + 0.05f, mid - 1.7f), (mid + 1.7f, w - side - 0.05f) }) StiltParts.Rail(r, new Vector3(a, 0f, stage - 0.08f), new Vector3(b, 0f, stage - 0.08f), 0.85f, seed);
        StiltTownKit.Entered(r, mid, 2.6f, 2.4f, 0f, new Vector3(mid - 1.1f, 0f, 0.4f), new Vector3(mid + 1.1f, 2.3f, stage - 0.6f), false);
        r.Block(SolidShape.Prism, Nipa, new Vector3(-0.2f, top - 0.3f, 0.6f), new Vector3(w + 0.2f, top + h.rise, d + 0.5f));
        r.Block(SolidShape.Box, Pale, new Vector3(mid - 1f, bed, cz - 6f), new Vector3(mid + 1f, 0.6f, cz + 6f));
    }

    static void YardFrame(KitRecipe r, SettlementBuilding h, float mid)
    {
        float w = h.wide, d = h.deep, top = h.eaves;
        const int bays = 5;
        r.Begin(KitPart.Post, Mangrove);
        for (int k = 0; k <= bays; k++)
        {
            float z = Mathf.Lerp(1.7f, d - 0.6f, (float)k / bays);
            foreach (float s in new[] { -1f, 1f })
            {
                float x = mid + s * (w * 0.5f - 0.35f);
                StiltParts.Bar(r, Mangrove, new Vector3(x, 0f, z), new Vector3(x - s * 0.35f, top, z), 0.27f);
                StiltParts.Bar(r, Mangrove, new Vector3(x - s * 0.2f, top - 1.5f, z), new Vector3(mid + s * 2.6f, top + 0.6f, z), 0.14f);
                r.Add(SolidShape.Round, Shell, new Vector3(x - s * 0.1f, 1.5f, z), new Vector3(0.36f, 0.14f, 0.36f), Quaternion.identity);
            }
            StiltParts.Bar(r, Mangrove, new Vector3(0.5f, top + 0.62f, z), new Vector3(w - 0.5f, top + 0.62f, z), 0.18f);
        }
        foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(mid + s * (w * 0.5f - 0.7f), top, 1.2f), new Vector3(mid + s * (w * 0.5f - 0.7f), top, d - 0.2f), 0.24f);
    }

    static float CanoeOnTheSlip(KitRecipe r, SettlementBuilding h, Func<Vector2, float> below, float sea, float mid, float stage, float bed, float len, float cz)
    {
        int seed = h.seed;
        float d = h.deep;
        r.Begin(KitPart.Beam, Black);
        foreach (float s in new[] { -1.05f, 1.05f }) StiltParts.Slat(r, Black, new Vector3(mid + s, bed - 0.05f, stage + 0.3f), new Vector3(mid + s, bed - 1.0f, d + 4.4f), 0.34f, 0.3f, Vector3.up);
        for (int k = 0; k < 7; k++)
        {
            float z = stage + 0.8f + 2.4f * k, y = bed - 0.05f - 0.95f * (z - stage) / (d + 4.4f - stage);
            StiltParts.Bar(r, Mangrove, new Vector3(mid - 2.4f, y - 0.24f, z), new Vector3(mid + 2.4f, y - 0.24f, z), 0.22f);
            foreach (float s in new[] { -2.2f, 0f, 2.2f }) StiltParts.Stilt(r, new Vector3(mid + s, below(new Vector2(mid + s, Mathf.Min(z, d))) - 0.4f, z), new Vector3(mid + s, y - 0.3f, z), 0.24f, sea, seed + k * 3 + (int)s);
        }
        float keel = bed + 0.42f;
        for (int k = 0; k < 5; k++)
        {
            float z = cz - 4.6f + 2.3f * k, drop = 0.95f * (z - stage) / (d + 4.4f - stage);
            r.Box(Black, new Vector3(mid - 0.28f, bed - drop, z - 0.22f), new Vector3(mid + 0.28f, keel + 0.06f, z + 0.22f));
            foreach (float s in new[] { -1f, 1f }) StiltParts.Bar(r, Mangrove, new Vector3(mid + s * 1.75f, bed - drop, z), new Vector3(mid + s * 0.95f, keel + 1.05f, z), 0.13f);
        }
        StiltParts.Canoe(r, new Vector3(mid, keel, cz), 180f, len, seed, true, Pale, false, 0f, 2.7f);
        return keel;
    }

    static void YardStores(KitRecipe r, SettlementBuilding h, float mid)
    {
        int seed = h.seed;
        float w = h.wide, d = h.deep;
        foreach (float y in new[] { 0.2f, 0.37f, 0.54f })
            for (int k = 0; k < 4; k++) r.Box(k % 2 == 0 ? Pale : Black, new Vector3(0.35f + 0.36f * k, y - 0.06f, 1.5f), new Vector3(0.66f + 0.36f * k, y + 0.06f, 4.2f));
        foreach (float z in new[] { 1.9f, 3.8f }) r.Box(Mangrove, new Vector3(0.3f, 0f, z - 0.08f), new Vector3(1.85f, 0.13f, z + 0.08f));
        foreach (float z in new[] { 1.7f, 3.7f })
        {
            foreach (float s in new[] { -0.4f, 0.4f }) StiltParts.Bar(r, Grey, new Vector3(w - 1.6f + s, 0f, z), new Vector3(w - 1.6f - s * 0.3f, 0.7f, z), 0.1f);
            StiltParts.Bar(r, Grey, new Vector3(w - 2.1f, 0.62f, z), new Vector3(w - 1.1f, 0.62f, z), 0.1f);
        }
        StiltParts.Canoe(r, new Vector3(w - 1.35f, 0.68f, 2.6f), 4f, 4.4f, seed + 5, false, Mangrove, false);
        for (int k = 0; k < 22; k++) r.Add(SolidShape.Box, U(seed, k, 7231) < 0.7f ? Pale : Mangrove, new Vector3(mid + 3.4f * (U(seed, k, 7233) - 0.35f), 0.02f, 1.2f + 3f * U(seed, k, 7235)), new Vector3(0.15f, 0.03f, 0.07f), Quaternion.Euler(0f, 170f * U(seed, k, 7237), 0f));
        for (int k = 0; k < 5; k++) StiltParts.Bar(r, k % 2 == 0 ? Mangrove : Grey, new Vector3(0.55f + 0.13f * k, 0f, d - 2.4f), new Vector3(0.4f + 0.13f * k, 3.4f + 0.3f * U(seed, k, 7239), d - 1.6f), 0.1f);
    }
}
