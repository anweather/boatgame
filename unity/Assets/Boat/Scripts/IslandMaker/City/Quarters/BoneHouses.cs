using System;
using System.Collections.Generic;
using UnityEngine;

// The bone town's houses, each a building kit recipe raised from its shell (BoneShell): the leaning house of two floors, its face bowed out over the lane and its rib tips crossing toward the house across it; the burrow, one floor under a turf back banked with earth; the shop, a leaning house with its goods on a counter under an awning; the inn, the same made long; and the heaped hut, round, of ribs and kelp. The street is z = 0 and the face may lean out past it; a real stair climbs inside to every upper floor; who lives there furnishes it (BoneHomes).
public sealed class BoneFrame
{
    public const float Level = 2.42f, StairRun = 2.75f, StairWide = 0.62f, StairOff = 1.04f;

    public BoneShell shell;
    public float mid, door, stairFrom, room0, room1;
    public int hand, seed;
    public bool tall, long_;
    public BoneHome home;
    public Standing standing;

    public float StairX => mid + hand * StairOff;
    public float StairTo => stairFrom + StairRun;
    public float Inner(float y) => shell.In(0.15f).HalfAt(y);
}

public static class BoneHouses
{
    static float U(int seed, int k, int salt) => BoneSkin.U(seed, k, salt);

    public static float DoorOff(float wide, int seed) => -Hand(seed) * (wide >= 4.6f ? 0.6f : 0.35f);

    public static int Hand(int seed) => U(seed, 11, 8901) < 0.5f ? -1 : 1;

    public static BoneFrame FrameOf(SettlementBuilding b)
    {
        string form = b.household.use;
        bool tall = form is "leaning" or "shop" or "inn";
        float mid = b.wide * 0.5f, jut = !tall ? 0.3f : 0.62f + 0.32f * U(b.seed, 12, 8901);
        var f = new BoneFrame
        {
            seed = b.seed, tall = tall, long_ = form == "inn", mid = mid, hand = Hand(b.seed), standing = b.household.standing, home = BoneHomes.Of(b.household.name),
            shell = new BoneShell(mid - 0.1f, b.eaves, 0.34f, b.deep - 0.25f, jut, tall ? 2.05f : 1.6f), stairFrom = 2.35f,
        };
        f.door = mid + DoorOff(b.wide, b.seed);
        f.room0 = f.shell.front + 0.25f;
        f.room1 = f.shell.back - 0.2f;
        return f;
    }

    public static void Make(KitRecipe r, SettlementBuilding b, Action<KitRecipe, BoneFrame> roofed = null, Action<KitRecipe, BoneFrame> furnished = null)
    {
        var f = FrameOf(b);
        bool poor = f.standing == Standing.Low;
        float turf = f.tall ? 0.42f + 0.3f * U(f.seed, 13, 8901) : 0.12f + 0.15f * U(f.seed, 13, 8901);
        if (furnished == null) BoneSkin.Lining(r, f.shell, f.mid, f.home.wall, f.tall ? CityLooks.PaleHide : BoneParts.Rye);
        if (roofed != null) roofed(r, f);
        else
        {
            BoneSkin.Thatch(r, f.shell, f.mid, f.seed, turf, poor);
            BoneSkin.End(r, f.shell, f.mid, f.shell.back, turf < 0.3f ? BoneSkin.Turf : BoneSkin.DarkKelp, false);
            BoneSkin.Pane(r, new Vector3(f.mid, f.tall ? BoneFrame.Level + 1.1f : 1.5f, f.shell.back + 0.1f), Quaternion.Euler(0f, 180f, 0f), 0.55f, 0.55f, f.seed, false);
            BoneSkin.Inside(r, new Vector3(f.mid, f.tall ? BoneFrame.Level + 1.1f : 1.5f, f.shell.back - 0.16f), Quaternion.Euler(0f, 180f, 0f), 0.5f, 0.5f);
            Bank(r, f);
            Bones(r, f, poor);
        }
        Face(r, f);
        Floors(r, f);
        Chimney(r, f);
        if (b.household.use == "shop") Counter(r, f);
        if (f.long_) InnFront(r, f);
        if (furnished != null)
        {
            furnished(r, f);
            r.Block(SolidShape.Prism, BoneSkin.Turf, new Vector3(0.1f, 0f, 0.3f), new Vector3(b.wide - 0.1f, b.eaves, b.deep - 0.2f));
            return;
        }
        BoneHomes.Lay(r, f);
        r.Room(new Vector3(f.mid - f.shell.half + 0.4f, BoneParts.Floor, f.room0 + 0.3f), new Vector3(f.mid + f.shell.half - 0.4f, 2f, f.room1 - 0.3f));
        r.Block(SolidShape.Prism, BoneSkin.Turf, new Vector3(0.1f, 0f, 0.3f), new Vector3(b.wide - 0.1f, b.eaves, b.deep - 0.2f));
    }

    static void Bank(KitRecipe r, BoneFrame f)
    {
        float high = f.tall ? 0.75f : 1.25f;
        foreach (int side in new[] { -1, 1 })
            new Grown(r).Sheet(5, 2, (i, j) =>
            {
                float u = i / 5f, y = high * (0.35f + 0.65f * u) * (0.85f + 0.3f * U(f.seed, i + 5 * side, 8903));
                return new Vector3(f.mid + side * (f.shell.HalfAt(y * (1f - j * 0.5f)) + 0.16f * j + 0.08f), j == 2 ? -0.25f : y * (1f - 0.35f * j), Mathf.Lerp(f.shell.front + 0.25f, f.shell.back + 0.15f, u));
            }, (_, _) => BoneSkin.Turf, false, side > 0);
    }

    static List<Vector3> Arch(BoneFrame f, int side, float off, Func<float, float> z, float from = 0f, float past = 0f, float out_ = 0f, int n = 7)
    {
        var line = new List<Vector3>();
        for (int i = 0; i <= n; i++)
        {
            Vector2 p = f.shell.At(Mathf.Lerp(from, 1f, i / (float)n)), o = f.shell.Out(Mathf.Lerp(from, 1f, i / (float)n));
            line.Add(new Vector3(f.mid + side * Mathf.Max(0.02f, p.x + o.x * off), p.y + o.y * off, z(p.y)));
        }
        if (past <= 0f) return line;
        var top = line[^1];
        line.Add(top + new Vector3(-side * past * 0.42f, past * 0.45f, -out_ * 0.45f));
        line.Add(top + new Vector3(-side * past * 0.55f, past, -out_));
        return line;
    }

    static void Bones(KitRecipe r, BoneFrame f, bool poor)
    {
        r.Begin(KitPart.Arch, BoneSkin.Ivory);
        float thick = (f.long_ ? 0.24f : f.tall ? 0.165f : 0.14f) * (0.9f + 0.25f * U(f.seed, 21, 8901));
        foreach (int side in new[] { -1, 1 })
        {
            float past = (f.tall ? 1.0f : 0.65f) * (0.75f + 0.6f * U(f.seed, 22 + side, 8901));
            string look = f.standing == Standing.High ? BoneSkin.Honey : poor ? BoneSkin.Grey : BoneSkin.BoneOf(f.seed + side, 0.22f);
            BoneSkin.Rib(r, Arch(f, side, 0.04f, y => f.shell.Face(y) - 0.12f - 0.05f * side, 0f, past, f.tall ? 0.55f : 0.25f), thick, thick * 0.4f, f.seed + side, look, 0.16f, 8, 12);
            BoneSkin.Drum(r, new Vector3(f.mid + side * (f.shell.half + 0.02f), -0.22f, f.shell.front - 0.12f), thick * 3.4f, 0.5f, f.seed + 40 + side);
            BoneSkin.Rib(r, Arch(f, side, 0.1f, _ => f.shell.back + 0.08f, 0f, past * 0.6f, -0.2f), thick * 0.8f, thick * 0.4f, f.seed + 7 + side, BoneSkin.Grey, 0.3f, 6, 8);
            int mids = Mathf.Max(1, Mathf.RoundToInt((f.shell.back - f.shell.front) / 2.4f) - 1);
            for (int k = 1; k <= mids; k++)
            {
                float z = Mathf.Lerp(f.shell.front, f.shell.back, k / (mids + 1f));
                BoneSkin.Rib(r, Arch(f, side, 0.08f, _ => z - 0.06f * side, 0.86f, past * (0.35f + 0.4f * U(f.seed, 30 + k * 2 + side, 8901)), 0f, 2), thick * 0.55f, thick * 0.3f, f.seed + 60 + k * 2 + side, null, 0f, 6, 6);
            }
        }
        int inner = Mathf.Max(3, Mathf.RoundToInt((f.room1 - f.room0) / 1.75f));
        var s = f.shell.In(0.2f);
        for (int k = 0; k <= inner; k++)
        {
            float z = Mathf.Lerp(f.room0 + 0.1f, f.room1 - 0.1f, k / (float)inner);
            foreach (int side in new[] { -1, 1 })
            {
                var line = new List<Vector3>();
                for (int i = 0; i <= 6; i++)
                {
                    var p = s.At(i / 6f);
                    line.Add(new Vector3(f.mid + side * p.x, p.y, Mathf.Max(z, s.Face(p.y) + 0.12f)));
                }
                BoneSkin.Rib(r, line, 0.085f, 0.055f, f.seed + k * 2 + side, k % 2 == 0 ? BoneSkin.Honey : BoneSkin.Ivory, 0f, 6, 8, true, false);
            }
        }
    }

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

    static void Face(KitRecipe r, BoneFrame f)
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
        if (!f.tall) return;
        BoneSkin.Pane(r, new Vector3(f.mid, window, s.Face(window) - 0.06f), TiltAt(s, window), 0.82f, 0.8f, seed + 5);
        BoneSkin.Inside(r, new Vector3(f.mid, window, s.Face(window) + 0.17f), TiltAt(s, window), 0.76f, 0.74f);
        if (!f.long_) return;
        foreach (float x in new[] { -1.75f, 1.75f }) BoneSkin.Pane(r, new Vector3(f.mid + x, window - 0.05f, s.Face(window) - 0.08f), TiltAt(s, window), 0.7f, 0.66f, seed + 6);
    }

    static void Floors(KitRecipe r, BoneFrame f)
    {
        float half = f.shell.half - 0.12f;
        BoneParts.InnerFloor(r, f.mid - half, f.shell.front - 0.05f, f.mid + half, f.shell.back, f.home.floor);
        r.Within = true;
        r.Begin(KitPart.Floor, BoneParts.Rye);
        BoneSkin.BoneSolid(r, f.home.mat, new Vector3(f.mid - f.hand * 0.35f, 0.035f, Mathf.Lerp(f.room0, f.room1, 0.46f)), new Vector3(1.35f, 0.02f, 2.5f), Quaternion.Euler(0f, 4f, 0f));
        BoneSkin.BoneSolid(r, BoneParts.OldRye, new Vector3(f.mid - f.hand * 0.35f, 0.032f, Mathf.Lerp(f.room0, f.room1, 0.46f)), new Vector3(1.6f, 0.02f, 2.75f), Quaternion.Euler(0f, 4f, 0f));
        r.Within = false;
        if (!f.tall) return;
        const float level = BoneFrame.Level;
        float x0 = f.mid - f.Inner(level) + 0.02f, x1 = f.mid + f.Inner(level) - 0.02f, open0 = f.StairX - 0.42f, open1 = f.StairX + 0.42f, z0 = f.stairFrom + 0.3f, z1 = f.StairTo - 0.02f, start = f.shell.Face(level) + 0.16f, end = f.shell.back - 0.05f;
        r.Within = true;
        r.Begin(KitPart.Decking, BoneSkin.Honey);
        int n = Mathf.RoundToInt((end - start) / 0.3f);
        for (int i = 0; i < n; i++)
        {
            float a = Mathf.Lerp(start, end, i / (float)n), b = Mathf.Lerp(start, end, (i + 1f) / n) - 0.012f;
            string look = U(f.seed, i, 8921) < 0.22f ? CityLooks.Cob : i % 3 == 0 ? BoneSkin.Ivory : BoneSkin.Honey;
            void Board(float p, float q, float from, float to)
            {
                if (q - p > 0.05f && to - from > 0.01f) BoneSkin.BoneSolid(r, look, new Vector3((p + q) * 0.5f, level - 0.05f, (from + to) * 0.5f), new Vector3(q - p, 0.1f, to - from), Quaternion.identity);
            }
            Board(x0, x1, a, Mathf.Min(b, z0));
            Board(x0, open0, Mathf.Max(a, z0), Mathf.Min(b, z1));
            Board(open1, x1, Mathf.Max(a, z0), Mathf.Min(b, z1));
            Board(x0, x1, Mathf.Max(a, z1), b);
        }
        r.Within = false;
        for (float z = f.room0 + 0.6f; z < f.room1; z += 1.5f)
        {
            bool cut = z > z0 - 0.1f && z < z1 + 0.1f;
            float a = cut && f.hand < 0 ? open1 + 0.06f : x0, b = cut && f.hand > 0 ? open0 - 0.06f : x1;
            BoneSkin.Rib(r, new[] { new Vector3(a, level - 0.17f, z), new Vector3((a + b) * 0.5f, level - 0.15f, z), new Vector3(b, level - 0.17f, z) }, 0.085f, 0.08f, f.seed + (int)(z * 9f), BoneSkin.Honey, 0f, 6, 3, true, false);
        }
        BoneSkin.Stair(r, new Vector3(f.StairX, BoneParts.Floor, f.stairFrom), new Vector3(f.StairX, level, f.StairTo), BoneFrame.StairWide);
        float rail = f.hand > 0 ? open0 - 0.04f : open1 + 0.04f;
        foreach (float z in new[] { z0 - 0.02f, Mathf.Lerp(z0, z1, 0.5f), z1 - 0.1f }) BoneSkin.Rod(r, BoneSkin.Ivory, new Vector3(rail, level, z), new Vector3(rail, level + 0.85f, z), 0.04f, 0.03f, true);
        BoneSkin.Rod(r, BoneSkin.Honey, new Vector3(rail, level + 0.84f, z0 - 0.1f), new Vector3(rail, level + 0.86f, z1), 0.04f, 0.035f, true);
        BoneSkin.Rod(r, BoneSkin.Honey, new Vector3(open0, level + 0.84f, z0 - 0.06f), new Vector3(open1, level + 0.84f, z0 - 0.06f), 0.04f, 0.035f, true);
    }

    static void Chimney(KitRecipe r, BoneFrame f)
    {
        if (!f.tall)
        {
            float z = Mathf.Lerp(f.shell.front, f.shell.back, 0.62f), y = f.shell.high;
            r.Begin(KitPart.Tower, BoneSkin.Grey);
            BoneSkin.Drum(r, new Vector3(f.mid, y - 0.08f, z), 0.62f, 0.4f, f.seed + 9, BoneSkin.Grey);
            BoneSkin.Drum(r, new Vector3(f.mid, y + 0.28f, z), 0.5f, 0.3f, f.seed + 10, CityLooks.Soot);
            BoneSkin.Smoke(r, new Vector3(f.mid, y + 0.6f, z), 0.7f);
            return;
        }
        var at = FireAt(f);
        float x = at.x - f.hand * 0.12f, out_ = f.shell.HighAt(Mathf.Abs(x - f.mid)) - 0.15f, top = f.shell.high + (f.long_ ? 1.1f : 0.55f) + 0.35f * U(f.seed, 51, 8901), wide = f.long_ ? 0.66f : 0.5f;
        for (int k = 0; k < 40; k++)
        {
            float y = 0.95f + k * 0.42f;
            if (y > top) break;
            bool inside = y < out_ + 0.1f;
            BoneSkin.Drum(r, new Vector3(x + 0.03f * KitNoise.Hash(f.seed, k, 8925), y, at.z), wide * (1f - 0.012f * k), 0.43f, f.seed + k * 3, y + 0.5f > top ? CityLooks.Soot : null, inside);
        }
        if (top - out_ > 0.8f) BoneParts.Slab(r, BoneSkin.Grey, new Vector3(x, (out_ + 0.5f + top) * 0.5f, at.z), new Vector3(wide * 0.5f, top - out_ - 0.5f, wide * 0.5f), Quaternion.identity, KitPart.Tower);
        BoneSkin.Smoke(r, new Vector3(x, top + 0.45f, at.z), f.long_ ? 1.3f : 0.8f);
    }

    public static Vector3 FireAt(BoneFrame f) => f.tall ? new Vector3(f.mid - f.hand * (f.Inner(1f) - 0.42f), 0f, f.long_ ? 6.2f : 3.9f) : new Vector3(f.mid, 0f, Mathf.Lerp(f.shell.front, f.shell.back, 0.62f));

    static void Counter(KitRecipe r, BoneFrame f)
    {
        float x = f.mid + f.hand * (f.shell.half * 0.56f), z = f.shell.front;
        BoneParts.Slab(r, BoneSkin.Ivory, new Vector3(x, 0.92f, z - 0.29f), new Vector3(1.75f, 0.07f, 0.5f), Quaternion.Euler(-2f, 0f, 1f), KitPart.Plank);
        foreach (float s in new[] { -0.7f, 0.7f }) for (int k = 0; k < 2; k++) BoneSkin.Drum(r, new Vector3(x + s, -0.05f + 0.46f * k, z - 0.3f), 0.42f, 0.47f, f.seed + k * 5);
        BoneHomes.Goods(r, new Vector3(x, 0.96f, z - 0.29f), f.home.work, f.seed);
        Vector3 a = new(f.mid - f.shell.half + 0.15f, 2.55f, z - 0.05f), b = new(f.mid + f.shell.half - 0.15f, 2.55f, z - 0.05f), c = b + new Vector3(0.05f, -0.42f, -1.0f), d = a + new Vector3(-0.05f, -0.42f, -1.0f);
        BoneSkin.Sail(r, a, b, c, d, 0.07f, f.home.awning, BoneSkin.DarkHide, f.seed, null, true);
        foreach (int s in new[] { -1, 1 }) BoneSkin.Rib(r, new[] { new Vector3(f.mid + s * (f.shell.half - 0.1f), 1.5f, z - 0.1f), new Vector3(f.mid + s * (f.shell.half - 0.05f), 1.95f, z - 0.65f), new Vector3(f.mid + s * (f.shell.half - 0.1f), 2.13f, z - 1.05f) }, 0.05f, 0.03f, f.seed, null, 0f, 5, 4);
        BoneParts.Sign(r, new Vector3(f.mid - f.hand * (f.shell.half - 0.25f), 3.0f, f.shell.Face(3f) - 0.1f), 0f, f.home.sign, f.seed);
    }

    static void InnFront(KitRecipe r, BoneFrame f)
    {
        float z = f.shell.front;
        BoneParts.Sign(r, new Vector3(f.mid - f.hand * 2.2f, 3.35f, f.shell.Face(3.3f) - 0.1f), 0f, "inn", f.seed);
        foreach (float x in new[] { -2.6f, 2.6f }) BoneSkin.Lamp(r, new Vector3(f.mid + x, 2.75f, z - 0.75f), 0.3f, f.seed, 1.3f, false, 0.7f);
    }

    const float PaneAt = 1.95f;

    public static void Hut(KitRecipe r, SettlementBuilding b, bool paned = true)
    {
        int seed = b.seed;
        var home = BoneHomes.Of(b.household.name);
        float reach = Mathf.Min(b.wide * 0.5f, 2.6f) - 0.12f, cx = b.wide * 0.5f, cz = b.deep - reach - 0.15f, high = b.eaves, z0 = 0.2f;
        var tunnel = new BoneShell(0.96f, 2.45f, z0, cz - reach * 0.55f, 0.18f, 1.4f);
        float Radius(float y) => reach * Mathf.Pow(Mathf.Max(0f, 1f - Mathf.Pow(Mathf.Clamp01(y / high), 1.9f)), 0.8f);
        bool Under(Vector3 p, float slack) => p.z < cz && Mathf.Abs(p.x - cx) < tunnel.HalfAt(p.y) + slack && p.y < tunnel.high + slack * 0.5f;
        Vector3 On(float a, float y, float off) => new(cx + Mathf.Sin(a) * (Radius(y) + off), y, cz - Mathf.Cos(a) * (Radius(y) + off));
        const int courses = 10, round = 40;
        float Y(float t) => high * Mathf.Sin(Mathf.PI * 0.5f * t);
        var g = new Grown(r) { shown = GrownShown.Whole };
        for (int c = 0; c < courses; c++)
        {
            float t0 = c / (float)courses, t1 = (c + 1f) / courses;
            int row = c;
            Vector3 P(int i, int j)
            {
                float a = 2f * Mathf.PI * (i + 0.5f * (row % 2)) / round, t = j == 0 ? t0 - (c == 0 ? 0f : 0.02f + 0.13f * U(seed, row * 31 + i, 8931) * U(seed, row * 35 + i, 8932)) : Mathf.Lerp(t0, t1 + 0.015f, j / 2f);
                return On(a, Y(Mathf.Clamp01(t)), j == 0 ? 0.2f + 0.06f * U(seed, row * 33 + i, 8933) : j == 1 ? 0.14f : 0.03f);
            }
            g.Sheet(round, 2, P, (i, _) => row <= 1 || row >= 8 && U(seed, row * 7 + i / 3, 8935) < 0.7f ? BoneSkin.Turf : BoneSkin.KelpOf(seed, row * 23 + i, true), true, false, (i, j) => Under((P(i, 0) + P((i + 1) % round, 2)) * 0.5f, 0.12f));
        }
        new Grown(r) { shown = GrownShown.Plain }.Sheet(9, 4, (i, j) => On(2f * Mathf.PI * (i + 0.5f) / 9f, Y(j / 4f), 0.1f), (_, j) => j == 0 ? BoneSkin.Turf : BoneSkin.DarkKelp, true);
        new Grown(r) { shown = GrownShown.Whole, within = true }.Sheet(round, 7, (i, j) => On(2f * Mathf.PI * i / round, Y(j / 7f) * 0.965f, -0.1f), (_, j) => j < 3 ? home.wall : BoneParts.OldRye, true, true, (i, j) => Under(On(2f * Mathf.PI * (i + 0.5f) / round, Y((j + 0.5f) / 7f), -0.1f), 0.02f) || paned && Vector3.Distance(On(2f * Mathf.PI * (i + 0.5f) / round, Y((j + 0.5f) / 7f), 0f), On(PaneAt, 1.5f, 0f)) < 0.36f);
        if (paned) BoneSkin.Inside(r, On(PaneAt, 1.5f, -0.12f), Quaternion.Euler(0f, -PaneAt * Mathf.Rad2Deg, 0f), 0.76f, 0.76f);
        float[] rises = { 0.06f, 0.4f, 0.8f, 0.87f, 0.97f, 1.04f };
        string woven = U(seed, 5, 8993) < 0.5f ? BoneSkin.Ochre : CityLooks.Woad;
        new Grown(r) { shown = GrownShown.Whole, within = true }.Sheet(round, 5, (i, j) => On(2f * Mathf.PI * i / round, rises[j], -0.14f), (i, j) => j == 3 ? (i % 2 == 0 ? woven : CityLooks.Linen) : j is 2 or 4 ? BoneSkin.DarkHide : i % 2 == 0 ? BoneParts.Rye : BoneParts.OldRye, true, true, (i, j) => Under(On(2f * Mathf.PI * (i + 0.5f) / round, rises[j], -0.1f), 0.02f));
        BoneSkin.Thatch(r, tunnel, cx, seed + 3, 0.3f, true);
        BoneSkin.Lining(r, tunnel, cx, BoneSkin.DarkHide, BoneSkin.DarkHide, false);
        var f = new BoneFrame { shell = tunnel, mid = cx, door = cx, hand = Hand(seed), seed = seed, home = home, standing = Standing.Low, room0 = z0 + 0.25f, room1 = b.deep - 0.4f };
        foreach (int side in new[] { -1, 1 })
        {
            BoneSkin.Rib(r, Arch(f, side, 0.04f, y => tunnel.Face(y) - 0.1f - 0.04f * side, 0f, 0.55f, 0.25f, 5), 0.1f, 0.05f, seed + side, BoneSkin.Grey, 0.2f, 6, 8);
            new Grown(r).Sheet(1, 4, (i, j) =>
            {
                float y = 2.2f * j / 4f;
                return new Vector3(cx + side * Mathf.Lerp(0.5f, tunnel.HalfAt(y), i), y, z0);
            }, (_, _) => BoneSkin.DarkHide, false, side > 0);
        }
        BoneParts.Doorway(r, cx, z0, z0 + 0.8f, BoneDoors.Stuff.Mat, Standing.Low, 0.84f, 1.92f, z0 - 0.12f, false);
        for (int i = 0; i < 6; i++)
        {
            float a = 2f * Mathf.PI * (i + 0.5f) / 6f;
            Vector3 way = new(Mathf.Sin(a), 0f, -Mathf.Cos(a));
            BoneSkin.Rib(r, new[] { On(a, high * 0.8f, 0.14f), On(a, high * 0.94f, 0.1f), new Vector3(cx, high + 0.1f, cz), new Vector3(cx, high + 0.75f + 0.5f * U(seed, i, 8937), cz) - way * 0.45f }, 0.075f, 0.035f, seed + i, null, 0f, 5, 6);
            var line = new List<Vector3>();
            for (int j = 0; j <= 5; j++) line.Add(On(a, Y(j / 5f) * 0.95f, -0.17f));
            if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 0f)) > 20f) BoneSkin.Rib(r, line, 0.07f, 0.045f, seed + 9 + i, BoneSkin.Honey, 0f, 5, 6, true, false);
            if (way.z < -0.5f) continue;
            BoneSkin.Drum(r, new Vector3(cx, -0.15f, cz) + way * (reach + 0.2f), 0.46f, 0.4f, seed + 20 + i);
        }
        if (paned) BoneSkin.Pane(r, On(PaneAt, 1.5f, 0.17f), Quaternion.Euler(0f, -PaneAt * Mathf.Rad2Deg, 0f), 0.42f, 0.42f, seed);
        BoneSkin.Smoke(r, new Vector3(cx, high + 0.3f, cz), 0.6f);
        BoneParts.InnerFloor(r, cx - 0.6f, z0 - 0.05f, cx + 0.6f, cz - reach * 0.6f, home.floor);
        new Grown(r) { within = true }.Sheet(12, 1, (i, j) => new Vector3(cx, BoneParts.Floor, cz) + (j == 0 ? new Vector3(Mathf.Sin(0.5236f * i), 0f, -Mathf.Cos(0.5236f * i)) * (reach - 0.05f) : Vector3.zero), (_, _) => home.floor, true);
        BoneHomes.LayRound(r, new Vector3(cx, BoneParts.Floor, cz), reach - 0.2f, f);
        if (home.lamp) BoneSkin.Lamp(r, new Vector3(cx + 0.55f, 2.25f, z0 - 0.35f), 0.25f, seed);
        r.Room(new Vector3(cx - reach * 0.6f, BoneParts.Floor, cz - reach * 0.6f), new Vector3(cx + reach * 0.6f, 2f, cz + reach * 0.6f));
        r.Block(SolidShape.Cone, BoneSkin.Kelp, new Vector3(0.1f, 0f, b.deep - 2f * reach), new Vector3(b.wide - 0.1f, high, b.deep));
    }
}
