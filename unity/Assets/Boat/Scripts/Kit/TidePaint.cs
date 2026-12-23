using System;
using UnityEngine;

// The stilt city's surfaces as paintings (docs/design/studies/city-from-ground/painted/): its walks' and decks' black planks laid across, each its own age, the gaps between them, their grain and pegs, the pale lanes' the same in old boards; its roofs' folded palm leaf, a row a course, four rows fresh, four grey and four old, each course's leaves of their own length over the dark of the course under it; its posts with what the tide leaves on them (Tide is where high water stands on the painting: weed and mussels under it, a crust of oysters at it, bare grained wood over it, running on for as long as the post is); its walls of burnt shell lime worn back to the mud at their foot, and of bare mud; and its plaited gables.
public static class TidePaint
{
    const string Shore = "mangrove";
    static readonly string Black = CityLooks.In(Shore, "blackwood"), Mangrove = CityLooks.In(Shore, "mangrove"), Grey = CityLooks.In(Shore, "greypole"), Nipa = CityLooks.In(Shore, "nipa"), GreyNipa = CityLooks.In(Shore, "greynipa"), OldNipa = CityLooks.In(Shore, "oldnipa"), Mud = CityLooks.In(Shore, "mud"), Shell = CityLooks.In(Shore, "shell");
    public const int Planks = 35, Rows = 12, Ages = 3, Courses = 4, Leaves = 32, Posts = 8;
    public const float Plank = 0.29f, PlankRun = 2.56f, LeafRun = 7.68f, PostHigh = 2.56f, Tide = 0.74f, WallAcross = 10.24f, WallHigh = 3.2f, MudUp = 0.45f;

    public static readonly KitLaying Boarded = new(Planks * Plank, PlankRun, Planks, true), Walled = new(WallAcross, WallHigh, 16), Woven = new(4.8f, 0.8f, 8);

    static float U(int a, int b, int salt) => 0.5f + 0.5f * KitNoise.Hash(a, b, salt);

    static Color Of(string look) => KitPaintings.Seen(look);

    static Color Times(Color c, float by) => new(c.r * by, c.g * by, c.b * by, 1f);

    static float Ease(float from, float to, float x) => HullPaint.Ease(from, to, x);

    static float Weave(float x, float y, int around, int up, int salt) => HullPaint.Woven(x * around, y * up, around, up, salt);

    static int Wrapped(int k, int n) => (k % n + n) % n;

    public static KitPainting Boards(string name, float pale) => Boards(name, Black, CityLooks.OldPlank, pale, Grey, 0.12f, 0.3f);

    public static KitPainting Boards(string name, string most, string pale, float share, string other, float of, float shadow)
    {
        var laid = new Lazy<Color[]>(() =>
        {
            var all = new Color[Planks];
            for (int k = 0; k < Planks; k++)
            {
                float pick = U(k, 1, 9611);
                all[k] = Times(Of(pick < share ? pale : pick < share + of ? other : most), 0.86f + 0.28f * U(k, 2, 9611));
            }
            return all;
        });
        var dark = new Lazy<Color>(() => Times(Of(most), shadow));
        Color At(float u, float v)
        {
            float across = u * Planks;
            int k = Mathf.Min((int)across, Planks - 1);
            float bow = 0.05f * (Weave(k / (float)Planks, v, Planks, 4, 9612) - 0.5f), f = across - k + bow, off = Mathf.Min(f, 1f - f) * Plank;
            float grain = Weave(u, v, Planks * 22, 9, 9613), long_ = Weave(u, v, Planks * 7, 4, 9614), patch = Weave(u, v, Planks, 6, 9615);
            var c = Times(laid.Value[k], 0.82f + 0.2f * grain + 0.18f * long_ + 0.12f * patch);
            float split = Ease(0.93f, 0.99f, Weave(u, v, Planks * 5, 3, 9616));
            c = Color.Lerp(c, dark.Value, 0.6f * split);
            foreach (float at in new[] { 0.21f, 0.71f })
                foreach (float side in new[] { 0.28f, 0.72f })
                {
                    float x = (f - side) * Plank, y = (v - at - 0.012f * U(k, 3, 9611)) * PlankRun, peg = Mathf.Sqrt(x * x + y * y);
                    c = Color.Lerp(c, dark.Value, 0.7f * Ease(0.017f, 0.011f, peg));
                }
            c = Times(c, 1f + 0.16f * Ease(0.03f, 0.016f, off) * Ease(0.009f, 0.015f, off));
            return Color.Lerp(c, dark.Value, Ease(0.0125f, 0.007f, off));
        }
        return new KitPainting(name, 2048, 512, At, laying: Boarded);
    }

    public static float LeafUp(int age, int course, float up) => (age * Courses + Wrapped(course, Courses) + Mathf.Clamp(up, 0.004f, 0.996f)) / Rows;

    public static KitPainting Leafed(string name) => Leafed(name, Nipa, GreyNipa, OldNipa, Leaves);

    public static KitPainting Leafed(string name, string fresh, string grey, string old, int Leaves, string like = null, float share = 1f)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(fresh), Of(grey), Of(old) });
        Color Blade(int row, int leaf, int salt)
        {
            int age = row / Courses;
            float pick = U(row, leaf, salt);
            var own = tones.Value[pick < 0.2f ? (age + 1) % Ages == 0 ? 1 : (age + 1) % Ages : pick < 0.42f ? Mathf.Min(Ages - 1, age + 1) : age];
            return Times(own, 0.86f + 0.26f * U(row, leaf, salt + 1));
        }
        Color At(float u, float v)
        {
            int row = Mathf.Min((int)(v * Rows), Rows - 1);
            float up = v * Rows - row, along = u * Leaves;
            Color Laid(float x, int salt, out float foot, out float edge, out float across)
            {
                int k = Mathf.FloorToInt(x);
                float lean = 0.22f * (U(row, Wrapped(k, Leaves), salt + 2) - 0.5f) * (1f - up);
                int leaf = Wrapped(Mathf.FloorToInt(x + lean), Leaves);
                across = x + lean - Mathf.Floor(x + lean);
                float tip = 1f - Mathf.Abs(2f * across - 1f);
                foot = 0.03f + 0.27f * U(row, leaf, salt + 3) - 0.06f * tip + 0.05f * (Weave(u, v, Leaves * 9, Rows * 2, salt + 4) - 0.5f);
                edge = Mathf.Min(across, 1f - across);
                return Blade(row, leaf, salt);
            }
            var over = Laid(along, 9621, out float foot, out float edge, out float at);
            float rib = Weave(u, v, Leaves * 14, Rows * 2, 9631), streak = Weave(u, v, Leaves * 5, Rows, 9632);
            float shade = 0.8f + 0.24f * rib + 0.16f * streak;
            var c = Times(over, shade * (1f - 0.42f * Ease(0.09f, 0.015f, edge)) * (1f + 0.16f * Ease(0.07f, 0.02f, Mathf.Abs(at - 0.5f))));
            c = Times(c, 1f - 0.4f * Ease(0.7f, 1f, up));
            c = Times(c, 1f + 0.12f * Ease(foot + 0.12f, foot, up));
            if (up >= foot) return c;
            var under = Laid(along + 0.5f, 9641, out _, out float gap, out _);
            return Times(under, shade * (0.5f - 0.2f * Ease(0.12f, 0.02f, gap)) * (0.6f + 0.4f * Ease(foot, foot - 0.12f, up)));
        }
        return new KitPainting(name, 2048, 1536, At, like: like, share: share);
    }

    public static float PostUp(float overTide) => Mathf.Clamp(Tide + overTide / PostHigh, 0.01f, 0.985f);

    static (float off, float own) Lumps(float x, float y, int around, int up, int salt)
    {
        int cx = Mathf.FloorToInt(x), cy = Mathf.FloorToInt(y);
        float least = 9f, own = 0f;
        for (int i = -1; i <= 1; i++)
            for (int j = -1; j <= 1; j++)
            {
                int a = Wrapped(cx + i, around), b = Wrapped(cy + j, up);
                float dx = x - cx - i - 0.5f - 0.7f * (U(a, b, salt) - 0.5f), dy = y - cy - j - 0.5f - 0.7f * (U(a, b, salt + 1) - 0.5f), turn = 3.1f * U(a, b, salt + 3);
                float s = Mathf.Sin(turn), c = Mathf.Cos(turn), size = 0.5f + 0.5f * U(a, b, salt + 2), long_ = (dx * c + dy * s) / size, wide = (dy * c - dx * s) / (0.62f * size), off = Mathf.Sqrt(long_ * long_ + wide * wide);
                if (off < least) (least, own) = (off, U(a, b, salt + 4));
            }
        return (least, own);
    }

    public static KitPainting Post(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(Mangrove), Of(Black), Of(Shell), Of(CityLooks.SeaWeed), Of(Grey) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            int post = Mathf.Min((int)(u * Posts), Posts - 1);
            float high = (v - Tide) * PostHigh, grain = Weave(u, v, Posts * 40, 3, 9651), streak = Weave(u, v, Posts * 13, 2, 9652), patch = Weave(u, v, Posts * 5, 12, 9653), fine = Weave(u, v, Posts * 30, 100, 9654);
            float wood = 0.74f + 0.3f * grain + 0.24f * streak;
            var dry = Times(Color.Lerp(t[0], t[4], 0.35f * U(post, 1, 9655)), wood);
            float wet = Ease(0.2f + 0.12f * patch, 0.03f + 0.1f * patch, high);
            var c = Color.Lerp(dry, Times(t[1], 0.72f + 0.4f * grain + 0.1f * patch), wet);
            if (high > 0.12f) return c;
            float strands = Weave(u, v, Posts * 18, 5, 9656), weed = Ease(0.55f, 0.72f, strands + 0.35f * (patch - 0.5f)) * Ease(-0.22f, -0.5f, high);
            c = Color.Lerp(c, Times(t[3], 0.55f + 0.7f * strands * fine + 0.15f), 0.92f * weed);
            float reach = Ease(0.06f, -0.1f, high) * (0.38f + 0.62f * Ease(-1.05f, -0.35f, high)), x = u * Posts * 9, y = v * 32f;
            var (off, own) = Lumps(x, y, Posts * 9, 32, 9661);
            if (own < reach * 0.8f)
            {
                var oyster = Color.Lerp(Times(t[2], 0.58f + 0.42f * own / 0.8f), t[1], 0.25f * patch);
                c = Color.Lerp(c, Times(c, 0.4f), Ease(1.15f, 0.85f, off));
                c = Color.Lerp(c, Times(oyster, 1.08f - 0.42f * off + 0.16f * (fine - 0.5f)), Ease(0.92f, 0.78f, off));
            }
            var (far, blue) = Lumps(u * Posts * 16, v * 58f, Posts * 16, 58, 9671);
            float bed = Ease(-0.12f, -0.4f, high) * Ease(0.4f, 0.62f, Weave(u, v, Posts * 4, 9, 9672));
            if (blue < bed && own >= reach * 0.8f)
            {
                c = Color.Lerp(c, Times(c, 0.35f), Ease(1.1f, 0.85f, far));
                c = Color.Lerp(c, new Color(0.13f + 0.09f * blue, 0.145f + 0.09f * blue, 0.2f + 0.1f * blue, 1f) * (1.25f - 0.6f * far), Ease(0.92f, 0.75f, far));
                c.a = 1f;
            }
            return c;
        }
        return new KitPainting(name, 1024, 512, At, KitPainting.MetredTo);
    }

    public static KitPainting Limed(string name, string lime, float wear)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(lime), Of(Mud) });
        Color At(float u, float v)
        {
            var t = tones.Value;
            float high = v * WallHigh, broad = Weave(u, v, 13, 4, 9681), patch = Weave(u, v, 41, 13, 9682), fine = Weave(u, v, 230, 72, 9683), brush = Weave(u, v, 60, 220, 9684), run = Weave(u, v, 150, 3, 9685);
            var c = Times(t[0], 0.93f + 0.07f * broad + 0.06f * (patch - 0.5f) + 0.05f * (brush - 0.5f));
            c = Color.Lerp(c, t[1], 0.12f * Ease(0.62f, 0.95f, run) * Ease(WallHigh, 1.2f, high));
            var mud = Clay(t[1], u, v);
            if (wear <= 0f) return c;
            float line = wear * (0.4f + 1.05f * broad + 0.55f * (patch - 0.5f)) + 0.05f * (fine - 0.5f), islands = Ease(0.8f, 0.84f, patch + 0.06f * (fine - 0.5f)) * Ease(wear * 3.2f, wear * 1.1f, high);
            float bare = Mathf.Max(Ease(line + 0.012f, line - 0.012f, high), islands);
            float lip = Ease(line - 0.045f, line - 0.004f, high) * Ease(line + 0.014f, line - 0.004f, high);
            c = Color.Lerp(c, mud, bare);
            return Times(c, 1f - 0.34f * lip);
        }
        return new KitPainting(name, 2048, 640, At, laying: Walled);
    }

    static Color Clay(Color mud, float u, float v)
    {
        float broad = Weave(u, v, 19, 6, 9691), patch = Weave(u, v, 70, 22, 9692), fine = Weave(u, v, 260, 81, 9693), straw = Weave(u, v, 320, 30, 9694), other = Weave(u, v, 90, 100, 9695);
        float crack = Mathf.Abs(Weave(u, v, 37, 12, 9696) - 0.5f) + 0.25f * Mathf.Abs(patch - 0.5f);
        var c = Times(mud, 0.84f + 0.18f * broad + 0.16f * (patch - 0.5f) + 0.12f * (fine - 0.5f));
        c = Color.Lerp(c, Of(GreyNipa), 0.55f * Ease(0.82f, 0.92f, Mathf.Max(straw, other)));
        return Times(c, 1f - 0.45f * Ease(0.016f, 0.005f, crack));
    }

    public static KitPainting Daubed(string name)
    {
        var mud = new Lazy<Color>(() => Of(Mud));
        return new KitPainting(name, 2048, 640, (u, v) => Clay(mud.Value, u, v), laying: Walled);
    }

    public const float BandAcross = 4.8f, BandHigh = 1.2f;

    public static KitPainting Banded(string name, params string[] bands)
    {
        var tones = new Lazy<Color[]>(() => System.Linq.Enumerable.ToArray(System.Linq.Enumerable.Select(bands, Of)));
        int across = 80, up = 5 * bands.Length;
        Color At(float u, float v)
        {
            float x = u * across, y = v * up;
            int i = (int)x, j = Mathf.Min((int)y, up - 1);
            bool level = (i + j) % 2 == 0;
            float a = level ? y - j : x - i, b = level ? x - i : y - j;
            float fibre = level ? Weave(u, v, across * 2, up * 7, 9706) : Weave(u, v, across * 7, up * 2, 9707);
            var c = Times(tones.Value[j / 5], (0.94f + 0.14f * U(level ? j : i, level ? i / 5 : j / 5, 9708)) * (0.78f + 0.28f * Mathf.Sin(Mathf.PI * b)) * (0.88f + 0.22f * fibre));
            return Times(c, 1f - 0.55f * Ease(0.12f, 0.02f, Mathf.Min(a, 1f - a)));
        }
        return new KitPainting(name, 1024, 256, At, KitPainting.MetredTo);
    }

    public static KitPainting Plaited(string name)
    {
        var tones = new Lazy<Color[]>(() => new[] { Of(CityLooks.OldPlait), Of(CityLooks.Plait), Of(Black) });
        const int across = 64, up = 12;
        Color At(float u, float v)
        {
            var t = tones.Value;
            float x = u * across, y = v * up;
            int i = (int)x, j = Mathf.Min((int)y, up - 1);
            bool level = (i + j) % 2 == 0;
            float fx = x - i, fy = y - j, a = level ? fy : fx, b = level ? fx : fy;
            var c = Color.Lerp(t[0], t[1], (j < 6 ? 0.1f : 0.85f) + 0.3f * (U(level ? j : i, level ? i / 6 : j / 6, 9701) - 0.5f));
            float fibre = level ? Weave(u, v, across * 2, up * 7, 9702) : Weave(u, v, across * 7, up * 2, 9703);
            c = Times(c, (0.72f + 0.34f * Mathf.Sin(Mathf.PI * b)) * (0.84f + 0.3f * fibre));
            return Color.Lerp(c, t[2], 0.75f * Ease(0.1f, 0.02f, Mathf.Min(a, 1f - a)));
        }
        return new KitPainting(name, 1024, 192, At, laying: Woven);
    }
}
