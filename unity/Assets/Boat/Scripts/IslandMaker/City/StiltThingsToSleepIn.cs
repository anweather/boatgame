using UnityEngine;

// What the stilt quarter's people sleep in and put their clothes by (StiltThings): platforms, bunks, mats, hammocks, the cradle, nets, pegs and chests.
public static partial class StiltThings
{
    static void Bedding(KitRecipe r, float x0, float x1, float z0, float z1, float y, int sleepers, int seed, bool heads = false)
    {
        r.Begin(KitPart.Panel, Mat);
        r.Box(Mat, V(x0, y, z0), V(x1, y + 0.035f, z1));
        r.Box(GreyNipa, V(x0 - 0.01f, y, z0 - 0.01f), V(x1 + 0.01f, y + 0.02f, z0 + 0.05f));
        bool along = !heads && x1 - x0 > z1 - z0;
        float across = along ? z1 - z0 : x1 - x0, each = across / sleepers, length = along ? x1 - x0 : z1 - z0;
        for (int k = 0; k < sleepers; k++)
        {
            float mid = each * (k + 0.5f), spread = 0.42f + 0.2f * U(seed, k, 7011);
            Vector3 P(float l, float a, float up) => along ? V(x0 + l, y + up, z0 + a) : V(x0 + a, y + up, z1 - l);
            Roll(r, Cloth(seed, k + 3), P(0.17f, mid, 0.1f), 0.14f, each * 0.74f, along ? 90f : 0f, SolidShape.Smooth);
            string wool = Cloth(seed, k + 11);
            float from = length * (1f - spread);
            const int folds = 9;
            for (int j = 0; j < folds; j++)
            {
                float a = Mathf.Lerp(from, length - 0.06f, (j + 0.5f) / folds), wave = 0.025f + 0.05f * U(seed, k * 11 + j, 7013), tip = 14f * (U(seed, k * 11 + j, 7017) - 0.5f), side = 0.05f * (U(seed, k * 11 + j, 7015) - 0.5f), run = (length - from) / folds * 1.25f;
                string look = j % 4 == 2 ? wool == CityLooks.Linen || wool == CityLooks.OldLimewash ? Tannin : CityLooks.Linen : wool;
                Slab(r, look, P(a, mid + side, 0.035f + wave * 0.5f), along ? V(run, wave + 0.015f, each * 0.93f) : V(each * 0.93f, wave + 0.015f, run), 3f * (U(seed, k * 11 + j, 7019) - 0.5f), along ? 0f : tip, along ? tip : 0f);
            }
            Slab(r, wool, P(from - 0.05f, mid, 0.07f), along ? V(0.16f, 0.055f, each * 0.9f) : V(each * 0.9f, 0.055f, 0.16f), 4f);
        }
    }

    public static void Net(KitRecipe r, Vector3 hook, Vector3 middle, float wide, float deep, bool down, int seed)
    {
        r.Begin(KitPart.Lashing, Tannin);
        Disc(r, Mangrove, hook + Vector3.down * 0.06f, 0.22f, 0.03f);
        if (!down)
        {
            var side = V(0.05f, 0f, 0.03f);
            Vector3 p = hook, q = hook + Vector3.down * 0.45f + side, s = hook + Vector3.down * 0.95f - side;
            StiltParts.Slat(r, Tannin, p, q, 0.13f, 0.12f, Vector3.right, SolidShape.Smooth);
            StiltParts.Slat(r, Tannin, q, s, 0.19f, 0.16f, Vector3.right, SolidShape.Smooth);
            StiltParts.Slat(r, Tannin, s, s + Vector3.down * 0.22f, 0.11f, 0.1f, Vector3.right, SolidShape.Smooth);
            Disc(r, Rope, q + Vector3.down * 0.02f, 0.21f, 0.05f, SolidShape.Round);
            Disc(r, Rope, s + Vector3.down * 0.02f, 0.21f, 0.05f, SolidShape.Round);
            return;
        }
        const int ribs = 20, rows = 6;
        Vector3 Rim(int k, float t)
        {
            float a = 2f * Mathf.PI * k / ribs, c = Mathf.Cos(a), s = Mathf.Sin(a), box = 1f / Mathf.Max(Mathf.Abs(c), Mathf.Abs(s));
            float out_ = Mathf.Lerp(0.08f, 1f, Mathf.Pow(t, 0.8f));
            return Vector3.Lerp(hook, middle, t) + V(c * box * wide * 0.5f, 0f, s * box * deep * 0.5f) * out_;
        }
        for (int k = 0; k < ribs; k++)
            for (int j = 0; j < rows; j++)
            {
                float t0 = (float)j / rows, t1 = (j + 1f) / rows;
                Bar(r, Tannin, Rim(k, t0), Rim(k, t1), 0.012f);
                if (j > 0) Bar(r, Tannin, Rim(k, t0), Rim(k + 1, t0), 0.01f);
            }
    }

    public static KitRecipe Bed(int sleepers, int seed, float length = 1.9f, bool underneath = true)
    {
        float wide = length, deep = sleepers > 1 ? 1.22f : 0.74f, high = 0.32f;
        var r = New(Sleeping, wide, deep, seed);
        r.Begin(KitPart.Post, Mangrove);
        foreach (float x in new[] { 0.07f, wide * 0.5f, wide - 0.07f })
            foreach (float z in new[] { 0.08f, deep - 0.08f }) Bar(r, Mangrove, V(x, 0f, z), V(x, high - 0.04f, z), 0.09f);
        foreach (float z in new[] { 0.08f, deep - 0.08f }) Bar(r, Mangrove, V(0f, high - 0.09f, z), V(wide, high - 0.09f, z), 0.08f);
        int n = Mathf.RoundToInt(wide / 0.12f);
        r.Begin(KitPart.Plank, Grey);
        for (int k = 0; k < n; k++) Bar(r, k % 3 == 0 ? Pale : Grey, V((k + 0.5f) * wide / n, high - 0.03f, -0.02f), V((k + 0.5f) * wide / n, high - 0.03f, deep), 0.075f);
        Bedding(r, 0.03f, wide - 0.03f, 0.03f, deep - 0.03f, high + 0.01f, sleepers, seed);
        r.Rest(V(wide * 0.5f, high, deep * 0.5f), 90f, true, sleepers);
        if (!underneath) return r;
        Slab(r, Pale, V(wide * 0.3f, 0.12f, deep * 0.45f), V(0.5f, 0.2f, 0.34f), 4f);
        StiltParts.Basket(r, V(wide * 0.72f, 0f, deep * 0.4f), 0.34f, 0.17f, Cloth(seed, 21), seed);
        return r;
    }

    public static KitRecipe Shared(int sleepers, float wide, int seed)
    {
        const float deep = 1.86f, high = 0.34f;
        var r = New(Sleeping, wide, deep, seed);
        r.Begin(KitPart.Post, Mangrove);
        int legs = Mathf.Max(2, Mathf.RoundToInt(wide / 1.1f) + 1);
        for (int k = 0; k < legs; k++)
            foreach (float z in new[] { 0.06f, deep - 0.08f }) Bar(r, Mangrove, V(Mathf.Lerp(0.07f, wide - 0.07f, k / (legs - 1f)), 0f, z), V(Mathf.Lerp(0.07f, wide - 0.07f, k / (legs - 1f)), high - 0.04f, z), 0.09f);
        foreach (float z in new[] { 0.06f, deep * 0.5f, deep - 0.08f }) Bar(r, Mangrove, V(0f, high - 0.09f, z), V(wide, high - 0.09f, z), 0.08f);
        int n = Mathf.RoundToInt(wide / 0.13f);
        r.Begin(KitPart.Plank, Grey);
        for (int k = 0; k < n; k++) Bar(r, k % 3 == 0 ? Pale : Grey, V((k + 0.5f) * wide / n, high - 0.03f, -0.02f), V((k + 0.5f) * wide / n, high - 0.03f, deep), 0.08f);
        Bedding(r, 0.03f, wide - 0.03f, 0.05f, deep - 0.03f, high + 0.01f, sleepers, seed, true);
        r.Rest(V(wide * 0.5f, high, deep * 0.5f), 0f, true, sleepers);
        for (int k = 0; k < Mathf.FloorToInt(wide / 0.62f); k++)
        {
            if (k % 3 == 2) StiltParts.Basket(r, V(0.36f + 0.62f * k, 0f, 0.3f), 0.38f, 0.18f, Cloth(seed, k + 50), seed + k);
            else Slab(r, k % 3 == 0 ? Pale : Mangrove, V(0.36f + 0.62f * k, 0.12f, 0.3f), V(0.5f, 0.2f, 0.36f));
        }
        Slab(r, Mangrove, V(wide * 0.5f, 0.05f, 0.05f), V(wide, 0.07f, 0.04f));
        return r;
    }

    public static KitRecipe Stowed(int seed, float wide)
    {
        var r = New("jars in their rack", wide, 0.42f, seed);
        r.Begin(KitPart.Plank, Black);
        foreach (float x in new[] { 0.03f, wide - 0.03f }) r.Box(Mangrove, V(x - 0.03f, 0f, 0.02f), V(x + 0.03f, 1.02f, 0.4f));
        int n = Mathf.Max(2, Mathf.FloorToInt(wide / 0.3f));
        for (int t = 0; t < 3; t++)
        {
            float y = 0.06f + 0.37f * t;
            r.Box(Black, V(0f, y - 0.04f, 0.02f), V(wide, y, 0.4f));
            r.Box(Pale, V(0f, y + 0.1f, 0f), V(wide, y + 0.15f, 0.03f));
            for (int k = 0; k < n; k++)
            {
                float pick = U(seed, k + t * 7, 7121);
                var p = V(wide * (k + 0.5f) / n, y, 0.21f);
                if (t == 0 && k == 0) Pot(r, p, 0.27f, 0.32f, CityLooks.Cob, seed);
                else if (pick < 0.5f) Pot(r, p, 0.2f + 0.05f * pick, 0.24f + 0.08f * pick, pick < 0.2f ? Wax : pick < 0.35f ? Black : CityLooks.Cob, seed + k);
                else if (pick < 0.75f) StiltParts.Basket(r, p, 0.24f, 0.17f, U(seed, k, 7123) < 0.5f ? Shell : CityLooks.Stockfish, seed + k);
                else for (int j = 0; j < 3; j++) Bowl(r, p + Vector3.up * (0.03f * j), 0.2f, j % 2 == 0 ? Shell : Mangrove);
            }
        }
        Bar(r, Rope, V(0f, 0.95f, -0.005f), V(wide, 0.93f, -0.005f), 0.018f);
        return r;
    }

    public static KitRecipe Bunk(int below, int above, int seed, float length = 1.88f)
    {
        float wide = length, deep = Mathf.Max(below, above) > 1 ? 1.12f : 0.76f;
        var r = New(Bunks, wide, deep, seed);
        r.Begin(KitPart.Post, Mangrove);
        foreach (float x in new[] { 0.06f, wide - 0.06f })
            foreach (float z in new[] { 0.06f, deep - 0.06f }) Bar(r, Mangrove, V(x, 0f, z), V(x, 1.72f, z), 0.1f);
        foreach (var (y, n) in new[] { (0.3f, below), (1.28f, above) })
        {
            foreach (float z in new[] { 0.06f, deep - 0.06f }) Bar(r, Mangrove, V(0f, y - 0.05f, z), V(wide, y - 0.05f, z), 0.08f);
            int slats = Mathf.RoundToInt(wide / 0.15f);
            for (int k = 0; k < slats; k++) Slab(r, k % 3 == 1 ? Pale : Grey, V((k + 0.5f) * wide / slats, y, deep * 0.5f), V(0.11f, 0.035f, deep));
            Bedding(r, 0.08f, wide - 0.08f, 0.08f, deep - 0.08f, y + 0.02f, n, seed + (int)(y * 10f));
            r.Rest(V(wide * 0.5f, y, deep * 0.5f), 90f, true, n);
        }
        Bar(r, Mangrove, V(0.1f, 1.5f, 0.05f), V(wide - 0.45f, 1.5f, 0.05f), 0.05f);
        foreach (float y in new[] { 0.62f, 0.95f }) Bar(r, Grey, V(wide - 0.42f, y, 0.03f), V(wide - 0.04f, y, 0.03f), 0.05f);
        Bar(r, Grey, V(wide - 0.42f, 0f, 0.03f), V(wide - 0.42f, 1.5f, 0.03f), 0.06f);
        return r;
    }

    public static KitRecipe MatOnBoards(int sleepers, int seed, float length = 1.8f)
    {
        float deep = sleepers * 0.66f;
        var r = New(LoftMat, length, deep, seed);
        Bedding(r, 0f, length, 0f, deep, 0.005f, sleepers, seed);
        r.Rest(V(length * 0.5f, 0f, deep * 0.5f), 90f, true, sleepers);
        return r;
    }

    public static KitRecipe Hammock(int seed, float length, float low = 0.62f, float hooks = 1.55f)
    {
        const float deep = 0.72f;
        var r = New(Slung, length, deep, seed);
        string look = U(seed, 1, 7021) < 0.6f ? Tannin : CityLooks.Linen;
        r.Begin(KitPart.Panel, look);
        const int parts = 9;
        float z = deep * 0.5f;
        Vector3 P(float t, float s)
        {
            float x = Mathf.Lerp(0.42f, length - 0.42f, t), e = 2f * t - 1f, edge = Mathf.Abs(s), open = 0.34f * (1f - 0.55f * Mathf.Pow(Mathf.Abs(e), 2.4f));
            return V(x, Mathf.Lerp(low, hooks - 0.28f, Mathf.Pow(Mathf.Abs(e), 2f)) + edge * edge * 0.2f * (1f - 0.5f * e * e), z + s * open);
        }
        for (int i = 0; i < parts; i++)
            for (int j = 0; j < 4; j++)
            {
                float s0 = -1f + 0.5f * j, s1 = s0 + 0.5f, t0 = (float)i / parts, t1 = (i + 1f) / parts;
                Vector3 a = (P(t0, s0) + P(t0, s1)) * 0.5f, b = (P(t1, s0) + P(t1, s1)) * 0.5f, across = P((t0 + t1) * 0.5f, s1) - P((t0 + t1) * 0.5f, s0);
                StiltParts.Slat(r, look, a, b + (b - a) * 0.03f, across.magnitude * 1.05f, 0.022f, Vector3.Cross(b - a, across));
            }
        foreach (float end in new[] { 0f, 1f })
        {
            var hook = V(end * length, hooks, z);
            for (int j = 0; j < 5; j++) Bar(r, Rope, hook, P(end, -1f + 0.5f * j), 0.014f);
            Disc(r, Rope, hook - Vector3.up * 0.03f, 0.07f, 0.06f, SolidShape.Round);
        }
        Roll(r, Cloth(seed, 5), P(0.16f, 0f) + Vector3.up * 0.08f, 0.13f, 0.4f, 90f, SolidShape.Smooth);
        r.Rest(V(length * 0.5f, low, z), 90f, true);
        return r;
    }

    public static KitRecipe Cradle(int seed, float rope)
    {
        var r = New(Crib, 0.86f, 0.5f, seed);
        r.Begin(KitPart.Tub, CityLooks.Plait);
        var c = V(0.43f, 0.72f, 0.25f);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Smooth, k % 2 == 0 ? CityLooks.Plait : Mat, c + Vector3.up * (0.06f * k - 0.06f), V(0.68f + 0.045f * k, 0.065f, 0.36f + 0.04f * k), Quaternion.identity);
        r.Add(SolidShape.Dome, CityLooks.Linen, c + Vector3.up * 0.15f, V(0.7f, 0.1f, 0.38f), Quaternion.identity);
        r.Add(SolidShape.Dome, Cloth(seed, 1), c + V(-0.12f, 0.17f, 0f), V(0.42f, 0.13f, 0.34f), Quaternion.identity);
        foreach (float x in new[] { -0.36f, 0.36f })
            foreach (float z in new[] { -0.16f, 0.16f }) Bar(r, Rope, c + V(x, 0.14f, z), V(0.43f, rope, 0.25f), 0.018f);
        for (int k = 0; k < 4; k++) r.Add(SolidShape.Dome, Shell, c + V(0.11f * (k - 1.5f), 0.62f - 0.05f * (k % 2), 0f), V(0.05f, 0.04f, 0.05f), Quaternion.identity);
        Bar(r, Rope, c + V(-0.2f, 0.66f, 0f), c + V(0.2f, 0.66f, 0f), 0.012f);
        r.Rest(c, 90f, true);
        return r;
    }

    public static KitRecipe Pegs(int seed, float wide, int clothes, string only = null)
    {
        var r = New("pegs", wide, 0.24f, seed);
        const float up = 1.62f, wall = 0.24f;
        r.Begin(KitPart.Beam, Grey);
        r.Box(Grey, V(0f, up - 0.04f, wall - 0.04f), V(wide, up + 0.05f, wall));
        for (int k = 0; k < clothes; k++)
        {
            float x = wide * (k + 0.5f) / clothes, pick = U(seed, k, 7061);
            Bar(r, Mangrove, V(x, up, wall - 0.02f), V(x, up + 0.05f, wall - 0.13f), 0.03f);
            if (only != null || pick < 0.62f) Garment(r, V(x, up + 0.02f, wall - 0.1f), 0.78f + 0.22f * U(seed, k, 7063), only ?? Cloth(seed, k + 31), pick < 0.3f, seed + k);
            else if (pick < 0.84f)
            {
                r.Add(SolidShape.Cone, GreyNipa, V(x, up - 0.13f, wall - 0.1f), V(0.42f, 0.16f, 0.42f), Quaternion.Euler(-78f, 0f, 0f));
                r.Add(SolidShape.Smooth, Tannin, V(x, up - 0.14f, wall - 0.075f), V(0.43f, 0.02f, 0.43f), Quaternion.Euler(-78f, 0f, 0f));
            }
            else
            {
                r.Add(SolidShape.Dome, CityLooks.Net, V(x, up - 0.36f, wall - 0.11f), V(0.26f, 0.32f, 0.18f), Quaternion.Euler(180f, 0f, 0f));
                Bar(r, Rope, V(x - 0.1f, up - 0.22f, wall - 0.1f), V(x, up + 0.02f, wall - 0.1f), 0.015f);
                Bar(r, Rope, V(x + 0.1f, up - 0.22f, wall - 0.1f), V(x, up + 0.02f, wall - 0.1f), 0.015f);
            }
        }
        return r;
    }

    static void Garment(KitRecipe r, Vector3 hook, float high, string look, bool sash, int seed)
    {
        r.Begin(KitPart.Panel, look);
        float wide = 0.4f;
        for (int k = 0; k < 4; k++)
        {
            float x = (k - 1.5f) * wide * 0.25f, z = -0.02f * (k % 2), low = high * (0.95f + 0.07f * U(seed, k, 7065));
            StiltParts.Slat(r, look, hook + V(x * 0.55f, -0.03f, z), hook + V(x * 1.12f, -low, z - 0.01f), wide * 0.27f, 0.03f, Vector3.back);
        }
        foreach (float s in new[] { -1f, 1f }) StiltParts.Slat(r, look, hook + V(s * 0.1f, -0.05f, 0f), hook + V(s * 0.23f, -0.42f, -0.02f), 0.13f, 0.035f, Vector3.back);
        Slab(r, CityLooks.Linen, hook + V(0f, -0.05f, -0.025f), V(0.17f, 0.035f, 0.05f));
        if (sash) Slab(r, look == Tannin ? Wax : Tannin, hook + V(0f, -high * 0.5f, -0.02f), V(wide * 0.94f, 0.05f, 0.065f));
    }

    public static KitRecipe Chest(int seed, bool fine)
    {
        const float wide = 0.92f, deep = 0.46f;
        var r = New("chest", wide, deep, seed);
        r.Begin(KitPart.Plank, Pale);
        string body = fine ? Mangrove : Pale;
        foreach (float x in new[] { 0.1f, wide - 0.1f }) r.Box(Black, V(x - 0.05f, 0f, 0.03f), V(x + 0.05f, 0.07f, deep - 0.03f));
        r.Box(body, V(0f, 0.07f, 0f), V(wide, 0.38f, deep));
        r.Box(Black, V(-0.02f, 0.39f, -0.02f), V(wide + 0.02f, 0.44f, deep));
        foreach (float x in new[] { 0.16f, wide - 0.16f }) r.Box(Rope, V(x - 0.02f, 0.06f, -0.012f), V(x + 0.02f, 0.452f, deep));
        if (fine)
            for (int k = 0; k < 5; k++) Slab(r, Shell, V(wide * 0.5f + 0.09f * (k - 2), 0.22f + 0.035f * (k % 2), -0.004f), V(0.06f, 0.06f, 0.012f), 0f, 0f, 45f);
        Folded(r, V(wide * 0.68f, 0.44f, deep * 0.55f), 0.36f, 0.3f, 3 + (int)(2f * U(seed, 1, 7071)), seed);
        if (U(seed, 2, 7071) < 0.6f) StiltParts.Basket(r, V(wide * 0.22f, 0.44f, deep * 0.5f), 0.24f, 0.13f, Shell, seed);
        return r;
    }
}
