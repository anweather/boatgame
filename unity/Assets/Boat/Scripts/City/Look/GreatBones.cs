using System.Collections.Generic;
using UnityEngine;

// The skeletons a bone city lives in (#1794): each pair of ribs two great curved bones from the ground to the crest, where a vertebra joins them, thick at the foot and thin above, weathered by its age; and at the head the two jaw bones stood into a gate over the street. A kit recipe a pair, so it is drawn and met as any building is; its feet are solid.
public static class GreatBones
{
    public const string Name = "great ribs", Jaw = "great jaw";
    const int Bends = 12, Sides = 8, Vertebrae = 6, PlainEvery = 2, FarEvery = 4;
    const float Sunk = 1.2f, Thick = 1f, Tip = 0.42f, Between = 2.17f;

    public static int Lay(CityPlan plan, CityBlocks blocks, System.Func<Vector2, float> ground)
    {
        var kit = CityThemes.KitOf(plan.theme);
        if (kit?.greatRib == null) return 0;
        for (int k = 0; k < plan.bones.Count; k++)
        {
            var (at, way, half, high, jaw) = plan.bones[k];
            var across = new Vector2(way.y, -way.x);
            float left = ground(at - across * half), right = ground(at + across * half), low = Mathf.Min(left, right);
            var corner = at - across * half;
            var r = Made(kit, half, high, left - low, right - low, jaw, k);
            blocks.kits.Add(new CityBlocks.Laid(r, new Vector3(corner.x, low, corner.y), CityBlocks.Facing(-way), false));
            blocks.held[blocks.kits.Count - 1] = new List<(Vector3, Vector3, Quaternion)> { (new Vector3(0f, left - low + 1.5f, 0f), new Vector3(1.4f, 3f, 1.4f), Quaternion.identity), (new Vector3(half * 2f, right - low + 1.5f, 0f), new Vector3(1.4f, 3f, 1.4f), Quaternion.identity) };
        }
        return plan.bones.Count;
    }

    static KitRecipe Made(KitCity kit, float half, float high, float left, float right, bool jaw, int seed)
    {
        var r = new KitRecipe(kit.id, jaw ? Jaw : Name, BuildingRole.Street, true, half * 2f, 1f, seed) { Bones = BoneForm.Plain, dressed = true };
        r.Begin(KitPart.Arch, kit.greatRib);
        foreach (int hand in new[] { -1, 1 })
        {
            float foot = hand < 0 ? left : right, lean = (Seeded.Unit(seed, hand, 1830) - 0.5f) * 1.2f;
            var line = new Vector3[Bends + 1];
            for (int k = 0; k <= Bends; k++)
            {
                float t = k / (float)Bends, turn = t * Mathf.PI * 0.5f;
                float outBy = jaw ? half * (1f - t * t) : half * (Mathf.Cos(turn) + 0.16f * Mathf.Sin(turn * 2f)), up = jaw ? high * t : high * Mathf.Pow(Mathf.Sin(turn), 0.9f);
                line[k] = new Vector3(half + hand * outBy, Mathf.Lerp(foot - Sunk, high, up / high), lean * Mathf.Sin(t * Mathf.PI) + (jaw ? 1.6f * t : 0f));
            }
            float Round(float t) => Mathf.Lerp(Thick, Tip, t) * (jaw ? 0.72f : 0.62f);
            new Grown(r).Tube(line, Round, Sides, (_, _) => kit.greatRib);
            for (int k = 0; k < Bends; k += PlainEvery) r.plain.Add(Straight(kit.greatRib, line[k], line[k + PlainEvery], Round((k + 1f) / Bends) * 1.7f));
            for (int k = 0; k < Bends; k += FarEvery) r.block.Add(Straight(kit.greatRib, line[k], line[k + FarEvery], Round((k + 2f) / Bends) * 1.8f));
        }
        if (!jaw)
        {
            for (int k = 0; k < Vertebrae; k++)
            {
                float z = (k - (Vertebrae - 1) * 0.5f) * Between, big = Mathf.Lerp(1.5f, 2.1f, half / 15.5f);
                Vector3 at = new(half, high + 0.35f, z), fin = at + new Vector3(0f, big * 0.8f, -0.25f);
                r.Add(SolidShape.Round, kit.footing, at, new Vector3(big, Between * 0.74f, big), Quaternion.Euler(90f, 0f, 0f));
                r.Add(SolidShape.Box, kit.greatRib, fin, new Vector3(0.3f, big * 1.1f, Between * 0.42f), Quaternion.Euler(-14f, 0f, 0f));
                r.Add(SolidShape.Box, kit.greatRib, at + Vector3.up * 0.1f, new Vector3(big * 2f, 0.28f, Between * 0.36f), Quaternion.identity);
                r.Plain(SolidShape.Round, kit.footing, at, new Vector3(big, Between * 0.74f, big), Quaternion.Euler(90f, 0f, 0f));
            }
        }
        if (!jaw) r.block.Add(new KitSolid(SolidShape.Box, kit.footing, -1, new Vector3(half, high + 0.5f, 0f), new Vector3(1.4f, 1.4f, Vertebrae * Between), Quaternion.identity, 0, 0f, BoneForm.Plain));
        r.Shut("the bones of a whale: walked under, not entered");
        return r;
    }

    static KitSolid Straight(string look, Vector3 a, Vector3 b, float thick) => new(SolidShape.Box, look, -1, (a + b) * 0.5f, new Vector3(thick, (b - a).magnitude + thick * 0.4f, thick), Quaternion.FromToRotation(Vector3.up, b - a), 0, 0f, BoneForm.Plain);
}
