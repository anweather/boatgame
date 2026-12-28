using System.Linq;
using UnityEngine;

// The shapes of the three things that go by themselves between a mark and its city (Goals' CitiesHeard.Between), as building kit recipes in shared looks, the water's level at 0 and z ahead the way they go: the kite, great and deep blue with a long pale tail, and the float it pulls, a log with a board under it and a basket tied on with the pale rope that has a blue thread; a raft with its oar lashed, a square sail with a sooty hand on it, split wood in rows and a lamp with a lid at the bow; and one swimming fish of the line, with a small light tied behind its fin or none. One more, on the mountain's way alone: a kite that is down on the water, standing in it aslant to the shoulder, its string running on ahead over the sea. The kite in the air is drawn from its float (Aloft), so that it sways about the hand that is not there.
public static class BetweenShapes
{
    public const float KiteHalf = 8.5f, KiteLong = 10.5f, TailLong = 58f, Sits = 0.14f, StringThick = 0.06f, SwimmerLong = 1.15f, SailTop = 4.1f;
    public static readonly Vector3 KiteAt = new(0f, 92f, 118f), StringFrom = new(0f, 0.42f, 0.75f), RaftLampAt = new(0f, 1.62f - Sits, 2.15f), SwimmersLight = new(0f, 0.24f, -0.12f);
    const float Round = 2f * Mathf.PI;

    static KitRecipe Thing(string what, int seed, out Grown g)
    {
        var r = KitRecipe.Thing("home", what, 0f, 0f, seed);
        g = new Grown(r);
        return r;
    }

    static Vector3 P(float x, float y, float z) => new(x, y, z);

    static void Wings(Grown g, System.Func<float, float, Vector3> on, Vector3 belly)
    {
        float Lead(float u) => KiteLong * (0.5f - 0.34f * u * u);
        float Trail(float u) => -KiteLong * 0.5f * Mathf.Pow(1f - Mathf.Abs(u), 1.4f) + KiteLong * 0.12f * u * u;
        foreach (bool turned in new[] { false, true })
            g.Sheet(20, 6, (i, j) =>
            {
                float u = Mathf.Lerp(-1f, 1f, i / 20f);
                return on(u * KiteHalf, Mathf.Lerp(Trail(u), Lead(u), j / 6f)) + belly * (turned ? 0.012f : -0.012f);
            }, (_, _) => CityLooks.Indigo, false, turned);
        g.Tube(Enumerable.Range(0, 21).Select(k => on(Mathf.Lerp(-KiteHalf, KiteHalf, k / 20f), Lead(Mathf.Lerp(-1f, 1f, k / 20f))) + belly * 0.04f).ToArray(), _ => 0.07f, 6, (_, _) => CityLooks.HoneyWax);
        RigShapes.Spar(g, on(0f, -KiteLong * 0.52f) + belly * 0.05f, on(0f, KiteLong * 0.52f) + belly * 0.05f, 0.12f, 0.09f, CityLooks.HoneyWax, 6);
    }

    public static KitRecipe Aloft(int seed)
    {
        var r = Thing("a kite", seed, out var g);
        var nose = P(0f, 0.78f, -0.63f).normalized;
        var belly = Vector3.Cross(Vector3.right, nose).normalized;
        if (Vector3.Dot(belly, KiteAt) > 0f) belly = -belly;
        Vector3 On(float across, float along) => KiteAt + Vector3.right * across + nose * along + belly * (-0.03f * across * across);
        Wings(g, On, belly);
        var foot = On(0f, -KiteLong * 0.5f);
        Vector3 Tail(float t) => foot + P(1.9f * Mathf.Sin(t * 11f) * t, -15f * t + 0.9f * Mathf.Sin(t * 15f) * t, TailLong * t);
        g.Tube(Enumerable.Range(0, 41).Select(k => Tail(k / 40f)).ToArray(), _ => 0.07f, 4, (_, _) => CityLooks.Linen);
        for (int k = 1; k < 14; k++)
        {
            var at = Tail(k / 13f);
            foreach (bool turned in new[] { false, true })
                g.Sheet(4, 1, (i, j) => at + P((i / 4f - 0.5f) * 3.2f, (j - 0.5f) * 0.9f * Mathf.Abs(i / 2f - 1f) - 0.04f, 0.2f * Mathf.Sin(i + k) + (turned ? 0.01f : 0f)), (_, _) => k % 3 == 0 ? CityLooks.Indigo : CityLooks.Linen, false, turned);
        }
        var bridle = Vector3.Lerp(KiteAt, StringFrom, 0.05f);
        foreach (var to in new[] { On(-KiteHalf * 0.5f, KiteLong * 0.2f), On(KiteHalf * 0.5f, KiteLong * 0.2f), On(0f, -KiteLong * 0.3f) }) RigShapes.Line(g, bridle, to, 0f, StringThick, 2, CityLooks.Linen);
        RigShapes.Line(g, StringFrom, bridle, 3.2f, StringThick, 24, CityLooks.Linen);
        return r;
    }

    public static KitRecipe KitesFloat(int seed)
    {
        var r = Thing("a kite's float", seed, out var g);
        g.Tube(new[] { P(0f, -0.06f, -1.35f), P(0f, -0.05f, -1.1f), P(0f, -0.02f, 0.4f), P(0f, 0.08f, 1.05f), P(0f, 0.2f, 1.4f) }, t => 0.2f - 0.13f * Mathf.Pow(t, 5f), 12, (i, _) => i is 0 or 1 or 11 ? CityLooks.WornPlank : CityLooks.Drift);
        RigShapes.Slab(g, CityLooks.WornPlank, P(0f, -0.55f, -0.35f), P(0.05f, 0.85f, 1.1f), Quaternion.identity);
        foreach (float s in new[] { -1f, 1f })
        {
            RigShapes.Spar(g, P(0f, 0.1f, -0.55f), P(s * 0.95f, 0.02f, -0.75f), 0.06f, 0.05f, CityLooks.Drift, 7);
            g.Tube(new[] { P(s * 0.95f, 0f, -1.25f), P(s * 0.95f, 0f, -0.3f) }, _ => 0.1f, 9, (_, _) => CityLooks.Drift);
        }
        SmallThings.Basket(g, P(0f, 0.1f, -0.05f), 0.52f, 0.36f, CityLooks.Plait, CityLooks.OldPlait, CityLooks.SackCloth);
        for (int k = 0; k < 4; k++) SmallThings.Loaf(g, P(0.1f * Mathf.Sin(k * 1.9f), 0.5f, -0.05f + 0.1f * Mathf.Cos(k * 1.9f)), P(0.13f, 0.12f, 0.13f), CityLooks.Ochre, 40f * k);
        foreach (float z in new[] { -0.33f, 0.24f })
            foreach (float along in new[] { 0f, 0.05f, 0.1f })
                g.Tube(Enumerable.Range(0, 17).Select(k => P(Mathf.Sin(Round * k / 16f) * 0.22f, -0.02f + Mathf.Cos(Round * k / 16f) * 0.22f, z + along)).ToArray(), _ => 0.022f, 6, (_, _) => along == 0.05f ? CityLooks.Indigo : CityLooks.Linen, null, false);
        RigShapes.Spar(g, P(0f, 0.12f, 0.62f), P(0f, 0.46f, 0.76f), 0.07f, 0.05f, CityLooks.HoneyWax, 7);
        RigShapes.Wrap(g, P(0f, 0.4f, 0.735f), P(0f, 0.34f, 0.14f), 0.04f, 0.016f, 5);
        return r;
    }

    public static KitRecipe FallenKite(int seed)
    {
        var r = Thing("a kite down on the water", seed, out var g);
        Vector3 nose = P(0.42f, 0.8f, 0.2f).normalized, right = Vector3.Cross(nose, P(0.25f, 0.35f, -1f)).normalized, belly = Vector3.Cross(right, nose).normalized;
        var middle = P(0f, 0.9f, 0f);
        Vector3 On(float across, float along) => middle + right * across + nose * along + belly * (-0.03f * across * across + 0.35f * Mathf.Sin(across * 0.9f) * Mathf.Cos(along * 0.5f));
        Wings(g, On, belly);
        Vector3 Tail(float t) => P(1.8f * Mathf.Sin(t * 9f), 0.07f, -1f - 28f * t);
        g.Tube(Enumerable.Range(0, 31).Select(k => Tail(k / 30f)).ToArray(), _ => 0.03f, 4, (_, _) => CityLooks.Linen);
        for (int k = 1; k < 9; k++)
        {
            var at = Tail(k / 8f);
            foreach (bool turned in new[] { false, true })
                g.Sheet(4, 1, (i, j) => at + P((i / 4f - 0.5f) * 2.4f, 0.05f + 0.06f * Mathf.Sin(i * 2f + k) + (turned ? 0.01f : 0f), (j - 0.5f) * 0.8f * Mathf.Abs(i / 2f - 1f)), (_, _) => k % 3 == 0 ? CityLooks.Indigo : CityLooks.Linen, false, turned);
        }
        g.Tube(Enumerable.Range(0, 41).Select(k => P(0.12f * Mathf.Sin(k * 0.9f), 0.09f + 0.04f * Mathf.Sin(k * 1.7f), k * 1.6f + 0.5f)).ToArray(), _ => 0.035f, 5, (_, _) => CityLooks.Linen);
        return r;
    }

    public static KitRecipe Raft(int seed)
    {
        var r = Thing("a raft with nobody on it", seed, out var g);
        const float half = 1.35f, deck = 0.26f, long_ = 2.5f;
        g.at = P(0f, -Sits, 0f);
        for (int k = 0; k < 8; k++)
        {
            float x = Mathf.Lerp(-half, half, k / 7f), more = 0.22f * Mathf.Sin(k * 2.3f);
            g.Tube(new[] { P(x, 0.02f, -long_ + more), P(x, 0.03f, 0f), P(x, 0.05f, long_ + more * 0.6f - 0.35f * Mathf.Abs(k - 3.5f) / 3.5f) }, _ => 0.19f, 9, (i, _) => k % 3 == 0 ? CityLooks.WetLog : CityLooks.Drift);
        }
        foreach (float z in new[] { -1.9f, -0.2f, 1.6f }) RigShapes.Spar(g, P(-half - 0.2f, deck, z), P(half + 0.2f, deck, z), 0.13f, 0.12f, CityLooks.Drift, 8);
        const float mastZ = 0.35f;
        RigShapes.Spar(g, P(0f, 0.1f, mastZ), P(0f, SailTop + 0.35f, mastZ), 0.13f, 0.09f, CityLooks.HoneyWax, 9);
        RigShapes.Spar(g, P(-1.55f, SailTop, mastZ + 0.12f), P(1.55f, SailTop, mastZ + 0.12f), 0.08f, 0.08f, CityLooks.HoneyWax, 8);
        foreach (bool turned in new[] { false, true })
            g.Sheet(12, 10, (i, j) =>
            {
                float u = i / 12f, v = j / 10f;
                return P(Mathf.Lerp(-1.45f, 1.45f, u), SailTop - 0.03f - 2.75f * v, mastZ + 0.14f + 0.5f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * Mathf.Min(1f, v * 0.85f + 0.08f)) + (turned ? 0.012f : 0f));
            }, (i, j) => (i * 7 + j * 3) % 29 == 0 ? CityLooks.OldSail : CityLooks.Linen, false, !turned);
        HeardShapes.Hand(g, P(0.62f, SailTop - 1.15f, mastZ + 0.42f), 0.36f);
        foreach (float s in new[] { -1f, 1f })
        {
            RigShapes.Line(g, P(s * 1.45f, SailTop - 2.75f, mastZ + 0.2f), P(s * half, deck, -1.3f), 0.05f, 0.03f, 6);
            RigShapes.Line(g, P(0f, SailTop + 0.2f, mastZ), P(s * half, deck, -0.5f), 0f, 0.03f, 3);
            for (int row = 0; row < 4; row++)
                for (int k = 0; k < 6 - row; k++)
                {
                    var at = P(s * 0.78f, deck + 0.13f + row * 0.15f, -1.55f + (k + 0.5f * row) * 0.21f);
                    RigShapes.Spar(g, at - P(0.44f, 0f, 0f), at + P(0.42f + 0.03f * ((k + row) % 3), 0.01f, 0f), 0.18f, 0.17f, (k + row * 2) % 3 == 0 ? CityLooks.ShipOakPale : CityLooks.TreeBark, 6);
                }
        }
        foreach (float s in new[] { -1f, 1f }) RigShapes.Spar(g, P(s * 0.16f, deck, -2.25f), P(s * 0.1f, 0.98f, -2.25f), 0.07f, 0.06f, CityLooks.Drift, 7);
        Vector3 blade = P(0.03f, -0.5f, -3.9f), grip = P(-0.02f, 1.32f, -1.35f);
        RigShapes.Spar(g, blade, grip, 0.075f, 0.055f, CityLooks.ShipOakPale, 8);
        RigShapes.Slab(g, CityLooks.ShipOakPale, Vector3.Lerp(blade, grip, 0.05f), P(0.05f, 0.34f, 0.95f), Quaternion.LookRotation(grip - blade));
        var held = Vector3.Lerp(blade, grip, 0.64f);
        RigShapes.Wrap(g, held, grip - blade, 0.075f, 0.026f, 6);
        RigShapes.Line(g, held, P(-half, deck, -1.9f), 0f, 0.035f, 2);
        RigShapes.Line(g, held, P(half, deck, -1.9f), 0f, 0.035f, 2);
        var lamp = RaftLampAt + P(0f, Sits, 0f);
        RigShapes.Spar(g, P(0f, deck - 0.1f, lamp.z), lamp - P(0f, 0.16f, 0f), 0.1f, 0.08f, CityLooks.Drift, 8);
        RigShapes.Slab(g, CityLooks.WornPlank, lamp - P(0f, 0.145f, 0f), P(0.44f, 0.035f, 0.4f), Quaternion.identity);
        HeardShapes.Lidded(g, lamp - P(0f, 0.125f, 0f), 0.13f);
        SmallThings.Sack(g, P(0f, deck, -0.75f), 0.5f, 0.42f, 0.5f, CityLooks.SackCloth, CityLooks.Rope, 30f, seed);
        return r;
    }

    public static KitRecipe Swimmer(int seed, bool lit)
    {
        var r = Thing("a fish swimming", seed, out var g);
        g.turn = Quaternion.LookRotation(Vector3.right, Vector3.back);
        g.at = P(0f, 0f, -SwimmerLong * 0.5f);
        HeardShapes.Fish(g, Vector3.zero, SwimmerLong, 0.4f, CityLooks.Slate, CityLooks.LappedWhite, CityLooks.Slate, true);
        g.turn = Quaternion.identity;
        g.at = Vector3.zero;
        if (!lit) return r;
        RigShapes.Line(g, P(0f, 0.12f, 0.02f), SwimmersLight, 0f, 0.012f, 2, CityLooks.Saffron);
        g.Tube(new[] { SwimmersLight - P(0f, 0.05f, 0f), SwimmersLight - P(0f, 0.02f, 0f), SwimmersLight + P(0f, 0.02f, 0f), SwimmersLight + P(0f, 0.05f, 0f) }, t => 0.025f + 0.035f * Mathf.Sin(Mathf.PI * t), 9, (_, _) => CityLooks.EggShell);
        return r;
    }
}
