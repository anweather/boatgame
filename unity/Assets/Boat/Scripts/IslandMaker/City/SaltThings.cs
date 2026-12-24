using System;
using UnityEngine;

// What stands, lies and hangs in the white salt city's rooms, and where (docs/design/studies/city-from-ground/quarters/salt/kinds.md): its people live on the floor of cool rooms, on mats and cushions, sleep on string, keep food in salt and light the night through gypsum. A thing is made with its back to a wall and its face into the room; SaltRoom sets each in the first place along the walls its household wants it, never in a doorway, a leaf's swing or a stair's foot, and never where it would cut off the way to another. No blue but where sweet water is.
public static class SaltThings
{
    public const string Block = SaltParts.Block, Pillar = SaltParts.Pillar, Palm = SaltParts.Palm, Grey = SaltParts.GreyPalm, Pink = SaltParts.Pink, Deep = SaltParts.Deep, Bush = SaltParts.Bush, Frond = SaltParts.Frond, Old = SaltParts.Old, Rose = SaltParts.Rose, Glass = SaltParts.Glass;
    public const string Linen = CityLooks.Linen;

    public static Quaternion Id => Quaternion.identity;

    public static float U(int seed, int k, int salt) => SaltParts.U(seed, k, salt);

    public static void Put(KitRecipe r, string name, float x, float y, float z, float turn, Action<KitRecipe> make)
    {
        var k = new KitRecipe(SaltParts.Id, name, BuildingRole.Street, true, 0f, 0f, r.seed + r.placed.Count * 7);
        make(k);
        bool was = r.Within;
        r.Within = true;
        r.Place(k, x, z, turn, Mathf.Max(0f, y));
        r.Within = was;
    }

    public static void Box(KitRecipe k, string look, float x0, float y0, float z0, float x1, float y1, float z1) => k.Box(look, new Vector3(x0, y0, z0), new Vector3(x1, y1, z1));

    public const float BedWide = 1.95f, BedDeep = 0.92f;

    public static Action<KitRecipe> StringBed(string cover, int sleeps = 1) => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        float deep = sleeps > 1 ? 1.35f : 0.88f;
        foreach (float x in new[] { -0.9f, 0.9f })
            foreach (float z in new[] { 0.08f, deep }) SaltParts.Bar(k, Palm, new Vector3(x, 0f, z), new Vector3(x, 0.44f, z), 0.085f);
        foreach (float z in new[] { 0.08f, deep }) SaltParts.Bar(k, Palm, new Vector3(-0.95f, 0.38f, z), new Vector3(0.95f, 0.38f, z), 0.07f);
        foreach (float x in new[] { -0.9f, 0.9f }) SaltParts.Bar(k, Palm, new Vector3(x, 0.38f, 0.05f), new Vector3(x, 0.38f, deep + 0.03f), 0.07f);
        for (int i = 0; i < 7; i++) Box(k, CityLooks.Rope, -0.84f + i * 0.27f, 0.37f, 0.1f, -0.79f + i * 0.27f, 0.39f, deep);
        for (int i = 0; i < 4; i++) Box(k, CityLooks.Rope, -0.88f, 0.375f, 0.18f + i * 0.2f * deep, 0.88f, 0.395f, 0.22f + i * 0.2f * deep);
        Box(k, Linen, -0.35f, 0.4f, 0.1f, 0.88f, 0.45f, deep - 0.02f);
        Box(k, cover, -0.05f, 0.44f, 0.06f, 0.9f, 0.485f, deep + 0.02f);
        Box(k, cover == Deep ? Pink : Deep, 0.02f, 0.482f, 0.06f, 0.12f, 0.492f, deep + 0.02f);
        k.Add(SolidShape.Round, Linen, new Vector3(-0.68f, 0.47f, (deep + 0.08f) * 0.5f), new Vector3(0.2f, deep * 0.72f, 0.16f), Quaternion.Euler(90f, 0f, 0f));
        k.Rest(new Vector3(0f, 0.47f, deep * 0.5f), 90f, true, sleeps);
    };

    public static Action<KitRecipe> RolledBed(string cover) => k =>
    {
        k.Begin(KitPart.Panel, Bush);
        Box(k, Bush, -0.92f, 0f, 0.05f, 0.92f, 0.025f, 0.8f);
        Box(k, cover, -0.1f, 0.025f, 0.08f, 0.9f, 0.075f, 0.78f);
        k.Add(SolidShape.Round, Linen, new Vector3(-0.7f, 0.09f, 0.42f), new Vector3(0.17f, 0.5f, 0.14f), Quaternion.Euler(90f, 0f, 0f));
        k.Rest(new Vector3(0f, 0.09f, 0.42f), 90f, true);
    };

    public static Action<KitRecipe> Cradle() => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        foreach (float x in new[] { -0.5f, 0.5f })
        {
            SaltParts.Bar(k, Palm, new Vector3(x, 0f, 0.08f), new Vector3(x, 1f, 0.32f), 0.05f);
            SaltParts.Bar(k, Palm, new Vector3(x, 0f, 0.56f), new Vector3(x, 1f, 0.32f), 0.05f);
        }
        SaltParts.Bar(k, Palm, new Vector3(-0.56f, 0.98f, 0.32f), new Vector3(0.56f, 0.98f, 0.32f), 0.05f);
        foreach (float x in new[] { -0.36f, 0.36f }) SaltParts.Bar(k, CityLooks.Rope, new Vector3(x, 0.98f, 0.32f), new Vector3(x * 0.95f, 0.5f, 0.32f), 0.02f);
        k.Add(SolidShape.Smooth, CityLooks.Plait, new Vector3(0f, 0.42f, 0.32f), new Vector3(0.36f, 0.82f, 0.26f), Quaternion.Euler(0f, 0f, 90f));
        Box(k, Pink, -0.3f, 0.5f, 0.2f, 0.22f, 0.57f, 0.44f);
    };

    public static Action<KitRecipe> Cushions(string a, string b, bool rug = true) => k =>
    {
        k.Begin(KitPart.Panel, Bush);
        if (rug)
        {
            Box(k, Bush, -1f, 0f, 0.02f, 1f, 0.02f, 0.98f);
            foreach (float z in new[] { 0.12f, 0.84f }) Box(k, Rose, -1f, 0.018f, z, 1f, 0.026f, z + 0.05f);
        }
        foreach (float x in new[] { -0.5f, 0.5f })
        {
            k.Add(SolidShape.Smooth, x < 0f ? a : b, new Vector3(x, 0.09f, 0.55f), new Vector3(0.66f, 0.13f, 0.58f), Id);
            k.Add(SolidShape.Smooth, x < 0f ? b : a, new Vector3(x * 0.96f, 0.3f, 0.16f), new Vector3(0.36f, 0.56f, 0.15f), Quaternion.Euler(-14f, 0f, 90f));
        }
        k.Rest(new Vector3(0f, 0.15f, 0.55f), 0f, RestPose.Floor, 2);
    };

    public static Action<KitRecipe> Tray(string bowl, int seed) => k =>
    {
        k.Begin(KitPart.Tub, Palm);
        foreach (float s in new[] { -1f, 1f }) SaltParts.Bar(k, Palm, new Vector3(-0.3f * s, 0f, 0.27f), new Vector3(0.3f * s, 0.27f, 0.72f), 0.04f);
        foreach (float s in new[] { -1f, 1f }) SaltParts.Bar(k, Palm, new Vector3(-0.3f * s, 0f, 0.72f), new Vector3(0.3f * s, 0.27f, 0.27f), 0.04f);
        k.Add(SolidShape.Smooth, CityLooks.Plait, new Vector3(0f, 0.29f, 0.5f), new Vector3(0.94f, 0.035f, 0.94f), Id);
        k.Add(SolidShape.Smooth, Palm, new Vector3(0f, 0.285f, 0.5f), new Vector3(1f, 0.05f, 1f), Id);
        k.Add(SolidShape.Smooth, bowl, new Vector3(0.04f, 0.345f, 0.5f), new Vector3(0.36f, 0.07f, 0.36f), Id);
        k.Add(SolidShape.Dome, CityLooks.Saffron, new Vector3(0.04f, 0.4f, 0.5f), new Vector3(0.3f, 0.05f, 0.3f), Id);
        for (int i = 0; i < 4; i++)
        {
            float a = 1.57f * i + 0.6f + U(seed, i, 8301);
            k.Add(SolidShape.Round, i % 2 == 0 ? Pillar : Glass, new Vector3(0.36f * Mathf.Cos(a), 0.35f, 0.5f + 0.36f * Mathf.Sin(a)), new Vector3(0.09f, i % 2 == 0 ? 0.05f : 0.11f, 0.09f), Id);
        }
        k.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(-0.22f, 0.34f, 0.72f), new Vector3(0.24f, 0.07f, 0.24f), Id);
    };

    public static Action<KitRecipe> Oven(int seed) => k =>
    {
        k.Begin(KitPart.Tub, Old);
        Box(k, Block, -0.62f, 0f, 0.02f, 0.62f, 0.26f, 1.05f);
        var g = new Grown(k) { shown = GrownShown.Whole };
        float[] y = { 0.26f, 0.45f, 0.9f, 1.25f, 1.4f }, w = { 0.44f, 0.48f, 0.42f, 0.28f, 0.25f };
        g.Sheet(14, 4, (i, j) => new Vector3(Mathf.Cos(0.44879895f * i) * w[j], y[j], 0.52f + Mathf.Sin(0.44879895f * i) * w[j]), (i, j) => j == 3 ? CityLooks.Soot : i % 5 == 2 ? Old : Rose, true);
        k.Add(SolidShape.Smooth, CityLooks.Opening, new Vector3(0f, 1.395f, 0.52f), new Vector3(0.46f, 0.02f, 0.46f), Id);
        Box(k, CityLooks.Opening, -0.15f, 0.27f, 0.95f, 0.15f, 0.55f, 1.0f);
        k.Add(SolidShape.Dome, CityLooks.Ember, new Vector3(0f, 0.32f, 1f), new Vector3(0.24f, 0.09f, 0.1f), Id);
        k.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, new Vector3(0f, 0.42f, 1.14f), new Vector3(0.2f, 0.2f, 0.2f), Id);
        Box(k, Palm, 0.4f, 0.26f, 0.66f, 0.6f, 0.3f, 1.02f);
        for (int i = 0; i < 3; i++) k.Add(SolidShape.Dome, CityLooks.OchreBoard, new Vector3(0.5f, 0.32f + 0.05f * i, 0.84f), new Vector3(0.25f, 0.05f, 0.25f), Id);
        for (int i = 0; i < 5; i++) SaltParts.Bar(k, Grey, new Vector3(-0.56f + 0.05f * i, 0.29f, 0.62f), new Vector3(-0.55f + 0.045f * i, 0.31f, 1.03f), 0.045f);
    };

    public static Action<KitRecipe> Crocks(int n, int seed) => k =>
    {
        k.Begin(KitPart.Tub, Pillar);
        for (int i = 0; i < n; i++)
        {
            float x = (i - (n - 1) * 0.5f) * 0.5f, high = 0.62f + 0.25f * U(seed, i, 8303), wide = 0.42f + 0.05f * U(seed, i, 8305);
            k.Add(SolidShape.Smooth, i % 3 == 1 ? Old : Pillar, new Vector3(x, high * 0.5f, 0.26f), new Vector3(wide, high, wide), Id);
            k.Add(SolidShape.Cone, Pillar, new Vector3(x, high + 0.07f, 0.26f), new Vector3(wide * 0.96f, 0.15f, wide * 0.96f), Id);
        }
    };

    public static Action<KitRecipe> WaterJar(int seed) => k =>
    {
        k.Begin(KitPart.Post, Palm);
        foreach (float x in new[] { -0.24f, 0.24f })
            foreach (float z in new[] { 0.06f, 0.5f }) SaltParts.Bar(k, Palm, new Vector3(x, 0f, z), new Vector3(x, 0.42f, z), 0.05f);
        Box(k, Palm, -0.29f, 0.36f, 0.02f, 0.29f, 0.4f, 0.54f);
        SaltParts.Jar(k, new Vector3(0f, 0.4f, 0.28f), 0.56f, 0.72f, Rose, 12, SaltParts.Blue, true);
        k.Add(SolidShape.Round, Glass, new Vector3(0.2f, 0.46f, 0.46f), new Vector3(0.09f, 0.12f, 0.09f), Id);
        k.Add(SolidShape.Round, Pillar, new Vector3(0f, 0.05f, 0.28f), new Vector3(0.3f, 0.1f, 0.3f), Id);
    };

    public static Action<KitRecipe> Shelf(int seed, params string[] goods) => k =>
    {
        k.Begin(KitPart.Plank, Palm);
        for (int row = 0; row < 2; row++)
        {
            float y = row * 0.42f;
            Box(k, Palm, -0.6f, y, 0f, 0.6f, y + 0.035f, 0.24f);
            foreach (float x in new[] { -0.46f, 0.46f }) SaltParts.Bar(k, Grey, new Vector3(x, y - 0.18f, 0.02f), new Vector3(x, y, 0.2f), 0.035f);
            for (int i = 0; i < 5; i++)
            {
                if (U(seed, row * 7 + i, 8307) < 0.18f) continue;
                float x = -0.46f + 0.23f * i, high = 0.09f + 0.17f * U(seed, row * 7 + i, 8309), wide = 0.09f + 0.07f * U(seed, row * 7 + i, 8311);
                k.Add(i % 3 == 0 ? SolidShape.Smooth : SolidShape.Round, goods[(row * 2 + i) % goods.Length], new Vector3(x, y + 0.035f + high * 0.5f, 0.12f), new Vector3(wide, high, wide), Id);
            }
        }
    };

    public static Action<KitRecipe> Hanging(string ground, string mark, int seed, float wide = 1.1f, float high = 1.3f) => k =>
    {
        k.Begin(KitPart.Panel, ground);
        SaltParts.Bar(k, Palm, new Vector3(-wide * 0.56f, 0f, 0.05f), new Vector3(wide * 0.56f, 0f, 0.05f), 0.045f);
        Box(k, ground, -wide * 0.5f, -high, 0.02f, wide * 0.5f, 0f, 0.035f);
        int kind = (int)(U(seed, 1, 8313) * 3.99f);
        for (int i = 0; i < 4; i++)
        {
            float y = -high * (0.14f + 0.24f * i);
            if (kind == 0) Box(k, mark, -wide * 0.5f, y - 0.04f, 0.034f, wide * 0.5f, y + 0.04f, 0.042f);
            else if (kind == 1)
                for (int j = 0; j < 3; j++) k.Add(SolidShape.Box, mark, new Vector3((j - 1) * wide * 0.3f, y, 0.036f), new Vector3(0.14f, 0.14f, 0.012f), Quaternion.Euler(0f, 0f, 45f));
            else if (kind == 2) Box(k, mark, -wide * (0.42f - 0.1f * i), y - 0.05f, 0.034f, wide * (0.42f - 0.1f * i), y + 0.05f, 0.042f);
            else k.Add(SolidShape.Prism, mark, new Vector3(0f, y, 0.036f), new Vector3(wide * (0.3f + 0.16f * i), 0.16f, 0.012f), Id);
        }
    };

    public static Action<KitRecipe> Clothes(int seed, params string[] cloths) => k =>
    {
        k.Begin(KitPart.Beam, Palm);
        SaltParts.Bar(k, Palm, new Vector3(-0.55f, 0f, 0.06f), new Vector3(0.55f, 0f, 0.06f), 0.05f);
        for (int i = 0; i < 4; i++)
        {
            float x = -0.4f + 0.27f * i, high = 0.7f + 0.4f * U(seed, i, 8315);
            if (i == 3)
            {
                k.Add(SolidShape.Cone, Frond, new Vector3(x, -0.12f, 0.1f), new Vector3(0.46f, 0.14f, 0.46f), Quaternion.Euler(80f, 0f, 0f));
                continue;
            }
            Box(k, cloths[i % cloths.Length], x - 0.11f, -high, 0.04f, x + 0.11f, 0.02f, 0.1f);
            Box(k, cloths[i % cloths.Length], x - 0.07f, -high - 0.02f, 0.07f, x + 0.03f, 0f, 0.13f);
        }
    };

    public static Action<KitRecipe> Chest(string look, string over) => k =>
    {
        k.Begin(KitPart.Tub, look);
        Box(k, look, -0.5f, 0.05f, 0.04f, 0.5f, 0.46f, 0.52f);
        Box(k, Grey, -0.53f, 0.46f, 0.02f, 0.53f, 0.52f, 0.55f);
        foreach (float x in new[] { -0.36f, 0.32f }) Box(k, CityLooks.Tarred, x, 0.04f, 0.515f, x + 0.05f, 0.525f, 0.545f);
        if (over != null) Box(k, over, -0.3f, 0.52f, 0.06f, 0.24f, 0.62f, 0.44f);
    };

    public static Action<KitRecipe> Rug(string ground, string edge, float wide, float deep) => k =>
    {
        k.Begin(KitPart.Panel, ground);
        Box(k, ground, -wide * 0.5f, 0f, 0f, wide * 0.5f, 0.014f, deep);
        foreach (float x in new[] { -wide * 0.5f + 0.1f, wide * 0.5f - 0.18f }) Box(k, edge, x, 0.013f, 0.1f, x + 0.08f, 0.019f, deep - 0.1f);
        foreach (float z in new[] { 0.1f, deep - 0.18f }) Box(k, edge, -wide * 0.5f + 0.1f, 0.013f, z, wide * 0.5f - 0.1f, 0.019f, z + 0.08f);
        for (int i = 0; i < 3; i++) k.Add(SolidShape.Box, edge, new Vector3((i - 1) * wide * 0.24f, 0.015f, deep * 0.5f), new Vector3(0.24f, 0.01f, 0.24f), Quaternion.Euler(0f, 45f, 0f));
    };

    public static Action<KitRecipe> Bench(float wide, string goods, int seed) => k =>
    {
        k.Begin(KitPart.Plank, Palm);
        foreach (float x in new[] { -wide * 0.42f, wide * 0.42f }) Box(k, Block, x - 0.1f, 0f, 0.1f, x + 0.1f, 0.74f, 0.52f);
        Box(k, Palm, -wide * 0.5f, 0.74f, 0.02f, wide * 0.5f, 0.8f, 0.62f);
        for (int i = 0; i < Mathf.RoundToInt(wide * 3f); i++)
        {
            float x = -wide * 0.42f + 0.32f * i, high = 0.06f + 0.16f * U(seed, i, 8317);
            if (x > wide * 0.42f) break;
            k.Add(i % 2 == 0 ? SolidShape.Round : SolidShape.Box, U(seed, i, 8319) < 0.6f ? goods : Grey, new Vector3(x, 0.8f + high * 0.5f, 0.2f + 0.24f * U(seed, i, 8321)), new Vector3(0.12f + 0.08f * U(seed, i, 8323), high, 0.12f), Quaternion.Euler(0f, 50f * U(seed, i, 8325), 0f));
        }
    };

    public static Action<KitRecipe> Trade(string trade, int seed) => SaltTradeThings.Trade(trade, seed);
}
