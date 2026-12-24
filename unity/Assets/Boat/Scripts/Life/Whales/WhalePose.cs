using UnityEngine;

// One whale at one moment (#1502): her backbone as places from her nose to the root of her tail's notch, each with the way it points and its up, from her round, her road and whoever she turned aside to. Her middle keeps to her path; every other part points the way her middle pointed when it was there, so she follows her own nose over the top of a breath and down, her back an arch; over that run the strokes of her tail, small at the ribs and wide at the flukes. The heights are over the sea she swims in, before its waves.
public sealed class WhalePose
{
    public const int Joints = 13;
    public const float Whole = 15f, Middle = 6f;
    const float Bone = 14.6f, Lags = 2.6f, LagsArched = 5f, TailLow = 0.4f, Stroke = 5.6f, Wave = 0.42f, SoundsOver = 11f, FlukeLead = 1.15f;

    public readonly Vector3[] at = new Vector3[Joints], along = new Vector3[Joints], up = new Vector3[Joints];
    public WhaleGroup group;
    public int member;
    public double world;
    public float length, scale, breath, roll, flipperLeft, flipperRight, sinceBreath, fluke, into, share;
    public int blow;
    public Vector2 middle, heading;

    public static float JointAt(int i) => i / (float)(Joints - 1) * Bone;

    static float Turned(Vector2 way) => Mathf.Atan2(way.x, way.y);

    public static Vector2 Leader(WhaleGroup g, WhaleVisit visit, double world)
    {
        var road = g.LeaderAt(world);
        return visit == null ? road : visit.At(world, road);
    }

    static Vector2 Way(WhaleGroup g, WhaleVisit visit, double world)
    {
        const double half = 0.6;
        var d = World.Offset(Leader(g, visit, world - half), Leader(g, visit, world + half));
        return d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up;
    }

    public static float Strokes(double world, WhaleGroup g, int member) => (float)((world / Stroke + Seeded.Unit(g.SeedOf(member), 4)) % 1.0) * Mathf.PI * 2f;

    public void Set(WhaleGroup g, int member, WhaleVisit visit, double world, double struck = double.PositiveInfinity)
    {
        group = g;
        this.member = member;
        this.world = world;
        length = g.LengthOf(member);
        scale = length / Whole;
        double now = world - g.LateBy(member);
        g.RoundOf(now, out into);
        share = visit?.Share(now) ?? 0f;
        double placed = now - WhaleRound.Behind(into) / WhaleRoads.Pace;
        heading = Way(g, visit, placed);
        var off = g.OffLeader(member);
        if (visit != null) off.x = Mathf.Lerp(off.x, Mathf.Abs(off.x) * visit.side, share);
        var leader = Leader(g, visit, placed);
        middle = leader + new Vector2(heading.y, -heading.x) * off.x + heading * off.y;
        float deeper = visit?.Deeper(now) ?? 0f, sounding = Mathf.SmoothStep(0f, 1f, (float)(world - struck) / SoundsOver);
        float high = WhaleRound.Height(into);
        high = high > -WhaleRound.Down ? high * (1.1f * scale - 0.1f) : high;
        float held = visit?.Held(now) ?? 0f;
        if (held > 0f) high = Mathf.Lerp(high, visit.HeldAt(now), held);
        high = Mathf.Min(high - deeper, Mathf.Lerp(high, -WhaleRound.Deep, sounding));
        bool down = world > struck;
        breath = down ? 1f : WhaleRound.Breath(into);
        LastBreath(down);
        roll = (visit?.Looks(now) ?? 0f) * 52f * (member == 0 ? 1f : 0f);
        float phase = Strokes(world, g, member), steep = Mathf.Abs(WhaleRound.Pitch(into)) / WhaleRound.Steepest;
        float arched = Mathf.SmoothStep(0f, 1f, (into - 90f) / 4f) * (1f - Mathf.SmoothStep(0f, 1f, (into - 106f) / 5f));
        float beats = Mathf.Lerp(1f, 0.25f, arched) * (1f - 0.35f * Mathf.Abs(roll) / 52f);
        flipperLeft = Mathf.Lerp(-24f + 7f * Mathf.Sin(phase * 0.5f), -8f, steep) - 12f * Mathf.Max(roll, 0f) / 52f;
        flipperRight = Mathf.Lerp(-24f + 7f * Mathf.Sin(phase * 0.5f + 0.7f), -8f, steep) + 12f * Mathf.Min(roll, 0f) / 52f;
        float joint = Bone / (Joints - 1);
        for (int i = 0; i < Joints; i++)
        {
            float s = JointAt(i), back = (s - Middle) / Mathf.Lerp(Lags, LagsArched, arched), tail = Mathf.Clamp01((s - 4f) / (Bone - 4f));
            float pitch = Mathf.Lerp(WhaleRound.Pitch(into - back) * (1f - TailLow * tail * tail * (1f - arched)) * (1f - 0.85f * held), -38f, sounding * (1f - sounding) * 4f) + beats * (3f + 19f * tail * tail) * Mathf.Cos(phase - Wave * (s - Middle));
            if (i == Joints - 1) pitch += beats * 14f * Mathf.Cos(phase - Wave * (s - Middle) - FlukeLead) + 10f * Mathf.SmoothStep(0f, 1f, (into - 93f) / 5f) * arched;
            float yaw = Turned(Way(g, visit, placed - back)), a = pitch * Mathf.Deg2Rad;
            along[i] = new Vector3(Mathf.Sin(yaw) * Mathf.Cos(a), Mathf.Sin(a), Mathf.Cos(yaw) * Mathf.Cos(a));
            var right = new Vector3(Mathf.Cos(yaw), 0f, -Mathf.Sin(yaw));
            var straight = Vector3.Cross(along[i], right);
            float r = roll * Mathf.Deg2Rad * (1f - 0.55f * tail);
            up[i] = straight * Mathf.Cos(r) + right * Mathf.Sin(r);
        }
        fluke = Mathf.Sin(phase - Wave * (Bone - Middle) - FlukeLead) * beats + 0.55f * arched;
        float whole = Middle / joint;
        int nose = (int)whole;
        var from = new Vector3(middle.x, high, middle.y);
        at[nose] = from + along[nose] * ((whole - nose) * joint * scale);
        for (int i = nose - 1; i >= 0; i--) at[i] = at[i + 1] + (along[i] + along[i + 1]).normalized * (joint * scale);
        for (int i = nose + 1; i < Joints; i++) at[i] = at[i - 1] - (along[i] + along[i - 1]).normalized * (joint * scale);
    }

    void LastBreath(bool down)
    {
        blow = -1;
        sinceBreath = float.PositiveInfinity;
        if (down) return;
        for (int i = 0; i < WhaleRound.Breaths.Length; i++)
            if (into >= WhaleRound.Breaths[i]) (blow, sinceBreath) = (i, into - WhaleRound.Breaths[i]);
    }

    public Vector3 Point(float s, float right, float high)
    {
        float j = Mathf.Clamp(s / Bone * (Joints - 1), 0f, Joints - 1.001f);
        int i = (int)j;
        float t = j - i;
        Vector3 a = Vector3.Lerp(along[i], along[i + 1], t).normalized, u = Vector3.Lerp(up[i], up[i + 1], t).normalized, r = Vector3.Cross(u, a);
        float past = s < 0f ? -s : s > Bone ? Bone - s : 0f;
        return Vector3.Lerp(at[i], at[i + 1], t) + (r * right + u * high + a * past) * scale;
    }

    public Vector3 Blowhole => Point(2.6f, 0f, 0.72f);

    public Vector3 Eye(float side) => Point(3.45f, side * 1.2f, -0.28f);

    public bool Hit(Vector3 from, Vector3 to, float reach)
    {
        for (int i = 0; i < Joints; i++)
        {
            var run = to - from;
            var off = at[i] - from;
            float x = World.Toward(0f, off.x);
            off.x = x;
            float t = Mathf.Clamp01(Vector3.Dot(off, run) / Mathf.Max(run.sqrMagnitude, 1e-6f));
            if ((off - run * t).magnitude < reach * scale) return true;
        }
        return false;
    }

    public Vector3 Notch => Point(Bone, 0f, 0f);

    public float Highest
    {
        get
        {
            float most = float.NegativeInfinity;
            foreach (var p in at) most = Mathf.Max(most, p.y);
            return most;
        }
    }
}
