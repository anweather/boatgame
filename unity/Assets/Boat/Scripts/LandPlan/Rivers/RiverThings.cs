// What lies in a river and on its bars (#1756): stones rolled round, sorted by the water's strength (great ones where it falls in steps, laid across it as sills; cobbles on the riffles, small ones on the bars), a row to step across on where the water is slack enough; trunks fallen from a cut bank into the pool below it, their roots still on the bank, with the drift wood caught behind them, and one lying from bank to bank. Laid by place and seed.
using System.Collections.Generic;
using UnityEngine;

public struct RiverLies
{
    public Vector3 at, size;
    public float turn, tip, level;
    public int salt;
    public bool stepping, broken, great;
}

public struct RiverTrunk
{
    public Vector3 from, to;
    public float thick, level;
    public int salt;
    public bool roots, across;
}

public sealed class RiverThings
{
    public const float Square = 48f, Each = 0.8f, Least = 0.2f, NearTo = 46f, MiddleTo = 170f, FarTo = 700f, MiddleLeast = 0.36f, FarLeast = 0.95f, StepEvery = 86f, WoodEvery = 74f, TipLies = 0.2f, LipLeast = 0.3f, LipBefore = 3f, LipAfter = 1.2f;
    public const float Stone = 0f, Wall = 0.25f, Great = 0.3f, Column = 0.45f, Wood = 1f, Earth = 2f;

    public readonly List<RiverLies> stones = new();
    public readonly List<RiverTrunk> trunks = new();
    public readonly List<Vector3> kept = new();
    public readonly RiverBanks banks;
    public readonly RiverLife life;
    public readonly List<RiverTrack> tracks;
    public readonly RiverLand land;
    public readonly Color rock;

    public RiverThings(RiverLand land, Color rock)
    {
        this.land = land;
        this.rock = rock;
        banks = new RiverBanks(land);
        for (int c = 0; c < land.courses.Count; c++) Bed(c);
        for (int c = 0; c < land.courses.Count; c++)
        {
            Sills(c);
            if (land.courses[c].steps[land.courses[c].steps.Length / 2].half < 1.4f) continue;
            Steps(c);
            Fallen(c);
        }
        Round();
        Broken();
        Stranded();
        if (land.great != null) ByTheGreatFall(land.great);
        life = RiverLifeLaid.Of(land, this);
        tracks = RiverLifeLaid.Tracks(land, life);
    }

    float U(int a, int b, int what) => RiverNoise.Hash(land.seed + 60 + what, a, b);

    void Put(Vector2 p, float size, int salt, bool stepping = false, float raised = 0f, bool broken = false)
    {
        var here = land.At(p);
        if (!stepping && OverAFall(p, size)) return;
        float a = U(salt, 1, 1), b = U(salt, 2, 1), sunk = stepping ? 0f : Mathf.Lerp(0.18f, 0.42f, U(salt, 3, 1));
        var wide = new Vector3(size * (1f + 0.35f * a), size * (stepping ? 0.75f : 0.55f + 0.25f * b), size * (0.8f + 0.25f * b));
        float y = stepping ? here.level + raised - wide.y * 0.42f : here.ground + wide.y * (0.5f - sunk);
        stones.Add(new RiverLies { at = new Vector3(p.x, y, p.y), size = wide, turn = U(salt, 4, 1), tip = stepping ? 0f : (U(salt, 5, 1) - 0.5f) * 0.5f, level = Mathf.Min(here.level > -100f ? here.level : land.LevelBeside(p), here.ground + 1.3f), salt = salt, stepping = stepping, broken = broken });
    }

    void ByTheGreatFall(GreatFall great)
    {
        stones.RemoveAll(s => great.UnderTheBed(new Vector2(s.at.x, s.at.z), out _, out _) || great.OffTheWay(new Vector2(s.at.x, s.at.z)) < s.size.x * 0.6f + GreatFall.WayHalf);
        foreach (var (at, size, salt) in great.Blocks())
        {
            Put(at, size, salt, broken: true);
            var s = stones[stones.Count - 1];
            (s.great, s.at.y) = (true, land.At(at).ground + s.size.y * 0.24f);
            stones[stones.Count - 1] = s;
        }
    }

    public bool OverAFall(Vector2 p, float size)
    {
        if (size < LipLeast) return false;
        float reaches = size * 0.675f;
        foreach (var fall in land.EveryFall)
        {
            var off = p - fall.at;
            float along = Vector2.Dot(off, fall.way), aside = Mathf.Abs(off.x * fall.way.y - off.y * fall.way.x);
            if (along > -LipBefore - reaches && along < LipAfter + reaches && aside < fall.half + reaches) return true;
        }
        return false;
    }

    void Bed(int course)
    {
        var c = land.courses[course];
        int rows = (int)(c.Length / Each);
        for (int r = 0; r < rows; r++)
        {
            float along = (r + 0.5f) * Each;
            var s = c.At(along);
            int side = Mathf.CeilToInt((s.half + 4.5f) / Each);
            for (int k = -side; k <= side; k++)
            {
                int salt = course * 1000003 + r * 211 + k + 100;
                float slide = (U(salt, 0, 2) - 0.5f) * Each, aside = (k + U(salt, 0, 3) - 0.5f) * Each, pick = U(salt, 0, 4), big = U(salt, 0, 5);
                var p = c.At(Mathf.Clamp(along + slide, 0f, c.Length)).at + new Vector2(-s.way.y, s.way.x) * aside;
                var here = land.At(p);
                if (here.sand > 0.35f || here.gravel < 0.3f) continue;
                float lies = here.gravel * (1f - here.mud) * Mathf.Lerp(0.16f, 0.62f, RiverNoise.Ease(0.08f, 0.5f, s.stone)) * (0.6f + 0.8f * Mathf.Clamp01(0.5f + 1.2f * RiverNoise.At(land.seed + 61, p.x / 3.1f, p.y / 3.1f)));
                if (pick > lies) continue;
                float most = Mathf.Lerp(1.7f, 3.4f, s.fall) * s.stone + 0.16f, size = s.stone * 0.55f + 0.09f + (most - s.stone * 0.55f) * big * big * big * big;
                if (here.Deep < -0.05f && s.fall < 0.4f) size *= 0.7f;
                if (size < Least || c.name != "river" && size > s.half * 0.7f) continue;
                Put(p, size, salt);
            }
        }
    }

    void Sills(int course)
    {
        var c = land.courses[course];
        for (int k = 4; k < c.steps.Length - 4; k++)
        {
            var s = c.steps[k];
            if (s.fall < 0.6f || s.pool > c.steps[k - 1].pool || c.steps[k - 1].pool <= 0.5f || s.pool > 0.5f) continue;
            if (c.falls.Exists(f => k > f.lip - 4 && k < f.lip + 12)) continue;
            float size = Mathf.Lerp(0.55f, 1.35f, U(k, course, 6)) * Mathf.Clamp(s.half * 0.7f, 0.35f, 1.15f), aside = -s.half * 1.25f;
            for (int n = 0; aside < s.half * 1.3f && n < 9; n++)
            {
                float own = size * Mathf.Lerp(0.65f, 1.35f, U(k, n, 7));
                bool gap = n == 1 + (int)(U(k, 0, 8) * 2.99f);
                if (!gap) Put(s.at + new Vector2(-s.way.y, s.way.x) * (aside + own * 0.5f) + s.way * ((U(k, n, 9) - 0.5f) * 0.7f), own, course * 1000003 + 500000 + k * 11 + n);
                aside += own * (gap ? 1.1f : 0.95f);
            }
        }
        foreach (var fall in c.falls)
            for (int n = 0; n < 16; n++)
            {
                float side = n % 2 == 0 ? 1f : -1f, u = U(fall.lip, n, 10), size = Mathf.Lerp(0.6f, 1.9f, u * u), out_ = fall.half * (1.05f + 0.75f * U(fall.lip, n, 11)), down = 1.5f + 5.5f * U(fall.lip, n, 12);
                Put(fall.at + fall.way * down + new Vector2(-fall.way.y, fall.way.x) * (side * out_), size, 900000 + fall.lip * 31 + n);
            }
    }

    void Steps(int course)
    {
        var c = land.courses[course];
        for (float want = 34f; want < c.Length - 12f; want += StepEvery * (0.8f + 0.4f * U((int)want, course, 13)))
        {
            int best = -1;
            for (int k = (int)((want - 14f) * 2f); k < (int)((want + 14f) * 2f); k++)
                if (k > 2 && k < c.steps.Length - 3 && c.steps[k].fall < 0.2f && c.steps[k].sand < 0.2f && (best < 0 || c.steps[k].pool < c.steps[best].pool - 0.01f)) best = k;
            if (best < 0) continue;
            var s = c.steps[best];
            kept.Add(new Vector3(s.at.x, s.at.y, s.half + 3.2f));
            int many = Mathf.CeilToInt((2f * s.half + 0.6f) / 0.78f);
            for (int n = 0; n < many; n++)
            {
                float aside = Mathf.Lerp(-s.half - 0.1f, s.half + 0.1f, n / (many - 1f));
                Put(s.at + new Vector2(-s.way.y, s.way.x) * aside + s.way * ((U(best, n, 14) - 0.5f) * 0.45f), Mathf.Lerp(0.5f, 0.68f, U(best, n, 15)), 700000 + best * 13 + n, true, 0.14f + 0.06f * U(best, n, 16));
            }
        }
    }

    void Fallen(int course)
    {
        var c = land.courses[course];
        bool crossed = false;
        for (float want = 30f; want < c.Length - 25f; want += WoodEvery * (0.7f + 0.6f * U((int)want, course, 17)))
        {
            int best = -1;
            for (int k = (int)((want - 18f) * 2f); k < (int)((want + 18f) * 2f); k++)
                if (k > 6 && k < c.steps.Length - 6 && c.steps[k].fall < 0.5f && c.steps[k].sand < 0.3f && (best < 0 || Mathf.Abs(c.steps[k].bend) > Mathf.Abs(c.steps[best].bend))) best = k;
            if (best < 0 || Mathf.Abs(c.steps[best].bend) < 0.3f) continue;
            var s = c.steps[best];
            float outer = s.bend > 0f ? -1f : 1f;
            var left = new Vector2(-s.way.y, s.way.x);
            bool across = !crossed && want > 100f;
            crossed |= across;
            Vector2 root = s.at + left * (outer * (s.half + (across ? 2.6f : 1.5f))) - s.way * 0.8f, tip = across ? s.at - left * (outer * (s.half + 3f)) + s.way * 0.9f : s.at - left * (outer * s.half * 0.45f) + s.way * (3.6f + 2.4f * U(best, 0, 18));
            float thick = Mathf.Lerp(0.3f, 0.46f, U(best, 1, 18));
            Vector3 from = new(root.x, land.At(root).ground + thick * (across ? 0.7f : 0.9f), root.y), to = new(tip.x, across ? land.At(tip).ground + thick * TipLies : s.level + 0.02f, tip.y);
            if (across) from.y = Mathf.Max(from.y, s.level + 0.75f);
            trunks.Add(new RiverTrunk { from = from, to = to, thick = thick, level = s.level, salt = 40 + best, roots = true, across = across });
            if (across) kept.Add(new Vector3(root.x, root.y, 2.6f));
            if (across) kept.Add(new Vector3(tip.x, tip.y, 2.6f));
            if (across) continue;
            for (int n = 0; n < 15; n++)
            {
                float t = 0.25f + 0.65f * U(best, n, 19), lean = (U(best, n, 20) - 0.5f) * 1.5f, length = Mathf.Lerp(0.9f, 3.2f, U(best, n, 21)), up = 0.06f + 0.34f * U(best, n, 22) * U(best, n, 25);
                var middle = Vector2.Lerp(root, tip, t) - s.way * (0.35f + 1.1f * U(best, n, 23));
                var way = (tip - root).normalized + s.way * lean;
                way = way.normalized * (length * 0.5f);
                float y = Mathf.Max(s.level + up, land.At(middle).ground + 0.08f);
                trunks.Add(new RiverTrunk { from = new Vector3(middle.x - way.x, y - 0.06f, middle.y - way.y), to = new Vector3(middle.x + way.x, y + 0.1f, middle.y + way.y), thick = Mathf.Lerp(0.035f, 0.11f, U(best, n, 24)), level = s.level, salt = best * 31 + n });
            }
        }
    }

    public static float Away(Vector2 corner, Vector3 eye)
    {
        float half = Square * 0.5f, x = Mathf.Max(Mathf.Abs(eye.x - corner.x - half) - half, 0f), z = Mathf.Max(Mathf.Abs(eye.z - corner.y - half) - half, 0f);
        return Mathf.Sqrt(x * x + z * z);
    }

    public static int LevelAt(Vector2 corner, Vector3 eye)
    {
        float away = Away(corner, eye);
        return away < NearTo ? 0 : away < MiddleTo ? 1 : away < FarTo ? 2 : -1;
    }

    void Stranded()
    {
        for (int c = 0; c < land.courses.Count; c++)
        {
            var course = land.courses[c];
            for (int k = 0; k < course.steps.Length; k += 9)
            {
                var s = course.steps[k];
                if (s.sand < 0.6f || k > course.steps.Length - 40) continue;
                for (int n = 0; n < 2; n++)
                {
                    float side = U(k, n, 30) < 0.5f ? -1f : 1f, off = s.half + 1.2f + 9f * U(k, n, 31), u = U(k, n, 32), length = Mathf.Lerp(0.5f, 5.2f, u * u * u), thick = 0.022f + length * Mathf.Lerp(0.02f, 0.045f, U(k, n, 33));
                    var p = s.at + new Vector2(-s.way.y, s.way.x) * (side * off);
                    var way = (s.way + new Vector2(U(k, n, 34) - 0.5f, U(k, n, 35) - 0.5f) * 1.5f).normalized * (length * 0.5f);
                    var (a, b) = (p - way, p + way);
                    trunks.Add(new RiverTrunk { from = new Vector3(a.x, land.At(a).ground + thick * 0.45f, a.y), to = new Vector3(b.x, land.At(b).ground + thick * 0.4f, b.y), thick = thick, level = s.level - 0.4f, salt = 7000 + k * 3 + n, roots = length > 3.6f });
                }
            }
        }
    }

    void Broken()
    {
        for (int w = 0; w < land.walls.Count; w++)
        {
            if (land.walls[w].great != null) continue;
            float gone = 0f;
            for (int k = 1; k < land.walls[w].line.Count; k++)
            {
                gone += (land.walls[w].line[k] - land.walls[w].line[k - 1]).magnitude;
                Strewn(w, k, gone);
            }
        }
    }

    void Strewn(int w, int k, float gone)
    {
        var wall = land.walls[w];
        bool great = wall.blocks > 0.6f;
        Vector2 a = wall.line[k - 1], along = wall.line[k] - a, faces = new Vector2(along.y, -along.x).normalized;
        int many = great ? Mathf.CeilToInt(along.magnitude / 1.1f) : 2;
        for (int n = 0; n < many; n++)
        {
            int salt = 1200000 + w * 40009 + k * 97 + n;
            float u = U(salt, 0, 40), out_ = (great ? 1.5f : 0.4f) + (great ? 9f : 2.8f) * U(salt, 1, 40) * U(salt, 2, 40), clump = RiverNoise.Along(land.seed + 63 + w, gone / (great ? 9f : 2.6f));
            var p = a + along * U(salt, 3, 40) + faces * out_;
            float stands = wall.top(a) - land.At(p).ground;
            if (U(salt, 4, 40) > 0.4f + 0.75f * clump || stands < 0.5f) continue;
            var here = land.At(p);
            if (here.Deep > 0.7f || here.level > -100f && here.quick > 0.5f && here.Deep > 0.1f || OnTheWay(p)) continue;
            Put(p, Mathf.Min(Mathf.Lerp(great ? 0.35f : 0.28f, great ? 3.4f : 1.5f, u * u * u), stands * 0.8f), salt, broken: true);
        }
    }

    bool OnTheWay(Vector2 p)
    {
        foreach (var still in land.stills)
            if (still.kind == RiverStill.Kind.Spring && still.Out(p) < 3.5f) return true;
        return false;
    }

    void Round()
    {
        foreach (var still in land.stills)
        {
            if (still.kind == RiverStill.Kind.Lake) continue;
            int many = still.kind == RiverStill.Kind.Spring ? 60 : 36;
            for (int n = 0; n < many; n++)
            {
                float turn = (n + U(n, still.seed, 26)) / many;
                var way = new Vector2(RiverNoise.Wave(turn + 0.25f), RiverNoise.Wave(turn)).normalized;
                float out_ = 0.93f + 0.22f * U(n, still.seed, 27), u = U(n, still.seed, 28);
                Put(still.at + new Vector2(way.x * still.half.x, way.y * still.half.y) * out_, Mathf.Lerp(0.3f, still.kind == RiverStill.Kind.Spring ? 1.1f : 1.3f, u * u * u), 990000 + still.seed * 101 + n);
            }
        }
    }

    public float Over(Vector2 p)
    {
        float most = -1000f;
        foreach (var s in stones)
        {
            float x = p.x - s.at.x, z = p.y - s.at.z, r = Mathf.Max(s.size.x, s.size.z) * 0.5f, d = (x * x + z * z) / (r * r);
            if (d < 1f) most = Mathf.Max(most, s.at.y + s.size.y * 0.5f * Mathf.Sqrt(1f - d));
        }
        return most;
    }
}
