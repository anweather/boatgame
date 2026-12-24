using System.Collections.Generic;
using UnityEngine;

// A rope in a cave: tied to a rock or held by a friend, over an edge if there is one, and hanging from there. Whoever holds on is a weight on it at so many metres from the knot, each hung from the one above, so two on one rope swing together; the rope itself between them is a light chain that lies on the rock. Climbing it is making one's own piece shorter. A friend's hands hold one; with two on it the rope runs slowly through them.
public sealed class CaveRope
{
    public const float Every = 0.25f, Knot = 0.35f, Pull = 9.81f, Runs = 0.35f, Thick = 0.025f, Kicks = 1.5f;
    public const int Turns = 12;

    public sealed class Load
    {
        public int who;
        public float along, mass = 75f;
        public Vector3 at, was, push;
    }

    public Vector3 tied, over;
    public bool bends, knotted;
    public float length, most;
    public int holder = -1;
    public readonly List<Load> loads = new();
    public readonly Vector3[] chain;
    readonly Vector3[] before;

    public CaveRope(Vector3 tied, Vector3 over, bool bends, float length, bool knotted)
    {
        this.tied = tied;
        this.over = bends ? over : tied;
        this.bends = bends;
        this.length = length;
        this.knotted = knotted;
        most = length;
        chain = new Vector3[Mathf.CeilToInt(length / Every) + 1];
        before = new Vector3[chain.Length];
        for (int i = 0; i < chain.Length; i++) before[i] = chain[i] = this.over + Vector3.down * Mathf.Max(0f, i * length / (chain.Length - 1) - Laid);
    }

    public float Laid => bends ? (over - tied).magnitude : 0f;
    public float Hangs => Mathf.Max(0f, length - Laid);

    public Load Of(int who)
    {
        foreach (var l in loads)
            if (l.who == who) return l;
        return null;
    }

    public Load Takes(int who, float along, Vector3 at, Vector3 speed, float dt)
    {
        Leaves(who);
        var l = new Load { who = who, along = along, at = at, was = at - speed * dt };
        int i = 0;
        while (i < loads.Count && loads[i].along <= along) i++;
        loads.Insert(i, l);
        return l;
    }

    public void Leaves(int who)
    {
        for (int i = loads.Count - 1; i >= 0; i--)
            if (loads[i].who == who) loads.RemoveAt(i);
    }

    public float Snapped(float along) => Mathf.Clamp(knotted ? Mathf.Round(along / Knot) * Knot : along, Laid + 0.05f, length - 0.05f);

    public Vector3 At(float along)
    {
        float u = Mathf.Clamp(along / length, 0f, 1f) * (chain.Length - 1);
        int i = Mathf.Min(chain.Length - 2, Mathf.FloorToInt(u));
        return chain[i] + (chain[i + 1] - chain[i]) * (u - i);
    }

    public float Nearest(Vector3 to)
    {
        float best = float.MaxValue, along = 0f, each = length / (chain.Length - 1);
        for (int i = 0; i + 1 < chain.Length; i++)
        {
            var d = chain[i + 1] - chain[i];
            float u = Mathf.Clamp01(Vector3.Dot(to - chain[i], d) / Mathf.Max(d.sqrMagnitude, 1e-8f)), far = (chain[i] + d * u - to).sqrMagnitude;
            if (far >= best) continue;
            best = far;
            along = (i + u) * each;
        }
        return along;
    }

    public void Lets(float by) => length = Mathf.Clamp(length + by, Mathf.Max(Laid + 0.6f, Lowest() + 0.3f), most);

    float Lowest() => loads.Count == 0 ? 0f : loads[loads.Count - 1].along;

    public bool Slips => holder >= 0 && loads.Count > 1;

    public void Step(float dt, CaveSkin skin)
    {
        if (Slips)
        {
            length = Mathf.Min(most + 6f, length + Runs * dt);
            foreach (var l in loads) l.along = Mathf.Min(length - 0.1f, l.along + Runs * dt);
        }
        float damp = Mathf.Exp(-0.22f * dt);
        foreach (var l in loads)
        {
            var v = (l.at - l.was) * damp + (l.push - Vector3.up * Pull) * (dt * dt);
            if (v.magnitude > 12f * dt) v = v.normalized * (12f * dt);
            l.was = l.at;
            l.at += v;
            l.push = Vector3.zero;
        }
        for (int turn = 0; turn < Turns; turn++)
            for (int i = 0; i < loads.Count; i++)
            {
                var l = loads[i];
                var from = i == 0 ? over : loads[i - 1].at;
                float far = Mathf.Max(0.05f, l.along - (i == 0 ? Laid : loads[i - 1].along));
                var d = l.at - from;
                float now = d.magnitude;
                if (now <= far || now < 1e-5f) continue;
                d *= (now - far) / now;
                if (i == 0)
                {
                    l.at -= d;
                    continue;
                }
                float share = loads[i - 1].mass / (loads[i - 1].mass + l.mass);
                l.at -= d * share;
                loads[i - 1].at += d * (1f - share);
            }
        Chains(dt, skin);
    }

    void Chains(float dt, CaveSkin skin)
    {
        int n = chain.Length;
        float each = length / (n - 1);
        for (int i = 0; i < n; i++)
        {
            var v = (chain[i] - before[i]) * 0.97f;
            if (v.magnitude > 0.2f) v = v.normalized * 0.2f;
            before[i] = chain[i];
            chain[i] += v + Vector3.down * (Pull * dt * dt);
        }
        for (int turn = 0; turn < 24; turn++)
        {
            for (int i = 0; i + 1 < n; i++)
            {
                var d = chain[i + 1] - chain[i];
                float now = d.magnitude;
                if (now <= each || now < 1e-6f) continue;
                d *= (now - each) / now * 0.5f;
                chain[i] += d;
                chain[i + 1] -= d;
            }
            Pins(each);
        }
        if (skin == null) return;
        for (int i = 0; i < n; i++)
        {
            if (i * each < Laid + 0.1f) continue;
            skin.GatherRound(chain[i].x, chain[i].y, chain[i].z, Thick);
            float into = skin.Deep(chain[i].x, chain[i].y, chain[i].z, Thick);
            if (into <= 0f) continue;
            chain[i] += new Vector3(skin.outX, skin.outY, skin.outZ) * into;
            before[i] = chain[i];
        }
    }

    void Pins(float each)
    {
        chain[0] = tied;
        for (int i = 1; bends && i < chain.Length && i * each <= Laid; i++) chain[i] = tied + (over - tied) * (i * each / Laid);
        foreach (var l in loads)
        {
            float u = l.along / each;
            int i = Mathf.Clamp(Mathf.FloorToInt(u), 0, chain.Length - 2);
            float s = Mathf.Clamp01(u - i);
            var off = l.at - (chain[i] + (chain[i + 1] - chain[i]) * s);
            float w = (1f - s) * (1f - s) + s * s;
            chain[i] += off * ((1f - s) / w);
            chain[i + 1] += off * (s / w);
        }
    }
}
