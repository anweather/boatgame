using System.Collections.Generic;
using UnityEngine;

// Two hands in a cave. A closed hand takes what one looks at if it can be held and reached; one that holds, holds, and one looks about; with both closed one goes where one looks, hand over hand: up, down, along. Both open is falling. At the top one is over the edge, at the foot one stands. An edge at one's feet, looked down on and taken, lets one over it to hang. A torch stays in its hand while the other goes up alone, a hold at a time and only where a foot finds one too; close the torch's own hand on a hold and the torch goes between the teeth.
public sealed class CaveHands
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

    void Reaches(float dt, Vector3 along, bool lone)
    {
        if (left.reaching || right.reaching) return;
        if (along.sqrMagnitude < 0.5f || body.Going)
        {
            still = 0f;
            return;
        }
        var goes = lone ? Other(Torch) : Vector3.Dot(left.to - right.to, along) < 0f ? left : right;
        if (!goes.closed) goes = Other(goes);
        var holds = lone ? goes : Other(goes);
        if (!holds.closed || lone && !Feet() && along.y > 0f)
        {
            still += dt;
            if (Over(along)) still = 0f;
            return;
        }
        float takes = lone ? n.alone : n.handOverHand;
        if (OnRope)
        {
            var rope = holds.rope ?? goes.rope;
            float step = rope.knotted ? CaveRope.Knot : 0.3f, want = rope.Snapped((holds.rope == null ? rope.Nearest(holds.to) : holds.along) - along.y * step);
            var at = rope.At(want);
            if (Mathf.Abs(want - goes.along) > 0.1f && (along.y < 0f || want < Highest() - 0.05f) && Reached(at, Vector3.zero))
            {
                Goes(goes, null, rope, at, rope.knotted ? takes : takes * 1.25f);
                still = 0f;
                return;
            }
        }
        if (Next(goes, holds, along, lone, takes)) still = 0f;
        else still += dt;
        if (Over(along)) still = 0f;
    }

    float Highest()
    {
        float a = left.rope != null ? left.along : float.MaxValue, b = right.rope != null ? right.along : float.MaxValue;
        return Mathf.Min(a, b);
    }

    bool Next(Hand goes, Hand holds, Vector3 along, bool lone, float takes)
    {
        var side = Side();
        var across = Vector3.Cross(Vector3.up, side) * (goes == left ? -1f : 1f);
        if (Mathf.Abs(along.y) < 0.6f) across = Vector3.zero;
        var ideal = holds.to + along * (lone ? 0.36f : Reaching) - across * 0.12f;
        float best = 0.62f;
        CaveGrip to = null;
        var at = ideal;
        foreach (var g in grips)
        {
            if (!g.offered || side.sqrMagnitude > 0.5f && g.side.sqrMagnitude > 0.5f && Vector3.Dot(side, g.side) < -0.2f) continue;
            var p = g.Nearest(ideal);
            float gains = Vector3.Dot(p - holds.to, along), off = (p - ideal).magnitude;
            if (gains < 0.1f || off >= best || (p - goes.to).magnitude < 0.05f || !Reached(p, g.side)) continue;
            best = off;
            to = g;
            at = p;
        }
        if (to == null) return Mounts(goes, holds, along, takes);
        Goes(goes, to, null, at, takes * Mathf.Max(0.7f, (at - goes.to).magnitude / 0.8f));
        return true;
    }

    bool Mounts(Hand goes, Hand holds, Vector3 along, float takes)
    {
        foreach (var r in ropes)
        {
            float s = r.Nearest(holds.to + along * Reaching);
            if (s < r.Laid + 0.05f) continue;
            var p = r.At(r.Snapped(s));
            if (Vector3.Dot(p - holds.to, along) < 0.1f || (p - holds.to).magnitude > 0.9f || !Reached(p, Vector3.zero)) continue;
            Goes(goes, null, r, p, takes);
            return true;
        }
        return false;
    }

    void Climbs(float dt, Vector3 along, bool both)
    {
        var a = left.closed ? left : right;
        var b = left.closed && right.closed ? right : a;
        Vector3 la = a.reaching ? a.at : a.to, lb = b.reaching ? b.at : b.to;
        var mid = (la + lb) * 0.5f;
        var firm = a.reaching ? b : b.reaching ? a : a.to.y < b.to.y ? a : b;
        var side = Side();
        float under = both && along.y > 0.3f ? Mathf.Lerp(Pulled, Pressed, Mathf.Clamp01((still - 0.1f) / 0.7f)) : both && along.y < -0.3f ? Hung : Mathf.Clamp(firm.to.y - body.at.y, 1.45f, Hung);
        var to = new Vector3(mid.x, firm.to.y - under, mid.z) + side * (CaveBody.Round + Off - 0.1f);
        var d = to - body.at;
        float pace = (laden ? n.lonePace : n.ladderPace) * 1.5f, far = d.magnitude;
        if (far < 1e-4f) return;
        var was = body.at;
        body.Drifts(body.at + d * Mathf.Min(1f, Mathf.Min(pace * dt / far, 1f - Mathf.Exp(-dt * 9f))));
        speed = dt > 0f ? (body.at - was) / dt : Vector3.zero;
    }

    void Swings(float dt, Vector3 wish, Vector3 along)
    {
        var up = left.rope != null && (right.rope == null || !right.closed || left.along <= right.along) ? left : right;
        if (up.reaching && Other(up).closed && Other(up).rope != null) up = Other(up);
        var rope = up.rope;
        var hold = rope.At(up.along);
        var load = rope.Of(who) ?? rope.Takes(who, up.along, hold, body.stands ? Vector3.zero : speed, dt);
        float pace = (rope.knotted ? 1f : along.y < 0f ? n.slides / n.ladderPace : n.plainRope) * n.ladderPace;
        load.along = Mathf.MoveTowards(load.along, up.along, pace * dt);
        load.push = new Vector3(wish.x, 0f, wish.z) * CaveRope.Kicks;
        var out2 = new Vector3(body.at.x - load.at.x, 0f, body.at.z - load.at.z);
        if (out2.magnitude > 0.16f) out2 = out2.normalized * 0.16f;
        var to = new Vector3(load.at.x, load.at.y - 1.72f, load.at.z) + out2;
        var was = body.at;
        var d = to - body.at;
        float most = 9f * dt;
        if (d.magnitude > most) d = d.normalized * most;
        body.Drifts(body.at + d);
        speed = dt > 0f ? (body.at - was) / dt : Vector3.zero;
        var off = body.at - was - d;
        if (off.magnitude < 0.003f) return;
        var stopped = new Vector3(body.at.x, body.at.y + 1.72f, body.at.z) - out2;
        load.at = new Vector3(stopped.x, Mathf.Max(load.at.y, stopped.y), stopped.z);
        load.was = load.at - speed * (dt * 0.4f) - new Vector3(off.x, 0f, off.z) * 0.25f;
    }

    void Stretched(float dt)
    {
        float far = 0f;
        var s = Shoulder;
        if (left.Holds) far = Mathf.Max(far, (left.to - s).magnitude);
        if (right.Holds) far = Mathf.Max(far, (right.to - s).magnitude);
        over = far > HoldsBack ? over + dt : 0f;
        if (over < 0.4f) return;
        over = 0f;
        var h = left.Holds && (!right.Holds || (left.to - s).sqrMagnitude > (right.to - s).sqrMagnitude) ? left : right;
        Opens(h);
        h.slipped = true;
    }

    bool Over(Vector3 along)
    {
        if (still < nextTry || along.y <= 0.3f) return false;
        nextTry = still + 0.3f;
        return TopsOut();
    }

    bool TopsOut()
    {
        var side = Side();
        var hold = left.to.y > right.to.y && left.closed || !right.closed ? left : right;
        var way = side.sqrMagnitude > 0.5f ? new Vector3(-side.x, 0f, -side.z) : Vector3.zero;
        if (hold.rope != null && hold.rope.bends) way = new Vector3(hold.rope.tied.x - hold.rope.over.x, 0f, hold.rope.tied.z - hold.rope.over.z).normalized;
        for (int turn = 0; turn < 8; turn++)
        {
            var w = way;
            if (way.sqrMagnitude < 0.5f) w = new Vector3(Mathf.Sin(turn * Mathf.PI / 4f), 0f, Mathf.Cos(turn * Mathf.PI / 4f));
            else if (turn > 2) return false;
            else if (turn > 0) w = new Vector3(way.x * 0.82f + way.z * (turn == 1 ? 0.57f : -0.57f), 0f, way.z * 0.82f - way.x * (turn == 1 ? 0.57f : -0.57f));
            for (float ahead = 0.24f; ahead < Tops + 0.3f; ahead += 0.12f)
            {
                float x = hold.to.x + w.x * ahead, z = hold.to.z + w.z * ahead, floor = body.Under(x, z, hold.to.y + 0.75f, 1.1f);
                if (floor < body.at.y + 0.35f || floor > hold.to.y + 0.6f) continue;
                for (int k = 0; k < 4; k++)
                {
                    float t = k == 0 ? body.tall : k == 1 ? CaveBody.Bent : k == 2 ? CaveBody.Knees : CaveBody.Least;
                    if (t > body.tall || !body.Takes(new Vector3(x, floor, z), t, n.topsOutIn)) continue;
                    foreach (var rope in ropes) rope.Leaves(who);
                    climbs = false;
                    body.held = false;
                    left.slipped = right.slipped = true;
                    Opens(left);
                    Opens(right);
                    return true;
                }
            }
        }
        return false;
    }

    bool LowersOver(Vector3 look)
    {
        if (!body.stands || look.y > -0.5f) return false;
        var h = left.Holds ? left : right.Holds ? right : null;
        if (h == null || h.to.y > body.at.y + 0.35f) return false;
        Vector3 side;
        if (h.rope != null)
        {
            var d = h.to - body.at;
            side = new Vector3(d.x, 0f, d.z).normalized;
        }
        else side = h.grip.side;
        if (side.sqrMagnitude < 0.5f || h.grip != null && h.grip.kind == CaveGrip.Kind.Palm) return false;
        for (float out2 = CaveBody.Round + 0.08f; out2 < 0.5f; out2 += 0.06f)
        {
            float x = h.to.x + side.x * out2, z = h.to.z + side.z * out2, to = h.to.y - Pulled - 0.2f, floor = body.Under(x, z, h.to.y + 0.2f, 1.9f);
            if (floor > h.to.y - 1.2f) continue;
            to = Mathf.Max(to, floor + 0.01f);
            for (int k = 0; k < 3; k++)
            {
                float t = k == 0 ? body.tall : k == 1 ? CaveBody.Bent : CaveBody.Knees;
                if (t > body.tall) continue;
                body.held = true;
                if (body.Takes(new Vector3(x, to, z), t, n.goesOverIn))
                {
                    climbs = true;
                    return true;
                }
                body.held = false;
            }
        }
        return false;
    }
}
