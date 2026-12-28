using System.Collections.Generic;
using UnityEngine;

// What stands in the three far towns by a crew's own hands (D67; CityMarks says what and how much of it, BroughtPlaces where), as building kit recipes, each in its own frame with its foot on the ground and its front to +z: the peak's empty hooks, the bowl of fish oil that burns on the Lip, the blue cloth that hangs from it, the bench of one trunk; the hollow's post with a lamp, its landing stage and its boat, the box where palms and flax grow; the glass under the sea with a flame in it. And the blue kite with its string, and a cake of salt.
public static class BroughtThings
{
    public const float RackHigh = 1.72f, RackWide = 1.9f, ClothLong = 15f, ClothWide = 2.4f, PostHigh = 2.6f, GlassHigh = 0.62f, KiteWide = 0.72f, KiteLong = 0.86f;
    public const int Hooks = 8;

    static void Rod(KitRecipe r, Vector3 a, Vector3 b, float thick, string look)
    {
        var way = b - a;
        r.Add(SolidShape.Round, look, (a + b) * 0.5f, new Vector3(thick, way.magnitude, thick), Quaternion.FromToRotation(Vector3.up, way));
    }

    public static Vector3 Hook(int k) => new(-RackWide * 0.5f + 0.2f + (RackWide - 0.4f) * k / (Hooks - 1f), RackHigh - 0.13f, 0f);

    public static Vector3 Tail(int k) => Hook(k) + new Vector3(0f, -0.03f, 0.035f);

    public static Quaternion Hangs(int k) => Quaternion.Euler(0f, 90f + 22f * Mathf.Sin(k * 2.3f), 0f);

    public static float Swings(float since) => 34f * Mathf.Exp(-1.9f * since) * Mathf.Cos(7.5f * since);

    public static float Flips(float since) => since is > 0.9f and < 1.35f ? 26f * Mathf.Sin((since - 0.9f) / 0.45f * 4f * Mathf.PI) : 0f;

    public static void Rack(KitRecipe r)
    {
        foreach (float x in new[] { -RackWide * 0.5f, RackWide * 0.5f })
        {
            Rod(r, new Vector3(x, 0f, -0.32f), new Vector3(x, RackHigh + 0.12f, 0.02f), 0.055f, CityLooks.GreyLog);
            Rod(r, new Vector3(x, 0f, 0.32f), new Vector3(x, RackHigh + 0.12f, -0.02f), 0.055f, CityLooks.GreyLog);
        }
        Rod(r, new Vector3(-RackWide * 0.5f - 0.16f, RackHigh, 0f), new Vector3(RackWide * 0.5f + 0.16f, RackHigh, 0f), 0.05f, CityLooks.Pole);
        for (int k = 0; k < Hooks; k++)
        {
            var h = Hook(k);
            Rod(r, h + Vector3.up * 0.13f, h, 0.012f, CityLooks.Rope);
            Rod(r, h, h + new Vector3(0f, -0.05f, 0.03f), 0.012f, CityLooks.DarkWood);
            Rod(r, h + new Vector3(0f, -0.05f, 0.03f), h + new Vector3(0f, -0.01f, 0.055f), 0.01f, CityLooks.DarkWood);
        }
    }

    public static void Dish(KitRecipe r, int cakes)
    {
        Bowl(r, Vector3.zero, 0.3f, 0.12f, CityLooks.DryStone);
        for (int k = 0; k < cakes; k++) SaltCake(r, new Vector3(0.1f * Mathf.Sin(k * 2.1f), 0.1f + 0.07f * k, 0.08f * Mathf.Cos(k * 2.1f)), Quaternion.Euler(0f, 50f * k, 0f));
    }

    static void Bowl(KitRecipe r, Vector3 at, float wide, float high, string look)
    {
        Vector2[] line = { new(0f, 0f), new(wide * 0.6f, 0f), new(wide, high), new(wide * 0.92f, high), new(wide * 0.55f, high * 0.35f), new(0f, high * 0.3f) };
        new Grown(r).Sheet(18, line.Length - 1, (i, j) => at + Quaternion.Euler(0f, 20f * i, 0f) * new Vector3(0f, line[j].y, line[j].x), (_, _) => look, true);
    }

    public static void SaltCake(KitRecipe r, Vector3 at, Quaternion turn)
    {
        r.Add(SolidShape.Smooth, CityLooks.SaltWhite, at + Vector3.up * 0.045f, new Vector3(0.21f, 0.1f, 0.21f), turn);
        r.Add(SolidShape.Box, CityLooks.Rope, at + Vector3.up * 0.045f, new Vector3(0.22f, 0.02f, 0.02f), turn);
        r.Add(SolidShape.Box, CityLooks.Rope, at + Vector3.up * 0.045f, new Vector3(0.02f, 0.02f, 0.22f), turn);
    }

    public static readonly Vector3 OilFlame = new(0f, 1.02f, 0f);

    public static void OilFire(KitRecipe r)
    {
        for (int k = 0; k < 3; k++)
        {
            var way = Quaternion.Euler(0f, 120f * k, 0f);
            Rod(r, way * new Vector3(0f, 0f, 0.3f), way * new Vector3(0f, 0.86f, -0.12f), 0.045f, CityLooks.GreyLog);
        }
        Bowl(r, new Vector3(0f, 0.8f, 0f), 0.3f, 0.16f, CityLooks.Clay);
        Burns(r, OilFlame, 0.34f);
    }

    static void Burns(KitRecipe r, Vector3 at, float high)
    {
        for (int k = 0; k < 3; k++)
            r.Add(SolidShape.Cone, k == 0 ? CityLooks.FlameGold : CityLooks.Flame, at + new Vector3(0.05f * Mathf.Sin(k * 2.1f), high * (0.2f - 0.05f * k), 0.05f * Mathf.Cos(k * 2.1f)), new Vector3(high * 0.36f, high * (1f - 0.2f * k), high * 0.36f), Quaternion.Euler(0f, 40f * k, 4f * k));
    }

    public static void HungCloth(KitRecipe r, float long_, float wide, string look, string under)
    {
        const int across = 6, down = 22;
        Rod(r, new Vector3(-wide * 0.5f - 0.15f, 0f, 0f), new Vector3(wide * 0.5f + 0.15f, 0f, 0f), 0.05f, CityLooks.Pole);
        new Grown(r) { shown = GrownShown.Always }.Leaf(across, down, (i, j) =>
        {
            float u = (float)i / across - 0.5f, v = (float)j / down;
            return new Vector3(u * wide * (1f - 0.12f * v), -v * long_, 0.16f * v * Mathf.Sin(v * 7f + u * 3f) + 0.05f * Mathf.Sin(u * 9f + v * 4f));
        }, look, under);
    }

    static float BenchLong(int places) => 0.62f * Mathf.Max(2, places);

    public static void BenchStones(KitRecipe r, int places)
    {
        foreach (float x in new[] { -BenchLong(places) * 0.36f, BenchLong(places) * 0.36f }) r.Add(SolidShape.Box, CityLooks.DryStone, new Vector3(x, 0.1f, 0f), new Vector3(0.24f, 0.22f, 0.4f), Quaternion.identity);
    }

    public static void Cord(KitRecipe r, float long_) => Rod(r, new Vector3(-long_ * 0.5f, 0f, 0f), new Vector3(long_ * 0.5f, 0f, 0f), 0.03f, CityLooks.Rope);

    public static void Bench(KitRecipe r, int places)
    {
        BenchStones(r, places);
        float long_ = BenchLong(places);
        r.Add(SolidShape.Round, CityLooks.Log, new Vector3(0f, 0.34f, 0f), new Vector3(0.34f, long_, 0.34f), Quaternion.Euler(0f, 0f, 90f));
        r.Add(SolidShape.Box, CityLooks.FreshPlank, new Vector3(0f, 0.49f, 0f), new Vector3(long_, 0.04f, 0.32f), Quaternion.identity);
        for (int k = 1; k < places; k++) r.Add(SolidShape.Box, CityLooks.Soot, new Vector3(-long_ * 0.5f + 0.62f * k, 0.512f, 0f), new Vector3(0.012f, 0.006f, 0.3f), Quaternion.identity);
    }

    public static readonly Vector3 PostLamp = new(0.42f, PostHigh - 0.36f, 0f);

    public static void GatePost(KitRecipe r)
    {
        Rod(r, new Vector3(0f, -1.4f, 0f), new Vector3(0f, PostHigh, 0f), 0.16f, CityLooks.Log);
        Rod(r, new Vector3(-0.1f, PostHigh - 0.12f, 0f), new Vector3(0.56f, PostHigh - 0.02f, 0f), 0.07f, CityLooks.Pole);
        Rod(r, PostLamp + Vector3.up * 0.14f, PostLamp + Vector3.up * 0.32f, 0.012f, CityLooks.Rope);
        r.Add(SolidShape.Round, CityLooks.Copper, PostLamp + Vector3.down * 0.13f, new Vector3(0.17f, 0.05f, 0.17f), Quaternion.identity);
        r.Add(SolidShape.Round, CityLooks.LampGlass, PostLamp, new Vector3(0.13f, 0.2f, 0.13f), Quaternion.identity);
        r.Add(SolidShape.Cone, CityLooks.Copper, PostLamp + Vector3.up * 0.15f, new Vector3(0.19f, 0.09f, 0.19f), Quaternion.identity);
    }

    public static void Stage(KitRecipe r, int planks)
    {
        const float Each = 0.23f, Wide = 1.7f;
        float out_ = planks * Each;
        for (int k = 0; k < planks; k++) r.Add(SolidShape.Box, k % 3 == 1 ? CityLooks.WornPlank : CityLooks.FreshPlank, new Vector3(0f, 0.008f * Mathf.Sin(k * 1.9f), (k + 0.5f) * Each), new Vector3(Wide + 0.05f * Mathf.Sin(k * 2.7f), 0.045f, Each - 0.018f), Quaternion.Euler(0f, 0.7f * Mathf.Sin(k * 3.1f), 0f));
        foreach (float x in new[] { -Wide * 0.38f, Wide * 0.38f })
        {
            Rod(r, new Vector3(x, -0.1f, 0f), new Vector3(x, -0.1f, out_), 0.12f, CityLooks.Log);
            for (float z = Mathf.Min(1.4f, out_); z <= out_ + 0.01f; z += 1.6f) Rod(r, new Vector3(x, -2.6f, z), new Vector3(x, 0.3f, z), 0.13f, CityLooks.WetLog);
        }
    }

    public static void Skiff(KitRecipe r)
    {
        const int along = 14, round = 8;
        const float Long = 3.6f, Wide = 0.62f, Deep = 0.42f;
        Vector3 P(int i, int j, float by)
        {
            float t = (float)i / along * 2f - 1f, full = Mathf.Pow(1f - Mathf.Pow(Mathf.Abs(t), 2.6f), 0.7f), a = Mathf.PI * j / round;
            return new Vector3(-Mathf.Cos(a) * Wide * full * by, 0.3f - Mathf.Sin(a) * Deep * (0.35f + 0.65f * full) * by + 0.16f * t * t, t * Long * 0.5f * (0.98f + 0.02f * by));
        }
        var g = new Grown(r);
        g.Leaf(along, round, (i, j) => P(i, j, 1f), CityLooks.FreshPlank, CityLooks.FreshPlank);
        foreach (float z in new[] { -0.75f, 0.35f }) r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(0f, 0.2f, z), new Vector3(1.05f, 0.035f, 0.2f), Quaternion.identity);
    }

    public const float BoxHigh = 0.42f;

    public const float FishLong = 0.46f;

    public static void Fish(KitRecipe r, Vector3 tail, Quaternion turn, int which)
    {
        const int Round = 14, Along = 12;
        string back = which % 3 == 1 ? CityLooks.Woad : which % 3 == 2 ? CityLooks.Tidepool : CityLooks.Slate, side = CityLooks.ScalePearl, belly = CityLooks.EggShell;
        float long_ = FishLong * (1f + 0.12f * Mathf.Sin(which * 2.4f));
        float Half(float t) => 0.056f * Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.03f + 0.94f * Mathf.Pow(t, 0.8f)))), 1.1f) + 0.009f;
        Vector3 P(float t, float a) => tail + turn * new Vector3(Mathf.Sin(a) * Half(t) * 0.52f, -(0.07f + t * (long_ - 0.07f)), Mathf.Cos(a) * Half(t));
        new Grown(r).Sheet(Round, Along, (i, j) => P((float)j / Along, 2f * Mathf.PI * i / Round), (i, j) => (i % Round) switch { <= 1 or >= 12 => back, 2 or 11 => CityLooks.FishSkin, 6 or 7 => belly, _ => side }, true);
        var g = new Grown(r) { shown = GrownShown.Always };
        Vector3 Fin(float x, float y, float z) => tail + turn * new Vector3(x, y, z);
        foreach (float s in new[] { -1f, 1f }) g.Leaf(1, 2, (i, j) => Fin(0f, -0.075f + 0.085f * j * 0.5f, s * (0.028f * j + i * (0.011f + 0.011f * j))), back, back);
        g.Leaf(4, 1, (i, j) => Fin(0f, -0.2f - 0.03f * i, Half(0.36f + 0.09f * i) * 0.93f + j * 0.032f * (1f - 0.2f * i)), back, back);
        foreach (float s in new[] { -1f, 1f })
        {
            g.Leaf(1, 1, (i, j) => Fin(s * (0.03f + 0.022f * j), -long_ * 0.7f + 0.05f * j, 0.012f - 0.03f * i), side, side);
            var eye = P(0.9f, Mathf.PI * 0.5f * s + 0.35f * s);
            r.Add(SolidShape.Smooth, CityLooks.WhiteFeather, eye, Vector3.one * 0.02f, Quaternion.identity);
            r.Add(SolidShape.Smooth, CityLooks.BlackGlass, eye + turn * new Vector3(0.005f * s, 0f, 0f), Vector3.one * 0.014f, Quaternion.identity);
        }
    }

    public static void Nut(KitRecipe r, Vector3 at, Quaternion turn, float size)
    {
        const int Round = 12, Along = 9;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * i / Round, t = (float)j / Along, up = Mathf.PI * t, ribs = 1f + 0.07f * Mathf.Cos(3f * a);
            return at + turn * new Vector3(Mathf.Sin(up) * Mathf.Cos(a) * 0.37f * ribs, Mathf.Cos(up) * 0.5f, Mathf.Sin(up) * Mathf.Sin(a) * 0.37f * ribs) * size;
        }
        new Grown(r).Sheet(Round, Along, P, (_, j) => j == 0 ? CityLooks.OldPlait : CityLooks.DarkWood, true, true);
        for (int k = 0; k < 3; k++) r.Add(SolidShape.Smooth, CityLooks.DarkWood, at + turn * (Quaternion.Euler(0f, 120f * k, 0f) * new Vector3(0f, 0.475f, 0.07f)) * size, Vector3.one * (0.055f * size), Quaternion.identity);
    }

    public static Vector3 PalmFoot(int k) => new(-0.52f + 0.52f * k, BoxHigh - 0.03f, 0.1f * Mathf.Sin(k * 2f));

    public static void Box(KitRecipe r, int palms, float palmHigh, int flax, float flaxHigh)
    {
        const float Wide = 1.7f, Deep = 0.8f, High = BoxHigh;
        foreach (float z in new[] { -Deep * 0.5f, Deep * 0.5f }) r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(0f, High * 0.5f, z), new Vector3(Wide, High, 0.04f), Quaternion.identity);
        foreach (float x in new[] { -Wide * 0.5f, Wide * 0.5f }) r.Add(SolidShape.Box, CityLooks.WornPlank, new Vector3(x, High * 0.5f, 0f), new Vector3(0.04f, High, Deep), Quaternion.identity);
        r.Add(SolidShape.Box, CityLooks.EarthFloor, new Vector3(0f, High - 0.07f, 0f), new Vector3(Wide - 0.05f, 0.08f, Deep - 0.05f), Quaternion.identity);
        for (int k = 0; k < palms; k++)
        {
            var foot = PalmFoot(k);
            float high = palmHigh * (1f - 0.18f * k);
            if (high > 0f) Palm(r, foot, high, k);
        }
        for (int k = 0; k < flax * 14 && flaxHigh > 0.02f; k++)
        {
            var foot = new Vector3(0.2f + 0.6f * (k % 7) / 6f, High - 0.03f, -0.28f + 0.5f * (k / 7) / 4f);
            var tip = foot + new Vector3(0.06f * Mathf.Sin(k * 1.7f), flaxHigh * (0.85f + 0.15f * Mathf.Sin(k * 2.9f)), 0.06f * Mathf.Cos(k * 1.3f));
            r.Add(SolidShape.Box, CityLooks.LeafLight, (foot + tip) * 0.5f, new Vector3(0.007f, (tip - foot).magnitude, 0.007f), Quaternion.FromToRotation(Vector3.up, tip - foot));
            if (flaxHigh > 0.6f) r.Add(SolidShape.Cone, CityLooks.FlaxBlue, tip, new Vector3(0.04f, 0.025f, 0.04f), Quaternion.identity);
        }
    }

    static void Palm(KitRecipe r, Vector3 foot, float high, int which)
    {
        float stem = Mathf.Max(0f, high - 1.1f), leaf = Mathf.Min(1.55f, high * 0.8f);
        var crown = foot + new Vector3(0.07f * stem, stem, 0.04f * stem);
        if (stem > 0f) new Grown(r).Tube(new[] { foot, Vector3.Lerp(foot, crown, 0.5f) + new Vector3(-0.04f, 0f, 0f), crown }, t => Mathf.Lerp(0.075f, 0.05f, t), 9, (_, _) => CityLooks.TreeBark);
        int leaves = 3 + Mathf.RoundToInt(Mathf.Clamp01(high / 2.4f) * 6f);
        var g = new Grown(r) { shown = GrownShown.Always };
        for (int k = 0; k < leaves; k++)
        {
            var way = Quaternion.Euler(0f, 137.5f * k + 50f * which, 0f);
            float rises = Mathf.Lerp(78f, 28f, (float)k / leaves) * Mathf.Deg2Rad;
            Vector3 On(float t) => crown + way * new Vector3(0f, leaf * (t * Mathf.Sin(rises) - 0.62f * t * t), leaf * t * Mathf.Cos(rises * 0.8f));
            Rod(r, crown, On(0.5f), 0.014f, CityLooks.LeafLight);
            const int Blades = 8;
            foreach (int side in new[] { -1, 1 })
                for (int b = 1; b <= Blades; b++)
                {
                    float t = 0.14f + 0.84f * b / Blades, long_ = leaf * 0.34f * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.2f + 0.8f * t));
                    Vector3 root = On(t), along = (On(t + 0.03f) - On(t - 0.03f)).normalized, out_ = (way * Vector3.right * side + along * 0.75f + Vector3.down * 0.35f).normalized;
                    g.Leaf(1, 2, (i, j) => root + out_ * (long_ * j * 0.5f) + along * ((i - 0.5f) * 0.06f * leaf * (1f - 0.48f * j)), k % 2 == 0 ? CityLooks.LeafLight : CityLooks.Leaf);
                }
        }
    }

    public static readonly Vector3 GlassFlame = new(0f, 0.2f, 0f);

    public static void Glass(KitRecipe r, bool lit)
    {
        Bowl(r, Vector3.zero, 0.36f, 0.07f, CityLooks.OldBone);
        Vector2[] line = { new(0.24f, 0.05f), new(0.27f, 0.2f), new(0.25f, 0.42f), new(0.14f, 0.57f), new(0.03f, GlassHigh) };
        for (int k = 0; k < 6; k++)
            for (int j = 0; j + 1 < line.Length; j++)
            {
                var way = Quaternion.Euler(0f, 60f * k, 0f);
                Rod(r, way * new Vector3(0f, line[j].y, line[j].x), way * new Vector3(0f, line[j + 1].y, line[j + 1].x), 0.014f, CityLooks.Copper);
            }
        for (int j = 0; j < 2; j++)
            for (int k = 0; k < 18; k++) Rod(r, Quaternion.Euler(0f, 20f * k, 0f) * new Vector3(0f, line[j * 2].y, line[j * 2].x), Quaternion.Euler(0f, 20f * (k + 1), 0f) * new Vector3(0f, line[j * 2].y, line[j * 2].x), 0.016f, CityLooks.Copper);
        Rod(r, new Vector3(0f, GlassHigh, 0f), new Vector3(0f, GlassHigh + 0.5f, 0f), 0.018f, CityLooks.Rope);
        if (lit) Burns(r, GlassFlame, 0.16f);
    }

    public static void Kite(KitRecipe r, float tail)
    {
        Vector3 top = new(0f, KiteLong * 0.42f, 0f), foot = new(0f, -KiteLong * 0.58f, 0f), left = new(-KiteWide * 0.5f, KiteLong * 0.12f, 0.03f), right = new(KiteWide * 0.5f, KiteLong * 0.12f, 0.03f);
        var g = new Grown(r) { shown = GrownShown.Always };
        g.Leaf(1, 1, (i, j) => i == 0 ? (j == 0 ? top : left) : j == 0 ? right : foot, CityLooks.Indigo, CityLooks.Indigo);
        Rod(r, top, foot, 0.012f, CityLooks.Pole);
        Rod(r, left, right, 0.012f, CityLooks.Pole);
        for (int k = 0; k < 7; k++)
        {
            var at = foot + new Vector3(0.06f * Mathf.Sin(k * 1.2f), -tail * (k + 1) / 7f, 0f);
            r.Add(SolidShape.Box, CityLooks.Linen, at, new Vector3(0.09f, 0.03f, 0.01f), Quaternion.Euler(0f, 0f, 30f * Mathf.Sin(k * 1.8f)));
        }
    }

    public static void StringOf(KitRecipe r, Vector3 from, Vector3 to)
    {
        const int Links = 16;
        float sags = 0.14f * (to - from).magnitude;
        Vector3 P(int i) => Vector3.Lerp(from, to, (float)i / Links) + Vector3.down * (sags * i / Links * (1f - (float)i / Links));
        for (int k = 0; k < Links; k++) Rod(r, P(k), P(k + 1), 0.009f, CityLooks.Linen);
    }
}
