using UnityEngine;

// The building kit's parts as plan shapes (C31, D18), for any city: the kit's own (post, beam, lashing, plank, decking, thatch, woven panel, footing, floor, tub) and the new shared ones, a wall of coursed blocks with corner pieces, a plinth and openings (each with a sill a window part, KitRecipe.Window, lit at night, F53), a flat roof with a parapet, a pitched roof of shingles, an arch between two feet, a stair between two levels, a bridge's span, a tower with slats or a cap, and a screen of panes in a frame. Each takes sizes and looks and lays its shapes into a recipe with the triangles they cost; none knows a city. Every number is a setting here. An arch is two ribs, one from each foot, in short segments thick at the foot and tapering to ArchTip at the crown, each running ArchCross past it so they meet and cross at their thin tips (C49), drawn as bones where their look is (KitMesh.Bones). A shingle roof's facets each run 2 RoofThick past their upper end, toward the bend or the ridge, and not past the eaves, so no gap opens at a bend or the ridge (the arch's segments run past theirs the same way).
public readonly struct KitOpening
{
    public readonly float at, wide, high, sill;
    public readonly bool open;

    public KitOpening(float at, float wide, float high, float sill = 0f, bool open = false)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.sill = sill;
        this.open = open;
    }

    public bool IsDoor => sill <= 0f;

    public KitOpening Opened() => new(at, wide, high, sill, true);
}

public enum TowerHead { Slats, Cap, Dome, Open, None }

public static class KitParts
{
    public const int WallPieceTris = 8, CornerTris = 4;
    public const float Course = 0.3f, CornerLong = 0.6f, CornerShort = 0.35f, OpeningInset = 0.06f, WindowProud = 0.012f;
    public const float ShingleCourse = 0.35f, ShingleTab = 0.9f, RoofThick = 0.08f;
    public const int ArchSegments = 8;
    public const float ArchTip = 0.6f, ArchCross = 0.06f;
    public const float Riser = 0.18f;
    public const int BridgeSegments = 8;
    public const float RailHigh = 1f, SlatEvery = 0.3f, SlatThick = 0.04f, FrameWide = 0.08f, PaneThick = 0.02f;
    public const int FootingStones = 6, LashingTris = 28;
    public const float PlankGap = 0.02f, LashingThick = 0.03f;

    static Quaternion Id => Quaternion.identity;

    public static void Post(KitRecipe r, string look, Vector3 foot, float high, float thick)
    {
        r.Begin(KitPart.Post, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * (high * 0.5f), new Vector3(thick, high, thick), Id);
    }

    public static void Beam(KitRecipe r, string look, Vector3 from, Vector3 to, float thick, bool round = true)
    {
        r.Begin(KitPart.Beam, look);
        var d = to - from;
        r.Add(round ? SolidShape.Round : SolidShape.Box, look, (from + to) * 0.5f, new Vector3(thick, d.magnitude, thick), Quaternion.FromToRotation(Vector3.up, d.normalized));
    }

    public static void Lashing(KitRecipe r, Vector3 at, float round, bool upright = true)
    {
        r.Begin(KitPart.Lashing, CityLooks.Rope);
        r.Add(SolidShape.Round, CityLooks.Rope, at, new Vector3(round + LashingThick, LashingThick * 3f, round + LashingThick), upright ? Id : Quaternion.Euler(0f, 0f, 90f), LashingTris);
    }

    public static void Plank(KitRecipe r, string look, Vector3 lo, Vector3 hi)
    {
        r.Begin(KitPart.Plank, look);
        r.Box(look, lo, hi);
    }

    public static void Decking(KitRecipe r, string look, Vector3 lo, float wide, float deep, float thick, float plank, bool acrossX)
    {
        r.Begin(KitPart.Decking, look);
        float run = acrossX ? deep : wide;
        int n = Mathf.Max(1, Mathf.FloorToInt(run / plank));
        float each = run / n;
        for (int i = 0; i < n; i++)
        {
            float a = i * each, b = (i + 1) * each - PlankGap;
            if (acrossX) r.Box(look, lo + new Vector3(0f, 0f, a), lo + new Vector3(wide, thick, b));
            else r.Box(look, lo + new Vector3(a, 0f, 0f), lo + new Vector3(b, thick, deep));
        }
    }

    public static void Pitch(KitRecipe r, string look, Vector3 foot, float wide, float deep, float rise, bool round)
    {
        r.Begin(KitPart.Pitch, look);
        r.Add(round ? SolidShape.RoundThatch : SolidShape.Thatch, look, foot + Vector3.up * (rise * 0.5f), new Vector3(wide, rise, deep), Id);
    }

    public static void Panel(KitRecipe r, string look, Vector3 lo, Vector3 hi)
    {
        r.Begin(KitPart.Panel, look);
        r.Box(look, lo, hi);
    }

    public static void Footing(KitRecipe r, string look, Vector3 at, float reach, float stone, int seed, int stones = FootingStones)
    {
        r.Begin(KitPart.Footing, look);
        for (int i = 0; i < stones; i++)
        {
            float a = 2f * Mathf.PI * (i + 0.3f * Seeded.Unit(seed, i)) / stones;
            var p = at + new Vector3(Mathf.Cos(a) * reach, stone * 0.35f, Mathf.Sin(a) * reach);
            r.Add(SolidShape.Box, look, p, new Vector3(stone, stone * 0.7f, stone * 0.8f), Quaternion.Euler(0f, 360f * Seeded.Unit(seed, i, 1), 0f));
        }
    }

    public static void Floor(KitRecipe r, string look, Vector3 lo, Vector3 hi)
    {
        r.Begin(KitPart.Floor, look);
        r.Box(look, lo, hi);
    }

    public static void RoundFloor(KitRecipe r, string look, Vector3 centre, float reach, float high)
    {
        r.Begin(KitPart.Floor, look);
        r.Add(SolidShape.Round, look, centre + Vector3.up * (high * 0.5f), new Vector3(reach * 2f, high, reach * 2f), Id);
    }

    public static void Tub(KitRecipe r, string look, Vector3 foot, float wide, float high)
    {
        r.Begin(KitPart.Tub, look);
        r.Add(SolidShape.Round, look, foot + Vector3.up * (high * 0.5f), new Vector3(wide, high, wide), Id, KitCost.Of(SolidShape.Round) * 2);
    }

    public static void Wall(KitRecipe r, string look, string corner, string plinthLook, Vector3 lo, bool alongX, float length, float high, float thick, float plinth, params KitOpening[] openings)
    {
        r.Begin(KitPart.Wall, look);
        Vector3 a = alongX ? Vector3.right : Vector3.forward, n = alongX ? Vector3.forward : Vector3.right;
        Vector3 At(float along, float y, float across) => lo + a * along + Vector3.up * y + n * across;
        void Piece(string l, float from, float to, float y0, float y1, float c = 0f, int tris = WallPieceTris)
        {
            if (to - from < 0.01f || y1 - y0 < 0.01f) return;
            r.Box(l, Vector3.Min(At(from, y0, 0f), At(to, y1, thick)), Vector3.Max(At(from, y0, 0f), At(to, y1, thick)), tris, c);
        }
        float ends = corner != null ? CornerLong : 0f;
        var sorted = (KitOpening[])openings.Clone();
        System.Array.Sort(sorted, (p, q) => p.at.CompareTo(q.at));
        if (plinth > 0f)
        {
            float x = 0f;
            foreach (var o in sorted)
            {
                if (!o.IsDoor) continue;
                Piece(plinthLook ?? look, x, o.at, 0f, plinth, Course);
                x = o.at + o.wide;
            }
            Piece(plinthLook ?? look, x, length, 0f, plinth, Course);
        }
        float from = ends;
        for (int i = 0; i < sorted.Length;)
        {
            int j = i;
            float right = sorted[i].at + sorted[i].wide;
            while (j + 1 < sorted.Length && sorted[j + 1].at < right - 0.01f) right = Mathf.Max(right, sorted[++j].at + sorted[j].wide);
            float left = sorted[i].at;
            Piece(look, from, left, plinth, high, Course);
            var column = new System.Collections.Generic.List<KitOpening>();
            for (int k = i; k <= j; k++) column.Add(sorted[k]);
            column.Sort((p, q) => (p.IsDoor ? 0f : p.sill).CompareTo(q.IsDoor ? 0f : q.sill));
            float y = plinth;
            foreach (var o in column)
            {
                float bottom = o.IsDoor ? 0f : o.sill;
                if (!o.IsDoor) Piece(look, left, right, y, bottom, Course);
                if (o.at > left + 0.01f) Piece(look, left, o.at, Mathf.Max(bottom, o.IsDoor ? 0f : y), bottom + o.high, Course);
                if (o.at + o.wide < right - 0.01f) Piece(look, o.at + o.wide, right, Mathf.Max(bottom, o.IsDoor ? 0f : y), bottom + o.high, Course);
                var l0 = At(o.at, Mathf.Max(bottom, o.IsDoor ? 0f : plinth), thick * 0.5f - OpeningInset * 0.5f);
                var l1 = At(o.at + o.wide, bottom + o.high, thick * 0.5f + OpeningInset * 0.5f);
                if (o.open)
                {
                    if (!o.IsDoor) Bars(r, l0, l1, a);
                    y = Mathf.Max(bottom + o.high, plinth);
                    continue;
                }
                r.Box(CityLooks.Opening, Vector3.Min(l0, l1), Vector3.Max(l0, l1));
                if (!o.IsDoor) r.Window(Vector3.Min(l0, l1) - Vector3.one * WindowProud, Vector3.Max(l0, l1) + Vector3.one * WindowProud);
                y = Mathf.Max(bottom + o.high, plinth);
            }
            Piece(look, left, right, y, high, Course);
            from = right;
            i = j + 1;
        }
        Piece(look, from, length - ends, plinth, high, Course);
        if (corner == null) return;
        int courses = Mathf.Max(1, Mathf.CeilToInt((high - plinth) / (Course * 2f)));
        float each = (high - plinth) / courses;
        for (int k = 0; k < courses; k++)
        {
            float y0 = plinth + k * each, y1 = y0 + each;
            float qa = k % 2 == 0 ? CornerLong : CornerShort;
            float qb = k % 2 == 0 ? CornerShort : CornerLong;
            Piece(corner, 0f, qa, y0, y1, 0f, CornerTris);
            Piece(look, qa, CornerLong, y0, y1, Course, CornerTris);
            Piece(corner, length - qb, length, y0, y1, 0f, CornerTris);
            Piece(look, length - CornerLong, length - qb, y0, y1, Course, CornerTris);
        }
    }

    public const float BarThick = 0.04f, CasementRim = 0.05f;

    static void Bars(KitRecipe r, Vector3 l0, Vector3 l1, Vector3 along)
    {
        var lo = Vector3.Min(l0, l1);
        var hi = Vector3.Max(l0, l1);
        var mid = (lo + hi) * 0.5f;
        float a0 = Vector3.Dot(lo, along), a1 = Vector3.Dot(hi, along), m = Vector3.Dot(mid, along);
        string wood = CityLooks.WornPlank;
        r.Box(wood, lo, Across(hi, along, a0 + CasementRim));
        r.Box(wood, Across(lo, along, a1 - CasementRim), hi);
        r.Box(wood, lo, Across(hi, Vector3.up, lo.y + CasementRim));
        r.Box(wood, Across(lo, Vector3.up, hi.y - CasementRim), hi);
        r.Box(wood, Across(lo, along, m - BarThick * 0.5f), Across(hi, along, m + BarThick * 0.5f));
        r.Box(wood, Across(lo, Vector3.up, mid.y - BarThick * 0.5f), Across(hi, Vector3.up, mid.y + BarThick * 0.5f));
    }

    static Vector3 Across(Vector3 v, Vector3 axis, float value) => v - Vector3.Scale(v, axis) + axis * value;

    public static void FlatRoof(KitRecipe r, string look, string edge, Vector3 lo, float wide, float deep, float thick, float parapet, float parapetThick)
    {
        r.Begin(KitPart.FlatRoof, look);
        r.Box(look, lo, lo + new Vector3(wide, thick, deep));
        if (parapet <= 0f) return;
        var e = edge ?? look;
        float y0 = lo.y + thick, y1 = y0 + parapet;
        r.Box(e, new Vector3(lo.x, y0, lo.z), new Vector3(lo.x + wide, y1, lo.z + parapetThick));
        r.Box(e, new Vector3(lo.x, y0, lo.z + deep - parapetThick), new Vector3(lo.x + wide, y1, lo.z + deep));
        r.Box(e, new Vector3(lo.x, y0, lo.z + parapetThick), new Vector3(lo.x + parapetThick, y1, lo.z + deep - parapetThick));
        r.Box(e, new Vector3(lo.x + wide - parapetThick, y0, lo.z + parapetThick), new Vector3(lo.x + wide, y1, lo.z + deep - parapetThick));
    }

    public static void ShingleRoof(KitRecipe r, string look, string gable, Vector3 lo, float wide, float deep, float rise, bool ridgeAlongZ, float curve = 0f, int bends = 1)
    {
        r.Begin(KitPart.ShingleRoof, look);
        float span = ridgeAlongZ ? wide : deep, run = ridgeAlongZ ? deep : wide;
        float half = span * 0.5f;
        bends = Mathf.Max(1, bends);
        for (int side = -1; side <= 1; side += 2)
            for (int b = 0; b < bends; b++)
            {
                float t0 = (float)b / bends, t1 = (b + 1f) / bends;
                float x0 = half - half * t0, x1 = half - half * t1;
                float y0 = rise * Height(t0, curve), y1 = rise * Height(t1, curve);
                float dx = x1 - x0, dy = y1 - y0, len0 = Mathf.Sqrt(dx * dx + dy * dy), len = len0 + RoofThick * 2f;
                float angle = Mathf.Atan2(dy, -dx) * Mathf.Rad2Deg;
                float up = len0 > 1e-5f ? RoofThick / len0 : 0f;
                float mx = half + side * ((x0 + x1) * 0.5f + dx * up), my = (y0 + y1) * 0.5f + dy * up + RoofThick * 0.5f;
                int courses = Mathf.Max(1, Mathf.CeilToInt(len / ShingleCourse)), tabs = Mathf.Max(1, Mathf.CeilToInt(run / ShingleTab));
                int tris = courses * tabs * 2 + 4;
                Vector3 c;
                Quaternion q;
                Vector3 s;
                if (ridgeAlongZ)
                {
                    c = lo + new Vector3(mx, my, run * 0.5f);
                    q = Quaternion.Euler(0f, 0f, side < 0 ? angle : -angle);
                    s = new Vector3(len, RoofThick, run);
                }
                else
                {
                    c = lo + new Vector3(run * 0.5f, my, mx);
                    q = Quaternion.Euler(side < 0 ? -angle : angle, 0f, 0f);
                    s = new Vector3(run, RoofThick, len);
                }
                r.Add(SolidShape.Box, look, c, s, q, tris, ShingleCourse);
            }
        if (gable == null) return;
        if (curve > 0f)
        {
            CurvedGables(r, gable, lo, span, run, rise, ridgeAlongZ, curve, bends);
            return;
        }
        for (int end = 0; end < 2; end++)
        {
            float t = 0.12f;
            if (ridgeAlongZ)
            {
                float z = end == 0 ? lo.z + t * 0.5f : lo.z + deep - t * 0.5f;
                r.Add(SolidShape.Prism, gable, new Vector3(lo.x + wide * 0.5f, lo.y + rise * 0.5f, z), new Vector3(wide - 0.3f, rise - 0.05f, t), Id);
            }
            else
            {
                float x = end == 0 ? lo.x + t * 0.5f : lo.x + wide - t * 0.5f;
                r.Add(SolidShape.Prism, gable, new Vector3(x, lo.y + rise * 0.5f, lo.z + deep * 0.5f), new Vector3(deep - 0.3f, rise - 0.05f, t), Quaternion.Euler(0f, 90f, 0f));
            }
        }
    }

    static void CurvedGables(KitRecipe r, string look, Vector3 lo, float span, float run, float rise, bool ridgeAlongZ, float curve, int bends)
    {
        const float thick = 0.12f, apart = 0.002f;
        const int eaveSteps = 5;
        float half = span * 0.5f;
        Vector2 On(int b) => new(half * b / bends, rise * Height((float)b / bends, curve));
        for (int end = 0; end < 2; end++)
        {
            int laid = 0;
            void Put(SolidShape shape, Vector2 at, float wide, float high, float tilt)
            {
                float into = thick * 0.5f + apart * laid++, along = end == 0 ? into : run - into;
                r.Add(shape, look, lo + (ridgeAlongZ ? new Vector3(at.x, at.y, along) : new Vector3(along, at.y, at.x)), new Vector3(wide, high, thick), ridgeAlongZ ? Quaternion.Euler(0f, 0f, tilt) : Quaternion.Euler(0f, 90f, 0f) * Quaternion.Euler(0f, 0f, -tilt));
            }
            var last = On(bends - 1);
            Put(SolidShape.Prism, new Vector2(half, (last.y + rise) * 0.5f), span - last.x * 2f, rise - last.y, 0f);
            for (int b = 1; b < bends; b++)
            {
                Vector2 from = On(b - 1), to = On(b), way = (to - from).normalized, down = new(way.y, -way.x);
                Put(SolidShape.Box, new Vector2(half, to.y * 0.5f), span - to.x * 2f, to.y, 0f);
                int steps = b == 1 ? eaveSteps : 1;
                for (int k = 1; k < steps; k++) Put(SolidShape.Box, new Vector2(half, to.y * k / steps * 0.5f), span - to.x * 2f * k / steps, to.y * k / steps, 0f);
                float length = (to - from).magnitude, deep = (to.x - from.x) * (to.y - from.y) / length / steps, tilt = Mathf.Atan2(way.y, way.x) * Mathf.Rad2Deg;
                var mid = (from + to) * 0.5f + down * (deep * 0.5f);
                Put(SolidShape.Box, mid, length, deep, tilt);
                Put(SolidShape.Box, new Vector2(span - mid.x, mid.y), length, deep, -tilt);
            }
        }
    }

    static float Height(float t, float curve) => Mathf.Lerp(t, Mathf.Sin(t * Mathf.PI * 0.5f), curve);

    public static void Arch(KitRecipe r, string look, string footLook, float x0, float x1, float z, float deep, float footY, float footHigh, float rise, float member, bool alongX = true, int segments = 0)
    {
        r.Begin(KitPart.Arch, look);
        Vector3 P(float along, float y) => alongX ? new Vector3(along, y, z) : new Vector3(z, y, along);
        float lo = Mathf.Min(x0, x1), hi = Mathf.Max(x0, x1), half = (hi - lo) * 0.5f, mid = (lo + hi) * 0.5f;
        if (footHigh > 0f)
        {
            var f = footLook ?? look;
            AddBox(r, f, P(lo, footY + footHigh * 0.5f), new Vector3(member, footHigh, deep), alongX);
            AddBox(r, f, P(hi, footY + footHigh * 0.5f), new Vector3(member, footHigh, deep), alongX);
        }
        float spring = footY + footHigh;
        int each = segments > 0 ? segments : Mathf.Max(2, ArchSegments / 2 + 2);
        for (int side = 0; side < 2; side++)
            for (int i = 0; i < each; i++)
            {
                float t0 = (float)i / each, t1 = (i + 1f) / each;
                float a0 = Mathf.PI * 0.5f * (t0 * (1f + ArchCross)), a1 = Mathf.PI * 0.5f * (t1 * (1f + ArchCross));
                float s0 = side == 0 ? -1f : 1f;
                float ax = mid + s0 * half * Mathf.Cos(a0), ay = spring + rise * Mathf.Sin(a0);
                float bx = mid + s0 * half * Mathf.Cos(a1), by = spring + rise * Mathf.Sin(a1);
                float thick0 = Mathf.Lerp(1f, ArchTip, t0), thick1 = Mathf.Lerp(1f, ArchTip, t1);
                float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy) + member * thick0 * 0.25f;
                float angle = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
                var c = P((ax + bx) * 0.5f, (ay + by) * 0.5f);
                var q = alongX ? Quaternion.Euler(0f, 0f, angle) : Quaternion.Euler(0f, -90f, 0f) * Quaternion.Euler(0f, 0f, angle);
                r.Add(SolidShape.Box, look, c, new Vector3(len, member * thick0, deep * thick0), q, 0, thick1 / thick0);
            }
    }

    static void AddBox(KitRecipe r, string look, Vector3 c, Vector3 size, bool alongX) =>
        r.Add(SolidShape.Box, look, c, alongX ? size : new Vector3(size.z, size.y, size.x), Id);

    public static void Stair(KitRecipe r, string look, string cheek, Vector3 lo, float wide, float run, float y0, float y1, bool upAlongZ, bool upToward = true)
    {
        r.Begin(KitPart.Stair, look);
        int steps = Mathf.Max(1, Mathf.CeilToInt((y1 - y0) / Riser));
        float rise = (y1 - y0) / steps, tread = run / steps;
        for (int k = 0; k < steps; k++)
        {
            float g = upToward ? k * tread : run - (k + 1) * tread;
            float top = y0 + (k + 1) * rise;
            if (upAlongZ) r.Box(look, new Vector3(lo.x, y0, lo.z + g), new Vector3(lo.x + wide, top, lo.z + g + tread));
            else r.Box(look, new Vector3(lo.x + g, y0, lo.z), new Vector3(lo.x + g + tread, top, lo.z + wide));
        }
        if (cheek == null) return;
        float t = 0.2f;
        if (upAlongZ)
        {
            r.Box(cheek, new Vector3(lo.x - t, y0, lo.z), new Vector3(lo.x, y1 + 0.3f, lo.z + run));
            r.Box(cheek, new Vector3(lo.x + wide, y0, lo.z), new Vector3(lo.x + wide + t, y1 + 0.3f, lo.z + run));
        }
        else
        {
            r.Box(cheek, new Vector3(lo.x, y0, lo.z - t), new Vector3(lo.x + run, y1 + 0.3f, lo.z));
            r.Box(cheek, new Vector3(lo.x, y0, lo.z + wide), new Vector3(lo.x + run, y1 + 0.3f, lo.z + wide + t));
        }
    }

    public static void Bridge(KitRecipe r, string deck, string rail, string post, float x0, float x1, float z, float wide, float y, float sag, float thick)
    {
        r.Begin(KitPart.Bridge, deck);
        float span = x1 - x0;
        float Y(float t) => y - sag * 4f * t * (1f - t);
        for (int i = 0; i < BridgeSegments; i++)
        {
            float t0 = (float)i / BridgeSegments, t1 = (i + 1f) / BridgeSegments;
            float ax = x0 + span * t0, bx = x0 + span * t1, ay = Y(t0), by = Y(t1);
            float dx = bx - ax, dy = by - ay, len = Mathf.Sqrt(dx * dx + dy * dy);
            var q = Quaternion.Euler(0f, 0f, Mathf.Atan2(dy, dx) * Mathf.Rad2Deg);
            float my = (ay + by) * 0.5f;
            r.Add(SolidShape.Box, deck, new Vector3((ax + bx) * 0.5f, my - thick * 0.5f, z + wide * 0.5f), new Vector3(len, thick, wide), q, 12 * 4);
            r.Add(SolidShape.Box, rail, new Vector3((ax + bx) * 0.5f, my + RailHigh, z + 0.03f), new Vector3(len, 0.05f, 0.05f), q);
            r.Add(SolidShape.Box, rail, new Vector3((ax + bx) * 0.5f, my + RailHigh, z + wide - 0.03f), new Vector3(len, 0.05f, 0.05f), q);
        }
        foreach (float x in new[] { x0 + 0.1f, x1 - 0.1f })
            foreach (float zz in new[] { z + 0.1f, z + wide - 0.1f })
                r.Add(SolidShape.Round, post, new Vector3(x, (y + RailHigh + 0.2f) * 0.5f, zz), new Vector3(0.2f, y + RailHigh + 0.2f, 0.2f), Id);
    }

    public static void Tower(KitRecipe r, string look, string topLook, Vector3 foot, float wide, float deep, float high, TowerHead top, float topHigh, float topScale = 1f)
    {
        r.Begin(KitPart.Tower, look);
        float shaft = top == TowerHead.None ? high : high - topHigh;
        if (shaft > 0.01f) r.Box(look, foot - new Vector3(wide * 0.5f, 0f, deep * 0.5f), foot + new Vector3(wide * 0.5f, shaft, deep * 0.5f), 0, Course);
        var t = topLook ?? look;
        float y0 = foot.y + shaft;
        switch (top)
        {
            case TowerHead.Slats:
            case TowerHead.Open:
                float post = 0.18f;
                for (int i = 0; i < 4; i++)
                {
                    float sx = (i & 1) == 0 ? -1f : 1f, sz = (i & 2) == 0 ? -1f : 1f;
                    var c = foot + new Vector3(sx * (wide - post) * 0.5f, shaft + topHigh * 0.5f, sz * (deep - post) * 0.5f);
                    r.Add(SolidShape.Box, look, c, new Vector3(post, topHigh, post), Id);
                }
                r.Box(look, foot + new Vector3(-wide * 0.5f, shaft + topHigh - 0.15f, -deep * 0.5f), foot + new Vector3(wide * 0.5f, shaft + topHigh, deep * 0.5f));
                if (top == TowerHead.Open) break;
                int n = Mathf.Max(1, Mathf.FloorToInt((topHigh - 0.15f) / SlatEvery));
                for (int k = 0; k < n; k++)
                {
                    float y = shaft + (k + 0.5f) * SlatEvery;
                    r.Add(SolidShape.Box, t, foot + new Vector3(0f, y, -deep * 0.5f + SlatThick), new Vector3(wide - post * 2f, SlatThick, SlatThick * 3f), Quaternion.Euler(40f, 0f, 0f));
                    r.Add(SolidShape.Box, t, foot + new Vector3(0f, y, deep * 0.5f - SlatThick), new Vector3(wide - post * 2f, SlatThick, SlatThick * 3f), Quaternion.Euler(-40f, 0f, 0f));
                    r.Add(SolidShape.Box, t, foot + new Vector3(-wide * 0.5f + SlatThick, y, 0f), new Vector3(SlatThick * 3f, SlatThick, deep - post * 2f), Quaternion.Euler(0f, 0f, 40f));
                    r.Add(SolidShape.Box, t, foot + new Vector3(wide * 0.5f - SlatThick, y, 0f), new Vector3(SlatThick * 3f, SlatThick, deep - post * 2f), Quaternion.Euler(0f, 0f, -40f));
                }
                break;
            case TowerHead.Cap:
                r.Add(SolidShape.Pyramid, t, new Vector3(foot.x, y0 + topHigh * 0.5f, foot.z), new Vector3(wide * topScale, topHigh, deep * topScale), Id);
                break;
            case TowerHead.Dome:
                r.Add(SolidShape.Dome, t, new Vector3(foot.x, y0 + topHigh * 0.5f, foot.z), new Vector3(wide * topScale, topHigh, deep * topScale), Id);
                break;
        }
    }

    public static void Screen(KitRecipe r, string frame, string pane, Vector3 lo, bool alongX, float length, float high, int cols, int rows, float thick = 0.1f)
    {
        r.Begin(KitPart.Screen, pane);
        Vector3 a = alongX ? Vector3.right : Vector3.forward, n = alongX ? Vector3.forward : Vector3.right;
        void Box(string look, float u0, float u1, float y0, float y1, float c0, float c1)
        {
            var p = lo + a * u0 + Vector3.up * y0 + n * c0;
            var q = lo + a * u1 + Vector3.up * y1 + n * c1;
            r.Box(look, Vector3.Min(p, q), Vector3.Max(p, q));
        }
        float f = frame != null ? FrameWide : 0f;
        float cw = (length - f) / cols, rh = (high - f) / rows;
        for (int i = 0; i < cols; i++)
            for (int j = 0; j < rows; j++)
                Box(pane, f + i * cw, (i + 1) * cw, f + j * rh, (j + 1) * rh, thick * 0.5f - PaneThick, thick * 0.5f + PaneThick);
        if (frame == null) return;
        for (int i = 0; i <= cols; i++) Box(frame, i * cw, i * cw + f, 0f, high, 0f, thick);
        for (int j = 0; j <= rows; j++) Box(frame, 0f, length, j * rh, j * rh + f, 0f, thick);
    }
}
