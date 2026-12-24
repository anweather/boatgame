using System;
using UnityEngine;

// What several of the bone town's works share: the bearing and the right hand of a way, a small thing by its name, and a number from the seed.
public static class BoneTownParts
{
    public static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    public static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

    public static Vector2 Right(Vector2 along) => new(along.y, -along.x);

    public static void Small(KitRecipe r, int seed, string what)
    {
        switch (what)
        {
            case "bales": BoneThings.Bales(r, seed); break;
            case "pots": BoneThings.Pots(r, seed, 5); break;
            case "few pots": BoneThings.Pots(r, seed, 3); break;
            case "planks": BoneThings.Planks(r, seed); break;
            case "nets": BoneThings.Nets(r, seed); break;
            case "ribs": BoneThings.RibStack(r, seed); break;
            case "heap": BoneThings.BoneHeap(r, seed); break;
            case "baleen": BoneThings.BaleenRow(r, seed); break;
            case "baskets": BoneThings.Baskets(r, seed); break;
            case "midden": BoneThings.Midden(r, seed); break;
            case "rye": BoneThings.RyePot(r, seed); break;
            case "drum": BoneSkin.Drum(r, Vector3.zero, 0.5f, 0.42f, seed); break;
            default: throw new ArgumentException(what);
        }
    }

    public static readonly string[] Cloths = { CityLooks.BoneHide, CityLooks.PaleHide, CityLooks.OldOchre, CityLooks.DarkHide, CityLooks.BoneHide, CityLooks.Ochre };

    public static void Fence(BoneLaying l, Vector2 a, Vector2 b, float tall = 1.15f)
    {
        float length = Vector2.Distance(a, b);
        int pieces = Mathf.Max(1, Mathf.RoundToInt(length / 1.7f));
        for (int k = 0; k < pieces; k++)
        {
            Vector2 p = Vector2.Lerp(a, b, k / (float)pieces), q = Vector2.Lerp(a, b, (k + 1f) / pieces);
            if (!l.Free(p, 0.18f) || !l.Free(q, 0.18f) || !l.Free((p + q) * 0.5f, 0.18f)) continue;
            float end = l.High(q) - l.High(p);
            if (Mathf.Abs(end) > 1f) continue;
            l.Put("rib fence", p.x, p.y, 0f, (r, seed) =>
            {
                Vector3 to = new(q.x - p.x, end, q.y - p.y);
                for (int i = 0; i < 4; i++) BoneSkin.Rod(r, BoneSkin.BoneOf(seed + i, 0.4f), to * ((i + 0.5f) / 4f) - Vector3.up * 0.2f, to * ((i + 0.5f) / 4f) + new Vector3(0.1f * KitNoise.Hash(seed, i, 9185), tall * (0.75f + 0.35f * U(seed, i, 9187)), 0.1f * KitNoise.Hash(seed, i, 9189)), 0.06f, 0.03f);
                BoneSkin.Rod(r, BoneSkin.Honey, Vector3.up * tall * 0.62f, to + Vector3.up * tall * 0.65f, 0.045f, 0.04f);
            }, near: true);
        }
    }
}
