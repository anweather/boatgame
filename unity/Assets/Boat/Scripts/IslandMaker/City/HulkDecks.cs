using System.Collections.Generic;
using UnityEngine;
using static HulkCityHulls;

// The decks the hulk city's market and the crossings of its planks are made of (#1790, brief 503), each a kit recipe whose top lies at a height asked: a raft of tarred logs planked over, a hatch cover off a great ship on casks, an old hull cut down to its beams and decked; with the rope that lashes one to the next and the fenders hung in the gap between. x runs along the planks' bearers, z across.
public static class HulkDecks
{
    public const string Raft = "lashed raft", Hatch = "hatch cover", OldHull = "decked hull", Lashing = "lashing";
    public const float Plank = 0.3f, Thick = 0.07f, Solid = 0.3f;

    static float U(int seed, int k) => Seeded.Unit(seed, 50400 + k);

    public static KitRecipe Make(int kind, float wide, float deep, float high, int seed)
    {
        var r = new KitRecipe(HulkKit.Id, kind == 0 ? Raft : kind == 1 ? Hatch : OldHull, BuildingRole.Street, true, wide, deep, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Decking, Worn);
        r.Plain(SolidShape.Box, Worn, new Vector3(wide * 0.5f, high - Thick * 0.5f, deep * 0.5f), new Vector3(wide, Thick, deep), Quaternion.identity);
        r.block.Add(new KitSolid(SolidShape.Box, Worn, -1, new Vector3(wide * 0.5f, high - 0.2f, deep * 0.5f), new Vector3(wide, 0.4f, deep), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Fine();
        Planked(r, wide, deep, high, kind, seed);
        r.FineTo();
        if (kind == 3) Hulled(r, wide, deep, high);
        else if (kind == 0) Logs(r, wide, deep, high, seed);
        else if (kind == 1) Casks(r, wide, deep, high, seed);
        else Sides(r, wide, deep, high, seed);
        r.Shut("a deck over the water: walked on, not entered");
        return r;
    }

    internal static string Toned(float tone) => tone < 0.03f ? Fresh : tone < 0.42f ? CityLooks.OldPlank : tone < 0.5f ? Tar : Worn;

    static void Planked(KitRecipe r, float wide, float deep, float high, int kind, int seed)
    {
        float rim = kind == 1 ? 0.16f : 0f;
        int n = Mathf.Max(3, Mathf.RoundToInt((wide - rim * 2f) / Plank));
        float each = (wide - rim * 2f) / n;
        for (int k = 0; k < n; k++)
        {
            float past = kind == 0 ? 0.12f * U(seed, k) : 0f, back = kind == 0 ? 0.12f * U(seed, 40 + k) : 0f, into = kind == 3 ? deep * 0.5f - Half((rim + (k + 0.5f) * each) / wide, deep) : 0f, z0 = rim - past + into, z1 = deep - rim + back - into, split = Mathf.Lerp(0.3f, 0.7f, U(seed, 80 + k)), at = Mathf.Lerp(z0, z1, split);
            foreach (var (a, b, salt) in new[] { (z0, at, 0), (at, z1, 200) })
            {
                string look = Toned(U(seed, 120 + k + salt));
                r.Add(SolidShape.Box, look, new Vector3(rim + (k + 0.5f) * each, high - Thick * 0.5f - 0.012f * U(seed, 160 + k + salt), (a + b) * 0.5f), new Vector3(each - 0.02f, Thick, b - a - 0.014f), Quaternion.identity);
            }
        }
        if (rim <= 0f) return;
        foreach (float z in new[] { rim * 0.5f, deep - rim * 0.5f }) r.Box(Tar, new Vector3(0f, high - 0.2f, z - rim * 0.5f), new Vector3(wide, high + 0.015f, z + rim * 0.5f));
        foreach (float x in new[] { rim * 0.5f, wide - rim * 0.5f }) r.Box(Tar, new Vector3(x - rim * 0.5f, high - 0.2f, rim), new Vector3(x + rim * 0.5f, high + 0.015f, deep - rim));
    }

    public const float BowFrom = 0.3f, BowLeast = 0.3f, WalkedPast = 0.21f;
    const int BowSteps = 4;

    static float Half(float along, float deep)
    {
        float t = Mathf.Clamp01(Mathf.Min(along, 1f - along) / BowFrom);
        return deep * 0.5f * Mathf.Lerp(BowLeast, 1f, Mathf.Sqrt(1f - (1f - t) * (1f - t)));
    }

    public static List<(float from, float to, float half)> Walked(int kind, float wide, float deep)
    {
        var strips = new List<(float, float, float)>();
        if (kind != 3) strips.Add((-WalkedPast, wide + WalkedPast, deep * 0.5f + WalkedPast));
        else
        {
            for (int k = 0; k < BowSteps; k++)
            {
                float a = BowFrom * k / BowSteps, b = BowFrom * (k + 1) / BowSteps, half = Half((a + b) * 0.5f, deep) + 0.05f;
                strips.Add((a * wide, b * wide, half));
                strips.Add((wide - b * wide, wide - a * wide, half));
            }
            strips.Add((BowFrom * wide, wide - BowFrom * wide, deep * 0.5f + WalkedPast));
        }
        return strips;
    }

    static void Hulled(KitRecipe r, float wide, float deep, float high)
    {
        const int around = 12, strakes = 4;
        var g = new Grown(r);
        foreach (float hand in new[] { -1f, 1f })
            g.Sheet(around, strakes, (i, j) =>
            {
                float t = i / (float)around, down = j / (float)strakes, tuck = 1f - 0.35f * down * down;
                return new Vector3(Mathf.Lerp(wide * 0.5f, wide * t, 1f - 0.12f * down), Mathf.Lerp(high + 0.12f, -0.45f, down), deep * 0.5f + hand * (Half(t, deep) * tuck + 0.05f));
            }, (_, j) => j == 0 ? CityLooks.OldPlank : j % 2 == 0 ? Tar : Worn, false, hand > 0f);
        foreach (float x in new[] { 0f, wide }) r.Box(Tar, new Vector3(x - 0.07f, -0.4f, deep * 0.5f - Half(0f, deep) - 0.08f), new Vector3(x + 0.07f, high + 0.16f, deep * 0.5f + Half(0f, deep) + 0.08f));
        r.Box(Tar, new Vector3(wide * 0.5f - 0.7f, high - 0.1f, deep * 0.5f - 0.55f), new Vector3(wide * 0.5f + 0.7f, high + 0.02f, deep * 0.5f + 0.55f));
    }

    static void Logs(KitRecipe r, float wide, float deep, float high, int seed)
    {
        foreach (float z in new[] { deep * 0.12f, deep * 0.5f, deep * 0.88f }) r.Box(Worn, new Vector3(0f, high - Thick - 0.16f, z - 0.09f), new Vector3(wide, high - Thick, z + 0.09f));
        int n = Mathf.Max(3, Mathf.RoundToInt(wide / 0.95f));
        float thick = Mathf.Min(0.72f, wide / n * 0.8f), top = high - Thick - 0.16f;
        for (int k = 0; k < n; k++)
        {
            float x = wide * (k + 0.5f) / n, past = 0.35f * U(seed, 240 + k);
            for (float y = top - thick * 0.5f; y > -0.35f; y -= thick * 0.94f) r.Add(SolidShape.Round, Tar, new Vector3(x, y, deep * 0.5f), new Vector3(thick, deep + past, thick), Quaternion.Euler(90f, 0f, 0f));
        }
    }

    static void Casks(KitRecipe r, float wide, float deep, float high, int seed)
    {
        foreach (float z in new[] { deep * 0.2f, deep * 0.8f }) r.Box(Tar, new Vector3(0.1f, high - 0.42f, z - 0.1f), new Vector3(wide - 0.1f, high - 0.1f, z + 0.1f));
        int n = Mathf.Max(2, Mathf.RoundToInt(wide / 1.5f));
        float round = Mathf.Max(0.9f, high - 0.1f);
        foreach (float z in new[] { deep * 0.24f, deep * 0.76f })
            for (int k = 0; k < n; k++) r.Add(SolidShape.Round, k % 2 == 0 ? Tar : Worn, new Vector3(wide * (k + 0.5f) / n, high - 0.4f - round * 0.5f, z), new Vector3(round, 1.2f, round), Quaternion.Euler(0f, 0f, 90f));
    }

    static void Sides(KitRecipe r, float wide, float deep, float high, int seed)
    {
        const int strakes = 5;
        for (int s = 0; s < strakes; s++)
        {
            float t0 = s / (float)strakes, t1 = (s + 1f) / strakes, y1 = Mathf.Lerp(high - 0.03f, -0.4f, t0), y0 = Mathf.Lerp(high - 0.03f, -0.4f, t1), into = 0.06f * s * (1f + 0.35f * s) * 0.5f;
            string look = s == 0 ? CityLooks.OldPlank : s % 2 == 0 ? Tar : Worn;
            foreach (float x in new[] { into, wide - into }) r.Box(look, new Vector3(x - 0.05f, y0 + 0.01f, into), new Vector3(x + 0.05f, y1, deep - into));
            foreach (float z in new[] { into, deep - into }) r.Box(look, new Vector3(into, y0 + 0.01f, z - 0.05f), new Vector3(wide - into, y1, z + 0.05f));
        }
        for (float x = 0.6f; x < wide - 0.4f; x += 1.3f)
            foreach (float z in new[] { -0.07f, deep + 0.07f }) r.Box(Tar, new Vector3(x - 0.06f, 0f, z - 0.04f), new Vector3(x + 0.06f, high - 0.1f, z + 0.04f));
    }

    public static KitRecipe Lashed(float gap, float drop, float high, int seed)
    {
        var r = new KitRecipe(HulkKit.Id, Lashing, BuildingRole.Street, true, 1.2f, gap + 0.6f, seed) { Bones = BoneForm.Plain };
        r.Begin(KitPart.Beam, Rope);
        for (int k = 0; k < 4; k++)
        {
            float x = 0.42f + 0.07f * k;
            var a = new Vector3(x, high + 0.03f, 0.12f);
            var b = new Vector3(x + 0.04f * (U(seed, k) - 0.5f), high + 0.03f + drop, gap + 0.48f);
            var d = b - a;
            r.Add(SolidShape.Round, Rope, (a + b) * 0.5f, new Vector3(0.055f, d.magnitude, 0.055f), Quaternion.FromToRotation(Vector3.up, d.normalized));
        }
        foreach (float z in new[] { 0.12f, gap + 0.48f }) r.Box(Tar, new Vector3(0.34f, high + (z > 0.3f ? drop : 0f) - 0.02f, z - 0.05f), new Vector3(0.74f, high + (z > 0.3f ? drop : 0f) + 0.05f, z + 0.05f));
        r.Add(SolidShape.Round, Tar, new Vector3(0.95f, high - 0.42f, gap * 0.5f + 0.3f), new Vector3(Mathf.Max(0.22f, gap * 0.86f), 0.62f, Mathf.Max(0.22f, gap * 0.86f)), Quaternion.identity);
        r.Add(SolidShape.Round, Rope, new Vector3(0.95f, high - 0.06f, gap * 0.5f + 0.3f), new Vector3(0.04f, 0.2f, 0.04f), Quaternion.identity);
        r.Shut("rope and a fender between two decks");
        return r;
    }
}
