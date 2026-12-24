using UnityEngine;
using static BoneCityParts;

// What stands before a house in the bone city: a rib fence, a vertebra yard wall, sea kale, beach rye in tufts and pots, the quay's kerb, a drying line, a midden and a kelp rack.
public static class BoneCityFronts
{
    public static void RibFence(KitRecipe r)
    {
        float high = Mathf.Lerp(1f, 1.4f, Seeded.Unit(r.seed, FrontGrowth)), z = r.depth * 0.5f;
        r.Begin(KitPart.Post, Rib);
        int n = Mathf.Max(2, Mathf.RoundToInt(r.frontage / FencePostsApart));
        for (int i = 0; i <= n; i++)
        {
            float u = Seeded.Unit(r.seed, FrontGrowth + 1 + i);
            if (i > 0 && i < n && u < 0.1f) continue;
            float x = Mathf.Lerp(0.1f, r.frontage - 0.1f, i / (float)n), h = high * Mathf.Lerp(0.85f, 1.1f, u);
            r.Add(SolidShape.Box, Rib, new Vector3(x, h * 0.5f, z), new Vector3(0.09f, h, 0.09f), Quaternion.Euler((u - 0.5f) * 8f, 0f, (u - 0.5f) * 10f));
        }
        KitParts.Beam(r, Rib, new Vector3(0.05f, high * 0.72f, z - 0.07f), new Vector3(r.frontage - 0.05f, high * 0.72f, z - 0.07f), 0.06f);
    }

    public const float WallBody = 0.65f, WallGap = 0.06f, WallSpineShare = 0.4f, FencePostsApart = 1.3f;

    public static void YardWall(KitRecipe r)
    {
        r.Begin(KitPart.Wall, Vertebra);
        int k = 0, courses = 2 + (Seeded.Unit(r.seed, FrontGrowth + 19) < 0.5f ? 1 : 0);
        float y = 0f, mid = r.depth * 0.5f;
        var spines = new System.Collections.Generic.List<Vector3>();
        for (int course = 0; course < courses; course++)
        {
            float x = 0.02f + (course % 2) * 0.16f, tallest = 0f;
            while (x < r.frontage - 0.2f)
            {
                float u = Seeded.Unit(r.seed, FrontGrowth + 20 + k++), dia = Mathf.Lerp(0.24f, 0.36f, u);
                if (course == courses - 1 && u < 0.12f) { x += dia + 0.03f; continue; }
                float body = dia * WallBody * Mathf.Lerp(0.85f, 1.15f, Seeded.Unit(r.seed, FrontGrowth + 400 + k));
                r.Bones = BoneForm.AlongZ;
                r.Add(SolidShape.Box, Vertebra, new Vector3(x + dia * 0.5f, y + dia * 0.5f, mid), new Vector3(dia, dia, body), Quaternion.Euler(0f, (u - 0.5f) * 16f, (u - 0.5f) * 20f));
                if (course == courses - 1 && Seeded.Unit(r.seed, FrontGrowth + 500 + k) < WallSpineShare) spines.Add(new Vector3(x + dia * 0.5f, y + dia, dia));
                x += dia + WallGap;
                tallest = Mathf.Max(tallest, dia);
            }
            y += tallest * 0.9f;
        }
        r.Bones = BoneForm.Plain;
        foreach (var sp in spines)
            r.Add(SolidShape.Pyramid, Vertebra, new Vector3(sp.x, sp.y + sp.z * 0.2f - 0.02f, mid), new Vector3(sp.z * 0.22f, sp.z * 0.45f, r.depth * 0.5f), Quaternion.Euler(0f, 0f, (sp.x * 37f % 1f - 0.5f) * 30f));
        r.Bones = BoneForm.Fitted;
    }

    public static void SeaKale(KitRecipe r)
    {
        r.Begin(KitPart.Panel, Kelp);
        int n = 5 + Mathf.FloorToInt(Seeded.Unit(r.seed, FrontGrowth + 160) * 4f);
        float high = Mathf.Lerp(0.35f, 0.55f, Seeded.Unit(r.seed, FrontGrowth + 161));
        var foot = new Vector3(r.frontage * 0.5f, 0f, r.depth * 0.5f);
        for (int i = 0; i < n; i++)
        {
            float a = (i + Seeded.Unit(r.seed, FrontGrowth + 170 + i) * 0.6f) * 360f / n, lean = Mathf.Lerp(35f, 60f, Seeded.Unit(r.seed, FrontGrowth + 190 + i));
            float leaf = Mathf.Lerp(0.28f, 0.42f, Seeded.Unit(r.seed, FrontGrowth + 210 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(lean, 0f, 0f);
            r.Add(SolidShape.Box, Kelp, foot + turn * new Vector3(0f, leaf * 0.5f, 0f), new Vector3(leaf * 0.7f, leaf, 0.02f), turn);
        }
        r.Add(SolidShape.Box, Kelp, foot + new Vector3(0f, high * 0.5f, 0f), new Vector3(0.12f, high, 0.12f), Quaternion.identity);
    }

    public static void RyeTuft(KitRecipe r) => RyeBlades(r, 0f, Mathf.Lerp(0.4f, 0.9f, Seeded.Unit(r.seed, FrontGrowth + 90)));

    static void RyeBlades(KitRecipe r, float y, float high)
    {
        r.Begin(KitPart.Panel, Rye);
        int n = 6 + Mathf.FloorToInt(Seeded.Unit(r.seed, FrontGrowth + 91) * 5f);
        for (int i = 0; i < n; i++)
        {
            float a = Seeded.Unit(r.seed, FrontGrowth + 100 + i) * 360f, lean = Seeded.Unit(r.seed, FrontGrowth + 120 + i), h = high * Mathf.Lerp(0.6f, 1f, Seeded.Unit(r.seed, FrontGrowth + 140 + i));
            var turn = Quaternion.Euler(0f, a, 0f) * Quaternion.Euler(10f + lean * 22f, 0f, 0f);
            var foot = new Vector3(r.frontage * 0.5f, y, r.depth * 0.5f) + Quaternion.Euler(0f, a, 0f) * new Vector3(0f, 0f, lean * 0.12f);
            r.Add(SolidShape.Pyramid, Rye, foot + turn * new Vector3(0f, h * 0.5f, 0f), new Vector3(0.05f, h, 0.03f), turn);
        }
    }

    public static void RyePot(KitRecipe r)
    {
        r.Begin(KitPart.Tub, Vertebra);
        r.Bones = BoneForm.AlongY;
        r.Add(SolidShape.Box, Vertebra, new Vector3(r.frontage * 0.5f, 0.2f, r.depth * 0.5f), new Vector3(0.45f, 0.4f, 0.45f), Quaternion.identity);
        r.Bones = BoneForm.Fitted;
        RyeBlades(r, 0.38f, Mathf.Lerp(0.35f, 0.6f, Seeded.Unit(r.seed, FrontGrowth + 92)));
    }

    public static void QuayKerb(KitRecipe r)
    {
        r.Begin(KitPart.Wall, Vertebra);
        r.Bones = BoneForm.AlongX;
        float x = 0.05f;
        int k = 0;
        while (x < r.frontage - 0.25f)
        {
            float u = Seeded.Unit(r.seed, FrontGrowth + 80 + k++), len = Mathf.Lerp(0.4f, 0.6f, u), dia = Mathf.Lerp(0.3f, 0.4f, u);
            len = Mathf.Min(len, r.frontage - x);
            if (u >= 0.06f) r.Add(SolidShape.Box, Vertebra, new Vector3(x + len * 0.5f, dia * 0.5f, r.depth * 0.5f), new Vector3(len, dia, Mathf.Min(r.depth, dia)), Quaternion.Euler(0f, (u - 0.5f) * 12f, 0f));
            x += len + 0.05f;
        }
        r.Bones = BoneForm.Fitted;
    }

    public static void DryingLine(KitRecipe r)
    {
        float z = r.depth * 0.5f, high = 1.85f;
        r.Begin(KitPart.Post, Rib);
        foreach (float x in new[] { 0.15f, r.frontage - 0.15f })
            r.Add(SolidShape.Box, Rib, new Vector3(x, high * 0.5f + 0.05f, z), new Vector3(0.1f, high + 0.1f, 0.1f), Quaternion.identity);
        KitParts.Beam(r, Rib, new Vector3(0.1f, high, z), new Vector3(r.frontage - 0.1f, high, z), 0.06f);
        int fish = Mathf.FloorToInt((r.frontage - 0.6f) / LandingFishApart * Mathf.Lerp(0.5f, 1f, Seeded.Unit(r.seed, FrontGrowth + 60)));
        HungCatch(r, 0.3f, r.frontage - 0.3f, high, z, fish);
    }

    public static void Midden(KitRecipe r)
    {
        float u = Seeded.Unit(r.seed, FrontGrowth + 70), high = Mathf.Lerp(0.5f, 0.85f, u);
        r.Begin(KitPart.Footing, Shingle);
        r.Add(SolidShape.Dome, Shingle, new Vector3(r.frontage * 0.5f, high * 0.5f, r.depth * 0.5f), new Vector3(r.frontage - 0.2f, high, r.depth - 0.2f), Quaternion.Euler(0f, u * 40f, 0f));
        r.Begin(KitPart.Beam, Rib);
        r.Add(SolidShape.Box, Rib, new Vector3(r.frontage * 0.45f, high * 0.8f, r.depth * 0.5f), new Vector3(r.frontage * 0.7f, 0.1f, 0.1f), Quaternion.Euler(0f, 25f + u * 60f, 12f));
        r.Begin(KitPart.Footing, Vertebra);
        r.Add(SolidShape.Box, Vertebra, new Vector3(r.frontage * 0.7f, high * 0.55f, r.depth * 0.35f), new Vector3(0.35f, 0.3f, 0.35f), Quaternion.Euler(70f, u * 90f, 0f));
    }

    public static void KelpRack(KitRecipe r)
    {
        float d = r.depth, high = 2.1f, rail = 1.7f, cz = d * 0.5f;
        for (float x = 0.3f; x < r.frontage; x += 2.6f)
            KitParts.Arch(r, Rib, Vertebra, 0.2f, d - 0.2f, x, 0.15f, 0f, 0.25f, high - 0.25f, 0.14f, alongX: false);
        KitParts.Beam(r, Rib, new Vector3(0.2f, high + 0.02f, cz), new Vector3(r.frontage - 0.2f, high + 0.02f, cz), 0.1f);
        float half = (d - 0.4f) * 0.5f, railOff = half * Mathf.Sqrt(1f - Mathf.Pow((rail - 0.25f) / (high - 0.25f), 2f));
        foreach (float s in new[] { -1f, 1f })
            KitParts.Beam(r, Rib, new Vector3(0.2f, rail, cz + s * railOff), new Vector3(r.frontage - 0.2f, rail, cz + s * railOff), 0.06f);
        r.Begin(KitPart.Panel, Kelp);
        int n = 0;
        foreach (float s in new[] { -1f, 1f })
            for (float x = 0.4f; x < r.frontage - 0.3f; x += RackFrond, n++)
            {
                float u = Seeded.Unit(r.seed, RackGrowth + n);
                if (u < 0.15f) continue;
                float hang = Mathf.Lerp(0.7f, 1.3f, u);
                r.Add(SolidShape.Box, Kelp, new Vector3(x, rail - hang * 0.5f, cz + s * (railOff + 0.04f)), new Vector3(0.3f, hang, 0.03f), Quaternion.Euler(0f, 0f, s * (u - 0.5f) * 10f));
            }
    }
}
