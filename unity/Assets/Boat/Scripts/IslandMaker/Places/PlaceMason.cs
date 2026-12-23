using System;
using System.Collections.Generic;
using UnityEngine;

// How a place's parts are laid (#1557): the same drawing told once and laid whole (walls of single stones in uneven lengths, course by course, a ruin's top broken) or plain (the same walls as a few boxes), measured from the place's middle, with the solid boxes a body meets laid beside what is drawn: a wall's columns up to their broken top with its openings left out, a floor's boards, a stair's ramp up the middle of its treads. Nothing here is rolled: every uneven stone comes from the place's seed.
public readonly struct PlaceOpening
{
    public readonly float at, wide, sill, high;

    public PlaceOpening(float at, float wide, float high, float sill = 0f)
    {
        this.at = at;
        this.wide = wide;
        this.high = high;
        this.sill = sill;
    }
}

public sealed class PlaceMason
{
    public const float Course = 0.42f, StoneLeast = 0.75f, StoneMost = 1.45f, StubLeast = 0.4f, Footing = 0.6f, Uneven = 0.035f, HoldEvery = 1.4f, PlainEvery = 2.8f, RampThick = 0.35f;
    public const int RingHolds = 16, RingPlain = 12;

    public readonly SitePlace place;
    public readonly KitRecipe r;
    public readonly bool fine;
    readonly Vector3 middle;
    readonly int seed;
    int laid;
    public (string look, float share)[] stones = { (CityLooks.Stone, 0.6f), (CityLooks.Rubble, 0.25f), (CityLooks.Dulled, 0.15f) };

    public PlaceMason(SitePlace place, KitRecipe r, bool fine, int seed, bool centred = true)
    {
        this.place = place;
        this.r = r;
        this.fine = fine;
        this.seed = seed;
        middle = centred ? place.Middle : Vector3.zero;
    }

    public float Unit() => Seeded.Unit(seed, laid++, fine ? 1 : 2);

    public Vector3 In(float x, float y, float z) => middle + new Vector3(x, y, z);

    public Vector3 In(Vector3 p) => middle + p;

    string Stone()
    {
        float u = Unit();
        foreach (var (look, share) in stones)
            if ((u -= share) <= 0f) return look;
        return stones[0].look;
    }

    string Main => stones[0].look;

    public void Begin(KitPart part, string look = null) => r.Begin(part, look ?? Main);

    public void Box(string look, float x0, float y0, float z0, float x1, float y1, float z1) => r.Box(look, In(x0, y0, z0), In(x1, y1, z1));

    public void Shape(SolidShape shape, string look, Vector3 at, Vector3 size, Quaternion turn) => r.Add(shape, look, In(at), size, turn);

    public void Hold(float x0, float y0, float z0, float x1, float y1, float z1)
    {
        var lo = In(x0, y0, z0);
        var hi = In(x1, y1, z1);
        Held((lo + hi) * 0.5f, hi - lo, Quaternion.identity);
    }

    public void Hold(Vector3 at, Vector3 size, Quaternion turn) => Held(In(at), size, turn);

    void Held(Vector3 at, Vector3 size, Quaternion turn)
    {
        if (fine) place.solids.Add(new PlaceSolid(at, size, turn));
    }

    public void Solid(string look, float x0, float y0, float z0, float x1, float y1, float z1)
    {
        Box(look, x0, y0, z0, x1, y1, z1);
        Hold(x0, y0, z0, x1, y1, z1);
    }

    public void Room(string name, float x0, float z0, float x1, float z1, float floor, float roof, bool walled = true, bool counted = true)
    {
        var room = new KitRoom(In(x0, floor, z0), In(x1, floor + KitRecipe.HeadRoom, z1), walled, float.NaN, middle.y + roof);
        r.rooms.Add(room);
        if (fine && counted) place.rooms.Add(new PlaceRoom(name, room));
    }

    public void Threshold(float x0, float z0, float x1, float z1, float floor, float high) => r.Threshold(In(x0, floor, z0), In(x1, floor + high, z1));

    public void Beam(string look, Vector3 from, Vector3 to, float thick, bool round = true) => KitParts.Beam(r, look, In(from), In(to), thick, round);

    public void Wall(Vector2 from, Vector2 to, float thick, float y0, Func<float, float> top, bool broken, params PlaceOpening[] openings)
    {
        Begin(KitPart.Wall);
        var way = (to - from).normalized;
        float length = (to - from).magnitude;
        var turn = Quaternion.LookRotation(Vector3.Cross(new Vector3(way.x, 0f, way.y), Vector3.up), Vector3.up);
        void Put(float s0, float s1, float a, float b, string look, float proud, bool held)
        {
            var c = from + way * ((s0 + s1) * 0.5f);
            var at = new Vector3(c.x, (a + b) * 0.5f, c.y);
            var size = new Vector3(s1 - s0, b - a, thick + proud);
            if (held) Hold(at, size, turn);
            else Shape(SolidShape.Box, look, at, size, turn);
        }
        Lay(length, y0, top, broken, openings, broken ? HoldEvery : 0f, broken ? PlainEvery : 0f, Put);
    }

    public void Ring(float inner, Func<float, float> outer, float y0, float y1, params PlaceOpening[] openings)
    {
        Begin(KitPart.Tower);
        float round = 2f * Mathf.PI * inner;
        void Put(float s0, float s1, float a, float b, string look, float proud, bool held)
        {
            float mid = (s0 + s1) * 0.5f / inner, half = (s1 - s0) * 0.5f / inner, o = outer((a + b) * 0.5f) + proud;
            float m = (inner + o) * 0.5f;
            var at = new Vector3(Mathf.Sin(mid) * m, (a + b) * 0.5f, Mathf.Cos(mid) * m);
            var size = new Vector3(2f * o * Mathf.Tan(half), b - a, o - inner);
            var turn = Quaternion.Euler(0f, mid * Mathf.Rad2Deg, 0f);
            if (held) Hold(at, size, turn);
            else Shape(SolidShape.Box, look, at, size, turn);
        }
        Lay(round, y0, _ => y1, false, openings, round / RingHolds, round / RingPlain, Put);
    }

    public static float RingAt(float inner, float degrees) => Mathf.Repeat(degrees, 360f) * Mathf.Deg2Rad * inner;

    void Lay(float length, float y0, Func<float, float> top, bool broken, PlaceOpening[] openings, float holdEvery, float plainEvery, Action<float, float, float, float, string, float, bool> put)
    {
        bool grounded = y0 <= 0f;
        if (fine)
        {
            foreach (var (s0, s1, a, b) in Columns(length, y0, top, openings, holdEvery)) put(s0, s1, grounded && a <= y0 ? a - Footing : a, b, null, 0f, true);
            if (grounded) foreach (var (s0, s1, a, _) in Columns(length, y0, _ => y0 + Course, openings, plainEvery > 0f ? plainEvery : 4f)) put(s0, s1, a - Footing, a, Main, 0f, false);
            Stones(length, y0, top, broken, openings, put);
            return;
        }
        foreach (var (s0, s1, a, b) in Columns(length, y0, top, openings, plainEvery)) put(s0, s1, grounded && a <= y0 ? a - Footing : a, b, Main, 0f, false);
    }

    void Stones(float length, float y0, Func<float, float> top, bool broken, PlaceOpening[] openings, Action<float, float, float, float, string, float, bool> put)
    {
        for (int k = 0; k < 200; k++)
        {
            float a = y0 + k * Course, b = a + Course;
            bool any = false;
            foreach (var (s0, s1) in Free(length, a - y0, b - y0, openings))
            {
                float s = s0;
                while (s < s1 - 1e-3f)
                {
                    float e = s + Mathf.Lerp(StoneLeast, StoneMost, Unit());
                    if (s1 - e < StubLeast) e = s1;
                    float reach = top((s + e) * 0.5f);
                    float upTo = broken ? reach >= a + Course * 0.5f ? b : a : Mathf.Min(b, reach);
                    string look = Stone();
                    float proud = Unit() * Uneven;
                    if (upTo > a + 0.02f)
                    {
                        any = true;
                        put(s, e, a, upTo, look, proud, false);
                    }
                    s = e;
                }
            }
            if (!any && a > y0 + Course * 6f) return;
        }
    }

    static List<(float, float)> Free(float length, float lo, float hi, PlaceOpening[] openings)
    {
        var free = new List<(float, float)> { (0f, length) };
        foreach (var o in openings)
        {
            if (o.sill >= hi - 0.01f || o.sill + o.high <= lo + 0.01f) continue;
            var left = new List<(float, float)>();
            float a = o.at - o.wide * 0.5f, b = o.at + o.wide * 0.5f;
            foreach (var (s0, s1) in free)
            {
                if (a > s0) left.Add((s0, Mathf.Min(s1, a)));
                if (b < s1) left.Add((Mathf.Max(s0, b), s1));
            }
            free = left.FindAll(x => x.Item2 - x.Item1 > 0.02f);
        }
        return free;
    }

    static List<(float s0, float s1, float a, float b)> Columns(float length, float y0, Func<float, float> top, PlaceOpening[] openings, float every)
    {
        var cuts = new List<float> { 0f, length };
        foreach (var o in openings)
        {
            cuts.Add(Mathf.Clamp(o.at - o.wide * 0.5f, 0f, length));
            cuts.Add(Mathf.Clamp(o.at + o.wide * 0.5f, 0f, length));
        }
        cuts.Sort();
        var all = new List<(float, float, float, float)>();
        for (int k = 0; k + 1 < cuts.Count; k++)
        {
            float from = cuts[k], run = cuts[k + 1] - from;
            if (run < 0.02f) continue;
            int n = every > 0f ? Mathf.Max(1, Mathf.CeilToInt(run / every - 0.01f)) : 1;
            for (int i = 0; i < n; i++)
            {
                float s0 = from + run * i / n, s1 = from + run * (i + 1) / n, mid = (s0 + s1) * 0.5f, reach = top(mid);
                var over = new List<PlaceOpening>();
                foreach (var o in openings)
                    if (mid > o.at - o.wide * 0.5f && mid < o.at + o.wide * 0.5f) over.Add(o);
                over.Sort((p, q) => p.sill.CompareTo(q.sill));
                float y = y0;
                foreach (var o in over)
                {
                    float sill = Mathf.Min(reach, y0 + o.sill);
                    if (sill > y + 0.02f) all.Add((s0, s1, y, sill));
                    y = Mathf.Max(y, y0 + o.sill + o.high);
                }
                if (reach > y + 0.02f) all.Add((s0, s1, y, reach));
            }
        }
        return all;
    }

    public void RoundFloor(string look, float reach, float top, float thick, float board, bool within, params Vector4[] holes)
    {
        Begin(KitPart.Floor, look);
        var cuts = new List<float>();
        int n = Mathf.CeilToInt(reach * 2f / board);
        for (int k = 0; k <= n; k++) cuts.Add(-reach + reach * 2f * k / n);
        foreach (var h in holes)
        {
            cuts.Add(h.x);
            cuts.Add(h.z);
        }
        cuts.Sort();
        bool was = r.Within;
        for (int k = 0; k + 1 < cuts.Count; k++)
        {
            float x0 = cuts[k], x1 = cuts[k + 1], mid = (x0 + x1) * 0.5f;
            if (x1 - x0 < 0.02f) continue;
            float half = Mathf.Sqrt(Mathf.Max(0f, reach * reach - mid * mid));
            var free = new List<(float, float)> { (-half, half) };
            foreach (var h in holes)
            {
                if (mid < h.x || mid > h.z) continue;
                var left = new List<(float, float)>();
                foreach (var (z0, z1) in free)
                {
                    if (h.y > z0) left.Add((z0, Mathf.Min(z1, h.y)));
                    if (h.w < z1) left.Add((Mathf.Max(z0, h.w), z1));
                }
                free = left;
            }
            foreach (var (z0, z1) in free)
            {
                if (z1 - z0 < 0.02f) continue;
                Hold(x0, top - thick, z0, x1, top, z1);
                if (fine) r.Within = within;
                Box(look, x0, top - thick, z0, x1 - (fine && board < 0.5f ? 0.015f : 0f), top, z1);
                r.Within = was;
            }
        }
    }

    public void Slabs(float x0, float z0, float x1, float z1, float top, float slab, float missing, string bed)
    {
        Begin(KitPart.Floor);
        const float Thick = 0.14f, BedUnder = 0.02f;
        Box(bed, x0, top - 0.3f, z0, x1, top - BedUnder, z1);
        if (!fine)
        {
            Box(Main, x0 + slab * 0.5f, top - Thick, z0 + slab * 0.5f, x1 - slab * 0.5f, top, z1 - slab * 0.5f);
            return;
        }
        int nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / slab)), nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / slab));
        float wide = (x1 - x0) / nx, deep = (z1 - z0) / nz;
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++)
            {
                bool edge = i == 0 || j == 0 || i == nx - 1 || j == nz - 1;
                float u = Unit(), low = Unit() * 0.03f;
                string look = Stone();
                if (u < (edge ? missing * 2f : missing)) continue;
                Box(look, x0 + i * wide + 0.02f, top - Thick, z0 + j * deep + 0.02f, x0 + (i + 1) * wide - 0.02f, top - low, z0 + (j + 1) * deep - 0.02f);
            }
    }

    public void Stair(string look, Vector3 foot, Vector3 head, float wide, float bottom, float riser = 0.2f)
    {
        Begin(KitPart.Stair, look);
        var flat = new Vector3(head.x - foot.x, 0f, head.z - foot.z);
        float run = flat.magnitude, rise = head.y - foot.y;
        var way = flat / run;
        var turn = Quaternion.LookRotation(way, Vector3.up);
        int steps = fine ? Mathf.Max(1, Mathf.CeilToInt(rise / riser)) : 4;
        for (int k = 0; k < steps; k++)
        {
            float a = run * k / steps, b = run * (k + 1) / steps, top = foot.y + rise * (k + 0.5f) / steps;
            var at = foot + way * ((a + b) * 0.5f);
            Shape(SolidShape.Box, look, new Vector3(at.x, (bottom + top) * 0.5f, at.z), new Vector3(wide, top - bottom, b - a), turn);
        }
        Ramp(foot, head, wide);
        const int Fills = 5;
        for (int k = 1; k < Fills; k++)
        {
            float a = run * k / Fills, b = run * (k + 1) / Fills, top = foot.y + rise * k / Fills - 0.05f;
            var at = foot + way * ((a + b) * 0.5f);
            if (top > bottom) Hold(new Vector3(at.x, (bottom + top) * 0.5f, at.z), new Vector3(wide, top - bottom, b - a), turn);
        }
        if (fine) place.stairs.Add(new PlaceStair(In(foot), In(head), wide));
    }

    public void Ramp(Vector3 foot, Vector3 head, float wide)
    {
        var way = (head - foot).normalized;
        var turn = Quaternion.LookRotation(way, Vector3.up);
        Hold((foot + head) * 0.5f - turn * Vector3.up * (RampThick * 0.5f), new Vector3(wide, RampThick, (head - foot).magnitude), turn);
    }

    public void Doorstep(string look, float x0, float x1, float z, float floor, float run = 0.6f)
    {
        Begin(KitPart.Footing, look);
        Box(look, x0, -0.3f, z - run, x1, floor * 0.5f, z);
        Ramp(new Vector3((x0 + x1) * 0.5f, 0f, z - run), new Vector3((x0 + x1) * 0.5f, floor, z), x1 - x0);
    }

    public void Apron(float x0, float z0, float x1, float z1, float top, float run = 0.4f)
    {
        Hold(x0, top - 0.5f, z0, x1, top, z1);
        float mx = (x0 + x1) * 0.5f, mz = (z0 + z1) * 0.5f;
        Ramp(new Vector3(mx, 0f, z0 - run), new Vector3(mx, top, z0), x1 - x0);
        Ramp(new Vector3(mx, 0f, z1 + run), new Vector3(mx, top, z1), x1 - x0);
        Ramp(new Vector3(x0 - run, 0f, mz), new Vector3(x0, top, mz), z1 - z0);
        Ramp(new Vector3(x1 + run, 0f, mz), new Vector3(x1, top, mz), z1 - z0);
    }

    public void Slab(string look, Vector3 a, Vector3 b, Vector3 c, Vector3 d, float thick, bool drawn = true)
    {
        var along = ((d - a) + (c - b)) * 0.5f;
        var across = ((b - a) + (c - d)) * 0.5f;
        var up = Vector3.Cross(along, across).normalized;
        if (up.y < 0f) up = -up;
        var turn = Quaternion.LookRotation(along.normalized, up);
        var at = (a + b + c + d) * 0.25f - up * (thick * 0.5f);
        var size = new Vector3(across.magnitude + 0.1f, thick, along.magnitude + 0.1f);
        if (drawn) Shape(SolidShape.Box, look, at, size, turn);
        Hold(at, size, turn);
    }

    public void Column(Vector2 at, float foot, float high, float round, bool whole)
    {
        Begin(KitPart.Post);
        const float Base = 0.25f, Drum = 0.85f;
        Shape(SolidShape.Box, Main, new Vector3(at.x, foot + Base * 0.5f, at.y), new Vector3(round * 1.45f, Base, round * 1.45f), Quaternion.identity);
        float shaft = high - Base - (whole ? Base : 0f);
        int drums = fine ? Mathf.Max(1, Mathf.RoundToInt(shaft / Drum)) : 1;
        for (int k = 0; k < drums; k++)
        {
            float a = foot + Base + shaft * k / drums, b = foot + Base + shaft * (k + 1) / drums;
            float thin = Mathf.Lerp(1f, 0.86f, (k + 0.5f) / drums), slip = fine ? 0.03f : 0f;
            var size = new Vector3(round * thin, b - a, round * thin);
            Shape(fine ? SolidShape.Smooth : SolidShape.Box, Stone(), new Vector3(at.x + (Unit() - 0.5f) * slip, (a + b) * 0.5f, at.y + (Unit() - 0.5f) * slip), size, Quaternion.Euler(0f, Unit() * 40f, 0f));
        }
        if (whole) Shape(SolidShape.Box, Main, new Vector3(at.x, foot + high - Base * 0.5f, at.y), new Vector3(round * 1.4f, Base, round * 1.4f), Quaternion.identity);
        float r2 = round * 0.55f;
        Hold(at.x - r2, foot - 0.2f, at.y - r2, at.x + r2, foot + high, at.y + r2);
    }

    public void Fallen(Vector2 at, float foot, float turnY, float round, float length)
    {
        Begin(KitPart.Post);
        var turn = Quaternion.Euler(0f, turnY, 0f) * Quaternion.Euler(90f, 0f, 0f);
        Shape(fine ? SolidShape.Smooth : SolidShape.Box, Stone(), new Vector3(at.x, foot + round * 0.45f, at.y), new Vector3(round, length, round), turn);
        Hold(new Vector3(at.x, foot + round * 0.45f, at.y), new Vector3(round * 0.9f, length, round * 0.9f), turn);
    }

    public void Heap(Vector2 at, float foot, float reach, float high, int count)
    {
        Begin(KitPart.Footing);
        int n = fine ? count : Mathf.Min(2, count);
        for (int k = 0; k < n; k++)
        {
            float a = 360f * Unit(), out1 = Mathf.Sqrt(Unit()), up = high * (1f - out1) * (0.5f + 0.5f * Unit());
            float s = Mathf.Lerp(0.35f, 0.85f, Unit()) * (fine ? 1f : 1.6f);
            var p = new Vector3(at.x + Mathf.Sin(a * Mathf.Deg2Rad) * reach * out1, foot + up + s * 0.2f, at.y + Mathf.Cos(a * Mathf.Deg2Rad) * reach * out1);
            Shape(SolidShape.Box, Stone(), p, new Vector3(s * 1.2f, s * 0.7f, s), Quaternion.Euler(Unit() * 24f - 12f, Unit() * 180f, Unit() * 24f - 12f));
        }
        Hold(at.x - reach * 0.7f, foot - 0.3f, at.y - reach * 0.7f, at.x + reach * 0.7f, foot + high * 0.6f, at.y + reach * 0.7f);
    }

    public void Rail(string look, Vector3 from, Vector3 to, float high = 1f)
    {
        Begin(KitPart.Beam, look);
        Beam(look, from + Vector3.up * high, to + Vector3.up * high, 0.09f, false);
        int posts = fine ? 3 : 2;
        for (int k = 0; k < posts; k++)
        {
            var p = Vector3.Lerp(from, to, k / (posts - 1f));
            Shape(SolidShape.Box, look, p + Vector3.up * (high * 0.5f), new Vector3(0.09f, high, 0.09f), Quaternion.identity);
        }
        var way = to - from;
        Hold((from + to) * 0.5f + Vector3.up * (high * 0.5f), new Vector3(0.09f, high, way.magnitude), Quaternion.LookRotation(way.normalized, Vector3.up));
    }
}
