using System.Collections.Generic;
using UnityEngine;

// The two things in the bone town far bigger than one expects: the rib hall, a whale that lay down on her belly, thirteen pairs of her ribs 17 to 30 m high crossing over a backbone that bristles, gut and hides stretched between them so that the oil fires inside light it like a lantern, its rows of rib benches about three fires and, at its far end, the Ear, a whale's ear bone one sits inside of a night to hear the ghost whale; and the skull of the other whale, whose spine is the street, set on the brow over the stair: one climbs in under its beak through hanging baleen, a stair in two flights goes up inside to the gallery behind its eyes, a lamp burns in each eye, and the way on to the hall leaves by the back of its head.
public static class BoneGreat
{
    public const int Pairs = 13;
    public const float HallFirst = 3.6f, HallStep = 5.4f, Gallery = 7f, Landing = 3.5f;

    static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    public static BoneHump HallHump(int i)
    {
        float t = i / (Pairs - 1f), swell = Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.2f + 0.62f * t));
        return new BoneHump(Mathf.Lerp(8f, 14.4f, swell), Mathf.Lerp(13f, 30f, swell));
    }

    static float HallZ(int i) => HallFirst + HallStep * i;

    public static void Spine(KitRecipe r, IReadOnlyList<Vector3> line, float size, float every, float spike, int seed)
    {
        float length = 0f;
        for (int i = 1; i < line.Count; i++) length += Vector3.Distance(line[i - 1], line[i]);
        int n = Mathf.RoundToInt(length / every);
        for (int k = 0; k < n; k++)
        {
            Vector3 a = BoneSkin.On(line, (k + 0.06f) / n), b = BoneSkin.On(line, (k + 0.94f) / n), d = (b - a).normalized, up = Vector3.Cross(Vector3.Cross(d, Vector3.up), d).normalized, side = Vector3.Cross(d, up);
            if (up.y < 0f) up = -up;
            float own = size * (0.92f + 0.16f * U(seed, k, 9001));
            string look = BoneSkin.BoneOf(seed + k, 0.3f);
            new Grown(r) { shown = GrownShown.Whole }.Tube(new[] { a, Vector3.Lerp(a, b, 0.2f), Vector3.Lerp(a, b, 0.5f), Vector3.Lerp(a, b, 0.8f), b }, t => own * 0.5f * (t < 0.1f || t > 0.9f ? 1f : t > 0.4f && t < 0.6f ? 0.74f : 0.94f), 9, (_, _) => look);
            var mid = Vector3.Lerp(a, b, 0.5f);
            BoneSkin.Rib(r, new[] { mid + up * own * 0.3f, mid + up * (own * 0.5f + spike * 0.5f) - d * spike * 0.14f, mid + up * (own * 0.5f + spike * (0.8f + 0.3f * U(seed, k, 9003))) - d * spike * 0.4f }, size * 0.2f, size * 0.08f, seed + k, look, 0f, 5, 4);
            foreach (float s in new[] { -1f, 1f }) BoneSkin.Rib(r, new[] { mid + side * s * own * 0.35f, mid + side * s * own * 1.05f + up * own * 0.05f }, size * 0.16f, size * 0.09f, seed + k, look, 0f, 5, 2, false, false);
        }
        new Grown(r) { shown = GrownShown.Plain }.Tube(line, _ => size * 0.46f, 5, (_, _) => BoneSkin.Ivory);
    }

    public static void Hall(KitRecipe r, SettlementBuilding b)
    {
        int seed = b.seed;
        float mid = b.wide * 0.5f;
        r.Begin(KitPart.Arch, BoneSkin.Ivory);
        var crown = new List<Vector3>();
        for (int i = 0; i < Pairs; i++)
        {
            var hump = HallHump(i);
            float z = HallZ(i);
            for (int side = -1; side <= 1; side += 2)
            {
                float past = 2.6f + 1.8f * U(seed, i * 2 + side, 9011);
                BoneSkin.Rib(r, BoneHumps.RibLine(mid, z + side * 0.42f, hump, side, 0f, past, 0f, 9), 0.92f, 0.32f, seed + i * 2 + side, i % 5 == 3 ? BoneSkin.Grey : i % 4 == 1 ? BoneSkin.Honey : BoneSkin.Ivory, 0.1f, 9, 18);
                BoneSkin.Drum(r, new Vector3(mid + side * hump.half, -0.5f, z + side * 0.42f), 3f, 1.7f, seed + i * 3 + side, i % 3 == 0 ? BoneSkin.Moss : BoneSkin.Grey);
            }
            crown.Add(new Vector3(mid, hump.rise + 0.9f, z));
        }
        crown.Insert(0, crown[0] + new Vector3(0f, -2.2f, -3.4f));
        crown.Add(crown[^1] + new Vector3(0f, -3f, 3.6f));
        Spine(r, crown, 1.75f, 1.55f, 2.1f, seed + 71);
        for (int i = 0; i < Pairs - 1; i++)
            foreach (int side in new[] { -1, 1 })
            {
                bool gut = (i + (side > 0 ? 1 : 0)) % 3 != 2;
                if (i == 0 || U(seed, i * 5 + side, 9013) < 0.12f) continue;
                float low = 0.2f + 0.12f * U(seed, i * 7 + side, 9015), top = 0.78f + 0.12f * U(seed, i * 9 + side, 9017);
                BoneHump a = HallHump(i), c = HallHump(i + 1);
                Vector3 P(float u, float v)
                {
                    float t = Mathf.Lerp(low + 0.03f * Mathf.Sin(u * 9f + i), top, v);
                    Vector2 p = Vector2.Lerp(a.At(t), c.At(t), u);
                    float sag = 0.9f * Mathf.Sin(Mathf.PI * u) * (0.6f + 0.4f * Mathf.Sin(Mathf.PI * v));
                    return new Vector3(mid + side * (p.x - 0.25f - sag * 0.6f), p.y - sag * 0.35f, Mathf.Lerp(HallZ(i) + side * 0.42f, HallZ(i + 1) + side * 0.42f, u));
                }
                string Look(int k, int j, int across) => (j == 2 || j == 5) && k == (i * 3 + j) % across ? CityLooks.BoneHide : gut ? CityLooks.GutPane : j < 2 ? CityLooks.BoneHide : CityLooks.PaleHide;
                foreach (bool back in new[] { false, true })
                {
                    new Grown(r) { shown = GrownShown.Whole }.Sheet(5, 8, (k, j) => P(k / 5f, j / 8f) + new Vector3(back ? -side * 0.03f : 0f, 0f, 0f), (k, j) => Look(k, j, 5), false, side > 0 == back);
                    new Grown(r) { shown = GrownShown.Plain }.Sheet(1, 3, (k, j) => P(k, j / 3f), (_, _) => gut ? CityLooks.GutPane : CityLooks.PaleHide, false, side > 0 == back);
                }
                if (gut && i % 2 == 1) r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, P(0.5f, 0.4f) - new Vector3(side * 2f, 0f, 0f), new Vector3(1.4f, 1.4f, 1.4f), Quaternion.identity);
            }
        for (int i = 2; i < Pairs - 1; i += 2)
        {
            var hump = HallHump(i);
            float y = hump.rise * 0.5f, half = hump.HalfAt(y) - 0.4f, z = HallZ(i);
            BoneSkin.Rib(r, new[] { new Vector3(mid - half, y, z), new Vector3(mid - half * 0.5f, y + 1.1f, z), new Vector3(mid, y + 1.5f, z), new Vector3(mid + half * 0.5f, y + 1.1f, z), new Vector3(mid + half, y, z) }, 0.34f, 0.3f, seed + i, BoneSkin.Honey, 0f, 7, 10);
            foreach (float x in new[] { -0.62f, -0.2f, 0.2f, 0.62f }) BoneSkin.Lamp(r, new Vector3(mid + x * half, y + 1.35f - Mathf.Abs(x) * 1.2f, z), y - 5.2f + 1.6f * Mathf.Abs(x), seed + i, 2f, false, 0.5f);
            foreach (int side in new[] { -1, 1 })
                foreach (bool back in new[] { false, true })
                    new Grown(r) { shown = GrownShown.Whole }.Sheet(3, 6, (k, j) => new Vector3(mid + side * half * 0.82f + (k / 3f - 0.5f) * 1.5f, y - 0.1f - 1.15f * j, z + 0.12f * Mathf.Sin(k * 2.1f + j * 0.8f)), (k, j) => j == 4 || k == 1 && j is > 0 and < 4 ? BoneSkin.Ivory : BoneSkin.Ochre, false, back);
        }
        HallFloor(r, b, mid, seed);
        Ear(r, new Vector3(mid, 0f, HallZ(Pairs - 1) - 1.5f), seed);
        r.Door(mid, 8f, 6f, HallFirst);
        r.canopies.Add(new KitCanopy(new Vector3(mid, 16f, b.deep * 0.35f), 11f));
        r.canopies.Add(new KitCanopy(new Vector3(mid, 16f, b.deep * 0.7f), 11f));
        r.Block(SolidShape.Prism, BoneSkin.Ivory, new Vector3(1f, 0f, HallFirst), new Vector3(b.wide - 1f, 30f, b.deep - 4f));
    }

    public static void Bench(KitRecipe r, Vector3 at, float turn, float length, int seed)
    {
        var by = Quaternion.Euler(0f, turn, 0f);
        BoneSkin.Rib(r, new[] { at + by * new Vector3(-length * 0.5f, 0.52f, 0f), at + by * new Vector3(-length * 0.2f, 0.42f, 0f), at + by * new Vector3(length * 0.2f, 0.42f, 0f), at + by * new Vector3(length * 0.5f, 0.54f, 0f) }, 0.15f, 0.11f, seed, null, 0f, 7, 5);
        foreach (float s in new[] { -0.36f, 0.36f }) BoneSkin.Drum(r, at + by * new Vector3(s * length, -0.06f, 0f), 0.42f, 0.42f, seed + 3);
    }

    static void HallFloor(KitRecipe r, SettlementBuilding b, float mid, int seed)
    {
        for (int i = 0; i < 26; i++) BoneSkin.Paver(r, new Vector3(mid, -0.01f, 2.2f + 2.45f * i), 0f, 2.1f, 1.9f, 0.7f, seed + i * 3);
        foreach (int side in new[] { -1, 1 })
        {
            for (int i = 0; i < 7; i++)
            {
                float z = 14.5f + 5.6f * i;
                r.Begin(KitPart.Floor, BoneParts.Rye);
                BoneParts.Slab(r, i % 2 == 0 ? BoneParts.OldRye : BoneSkin.Ochre, new Vector3(mid + side * 5.1f, 0.03f, z), new Vector3(5.2f, 0.03f, 4.7f), Quaternion.Euler(0f, side * 3f, 0f), KitPart.Floor);
                Bench(r, new Vector3(mid + side * 3.9f, 0f, z), 90f + side * 5f, 4.3f, seed + i);
                Bench(r, new Vector3(mid + side * 6.6f, 0f, z + 0.5f), 90f + side * 5f, 4f, seed + i + 9);
            }
            for (int i = 1; i < Pairs - 1; i++)
            {
                float half = Mathf.Min(HallHump(i).half, HallHump(i + 1).half);
                BoneSkin.Wall(r, new Vector3(mid + side * half, 0f, HallZ(i) + (side > 0 ? 1.7f : HallStep - 1.7f)), new Vector3(mid + side * half, 0f, HallZ(i) + (side > 0 ? HallStep - 1.7f : 1.7f)), -0.3f, 1.1f, seed + i * 5 + side, 0.6f, 0.6f, true);
                if (i is < 3 or > 9) continue;
                for (int k = 0; k < 4; k++)
                {
                    var at = new Vector3(mid + side * (half - 1.0f), 1.25f, HallZ(i) + 1.6f + 0.75f * k);
                    BoneParts.Slab(r, k % 2 == 0 ? BoneSkin.Ivory : BoneSkin.Honey, at, new Vector3(0.07f, 2.4f + 0.3f * (k % 2), 0.62f), Quaternion.Euler(0f, 0f, -side * 11f));
                    for (int m = 0; m < 9; m++) BoneParts.Slab(r, m % 5 == 4 ? BoneSkin.Ochre : CityLooks.Soot, at + new Vector3(-side * (0.05f - 0.19f * (0.2f * m - 0.8f)), 0.2f * m - 0.8f, 0f), new Vector3(0.02f, 0.025f, m % 5 == 4 ? 0.5f : 0.3f), Quaternion.Euler(0f, 0f, -side * 11f));
                }
            }
        }
        for (int i = 0; i < 3; i++)
        {
            float z = 20f + 14f * i;
            for (int k = 0; k < 11; k++)
            {
                float a = 0.571f * k;
                BoneSkin.Drum(r, new Vector3(mid + 1.25f * Mathf.Cos(a), -0.05f, z + 1.25f * Mathf.Sin(a)), 0.62f, 0.55f, seed + i * 11 + k, k % 3 == 0 ? CityLooks.Soot : null);
            }
            BoneParts.Slab(r, CityLooks.Soot, new Vector3(mid, 0.1f, z), new Vector3(1.7f, 0.2f, 1.7f), Quaternion.Euler(0f, 30f, 0f));
            BoneHomeThings.Flame(r, new Vector3(mid, 0.2f, z), 1.25f, seed + i);
            BoneSkin.Smoke(r, new Vector3(mid, 24f + 4f * (i % 2), z), 0.5f);
        }
    }

    static void Ear(KitRecipe r, Vector3 at, int seed)
    {
        Vector3 P(int i, int j, float off)
        {
            float u = i / 14f, v = j / 9f, a = Mathf.Lerp(-0.62f, 0.78f, u) * Mathf.PI, high = 4.6f, y = high * v, w = (2.1f - off) * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(v * 0.97f, 2.6f)), 0.5f) * (1f - 0.16f * u);
            float curl = 0.5f * Mathf.Pow(u, 3f);
            return at + new Vector3(Mathf.Sin(a) * (w - curl), y, Mathf.Cos(a) * (w - curl) * 0.92f);
        }
        new Grown(r).Sheet(14, 9, (i, j) => P(i, j, 0f), (i, j) => j < 1 ? BoneSkin.Grey : BoneSkin.Ivory, false);
        new Grown(r).Sheet(14, 9, (i, j) => P(i, j, 0.22f), (_, _) => BoneSkin.Honey, false, true);
        foreach (int i in new[] { 0, 14 })
        {
            var lip = new List<Vector3>();
            for (int j = 0; j <= 9; j++) lip.Add(P(i, j, 0.11f));
            BoneSkin.Rib(r, lip, 0.24f, 0.13f, seed + i, BoneSkin.Ivory, 0f, 7, 9);
        }
        BoneParts.Slab(r, BoneSkin.Honey, at + new Vector3(0f, 0.38f, 0.85f), new Vector3(2.1f, 0.14f, 0.75f), Quaternion.identity);
        foreach (float s in new[] { -0.7f, 0.7f }) BoneSkin.Drum(r, at + new Vector3(s, 0f, 0.85f), 0.46f, 0.34f, seed);
        BoneParts.Slab(r, BoneSkin.Ochre, at + new Vector3(0f, 0.47f, 0.82f), new Vector3(1.7f, 0.06f, 0.62f), Quaternion.identity);
        BoneSkin.Lamp(r, at + new Vector3(0f, 3.7f, 0.3f), 1f, seed, 1.5f, false, 0.6f);
        r.Rest(at + new Vector3(0f, 0.5f, 0.75f), 180f, RestPose.Seat, 2);
    }

    static readonly (float z, float w, float top, float low)[] head =
    {
        (0.2f, 0.5f, 4.6f, 3.9f), (3f, 1.6f, 6.3f, 4.4f), (7f, 3f, 8.4f, 4.8f), (10.5f, 4.6f, 10.3f, 4.6f), (13f, 6.3f, 12.2f, 3.5f), (15f, 8f, 13.9f, 1.6f), (17f, 9f, 15.2f, 0f), (20.5f, 9.5f, 15.9f, 0f), (24f, 8.8f, 14.9f, 0f), (27f, 6.9f, 12f, 0f), (29f, 4.9f, 9f, 0f),
    };

    static (float w, float top, float low) HeadAt(float z)
    {
        int k = 1;
        while (k < head.Length - 1 && head[k].z < z) k++;
        float u = Mathf.Clamp01((z - head[k - 1].z) / (head[k].z - head[k - 1].z));
        return (Mathf.Lerp(head[k - 1].w, head[k].w, u), Mathf.Lerp(head[k - 1].top, head[k].top, u), Mathf.Lerp(head[k - 1].low, head[k].low, u));
    }

    static Vector3 SkullAt(float mid, float z, float a, float in_ = 0f)
    {
        var (w, top, low) = HeadAt(z);
        float s = Mathf.Sin(a), brow = 0.7f * Mathf.Exp(-(z - 15.6f) * (z - 15.6f) / 3f) * Mathf.Exp(-(s - 0.86f) * (s - 0.86f) / 0.02f), crest = 0.5f * Mathf.Pow(s, 24f);
        return new Vector3(mid + Mathf.Cos(a) * (w - in_ + brow), low + (top - low - in_) * Mathf.Pow(Mathf.Max(0f, s), 0.85f) + crest + brow * 0.6f, z);
    }

    const float EyeZ = 14.6f, EyeA = 0.6f, EyeWide = 1.75f;

    static float FromEye(float z, float a)
    {
        float up = Mathf.Min(a, Mathf.PI - a);
        return Mathf.Sqrt((z - EyeZ) * (z - EyeZ) + (up - EyeA) * (up - EyeA) * 118f);
    }

    public const float Beak = 14.4f;

    public static void Skull(KitRecipe r, SettlementBuilding b)
    {
        BoneHomeThings.Set(r, new Vector3(0f, 0f, -Beak), 0f, p => SkullOf(p, b.wide * 0.5f, b.seed), false);
        r.Door(b.wide * 0.5f, 5f, 4f, 0f);
        r.Block(SolidShape.Dome, BoneSkin.Ivory, new Vector3(1f, 0f, 0f), new Vector3(b.wide - 1f, 15f, b.deep - 1f));
    }

    static void SkullOf(KitRecipe r, float mid, int seed)
    {
        float z0 = head[0].z, z1 = head[^1].z;
        r.Begin(KitPart.Tower, BoneSkin.Ivory);
        const int across = 30, along = 36;
        float Z(int j, int n) => Mathf.Lerp(z0, z1, j / (float)n);
        string Look(float z, float a, int k)
        {
            float s = Mathf.Sin(a), n = U(seed, k, 9031);
            return s < 0.16f + 0.12f * n && z > 15f ? BoneSkin.Moss : n < 0.07f ? BoneSkin.Grey : n > 0.95f ? BoneSkin.Honey : BoneSkin.Ivory;
        }
        bool Eye(int i, int j, int m, int n) => FromEye(Mathf.Lerp(z0, z1, (j + 0.5f) / n), Mathf.PI * (i + 0.5f) / m) < EyeWide;
        new Grown(r) { shown = GrownShown.Whole }.Sheet(across, along, (i, j) => SkullAt(mid, Z(j, along), Mathf.PI * i / across), (i, j) => Look(Z(j, along), Mathf.PI * i / across, i / 3 * 17 + j / 3), false, true, (i, j) => Eye(i, j, across, along));
        new Grown(r) { shown = GrownShown.Whole }.Sheet(across, 32, (i, j) => SkullAt(mid, Mathf.Lerp(1f, z1, j / 32f), Mathf.PI * i / across, Mathf.Lerp(0.12f, 0.4f, j / 12f)), (_, _) => BoneSkin.Honey, false, false, (i, j) => FromEye(Mathf.Lerp(1f, z1, (j + 0.5f) / 32f), Mathf.PI * (i + 0.5f) / across) < EyeWide);
        new Grown(r) { shown = GrownShown.Plain }.Sheet(12, 12, (i, j) => SkullAt(mid, Z(j, 12), Mathf.PI * i / 12f), (i, j) => j > 6 && i is 0 or 11 ? BoneSkin.Moss : BoneSkin.Ivory, false, true, (i, j) => Eye(i, j, 12, 12));
        foreach (bool under in new[] { false, true })
            new Grown(r).Sheet(6, 7, (i, j) =>
            {
                float z = Mathf.Lerp(z0, 13.6f, j / 7f);
                var (w, top, low) = HeadAt(z);
                float x = i / 3f - 1f;
                return new Vector3(mid + x * w, low + (top - low) * 0.42f * (1f - x * x), z);
            }, (_, _) => BoneSkin.Grey, false, !under);
        foreach (int side in new[] { -1, 1 })
        {
            var rim = new List<Vector3>();
            for (int k = 0; k <= 15; k++)
            {
                float t = 2f * Mathf.PI * (k - 0.5f) / 14f, a = EyeA + 0.18f * Mathf.Sin(t);
                var p = SkullAt(mid, EyeZ + 1.95f * Mathf.Cos(t), side > 0 ? a : Mathf.PI - a, 0.12f);
                rim.Add(p);
            }
            BoneSkin.Rib(r, rim, 0.58f, 0.58f, seed + side, BoneSkin.Honey, 0f, 8, 30);
            var eye = SkullAt(mid, EyeZ + 0.5f, side > 0 ? EyeA : Mathf.PI - EyeA, 1.1f);
            BoneSkin.Drum(r, eye - Vector3.up * 1.3f, 1.35f, 0.5f, seed + side, BoneSkin.Grey);
            BoneSkin.Rib(r, new[] { new Vector3(eye.x - side * 1.4f, Gallery, eye.z + 0.4f), eye - Vector3.up * 1.15f }, 0.2f, 0.16f, seed, BoneSkin.Grey, 0f, 6, 3);
            BoneHomeThings.Flame(r, eye - Vector3.up * 0.85f, 1.15f, seed + side);
            r.Glow(SolidShape.Round, CityLooks.HomeFlameHigh, eye + new Vector3(0f, 0.05f, -0.1f), new Vector3(1.9f, 1.9f, 1.9f), Quaternion.identity);
            r.Glow(SolidShape.Dome, CityLooks.Glow, eye + Vector3.down * 0.2f, new Vector3(1.5f, 1.7f, 1.5f), Quaternion.identity);
            BoneSkin.Rib(r, new[] { new Vector3(mid + side * 8.9f, 0.3f, 18.5f), new Vector3(mid + side * 9.6f, 0.9f, 15f), new Vector3(mid + side * 8.2f, 0.5f, 10.5f), new Vector3(mid + side * 6.2f, -0.5f, 6f), new Vector3(mid + side * 4.4f, -1.5f, 2f), new Vector3(mid + side * 3.2f, -2.6f, -1.6f) }, 0.72f, 0.36f, seed + 5 + side, BoneSkin.Ivory, 0.2f, 9, 16);
            BoneSkin.Rib(r, new[] { new Vector3(mid + side * 9.6f, 0.4f, 15.2f), new Vector3(mid + side * 9.5f, 3.4f, 15.6f), new Vector3(mid + side * 8.9f, 6f, 16.4f) }, 0.6f, 0.4f, seed + 8 + side, BoneSkin.Honey, 0.3f, 8, 7);
            r.Begin(KitPart.Screen, BoneParts.Baleen);
            for (int k = 0; k < 30; k++)
            {
                float z = Mathf.Lerp(2.5f, 13.4f, k / 29f), long_ = Mathf.Lerp(0.9f, 1.9f, Mathf.Sin(Mathf.PI * k / 29f)) * (0.8f + 0.35f * U(seed, k * 2 + side, 9033));
                if (z > 11.5f) long_ *= 0.7f;
                var (w, _, low) = HeadAt(z);
                BoneParts.Slab(r, k % 4 == 0 ? BoneParts.OldBaleen : BoneParts.Baleen, new Vector3(mid + side * w * 0.9f, low + 0.25f - long_ * 0.5f, z), new Vector3(0.42f, long_, 0.05f), Quaternion.Euler(0f, 14f * KitNoise.Hash(seed, k, 9035), 4f * KitNoise.Hash(seed, k, 9037)));
            }
        }
        Lodge(r, mid, seed);
        r.canopies.Add(new KitCanopy(new Vector3(mid, 9f, 20.5f), 8.6f));
        r.canopies.Add(new KitCanopy(new Vector3(mid, 5f, 8f), 3.6f));
    }

    static void Lodge(KitRecipe r, float mid, int seed)
    {
        const float g0 = 15.9f, g1 = 20f;
        r.Begin(KitPart.Decking, BoneSkin.Honey);
        for (int i = 0; i < 11; i++)
        {
            float z = Mathf.Lerp(g0, g1, (i + 0.5f) / 11f);
            var (w, top, low) = HeadAt(z);
            float s = Mathf.Pow((Gallery - low) / (top - low), 1f / 0.85f), half = w * Mathf.Sqrt(1f - s * s) - 0.55f;
            BoneSkin.BoneSolid(r, i % 3 == 0 ? BoneSkin.Grey : i % 2 == 0 ? BoneSkin.Honey : BoneSkin.Ivory, new Vector3(mid, Gallery - 0.07f, z), new Vector3(half * 2f, 0.14f, (g1 - g0) / 11f - 0.02f), Quaternion.identity);
        }
        foreach (float z in new[] { g0 + 0.5f, g1 - 0.4f }) BoneSkin.Rib(r, new[] { new Vector3(mid - 7.4f, Gallery - 0.32f, z), new Vector3(mid, Gallery - 0.1f - 0.2f, z), new Vector3(mid + 7.4f, Gallery - 0.32f, z) }, 0.22f, 0.2f, seed, BoneSkin.Ivory, 0f, 7, 4);
        foreach (float x in new[] { -4.4f, 4.4f }) BoneSkin.Rib(r, new[] { new Vector3(mid + x * 1.06f, 0f, g1 - 0.4f), new Vector3(mid + x, 3.4f, g1 - 0.5f), new Vector3(mid + x * 1.04f, Gallery - 0.25f, g1 - 0.4f) }, 0.26f, 0.2f, seed + 1, BoneSkin.Ivory, 0f, 7, 5);
        const float right = 6.1f, left = -6.1f, foot = 20.6f, turnZ = 25.2f, wide = 1.05f;
        BoneSkin.Stair(r, new Vector3(mid + right, 0.02f, foot), new Vector3(mid + right, Landing, turnZ), wide, false);
        BoneParts.Slab(r, BoneSkin.Honey, new Vector3(mid, Landing - 0.07f, turnZ + 0.62f), new Vector3(right * 2f + wide + 0.1f, 0.14f, 1.3f), Quaternion.identity, KitPart.Decking);
        foreach (float x in new[] { -3.4f, 3.4f }) BoneSkin.Rib(r, new[] { new Vector3(mid + x, 0f, turnZ + 0.6f), new Vector3(mid + x * 1.02f, Landing - 0.14f, turnZ + 0.6f) }, 0.24f, 0.2f, seed + 2, BoneSkin.Ivory, 0f, 7, 3);
        BoneSkin.Stair(r, new Vector3(mid + left, Landing, turnZ), new Vector3(mid + left, Gallery, g1 - 0.05f), wide, false);
        void Rail(Vector3 a, Vector3 b)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(Vector3.Distance(a, b) / 1.3f));
            for (int i = 0; i <= n; i++) BoneSkin.Rod(r, BoneSkin.Ivory, Vector3.Lerp(a, b, i / (float)n), Vector3.Lerp(a, b, i / (float)n) + Vector3.up * 0.95f, 0.06f, 0.045f);
            BoneSkin.Rod(r, BoneSkin.Honey, a + Vector3.up * 0.92f, b + Vector3.up * 0.92f, 0.065f, 0.06f);
        }
        Rail(new Vector3(mid + left + wide * 0.5f + 0.2f, Gallery, g1 - 0.08f), new Vector3(mid + 6.9f, Gallery, g1 - 0.08f));
        Rail(new Vector3(mid + left + wide * 0.5f + 0.2f, Landing, turnZ + 0.05f), new Vector3(mid + right - wide * 0.5f - 0.2f, Landing, turnZ + 0.05f));
        Rail(new Vector3(mid + right - wide * 0.5f - 0.12f, 0.8f, foot + 1.0f), new Vector3(mid + right - wide * 0.5f - 0.12f, Landing, turnZ));
        Rail(new Vector3(mid + left + wide * 0.5f + 0.12f, Landing, turnZ), new Vector3(mid + left + wide * 0.5f + 0.12f, Gallery, g1 - 0.05f));
        for (int k = 0; k < 5; k++)
        {
            float x = mid - 3.2f + 1.6f * k, long_ = 1.5f + 0.35f * (k % 2);
            foreach (bool back in new[] { false, true })
                new Grown(r).Sheet(4, 6, (i, j) => new Vector3(x + (i / 4f - 0.5f) * 0.9f, Gallery - 0.2f - long_ * j / 6f, g1 + 0.06f + 0.05f * Mathf.Sin(i * 1.3f + j * 0.6f + k)), (i, j) => j == 5 || j == 0 ? CityLooks.Linen : j == 2 + k % 2 && i is 1 or 2 ? CityLooks.Soot : k % 2 == 0 ? BoneSkin.Ochre : CityLooks.OldOchre, false, back);
        }
        Bench(r, new Vector3(mid, Gallery, 18.6f), 0f, 3.2f, seed);
        foreach (int s in new[] { -1, 1 }) Bench(r, new Vector3(mid + s * 5.2f, 0f, 17.6f), 90f - s * 30f, 2.6f, seed + s);
        BoneHomeThings.Set(r, new Vector3(mid + 2.9f, 0f, 21.6f), 200f, p => BoneHomeThings.Hearth(p, seed, true), false);
        BoneHomeThings.Set(r, new Vector3(mid - 6.3f, 0f, 18.4f), 70f, p => BoneHomeWork.Work(p, "tallies", seed), false);
        BoneHomeThings.Set(r, new Vector3(mid + 7f, 0f, 18.6f), -80f, p => BoneHomeWork.Work(p, "chart", seed), false);
        BoneParts.Slab(r, BoneSkin.Ochre, new Vector3(mid - 1.2f, 0.03f, 21.4f), new Vector3(2.4f, 0.03f, 7f), Quaternion.Euler(0f, 3f, 0f), KitPart.Floor);
        for (int i = 0; i < 6; i++) BoneSkin.Lamp(r, new Vector3(mid + (i % 2 == 0 ? -3.2f : 3.2f), 13.4f, 17.2f + 1.7f * i), i % 3 == 0 ? 4.2f : 7.6f, seed + i, 1.7f, false, 0.6f);
        for (int i = 0; i < 5; i++) BoneSkin.Lamp(r, new Vector3(mid + 4.6f * KitNoise.Hash(seed, i, 9041) * (0.3f + 0.13f * i), 5.2f + 0.2f * i, 3.5f + 2f * i), 0.9f, seed + i, 1.5f, false, 0.5f);
        BoneSkin.Smoke(r, new Vector3(mid, 15.4f, 21f), 0.8f);
    }
}
