using System;
using System.Collections.Generic;
using UnityEngine;

// The stones of an earthwork (WorkedGround): the courses of its retaining walls with their coping (WallStones), and the flights of steps let into them with their cheeks (FlightStones).
public sealed partial class WorkedGround
{
    public static List<TestStone> WallStones(GroundWorks works, Func<float, float, float> height, IReadOnlyList<(int wall, float from, float to)> flights = null)
    {
        var stones = new List<TestStone>();
        int salt = 0;
        foreach (var wall in works.walls)
        {
            salt++;
            float length = wall.Length;
            if (length < 0.3f) continue;
            var dir = (wall.to - wall.from) / length;
            float yaw = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
            float lowest = float.MaxValue;
            for (float s = 0f; s <= length; s += 0.5f) lowest = Mathf.Min(lowest, Foot(wall, height, s));
            float y = lowest;
            int row = 0;
            while (y < wall.top - CopingHigh)
            {
                WallRow(height, flights, stones, salt, wall, length, dir, yaw, y, row);
                y += Mathf.Lerp(CourseLow, CourseHigh, 0.5f + 0.5f * TestGround.Hash(row, salt, 3141)) * 0.92f;
                row++;
            }
            WallCoping(height, flights, stones, salt, wall, length, dir, yaw);
        }
        return stones;
    }

    static void WallRow(Func<float, float, float> height, IReadOnlyList<(int wall, float from, float to)> flights, List<TestStone> stones, int salt, RetainingWall wall, float length, Vector2 dir, float yaw, float y, int row)
    {
        float s = -StoneLong * (0.5f + 0.5f * TestGround.Hash(row, salt, 3113));
        int k = 0;
        while (s < length)
        {
            int id = row * 131 + k;
            float u = 0.5f + 0.5f * TestGround.Hash(id, salt, 3115);
            float size = Mathf.Lerp(StoneShort, StoneLong, u * u);
            float course = Mathf.Lerp(CourseLow, CourseHigh, 0.5f + 0.5f * TestGround.Hash(id, salt, 3111)) * (0.75f + 0.35f * u);
            float at = s + size * 0.5f;
            float wander = 0.05f * TestGround.Noise(at / 1.7f, row, 3131 + salt);
            float mid = y + course * 0.5f + wander;
            float foot = Foot(wall, height, Mathf.Clamp(at, 0f, length));
            float over = mid + course * 0.5f - (wall.top - CopingHigh);
            if (over > 0f)
            {
                course -= over;
                mid -= over * 0.5f;
            }
            float laidAt = at, laidSize = size;
            if (course > 0.06f && at > -0.2f && at < length + 0.2f && mid + course * 0.5f > foot - FootUnder && Beside(flights, salt - 1, ref laidAt, ref laidSize))
            {
                float tone = 0.5f + 0.5f * TestGround.Hash(id, salt, 3117);
                bool through = TestGround.Hash(id, salt, 3133) > 0.82f;
                float depth = through ? 0.95f : 0.45f + 0.2f * tone;
                float low = Mathf.Clamp01((mid - foot) / StainHigh);
                bool footCourse = mid - course * 0.5f < foot + 0.05f;
                float face = GroundWorks.WallThick - GroundWorks.WallBatter * Mathf.Max(0f, mid - foot) + (through ? 0.05f : 0.015f * TestGround.Hash(id, salt, 3135)) + (footCourse ? FootProud : 0f);
                if (footCourse) depth += FootProud;
                tone *= Mathf.Lerp(StainDark, 1f, low);
                var p = wall.from + dir * laidAt + wall.outward * (face - depth * 0.5f);
                float turn = yaw + (laidSize < size ? 0f : 3f * TestGround.Hash(id, salt, 3119));
                int shape = TestGroundScatter.Shapes + (int)((0.5f + 0.5f * TestGround.Hash(id, salt, 3121)) * TestGroundScatter.Slabs) % TestGroundScatter.Slabs;
                stones.Add(Slab(p, mid, laidSize * 0.98f, course, depth, turn, tone, shape));
                if (laidSize >= size && !Climbed(flights, salt - 1, s + size) && TestGround.Hash(id, salt, 3137) > 0.35f)
                {
                    float pin = 0.09f + 0.06f * tone;
                    var q = wall.from + dir * (s + size) + wall.outward * (face - 0.12f);
                    stones.Add(Slab(q, mid + course * (0.25f * TestGround.Hash(id, salt, 3139)), pin * 1.6f, pin, 0.22f, turn + 20f, 1f - tone, shape));
                }
            }
            s += size;
            k++;
        }
    }

    static void WallCoping(Func<float, float, float> height, IReadOnlyList<(int wall, float from, float to)> flights, List<TestStone> stones, int salt, RetainingWall wall, float length, Vector2 dir, float yaw)
    {
        var cope = new TestGroundScatter();
        int piece = 0;
        foreach (var (from, to) in Uncut(Standing(wall, height, length), flights, salt - 1))
        {
            float start = from;
            FieldWalls.Cope(cope, at => wall.from + dir * (start + at) + wall.outward * (GroundWorks.WallThick - GroundWorks.WallBatter * Mathf.Max(0f, wall.top - Foot(wall, height, Mathf.Clamp(start + at, 0f, length))) - 0.3f), dir, to - from, yaw, wall.top - CopingHigh + 0.05f, _ => 0f, salt * 7 + 1 + piece++ * 3);
        }
        stones.AddRange(cope.stones);
    }

    public const float FlightClear = 0.35f, FlightLeast = 0.6f, FlightSlantMost = 0.6f, Rise = 0.18f, Tread = 0.3f, OneStepMost = 0.45f, PastTheFace = 0.3f, TrimLeast = 0.12f, CheekThick = 0.34f, CheekOver = 0.14f, WearMost = 0.03f, FlightApartLeast = 0.8f, TreadThick = 0.07f, Nosing = 0.04f;
    public const int CheeksFrom = 4;

    static bool Beside(IReadOnlyList<(int wall, float from, float to)> flights, int wall, ref float at, ref float size)
    {
        if (flights == null) return true;
        foreach (var f in flights)
        {
            if (f.wall != wall) continue;
            float lo = at - size * 0.5f, hi = at + size * 0.5f;
            if (hi <= f.from || lo >= f.to) continue;
            float left = f.from - lo, right = hi - f.to;
            if (Mathf.Max(left, right) < TrimLeast) return false;
            if (left >= right) hi = f.from;
            else lo = f.to;
            at = (lo + hi) * 0.5f;
            size = hi - lo;
        }
        return true;
    }

    static bool Climbed(IReadOnlyList<(int wall, float from, float to)> flights, int wall, float along)
    {
        if (flights == null) return false;
        foreach (var f in flights) if (f.wall == wall && along > f.from - 0.1f && along < f.to + 0.1f) return true;
        return false;
    }

    static IEnumerable<(float from, float to)> Uncut(IEnumerable<(float from, float to)> runs, IReadOnlyList<(int wall, float from, float to)> flights, int wall)
    {
        foreach (var (from, to) in runs)
        {
            var cuts = new List<(float from, float to)>();
            if (flights != null) foreach (var f in flights) if (f.wall == wall && f.to > from && f.from < to) cuts.Add((f.from, f.to));
            cuts.Sort((x, y) => x.from.CompareTo(y.from));
            float at = from;
            foreach (var (lo, hi) in cuts)
            {
                if (lo - at >= CopeLeast) yield return (at, lo);
                at = Mathf.Max(at, hi);
            }
            if (to - at >= CopeLeast) yield return (at, to);
        }
    }

    public static List<TestStone> FlightStones(GroundWorks works, Func<float, float, float> height, IReadOnlyList<(int wall, float from, float to)> flights)
    {
        var stones = new List<TestStone>();
        foreach (var (w, from, to) in flights)
        {
            var wall = works.walls[w];
            var dir = (wall.to - wall.from).normalized;
            float yaw = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;
            float outYaw = Mathf.Atan2(-wall.outward.y, wall.outward.x) * Mathf.Rad2Deg;
            float mid = (from + to) * 0.5f;
            float wide = to - from;
            float foot = Foot(wall, height, mid);
            float drop = wall.top - foot;
            if (drop <= 0.05f) continue;
            int n = StepsDown(drop) + 1;
            float rise = drop / n;
            float start = GroundWorks.WallBack - 0.05f;
            float face = GroundWorks.WallThick + PastTheFace;
            float tread = Mathf.Max(Tread, (face - start) / (n - 1));
            float end = start + (n - 1) * tread;
            for (int k = 1; k < n; k++)
            {
                float top = wall.top - k * rise;
                float d = start + (k - 0.5f) * tread;
                var centre = wall.from + dir * mid + wall.outward * d;
                float under = Mathf.Min(foot, height(centre.x, centre.y)) - FootUnder;
                int pieces = wide > 1.6f ? 3 : wide > 0.9f ? 2 : 1;
                float cut = 0f;
                for (int q = 0; q < pieces; q++)
                {
                    float share = q == pieces - 1 ? 1f - cut : (1f - cut) / (pieces - q) * (0.75f + 0.5f * (0.5f + 0.5f * TestGround.Hash(k * 7 + q, w, 3175)));
                    float a = -0.5f + cut, b = a + share;
                    cut += share;
                    float u = (a + b) * 0.5f;
                    float wear = WearMost * Mathf.Clamp01(1f - Mathf.Abs(u) * 2.2f) * (k == 1 ? 1.2f : 1f);
                    float tone = Mathf.Clamp01(0.55f + 0.25f * TestGround.Hash(k * 7 + q, w, 3171) + 0.25f * (1f - Mathf.Abs(u) * 2f) - (k == n - 1 ? 0.1f : 0f));
                    var p = centre + dir * (u * wide);
                    float t = top - wear;
                    int shape = TestGroundScatter.Shapes + (int)((0.5f + 0.5f * TestGround.Hash(k * 7 + q, w, 3177)) * TestGroundScatter.Slabs) % TestGroundScatter.Slabs;
                    float turn = yaw + 1.2f * TestGround.Hash(k * 7 + q, w, 3173);
                    float length = wide * (b - a) * 0.985f;
                    stones.Add(Slab(p, (t - TreadThick + under) * 0.5f, length, t - TreadThick - under, tread, turn, tone * 0.8f, shape));
                    var nose = p + wall.outward * (Nosing * 0.5f);
                    stones.Add(new TestStone(new Vector3(nose.x, t - TreadThick * 0.5f + TreadThick * 0.35f, nose.y), length, TreadThick / length, turn, tone, shape, tread + Nosing, 0f, true, false, true));
                }
            }
            if (n <= CheeksFrom) continue;
            for (int side = 0; side < 2; side++)
            {
                float along = side == 0 ? from - CheekThick * 0.5f : to + CheekThick * 0.5f;
                float under = foot - FootUnder;
                float y = under;
                int row = 0;
                while (true)
                {
                    float course = Mathf.Lerp(CourseLow, CourseHigh, 0.5f + 0.5f * TestGround.Hash(row, w * 2 + side, 3181));
                    float upper = y + course;
                    if (upper > wall.top + CheekOver - 0.02f) break;
                    float inner = GroundWorks.WallThick - GroundWorks.WallBatter * Mathf.Max(0f, upper - foot) - 0.1f;
                    float outer = Mathf.Min(end, start + (wall.top + CheekOver - upper) / rise * tread);
                    float s = inner;
                    int k = 0;
                    while (s < outer - 0.08f)
                    {
                        float u = 0.5f + 0.5f * TestGround.Hash(row * 53 + k, w * 2 + side, 3183);
                        float size = Mathf.Min(Mathf.Lerp(0.3f, 0.7f, u), outer - s);
                        if (outer - s - size < 0.15f) size = outer - s;
                        var p = wall.from + dir * along + wall.outward * (s + size * 0.5f);
                        if (upper > height(p.x, p.y) - FootUnder)
                        {
                            float tone = 0.45f + 0.4f * TestGround.Hash(row * 53 + k, w * 2 + side, 3185);
                            tone *= Mathf.Lerp(StainDark, 1f, Mathf.Clamp01((y + course * 0.5f - foot) / StainHigh));
                            int shape = TestGroundScatter.Shapes + (int)(u * TestGroundScatter.Slabs) % TestGroundScatter.Slabs;
                            stones.Add(Slab(p, y + course * 0.5f, size * 0.98f, course, CheekDepth(row, w, side), outYaw + 2f * TestGround.Hash(row * 53 + k, w * 2 + side, 3187), tone, shape));
                        }
                        s += size;
                        k++;
                    }
                    y += course * 0.92f;
                    row++;
                }
            }
        }
        return stones;
    }

    public static int StepsDown(float drop) => drop <= OneStepMost ? 1 : Mathf.Max(1, Mathf.CeilToInt(drop / Rise) - 1);

    static float CheekDepth(int row, int w, int side) => CheekThick * (0.92f + 0.12f * TestGround.Hash(row, w * 2 + side, 3189));

    public const float CopeOn = 0.3f, CopeStep = 0.1f, CopeLeast = 0.4f;

    public static List<(float from, float to)> Standing(RetainingWall wall, Func<float, float, float> height, float length)
    {
        var runs = new List<(float from, float to)>();
        float start = -1f;
        for (float s = 0f; s <= length + 1e-4f; s += CopeStep)
        {
            bool stands = wall.top - Foot(wall, height, Mathf.Min(s, length)) > CopeOn;
            if (stands && start < 0f) start = s;
            if (!stands && start >= 0f)
            {
                if (s - start >= CopeLeast) runs.Add((start, s));
                start = -1f;
            }
        }
        if (start >= 0f && length - start >= CopeLeast) runs.Add((start, length));
        return runs;
    }

    static TestStone Slab(Vector2 p, float mid, float length, float high, float deep, float turn, float tone, int shape) =>
        new(new Vector3(p.x, mid + high * 0.35f, p.y), length, high / length, turn, tone, shape, deep, 0f, true);

    static float Foot(RetainingWall wall, Func<float, float, float> height, float along)
    {
        var dir = (wall.to - wall.from).normalized;
        var p = wall.from + dir * along + wall.outward * (GroundWorks.WallThick + 0.3f);
        int i = Mathf.Clamp(Mathf.RoundToInt(along / GroundWorks.EdgeStep), 0, wall.before.Length - 1);
        return Mathf.Min(height(p.x, p.y), wall.before[i]);
    }
}
