using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The shapes of what lies half way to a shore (HalfWay), as building kit recipes in shared looks, the water's level at 0, z ahead: a rock that barely breaks the sea with weed at its foot, and a seal lying on it; the mast of a ship that stands on a bank with its deck seven metres down and one thing left on the hatch; a cask with a clover burned in its head, whole or with the head stove in; a dugout with its paddle stood in the stern and a red cloth tied to it, a gourd, and a line still out over the side; and the seat of a log somebody set at a view. Nothing here says whose any of it was.
public static class HalfWayShapes
{
    public const float RockHigh = 1.05f, RockLong = 4.8f, RockWide = 2.9f, WreckDeep = 9.7f, WreckHeel = 9f, CaskLong = 0.92f, CaskRound = 0.33f, CanoeLong = 4.7f, CanoeBeam = 0.62f, LineOut = 5.2f, SeatHigh = 0.44f;
    public static readonly Quaternion WreckTurn = Quaternion.Euler(4f, 0f, WreckHeel);
    public static readonly Vector3 HatchAt = new Vector3(0f, -WreckDeep, 0f) + WreckTurn * new Vector3(0f, 2.66f, -2.4f), Painter = new(0f, 0.3f, CanoeLong * 0.5f);

    static float U(int seed, int k) => Seeded.Short(seed, k);

    static KitRecipe Thing(string what, int seed, out Grown g)
    {
        var r = KitRecipe.Thing("home", what, 0f, 0f, seed);
        g = new Grown(r);
        return r;
    }

    public static float RockAt(int seed, float x, float z)
    {
        float r = Mathf.Sqrt(x * x / (RockWide * RockWide) + z * z / (RockLong * RockLong)), way = Mathf.Atan2(x, z);
        r *= 1f + 0.13f * Mathf.Sin(way * 3f + seed % 7) + 0.07f * Mathf.Sin(way * 7f + seed % 11);
        float top = RockHigh * (1f - 0.35f * r * r) + 0.1f * Mathf.Sin(x * 2.3f + seed % 5) * Mathf.Cos(z * 1.7f), foot = RockHigh * 0.9f - 3.4f * Mathf.Max(0f, r - 0.42f) * Mathf.Max(0f, r - 0.42f) * 3f;
        return Mathf.Min(top, foot);
    }

    public static KitRecipe Rock(int seed)
    {
        var r = Thing("a rock in the sea", seed, out var g);
        const int around = 34, rings = 16;
        Vector3 P(int i, int j)
        {
            float a = 2f * Mathf.PI * i / around, d = 1.28f * j / rings;
            var p = new Vector2(Mathf.Sin(a) * d * RockWide, Mathf.Cos(a) * d * RockLong);
            return new Vector3(p.x, RockAt(seed, p.x, p.y), p.y);
        }
        string Look(int i, int j)
        {
            float y = P(i, j).y;
            return y < 0.1f ? CityLooks.SeaWeed : y < 0.3f ? CityLooks.ShipGreyDark : CityLooks.Slate;
        }
        g.Sheet(around, rings, P, Look, true);
        return r;
    }

    static readonly (float along, float wide, float high, float up)[] body =
    {
        (-0.98f, 0.035f, 0.03f, 0.05f), (-0.86f, 0.08f, 0.07f, 0.07f), (-0.6f, 0.17f, 0.14f, 0.14f), (-0.25f, 0.27f, 0.23f, 0.22f), (0.12f, 0.32f, 0.28f, 0.26f), (0.42f, 0.27f, 0.25f, 0.27f), (0.62f, 0.18f, 0.18f, 0.32f), (0.76f, 0.145f, 0.14f, 0.38f), (0.88f, 0.12f, 0.115f, 0.41f), (0.98f, 0.07f, 0.065f, 0.4f), (1.02f, 0.02f, 0.02f, 0.395f),
    };

    public static KitRecipe Seal(int seed, float lifts)
    {
        var r = Thing("a seal", seed, out var g);
        float size = 0.84f + 0.3f * U(seed, 1);
        string back = U(seed, 2) < 0.4f ? CityLooks.Slate : U(seed, 2) < 0.75f ? CityLooks.ShipGrey : CityLooks.Hide, belly = CityLooks.HidePale;
        const int around = 12;
        float Up(float along) => along <= 0.35f ? 0f : (along - 0.35f) * (along - 0.35f) * 1.25f * lifts + 0.22f * Mathf.Max(0f, -along - 0.6f);
        Vector3 At(int i, int j)
        {
            var (along, wide, high, up) = body[j];
            float a = 2f * Mathf.PI * i / around;
            return new Vector3(Mathf.Sin(a) * wide, up + Up(along) + Mathf.Cos(a) * high, along - 0.22f * lifts * Mathf.Max(0f, along - 0.4f)) * size;
        }
        g.Sheet(around, body.Length - 1, At, (i, j) => i is > 3 and < 8 ? belly : j is 2 or 4 && (i + seed) % 5 == 0 ? belly : back, true);
        void Flipper(Vector3 root, Vector3 way, Vector3 broad, float long_)
        {
            foreach (bool turned in new[] { false, true })
                g.Sheet(3, 1, (i, j) => (root + way * (long_ * i / 3f) + broad * ((j == 0 ? -1f : 1f) * 0.075f * (1f - 0.55f * i / 3f)) + Vector3.up * (turned ? -0.012f : 0.012f)) * size, (_, _) => CityLooks.HideDark, false, turned);
        }
        foreach (float s in new[] { -1f, 1f })
        {
            Flipper(new Vector3(s * 0.25f, 0.1f, 0.34f), new Vector3(s * 0.8f, -0.22f, -0.35f).normalized, new Vector3(0.3f * s, 0f, 1f).normalized, 0.34f);
            Flipper(new Vector3(s * 0.04f, 0.07f, -0.93f), new Vector3(s * 0.45f, 0.18f, -0.9f).normalized, new Vector3(1f, 0f, 0.4f * s).normalized, 0.3f);
            var eye = At(s > 0f ? 2 : 10, 8) / size;
            g.Tube(new[] { (eye - new Vector3(s * 0.012f, 0f, 0f)) * size, (eye + new Vector3(s * 0.006f, 0.002f, 0f)) * size }, _ => 0.016f * size, 6, (_, _) => CityLooks.BlackGlass);
        }
        var nose = At(0, 9) / size;
        g.Tube(new[] { (nose - Vector3.forward * 0.02f) * size, (nose + new Vector3(0f, -0.02f, 0.03f)) * size }, t => 0.026f * size * (1f - 0.4f * t), 6, (_, _) => CityLooks.BlackGlass);
        return r;
    }

    public static KitRecipe Wreck(int seed)
    {
        var r = Thing("a ship on the bottom", seed, out var g);
        Vector3 In(Vector3 p) => new Vector3(0f, -WreckDeep, 0f) + WreckTurn * p;
        const string wet = CityLooks.SeaWeed, old = CityLooks.ShipOakDark, dark = CityLooks.ShipTar;
        foreach (float side in new[] { -1f, 1f })
            for (int s = 0; s < 9; s++)
            {
                float t0 = (s + 0.03f) / 9f, t1 = (s + 0.98f) / 9f;
                int strake = s;
                bool Gone(int i) => strake > 5 && side > 0f && i is > 9 and < 14 || (strake * 5 + i * 3 + (side > 0f ? 2 : 0)) % 17 == 0 && strake > 3;
                foreach (bool turned in new[] { false, true })
                    g.Sheet(18, 1, (i, j) => In(CayWreck.Skin(side, j == 0 ? t0 : t1, Mathf.Lerp(-7.1f, 6.7f, i / 18f)) + new Vector3(side * (turned ? 0f : 0.05f), 0f, 0f)), (i, _) => (strake + i) % 4 == 0 ? wet : strake % 3 == 0 ? dark : old, false, turned == (side < 0f), (i, _) => Gone(i));
            }
        for (int k = 0; k < 13; k++)
        {
            float z = -6.6f + k * 0.95f;
            if (k is 6 or 9) continue;
            float half = Mathf.Abs(CayWreck.Skin(1f, 0.93f, z).x) * 0.96f;
            RigShapes.Beam(g, k % 3 == 0 ? wet : old, In(new Vector3(-half, 2.5f, z)), In(new Vector3(k == 8 ? half * 0.2f : half, 2.5f, z)), 0.62f, 0.07f);
        }
        RigShapes.Beam(g, dark, In(new Vector3(-0.8f, 2.56f, -2.4f)), In(new Vector3(0.8f, 2.56f, -2.4f)), 1.4f, 0.1f);
        Vector3 foot = new(0f, 0.35f, 1.1f), head = foot + new Vector3(-0.02f, 1f, -0.06f).normalized * 14.3f, middle = Vector3.Lerp(foot, head, 0.6f);
        RigShapes.Spar(g, In(foot), In(middle), 0.36f, 0.29f, wet, 9);
        RigShapes.Spar(g, In(middle), In(head), 0.29f, 0.17f, CityLooks.ShipGrey, 9);
        RigShapes.Spar(g, In(head), In(head + (head - foot).normalized * 0.32f), 0.27f, 0.21f, CityLooks.ShipTar, 8);
        var yard = Vector3.Lerp(foot, head, 0.905f);
        g.Tube(new[] { In(yard + new Vector3(-2.1f, 0.95f, 0.2f)), In(yard + new Vector3(0f, 0f, 0.22f)), In(yard + new Vector3(1.35f, -0.62f, 0.22f)) }, t => 0.095f - 0.04f * Mathf.Abs(2f * t - 1f), 7, (_, _) => CityLooks.ShipGreyDark);
        RigShapes.Wrap(g, In(yard), In(head) - In(foot), 0.14f, 0.05f, 4);
        RigShapes.Line(g, In(head), In(CayWreck.Skin(1f, 0.96f, 0.4f)), 0.25f, 0.05f, 8);
        var hangs = In(head) - Vector3.up * 0.1f;
        RigShapes.Line(g, hangs, hangs + new Vector3(0.42f, -1.7f, 0.2f), 0f, 0.05f, 5, CityLooks.OldRope);
        Vector3 a = In(yard + new Vector3(-1.95f, 0.86f, 0.24f)), b = In(yard + new Vector3(-0.35f, 0.14f, 0.24f));
        foreach (bool turned in new[] { false, true })
            g.Sheet(9, 6, (i, j) =>
            {
                float u = i / 9f, v = j / 6f, drop = 0.72f + 0.28f * Mathf.Sin(u * 11f);
                return Vector3.Lerp(a, b, u) - Vector3.up * (1.1f * v * drop) + new Vector3(0.05f * Mathf.Sin(v * 5f + u * 7f), 0f, 0.42f * v * v + (turned ? 0.015f : 0f));
            }, (i, _) => i is 3 or 7 ? CityLooks.TanSail : CityLooks.OldSail, false, turned, (i, j) => (i * 5 + j * 3) % 13 == 0 && j > 2);
        return r;
    }

    public static KitRecipe Cask(int seed, bool opened)
    {
        var r = Thing("a cask", seed, out var g);
        RigShapes.Cask(g, new Vector3(0f, -CaskRound * 1.25f, 0f), CaskLong, CaskRound, true, 0f, CityLooks.WornPlank);
        foreach (float at in new[] { -0.36f, -0.17f, 0.17f, 0.36f })
            RigShapes.Wrap(g, new Vector3(at * CaskLong, -CaskRound * 0.25f, 0f), Vector3.right, CaskRound * (0.99f - 0.5f * at * at), 0.028f, 1, 14);
        float end = CaskLong * 0.5f;
        if (opened) g.Tube(new[] { new Vector3(end - 0.02f, -CaskRound * 0.25f, 0f), new Vector3(end + 0.004f, -CaskRound * 0.25f, 0f) }, _ => CaskRound * 0.68f, 12, (_, _) => CityLooks.Soot);
        else Burned(g, new Vector3(end + 0.012f, -CaskRound * 0.25f, 0f), Quaternion.LookRotation(Vector3.right, Vector3.up), 0.15f);
        Burned(g, new Vector3(0f, CaskRound * 0.765f, 0f), Quaternion.LookRotation(Vector3.up, Vector3.right), 0.14f);
        for (int k = 0; k < 7; k++)
        {
            float x = (U(seed, 20 + k) - 0.5f) * 0.8f * CaskLong, a = (U(seed, 30 + k) - 0.5f) * 1.6f + Mathf.PI;
            var at = new Vector3(x, -CaskRound * 0.25f + Mathf.Cos(a) * CaskRound, Mathf.Sin(a) * CaskRound);
            g.Tube(new[] { at, at + new Vector3(0.05f, -0.18f, 0.03f), at + new Vector3(0.12f, -0.34f, -0.04f) }, t => 0.03f * (1f - 0.8f * t), 4, (_, _) => CityLooks.SeaWeed);
        }
        return r;
    }

    static void Burned(Grown g, Vector3 at, Quaternion facing, float round)
    {
        var line = CloverKnot.Line(40).Select(p => at + facing * new Vector3(p.x * round, p.y * round, 0f)).ToArray();
        g.Tube(line, _ => round * 0.075f, 4, (_, _) => CityLooks.Soot, null, false);
    }

    static float Half(float z) => CanoeBeam * 0.5f * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Abs(z) / (CanoeLong * 0.5f), 2.6f)), 0.7f);

    static float Rim(float z) => 0.27f + 0.2f * Mathf.Pow(Mathf.Abs(z) / (CanoeLong * 0.5f), 3f);

    public static KitRecipe Canoe(int seed)
    {
        var r = Thing("a dugout", seed, out var g);
        const int along = 22, over = 10;
        Vector3 Skin(int i, int j, float in_)
        {
            float z = Mathf.Lerp(-1f, 1f, i / (float)along) * CanoeLong * 0.5f * 0.998f, a = Mathf.PI * (j / (float)over - 0.5f), half = Mathf.Max(0.004f, Half(z) - in_), rim = Rim(z), low = -0.17f + 0.12f * Mathf.Pow(Mathf.Abs(z) / (CanoeLong * 0.5f), 3f) + in_ * 1.5f;
            return new Vector3(Mathf.Sin(a) * half, Mathf.Lerp(rim, low, Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 0.75f)), z);
        }
        g.Sheet(along, over, (i, j) => Skin(i, j, 0f), (i, j) => (i * 3 + j) % 13 == 0 ? CityLooks.ShipOakDark : CityLooks.ShipOak, false, false);
        g.Sheet(along, over, (i, j) => Skin(i, j, 0.032f), (_, j) => j is > 3 and < 7 ? CityLooks.ShipOakDark : CityLooks.ShipOakPale, false, true);
        foreach (int side in new[] { 0, over })
            g.Tube(Enumerable.Range(0, along + 1).Select(i => (Skin(i, side, 0f) + Skin(i, side, 0.032f)) * 0.5f).ToArray(), _ => 0.022f, 5, (_, _) => CityLooks.ShipOakPale);
        foreach (float z in new[] { -1.15f, 0.55f }) RigShapes.Beam(g, CityLooks.ShipOakPale, new Vector3(-Half(z) * 0.95f, 0.17f, z), new Vector3(Half(z) * 0.95f, 0.17f, z), 0.17f, 0.03f);
        Vector3 foot = new(0.02f, -0.1f, -1.95f), blade = new(-0.09f, 1.42f, -2.2f);
        RigShapes.Spar(g, foot, blade, 0.03f, 0.028f, CityLooks.ShipOakPale, 7);
        var up = (blade - foot).normalized;
        foreach (bool turned in new[] { false, true })
        {
            g.Sheet(4, 1, (i, j) => blade + up * (0.55f * i / 4f - 0.03f) + new Vector3((j == 0 ? -1f : 1f) * 0.09f * Mathf.Sin(Mathf.PI * (0.18f + 0.75f * i / 4f)), 0f, turned ? -0.012f : 0.012f), (_, _) => CityLooks.ShipOakPale, false, turned);
            g.Sheet(7, 3, (i, j) =>
            {
                float u = i / 7f, v = j / 3f;
                return blade - up * (0.12f + 0.36f * v * (1f - 0.35f * u)) + new Vector3(0.62f * u, -0.16f * u * u + 0.03f * Mathf.Sin(u * 9f), 0.05f * Mathf.Sin(u * 8f + v) + (turned ? 0.008f : 0f));
            }, (_, _) => CityLooks.MarkRed, false, turned);
        }
        SmallThings.Jar(g, new Vector3(0.05f, -0.1f, -1.72f), 0.19f, 0.2f, CityLooks.Saffron);
        SmallThings.Coil(g, new Vector3(-0.02f, -0.08f, 1.25f), 0.13f, 3, 0.022f, CityLooks.OldRope);
        var rail = new Vector3(Half(-0.4f) * 0.98f, Rim(-0.4f) + 0.015f, -0.4f);
        g.Tube(new[] { rail + new Vector3(-0.1f, -0.05f, 0f), rail, rail + new Vector3(0.05f, -0.04f, 0f) }, _ => 0.016f, 5, (_, _) => CityLooks.Rope);
        RigShapes.Wrap(g, rail - new Vector3(0.03f, 0.01f, 0f), Vector3.forward, 0.036f, 0.014f, 5, 7);
        var float_ = new Vector3(LineOut, 0.03f, -1.6f);
        RigShapes.Line(g, rail, float_, 0.12f, 0.016f, 10, CityLooks.Rope);
        SmallThings.Loaf(g, float_ - Vector3.up * 0.05f, new Vector3(0.17f, 0.13f, 0.13f), CityLooks.Coral);
        RigShapes.Line(g, Painter, Painter + new Vector3(0.12f, -0.34f, 0.35f), 0f, 0.025f, 4, CityLooks.OldRope);
        return r;
    }

    public static KitRecipe Seat(int seed)
    {
        var r = Thing("a seat at a view", seed, out var g);
        const float half = 0.86f, thick = 0.21f;
        g.Tube(new[] { new Vector3(-half, SeatHigh - thick, 0f), new Vector3(0f, SeatHigh - thick - 0.01f, 0.015f), new Vector3(half, SeatHigh - thick + 0.01f, 0f) }, t => thick * (1f - 0.08f * t), 11, (i, _) => i is 0 or 1 or 10 ? CityLooks.ShipOakPale : CityLooks.TreeBark);
        foreach (float s in new[] { -1f, 1f }) SmallThings.Loaf(g, new Vector3(s * half * 0.66f, 0.05f, 0.02f), new Vector3(0.3f, 0.24f, 0.5f), CityLooks.Stone, 20f * s);
        return r;
    }

    public static IEnumerable<(string name, KitRecipe recipe)> All(int seed)
    {
        yield return ("rock", Rock(seed));
        yield return ("seal", Seal(seed, 1f));
        yield return ("wreck", Wreck(seed));
        yield return ("cask", Cask(seed, false));
        yield return ("cask opened", Cask(seed, true));
        yield return ("canoe", Canoe(seed));
        yield return ("seat", Seat(seed));
    }
}
