using System.Collections.Generic;
using UnityEngine;

// The parts a northern timber town is built of (#1028, the fjord town), as plan shapes over the building kit's: a building's four faces each in its own frame (x along it as one stands before it, y up, z into the wall), a face boarded with lapped boards lying or with boards standing by turns proud, cut round its openings and up its gable, windows with white casings and small panes, a loading hatch, a plank door hung on its leaf, corner and storey boards, stone laid course by course, logs crossing at the corners, and a pitched roof of boards, slates or turf along either way of the plot. Each part says its plain shape too (a wall one box and a gable, a window a dark pane on its casing, a roof two slabs), drawn past the near distance in place of its boards.
public readonly struct TimberFace
{
    public readonly Vector3 from;
    public readonly Quaternion turn;
    public readonly float length;

    public TimberFace(Vector3 from, float turn, float length) : this(from, Quaternion.Euler(0f, turn, 0f), length)
    {
    }

    TimberFace(Vector3 from, Quaternion turn, float length)
    {
        this.from = from;
        this.turn = turn;
        this.length = length;
    }

    public void PlainBox(KitRecipe r, string look, float x0, float x1, float y0, float y1, float z0, float z1) => r.Plain(SolidShape.Box, look, At((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, y1 - y0, z1 - z0), turn);

    public TimberFace Proud(float by) => new(At(0f, 0f, -by), turn, length);

    public Vector3 At(float x, float y, float z) => from + turn * new Vector3(x, y, z);

    public void Box(KitRecipe r, string look, float x0, float x1, float y0, float y1, float z0, float z1, float lean = 0f, float roll = 0f)
    {
        if (x1 - x0 < 0.004f || y1 - y0 < 0.004f || z1 - z0 < 0.004f) return;
        r.Add(SolidShape.Box, look, At((x0 + x1) * 0.5f, (y0 + y1) * 0.5f, (z0 + z1) * 0.5f), new Vector3(x1 - x0, y1 - y0, z1 - z0), turn * Quaternion.Euler(lean, 0f, roll));
    }

    public static TimberFace[] Round(float x0, float z0, float x1, float z1) => new[]
    {
        new TimberFace(new Vector3(x0, 0f, z0), 0f, x1 - x0), new TimberFace(new Vector3(x1, 0f, z0), -90f, z1 - z0),
        new TimberFace(new Vector3(x1, 0f, z1), 180f, x1 - x0), new TimberFace(new Vector3(x0, 0f, z1), 90f, z1 - z0),
    };
}

public readonly struct TimberHole
{
    public readonly float x, y, wide, high;

    public TimberHole(float middle, float y, float wide, float high)
    {
        x = middle - wide * 0.5f;
        this.y = y;
        this.wide = wide;
        this.high = high;
    }

    public float Right => x + wide;
    public float Top => y + high;
    public float Middle => x + wide * 0.5f;
}

public enum TimberCladding { Lapped, Standing }

public static class TimberParts
{
    public const float Thick = 0.14f, Lean = 7f, Casing = 0.12f, CasingProud = 0.075f, Glazing = 0.035f, GlassIn = 0.055f, CornerWide = 0.17f, CornerProud = 0.06f;
    public const float LeafThick = 0.045f, Verge = 0.35f, Eave = 0.38f, UnderRoof = 0.06f, LogHigh = 0.26f, LogPast = 0.24f;

    static float U(int seed, int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    static List<(float a, float b)> Clear(float a, float b, float y0, float y1, IReadOnlyList<TimberHole> holes)
    {
        var pieces = new List<(float a, float b)> { (a, b) };
        foreach (var h in holes)
        {
            if (y1 <= h.y + 0.005f || y0 >= h.Top - 0.005f) continue;
            var next = new List<(float a, float b)>();
            foreach (var (p, q) in pieces)
            {
                if (q <= h.x || p >= h.Right) next.Add((p, q));
                else
                {
                    if (p < h.x) next.Add((p, h.x));
                    if (q > h.Right) next.Add((h.Right, q));
                }
            }
            pieces = next;
        }
        return pieces;
    }

    public static void Clad(KitRecipe r, TimberFace f, string look, TimberCladding cladding, float foot, float eaves, float rise, IReadOnlyList<TimberHole> holes, int seed)
    {
        r.Fine();
        CladFine(r, f, look, cladding, foot, eaves, rise, holes, seed);
        r.FineTo();
        if (eaves - foot > 0.06f) f.PlainBox(r, look, 0f, f.length, foot, eaves, 0f, Thick);
        if (rise > 0.05f) r.Plain(SolidShape.Prism, look, f.At(f.length * 0.5f, eaves + rise * 0.5f, Thick * 0.5f), new Vector3(f.length, rise, Thick), f.turn);
    }

    static string PaintedAs(string look, TimberCladding cladding) => (look, cladding) switch
    {
        (CityLooks.WhiteBoard, TimberCladding.Lapped) => CityLooks.LappedWhite,
        (CityLooks.RedBoard, TimberCladding.Lapped) => CityLooks.LappedRed,
        (CityLooks.OchreBoard, TimberCladding.Lapped) => CityLooks.LappedOchre,
        (CityLooks.Tarred, TimberCladding.Lapped) => CityLooks.LappedTar,
        (CityLooks.WornPlank, TimberCladding.Lapped) => CityLooks.LappedWorn,
        _ => StoodAs(look),
    };

    public static string StoodAs(string look) => look switch
    {
        CityLooks.WhiteBoard => CityLooks.StoodWhite,
        CityLooks.RedBoard => CityLooks.StoodRed,
        CityLooks.OchreBoard => CityLooks.StoodOchre,
        CityLooks.Tarred => CityLooks.StoodTar,
        CityLooks.WornPlank => CityLooks.StoodWorn,
        CityLooks.OldPlank => CityLooks.StoodOld,
        _ => look,
    };

    static string LogsAs(string look) => look switch
    {
        CityLooks.Log => CityLooks.LogWallFresh,
        CityLooks.OldLog => CityLooks.LogWallOld,
        CityLooks.GreyLog => CityLooks.LogWallGrey,
        _ => look,
    };

    static void CladFine(KitRecipe r, TimberFace f, string look, TimberCladding cladding, float foot, float eaves, float rise, IReadOnlyList<TimberHole> holes, int seed)
    {
        r.Begin(KitPart.Plank, look);
        look = PaintedAs(look, cladding);
        const float back = Thick - 0.03f;
        float half = f.length * 0.5f;
        void Between(float low, float high, bool raked)
        {
            var at = new List<float> { 0f, f.length };
            if (raked) at.Add(half);
            foreach (var h in holes)
                if (h.y < high && h.Top > low)
                    foreach (float x in new[] { h.x, h.Right })
                        if (x > 0.01f && x < f.length - 0.01f) at.Add(x);
            at.Sort();
            float Roof(float x) => raked ? eaves + (half - Mathf.Abs(x - half)) * rise / half : high;
            for (int i = 1; i < at.Count; i++)
            {
                float a = at[i - 1], b = at[i], m = (a + b) * 0.5f, y = low;
                if (b - a < 0.004f) continue;
                var over = new List<TimberHole>();
                foreach (var h in holes)
                    if (m > h.x && m < h.Right && h.Top > low && h.y < high) over.Add(h);
                over.Sort((p, q) => p.y.CompareTo(q.y));
                foreach (var h in over)
                {
                    Piece(a, b, y, Mathf.Min(h.y, Roof(a)), Mathf.Min(h.y, Roof(b)), raked);
                    y = Mathf.Max(y, h.Top);
                }
                Piece(a, b, y, Roof(a), Roof(b), raked);
            }
        }
        void Piece(float a, float b, float y, float ya, float yb, bool raked)
        {
            if (!raked)
            {
                f.Box(r, look, a, b, y, ya, 0f, back);
                return;
            }
            if (Mathf.Max(ya, yb) - y < 0.01f) return;
            Raked(r, f, look, a, b, y, Mathf.Max(y, ya), Mathf.Max(y, yb), 0f, back);
        }
        Between(foot, eaves, false);
        if (rise > 0f) Between(eaves, eaves + rise, true);
    }

    static void Raked(KitRecipe r, TimberFace f, string look, float a, float b, float y, float ya, float yb, float front, float back)
    {
        var skin = new Grown(r) { within = r.Within }.Of(look);
        var laying = KitPaintings.Of(look)?.laying ?? default;
        foreach (float z in new[] { front, back })
        {
            var way = f.turn * (z == front ? Vector3.back : Vector3.forward);
            var p = new[,] { { f.At(a, y, z), f.At(a, ya, z) }, { f.At(b, y, z), f.At(b, yb, z) } };
            var uv = new Vector2[2, 2];
            for (int i = 0; i < 2; i++)
                for (int j = 0; j < 2; j++) uv[i, j] = laying.ByTheMetre ? laying.On(p[i, j], way, f.turn, r.seed) : Vector2.zero;
            skin.Painted(p, new[,] { { way, way }, { way, way } }, uv);
        }
    }

    public static void Corners(KitRecipe r, TimberFace[] faces, string look, float foot, float eaves)
    {
        r.Fine();
        CornersFine(r, faces, look, foot, eaves);
        r.FineTo();
        foreach (var f in faces) f.PlainBox(r, look, -CornerProud, CornerWide, foot, eaves, -CornerProud, CornerWide);
    }

    static void CornersFine(KitRecipe r, TimberFace[] faces, string look, float foot, float eaves)
    {
        r.Begin(KitPart.Post, look);
        foreach (var f in faces)
        {
            f.Box(r, look, -CornerProud, CornerWide, foot, eaves, -CornerProud, 0.03f);
            f.Box(r, look, f.length - CornerWide, f.length + CornerProud, foot, eaves, -CornerProud, 0.03f);
        }
    }

    public static void Band(KitRecipe r, TimberFace f, string look, float y, float high, float proud = 0.075f, float past = 0.06f, TimberHole? cut = null)
    {
        r.Fine();
        BandFine(r, f, look, y, high, proud, past, cut);
        r.FineTo();
    }

    static void BandFine(KitRecipe r, TimberFace f, string look, float y, float high, float proud, float past, TimberHole? cut)
    {
        r.Begin(KitPart.Beam, look);
        foreach (var (a, b) in Clear(-past, f.length + past, y, y + high, cut is { } hole ? new[] { hole } : System.Array.Empty<TimberHole>())) f.Box(r, look, a, b, y, y + high, -proud, 0.03f);
    }

    public static void Window(KitRecipe r, TimberFace f, TimberHole h, string trim, int across = 2, int up = 3, bool open = false)
    {
        r.Fine();
        WindowFine(r, f, h, trim, across, up, open);
        r.FineTo();
        f.PlainBox(r, trim, h.x - Casing, h.Right + Casing, h.y - Casing * 0.7f, h.Top + Casing, -0.03f, 0.02f);
        f.PlainBox(r, CityLooks.Opening, h.x + 0.02f, h.Right - 0.02f, h.y + 0.02f, h.Top - 0.02f, -0.05f, 0f);
    }

    static void WindowFine(KitRecipe r, TimberFace f, TimberHole h, string trim, int across, int up, bool open)
    {
        r.Begin(KitPart.Screen, trim);
        if (!open)
        {
            f.Box(r, CityLooks.Opening, h.x, h.Right, h.y, h.Top, GlassIn, GlassIn + 0.03f);
            Vector3 a = f.At(h.x, h.y, GlassIn - KitParts.WindowProud), b = f.At(h.Right, h.Top, GlassIn + 0.03f);
            r.Window(Vector3.Min(a, b), Vector3.Max(a, b));
        }
        for (int i = 1; i < across; i++)
        {
            float x = h.x + h.wide * i / across, half = i * 2 == across ? Glazing : Glazing * 0.5f;
            f.Box(r, trim, x - half, x + half, h.y, h.Top, GlassIn - 0.04f, GlassIn);
        }
        for (int j = 1; j < up; j++)
        {
            float y = h.y + h.high * j / up;
            f.Box(r, trim, h.x, h.Right, y - Glazing * 0.5f, y + Glazing * 0.5f, GlassIn - 0.03f, GlassIn);
        }
        CasedFine(r, f, h, trim, true);
    }

    public static void Cased(KitRecipe r, TimberFace f, TimberHole h, string trim, bool sill)
    {
        r.Fine();
        CasedFine(r, f, h, trim, sill);
        r.FineTo();
        f.PlainBox(r, trim, h.x - Casing, h.Right + Casing, h.y, h.Top + Casing, -0.03f, 0.02f);
        f.PlainBox(r, CityLooks.Opening, h.x, h.Right, h.y, h.Top, -0.05f, 0f);
    }

    static void CasedFine(KitRecipe r, TimberFace f, TimberHole h, string trim, bool sill)
    {
        f.Box(r, trim, h.x - Casing, h.x, h.y, h.Top, -CasingProud, 0.02f);
        f.Box(r, trim, h.Right, h.Right + Casing, h.y, h.Top, -CasingProud, 0.02f);
        f.Box(r, trim, h.x - Casing - 0.04f, h.Right + Casing + 0.04f, h.Top, h.Top + Casing * 1.15f, -CasingProud - 0.025f, 0.02f);
        if (sill) f.Box(r, trim, h.x - Casing - 0.04f, h.Right + Casing + 0.04f, h.y - Casing * 0.7f, h.y, -CasingProud - 0.04f, 0.02f);
    }

    public static void Hatch(KitRecipe r, TimberFace f, TimberHole h, string look, string trim, int leaves = 2)
    {
        r.Fine();
        HatchFine(r, f, h, look, trim, leaves);
        r.FineTo();
        f.PlainBox(r, trim, h.x - Casing, h.Right + Casing, h.y, h.Top + Casing, -0.03f, 0.02f);
        f.PlainBox(r, look, h.x, h.Right, h.y, h.Top, -0.05f, 0f);
    }

    static void HatchFine(KitRecipe r, TimberFace f, TimberHole h, string look, string trim, int leaves)
    {
        r.Begin(KitPart.Panel, look);
        for (int k = 0; k < leaves; k++)
        {
            float a = h.x + h.wide * k / leaves + 0.012f, b = h.x + h.wide * (k + 1) / leaves - 0.012f;
            int boards = Mathf.Max(3, Mathf.RoundToInt((b - a) / 0.18f));
            for (int i = 0; i < boards; i++) f.Box(r, look, a + (b - a) * i / boards + 0.004f, a + (b - a) * (i + 1) / boards - 0.004f, h.y + 0.02f, h.Top - 0.01f, 0.02f, 0.06f);
            foreach (float y in new[] { h.y + h.high * 0.16f, h.y + h.high * 0.74f }) f.Box(r, look, a + 0.03f, b - 0.03f, y, y + 0.13f, -0.012f, 0.025f);
            float hinge = k == 0 ? a : b, into = k == 0 ? 1f : -1f;
            foreach (float y in new[] { h.y + h.high * 0.16f + 0.04f, h.y + h.high * 0.74f + 0.04f })
                f.Box(r, CityLooks.Tarred, Mathf.Min(hinge, hinge + into * (b - a) * 0.7f), Mathf.Max(hinge, hinge + into * (b - a) * 0.7f), y, y + 0.05f, -0.03f, -0.01f);
        }
        CasedFine(r, f, h, trim, false);
    }

    public static KitRecipe Leaf(string look, float wide, float high, int seed)
    {
        var r = new KitRecipe("fjord-town", "plank door leaf", BuildingRole.Furniture, false, wide, LeafThick, seed);
        r.Begin(KitPart.Plank, look);
        int n = Mathf.Max(3, Mathf.RoundToInt(wide / 0.2f));
        for (int i = 0; i < n; i++) r.Box(look, new Vector3(wide * i / n + 0.003f, 0f, -LeafThick), new Vector3(wide * (i + 1) / n - 0.003f, high, -LeafThick + 0.028f));
        foreach (float y in new[] { 0.22f, high * 0.5f, high - 0.36f }) r.Box(look, new Vector3(0.03f, y, -LeafThick + 0.028f), new Vector3(wide - 0.03f, y + 0.14f, 0f));
        return r;
    }

    public static int FirstHinge(int seed) => U(seed, 1, 3111) < 0.5f ? 1 : -1;

    public static void Hang(KitRecipe r, string look, float middle, float plane, float wide, float high, float foot, float face, int swing, bool pair)
    {
        float half = wide * 0.5f;
        KitLeaf Make(int side, float from, float to, bool signs)
        {
            float w = to - from - KitLeaf.Gap * 2f, h = high - 0.04f;
            var l = new KitLeaf(Leaf(look, w, h, r.seed), new Vector3(side > 0 ? middle + from + KitLeaf.Gap : middle + to - KitLeaf.Gap, foot + 0.02f, plane), side, swing, w, h, LeafThick, face, false);
            if (!signs) return l;
            l.cord.Add(new KitSolid(SolidShape.Box, CityLooks.Tarred, -1, new Vector3(w - 0.1f, 1.02f, -LeafThick - 0.02f), new Vector3(0.05f, 0.16f, 0.04f), Quaternion.identity, 0));
            l.bar.Add(new KitSolid(SolidShape.Box, CityLooks.WornPlank, -1, new Vector3(middle, foot + 1f, face - 0.13f), new Vector3(wide + 0.3f, 0.09f, 0.06f), Quaternion.identity, 0));
            return l;
        }
        var choice = new KitLeaf.Choice { enough = swing > 0 ? 170f : 90f };
        if (pair) choice.ways.Add(new[] { Make(1, -half, 0f, true), Make(-1, 0f, half, false) });
        else
        {
            int first = FirstHinge(r.seed);
            choice.ways.Add(new[] { Make(first, -half, half, true) });
            choice.ways.Add(new[] { Make(-first, -half, half, true) });
        }
        r.Hang(choice);
    }

    public static void Stone(KitRecipe r, TimberFace f, float x0, float x1, float y0, float y1, float thick, int seed, float course = 0.22f, float proud = 0.04f)
    {
        r.Fine();
        StoneFine(r, f, x0, x1, y0, y1, thick, seed, course, proud);
        r.FineTo();
        if (y1 - Mathf.Max(y0, -0.3f) > 0.12f) f.PlainBox(r, CityLooks.Dulled, x0, x1, Mathf.Max(y0, -0.6f), y1, -0.02f, thick);
    }

    static void StoneFine(KitRecipe r, TimberFace f, float x0, float x1, float y0, float y1, float thick, int seed, float course, float proud)
    {
        if (y1 - y0 < 0.03f) return;
        r.Begin(KitPart.Wall, CityLooks.Dulled);
        f.Box(r, CityLooks.DryStone, x0, x1, y0, y1, -proud * 0.4f, thick);
    }

    public static void Logs(KitRecipe r, float x0, float z0, float x1, float z1, float foot, float top, string look, IReadOnlyList<TimberHole> front, int seed, IReadOnlyList<TimberHole>[] around = null)
    {
        r.Fine();
        LogsFine(r, x0, z0, x1, z1, foot, top, look, front, seed, around);
        r.FineTo();
        foreach (var f in TimberFace.Round(x0, z0, x1, z1)) f.PlainBox(r, look, -0.05f, f.length + 0.05f, foot, top, -0.06f, Thick);
    }

    static void LogsFine(KitRecipe r, float x0, float z0, float x1, float z1, float foot, float top, string look, IReadOnlyList<TimberHole> front, int seed, IReadOnlyList<TimberHole>[] around)
    {
        r.Begin(KitPart.Wall, look);
        var faces = TimberFace.Round(x0, z0, x1, z1);
        string wall = LogsAs(look);
        int rows = Mathf.Max(1, Mathf.RoundToInt((top - foot) / LogHigh));
        float each = (top - foot) / rows;
        const float proud = 0.05f;
        for (int side = 0; side < 4; side++)
        {
            var f = faces[side];
            var at = new List<float> { side % 2 == 0 ? -proud : 0f, f.length + (side % 2 == 0 ? proud : 0f) };
            var holes = around != null ? around[side] : side == 0 ? front : System.Array.Empty<TimberHole>();
            foreach (var h in holes) at.AddRange(new[] { h.x, h.Right });
            at.Sort();
            for (int i = 1; i < at.Count; i++)
            {
                float a = at[i - 1], b = at[i], y = foot - 0.02f;
                foreach (var h in holes)
                    if ((a + b) * 0.5f > h.x && (a + b) * 0.5f < h.Right)
                    {
                        f.Box(r, wall, a, b, y, h.y, -proud, Thick);
                        y = h.Top;
                    }
                f.Box(r, wall, a, b, y, top + 0.02f, -proud, Thick);
            }
            var g = new Grown(r);
            for (int row = 0; row < rows; row++)
                foreach (float end in new[] { 0f, 1f })
                {
                    float y = foot + (row + (side % 2 == 0 ? 0.5f : 1f)) * each, past = LogPast * (0.8f + 0.4f * U(seed, row * 4 + side, 3133)), out_ = 2f * end - 1f;
                    if (y + each * 0.4f > top + 0.06f) continue;
                    g.Tube(new[] { f.At(end * f.length + out_ * past, y, Thick * 0.5f), f.At(end * f.length - out_ * 0.02f, y, Thick * 0.5f) }, _ => each * 0.47f, 6, (_, j) => j == 0 ? CityLooks.FreshPlank : look);
                }
        }
    }

    public static void Roof(KitRecipe r, string look, string trim, float x0, float z0, float x1, float z1, float eaves, float rise, bool ridgeAlongZ, int seed, float vergeLow = Verge, float vergeHigh = Verge, float eave = Eave)
    {
        r.Fine();
        RoofFine(r, look, trim, x0, z0, x1, z1, eaves, rise, ridgeAlongZ, seed, vergeLow, vergeHigh, eave);
        r.FineTo();
        PlainRoof(r, look, trim, x0, z0, x1, z1, eaves, rise, ridgeAlongZ, vergeLow, vergeHigh, eave);
    }

    static void RoofFine(KitRecipe r, string look, string trim, float x0, float z0, float x1, float z1, float eaves, float rise, bool ridgeAlongZ, int seed, float vergeLow, float vergeHigh, float eave)
    {
        float wide = x1 - x0, deep = z1 - z0, half = (ridgeAlongZ ? wide : deep) * 0.5f, run = (ridgeAlongZ ? deep : wide) + vergeLow + vergeHigh;
        float a = Mathf.Atan2(rise, half), slope = (half + eave) / Mathf.Cos(a);
        if (look == CityLooks.Turf)
        {
            Turf(r, x0, z0, wide, deep, eaves, rise, ridgeAlongZ, seed, vergeLow, vergeHigh);
            return;
        }
        r.Begin(KitPart.ShingleRoof, look);
        for (int s = -1; s <= 1; s += 2)
        {
            var out2 = ridgeAlongZ ? new Vector3(s, 0f, 0f) : new Vector3(0f, 0f, s);
            var along = ridgeAlongZ ? Vector3.forward : Vector3.right;
            var down = out2 * Mathf.Cos(a) - Vector3.up * Mathf.Sin(a);
            var outward = out2 * Mathf.Sin(a) + Vector3.up * Mathf.Cos(a);
            var from = ridgeAlongZ ? new Vector3((x0 + x1) * 0.5f, eaves + rise, z0 - vergeLow) : new Vector3(x0 - vergeLow, eaves + rise, (z0 + z1) * 0.5f);
            var turn = Quaternion.LookRotation(down, outward);
            void Lay(string l, float u0, float u1, float v0, float v1, float w0, float w1, float lift = 0f) =>
                r.Add(SolidShape.Box, l, from + along * ((u0 + u1) * 0.5f) + down * ((v0 + v1) * 0.5f) + outward * ((w0 + w1) * 0.5f), new Vector3(u1 - u0, w1 - w0, v1 - v0), turn * Quaternion.Euler(lift, 0f, 0f));
            Lay(CityLooks.OldPlank, 0.02f, run - 0.02f, 0f, slope - 0.03f, 0f, UnderRoof);
            Lay(look == CityLooks.Slate ? CityLooks.SlateRoof : StoodAs(look), 0f, run, 0f, slope + 0.03f, UnderRoof, UnderRoof + 0.045f);
            if (trim != null)
            {
                Lay(trim, -0.045f, 0f, 0f, slope, -0.17f, UnderRoof + 0.05f);
                Lay(trim, run, run + 0.045f, 0f, slope, -0.17f, UnderRoof + 0.05f);
            }
            Lay(look == CityLooks.Slate ? CityLooks.Damp : look, -0.02f, run + 0.02f, -0.06f, 0.2f, UnderRoof + 0.04f, UnderRoof + 0.08f);
        }
    }

    public static string FarLook(string roof) => roof == CityLooks.Turf ? CityLooks.FarTurf : roof;

    static void PlainRoof(KitRecipe r, string look, string trim, float x0, float z0, float x1, float z1, float eaves, float rise, bool ridgeAlongZ, float vergeLow, float vergeHigh, float eave)
    {
        float half = (ridgeAlongZ ? x1 - x0 : z1 - z0) * 0.5f, run = (ridgeAlongZ ? z1 - z0 : x1 - x0) + vergeLow + vergeHigh, a = Mathf.Atan2(rise, half), slope = (half + eave) / Mathf.Cos(a), thick = look == CityLooks.Turf ? GabledThatch.Body : 0.14f;
        var middle = new Vector3((x0 + x1) * 0.5f, eaves + rise, (z0 + z1) * 0.5f) + (ridgeAlongZ ? Vector3.forward : Vector3.right) * ((vergeHigh - vergeLow) * 0.5f);
        for (int s = -1; s <= 1; s += 2)
        {
            var outward = ridgeAlongZ ? new Vector3(s, 0f, 0f) : new Vector3(0f, 0f, s);
            var down = outward * Mathf.Cos(a) - Vector3.up * Mathf.Sin(a);
            var over = outward * Mathf.Sin(a) + Vector3.up * Mathf.Cos(a);
            var turn = Quaternion.LookRotation(down, over);
            r.Plain(SolidShape.Box, FarLook(look), middle + down * (slope * 0.5f - 0.04f) + over * (thick * 0.5f), new Vector3(run, thick, slope + 0.08f), turn);
            if (trim == CityLooks.WhiteBoard && run > 4f) r.Plain(SolidShape.Box, trim, middle + down * (slope * 0.5f) - over * 0.05f, new Vector3(run + 0.09f, 0.16f, slope - 0.1f), turn);
        }
    }

    static void Turf(KitRecipe r, float x0, float z0, float wide, float deep, float eaves, float rise, bool ridgeAlongZ, int seed, float vergeLow, float vergeHigh)
    {
        float along = ridgeAlongZ ? deep : wide, across = ridgeAlongZ ? wide : deep;
        var laid = new KitRecipe(r.city, r.type, r.role, false, along, across, seed);
        CottageRoof.Thatched(laid, CityLooks.Turf, CityLooks.OldPlank, CityLooks.Lining, along, across, eaves, rise, Thick, seed, false, vergeLow, vergeHigh, false);
        var by = ridgeAlongZ ? Quaternion.Euler(0f, -90f, 0f) : Quaternion.identity;
        var to = ridgeAlongZ ? new Vector3(x0 + wide, 0f, z0) : new Vector3(x0, 0f, z0);
        int first = r.parts.Count;
        r.parts.AddRange(laid.parts);
        r.partLooks.AddRange(laid.partLooks);
        foreach (var s in laid.near)
        {
            bool ridge = s.shape == SolidShape.Smooth && s.look == CityLooks.Turf;
            var laidLow = ridge ? new KitSolid(s.shape, s.look, s.part, s.at - Vector3.up * 0.1f, new Vector3(s.size.x * 0.8f, s.size.y - 0.35f, s.size.z), s.turn, s.tris) : s;
            r.near.Add(laidLow.Moved(by, to, s.part + first));
        }
        foreach (var t in laid.thatches) r.thatches.Add(t.Lawn().Stood(to, by));
    }

    public static void Chimney(KitRecipe r, float x, float z, float from, float to, int seed, float wide = 0.75f, float deep = 0.6f)
    {
        r.Fine();
        ChimneyFine(r, x, z, from, to, seed, wide, deep);
        r.FineTo();
        r.PlainBox(CityLooks.OldLimewash, new Vector3(x - wide * 0.5f, from, z - deep * 0.5f), new Vector3(x + wide * 0.5f, to, z + deep * 0.5f));
        r.PlainBox(CityLooks.Dulled, new Vector3(x - wide * 0.55f, to, z - deep * 0.55f), new Vector3(x + wide * 0.55f, to + 0.3f, z + deep * 0.55f));
    }

    static void ChimneyFine(KitRecipe r, float x, float z, float from, float to, int seed, float wide, float deep)
    {
        var faces = TimberFace.Round(x - wide * 0.5f, z - deep * 0.5f, x + wide * 0.5f, z + deep * 0.5f);
        r.Begin(KitPart.Wall, CityLooks.Rubble);
        r.Box(CityLooks.OldLimewash, new Vector3(x - wide * 0.5f, from, z - deep * 0.5f), new Vector3(x + wide * 0.5f, to, z + deep * 0.5f));
        foreach (var f in faces) f.Box(r, CityLooks.Dulled, -0.06f, f.length + 0.06f, to - 0.1f, to + 0.06f, -0.06f, 0.1f);
        r.Box(CityLooks.Soot, new Vector3(x - wide * 0.25f, to, z - deep * 0.25f), new Vector3(x + wide * 0.25f, to + 0.07f, z + deep * 0.25f));
        r.Box(CityLooks.Dulled, new Vector3(x - wide * 0.5f - 0.05f, to + 0.28f, z - deep * 0.5f - 0.05f), new Vector3(x + wide * 0.5f + 0.05f, to + 0.33f, z + deep * 0.5f + 0.05f));
        foreach (float sx in new[] { -1f, 1f })
            foreach (float sz in new[] { -1f, 1f })
                r.Box(CityLooks.Dulled, new Vector3(x + sx * (wide * 0.5f - 0.06f) - 0.06f, to + 0.06f, z + sz * (deep * 0.5f - 0.06f) - 0.06f), new Vector3(x + sx * (wide * 0.5f - 0.06f) + 0.06f, to + 0.28f, z + sz * (deep * 0.5f - 0.06f) + 0.06f));
    }
}
