using System;
using System.Collections.Generic;
using UnityEngine;

// What home's weaver has brought from a shore the crew was told of (-somebody-comes, PassengerWants: a glad want of the kind Fetch), as small building kit recipes in looks that are there already, and where they lie: beside whoever sails home with one on the raft, and from the day after in the village, under the loom's sails, the newest in front and never more than Most; what the crew's own wall takes (PassengersKept.Now.wall) does not lie there. Each has its foot at nought, z along it.
public static class FetchedThings
{
    public const int Most = 5;
    public const float Apart = 0.42f;

    static readonly Dictionary<string, Action<Grown>> shapes = new()
    {
        ["mangrove-2"] = Bark, ["downs-2"] = g => Sheaf(g, CityLooks.TussockNew, 0.62f), ["jungle-1"] = g => Rods(g, CityLooks.FernNew, 1, 0.022f, 1.25f), ["thorn-1"] = Thorns, ["pines-1"] = Root,
        ["moor-1"] = g => Sheaf(g, CityLooks.Dulse, 0.5f), ["birdmount-1"] = Feathers, ["bamboo-1"] = g => Rods(g, CityLooks.Pandanus, 1, 0.03f, 1.5f), ["whalefall-1"] = Comb, ["rust-1"] = Cloth, [PassengerWants.Flax] = g => Sheaf(g, CityLooks.FlaxLeaf, 0.66f), [PassengerWants.Resin] = Lumps, ["any-2"] = g => Rods(g, CityLooks.LeafLight, 5, 0.009f, 0.9f),
    };

    static string Shape(string want) => PassengerWants.Named(want)?.good ?? want;

    public static bool Has(string want) => shapes.ContainsKey(Shape(want));

    static readonly Dictionary<string, KitRecipe> made = new();

    public static KitRecipe Of(string want)
    {
        if (made.TryGetValue(want, out var known)) return known;
        var r = KitRecipe.Thing("home", "brought home: " + want, 0f, 0f, 1);
        if (shapes.TryGetValue(Shape(want), out var shape)) shape(new Grown(r));
        return made[want] = r;
    }

    public static List<(string want, Vector3 at, float turn)> InTheVillage(HomeVillagePlan plan, IReadOnlyList<(string want, int day)> brought, int day, Func<string, int, bool> onTheWall)
    {
        var lie = new List<(string, Vector3, float)>();
        var loom = plan.Piece(HomePieceKind.Loom);
        for (int i = brought.Count - 1; i >= 0 && lie.Count < Most; i--)
        {
            var (want, since) = brought[i];
            if (since >= day || !Has(want) || onTheWall != null && onTheWall(want, since)) continue;
            var on = loom.at + loom.Across * ((lie.Count - (Most - 1) * 0.5f) * Apart) + loom.Along * (loom.half.y + 0.45f);
            lie.Add((want, new Vector3(on.x, HomeVillageAlive.Ground(plan, on), on.y), loom.turn + 8f * (lie.Count % 3 - 1)));
        }
        return lie;
    }

    static Vector3 V(float x, float y, float z) => new(x, y, z);

    static void Rod(Grown g, string look, Vector3 a, Vector3 b, float round, float tip = 0.6f, int sides = 5) => g.Tube(new[] { a, Vector3.Lerp(a, b, 0.5f), b }, t => round * Mathf.Lerp(1f, tip, t), sides, (_, _) => look);

    static void Rods(Grown g, string look, int many, float round, float far)
    {
        for (int i = 0; i < many; i++)
        {
            float x = (i - (many - 1) * 0.5f) * round * 2.1f;
            Rod(g, look, V(x, round, -far * 0.5f), V(x * 1.6f, round, far * (0.5f - 0.03f * (i % 3))), round);
        }
        if (many > 1) Band(g, round * many * 1.1f, round, 0f);
    }

    static void Band(Grown g, float wide, float high, float z)
    {
        var path = new List<Vector3>();
        for (int k = 0; k <= 8; k++) path.Add(V(Mathf.Cos(k * Mathf.PI / 4f) * wide, high * (1.05f + 1.1f * Mathf.Sin(k * Mathf.PI / 4f)), z));
        g.Tube(path, _ => 0.006f, 4, (_, _) => CityLooks.HempCord);
    }

    static void Sheaf(Grown g, string look, float far)
    {
        g.Tube(new[] { V(0f, 0.07f, -far * 0.5f), V(0f, 0.06f, -far * 0.12f), V(0f, 0.075f, far * 0.2f), V(0f, 0.085f, far * 0.5f) }, t => t < 0.4f ? 0.05f : Mathf.Lerp(0.05f, 0.085f, (t - 0.4f) / 0.6f), 9, (_, _) => look, (a, _) => 1f + 0.12f * Mathf.Sin(a * 4f));
        for (int i = 0; i < 9; i++) Rod(g, look, V(0f, 0.07f, far * 0.36f), V(Mathf.Sin(i * 2.4f) * 0.12f, 0.05f + 0.03f * (i % 4), far * (0.62f + 0.02f * (i % 3))), 0.008f, 0.3f, 3);
        Band(g, 0.056f, 0.055f, -far * 0.12f);
    }

    static void Bark(Grown g)
    {
        for (int i = 0; i < 2; i++)
        {
            float x = i * 0.15f - 0.075f;
            g.Tube(new[] { V(x, 0.06f, -0.27f), V(x, 0.062f, 0f), V(x + 0.01f, 0.058f, 0.26f) }, _ => 0.058f, 9, (_, j) => j is 0 or 4 ? CityLooks.OldRed : CityLooks.TreeBark);
        }
        Band(g, 0.14f, 0.056f, 0.05f);
    }

    static void Lumps(Grown g)
    {
        g.Leaf(6, 6, (i, j) => V((i / 6f - 0.5f) * 0.36f, 0.006f + 0.03f * Mathf.Abs(i - 3) / 3f, (j / 6f - 0.5f) * 0.34f), CityLooks.PalmLeaf);
        for (int i = 0; i < 6; i++)
        {
            float a = i * 1.05f, r = i == 5 ? 0f : 0.085f, round = 0.032f + 0.007f * (i % 3);
            Vector3 at = V(Mathf.Cos(a) * r, round * 0.8f + 0.006f, Mathf.Sin(a) * r);
            g.Tube(new[] { at - Vector3.right * round, at - Vector3.right * round * 0.5f, at, at + Vector3.right * round * 0.5f, at + Vector3.right * round }, t => round * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.14f, 0.86f, t)), 7, (_, _) => CityLooks.ResinLump);
        }
    }

    static void Thorns(Grown g)
    {
        g.Leaf(6, 6, (i, j) => V((i / 6f - 0.5f) * 0.34f, 0.006f + 0.02f * Mathf.Abs(i - 3) / 3f, (j / 6f - 0.5f) * 0.3f), CityLooks.PalmLeaf);
        for (int i = 0; i < 11; i++) Rod(g, CityLooks.BoneHoney, V(-0.12f + 0.024f * i, 0.026f, -0.06f), V(-0.12f + 0.024f * i + 0.008f * (i % 3 - 1), 0.03f, 0.04f + 0.01f * (i % 2)), 0.0055f, 0.08f, 4);
    }

    static void Root(Grown g)
    {
        var path = new List<Vector3>();
        for (int k = 0; k <= 40; k++)
        {
            float a = k * 0.52f, r = 0.15f - 0.0012f * k;
            path.Add(V(Mathf.Cos(a) * r, 0.016f + 0.0016f * k + 0.004f * Mathf.Sin(a * 3f), Mathf.Sin(a) * r));
        }
        g.Tube(path, t => Mathf.Lerp(0.014f, 0.006f, t), 5, (_, _) => CityLooks.TreeBark);
    }

    static void Feathers(Grown g)
    {
        for (int f = 0; f < 7; f++)
        {
            float a = (f - 3) * 0.17f;
            int at = f;
            g.Leaf(2, 6, (i, j) =>
            {
                float t = j / 6f, wide = 0.026f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.15f + 0.85f * t)) * (i - 1), z = 0.34f * t - 0.12f;
                return V(Mathf.Cos(a) * wide + Mathf.Sin(a) * z, 0.012f + 0.004f * at + 0.012f * t * (1f - t), Mathf.Cos(a) * z - Mathf.Sin(a) * wide);
            }, at % 3 == 0 ? CityLooks.ScaleGrey : CityLooks.WhiteFeather);
        }
        Band(g, 0.03f, 0.018f, -0.09f);
    }

    static void Comb(Grown g)
    {
        Rod(g, CityLooks.OldBone, V(-0.17f, 0.024f, 0f), V(0.17f, 0.024f, 0.01f), 0.023f, 0.9f, 7);
        for (int i = 0; i < 10; i++) Rod(g, CityLooks.BoneIvory, V(-0.15f + 0.033f * i, 0.02f, 0.01f), V(-0.15f + 0.034f * i, 0.012f, 0.13f), 0.007f, 0.4f, 4);
    }

    static void Cloth(Grown g)
    {
        for (int fold = 0; fold < 4; fold++)
        {
            float y = 0.012f + 0.024f * fold, wide = 0.36f - 0.012f * fold;
            int k = fold;
            g.Tube(new[] { V(0f, y, -0.13f), V(0f, y + 0.002f, 0f), V(0f, y, 0.13f - 0.006f * fold) }, _ => 1f, 10, (_, _) => k % 2 == 0 ? CityLooks.Russet : CityLooks.Ochre, (a, _) => 1f / Mathf.Max(Mathf.Abs(Mathf.Cos(a)) / (wide * 0.5f), Mathf.Abs(Mathf.Sin(a)) / 0.013f));
        }
    }
}
