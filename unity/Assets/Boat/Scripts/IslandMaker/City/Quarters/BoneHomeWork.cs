using System;
using UnityEngine;
using static BoneHomeThings;

// What a home of the bone town works at, a corner a trade.
public static class BoneHomeWork
{
    public static void Work(KitRecipe p, string what, int seed)
    {
        switch (what)
        {
            case "nets":
                NetsWork(p, seed);
                break;
            case "harpoons":
                HarpoonsWork(p);
                break;
            case "loom":
                LoomWork(p, seed);
                break;
            case "ribs":
                for (int i = 0; i < 5; i++) BoneSkin.Rib(p, new[] { new Vector3(-0.6f + 0.2f * i, 0f, 0.5f), new Vector3(-0.56f + 0.2f * i, 0.9f, 0.18f), new Vector3(-0.5f + 0.2f * i, 1.7f, 0.2f) }, 0.07f, 0.035f, seed + i, null, 0f, 6, 5, false, false);
                BoneSkin.Rod(p, BoneSkin.Grey, new Vector3(0.45f, 0.1f, 0.25f), new Vector3(0.85f, 0.14f, 1.1f), 0.09f);
                break;
            case "lamps":
                LampsWork(p, seed);
                break;
            case "combs":
                CombsWork(p, seed);
                break;
            case "tallies":
                TalliesWork(p, seed);
                break;
            case "chart":
                ChartWork(p, seed);
                break;
            case "sail":
                SailWork(p, seed);
                break;
            case "ropes":
                RopesWork(p, seed);
                break;
            case "casks":
                for (int i = 0; i < 5; i++) BoneSkin.Drum(p, new Vector3(-0.45f + 0.46f * (i % 3), i < 3 ? 0f : 0.52f, 0.32f + 0.05f * i), 0.46f, 0.52f, seed + i, i == 3 ? BoneSkin.Honey : null, false, 1.08f);
                break;
            case "dye pots":
                DyePotsWork(p, seed);
                break;
            case "crab pots":
                for (int i = 0; i < 3; i++) Creel(p, new Vector3(-0.35f + 0.62f * (i % 2) + 0.2f * (i / 2), 0.42f * (i / 2), 0.4f), seed + i);
                break;
            case "hides":
                HidesWork(p, seed);
                break;
            case "boat":
                BoatWork(p, seed);
                break;
            case "drums":
                for (int i = 0; i < 3; i++) DrumOf(p, new Vector3(-0.45f + 0.48f * i, 0f, 0.36f + 0.12f * (i % 2)), 0.44f + 0.06f * (i % 2), 0.4f + 0.12f * i, seed + i);
                break;
            case "herbs":
                HerbsWork(p, seed);
                break;
            case "teeth":
                TeethWork(p, seed);
                break;
            case "cradle":
                CradleWork(p, seed);
                break;
            case "masks":
                for (int i = 0; i < 4; i++) Mask(p, new Vector3(-0.5f + 0.34f * i, 1.3f + 0.22f * (i % 2), 0.12f), seed + i);
                DrumOf(p, new Vector3(0f, 0f, 0.45f), 0.6f, 0.5f, seed);
                break;
            case "loaves":
                LoavesWork(p, seed);
                break;
            case "scales":
                ScalesWork(p, seed);
                break;
            case "fish":
                FishWork(p, seed);
                break;
            default: throw new ArgumentException($"the bone homes know no {what}");
        }
    }

    static void NetsWork(KitRecipe p, int seed)
    {
        Mound(p, CityLooks.Net, new Vector3(0f, 0f, 0.4f), new Vector3(1.1f, 0.42f, 0.7f), seed, 0.8f);
        for (int i = 0; i < 10; i++) BoneParts.Cord(p, new Vector3(0.5f * Mathf.Cos(i * 1.9f), 0.12f, 0.4f + 0.3f * Mathf.Sin(i * 1.9f)), new Vector3(0.4f * Mathf.Cos(i * 1.9f + 2.2f), 0.36f, 0.4f + 0.24f * Mathf.Sin(i * 1.9f + 2.2f)), 0.025f);
        Stool(p, new Vector3(0.75f, 0f, 0.5f), seed);
    }

    static void HarpoonsWork(KitRecipe p)
    {
        for (int i = 0; i < 5; i++)
        {
            BoneSkin.Rod(p, CityLooks.OldLog, new Vector3(-0.5f + 0.22f * i, 0f, 0.42f), new Vector3(-0.46f + 0.22f * i, 1.72f + 0.06f * (i % 2), 0.12f), 0.024f);
            p.near.Add(new KitSolid(SolidShape.Pyramid, BoneSkin.Ivory, p.parts.Count - 1, new Vector3(-0.46f + 0.22f * i, 1.84f + 0.06f * (i % 2), 0.1f), new Vector3(0.09f, 0.26f, 0.03f), Quaternion.identity, 6));
        }
        BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.62f, 1.2f, 0.18f), new Vector3(0.6f, 1.22f, 0.18f), 0.04f);
    }

    static void LoomWork(KitRecipe p, int seed)
    {
        foreach (float x in new[] { -0.62f, 0.62f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0f, 0.42f), new Vector3(x * 0.94f, 1.75f, 0.14f), 0.05f);
        BoneSkin.Rod(p, BoneSkin.Honey, new Vector3(-0.7f, 1.66f, 0.15f), new Vector3(0.7f, 1.66f, 0.15f), 0.05f);
        for (int i = 0; i < 15; i++) BoneParts.Slab(p, CityLooks.Linen, new Vector3(-0.49f + 0.07f * i, 1.05f, 0.26f), new Vector3(0.012f, 1.2f, 0.01f), Quaternion.Euler(-9f, 0f, 0f));
        string[] bands = { Red, Pale, CityLooks.Woad, Pale, Red, Dark };
        for (int i = 0; i < 6; i++) BoneParts.Slab(p, bands[i], new Vector3(0f, 1.57f - 0.12f * i, 0.17f + 0.019f * i), new Vector3(1.05f, 0.125f, 0.02f), Quaternion.Euler(-9f, 0f, 0f));
        for (int i = 0; i < 8; i++) BoneSkin.Drum(p, new Vector3(-0.46f + 0.13f * i, 0.34f, 0.38f), 0.1f, 0.09f, seed + i);
        Stool(p, new Vector3(0f, 0f, 0.92f), seed, Tan);
    }

    static void LampsWork(KitRecipe p, int seed)
    {
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.28f), new Vector3(1.3f, 0.06f, 0.5f), Quaternion.identity);
        foreach (float x in new[] { -0.5f, 0.5f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.28f), 0.36f, 0.7f, seed);
        for (int i = 0; i < 4; i++) BoneSkin.Lamp(p, new Vector3(-0.48f + 0.32f * i, 0.89f, 0.26f + 0.06f * (i % 2)), 0f, seed + i, 0.8f, false, i == 1 ? 0.5f : 0.12f);
    }

    static void CombsWork(KitRecipe p, int seed)
    {
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.34f), new Vector3(1.3f, 0.07f, 0.55f), Quaternion.identity);
        foreach (float x in new[] { -0.5f, 0.5f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.34f), 0.36f, 0.7f, seed);
        for (int i = 0; i < 6; i++) BoneParts.Slab(p, i % 2 == 0 ? BoneParts.Baleen : BoneSkin.Ivory, new Vector3(-0.5f + 0.2f * i, 0.78f, 0.34f), new Vector3(0.13f, 0.03f, 0.3f), Quaternion.Euler(0f, 30f * KitNoise.Hash(seed, i, 8951), 0f));
        for (int i = 0; i < 6; i++) BoneParts.Slab(p, BoneParts.Baleen, new Vector3(-0.62f + 0.05f * i, 0.85f, 0.05f), new Vector3(0.025f, 1.7f + 0.1f * (i % 3), 0.2f), Quaternion.Euler(0f, 0f, -4f - 2f * i));
        Stool(p, new Vector3(0.15f, 0f, 0.92f), seed);
    }

    static void TalliesWork(KitRecipe p, int seed)
    {
        for (int i = 0; i < 5; i++)
        {
            BoneParts.Slab(p, BoneSkin.Ivory, new Vector3(-0.56f + 0.28f * i, 0.85f, 0.12f + 0.02f * i), new Vector3(0.22f, 1.7f - 0.12f * (i % 2), 0.05f), Quaternion.Euler(-5f, 0f, 2f * KitNoise.Hash(seed, i, 8953)));
            for (int k = 0; k < 12; k++) BoneParts.Slab(p, k % 5 == 4 ? Red : CityLooks.Soot, new Vector3(-0.56f + 0.28f * i, 0.35f + 0.09f * k, 0.12f + 0.03f - 0.0f + 0.02f * i + 0.008f - (0.85f - 0.35f - 0.09f * k) * -0.087f), new Vector3(k % 5 == 4 ? 0.17f : 0.1f, 0.014f, 0.012f), Quaternion.identity);
        }
        Stool(p, new Vector3(0.1f, 0f, 0.8f), seed, Red);
    }

    static void ChartWork(KitRecipe p, int seed)
    {
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.7f, 0.42f), new Vector3(1.35f, 0.06f, 0.72f), Quaternion.Euler(8f, 0f, 0f));
        foreach (float x in new[] { -0.5f, 0.5f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.42f), 0.38f, 0.66f, seed);
        BoneParts.Slab(p, Pale, new Vector3(0f, 0.745f, 0.42f), new Vector3(1.15f, 0.015f, 0.6f), Quaternion.Euler(8f, 3f, 0f));
        for (int i = 0; i < 6; i++) BoneParts.Slab(p, i == 2 ? Red : Dark, new Vector3(-0.42f + 0.17f * i, 0.765f - 0.02f * KitNoise.Hash(seed, i, 8955), 0.42f + 0.16f * KitNoise.Hash(seed, i, 8957)), new Vector3(0.12f, 0.012f, 0.05f), Quaternion.Euler(8f, 50f * i, 0f));
        Stool(p, new Vector3(0f, 0f, 1.0f), seed, Tan);
    }

    static void SailWork(KitRecipe p, int seed)
    {
        Mound(p, Pale, new Vector3(0f, 0f, 0.45f), new Vector3(1.35f, 0.5f, 0.85f), seed, 0.6f);
        Mound(p, Red, new Vector3(-0.3f, 0.3f, 0.5f), new Vector3(0.6f, 0.26f, 0.5f), seed + 1, 0.6f);
        Stool(p, new Vector3(0.7f, 0f, 0.8f), seed);
    }

    static void RopesWork(KitRecipe p, int seed)
    {
        for (int i = 0; i < 5; i++) Coil(p, new Vector3(-0.4f + 0.42f * (i % 3), 0.02f + 0.16f * (i / 3), 0.35f + 0.1f * (i % 2)), 0.25f, seed + i);
        for (int i = 0; i < 4; i++) BoneParts.Cord(p, new Vector3(-0.45f + 0.2f * i, 1.7f, 0.12f), new Vector3(-0.4f + 0.2f * i, 0.75f, 0.14f), 0.05f);
        BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.6f, 1.7f, 0.12f), new Vector3(0.55f, 1.7f, 0.12f), 0.035f);
    }

    static void DyePotsWork(KitRecipe p, int seed)
    {
        string[] dyes = { Red, CityLooks.Woad, OldRed, CityLooks.LeafDeep };
        for (int i = 0; i < 4; i++)
        {
            var at = new Vector3(-0.5f + 0.36f * i, 0f, 0.3f + 0.2f * (i % 2));
            BoneSkin.Drum(p, at, 0.38f, 0.42f + 0.1f * (i % 2), seed + i, null, false, 1.05f);
            p.near.Add(new KitSolid(SolidShape.Smooth, dyes[i], p.parts.Count - 1, at + Vector3.up * (0.43f + 0.1f * (i % 2)), new Vector3(0.28f, 0.02f, 0.28f), Quaternion.identity, 20));
        }
    }

    static void HidesWork(KitRecipe p, int seed)
    {
        foreach (float x in new[] { -0.6f, 0.6f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0f, 0.35f), new Vector3(x, 1.7f, 0.15f), 0.045f);
        foreach (float y in new[] { 0.35f, 1.6f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.68f, y, 0.34f - 0.12f * y), new Vector3(0.68f, y, 0.34f - 0.12f * y), 0.035f);
        new Grown(p).Sheet(8, 4, (i, j) => new Vector3((i / 4f - 1f) * (0.44f + 0.05f * Mathf.Cos(j * 3f)), 0.48f + 0.26f * j, 0.29f - 0.032f * j), (_, _) => Tan, false, true);
        Mound(p, Dark, new Vector3(0.3f, 0f, 0.8f), new Vector3(0.6f, 0.2f, 0.45f), seed);
    }

    static void BoatWork(KitRecipe p, int seed)
    {
        BoneSkin.Rib(p, new[] { new Vector3(-0.8f, 0.72f, 0.4f), new Vector3(-0.4f, 0.4f, 0.4f), new Vector3(0.4f, 0.4f, 0.4f), new Vector3(0.8f, 0.76f, 0.4f) }, 0.05f, 0.04f, seed, BoneSkin.Honey, 0f, 5, 8, false, false);
        for (int i = 0; i < 6; i++) BoneSkin.Rib(p, new[] { new Vector3(-0.5f + 0.2f * i, 0.78f, 0.16f), new Vector3(-0.5f + 0.2f * i, 0.42f, 0.4f), new Vector3(-0.5f + 0.2f * i, 0.78f, 0.64f) }, 0.03f, 0.03f, seed + i, null, 0f, 4, 5, false, false);
        foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.4f), 0.34f, 0.36f, seed);
    }

    static void HerbsWork(KitRecipe p, int seed)
    {
        Hanging(p, new Vector3(-0.65f, 1.75f, 0.2f), new Vector3(0.65f, 1.78f, 0.2f), 7, (at, i) => Bunch(p, at, seed + i));
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.7f, 0.3f), new Vector3(1.2f, 0.06f, 0.48f), Quaternion.identity);
        foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.3f), 0.34f, 0.68f, seed);
        for (int i = 0; i < 5; i++) BoneSkin.Drum(p, new Vector3(-0.45f + 0.22f * i, 0.73f, 0.3f), 0.15f, 0.12f + 0.08f * U(seed, i, 8959), seed + i, i % 2 == 0 ? BoneSkin.Honey : CityLooks.Soot);
    }

    static void TeethWork(KitRecipe p, int seed)
    {
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.36f), new Vector3(1.25f, 0.07f, 0.6f), Quaternion.identity);
        foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.36f), 0.36f, 0.7f, seed);
        for (int i = 0; i < 5; i++) BoneSkin.Rib(p, new[] { new Vector3(-0.45f + 0.2f * i, 0.77f, 0.24f), new Vector3(-0.44f + 0.2f * i, 0.88f, 0.34f), new Vector3(-0.4f + 0.2f * i, 1.06f, 0.33f) }, 0.05f, 0.01f, seed + i, i == 2 ? Red : BoneSkin.Ivory, 0f, 5, 4, false, false);
        BoneSkin.Lamp(p, new Vector3(0.5f, 0.88f, 0.4f), 0f, seed, 0.8f, false, 0.3f);
        Stool(p, new Vector3(-0.1f, 0f, 0.95f), seed, Dark);
    }

    static void CradleWork(KitRecipe p, int seed)
    {
        foreach (float x in new[] { -0.3f, 0.3f }) BoneSkin.Rib(p, new[] { new Vector3(x, 0.55f, 0.16f), new Vector3(x, 0.08f, 0.24f), new Vector3(x, 0.02f, 0.42f), new Vector3(x, 0.08f, 0.6f), new Vector3(x, 0.55f, 0.68f) }, 0.045f, 0.04f, seed, BoneSkin.Honey, 0f, 5, 8, false, false);
        Mound(p, BoneParts.Rye, new Vector3(0f, 0.12f, 0.42f), new Vector3(0.8f, 0.22f, 0.44f), seed, 0.5f);
        Mound(p, Red, new Vector3(0.12f, 0.26f, 0.42f), new Vector3(0.5f, 0.16f, 0.4f), seed + 1, 0.5f);
        Hanging(p, new Vector3(-0.4f, 1.45f, 0.42f), new Vector3(0.4f, 1.45f, 0.42f), 4, (at, i) => { BoneParts.Cord(p, at, at - Vector3.up * (0.2f + 0.08f * (i % 2)), 0.01f); Whale(p, at - Vector3.up * (0.26f + 0.08f * (i % 2)), 0.16f, 40f * i); });
        foreach (float x in new[] { -0.4f, 0.4f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0f, 0.12f), new Vector3(x, 1.46f, 0.42f), 0.03f);
        Stool(p, new Vector3(0.85f, 0f, 0.6f), seed, Tan);
    }

    static void LoavesWork(KitRecipe p, int seed)
    {
        BoneParts.Slab(p, BoneSkin.Grey, new Vector3(-0.25f, 0.4f, 0.4f), new Vector3(0.9f, 0.8f, 0.75f), Quaternion.identity);
        Mound(p, BoneSkin.Grey, new Vector3(-0.25f, 0.78f, 0.4f), new Vector3(0.95f, 0.5f, 0.8f), seed, 0.8f);
        Flame(p, new Vector3(-0.25f, 0.5f, 0.74f), 0.22f, seed);
        for (int i = 0; i < 6; i++) Mound(p, CityLooks.OchreBoard, new Vector3(0.48f + 0.2f * (i % 2), 0.62f + 0.12f * (i / 4), 0.2f + 0.2f * (i % 4)), new Vector3(0.2f, 0.12f, 0.17f), seed + i, 0.8f);
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0.55f, 0.58f, 0.45f), new Vector3(0.55f, 0.06f, 0.95f), Quaternion.identity);
        BoneSkin.Drum(p, new Vector3(0.55f, 0f, 0.45f), 0.4f, 0.56f, seed);
    }

    static void ScalesWork(KitRecipe p, int seed)
    {
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.72f, 0.34f), new Vector3(1.2f, 0.07f, 0.56f), Quaternion.identity);
        foreach (float x in new[] { -0.45f, 0.45f }) BoneSkin.Drum(p, new Vector3(x, 0f, 0.34f), 0.36f, 0.7f, seed);
        BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(0f, 0.75f, 0.34f), new Vector3(0f, 1.35f, 0.34f), 0.03f);
        BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.36f, 1.36f, 0.34f), new Vector3(0.36f, 1.28f, 0.34f), 0.022f);
        foreach (float s in new[] { -1f, 1f })
        {
            BoneParts.Cord(p, new Vector3(s * 0.35f, 1.32f - 0.04f * s, 0.34f), new Vector3(s * 0.35f, 0.98f - 0.04f * s, 0.34f), 0.012f);
            BoneSkin.Drum(p, new Vector3(s * 0.35f, 0.94f - 0.04f * s, 0.34f), 0.24f, 0.05f, seed);
        }
    }

    static void FishWork(KitRecipe p, int seed)
    {
        foreach (float z in new[] { 0.2f, 0.55f }) Hanging(p, new Vector3(-0.62f, 1.7f, z), new Vector3(0.62f, 1.72f, z), 5, (at, i) => BoneSkin.Fish(p, at, 0.5f + 0.12f * U(seed, i, 8961), 0f, seed + i));
        BoneSkin.Drum(p, new Vector3(-0.3f, 0f, 0.4f), 0.52f, 0.56f, seed, null, false, 1.06f);
        BoneSkin.Drum(p, new Vector3(0.32f, 0f, 0.35f), 0.44f, 0.4f, seed + 1, null, false, 1.06f);
    }

    static void Creel(KitRecipe p, Vector3 at, int seed)
    {
        for (int i = 0; i < 4; i++)
        {
            float x = -0.24f + 0.16f * i;
            BoneSkin.Rib(p, new[] { at + new Vector3(x, 0f, -0.2f), at + new Vector3(x, 0.36f, -0.12f), at + new Vector3(x, 0.36f, 0.12f), at + new Vector3(x, 0f, 0.2f) }, 0.016f, 0.016f, seed, CityLooks.OldLog, 0f, 4, 5, false, false);
        }
        for (int i = 0; i < 6; i++)
        {
            float a = Mathf.PI * i / 5f;
            BoneParts.Cord(p, at + new Vector3(-0.26f, 0.36f * Mathf.Sin(a), -0.2f * Mathf.Cos(a)), at + new Vector3(0.26f, 0.36f * Mathf.Sin(a), -0.2f * Mathf.Cos(a)), 0.016f);
        }
    }
}
