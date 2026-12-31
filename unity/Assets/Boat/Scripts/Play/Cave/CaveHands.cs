using System.Collections.Generic;
using UnityEngine;

// Two hands in a cave. A closed hand takes what one looks at if it can be held and reached; one that holds, holds, and one looks about; with both closed one goes where one looks, hand over hand: up, down, along. Both open is falling. At the top one is over the edge, at the foot one stands. An edge at one's feet, looked down on and taken, lets one over it to hang. A torch stays in its hand while the other goes up alone, a hold at a time and only where a foot finds one too; close the torch's own hand on a hold and the torch goes between the teeth.
public sealed partial class CaveHands
{
    public const float Arm = 0.98f, Hung = 1.86f, Pulled = 1.28f, Pressed = 0.82f, Off = 0.34f, Reaching = 0.44f, Looks = 0.34f, HoldsBack = 1.25f, Tops = 0.62f, Trembles = 0.6f;

    public sealed class Hand
    {
        public bool closed, reaching, slipped;
        public CaveGrip grip;
        public CaveRope rope;
        public float along, took, takes, open;
        public Vector3 at, from, to;
        public bool Holds => closed && !reaching;
    }

    public readonly CaveBody body;
    public readonly CaveBodyNumbers n;
    public readonly Hand left = new(), right = new();
    public readonly int who;
    public List<CaveGrip> grips = new();
    public List<CaveRope> ropes = new();
    public bool climbs, teeth, laden;
    public int torchHand;
    public float tired;
    float still, over, onFoot, nextTry;
    Vector3 speed;

    public CaveHands(CaveBody body, CaveBodyNumbers n, int who)
    {
        this.body = body;
        this.n = n;
        this.who = who;
    }

    public float Trembling => n.tires ? Mathf.Clamp01((tired - Trembles) / (n.slipsAt - Trembles)) : 0f;
    public Vector3 Shoulder => new(body.at.x, body.at.y + Mathf.Max(0.2f, body.tall - 0.28f), body.at.z);
    public bool OnRope => left.closed && left.rope != null || right.closed && right.rope != null;
    public Hand Other(Hand h) => h == left ? right : left;
    Hand Torch => torchHand < 0 ? left : right;

    public void Step(float dt, bool leftDown, bool rightDown, Vector3 look, Vector3 wish)
    {
        look = look.normalized;
        bool both = leftDown && rightDown, lone = torchHand != 0 && !teeth;
        Keeps(left, leftDown, look, dt);
        Keeps(right, rightDown, look, dt);
        if (torchHand != 0 && Torch.closed) teeth = true;
        else if (teeth && !climbs && !left.closed && !right.closed) teeth = false;
        lone = torchHand != 0 && !teeth;
        laden = lone;
        Tires(dt);
        if (body.Going)
        {
            if (climbs) body.Step(dt, Vector3.zero, false, false);
            return;
        }
        if (!left.closed && !right.closed)
        {
            if (climbs) Falls();
            return;
        }
        if (lone) both = Other(Torch).closed;
        var along = Along(look);
        if (!climbs)
        {
            if (LowersOver(look)) return;
            if (!Starts(both, along)) return;
        }
        climbs = true;
        if (both || lone && along.sqrMagnitude > 0f) Reaches(dt, along, lone);
        else still = 0f;
        if (still <= 0f) nextTry = 0.12f;
        if (OnRope) Swings(dt, wish, along);
        else Climbs(dt, along, both);
        body.Hangs(dt);
        Stretched(dt);
        onFoot = body.FeetDown() ? onFoot + dt : 0f;
        if (onFoot > 0f && along.y <= 0f && !left.reaching && !right.reaching) Stands();
    }

    void Falls()
    {
        foreach (var r in ropes) r.Leaves(who);
        climbs = false;
        body.LetsGo();
        body.up = Mathf.Clamp(speed.y, -4f, 2f);
    }

    void Stands()
    {
        foreach (var r in ropes) r.Leaves(who);
        climbs = false;
        still = 0f;
        body.StandsHere();
    }

    void Opens(Hand h)
    {
        h.closed = h.reaching = false;
        h.grip = null;
        h.rope = null;
    }

    void Keeps(Hand h, bool down, Vector3 look, float dt)
    {
        h.open += dt;
        if (!down)
        {
            Opens(h);
            h.slipped = false;
            return;
        }
        if (h.closed)
        {
            if (h.grip != null && !h.grip.offered) Opens(h);
            else Holds(h, dt);
            return;
        }
        if (h.slipped || body.Going) return;
        var eye = body.Eyes;
        float best = 1f;
        CaveGrip grip = null;
        CaveRope rope = null;
        Vector3 at = eye;
        foreach (var g in grips)
        {
            if (!g.offered || g.side.sqrMagnitude > 0.5f && !climbs && Vector3.Dot(eye - g.a, g.side) < -0.05f && eye.y < g.a.y) continue;
            for (float far = 0.4f; far < 2.3f; far += 0.3f)
            {
                var p = g.Nearest(eye + look * far);
                float score = Scores(p, eye, look, h, g.side);
                if (score >= best) continue;
                best = score;
                grip = g;
                rope = null;
                at = p;
            }
        }
        foreach (var r in ropes)
            for (float far = 0.4f; far < 1.7f; far += 0.3f)
            {
                float s = r.Nearest(eye + look * far);
                if (s < r.Laid + 0.05f) continue;
                var p = r.At(r.Snapped(s));
                float score = Scores(p, eye, look, h, Vector3.zero);
                if (score >= best) continue;
                best = score;
                rope = r;
                grip = null;
                at = p;
            }
        if (grip == null && rope == null) return;
        Goes(h, grip, rope, at, 0.16f);
    }

    float Scores(Vector3 p, Vector3 eye, Vector3 look, Hand h, Vector3 side)
    {
        var d = p - eye;
        float far = d.magnitude;
        if (far > 1e-3f && Vector3.Dot(d / far, look) < 0.78f && far > 0.3f) return 9f;
        if (!Reached(p, side)) return 9f;
        var o = Other(h);
        if (o.closed && (o.to - p).magnitude < 0.06f) return 9f;
        return (far > 1e-3f ? 1f - Vector3.Dot(d / far, look) : 0f) * 3f + far * 0.1f;
    }

    bool Open(Vector3 from, Vector3 to, float less)
    {
        var d = to - from;
        float far = d.magnitude;
        return far < 0.2f || body.skin.Free(from, d / far, far - less) > far - less - 0.01f;
    }

    bool Reached(Vector3 p, Vector3 side)
    {
        var s = Shoulder;
        float flat = Mathf.Sqrt((p.x - s.x) * (p.x - s.x) + (p.z - s.z) * (p.z - s.z)), reach = climbs ? Arm : Arm - 0.06f;
        float low = climbs || !body.stands ? s.y : Mathf.Max(body.at.y + 0.45f, Mathf.Min(s.y, p.y + 0.3f));
        if (flat * flat + (p.y - low) * (p.y - low) > reach * reach) return false;
        var from = new Vector3(s.x, low, s.z);
        return Open(from, p, 0.14f) || Open(from, p + side * 0.14f + Vector3.up * 0.09f, 0.02f);
    }

    void Goes(Hand h, CaveGrip grip, CaveRope rope, Vector3 to, float takes)
    {
        h.from = h.closed ? h.at : Shoulder;
        h.closed = h.reaching = true;
        h.grip = grip;
        h.rope = rope;
        h.along = rope == null ? 0f : rope.Snapped(rope.Nearest(to));
        h.to = to;
        h.took = 0f;
        h.takes = takes;
        h.open = 0f;
    }

    void Holds(Hand h, float dt)
    {
        if (h.rope != null) h.to = h.rope.At(h.along);
        else if (h.grip.kind == CaveGrip.Kind.Palm) h.to = h.grip.a;
        if (!h.reaching)
        {
            h.at = h.to;
            return;
        }
        h.took += dt / h.takes;
        float s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(h.took));
        h.at = h.from + (h.to - h.from) * s;
        if (h.took >= 1f) h.reaching = false;
    }

    Vector3 Side()
    {
        var s = Vector3.zero;
        if (left.closed && left.grip != null) s += left.grip.side;
        if (right.closed && right.grip != null) s += right.grip.side;
        return s.sqrMagnitude < 0.01f ? Vector3.zero : s.normalized;
    }

    Vector3 Along(Vector3 look)
    {
        if (OnRope) return Mathf.Abs(look.y) < Looks ? Vector3.zero : new Vector3(0f, Mathf.Sign(look.y), 0f);
        var side = Side();
        var d = look - side * Vector3.Dot(look, side);
        if (side.sqrMagnitude < 0.5f) d = new Vector3(0f, look.y, 0f);
        return d.magnitude < Looks ? Vector3.zero : d.normalized;
    }

    bool Starts(bool both, Vector3 along)
    {
        if (left.reaching || right.reaching) return false;
        if (!body.stands) return true;
        return both && along.y > 0.3f;
    }

    void Tires(float dt)
    {
        if (!n.tires)
        {
            tired = 0f;
            return;
        }
        if (!climbs)
        {
            tired = Mathf.Max(0f, tired - dt / n.restsIn);
            return;
        }
        bool one = left.closed != right.closed;
        float by = 1f / (one ? n.tiresOne : n.tiresBoth);
        if (OnRope) by *= Knots() ? 1f : 1.4f;
        else if (Feet()) by *= n.feetHelp;
        tired += by * dt;
        if (tired < n.slipsAt) return;
        var slips = left.closed && (!right.closed || left.to.y < right.to.y) ? left : right;
        Opens(slips);
        slips.slipped = true;
        tired = one ? n.slipsAt : n.slipsAt - 0.2f;
    }

    bool Knots() => left.rope != null && left.rope.knotted || right.rope != null && right.rope.knotted;

    bool Feet() => left.grip != null && left.grip.Feet || right.grip != null && right.grip.Feet;
}
