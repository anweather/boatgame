// The Evening Door's big shapes, before a single block is cut (#1660): the study's own island (#1625) with its walls in giant steps, clefts that part the ring into towers, towers that stand higher or lower than their neighbours, one great gully in the north west with its fan of stone, and sea stacks in the line of the old ring. The arch's opening, the way up, the landing, the village's ground and the water keep what the study gave them. Also says where rock is broken at all (Rocky) and where nothing may fall or lie (Kept).
using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class DoorBig
{
    public const float Half = 640f, Cell = 2f;
    public const int Side = 641;

    public static readonly Vector2 GullyFrom = new(-404f, 232f), GullyTo = new(-196f, 146f);
    public static readonly Vector3 FanTop = new(-352f, 74f, 211f);
    public const float FanSteep = 0.66f;

    public static readonly (Vector2 at, float high, float round)[] Stacks =
    {
        (new(-470f, 176f), 104f, 17f), (new(-512f, 232f), 58f, 11f), (new(-444f, 262f), 41f, 12f), (new(-458f, -236f), 128f, 19f), (new(-496f, -292f), 66f, 12f), (new(-426f, -312f), 47f, 14f), (new(-436f, 96f), 49f, 14f), (new(-424f, -176f), 52f, 14f),
    };

    public readonly DoorIsland land;
    public readonly float[] was, now, rocky, kept;
    readonly float[] shaped;
    static readonly float[] cleft = Clefts();

    static float[] Clefts()
    {
        var at = new System.Collections.Generic.List<float>();
        for (float a = -180f + 6f; a < 176f; a += 9.5f + 9f * Shaping.Unit(at.Count, 3, 1660)) at.Add(a);
        return at.ToArray();
    }

    public DoorBig()
    {
        land = (DoorIsland)SongIsland.Of("door").Made();
        was = new float[Side * Side];
        now = new float[Side * Side];
        rocky = new float[Side * Side];
        kept = new float[Side * Side];
        shaped = new float[Side * Side];
        Parallel.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++)
            {
                var p = At(i, j);
                was[j * Side + i] = Arch(p) ? land.Whole(p) : land.Surface(p);
                kept[j * Side + i] = Keeps(p);
                shaped[j * Side + i] = Shapes(p);
            }
        });
        var rim = Highest(was, 30);
        var sheer = Sheer();
        Parallel.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++) now[j * Side + i] = Shaped(At(i, j), was[j * Side + i], rim[j * Side + i], shaped[j * Side + i], sheer[j * Side + i]);
        });
        Blunt();
        InFlows(sheer);
        for (int k = 0; k < now.Length; k++) now[k] = DoorFallCarved.Shaped(At(k % Side, k / Side), now[k]);
        Blunt();
        Rocks();
    }

    const int HornReach = 5;
    const float HornFrom = 70f, HornLeft = 3f, ClearOfWays = 14f;

    void Blunt()
    {
        var turned = Array.ConvertAll(now, h => 1000f - h);
        var opened = Highest(Array.ConvertAll(Highest(turned, HornReach), h => 1000f - h), HornReach);
        for (int k = 0; k < now.Length; k++)
        {
            var p = At(k % Side, k / Side);
            if (opened[k] > HornFrom && !Arch(p) && !ByAStack(p)) now[k] = Mathf.Min(now[k], opened[k] + HornLeft + 3f * Mathf.Max(0f, ClearOfWays - kept[k]));
        }
    }

    const float RiserWide = 3f, GrassSteep = 0.62f, LeastStep = 16f;
    const float GullyDeep = 1.7f;
    const int LeastFlow = 90;

    public static Vector3 InFlow(Vector2 p, float y) => new(p.x, y, p.y - RockColumns.North);

    public static float FlowTop(int flow, Vector2 p) => LavaFlows.TopOf(flow, p.x, p.y - RockColumns.North);

    public static float SoftAtTheSea(Vector2 p) => Mathf.Clamp01(1.5f - Mathf.Abs(FlowTop(0, p) - 0.6f) / 4f);

    static float LedgeWide(int flow, Vector2 p)
    {
        float own = 0.5f + 0.5f * Shaping.Noise(p.x / 71f + 3.1f * flow, p.y / 71f - 1.7f * flow, 1740), ribs = Shaping.Noise(p.x / 19f, p.y / 19f, 1741) + 0.5f * Shaping.Noise(p.x / 9f, p.y / 9f, 1742 + flow);
        float turn = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg, gully = Mathf.Abs(Shaping.Noise(turn / 6.5f + 1.3f * Shaping.Noise(p.x / 60f, p.y / 60f, 1746), 0.5f, 1745));
        ribs += GullyDeep * Mathf.Clamp01(1f - gully / 0.13f);
        return (ByAStack(p) ? 0.35f : 1f) * Mathf.Max(0.8f, 3f + 12f * own * own + 3.2f * ribs);
    }

    void InFlows(float[] sheer)
    {
        var over = new float[now.Length];
        var inside = new float[now.Length];
        var made = new float[now.Length];
        for (int k = 0; k < now.Length; k++)
        {
            var p = At(k % Side, k / Side);
            made[k] = Mathf.Min(now[k], 6f);
            inside[k] = 99f;
        }
        for (int flow = 1; flow < LavaFlows.Count; flow++)
        {
            Parallel.For(1, Side - 1, j =>
            {
                for (int i = 1; i < Side - 1; i++)
                {
                    int k = j * Side + i;
                    var p = At(i, j);
                    float top = FlowTop(flow, p), from = FlowTop(flow - 1, p), u = now[k + 1] - now[k - 1], v = now[k + Side] - now[k - Side];
                    float line = Mathf.Max(3.5f, from + (flow == 1 ? 0f : 0.42f * (top - from))), past = (now[k] - line) / Mathf.Max(0.8f, Mathf.Sqrt(u * u + v * v) / (4f * Cell) * 2f);
                    over[k] = Mathf.Min(Mathf.Clamp(past, -20f, 20f), inside[k] - (flow == 1 ? 0f : LedgeWide(flow, p)));
                }
            });
            var on = Array.ConvertAll(over, o => o > 0f ? 1f : 0f);
            Parts(on, LeastFlow);
            var off = Run(on, 0f);
            var away = Run(on, 1f);
            int f0 = flow;
            Parallel.For(0, now.Length, k =>
            {
                var p = At(k % Side, k / Side);
                float edge = on[k] > 0.5f ? Mathf.Max(0f, over[k] < RiserWide ? over[k] : off[k]) : -away[k], top = FlowTop(f0, p), foot = made[k];
                if (on[k] > 0.5f) made[k] = Mathf.Lerp(foot, top, Mathf.Clamp01(edge / RiserWide + 0.15f));
                else if (inside[k] > 0f && f0 > 1) made[k] = foot + Mathf.Max(0f, (5.5f + 5f * Shaping.Noise(p.x / 21f, p.y / 21f, 1743 + f0) + edge) * GrassSteep);
                inside[k] = on[k] > 0.5f ? off[k] : -1f;
            });
        }
        for (int k = 0; k < now.Length; k++)
        {
            var p = At(k % Side, k / Side);
            float free = Mathf.Clamp01((shaped[k] - 2f) / LeastStep) * (ByAStack(p) ? 1f : sheer[k]) * Mathf.Clamp01((now[k] - 3f) / 5f);
            if (FanAt(p) is var fan && fan > now[k] - 1f) free = 0f;
            now[k] = Mathf.Lerp(now[k], made[k], free);
        }
    }

    public static Vector2 At(int i, int j) => new(i * Cell - Half, j * Cell - Half);

    public static bool Arch(Vector2 p) => DoorIsland.Opening(p, out _, out float aside) && Mathf.Abs(aside) < DoorIsland.StoneTo;

    float[] Sheer()
    {
        var steep = new float[was.Length];
        for (int j = 1; j < Side - 1; j++)
            for (int i = 1; i < Side - 1; i++)
            {
                int k = j * Side + i;
                float u = (was[k + 1] - was[k - 1]) / (2f * Cell), v = (was[k + Side] - was[k - Side]) / (2f * Cell);
                steep[k] = u * u + v * v > 1.7f * 1.7f && was[k] > 4f ? 1f : 0f;
            }
        var some = Grown(Grown(steep, 3, 1f), 3, 0f);
        Parts(some, 600);
        var off = Run(some, 1f);
        for (int k = 0; k < off.Length; k++) off[k] = Mathf.Clamp01(1f - (off[k] - 8f) / 14f);
        return off;
    }

    static float[] Highest(float[] h, int reach)
    {
        var a = new float[h.Length];
        var b = new float[h.Length];
        Parallel.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++)
            {
                float most = 0f;
                for (int k = Math.Max(0, i - reach); k <= Math.Min(Side - 1, i + reach); k++) most = Mathf.Max(most, h[j * Side + k]);
                a[j * Side + i] = most;
            }
        });
        Parallel.For(0, Side, j =>
        {
            for (int i = 0; i < Side; i++)
            {
                float most = 0f;
                for (int k = Math.Max(0, j - reach); k <= Math.Min(Side - 1, j + reach); k++) most = Mathf.Max(most, a[k * Side + i]);
                b[j * Side + i] = most;
            }
        });
        return b;
    }

    public float[] Rims() => Highest(now, 12);

    static float Line(Vector2[] line, Vector2 p)
    {
        float off = float.MaxValue;
        for (int k = 1; k < line.Length; k++) off = Mathf.Min(off, HomeWay.Segment(p, line[k - 1], line[k]));
        return off;
    }

    static float Shapes(Vector2 p)
    {
        float off = Line(EveningDoorIsle.WayUp, p) - 5f;
        off = Mathf.Min(off, Line(EveningDoorIsle.Stream, p) - 12f);
        off = Mathf.Min(off, (p - new Vector2(EveningDoorIsle.FallLip.x, EveningDoorIsle.FallLip.z)).magnitude - 16f);
        off = Mathf.Min(off, (p - new Vector2(EveningDoorIsle.FallFoot.x, EveningDoorIsle.FallFoot.z)).magnitude - 26f);
        return Mathf.Min(off, Homes(p));
    }

    static float Keeps(Vector2 p) => Mathf.Min(Mathf.Min(Line(EveningDoorIsle.WayUp, p) - 5f, Line(EveningDoorIsle.Stream, p) - 5f), Mathf.Min(DoorFallCarved.Kept(p), Homes(p)));

    static float Homes(Vector2 p)
    {
        float off = float.MaxValue;
        foreach (var flat in new[] { EveningDoorIsle.VillageFire, EveningDoorIsle.Growing, EveningDoorIsle.Shoreside, EveningDoorIsle.Camp }) off = Mathf.Min(off, (p - flat).magnitude - 75f);
        return off;
    }

    static float Off(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a, b));

    static float Shaped(Vector2 p, float h, float rim, float kept, float sheer)
    {
        float free = Mathf.Clamp01((kept - 2f) / 16f);
        float r = p.magnitude, turn = Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg;
        float door = Shaping.Between(74f, 128f, Mathf.Abs(p.y - DoorIsland.DoorNorth)), walls = Shaping.Between(60f, 130f, rim) * Shaping.Between(12f, 40f, h) * sheer;
        if (p.x > 0f) door = 1f;
        float wander = turn + 3.2f * Shaping.Noise(r / 46f, turn / 30f, 1662) + 1.1f * Shaping.Noise(p.x / 21f, p.y / 21f, 1663);
        float before = -999f, after = 999f;
        int tower = -1;
        for (int k = 0; k < cleft.Length; k++)
        {
            if (cleft[k] <= wander)
            {
                before = cleft[k];
                tower = k;
            }
            else
            {
                after = cleft[k];
                break;
            }
        }
        if (before < -900f) before = cleft[^1] - 360f;
        if (after > 900f) after = cleft[0] + 360f;
        float side = Mathf.Min(wander - before, after - wander) * Mathf.Deg2Rad * r;
        float own = Shaping.Unit(tower + 3, 9, 1664), nearest = wander - before < after - wander ? tower : tower + 1;
        float deep = 0.18f + 0.42f * Shaping.Unit((int)nearest + 5, 4, 1665), wide = 3.5f + 6.5f * Shaping.Unit((int)nearest + 5, 6, 1665);
        float high = h / Mathf.Max(rim, 1f);
        float crown = Shaping.Between(0.55f, 0.92f, high);
        float made = h;
        made += door * free * walls * crown * (54f * (own - 0.36f) + 10f * Shaping.Noise(p.x / 24f, p.y / 24f, 1666));
        float top = rim * (1f - deep), cut = Mathf.Clamp01(1f - (side - wide) / (wide * 0.9f + 4f));
        made = Mathf.Lerp(made, Mathf.Min(made, Mathf.Max(top, h * 0.6f)), cut * door * free * walls);
        made -= door * free * walls * (1f - crown) * Mathf.Clamp01(1f - side / 17f) * 24f;
        if (Arch(p) && Mathf.Abs(p.y - DoorIsland.DoorNorth) < 74f) made = Mathf.Lerp(made, h, 0.8f);
        var way = (GullyTo - GullyFrom).normalized;
        float along = Vector2.Dot(p - GullyFrom, way) / (GullyTo - GullyFrom).magnitude, off = Mathf.Abs(Vector2.Dot(p - GullyFrom, new Vector2(-way.y, way.x)) + 9f * Shaping.Noise(p.x / 37f, p.y / 37f, 1667));
        if (along > -0.4f && along < 1.3f)
        {
            float floor = Shaping.Along(new[] { new Vector2(-0.4f, -30f), new Vector2(0f, 8f), new Vector2(0.22f, 62f), new Vector2(0.5f, 122f), new Vector2(0.72f, 116f), new Vector2(0.95f, 34f), new Vector2(1.3f, -30f) }, along);
            float v = floor + Mathf.Max(0f, off - 7f) * (3.1f + 1.3f * Shaping.Noise(along * 9f, Mathf.Sign(off), 1668));
            made = Mathf.Min(made, Mathf.Max(v, Mathf.Min(h, -1f)));
        }
        made = Mathf.Max(made, FanAt(p));
        foreach (var (at, tall, round) in Stacks)
        {
            float d = (p - at).magnitude * (1f + 0.2f * Shaping.Noise(p.x / 13f, p.y / 13f, 1671) + 0.16f * Shaping.Noise(p.x / 6f, p.y / 6f, 1672));
            if (d > round * 2.2f) continue;
            float leans = Vector2.Dot(p - at, at.normalized) / round;
            made = Mathf.Max(made, d < round ? tall * (0.9f - 0.16f * leans) + 5f * Shaping.Noise(p.x / 5f, p.y / 5f, 1673) : tall * 0.7f - (d - round) * tall / round * 1.4f);
        }
        return made;
    }

    public static float FanAt(Vector2 p)
    {
        var top = new Vector2(FanTop.x, FanTop.z);
        if (Vector2.Dot(p - top, (GullyTo - GullyFrom).normalized) > 14f) return -99f;
        float turn = Mathf.Atan2(p.y - top.y, p.x - top.x) * Mathf.Rad2Deg, off = (p - top).magnitude;
        return FanTop.y - FanSteep * off * (1f + 0.12f * Shaping.Noise(turn / 24f, off / 90f, 1669)) + 1.2f * Shaping.Rough(p, 14f, 3, 1670);
    }

    const float NearestTheWay = -1.4f, TooSteepForTurf = 1.3f;

    bool Sheerly(int i, int j)
    {
        if (i < 1 || j < 1 || i >= Side - 1 || j >= Side - 1) return false;
        int k = j * Side + i;
        float u = (now[k + 1] - now[k - 1]) / (2f * Cell), v = (now[k + Side] - now[k - Side]) / (2f * Cell);
        return u * u + v * v > TooSteepForTurf * TooSteepForTurf;
    }

    void Rocks()
    {
        var steep = new float[now.Length];
        var bank = new bool[now.Length];
        Parallel.For(1, Side - 1, j =>
        {
            for (int i = 1; i < Side - 1; i++)
            {
                int k = j * Side + i;
                float u = (now[k + 1] - now[k - 1]) / (2f * Cell), v = (now[k + Side] - now[k - Side]) / (2f * Cell);
                bank[k] = DoorFallCarved.Bank(At(i, j), now[k], Mathf.Sqrt(u * u + v * v));
                steep[k] = now[k] > -9f && (u * u + v * v > 1.55f * 1.55f || Mathf.Abs(now[k] - was[k]) > 1f && !(now[k] < 9f && DoorFallCarved.Near(At(i, j))) || Door(At(i, j)) || bank[k]) ? 1f : 0f;
            }
        });
        var wider = (bool[])bank.Clone();
        for (int j = 1; j < Side - 1; j++)
            for (int i = 1; i < Side - 1; i++)
                if (bank[j * Side + i])
                    for (int c = 0; c < 9; c++)
                        if (DoorFall.ToPool(At(i + c % 3 - 1, j + c / 3 - 1)) > 1.5f) wider[(j + c / 3 - 1) * Side + i + c % 3 - 1] = true;
        bank = wider;
        var some = Grown(steep, 5, 1f);
        var less = Grown(some, 4, 0f);
        Parts(less, 320);
        for (int k = 0; k < less.Length; k++) less[k] = 1f - less[k];
        Parts(less, 120);
        for (int k = 0; k < less.Length; k++) less[k] = 1f - less[k];
        for (int j = 0; j < Side; j++)
            for (int i = 0; i < Side; i++)
            {
                if (ByAStack(At(i, j)) || bank[j * Side + i]) less[j * Side + i] = 1f;
                if (kept[j * Side + i] < (steep[j * Side + i] > 0.5f && Sheerly(i, j) ? NearestTheWay : 1f) && !Door(At(i, j)) && !bank[j * Side + i]) less[j * Side + i] = 0f;
            }
        var near = Run(less, 1f);
        var far = Run(less, 0f);
        for (int k = 0; k < less.Length; k++) rocky[k] = less[k] > 0.5f ? far[k] : -near[k];
        for (int k = 0; k < less.Length; k++)
            if (bank[k] || DoorFallCarved.Wall(At(k % Side, k / Side), now[k])) rocky[k] = Mathf.Max(rocky[k], 2.5f);
    }

    public static bool ByAStack(Vector2 p)
    {
        foreach (var (at, _, round) in Stacks)
            if ((p - at).magnitude < round * 2.2f + 6f) return true;
        return false;
    }

    static bool Door(Vector2 p) => Mathf.Abs(p.y - DoorIsland.DoorNorth) < 78f && p.x < -226f && p.x > -404f;

    static float[] Grown(float[] a, int reach, float what)
    {
        var far = Run(a, what);
        var b = new float[a.Length];
        for (int k = 0; k < a.Length; k++) b[k] = far[k] <= reach * Cell ? what : 1f - what;
        return b;
    }

    static float[] Run(float[] a, float what)
    {
        var d = new float[a.Length];
        for (int k = 0; k < a.Length; k++) d[k] = Mathf.Abs(a[k] - what) < 0.5f ? 0f : 9999f;
        for (int turn = 0; turn < 2; turn++)
        {
            int s = turn == 0 ? 1 : -1;
            for (int b = 1; b < Side - 1; b++)
                for (int c = 1; c < Side - 1; c++)
                {
                    int i = s > 0 ? c : Side - 1 - c, j = s > 0 ? b : Side - 1 - b, k = j * Side + i;
                    d[k] = Mathf.Min(d[k], Mathf.Min(Mathf.Min(d[k - s], d[k - s * Side]) + Cell, Mathf.Min(d[k - s - s * Side], d[k + s - s * Side]) + 1.414f * Cell));
                }
        }
        return d;
    }

    static void Parts(float[] a, int least)
    {
        var seen = new bool[a.Length];
        var line = new System.Collections.Generic.List<int>();
        for (int from = 0; from < a.Length; from++)
        {
            if (seen[from] || a[from] < 0.5f) continue;
            line.Clear();
            line.Add(from);
            seen[from] = true;
            for (int k = 0; k < line.Count; k++)
                foreach (int to in new[] { line[k] - 1, line[k] + 1, line[k] - Side, line[k] + Side })
                    if (to >= 0 && to < a.Length && !seen[to] && a[to] > 0.5f)
                    {
                        seen[to] = true;
                        line.Add(to);
                    }
            if (line.Count < least)
                foreach (int k in line) a[k] = 0f;
        }
    }

    public static float Of(float[] a, float x, float z)
    {
        float u = Mathf.Clamp((x + Half) / Cell, 0f, Side - 1.01f), v = Mathf.Clamp((z + Half) / Cell, 0f, Side - 1.01f);
        int i = (int)u, j = (int)v, k = j * Side + i;
        return Mathf.Lerp(Mathf.Lerp(a[k], a[k + 1], u - i), Mathf.Lerp(a[k + Side], a[k + Side + 1], u - i), v - j);
    }

    public float Height(float x, float z) => Of(now, x, z);
    public float Rocky(float x, float z) => Of(rocky, x, z);
    public float Kept(float x, float z) => Of(kept, x, z);
}
