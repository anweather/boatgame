using System;
using System.Collections.Generic;
using UnityEngine;

// The island people's roofs and walls as grown skins for the building kit: a rim (a rectangle with rounded corners, a circle when it has no sides) walked by its length, a bell of thatch over it (its eaves flared, its body steep, its top round, its long ridge arched like an upturned hull, a brow lifted over the door) laid in thick ragged courses of palm leaf with a lining, rafters and purlins under them, and a wall of posts with woven mats between, some shut, some rolled up, some propped out.
public sealed class HomeRim
{
    readonly List<(float run, Vector2 share, Vector2 way)> at = new();
    public readonly float lx, lz, r, length;

    public HomeRim(float halfWide, float halfDeep, float round)
    {
        r = Mathf.Min(round, Mathf.Min(halfWide, halfDeep));
        lx = halfWide - r;
        lz = halfDeep - r;
        const int each = 10;
        float run = 0f;
        Vector2 was = default;
        void Put(Vector2 share, float angle)
        {
            var way = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            var p = new Vector2(share.x * lx, share.y * lz) + way * r;
            if (at.Count > 0) run += (p - was).magnitude;
            was = p;
            at.Add((run, share, way));
        }
        Put(new Vector2(0f, 1f), 0f);
        foreach (var (sx, sz, from) in new[] { (1f, 1f, 0f), (1f, -1f, 0.5f), (-1f, -1f, 1f), (-1f, 1f, 1.5f) })
            for (int k = 0; k <= each; k++) Put(new Vector2(sx, sz), Mathf.PI * (from + 0.5f * k / each));
        Put(new Vector2(0f, 1f), 2f * Mathf.PI);
        length = run;
    }

    public (Vector2 share, Vector2 way) Of(float run)
    {
        run = Mathf.Repeat(run, length);
        int lo = 0, hi = at.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (at[mid].run <= run) lo = mid;
            else hi = mid;
        }
        float t = Mathf.InverseLerp(at[lo].run, at[hi].run, run);
        return (Vector2.Lerp(at[lo].share, at[hi].share, t), Vector2.Lerp(at[lo].way, at[hi].way, t).normalized);
    }

    public Vector3 At(float run, float y, float out_ = 0f)
    {
        var (share, way) = Of(run);
        return new Vector3(share.x * lx + way.x * (r + out_), y, share.y * lz + way.y * (r + out_));
    }
}

public sealed class HomeRoof
{
    static readonly Vector2[] Bell = { new(0f, 0f), new(0.2f, 0.1f), new(0.37f, 0.34f), new(0.56f, 0.64f), new(0.79f, 0.89f), new(1f, 1f) };

    public readonly HomeRim rim;
    public readonly float eaves, rise, arch, brow, browHalf, age;
    public readonly int seed;
    public float walled, soot;
    public HomeBroken broken;

    public HomeRoof(HomeRim rim, float eaves, float rise, float arch, float brow, float browHalf, float age, int seed)
    {
        this.rim = rim;
        this.eaves = eaves;
        this.rise = rise;
        this.arch = arch;
        this.brow = brow;
        this.browHalf = browHalf;
        this.age = age;
        this.seed = seed;
    }

    static Vector2 Along(float v)
    {
        float f = Mathf.Clamp01(v) * (Bell.Length - 1);
        int i = Mathf.Min((int)f, Bell.Length - 2);
        Vector2 a = Bell[Mathf.Max(0, i - 1)], b = Bell[i], c = Bell[i + 1], d = Bell[Mathf.Min(Bell.Length - 1, i + 2)];
        float t = f - i;
        return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
    }

    public Vector3 At(float run, float v, float proud = 0f)
    {
        var (share, way) = rim.Of(run);
        var p = Along(v);
        float left = 1f - p.x, lx = rim.lx * Mathf.Lerp(1f, 0.82f, v), reach = rim.r * left + 0.06f;
        float x = share.x * lx + way.x * reach, z = share.y * rim.lz * left + way.y * reach;
        float keel = rim.lx > 0.01f ? 1f - Mathf.Pow(Mathf.Clamp01(Mathf.Abs(x) / (rim.lx + rim.r)), 2f) : 0f;
        float y = eaves + rise * p.y + arch * keel * v;
        y -= 0.05f * (1f - v) * KitNoise.Noise(run * 0.7f, seed * 1.7f, 7601);
        if (way.y > 0f) y += brow * Mathf.Exp(-Mathf.Pow(x / browHalf, 4f)) * Mathf.Pow(Mathf.Clamp01(1f - v * 2.2f), 1.5f) * way.y;
        var up = new Vector3(way.x * 0.75f, 0.66f, way.y * 0.75f);
        return new Vector3(x, y, z) + up * proud;
    }

    public float VAt(float reachLeft)
    {
        float lo = 0f, hi = 1f;
        for (int k = 0; k < 16; k++)
        {
            float mid = (lo + hi) * 0.5f;
            if (1f - Along(mid).x > reachLeft) lo = mid;
            else hi = mid;
        }
        return lo;
    }

    public static float DropOver(float reachLeft, float rise)
    {
        float lo = 0f, hi = 1f;
        for (int k = 0; k < 16; k++)
        {
            float mid = (lo + hi) * 0.5f;
            if (1f - Along(mid).x > reachLeft) lo = mid;
            else hi = mid;
        }
        return Along(lo).y * rise;
    }

    float U(int k, int salt) => 0.5f + 0.5f * KitNoise.Hash(seed, k, salt);

    int AgeOf(float v, int k)
    {
        float patch = 0.5f + 0.5f * KitNoise.Noise(seed * 3.1f + k * 0.7f, v * 4f, 7603), old = age + 0.12f * (1f - v);
        return patch < old - 0.35f ? 2 : patch < old + 0.3f ? 1 : 0;
    }

    bool Sooty(float v, int k) => soot > 0f && v + 0.2f * (U(k, 7613) - 0.5f) > 1f - 0.34f * soot;

    bool Gone(float run, float v) => broken.Thatch(rim.Of(run).way, run, v);

    public float GoneShare()
    {
        if (broken == null) return 0f;
        int gone = 0;
        for (int i = 0; i < 60; i++)
            for (int j = 0; j < 8; j++)
                if (Gone(rim.length * (i + 0.5f) / 60f, j / 8f)) gone++;
        return gone / 480f;
    }

    string Capped => soot > 0.35f ? CityLooks.HomeDark : CityLooks.HomeStraw;

    void Course(Grown g, float v0, float v1, float each, float thick, float ragged, int salt)
    {
        int n = Mathf.Max(12, Mathf.RoundToInt(rim.length / each)), old = AgeOf(v0, salt), own = (int)(3.99f * U(salt, 7611));
        float slope = Mathf.Max(0.5f, (At(0f, 1f) - At(0f, 0f)).magnitude), from = U(salt, 7613);
        int often = Mathf.Max(1, Mathf.RoundToInt(rim.length / TidePaint.LeafRun));
        Vector3 P(int i, int j)
        {
            float run = rim.length * (i % n) / n, down = ragged * U(i % n + salt * 131, 7607) / slope;
            return j switch
            {
                0 => At(run, v0 - down * 0.4f, -0.01f),
                1 => At(run, v0 - down, thick * (0.75f + 0.5f * U(i % n + salt * 57, 7609))),
                2 => At(run, Mathf.Lerp(v0, v1, 0.5f), thick * 0.62f),
                _ => At(run, v1, 0.01f),
            };
        }
        bool sooty = Sooty(v0, salt);
        if (!sooty) g.painted = (i, j) => new Vector2(from + often * i / (float)n, TidePaint.LeafUp(old, own, (j - 1) * 0.5f));
        g.Sheet(n, 3, P, (_, j) => j == 0 || sooty ? CityLooks.HomeDark : CityLooks.HomeStrands, true, true, broken == null ? null : (i, _) => Gone(rim.length * (i + 0.5f) / n, v0));
        g.painted = null;
    }

    public void Lay(KitRecipe r, float course = 0.34f)
    {
        float slope = 0f;
        if (broken is { Down: true })
        {
            Taken(r);
            return;
        }
        for (int i = 0; i < 12; i++) slope += (At(rim.length * 0.25f, (i + 1f) / 12f) - At(rim.length * 0.25f, i / 12f)).magnitude;
        int rows = Mathf.Max(5, Mathf.RoundToInt(slope / course));
        r.Begin(KitPart.Pitch, CityLooks.HomeThatch);
        var whole = new Grown(r) { shown = GrownShown.Whole };
        for (int c = 0; c < rows; c++) Course(whole, (float)c / rows, Mathf.Min(1f, (c + 1.15f) / rows), c == 0 ? 0.2f : 0.62f, c == 0 ? 0.17f : 0.11f, c == 0 ? 0.26f : 0.13f, c);
        var plain = new Grown(r) { shown = GrownShown.Plain };
        for (int c = 0; c < 4; c++) Course(plain, c / 4f, Mathf.Min(1f, (c + 1.2f) / 4f), 1.1f, 0.14f, 0.2f, c);
        Ridge(r);
        Under(r);
        if (broken != null) Taken(r);
    }

    void Taken(KitRecipe r)
    {
        float around = rim.length * 0.72f, deep = (At(rim.length * 0.25f, 1f) - At(rim.length * 0.25f, 0f)).magnitude;
        int pieces = Mathf.RoundToInt(GoneShare() * around * deep / HomeBroken.ThatchAPiece);
        for (int k = 0; k < pieces; k++) broken.Takes(HomePart.Thatch, U(k, 7607) < age - 0.1f ? CityLooks.HomeGrey : U(k, 7607) < age + 0.45f ? CityLooks.HomeThatch : CityLooks.HomeStraw, HomeBroken.ThatchAPiece);
        int rafters = Rafters;
        for (int k = 0; k < rafters; k++)
            if (Lost(k, rafters)) broken.Takes(HomePart.Rafter, CityLooks.Drift, deep * (0.55f + 0.4f * U(k, 7609)));
        _ = r;
    }

    int Rafters => Mathf.Max(10, Mathf.RoundToInt(rim.length / 0.95f));

    bool Lost(int k, int n) => broken != null && broken.Rafter(rim.Of(rim.length * k / n).way, rim.length * k / n, k);

    void Ridge(KitRecipe r)
    {
        var g = new Grown(r);
        float half = rim.lx * 0.82f + 0.25f, top = At(rim.length * 0.25f, 1f).y;
        if (broken is { Framed: true })
        {
            BareRidge(r);
            return;
        }
        if (rim.lx < 0.3f)
        {
            float y = At(0f, 1f).y;
            g.Tube(new[] { new Vector3(0f, y - 0.25f, 0f), new Vector3(0f, y + 0.12f, 0f), new Vector3(0f, y + 0.42f, 0f), new Vector3(0f, y + 0.6f, 0f) }, t => Mathf.Lerp(0.34f, 0.07f, Mathf.Pow(t, 0.7f)), 9, (_, _) => Capped);
            foreach (float h in new[] { 0.08f, 0.3f }) r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0f, y + h, 0f), new Vector3(0.5f - 0.75f * h, 0.07f, 0.5f - 0.75f * h), Quaternion.identity);
            return;
        }
        const int n = 12;
        var path = new Vector3[n + 1];
        for (int i = 0; i <= n; i++)
        {
            float t = 2f * i / n - 1f, x = t * half;
            path[i] = new Vector3(x, eaves + rise + arch * (1f - Mathf.Pow(Mathf.Abs(x) / (rim.lx + rim.r), 2f)) + 0.1f + 0.2f * Mathf.Pow(Mathf.Abs(t), 6f), 0f);
        }
        g.Tube(path, t => 0.2f + 0.05f * Mathf.Sin(Mathf.PI * t), 8, (_, _) => Capped);
        r.Begin(KitPart.Lashing, CityLooks.Drift);
        for (int i = 1; i < n; i++)
            foreach (float s in new[] { -1f, 1f }) HomeParts.Bar(r, CityLooks.Drift, path[i] + new Vector3(0.06f * s, 0.26f, -0.2f * s), path[i] + new Vector3(-0.05f * s, -0.34f, 0.52f * s), 0.05f);
        _ = top;
    }

    void BareRidge(KitRecipe r)
    {
        if (rim.lx < 0.3f)
        {
            float y = At(0f, 0.97f, -0.16f).y;
            r.Add(SolidShape.Round, CityLooks.Rope, new Vector3(0f, y - 0.04f, 0f), new Vector3(0.36f, 0.2f, 0.36f), Quaternion.identity);
            return;
        }
        const int n = 6;
        float half = rim.lx * 0.82f;
        Vector3 P(int i)
        {
            float x = half * (2f * i / n - 1f);
            return new Vector3(x, eaves + rise + arch * (1f - Mathf.Pow(Mathf.Abs(x) / (rim.lx + rim.r), 2f)) - 0.12f, 0f);
        }
        for (int i = 0; i < n; i++) HomeParts.Bar(r, CityLooks.DarkWood, P(i), P(i + 1), 0.13f);
    }

    void Under(KitRecipe r)
    {
        int n = Mathf.Max(14, Mathf.RoundToInt(rim.length / (broken == null ? 0.7f : 0.35f)));
        void Lined(bool within, float from, float to, int rows) =>
            new Grown(r) { within = within, shown = GrownShown.Whole }.Sheet(n, rows, (i, j) => At(rim.length * (i % n) / n, from > 0f || to < 0.985f ? Mathf.Lerp(from, to, (float)j / rows) : (float)j / rows * 0.985f, -0.09f), (i, j) => (i * 5 + j * 3) % 7 < 3 ? CityLooks.HomeStraw : CityLooks.HomeThatch, true, false, broken == null ? null : (i, j) => Gone(rim.length * (i + 0.5f) / n, Mathf.Lerp(from, to, (j + 0.5f) / rows)));
        if (walled > 0f) Lined(false, 0f, walled, 2);
        Lined(true, walled, 0.985f, walled > 0f ? 7 : 9);
        r.Begin(KitPart.Beam, CityLooks.Drift);
        int rafters = Rafters;
        for (int k = 0; k < rafters; k++)
        {
            if (Lost(k, rafters)) continue;
            float run = rim.length * k / rafters;
            Vector3 was = At(run, 0.05f, -0.16f);
            foreach (float v in new[] { 0.28f, 0.52f, 0.76f, 0.97f })
            {
                var next = At(run, v, -0.16f);
                r.Within = broken == null && v > 0.3f;
                HomeParts.Bar(r, CityLooks.Drift, was, next, 0.075f);
                was = next;
            }
        }
        r.Within = broken == null;
        foreach (float v in new[] { 0.2f, 0.42f, 0.66f })
        {
            int m = Mathf.Max(12, rafters);
            for (int k = 0; k < m; k++)
                if (broken == null || !Lost(k * rafters / m, rafters) && !Lost((k + 1) * rafters / m % rafters, rafters)) HomeParts.Bar(r, CityLooks.DarkWood, At(rim.length * k / m, v, -0.22f), At(rim.length * (k + 1) / m, v, -0.22f), 0.055f);
        }
        r.Within = false;
        foreach (float x in rim.lx > 1.2f ? new[] { -0.55f * rim.lx, 0.55f * rim.lx } : new[] { 0f }) r.canopies.Add(new KitCanopy(new Vector3(x, eaves + 0.3f, 0f), (rim.lx > 1.2f ? 1.1f : 1f) * (rim.r + rim.lz)));
    }
}

public enum HomeBay { Shut, Rolled, Propped, Open, Gone, Torn }

public static class HomeWall
{
    public const float LowKnee = 0.32f;


    public static void Lay(KitRecipe r, HomeRim rim, float from, float top, float doorWide, float doorHigh, Func<int, int, HomeBay> bay, string band, int seed, HomeBroken broken = null)
    {
        float left = rim.length - doorWide, half = doorWide * 0.5f;
        int n = Mathf.Max(4, Mathf.RoundToInt(left / 1.2f));
        float each = left / n;
        var g = new Grown(r) { shown = GrownShown.Whole };
        var far = new Grown(r) { shown = GrownShown.Plain };
        void Panel(float a, float b, float lo, float hi, Func<int, string> look, float proud = 0f)
        {
            if (hi - lo < 0.03f) return;
            bool woven = look(1) != band;
            int m = Mathf.Max(1, Mathf.CeilToInt((b - a) / (woven ? 0.8f : 0.4f))), rows = woven ? 1 : Mathf.Max(1, Mathf.RoundToInt((hi - lo) / 0.3f));
            far.Leaf(2, 1, (i, j) => rim.At(Mathf.Lerp(a, b, i / 2f), Mathf.Lerp(lo, hi, j), proud), look(1));
            if (woven) g.painted = (i, j) => new Vector2(Mathf.Lerp(a, b, (float)i / m) / TidePaint.BandAcross, (Mathf.Lerp(lo, hi, j) - from + 0.3f * (seed & 3)) / TidePaint.BandHigh);
            for (int s = 0; s < 2; s++)
            {
                float o = proud + (s == 0 ? 0.02f : -0.02f);
                g.Sheet(m, rows, (i, j) => rim.At(Mathf.Lerp(a, b, (float)i / m), Mathf.Lerp(lo, hi, (float)j / rows), o), (_, j) => woven ? CityLooks.HomeBands : look(j), false, s == 0);
            }
            g.painted = null;
        }
        string Weave(int j) => ((j + seed) & 3) switch { 0 => CityLooks.Plait, 2 => CityLooks.OldPlait, _ => CityLooks.Pandanus };
        bool Stands(int k) => broken == null || broken.Post(k).share > HomeBroken.WholePost;
        for (int k = 0; k <= n; k++)
        {
            float s = half + k * each;
            bool jamb = k == 0 || k == n;
            var foot = rim.At(s, from - 0.05f);
            var on = rim.At(s, top - 0.16f);
            if (broken == null || !broken.Down && !broken.Framed) KitParts.Post(r, CityLooks.Drift, foot, top - from + 0.1f, jamb ? 0.17f : 0.13f);
            else on = Leaning(r, broken, k, foot, top - from + 0.1f, jamb ? 0.17f : 0.13f);
            if (Stands(k)) r.Add(SolidShape.Round, CityLooks.Rope, on, new Vector3(0.19f, 0.13f, 0.19f), Quaternion.identity);
            if (k == n) break;
            float a = s + 0.04f, b = s + each - 0.04f;
            var kind = bay(k, n);
            if (broken != null) kind = broken.Bay(rim.Of((a + b) * 0.5f).way, (a + b) * 0.5f, k, kind);
            if (kind is HomeBay.Gone or HomeBay.Torn)
            {
                broken.Takes(HomePart.Mat, Weave(k), kind == HomeBay.Gone ? each : each * 0.5f);
                bool low = !broken.Down || broken.Post(k).share > HomeBroken.Stump && broken.Post(k + 1).share > HomeBroken.Stump;
                if (low) Slab(r, rim, a, b, from + 0.05f, 0.1f, CityLooks.DarkWood);
                if (kind == HomeBay.Torn) Rag(r, rim, s, each, from, top, broken, k, Weave(k));
                continue;
            }
            float knee = kind == HomeBay.Shut ? top - 0.02f : from + (kind == HomeBay.Open ? LowKnee : 0.78f);
            Panel(a, b, from, knee, Weave);
            Slab(r, rim, a, b, from + 0.05f, 0.1f, CityLooks.DarkWood);
            Slab(r, rim, a, b, Mathf.Min(knee, top - 0.45f), 0.07f, CityLooks.Drift);
            var (_, way) = rim.Of((a + b) * 0.5f);
            var outward = new Vector3(way.x, 0f, way.y);
            if (kind == HomeBay.Rolled)
            {
                HomeParts.Bar(r, CityLooks.Pandanus, rim.At(a, top - 0.36f, 0.1f), rim.At(b, top - 0.36f, 0.1f), 0.2f);
                foreach (float t in new[] { 0.25f, 0.75f }) r.Add(SolidShape.Round, CityLooks.Rope, Vector3.Lerp(rim.At(a, top - 0.36f, 0.1f), rim.At(b, top - 0.36f, 0.1f), t), new Vector3(0.23f, 0.05f, 0.23f), Quaternion.FromToRotation(Vector3.up, (rim.At(b, 0f) - rim.At(a, 0f)).normalized));
            }
            if (kind == HomeBay.Propped)
            {
                Vector3 h0 = rim.At(a, top - 0.3f, 0.06f), h1 = rim.At(b, top - 0.3f, 0.06f), low = outward * 0.62f + Vector3.down * 0.62f;
                g.Leaf(2, 2, (i, j) => Vector3.Lerp(h0, h1, i / 2f) + low * (j / 2f), CityLooks.Pandanus, CityLooks.OldPlait);
                HomeParts.Bar(r, CityLooks.Drift, h0 + low, h1 + low, 0.05f);
                HomeParts.Bar(r, CityLooks.Drift, rim.At((a + b) * 0.5f, knee, 0.03f), (h0 + h1) * 0.5f + low, 0.04f);
            }
            if (band != null) Panel(a, b, top - 0.24f, top - 0.04f, _ => band, 0.03f);
        }
        float lintel = from + doorHigh;
        if (broken is { Down: true }) return;
        HomeParts.Bar(r, CityLooks.DarkWood, rim.At(-half, lintel + 0.07f, 0.02f), rim.At(half, lintel + 0.07f, 0.02f), 0.15f);
        if (top - lintel > 0.2f && broken is not { Framed: true }) Panel(-half, half, lintel + 0.12f, top, Weave);
        HomeParts.Ring(r, CityLooks.Drift, rim, top, 0.12f);
    }

    static Vector3 Leaning(KitRecipe r, HomeBroken broken, int k, Vector3 foot, float high, float thick)
    {
        var (share, lean) = broken.Post(k);
        var head = foot + new Vector3(lean.x * high, high * share, lean.y * high);
        HomeParts.Bar(r, CityLooks.Drift, foot, head, thick);
        if (share > HomeBroken.WholePost) return head + Vector3.down * 0.26f;
        for (int s = 0; s < 3; s++) HomeParts.Bar(r, CityLooks.HomeStraw, head + HomeParts.Way(120f * s + 40f * k) * (thick * 0.26f) - Vector3.up * 0.08f, head + HomeParts.Way(120f * s + 40f * k) * (thick * 0.2f) + Vector3.up * (0.07f + 0.1f * HomeParts.U(broken.seed, k * 3 + s, 8643)), thick * 0.3f, SolidShape.Cone);
        broken.Takes(HomePart.Post, CityLooks.Drift, high * (1f - share));
        return head;
    }

    static void Rag(KitRecipe r, HomeRim rim, float s, float each, float from, float top, HomeBroken broken, int k, string look)
    {
        var (share, lean) = broken.Post(k);
        float high = (top - from) * share - 0.12f;
        if (high < 0.5f) return;
        var hook = rim.At(s, from) + new Vector3(lean.x, 0f, lean.y) * high + Vector3.up * high;
        var (_, way) = rim.Of(s);
        Vector3 blown = new Vector3(broken.Blew.x, 0f, broken.Blew.y), out_ = new Vector3(way.x, 0f, way.y) * 0.1f, along = (rim.At(s + each, 0f) - rim.At(s, 0f)).normalized;
        float reach = Mathf.Min(high - 0.06f, 1.25f), wide = each * 0.62f;
        new Grown(r).Leaf(4, 5, (i, j) =>
        {
            float u = i / 4f, v = j / 5f;
            var fold = out_ * (1f + 0.6f * Mathf.Sin(u * 7f + k)) + blown * (0.16f * v * u);
            return hook + fold + along * (wide * u * (0.25f + 0.75f * v) + 0.05f) + Vector3.down * (reach * Mathf.Min(1f, v * (0.82f + 0.3f * HomeParts.U(broken.seed, k * 9 + i, 8645)) + 0.45f * u * (1f - v)));
        }, look, CityLooks.OldPlait);
    }

    static void Slab(KitRecipe r, HomeRim rim, float a, float b, float y, float thick, string look)
    {
        int m = Mathf.Max(1, Mathf.CeilToInt((b - a) / 0.7f));
        for (int i = 0; i < m; i++) HomeParts.Bar(r, look, rim.At(Mathf.Lerp(a, b, (float)i / m), y, 0.02f), rim.At(Mathf.Lerp(a, b, (i + 1f) / m), y, 0.02f), thick);
    }
}
