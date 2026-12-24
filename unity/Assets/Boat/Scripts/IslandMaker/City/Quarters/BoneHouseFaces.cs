using System.Collections.Generic;
using UnityEngine;
using static BoneHouses;

// The front a house of the bone town shows its street: planks, plates and mats between its ribs, its upper face in one of its styles, a trader's counter and the inn's front.
public static class BoneHouseFaces
{
    static Quaternion TiltAt(BoneShell s, float y)
    {
        float slope = (s.Face(y + 0.3f) - s.Face(y - 0.3f)) / 0.6f;
        return Quaternion.Euler(Mathf.Atan(slope) * Mathf.Rad2Deg, 0f, 0f);
    }

    static void Slat(KitRecipe r, string look, Vector3 a, Vector3 b, float wide, float thick)
    {
        var d = b - a;
        r.near.Add(new KitSolid(SolidShape.Box, look, r.parts.Count - 1, (a + b) * 0.5f, new Vector3(wide, d.magnitude, thick), Quaternion.Euler(Mathf.Atan2(d.z, d.y) * Mathf.Rad2Deg, 0f, 0f), 12, 0f, BoneForm.Plain));
    }

    public static void Face(KitRecipe r, BoneFrame f)
    {
        var s = f.shell.In(0.03f);
        int seed = f.seed;
        float wide = f.long_ ? 1.15f : BoneParts.DoorWide, high = 1.98f, clear = wide * 0.5f + 0.1f, band = f.tall ? 2.3f : 2.14f, z = f.shell.front;
        float a = f.door - clear, b = f.door + clear;
        int style = (int)(U(seed, 41, 8901) * 3.99f);
        if (f.home.face >= 0) style = f.home.face;
        string back = style switch { 1 => BoneSkin.PaleHide, 2 => BoneSkin.Hide, 3 => BoneSkin.Hide, _ => BoneSkin.DarkHide };
        foreach (bool within in new[] { false, true })
        {
            var g = new Grown(r) { within = within, shown = within ? GrownShown.Whole : GrownShown.Always };
            float off = within ? 0.13f : 0f;
            string look = within ? BoneParts.Rye : back, low = within ? f.home.wall : BoneSkin.DarkHide;
            void Side(bool left) => g.Sheet(1, 3, (i, j) =>
            {
                float y = band * j / 3f, edge = f.mid + (left ? -1f : 1f) * s.HalfAt(y);
                return new Vector3(Mathf.Lerp(left ? edge : b, left ? a : edge, i), y, s.Face(y) + off);
            }, (_, _) => low, false, !within);
            Side(true);
            Side(false);
            g.Sheet(1, 1, (i, j) => new Vector3(i == 0 ? a : b, j == 0 ? high + 0.05f : band, s.Face(band) + off), (_, _) => low, false, !within);
            g.Sheet(4, 5, (i, j) =>
            {
                float y = Mathf.Lerp(band, s.high, j / 5f);
                return new Vector3(f.mid + s.HalfAt(y) * (i / 2f - 1f), y, s.Face(y) + off);
            }, (_, _) => look, false, !within);
        }
        BoneSkin.Wall(r, new Vector3(f.mid + f.shell.half - 0.15f, 0f, z - 0.05f), new Vector3(b + 0.05f, 0f, z - 0.05f), -0.2f, 0.5f, seed, 0.36f, 0.3f);
        BoneSkin.Wall(r, new Vector3(a - 0.05f, 0f, z - 0.05f), new Vector3(f.mid - f.shell.half + 0.15f, 0f, z - 0.05f), -0.2f, 0.5f, seed + 1, 0.36f, 0.3f);
        r.Begin(KitPart.Screen, BoneParts.Baleen);
        float pane = f.mid + f.hand * (f.shell.half * 0.56f), paneHigh = 1.42f;
        bool paned = f.mid + f.hand * f.shell.half - f.hand * 0f != 0f && Mathf.Abs(pane - f.door) > clear + 0.45f;
        int k = 0;
        for (float x = f.mid - s.half + 0.04f; x < f.mid + s.half - 0.08f; k++)
        {
            float w = 0.17f + 0.1f * U(seed, k, 8905), e = Mathf.Min(f.mid + s.half, x + w), m = (x + e) * 0.5f, top = Mathf.Min(s.HighAt(m - f.mid) - 0.05f, band - 0.02f - 0.05f * U(seed, k, 8907)), proud = 0.035f + 0.035f * (k % 2);
            if (!(m > a - 0.04f && m < b + 0.04f) && !(paned && Mathf.Abs(m - pane) < 0.42f) && top > 0.6f)
                Slat(r, U(seed, k, 8909) < 0.24f ? BoneParts.OldBaleen : BoneParts.Baleen, new Vector3(m, 0.36f, z - proud), new Vector3(m, top, s.Face(top) - proud), e - x - 0.012f, 0.05f);
            else if (paned && Mathf.Abs(m - pane) < 0.42f) Slat(r, BoneParts.Baleen, new Vector3(m, 0.36f, z - proud), new Vector3(m, paneHigh - 0.38f, z - proud), e - x - 0.012f, 0.05f);
            x = e;
        }
        if (paned)
        {
            BoneSkin.Pane(r, new Vector3(pane, paneHigh, z - 0.05f), Quaternion.identity, 0.62f, 0.62f, seed);
            BoneSkin.Inside(r, new Vector3(pane, paneHigh, z + 0.17f), Quaternion.identity, 0.58f, 0.58f);
        }
        Upper(r, f, s, style, band);
        BoneSkin.Rib(r, new[] { new Vector3(f.mid - s.HalfAt(band) + 0.02f, band, s.Face(band) - 0.1f), new Vector3(f.mid, band + 0.1f, s.Face(band) - 0.16f), new Vector3(f.mid + s.HalfAt(band) - 0.02f, band, s.Face(band) - 0.1f) }, 0.085f, 0.075f, seed + 3, BoneSkin.Ivory, 0f, 6, 5);
        BoneParts.Doorway(r, f.door, z, f.room0 + 0.55f, BoneDoors.Stuff.Plates, f.standing, wide, high, z - 0.14f, false);
        string cloth = U(seed, 42, 8901) < 0.42f ? BoneSkin.Ochre : U(seed, 43, 8901) < 0.5f ? BoneSkin.Honey : BoneSkin.Grey;
        BoneSkin.Blade(r, new Vector3(f.door, high + 0.1f, z - 0.2f), Quaternion.Euler(-14f, 0f, 5f * KitNoise.Hash(seed, 3, 8911)), wide * 1.62f, 0.56f, cloth);
        BoneParts.Slab(r, BoneSkin.Grey, new Vector3(f.door, -0.03f, z - 0.32f), new Vector3(wide + 0.35f, 0.16f, 0.5f), Quaternion.Euler(0f, 4f * KitNoise.Hash(seed, 2, 8911), 0f), KitPart.Floor);
        if (f.home.lamp) BoneSkin.Lamp(r, new Vector3(f.door + f.hand * (clear + 0.2f), band + 0.02f, s.Face(band) - 0.42f), 0.24f, seed, 1f);
    }

    static void Upper(KitRecipe r, BoneFrame f, BoneShell s, int style, float band)
    {
        int seed = f.seed;
        float window = f.tall ? BoneFrame.Level + 1.18f : 0f;
        bool Holds(float x, float y) => f.tall && Mathf.Abs(x - f.mid) < 0.52f && Mathf.Abs(y - window) < 0.52f;
        r.Begin(KitPart.Panel, BoneSkin.Hide);
        if (style == 0)
            for (float x = -s.HalfAt(band) + 0.1f; x < s.HalfAt(band) - 0.05f; x += 0.21f)
            {
                float top = Mathf.Min(s.HighAt(x), s.HighAt(x + 0.1f)) - 0.1f - 0.14f * U(seed, (int)(x * 40f), 8913), proud = 0.05f + 0.03f * U(seed, (int)(x * 50f), 8915);
                string look = U(seed, (int)(x * 60f), 8917) < 0.25f ? BoneParts.OldBaleen : BoneParts.Baleen;
                void Plate(float y0, float y1)
                {
                    for (float y = y0; y < y1 - 0.05f; y += 1.1f)
                    {
                        float e = Mathf.Min(y1, y + 1.12f);
                        Slat(r, look, new Vector3(f.mid + x + 0.1f, y, s.Face(y) - proud), new Vector3(f.mid + x + 0.1f, e, s.Face(e) - proud), 0.19f, 0.04f);
                    }
                }
                if (f.tall && Mathf.Abs(x + 0.1f) < 0.52f)
                {
                    Plate(band, window - 0.5f);
                    Plate(window + 0.55f, top);
                }
                else Plate(band, top);
            }
        else if (style == 2)
            for (int row = 0; band + 0.3f + row * 0.44f < s.high - 0.25f; row++)
            {
                float y = band + 0.24f + row * 0.44f, half = s.HalfAt(y + 0.2f) - 0.08f;
                int n = Mathf.Max(1, Mathf.RoundToInt(2f * half / 0.5f));
                for (int i = 0; i < n; i++)
                {
                    float x = f.mid - half + 2f * half * (i + 0.5f) / n;
                    if (Holds(x, y)) continue;
                    BoneParts.Slab(r, BoneSkin.BoneOf(seed + row * 19 + i, 0.35f), new Vector3(x, y, s.Face(y) - 0.07f - 0.03f * (row % 2)), new Vector3(2f * half / n + 0.05f, 0.54f, 0.04f), TiltAt(s, y) * Quaternion.Euler(-7f, 0f, 7f * KitNoise.Hash(seed, row * 9 + i, 8919)));
                }
            }
        Studs(r, f, s, style, band, seed, window);
        if (!f.tall) return;
        BoneSkin.Pane(r, new Vector3(f.mid, window, s.Face(window) - 0.06f), TiltAt(s, window), 0.82f, 0.8f, seed + 5);
        BoneSkin.Inside(r, new Vector3(f.mid, window, s.Face(window) + 0.17f), TiltAt(s, window), 0.76f, 0.74f);
        if (!f.long_) return;
        foreach (float x in new[] { -1.75f, 1.75f }) BoneSkin.Pane(r, new Vector3(f.mid + x, window - 0.05f, s.Face(window) - 0.08f), TiltAt(s, window), 0.7f, 0.66f, seed + 6);
    }

    static void Studs(KitRecipe r, BoneFrame f, BoneShell s, int style, float band, int seed, float window)
    {
        int studs = f.long_ ? 6 : f.tall ? 4 : 3;
        for (int i = 0; i <= studs; i++)
        {
            float x = Mathf.Lerp(-1f, 1f, i / (float)studs) * s.HalfAt(band) * 0.86f;
            if (style is 0 or 2 && i % 2 == 0) continue;
            if (f.tall && Mathf.Abs(x) < 0.5f) continue;
            float top = s.HighAt(x) - 0.06f;
            var line = new List<Vector3>();
            for (int j = 0; j <= 4; j++)
            {
                float y = Mathf.Lerp(band, top, j / 4f);
                line.Add(new Vector3(f.mid + x * (1f - 0.25f * j / 4f * Mathf.Abs(x) / s.half), y, s.Face(y) - 0.12f));
            }
            BoneSkin.Rib(r, line, 0.075f, 0.045f, seed + i, null, 0f, 6, 6);
        }
        if (style is 1 or 3)
            for (int i = 0; i < 5; i++)
            {
                float y = band + 0.35f + i * 0.5f, half = s.HalfAt(y) - 0.12f;
                if (y > s.high - 0.5f || f.tall && Mathf.Abs(y - window) < 0.5f) continue;
                BoneSkin.Rod(r, BoneSkin.DarkHide, new Vector3(f.mid - half, y, s.Face(y) - 0.05f), new Vector3(f.mid + half, y + 0.05f, s.Face(y) - 0.05f), 0.022f);
            }
        if (f.home.mark)
            for (int i = 0; i < 5; i++) BoneParts.Slab(r, BoneSkin.Ochre, new Vector3(f.mid + (i - 2) * 0.24f, s.high * 0.84f - 0.09f * Mathf.Abs(i - 2), s.Face(s.high * 0.84f) - 0.13f), new Vector3(0.09f, 0.36f, 0.015f), TiltAt(s, s.high * 0.8f) * Quaternion.Euler(0f, 0f, (i - 2) * 11f));
    }

    public static void Counter(KitRecipe r, BoneFrame f)
    {
        float x = f.mid + f.hand * (f.shell.half * 0.56f), z = f.shell.front;
        BoneParts.Slab(r, BoneSkin.Ivory, new Vector3(x, 0.92f, z - 0.29f), new Vector3(1.75f, 0.07f, 0.5f), Quaternion.Euler(-2f, 0f, 1f), KitPart.Plank);
        foreach (float s in new[] { -0.7f, 0.7f }) for (int k = 0; k < 2; k++) BoneSkin.Drum(r, new Vector3(x + s, -0.05f + 0.46f * k, z - 0.3f), 0.42f, 0.47f, f.seed + k * 5);
        BoneHomeLaying.Goods(r, new Vector3(x, 0.96f, z - 0.29f), f.home.work, f.seed);
        Vector3 a = new(f.mid - f.shell.half + 0.15f, 2.55f, z - 0.05f), b = new(f.mid + f.shell.half - 0.15f, 2.55f, z - 0.05f), c = b + new Vector3(0.05f, -0.42f, -1.0f), d = a + new Vector3(-0.05f, -0.42f, -1.0f);
        BoneSkin.Sail(r, a, b, c, d, 0.07f, f.home.awning, BoneSkin.DarkHide, f.seed, null, true);
        foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(f.mid + s * (f.shell.half - 0.1f), 1.5f, z - 0.1f), new Vector3(f.mid + s * (f.shell.half - 0.05f), 1.95f, z - 0.65f), new Vector3(f.mid + s * (f.shell.half - 0.1f), 2.13f, z - 1.05f) }, 0.05f, 0.03f, f.seed, null, 0f, 5, 4);
        BoneParts.Sign(r, new Vector3(f.mid - f.hand * (f.shell.half - 0.25f), 3.0f, f.shell.Face(3f) - 0.1f), 0f, f.home.sign, f.seed);
    }

    public static void InnFront(KitRecipe r, BoneFrame f)
    {
        float z = f.shell.front;
        BoneParts.Sign(r, new Vector3(f.mid - f.hand * 2.2f, 3.35f, f.shell.Face(3.3f) - 0.1f), 0f, "inn", f.seed);
        foreach (float x in new[] { -2.6f, 2.6f }) BoneSkin.Lamp(r, new Vector3(f.mid + x, 2.75f, z - 0.75f), 0.3f, f.seed, 1.3f, false, 0.7f);
    }
}
