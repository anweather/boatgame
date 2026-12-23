using UnityEngine;

// A cave's hollow as a signed distance (#211): positive in the hollow, negative in the rock as the cliffs' field is, never more than the true distance so the mesher can skip empty blocks; vaulted chambers and ways joined smoothly, their walls rough and ledged, a floor of near-level sand, fallen blocks and a shelf cut in the wall.
public sealed class CaveField
{
    public const float Join = 0.8f, Corner = 0.2f, Springs = 0.45f, Bound = 1.8f;
    public const float Broad = 0.13f, BroadCell = 2.4f, Fine = 0.05f, FineCell = 0.8f, Beds = 0.06f, BedHigh = 0.75f, Undercut = 0.25f, Sand = 0.05f, SandCell = 1.6f;
    public const float Rough = Broad + Fine + Beds, FarOff = 1.5f, Beside = 0.5f, StepRun = 0.2f, Margin = 1.5f, BlockRough = 0.08f;

    public readonly CavePlan plan;
    public readonly Vector3 low, high;
    readonly int seed;

    public CaveField(CavePlan plan)
    {
        this.plan = plan;
        seed = plan.seed;
        var lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
        var hi = -lo;
        void Hold(Vector3 at, float round, float tall)
        {
            lo = Vector3.Min(lo, at - new Vector3(round, 0f, round));
            hi = Vector3.Max(hi, at + new Vector3(round, tall, round));
        }
        foreach (var room in plan.chambers) Hold(room.middle, Mathf.Max(room.length, room.width) * 0.5f, room.height);
        foreach (var way in plan.passages)
            foreach (var p in way.line) Hold(p, Mathf.Max(way.widthFrom, way.widthTo) * 0.5f, Mathf.Max(way.heightFrom, way.heightTo) + way.stepUp);
        Hold(plan.shelf.middle, plan.shelf.half.x, plan.shelf.half.y);
        low = lo - Vector3.one * Margin;
        high = hi + Vector3.one * Margin;
    }

    public float Distance(Vector3 p)
    {
        float hollow = Hollow(p, out float floor);
        if (hollow > FarOff) return -(hollow - Rough) / Bound;
        var xz = new Vector2(p.x, p.z);
        float under = floor - p.y;
        if (hollow > under - Rough - Sand - Corner) hollow += Broad * Noise(p, BroadCell, 1) + Fine * Noise(p, FineCell, 2) + Beds * Ledge((p.y + 0.6f * Noise(p, 5f, 3)) / BedHigh);
        if (under > hollow - Sand - Corner) floor += Sand * Noise(new Vector3(xz.x, 0f, xz.y), SandCell, 4);
        float d = SMax(hollow, floor - p.y, Corner);
        foreach (var block in plan.blocks)
        {
            float solid = Box(block, p, 0.12f);
            if (solid < BlockRough + 0.1f - d) d = SMax(d, -solid - BlockRough * Noise(p, 0.6f, 5), 0.1f);
        }
        d = SMin(d, Box(plan.shelf, p, 0.15f), 0.1f);
        return -d / Bound;
    }

    static float Ledge(float beds)
    {
        float t = beds - Mathf.Floor(beds);
        return t < Undercut ? 1f - 2f * Ease(t / Undercut) : -1f + 2f * (t - Undercut) / (1f - Undercut);
    }

    float Hollow(Vector3 p, out float floor)
    {
        var xz = new Vector2(p.x, p.z);
        float d = float.MaxValue, weights = 0f, sum = 0f;
        floor = 0f;
        foreach (var room in plan.chambers)
        {
            var q = xz - new Vector2(room.middle.x, room.middle.z);
            float a = Vector2.Dot(q, room.along) / (room.length * 0.5f), b = (q.x * room.along.y - q.y * room.along.x) / (room.width * 0.5f);
            float flat = (Mathf.Sqrt(a * a + b * b) - 1f) * Mathf.Min(room.length, room.width) * 0.5f;
            d = Joined(d, Vault(a * a + b * b, p.y - room.middle.y, room.height, Mathf.Min(room.length, room.width) * 0.5f));
            Weigh(flat, room.middle.y);
        }
        foreach (var way in plan.passages)
        {
            float off = Along(way, xz, out float t, out float level);
            float half = Mathf.Lerp(way.widthFrom, way.widthTo, t) * 0.5f, tall = Mathf.Lerp(way.heightFrom, way.heightTo, t);
            float r = off / half;
            d = Joined(d, Vault(r * r, p.y - level, tall, half));
            Weigh(off - half, level);
        }
        floor = sum / weights;
        return d;

        void Weigh(float flat, float level)
        {
            float w = Mathf.Exp(-Mathf.Clamp(flat, -1f, 20f) / Beside * 2f);
            weights += w;
            sum += w * level;
        }

        float Joined(float was, float next) => was == float.MaxValue ? next : SMin(was, next, Join);
    }

    static float Vault(float around, float up, float tall, float half)
    {
        float spring = tall * Springs, arch = tall - spring;
        float y = Mathf.Max(0f, up - spring) / arch;
        return (Mathf.Sqrt(around + y * y) - 1f) * Mathf.Min(half, arch);
    }

    static float Along(CavePassage way, Vector2 xz, out float t, out float level)
    {
        float best = float.MaxValue, whole = 0f, at = 0f, walked = 0f;
        level = 0f;
        for (int k = 1; k < way.line.Count; k++)
        {
            Vector3 a3 = way.line[k - 1], b3 = way.line[k];
            var a = new Vector2(a3.x, a3.z);
            var ab = new Vector2(b3.x, b3.z) - a;
            float s = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / ab.sqrMagnitude), length = ab.magnitude;
            float off = (xz - a - ab * s).sqrMagnitude;
            if (off < best)
            {
                best = off;
                at = walked + s * length;
                level = Mathf.Lerp(a3.y, b3.y, s);
            }
            walked += length;
            whole += length;
        }
        t = at / whole;
        if (way.stepUp > 0f) level += way.stepUp * Smooth01((at - way.stepAt * whole) / StepRun + 0.5f);
        return Mathf.Sqrt(best);
    }

    static float Box(CaveBlock box, Vector3 p, float round)
    {
        var q = p - box.middle;
        float across = Mathf.Abs(q.x * box.along.y - q.z * box.along.x) - box.half.x + round;
        float deep = Mathf.Abs(q.x * box.along.x + q.z * box.along.y) - box.half.z + round;
        float up = Mathf.Abs(q.y) - box.half.y + round;
        float x = Mathf.Max(across, 0f), y = Mathf.Max(up, 0f), z = Mathf.Max(deep, 0f);
        return Mathf.Sqrt(x * x + y * y + z * z) + Mathf.Min(Mathf.Max(across, Mathf.Max(up, deep)), 0f) - round;
    }

    public CliffPart PartAt(Vector3 p, Vector3 normal)
    {
        foreach (var block in plan.blocks)
            if (Box(block, p, 0.12f) < 0.15f) return CliffPart.Block;
        Hollow(p, out float floor);
        return normal.y > 0.6f && p.y < floor + 0.3f ? CliffPart.Floor : CliffPart.Face;
    }

    public float FloorPlanned(Vector2 xz)
    {
        Hollow(new Vector3(xz.x, plan.door.at.y + 1f, xz.y), out float floor);
        return floor;
    }

    public bool Roof(Vector2 xz, out float roof)
    {
        float from = FloorPlanned(xz) + 1f;
        roof = from;
        for (float y = high.y; y > from - 0.9f; y -= 0.3f)
        {
            if (Distance(new Vector3(xz.x, y, xz.y)) <= 0f) continue;
            roof = Edge(new Vector3(xz.x, y, xz.y), new Vector3(xz.x, y + 0.3f, xz.y)).y;
            return true;
        }
        return false;
    }

    public Vector3 Floor(Vector2 xz, float from)
    {
        var at = new Vector3(xz.x, from, xz.y);
        return Wall(at, Vector3.down, from - low.y);
    }

    public Vector3 Wall(Vector3 from, Vector3 way, float far)
    {
        var last = from;
        for (float d = 0.05f; d <= far; d += 0.05f)
        {
            var p = from + way * d;
            if (Distance(p) <= 0f) return Edge(last, p);
            last = p;
        }
        return last;
    }

    Vector3 Edge(Vector3 hollow, Vector3 rock)
    {
        for (int k = 0; k < 10; k++)
        {
            var middle = (hollow + rock) * 0.5f;
            if (Distance(middle) > 0f) hollow = middle;
            else rock = middle;
        }
        return hollow;
    }

    public Vector3 Outward(Vector3 p)
    {
        const float e = 0.05f;
        return new Vector3(
            Distance(p + new Vector3(e, 0f, 0f)) - Distance(p - new Vector3(e, 0f, 0f)),
            Distance(p + new Vector3(0f, e, 0f)) - Distance(p - new Vector3(0f, e, 0f)),
            Distance(p + new Vector3(0f, 0f, e)) - Distance(p - new Vector3(0f, 0f, e))).normalized;
    }

    public float InFrom(Vector2 xz)
    {
        float best = float.MaxValue, into = 0f, walked = -CavePlan.DoorOut;
        for (int k = 0; k < plan.passages.Count; k++)
        {
            var way = plan.passages[k];
            float whole = 0f;
            for (int i = 1; i < way.line.Count; i++) whole += (way.line[i] - way.line[i - 1]).magnitude;
            float off = Along(way, xz, out float t, out _);
            if (off < best)
            {
                best = off;
                into = walked + t * whole + (t >= 1f || k > 0 && t <= 0f ? off : 0f);
            }
            walked += whole;
            var room = plan.chambers[k];
            if (k + 1 < plan.passages.Count) walked += (plan.passages[k + 1].line[0] - way.line[^1]).magnitude;
        }
        return Mathf.Max(0f, into);
    }

    float Noise(Vector3 p, float cell, int salt)
    {
        p /= cell;
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
        float u = Ease(p.x - x), v = Ease(p.y - y), w = Ease(p.z - z);
        int s = seed * 31 + salt;
        float N(int i, int j, int k) => Seeded.Unit(s, x + i, y + j, z + k);
        float low = Mathf.Lerp(Mathf.Lerp(N(0, 0, 0), N(1, 0, 0), u), Mathf.Lerp(N(0, 1, 0), N(1, 1, 0), u), v);
        float high = Mathf.Lerp(Mathf.Lerp(N(0, 0, 1), N(1, 0, 1), u), Mathf.Lerp(N(0, 1, 1), N(1, 1, 1), u), v);
        return Mathf.Lerp(low, high, w) * 2f - 1f;
    }

    static float Ease(float t) => t * t * (3f - 2f * t);

    static float Smooth01(float t) => Ease(Mathf.Clamp01(t));

    static float SMin(float a, float b, float k)
    {
        float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
        return Mathf.Lerp(b, a, h) - k * h * (1f - h);
    }

    static float SMax(float a, float b, float k) => -SMin(-a, -b, k);
}
