// The family laid by rules from the seed (#1759). The place says which kind leads: broken under cliffs and on brows, worn at the shore and along streams, weathered on old slopes and in grass, slabs on ledges; its neighbour stands among it here and there, a few in a hundred to one in four, never more, and a slab lies on its flat side. A group is a chief, others pushed into its sides, small ones gathered below and beside; how likely one stands and how big it is comes of the ground: big at the foot of steep ground, an outcrop on a brow, few on a meadow, half drowned on a beach. The long side lies along the slope, any side is up, a third to two thirds of the stone is under the ground, counted on 320 points inside it. Within 30 m no two show the same side at the same turn. A cliff is the same rock laid on steep ground from the biggest down, each only where no other covers yet.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public struct LaidRock
{
    public Vector3 at;
    public Quaternion turn;
    public float size, hidden;
    public int which;
    public bool mirrored, cliff;

    public int besideOne, besideTwo, besideThree;

    public Vector3 Into(Vector3 p)
    {
        var q = Quaternion.Inverse(turn) * (p - at) / size;
        return mirrored ? new Vector3(-q.x, q.y, q.z) : q;
    }

    public Vector3 Of(Vector3 p) => at + turn * new Vector3(mirrored ? -p.x : p.x, p.y, p.z) * size;
}

public sealed class OneRockLaid
{
    public const float Alike = 30f, Apart = 36f, Least = 0.3f, Most = 8f, HidLeast = 1f / 3f, HidMost = 2f / 3f, Cell = 8f, Joins = 0.4f;
    const int Tries = 60, Points = 320, Square = 15;

    public const int Broken = 0, Worn = 1, Weathered = 2, Slab = 3;

    public readonly struct Mix
    {
        public readonly int lead, among;

        public Mix(int lead, int among)
        {
            this.lead = lead;
            this.among = among;
        }
    }

    public static readonly Mix Brow = new(Broken, Slab), Foot = new(Broken, Weathered), Shore = new(Worn, Weathered), Slope = new(Weathered, Broken), Meadow = new(Weathered, Worn), Ledge = new(Slab, Broken);

    public readonly List<LaidRock> rocks = new();
    public Func<Vector2, float> stream = _ => 1e9f;
    public int refused;
    readonly OneRock[] of;
    readonly Func<Vector2, float> ground;
    readonly Func<Vector2, bool> free;
    readonly int seed;
    readonly Dictionary<(int, int), List<int>> near = new();
    int asked;

    public OneRockLaid(OneRock[] of, int seed, Func<Vector2, float> ground, Func<Vector2, bool> free)
    {
        this.of = of;
        this.seed = seed;
        this.ground = ground;
        this.free = free;
    }

    float U(int salt) => Seeded.Unit(seed, 17590 + salt, asked);

    static (int, int) Key(Vector3 p) => (Mathf.FloorToInt(p.x / Square), Mathf.FloorToInt(p.z / Square));

    IEnumerable<LaidRock> Near(Vector3 p, float reach)
    {
        var (i, j) = Key(p);
        int span = Mathf.CeilToInt(reach / Square);
        for (int b = -span; b <= span; b++)
            for (int a = -span; a <= span; a++)
                if (near.TryGetValue((i + a, j + b), out var list))
                    foreach (int k in list) if ((rocks[k].at - p).sqrMagnitude < reach * reach) yield return rocks[k];
    }

    public static bool Same(in LaidRock a, in LaidRock b) => a.which == b.which && a.mirrored == b.mirrored && Turned(a.turn, b.turn) < Apart;

    public static float Turned(Quaternion a, Quaternion b) => 2f * Mathf.Acos(Mathf.Min(1f, Mathf.Abs(a.x * b.x + a.y * b.y + a.z * b.z + a.w * b.w))) * Mathf.Rad2Deg;

    Vector2 Rise(Vector2 p, float d) => new Vector2(ground(p + new Vector2(d, 0f)) - ground(p - new Vector2(d, 0f)), ground(p + new Vector2(0f, d)) - ground(p - new Vector2(0f, d))) / (2f * d);

    public bool Lay(Vector2 p, float size, float hid, float loose, in Mix mix, bool cliff = false)
    {
        size = Mathf.Clamp(size, Least, Most);
        hid = Mathf.Clamp(hid, HidLeast + 0.01f, HidMost - 0.01f);
        var up = Rise(p, Mathf.Clamp(size * 0.8f, 1f, 6f));
        float steep = up.magnitude;
        var normal = new Vector3(-up.x, 1f, -up.y).normalized;
        var along = steep > 0.08f ? new Vector2(-up.y, up.x) / steep : new Vector2(1f, 0f);
        float heading = Mathf.Atan2(-along.y, along.x) * Mathf.Rad2Deg, held = cliff ? 1f : Mathf.Clamp01(steep * 2.2f) * (1f - loose);
        var lean = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, normal, cliff ? 0.1f : 0.65f).normalized);
        var rock = new LaidRock { size = size, cliff = cliff };
        var others = Near(new Vector3(p.x, ground(p), p.y), Alike + 1f).ToArray();
        float some = Mathf.Lerp(0.03f, 0.25f, Shaping.Between(-0.4f, 0.5f, RockNoise.At(p.x / 40f, p.y / 40f, seed + 79)));
        for (int t = 0; t < Tries; t++)
        {
            asked++;
            float wild = t > Tries / 2 ? 1f : 1f - held, yaw = heading + (U(1) < 0.5f ? 180f : 0f) + (U(2) - 0.5f) * Mathf.Lerp(cliff ? 34f : 50f, 360f, wild), pitch = (U(3) + U(4) - 1f) * Mathf.Lerp(28f, 75f, wild * loose);
            rock.which = of.Length == 1 ? 0 : U(7) < some ? mix.among : mix.lead;
            bool flat = rock.which == Slab;
            float roll = flat ? (U(5) < 0.5f ? 180f : 0f) + (U(8) + U(9) - 1f) * 20f : U(5) * 360f;
            if (flat) pitch *= 0.45f;
            rock.turn = lean * Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(0f, 0f, pitch) * Quaternion.Euler(roll, 0f, 0f);
            rock.mirrored = U(6) < 0.5f;
            bool twin = false;
            foreach (var o in others) if (Same(o, rock)) { twin = true; break; }
            if (twin) continue;
            Sink(ref rock, p, hid);
            var key = Key(rock.at);
            if (!near.TryGetValue(key, out var list)) near[key] = list = new List<int>();
            list.Add(rocks.Count);
            rocks.Add(rock);
            return true;
        }
        refused++;
        return false;
    }

    void Sink(ref LaidRock r, Vector2 p, float hid)
    {
        var within = of[r.which].within;
        var need = new float[Points];
        r.at = new Vector3(p.x, 0f, p.y);
        for (int k = 0; k < Points; k++)
        {
            var q = r.Of(within[k * within.Length / Points]);
            need[k] = ground(new Vector2(q.x, q.z)) - q.y;
        }
        Array.Sort(need);
        int under = Mathf.RoundToInt(hid * Points);
        r.at.y = (need[Points - under - 1] + need[Points - under]) * 0.5f;
        r.hidden = under / (float)Points;
    }

    bool Covered(Vector3 p, float share)
    {
        foreach (var o in Near(p, 12f))
        {
            float reach = o.size * share;
            if ((o.at - p).sqrMagnitude > (o.size * 2.4f) * (o.size * 2.4f)) continue;
            var within = of[o.which].within;
            for (int k = 0; k < within.Length; k += 8) if ((o.Of(within[k]) - p).sqrMagnitude < reach * reach) return true;
        }
        return false;
    }

    public void Group(Vector2 p, float chief, int beside, int small, float hid, in Mix mix, float spread = 1f)
    {
        if (!Lay(p, chief, hid, 0.35f, mix)) return;
        var up = Rise(p, 3f);
        float steep = up.magnitude;
        var down = steep > 0.05f ? -up / steep : Way(U(11) * 360f);
        var side = new Vector2(-down.y, down.x);
        for (int k = 0; k < beside; k++)
        {
            asked++;
            float s = U(12) < 0.5f ? -1f : 1f, own = chief * Mathf.Lerp(0.38f, 0.78f, U(13));
            var at = p + (side * (s * Mathf.Lerp(0.55f, 1.15f, U(14))) + down * Mathf.Lerp(-0.35f, 0.75f, U(15))) * ((chief + own) * 0.95f * spread);
            if (free(at)) Lay(at, own, Mathf.Lerp(0.38f, 0.62f, U(16)), 0.5f, mix);
        }
        for (int k = 0; k < small; k++)
        {
            asked++;
            float away = chief * Mathf.Lerp(1.1f, 3.4f, U(17) * U(18)) + 0.6f, own = Mathf.Lerp(0.3f, Mathf.Clamp(chief * 0.34f, 0.34f, 1.1f), U(19) * U(20));
            var at = p + (down * Mathf.Lerp(-0.25f, 1f, U(21)) + side * ((U(22) - 0.5f) * 1.9f)) * away;
            if (free(at)) Lay(at, own, Mathf.Lerp(0.35f, 0.52f, U(23)), 1f, mix);
        }
    }

    bool Summit(ref Vector2 p, float h)
    {
        var top = p;
        for (int turn = 0; turn < 12; turn++)
        {
            var best = top;
            for (int k = 0; k < 8; k++) if (ground(top + Way(45f * k) * 2f) is var a && a > ground(best) + 0.01f) best = top + Way(45f * k) * 2f;
            if (best == top) break;
            top = best;
        }
        if ((top - p).magnitude > Cell * 0.75f || !free(top)) return false;
        float high = ground(top);
        for (int k = 0; k < 16; k++) if (ground(top + Way(22.5f * k) * 9f) > high - 0.35f || ground(top + Way(22.5f * k) * 24f) > high - 0.6f) return false;
        foreach (var _ in Near(new Vector3(top.x, high, top.y), 9f)) return false;
        p = top;
        return true;
    }

    static Vector2 Way(float a) => new(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));

    public void Island(Vector2 lo, Vector2 hi, float much = 1f)
    {
        for (float z = lo.y; z < hi.y; z += Cell)
            for (float x = lo.x; x < hi.x; x += Cell)
            {
                asked = (Mathf.RoundToInt(x) * 73856 ^ Mathf.RoundToInt(z) * 19349) & 0xffffff;
                var p = new Vector2(x + U(31) * Cell, z + U(32) * Cell);
                float h = ground(p);
                if (h < -0.5f || !free(p)) continue;
                float steep = Rise(p, 2f).magnitude, above = 0f, low = 0f, round = 0f, u = U(33), big = U(34);
                for (int k = 0; k < 8; k++)
                {
                    var way = Way(45f * k);
                    float a = ground(p + way * 14f), b = ground(p + way * 30f);
                    above = Mathf.Max(above, Mathf.Max((a - h) / 14f, (b - h) / 30f));
                    round += (a - h) / 8f;
                    low = Mathf.Max(low, (h - a) / 14f);
                }
                if (h < 2.2f)
                {
                    float rocky = Shaping.Between(0.05f, 0.5f, RockNoise.At(x / 45f, z / 45f, 77));
                    if (u < (0.03f + 0.4f * rocky) * much) Group(p, Mathf.Lerp(0.35f, 2.1f, big * big), (int)(U(35) * 3f), 1 + (int)(U(36) * 4f), Mathf.Lerp(0.45f, 0.64f, U(37)), Shore);
                    continue;
                }
                if (h > 6f && Summit(ref p, h))
                {
                    asked = (Mathf.RoundToInt(p.x) * 73856 ^ Mathf.RoundToInt(p.y) * 19349) & 0xffffff;
                    Group(p, Mathf.Lerp(2.2f, 3.8f, U(34)), 3 + (int)(U(35) * 3f), 2 + (int)(U(36) * 5f), 0.36f, Brow, 0.8f);
                    continue;
                }
                float brow = Shaping.Between(-1.2f, -3.2f, round) * Shaping.Between(0.9f, 0.3f, steep), foot = Shaping.Between(0.55f, 1.2f, above), slope = Shaping.Between(0.22f, 0.5f, steep) * Shaping.Between(1.6f, 1f, steep), some = 0.55f + 0.9f * Shaping.Between(-0.35f, 0.4f, RockNoise.At(x / 34f, z / 34f, 78));
                bool wet = stream(p) < 9f, ledge = steep < 0.5f && low > 0.55f && above > 0.55f;
                var here = wet || h < 4f ? Shore : ledge ? Ledge : foot > 0.5f ? Foot : steep > 0.28f ? Slope : Meadow;
                if (u < brow * 0.5f * much) Group(p, Mathf.Lerp(1.2f, 3.6f, big), 2 + (int)(U(35) * 4f), 2 + (int)(U(36) * 4f), 0.37f, Brow, 0.85f);
                else if (u < Mathf.Max(foot * 0.6f, slope * 0.42f) * some * much) Group(p, Mathf.Lerp(0.4f, Mathf.Lerp(1.3f, 3.4f, foot), big * big), (int)(U(35) * 3.4f), 1 + (int)(U(36) * 5f), Mathf.Lerp(0.4f, 0.55f, U(37)), here);
                else if (u > 1f - 0.018f * much) Group(p, Mathf.Lerp(0.35f, 1.6f, big * big), (int)(U(35) * 2.5f), (int)(U(36) * 4f), Mathf.Lerp(0.45f, 0.62f, U(37)), here);
            }
    }

    public void Cliff(Vector2 lo, Vector2 hi, Func<Vector2, bool> inside)
    {
        var courses = new (float size, int tries, float share)[] { (5.2f, 260, 0.6f), (3.3f, 700, 0.46f), (1.9f, 1800, 0.42f), (1.1f, 4000, 0.4f), (0.6f, 5000, 0.4f) };
        foreach (var (size, tries, share) in courses)
        {
            var spots = new List<(Vector2 p, float h)>();
            for (int k = 0; k < tries; k++)
            {
                asked = 4000000 + (int)(size * 100000f) + k;
                var p = new Vector2(Mathf.Lerp(lo.x, hi.x, U(41)), Mathf.Lerp(lo.y, hi.y, U(42)));
                if (inside(p) && Rise(p, 2f).magnitude > (size > 1.5f ? 0.85f : 0.7f)) spots.Add((p, ground(p)));
            }
            foreach (var (p, h) in spots.OrderBy(s => Mathf.Floor(s.h / 4f)))
            {
                asked = 5000000 + (int)(size * 100000f) + Mathf.RoundToInt(p.x * 31f) + Mathf.RoundToInt(p.y * 77f);
                if (Covered(new Vector3(p.x, h, p.y), share)) continue;
                Lay(p, size * Mathf.Lerp(0.78f, 1.25f, U(43)), Mathf.Lerp(0.45f, 0.62f, U(44)), 0.15f, Brow, true);
            }
        }
    }

    public void Joined()
    {
        var made = new LaidRock[rocks.Count];
        System.Threading.Tasks.Parallel.For(0, rocks.Count, k =>
        {
            var r = rocks[k];
            var points = of[r.which].forms[2].at;
            var found = new List<(float off, int who)>();
            var (i, j) = Key(r.at);
            for (int b = -2; b <= 2; b++)
                for (int a = -2; a <= 2; a++)
                    if (near.TryGetValue((i + a, j + b), out var list))
                        foreach (int o in list)
                        {
                            var other = rocks[o];
                            if (o == k || (other.at - r.at).magnitude > of[r.which].round * r.size + of[other.which].round * other.size + Joins) continue;
                            float least = float.MaxValue;
                            foreach (var p in points) least = Mathf.Min(least, of[other.which].off.Of(other.Into(r.Of(p))) * other.size);
                            if (least < Joins) found.Add((least, o));
                        }
            found.Sort();
            int Who(int n) => n < found.Count ? found[n].who : -1;
            (r.besideOne, r.besideTwo, r.besideThree) = (Who(0), Who(1), Who(2));
            made[k] = r;
        });
        rocks.Clear();
        rocks.AddRange(made);
    }
}
