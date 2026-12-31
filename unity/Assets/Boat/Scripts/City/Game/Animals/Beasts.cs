using System.Collections.Generic;
using UnityEngine;

// The animals of one place where people live (#99): each with its day (BeastDay), whose it is, and what has called it from its day a while (an errand: a fish laid down, a hand that let it go); how the few steps it takes out of a body's way are learnt, four times a second of the world's clock from where everybody is, so two machines hold the same animals; and all of them written as one mesh. A herd whose step only its drawing reads Hears where everybody is on the picture's own thread and takes the step (StepAsHeard) on the worker that draws it: the castle town's herd was 7 ms of a picture four times a second (710).
public sealed class Beast
{
    public AshoreKind kind;
    public string name, whose;
    public BeastDay day, errand;
    public float errandFrom, errandTo;
    public Vector3 errandOff;
    public float salt, tint, size = 1f, shy = 0.75f, quick = 1.4f;
    public Vector2 aside, asideWas;
    public bool low;
    public float ropeLong;
    public Vector3 stake;
    public YardGround own;

    public bool Away(float t) => errand != null && t >= errandFrom && t < errandTo;
}

public struct BeastCrew
{
    public int who;
    public Vector3 feet, hand;
    public bool known, holds;
    public float pace;
}

public class Beasts
{
    public const int PerSecond = 4;
    public const float SeenTo = 170f, SmallTo = 75f, Settles = 1.2f;

    public readonly List<Beast> all = new();
    public YardGround big, small;
    public Vector2 middle;
    public float round = 40f;
    protected readonly List<BeastCrew> crew = new();
    long stepped = long.MinValue;

    public float Part { get; private set; }

    public void Step(double clock, float t, IReadOnlyList<BeastCrew> with, IReadOnlyList<Vector3> others)
    {
        crew.Clear();
        if (with != null) crew.AddRange(with);
        long tick = (long)System.Math.Floor(clock * PerSecond);
        Part = (float)(clock * PerSecond - tick);
        if (tick == stepped) return;
        int times = stepped == long.MinValue ? 1 : (int)System.Math.Min(tick - stepped, 24);
        bool first = stepped == long.MinValue || tick < stepped || tick - stepped > 600;
        stepped = tick;
        for (int k = 0; k < times; k++) Once(t - (times - 1 - k) / (float)PerSecond, others, first);
    }

    readonly List<BeastCrew> heardCrew = new();
    readonly List<Vector3> heardOthers = new();
    double heardAt;
    float heardT;

    public void Hears(double clock, float t, IReadOnlyList<BeastCrew> with, IReadOnlyList<Vector3> others)
    {
        (heardAt, heardT) = (clock, t);
        heardCrew.Clear();
        heardCrew.AddRange(with);
        heardOthers.Clear();
        heardOthers.AddRange(others);
    }

    public void StepAsHeard() => Step(heardAt, heardT, heardCrew, heardOthers);

    protected virtual void Once(float t, IReadOnlyList<Vector3> others, bool first)
    {
        foreach (var b in all)
        {
            b.asideWas = b.aside;
            var want = Vector2.zero;
            var n = At(b, t);
            if (b.shy > 0f && !Held(b) && !n.stay.perched && !n.stay.leaps)
            {
                var at = n.at;
                var here = new Vector2(at.x, at.z) + b.aside;
                foreach (var c in crew) want += Off(here, at.y, c.feet, b.shy * (b.shy > 1.2f ? Loud(c.who) : 1f));
                if (others != null)
                    foreach (var o in others) want += Off(here, at.y, o, Mathf.Min(b.shy, 0.62f));
                want = Vector2.ClampMagnitude(b.aside * 0.9f + want, b.shy * 1.5f);
                if (want.magnitude < 0.04f) want = Vector2.zero;
                var ground = b.own ?? (b.low ? small : big);
                for (int s = 0; s < 4 && want != Vector2.zero && !ground.Free(new Vector2(at.x, at.z) + want); s++) want *= 0.5f;
                if (want != Vector2.zero && !ground.Free(new Vector2(at.x, at.z) + want)) want = Vector2.zero;
            }
            b.aside = first ? want : b.aside + Vector2.ClampMagnitude(want - b.aside, b.quick / PerSecond);
        }
    }

    static Vector2 Off(Vector2 here, float up, Vector3 body, float shy)
    {
        if (Mathf.Abs(body.y - up) > 1.6f) return Vector2.zero;
        var from = here - new Vector2(body.x, body.z);
        float d = from.magnitude;
        if (d >= shy) return Vector2.zero;
        return (d > 0.02f ? from / d : Vector2.right) * (shy - d);
    }

    protected virtual float Loud(int who) => 1f;

    protected virtual bool Held(Beast b) => false;

    protected static BeastAt At(Beast b, float t)
    {
        if (b.Away(t)) return b.errand.At(t);
        var n = b.day.At(t);
        if (b.errand != null && t >= b.errandTo && t < b.errandTo + Settles) n.at += b.errandOff * (1f - BeastMoves.S(0f, Settles, t - b.errandTo));
        return n;
    }

    public virtual AshorePose Pose(int k, float t)
    {
        var b = all[k];
        var n = At(b, t);
        var p = BeastMoves.Dressed(b.kind, n, t, b.salt, b.tint, b.size);
        Moved(b, ref p, n);
        return p;
    }

    protected void Moved(Beast b, ref AshorePose p, in BeastAt n)
    {
        var ground = b.own ?? (b.low ? small : big);
        var aside = Vector2.Lerp(b.asideWas, b.aside, Part);
        if (aside.sqrMagnitude > 1e-5f)
        {
            float over = p.at.y - ground.height(new Vector2(p.at.x, p.at.z));
            p.at += new Vector3(aside.x, 0f, aside.y);
            if (!n.stay.perched) p.at.y = ground.height(new Vector2(p.at.x, p.at.z)) + over;
            var step = (b.aside - b.asideWas) * PerSecond;
            float pace = step.magnitude;
            if (pace > 0.15f)
            {
                p.go = Mathf.Max(p.go, Mathf.Clamp01(pace));
                p.stride += (aside.x + aside.y) / AshoreShapes.StrideOf(b.kind, false);
                p.facing = BeastDay.Turned(p.facing, Mathf.Atan2(step.x, step.y), Mathf.Clamp01(pace));
            }
        }
        if (p.wings < 0.5f && Mathf.Abs(p.at.y - ground.height(new Vector2(p.at.x, p.at.z))) < 0.25f) p.up = Lean(ground, new Vector2(p.at.x, p.at.z));
    }

    static Vector3 Lean(YardGround g, Vector2 p)
    {
        const float d = 0.3f;
        var up = new Vector3(g.height(p - new Vector2(d, 0f)) - g.height(p + new Vector2(d, 0f)), d * 2f, g.height(p - new Vector2(0f, d)) - g.height(p + new Vector2(0f, d))).normalized;
        return up.y > 0.72f ? up : Vector3.up;
    }

    public void Send(Beast b, BeastDay errand, float from)
    {
        b.errand = errand;
        b.errandFrom = from;
        b.errandTo = errand.Clock;
        b.errandOff = errand.Place - b.day.At(errand.Clock).at;
    }

    protected void Home(Beast b, BeastDay errand, float pace, bool flaps, float ends)
    {
        float back = errand.Clock;
        for (int k = 0; k < 4; k++)
        {
            var to = b.day.At(Mathf.Min(back, ends)).at;
            back = errand.Clock + (new Vector2(to.x, to.z) - errand.Flat).magnitude * 1.15f / pace + BeastDay.Ramp;
        }
        var home = b.day.At(Mathf.Min(back, ends)).at;
        errand.Go(new Vector2(home.x, home.z), pace, flaps);
        if (Mathf.Abs(errand.Place.y - home.y) > 0.4f) errand.Along(new[] { home }, pace, false, true);
    }

    public struct Seen
    {
        public int bodies, triangles;
    }

    static bool Tiny(AshoreKind k) => k is AshoreKind.Hen or AshoreKind.Cock or AshoreKind.Cat or AshoreKind.Duck;

    public Seen Draw(AshoreBody body, Vector3 origin, Vector3 eye, Vector3 looks, float cos, float t)
    {
        var seen = new Seen();
        for (int k = 0; k < all.Count; k++)
        {
            var b = all[k];
            var pose = Pose(k, t);
            if (pose.gone) continue;
            var to = pose.at - eye;
            float d = to.magnitude;
            if (d > (Tiny(b.kind) ? SmallTo : SeenTo) || d > 9f && Vector3.Dot(to / d, looks) < cos) continue;
            var world = pose.at;
            pose.at -= origin;
            AshoreShapes.Put(body, pose, eye - origin);
            if (b.ropeLong > 0f) Rope(body, b, pose, origin, t);
            pose.at = world;
            seen.bodies++;
        }
        More(body, origin, eye, t);
        seen.triangles = body.Tris;
        return seen;
    }

    protected virtual void More(AshoreBody body, Vector3 origin, Vector3 eye, float t) { }

    protected static readonly Color Hemp = new(0.36f, 0.26f, 0.14f, 0f), StakeColour = new(0.13f, 0.09f, 0.055f, 0f);

    protected virtual Vector3? RopeEnd(Beast b, float t) => b.stake + Vector3.up * 0.24f;

    public static Vector3 Neck(in AshorePose p) => p.at + p.Ahead * (0.42f * p.size) + Vector3.up * ((0.82f - 0.35f * Mathf.Max(0f, p.bow) - 0.4f * p.rest) * p.size);

    void Rope(AshoreBody body, Beast b, in AshorePose pose, Vector3 origin, float t)
    {
        var neck = Neck(pose);
        AshoreShapes.Collar(body, neck, pose.Ahead, 0.105f * pose.size, Hemp);
        var stake = b.stake - origin;
        body.Limb(stake - Vector3.up * 0.1f, stake + Vector3.up * 0.15f, stake + Vector3.up * 0.36f, 0.035f, 0.032f, 0.026f, 4, StakeColour, StakeColour);
        if (RopeEnd(b, t) is not { } end)
        {
            var side = new Vector3(pose.Ahead.z, 0f, -pose.Ahead.x);
            var low = new Vector3(neck.x, pose.at.y + 0.02f, neck.z) + side * 0.16f;
            AshoreShapes.Line(body, neck, low, 0.02f, 0.008f, Hemp);
            AshoreShapes.Line(body, low, low - pose.Ahead * 1.3f + side * 0.2f, 0f, 0.008f, Hemp);
            return;
        }
        end -= origin;
        float span = (end - neck).magnitude, slack = Mathf.Clamp(b.ropeLong - span, 0f, 0.6f), low_ = Mathf.Min(neck.y, end.y) - pose.at.y;
        AshoreShapes.Line(body, neck, end, Mathf.Min(slack * 0.6f, Mathf.Max(0f, low_ + 0.12f)), 0.008f, Hemp);
    }
}
