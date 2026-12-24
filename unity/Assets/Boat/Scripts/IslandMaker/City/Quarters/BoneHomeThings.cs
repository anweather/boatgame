using System;
using UnityEngine;

// The things every home of the bone town has: a hearth and its flame, beds under furs, tables, stools, chests, what hangs from a line and on the walls, coils, creels, drums, carved whales and masks, and how one is set down where it stands.
public static class BoneHomeThings
{
    public const string Pale = CityLooks.PaleHide, Tan = CityLooks.BoneHide, Dark = CityLooks.DarkHide, Red = CityLooks.Ochre, OldRed = CityLooks.OldOchre, Rye = BoneParts.Rye;

    public static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    public static void Set(KitRecipe r, Vector3 at, float turn, Action<KitRecipe> make, bool within = true)
    {
        var p = BoneParts.Piece("piece", r.seed);
        p.Begin(KitPart.Panel, BoneSkin.Ivory);
        make(p);
        var by = Quaternion.Euler(0f, turn, 0f);
        int first = r.parts.Count;
        r.parts.AddRange(p.parts);
        r.partLooks.AddRange(p.partLooks);
        foreach (var s in p.near) (within ? r.within : r.near).Add(s.Moved(by, at, s.part + first));
        foreach (var g in p.glows) r.glows.Add(g.Moved(by, at, -1));
        foreach (var c in p.canopies) r.canopies.Add(new KitCanopy(at + by * c.at, c.reach));
        foreach (var skin in p.grown)
        {
            if (within && skin.shown == GrownShown.Plain) continue;
            var g = new Grown(r) { within = within, shown = within ? GrownShown.Whole : skin.shown }.Of(skin.look);
            int from = g.vertices.Count;
            foreach (var v in skin.vertices) g.vertices.Add(at + by * v);
            foreach (var n in skin.normals) g.normals.Add(by * n);
            foreach (int i in skin.triangles) g.triangles.Add(from + i);
        }
    }

    public static void Mound(KitRecipe p, string look, Vector3 at, Vector3 size, int seed, float square = 0.5f) => new Grown(p).Sheet(12, 4, (i, j) =>
    {
        float a = 2f * Mathf.PI * i / 12f, c = Mathf.Cos(a), s = Mathf.Sin(a), u = Mathf.PI * 0.5f * j / 4f, k = Mathf.Cos(u) * (1f + 0.07f * KitNoise.Hash(seed, i, 8941));
        return at + new Vector3(Mathf.Sign(c) * Mathf.Pow(Mathf.Abs(c), square) * size.x * 0.5f * k, Mathf.Pow(Mathf.Max(0f, Mathf.Sin(u)), 0.6f) * size.y * (1f + 0.12f * KitNoise.Hash(seed, i * 7 + j, 8943)), Mathf.Sign(s) * Mathf.Pow(Mathf.Abs(s), square) * size.z * 0.5f * k);
    }, (_, _) => look, true);

    public static void Hearth(KitRecipe p, int seed, bool open)
    {
        BoneParts.Slab(p, BoneSkin.Grey, new Vector3(0f, 0.09f, 0.1f), new Vector3(1f, 0.18f, 0.95f), Quaternion.identity);
        for (int i = 0; i < (open ? 9 : 5); i++)
        {
            float a = (open ? 0.698f * i : 0.3f + 0.6f * i) + 0.1f;
            BoneSkin.Drum(p, new Vector3(Mathf.Cos(a) * 0.46f, 0.02f, 0.1f + Mathf.Sin(a) * 0.46f), 0.27f, 0.3f, seed + i, i % 3 == 0 ? CityLooks.Soot : null);
        }
        if (!open)
        {
            foreach (float s in new[] { -0.4f, 0.4f }) BoneSkin.Drum(p, new Vector3(s, 0.18f, -0.2f), 0.34f, 0.62f, seed + 20 + (int)(s * 5f), BoneSkin.Grey);
            BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0f, 0.86f, -0.08f), new Vector3(1.12f, 0.1f, 0.62f), Quaternion.identity);
        }
        Flame(p, new Vector3(0f, 0.2f, 0.14f), 0.42f, seed);
        BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(-0.5f, 0.75f, 0.2f), new Vector3(0.5f, 0.78f, 0.2f), 0.035f);
        BoneSkin.Drum(p, new Vector3(0.1f, 0.5f, 0.2f), 0.36f, 0.24f, seed + 31, CityLooks.Soot);
    }

    public static void Flame(KitRecipe p, Vector3 at, float wide, int seed)
    {
        for (int i = 0; i < 5; i++) BoneSkin.Tongue(new Grown(p), at + new Vector3(wide * 0.26f * Mathf.Cos(i * 1.7f), 0f, wide * 0.26f * Mathf.Sin(i * 1.7f)) * (i == 0 ? 0f : 1f), wide * (i == 0 ? 0.62f : 0.42f), wide * (i == 0 ? 1.35f : 0.6f + 0.5f * U(seed, i, 8945)), seed + i, i is 0 or 3 ? CityLooks.OilFlame : CityLooks.Ember);
        for (int i = 0; i < 3; i++) BoneSkin.Rod(p, CityLooks.Soot, at + new Vector3(Mathf.Cos(i * 2.1f) * wide * 0.6f, 0.03f, Mathf.Sin(i * 2.1f) * wide * 0.6f), at + new Vector3(-Mathf.Cos(i * 2.1f) * wide * 0.2f, wide * 0.2f, -Mathf.Sin(i * 2.1f) * wide * 0.2f), 0.09f * wide);
        p.Glow(SolidShape.Cone, CityLooks.HomeFlameHigh, at + new Vector3(0f, wide * 0.9f, 0.1f), Vector3.one * (wide * 2f), Quaternion.identity);
    }

    public static void Bed(KitRecipe p, int seed, string fur, string cloth, float long_ = 1.95f, float wide = 0.95f)
    {
        foreach (float z in new[] { 0.18f, long_ - 0.18f })
        {
            BoneSkin.Rib(p, new[] { new Vector3(-wide * 0.55f, 0.5f, z), new Vector3(-wide * 0.4f, 0.2f, z), new Vector3(0f, 0.1f, z), new Vector3(wide * 0.4f, 0.2f, z), new Vector3(wide * 0.55f, 0.5f, z) }, 0.06f, 0.05f, seed, BoneSkin.Honey, 0f, 5, 7, false, false);
            BoneSkin.Drum(p, new Vector3(0f, 0f, z), 0.3f, 0.13f, seed + 2);
        }
        BoneParts.Slab(p, Rye, new Vector3(0f, 0.27f, long_ * 0.5f), new Vector3(wide * 0.86f, 0.12f, long_), Quaternion.identity);
        Mound(p, fur, new Vector3(0f, 0.3f, long_ * 0.56f), new Vector3(wide * 0.98f, 0.2f, long_ * 0.8f), seed, 0.35f);
        Mound(p, cloth, new Vector3(0f, 0.36f, long_ * 0.72f), new Vector3(wide * 1.02f, 0.18f, long_ * 0.42f), seed + 1, 0.3f);
        Mound(p, CityLooks.Linen, new Vector3(0f, 0.33f, 0.2f), new Vector3(wide * 0.62f, 0.16f, 0.32f), seed + 2, 0.5f);
    }

    public static void Table(KitRecipe p, int seed, int seats)
    {
        BoneSkin.Rib(p, new[] { new Vector3(-0.5f, 0f, -0.2f), new Vector3(-0.2f, 0.42f, 0f), new Vector3(0.45f, 0.68f, 0.2f) }, 0.055f, 0.045f, seed, BoneSkin.Honey, 0f, 5, 4, false, false);
        BoneSkin.Rib(p, new[] { new Vector3(0.5f, 0f, -0.2f), new Vector3(0.2f, 0.42f, 0f), new Vector3(-0.45f, 0.68f, 0.2f) }, 0.055f, 0.045f, seed, BoneSkin.Ivory, 0f, 5, 4, false, false);
        new Grown(p).Sheet(9, 2, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 9f, w = (j == 2 ? 0f : 1f) * (0.62f + 0.16f * Mathf.Cos(a) + 0.05f * KitNoise.Hash(seed, i, 8947));
            return new Vector3(Mathf.Cos(a) * w * 1.05f, j == 0 ? 0.68f : 0.74f, Mathf.Sin(a) * w * 0.72f);
        }, (_, _) => BoneSkin.Ivory, true);
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(-0.2f, 0.755f, 0.05f), new Vector3(0.3f, 0.03f, 0.22f), Quaternion.Euler(0f, 20f, 0f));
        BoneSkin.Drum(p, new Vector3(0.28f, 0.74f, -0.05f), 0.2f, 0.14f, seed + 3, CityLooks.Soot);
        BoneSkin.Drum(p, new Vector3(0.02f, 0.74f, 0.26f), 0.14f, 0.1f, seed + 4);
        for (int i = 0; i < seats; i++)
        {
            float a = i * 2.3f + 0.5f;
            Stool(p, new Vector3(Mathf.Cos(a) * 1.02f, 0f, Mathf.Sin(a) * 0.86f), seed + i);
        }
    }

    public static void Stool(KitRecipe p, Vector3 at, int seed, string fur = null)
    {
        BoneSkin.Drum(p, at, 0.42f, 0.4f, seed);
        if (fur != null) Mound(p, fur, at + Vector3.up * 0.39f, new Vector3(0.46f, 0.08f, 0.46f), seed, 0.8f);
    }

    public static void Chest(KitRecipe p, int seed, string cloth)
    {
        BoneParts.Slab(p, BoneParts.Baleen, new Vector3(0f, 0.3f, 0.32f), new Vector3(1f, 0.46f, 0.55f), Quaternion.identity);
        BoneParts.Slab(p, BoneParts.OldBaleen, new Vector3(0f, 0.56f, 0.32f), new Vector3(1.06f, 0.06f, 0.6f), Quaternion.identity);
        foreach (float x in new[] { -0.42f, 0.42f }) BoneSkin.Rod(p, BoneSkin.Ivory, new Vector3(x, 0.04f, 0.62f), new Vector3(x, 0.6f, 0.62f), 0.035f);
        Mound(p, cloth, new Vector3(-0.15f, 0.59f, 0.32f), new Vector3(0.56f, 0.15f, 0.42f), seed, 0.4f);
        BoneSkin.Drum(p, new Vector3(0.34f, 0.59f, 0.3f), 0.2f, 0.2f, seed + 1);
    }

    public static void Hanging(KitRecipe p, Vector3 a, Vector3 b, int n, Action<Vector3, int> each)
    {
        BoneSkin.Rod(p, BoneSkin.Honey, a, b, 0.03f);
        for (int i = 0; i < n; i++) each(Vector3.Lerp(a, b, (i + 0.5f) / n), i);
    }

    static void Netted(KitRecipe p, Vector3 a, Vector3 b, float drop, int seed)
    {
        SmallThings.Net(new Grown(p), (u, v) => Vector3.Lerp(a, b, u) + Vector3.down * (drop * v + 0.12f * Mathf.Sin(Mathf.PI * u) * v), 7, 6, 0.012f, CityLooks.Rope);
        for (int i = 0; i < 5; i++) BoneSkin.Drum(p, Vector3.Lerp(a, b, (i + 0.5f) / 5f) + Vector3.down * drop, 0.13f, 0.09f, seed + i);
    }

    public static void Coil(KitRecipe p, Vector3 at, float reach, int seed) => SmallThings.Coil(new Grown(p) { shown = GrownShown.Whole }, at, reach, 2 + seed % 2, reach * 0.3f, CityLooks.Rope);

    public static void DrumOf(KitRecipe p, Vector3 at, float wide, float high, int seed)
    {
        BoneSkin.Drum(p, at, wide, high, seed, BoneSkin.Honey, false, 0.92f);
        p.near.Add(new KitSolid(SolidShape.Smooth, Pale, p.parts.Count - 1, at + Vector3.up * (high + 0.01f), new Vector3(wide, 0.05f, wide), Quaternion.identity, 20));
        p.near.Add(new KitSolid(SolidShape.Smooth, Red, p.parts.Count - 1, at + Vector3.up * (high - 0.07f), new Vector3(wide * 1.03f, 0.05f, wide * 1.03f), Quaternion.identity, 20));
    }

    public static void Bunch(KitRecipe p, Vector3 at, int seed)
    {
        for (int i = 0; i < 4; i++) p.near.Add(new KitSolid(SolidShape.Pyramid, U(seed, i, 8963) < 0.5f ? BoneParts.Rye : CityLooks.LeafDeep, p.parts.Count - 1, at + new Vector3(0.03f * Mathf.Cos(i * 1.6f), -0.2f, 0.03f * Mathf.Sin(i * 1.6f)), new Vector3(0.1f, 0.36f, 0.06f), Quaternion.Euler(10f * Mathf.Cos(i), 90f * i, 10f * Mathf.Sin(i)), 6));
    }

    public static void Whale(KitRecipe p, Vector3 at, float size, float turn)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        BoneSkin.Rib(p, new[] { at + by * new Vector3(-0.5f * size, 0f, 0f), at + by * new Vector3(0f, 0.02f, 0f), at + by * new Vector3(0.5f * size, 0.02f, 0f), at + by * new Vector3(size, 0.12f * size, 0f) }, size * 0.26f, size * 0.05f, 1, BoneSkin.Ivory, 0f, 6, 6, false, false);
        BoneParts.Slab(p, BoneSkin.Ivory, at + by * new Vector3(size * 1.02f, 0.13f * size, 0f), new Vector3(size * 0.2f, size * 0.05f, size * 0.55f), by);
    }

    public static void Mask(KitRecipe p, Vector3 at, int seed)
    {
        new Grown(p).Sheet(8, 3, (i, j) =>
        {
            float a = 2f * Mathf.PI * i / 8f, w = Mathf.Cos(Mathf.PI * 0.5f * j / 3f);
            return at + new Vector3(Mathf.Cos(a) * 0.13f * w, Mathf.Sin(a) * 0.19f * w, 0.07f * Mathf.Sin(Mathf.PI * 0.5f * j / 3f));
        }, (_, _) => seed % 2 == 0 ? BoneSkin.Ivory : BoneSkin.Honey, true, true);
        foreach (float s in new[] { -1f, 1f }) BoneParts.Slab(p, CityLooks.Soot, at + new Vector3(s * 0.05f, 0.04f, 0.065f), new Vector3(0.045f, 0.03f, 0.03f), Quaternion.Euler(0f, 0f, s * 12f));
        BoneParts.Slab(p, Red, at + new Vector3(0f, -0.08f, 0.06f), new Vector3(0.09f, 0.025f, 0.03f), Quaternion.identity);
    }

    public static void Hung(KitRecipe p, string what, int seed)
    {
        switch (what)
        {
            case "": return;
            case "nets": Netted(p, new Vector3(-0.7f, 1.85f, 0.1f), new Vector3(0.7f, 1.85f, 0.1f), 1.1f, seed); break;
            case "drum": DrumWall(p, new Vector3(0f, 1.45f, 0.1f), seed); break;
            case "tallies":
                for (int i = 0; i < 4; i++)
                {
                    BoneParts.Slab(p, BoneSkin.Ivory, new Vector3(-0.42f + 0.28f * i, 1.4f, 0.1f), new Vector3(0.2f, 0.8f, 0.04f), Quaternion.identity);
                    for (int k = 0; k < 7; k++) BoneParts.Slab(p, k == 3 ? Red : CityLooks.Soot, new Vector3(-0.42f + 0.28f * i, 1.1f + 0.1f * k, 0.125f), new Vector3(0.12f, 0.014f, 0.012f), Quaternion.identity);
                }
                break;
            case "paddles":
                for (int i = 0; i < 3; i++)
                {
                    BoneSkin.Rod(p, CityLooks.OldLog, new Vector3(-0.4f + 0.4f * i, 0.55f, 0.1f), new Vector3(-0.3f + 0.4f * i, 1.85f, 0.1f), 0.022f);
                    BoneParts.Slab(p, i == 1 ? Red : CityLooks.OldPlank, new Vector3(-0.42f + 0.4f * i, 0.62f, 0.1f), new Vector3(0.17f, 0.5f, 0.025f), Quaternion.Euler(0f, 0f, -4f));
                }
                break;
            case "needles" or "adzes" or "combs" or "teeth" or "gut" or "lamps":
                Hanging(p, new Vector3(-0.6f, 1.7f, 0.12f), new Vector3(0.6f, 1.72f, 0.12f), 6, (at, i) =>
                {
                    float drop = 0.12f + 0.08f * (i % 2);
                    BoneParts.Cord(p, at, at - Vector3.up * drop, 0.012f);
                    var b = at - Vector3.up * drop;
                    if (what == "gut") new Grown(p).Sheet(6, 2, (u, v) => b + new Vector3(Mathf.Cos(1.047f * u) * (v == 1 ? 0.12f : 0.03f), -0.18f * v, Mathf.Sin(1.047f * u) * (v == 1 ? 0.1f : 0.03f)), (_, _) => CityLooks.GutPane, true);
                    else if (what == "lamps") BoneSkin.Lamp(p, b, 0.05f, seed + i, 0.7f, false, i % 3 == 1 ? 0.4f : 0.1f);
                    else if (what == "combs") BoneParts.Slab(p, i % 2 == 0 ? BoneSkin.Ivory : BoneParts.Baleen, b - Vector3.up * 0.12f, new Vector3(0.12f, 0.24f, 0.02f), Quaternion.identity);
                    else BoneSkin.Rib(p, new[] { b, b + new Vector3(0.03f, -0.16f, 0f), b + new Vector3(what == "adzes" ? 0.12f : 0.02f, -0.36f, 0f) }, 0.03f, 0.012f, seed + i, i % 2 == 0 ? BoneSkin.Ivory : BoneSkin.Honey, 0f, 4, 4, false, false);
                    if (what == "adzes") BoneParts.Slab(p, CityLooks.Slate, b + new Vector3(0.13f, -0.38f, 0f), new Vector3(0.16f, 0.07f, 0.05f), Quaternion.Euler(0f, 0f, 20f));
                });
                break;
            case "furs" or "cloths" or "ropes":
                Hanging(p, new Vector3(-0.65f, 1.85f, 0.12f), new Vector3(0.65f, 1.85f, 0.12f), 4, (at, i) =>
                {
                    if (what == "ropes") { BoneParts.Cord(p, at, at - Vector3.up * (0.8f + 0.1f * i), 0.06f); return; }
                    string look = what == "furs" ? i % 2 == 0 ? CityLooks.Fur : Dark : i % 3 == 0 ? Red : i % 3 == 1 ? CityLooks.Woad : Pale;
                    float drop = 0.75f + 0.3f * U(seed, i, 8965);
                    foreach (bool back in new[] { false, true }) new Grown(p).Sheet(4, 3, (u, v) => at + new Vector3((u / 4f - 0.5f) * 0.3f, -drop * v / 3f, 0.03f * Mathf.Sin(u * 2.4f + i) * v), (_, _) => look, false, back);
                });
                break;
            case "harpoon":
                BoneSkin.Rod(p, CityLooks.OldLog, new Vector3(-0.8f, 1.5f, 0.12f), new Vector3(0.6f, 1.62f, 0.12f), 0.024f);
                p.near.Add(new KitSolid(SolidShape.Pyramid, BoneSkin.Ivory, p.parts.Count - 1, new Vector3(0.74f, 1.63f, 0.12f), new Vector3(0.1f, 0.3f, 0.03f), Quaternion.Euler(0f, 0f, -85f), 6));
                break;
            case "fish": Hanging(p, new Vector3(-0.65f, 1.85f, 0.14f), new Vector3(0.65f, 1.85f, 0.14f), 6, (at, i) => BoneSkin.Fish(p, at, 0.5f, 0f, seed + i)); break;
            case "herbs": Hanging(p, new Vector3(-0.65f, 1.85f, 0.14f), new Vector3(0.65f, 1.85f, 0.14f), 7, (at, i) => Bunch(p, at, seed + i)); break;
            case "chart":
                foreach (bool back in new[] { false, true }) new Grown(p).Sheet(6, 3, (u, v) => new Vector3((u / 6f - 0.5f) * 1.2f, 1.85f - 0.28f * v, 0.1f + 0.015f * Mathf.Sin(u * 2f)), (_, _) => Pale, false, back);
                for (int i = 0; i < 8; i++) BoneParts.Slab(p, i % 4 == 0 ? Red : Dark, new Vector3(-0.45f + 0.13f * i, 1.4f + 0.25f * KitNoise.Hash(seed, i, 8967), 0.13f), new Vector3(0.1f, 0.04f, 0.012f), Quaternion.Euler(0f, 0f, 40f * i));
                break;
            case "masks": for (int i = 0; i < 3; i++) Mask(p, new Vector3(-0.45f + 0.45f * i, 1.45f + 0.15f * (i % 2), 0.12f), seed + i); break;
            default: throw new ArgumentException($"the bone homes hang no {what}");
        }
    }

    static void DrumWall(KitRecipe p, Vector3 at, int seed)
    {
        foreach (var (look, size, z) in new[] { (BoneSkin.Honey, 0.9f, 0f), (Pale, 0.8f, 0.05f), (Red, 0.24f, 0.08f) })
            p.near.Add(new KitSolid(SolidShape.Smooth, look, p.parts.Count - 1, at + Vector3.forward * z, new Vector3(size, 0.08f, size), Quaternion.Euler(90f, 0f, 0f), 20));
    }

    public static string FurOf(int seed) => U(seed, 5, 8969) < 0.4f ? CityLooks.Fur : U(seed, 6, 8969) < 0.5f ? Dark : Tan;

    public static void LongTable(KitRecipe p, int seed, float length)
    {
        BoneParts.Slab(p, BoneSkin.Ivory, new Vector3(0f, 0.72f, length * 0.5f), new Vector3(0.78f, 0.08f, length), Quaternion.identity);
        BoneParts.Slab(p, BoneSkin.Honey, new Vector3(0.05f, 0.765f, length * 0.4f), new Vector3(0.5f, 0.03f, length * 0.5f), Quaternion.Euler(0f, 3f, 0f));
        foreach (float z in new[] { 0.35f, length - 0.35f }) BoneSkin.Drum(p, new Vector3(0f, 0f, z), 0.5f, 0.7f, seed);
        foreach (float s in new[] { -0.72f, 0.72f })
        {
            BoneSkin.Rib(p, new[] { new Vector3(s, 0.42f, 0.1f), new Vector3(s, 0.4f, length * 0.5f), new Vector3(s, 0.42f, length - 0.1f) }, 0.12f, 0.11f, seed, BoneSkin.Honey, 0f, 6, 4, false, false);
            foreach (float z in new[] { 0.35f, length - 0.35f }) BoneSkin.Drum(p, new Vector3(s, 0f, z), 0.32f, 0.34f, seed + 1);
        }
        for (int i = 0; i < 7; i++) BoneSkin.Drum(p, new Vector3(0.22f * KitNoise.Hash(seed, i, 8971), 0.77f, 0.3f + i * (length - 0.6f) / 6f), 0.13f + 0.05f * (i % 3), 0.12f, seed + i, i % 3 == 0 ? CityLooks.Soot : null);
        BoneSkin.Lamp(p, new Vector3(0f, 0.9f, length * 0.5f), 0f, seed, 0.9f, false, 0.45f);
    }
}
