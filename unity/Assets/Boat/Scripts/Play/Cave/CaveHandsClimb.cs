using System.Collections.Generic;
using UnityEngine;

// Two hands in a cave that climb (CaveHands): which hand goes on and to what, how the body follows, swinging on a rope, the top gone over and an edge let down from.
public sealed partial class CaveHands
{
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
