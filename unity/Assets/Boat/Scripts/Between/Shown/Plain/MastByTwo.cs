// The long mast carried by two (-between-two): five metres of timber, an end each, through a grove of palms to two crutches. Walked hard into a trunk it shakes the palm and a coconut comes down, on whoever stands nearest; a head it hits lies down a moment and lets go. The nuts are things between two themselves, hung in their palms until they are shaken loose, so what falls is told, late or not, as everything else is; and one that has come to the ground is a coconut of the world's like any other (Fallen), and its palm has no more.
using System.Collections.Generic;
using UnityEngine;

public sealed class MastByTwo : IRemembersTime
{
    public const float Long = 5f, Thick = 0.1f, Trunk = 0.2f, Knocks = 0.5f, KnocksEvery = 0.12f, Head = 0.5f, DownFor = 1.3f, LaysWithin = 1.1f, Aligned = 0.9f, CrutchHigh = 1.15f, ShakesFor = 1.2f, FallsTo = 3f, PushMost = 2.5f;

    public static readonly SharedKind Mast = new() { length = Long, reach = 1.9f, lies = 0.1f, twoHands = true, floats = true, thrown = false, alone = 0.3f, together = 0.75f };
    public static readonly SharedKind Nut = new() { reach = 1.75f, lies = 0.13f, floats = true };

    public readonly SharedThing mast;
    public readonly List<SharedThing> nuts = new();
    public readonly IReadOnlyList<Vector3> palms;
    readonly BetweenTwo things;
    readonly Vector3 goal, along;
    readonly bool[] hung, struck;
    readonly double[] shook;
    readonly int[] loosened;
    Vector3 wasA, wasB, paceA, paceB;
    double looked = double.NaN;

    public MastByTwo(BetweenTwo things, Vector3 lies, Vector3 along, IReadOnlyList<Vector3> palms, IReadOnlyList<Vector3> hang, Vector3 goal)
    {
        (this.things, this.palms, this.goal, this.along) = (things, palms, goal, along);
        mast = things.Adds(Mast, lies - along * (Long * 0.5f), lies + along * (Long * 0.5f));
        foreach (var at in hang) nuts.Add(things.Adds(Nut, at, at, true));
        (hung, struck, shook, loosened) = (new bool[palms.Count], new bool[palms.Count], new double[palms.Count], new int[palms.Count]);
        for (int i = 0; i < palms.Count; i++) (shook[i], loosened[i]) = (double.NegativeInfinity, -1);
        WentBack.Tells(this);
    }

    public void ClockWentBack(double was, double now)
    {
        looked = double.NaN;
        for (int i = 0; i < shook.Length; i++) shook[i] = double.NegativeInfinity;
    }

    public bool Stepped => mast.stays;

    public float Pace => mast.ByTwo ? Mast.together : Mast.alone;

    public float Shaking(int palm, double now)
    {
        float t = (float)(now - shook[palm]);
        return t is >= 0f and < ShakesFor ? Mathf.Sin(t * 22f) * (ShakesFor - t) / ShakesFor : 0f;
    }

    public bool Hits(Vector3 head)
    {
        bool hit = false;
        for (int i = 0; i < nuts.Count; i++)
        {
            var nut = nuts[i];
            if (nut.stays) struck[i] = false;
            if (struck[i] || !nut.flies || nut.grips[0].turn != loosened[i] || (nut.a - head).magnitude > Head) continue;
            struck[i] = hit = true;
        }
        return hit;
    }

    public Vector3? Fallen(int i)
    {
        var nut = nuts[i];
        if (!things.Keeps || nut.stays || nut.Held || nut.flies) return null;
        var at = nut.a;
        things.Lays(nut, nut.homeA, nut.homeB);
        nut.mark = 1f;
        return at;
    }

    public void Step(double now, IReadOnlyList<HandsOfOne> crew)
    {
        for (int i = 0; i < nuts.Count; i++)
        {
            if (hung[i] && !nuts[i].stays)
            {
                shook[i] = now;
                loosened[i] = nuts[i].grips[0].turn;
            }
            hung[i] = nuts[i].stays;
        }
        if (!things.Keeps || Stepped) return;
        Paces(now);
        if (!mast.ByTwo) return;
        for (int i = 0; i < palms.Count; i++)
            if (nuts[i].stays && nuts[i].mark == 0f && Hard(palms[i]) > Knocks) things.Loosens(nuts[i], Toward(palms[i], nuts[i].a, crew), now);
        var way = mast.b - mast.a;
        way.y = 0f;
        var off = mast.Middle - goal;
        if (new Vector2(off.x, off.z).magnitude > LaysWithin || Mathf.Abs(Vector3.Dot(way.normalized, along)) < Aligned) return;
        var half = along * (Long * 0.5f * Mathf.Sign(Vector3.Dot(way, along)));
        var on = goal + Vector3.up * CrutchHigh;
        things.Lays(mast, on - half, on + half);
    }

    void Paces(double now)
    {
        float dt = (float)(now - looked);
        if (dt < KnocksEvery) return;
        bool begins = double.IsNaN(looked) || dt > 1f || !mast.ByTwo;
        (paceA, paceB) = begins ? (Vector3.zero, Vector3.zero) : ((mast.a - wasA) / dt, (mast.b - wasB) / dt);
        (wasA, wasB, looked) = (mast.a, mast.b, now);
    }

    float Hard(Vector3 palm)
    {
        var (t, off) = LongCarry.Nearest(mast.a, mast.b, palm);
        float apart = off.magnitude;
        if (apart > Trunk + Thick + 0.08f) return 0f;
        var pace = Vector3.Lerp(paceA, paceB, t);
        pace.y = 0f;
        return apart < 0.02f ? pace.magnitude : -Vector3.Dot(pace, off / apart);
    }

    static Vector3 Toward(Vector3 palm, Vector3 nut, IReadOnlyList<HandsOfOne> crew)
    {
        var to = Vector3.right * FallsTo;
        foreach (var c in crew)
        {
            var way = new Vector3(c.chest.x - nut.x, 0f, c.chest.z - nut.z);
            if ((c.chest - palm).magnitude < 6f && way.magnitude < to.magnitude) to = way;
        }
        float falls = Mathf.Sqrt(2f * Mathf.Max(0.5f, nut.y - palm.y - 1.6f) / SharedThing.Gravity);
        return to / falls;
    }

    public Vector3 Walks(Vector3 step, in HandsOfOne me, Vector3? other, float dt)
    {
        int end = mast.EndOf(things.Me);
        if (end < 0 || dt <= 0f) return step;
        var mine = me.Palm(ThingGrip.Both);
        if (other is { } o) step = LongCarry.Walks(step, mine, o, Long, dt);
        var hands = mine + step;
        var far = other ?? mast.End(1 - end);
        foreach (var palm in palms)
        {
            var (t, off) = LongCarry.Nearest(hands, far, palm);
            float apart = off.magnitude, into = Trunk + Thick - apart;
            if (into <= 0f || apart < 1e-3f || t > 0.95f && other != null) continue;
            step += Vector3.ClampMagnitude(off / apart * (into * Mathf.Min(1.5f, 2f * (1f - t))), PushMost * dt);
        }
        return step;
    }
}
