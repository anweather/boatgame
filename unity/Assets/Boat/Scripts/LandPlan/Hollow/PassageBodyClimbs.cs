using UnityEngine;

// The simple body in a cave off its feet (PassageBody): its breath, what a hand takes hold of, climbing by it, and swimming.
public sealed partial class PassageBody
{
    void Breathes(float dt)
    {
        float water = rock.WaterAt(at.x, Eye - 0.2f, at.z);
        under = water > PassageRock.Dry && Eye < water;
        if (!under)
        {
            breath = Mathf.Min(Breath, breath + dt * 7f);
            lastAir = at;
            return;
        }
        breath -= dt;
        if (breath > 0f) return;
        Lost(lastAir);
    }

    bool Takes(BodyAsks asks)
    {
        spent &= asks.left || asks.right;
        if (spent || !asks.left && !asks.right) return false;
        float least = float.MaxValue;
        CaveHold best = null;
        var shoulder = new Vector3(at.x, at.y + high * 0.8f, at.z);
        foreach (var h in rock.Net.holds)
        {
            float t = Nearest(h, shoulder), d = Vector3.Distance(shoulder, Vector3.Lerp(h.from, h.to, t));
            bool above = at.y > h.over.y - 0.6f && Vector3.Distance(at, h.over) < 1.4f;
            if (above) d = Mathf.Min(d, 0.5f);
            if (d >= ArmLong) continue;
            d += 0.4f * (1f + h.outward.x * Mathf.Sin(yaw) + h.outward.z * Mathf.Cos(yaw));
            if (d >= least) continue;
            least = d;
            best = h;
            along = above ? 1f : t;
        }
        if (best == null) return false;
        holds = best;
        vel = Vector3.zero;
        over = 0f;
        upward = false;
        swims = false;
        return true;
    }

    static float Nearest(CaveHold h, Vector3 p)
    {
        var way = h.to - h.from;
        return Mathf.Clamp01(Vector3.Dot(p - h.from, way) / Mathf.Max(way.sqrMagnitude, 1e-5f));
    }

    void Climbs(float dt, BodyAsks asks)
    {
        var h = holds;
        if (over > 0f)
        {
            over -= dt / 0.9f;
            var to = upward ? h.over : h.under;
            at = Toward(at, new Vector3(to.x, at.y < to.y ? to.y : at.y, to.z), 1.9f * dt);
            if (at.y < to.y) at.y = Mathf.Min(to.y, at.y + 1.8f * dt);
            high = Mathf.MoveTowards(high, 1.2f, dt * 2f);
            if (over > 0f) return;
            holds = null;
            spent = true;
            fell = at.y;
            return;
        }
        if (!asks.left && !asks.right)
        {
            holds = null;
            fell = at.y;
            return;
        }
        bool both = asks.left && asks.right;
        float pull = 0.45f + 1.1f * Mathf.Abs(Mathf.Repeat(climbed / 0.45f, 2f) - 1f), rate = (both ? 0.7f : 0.48f) * pull, way = pitch < -0.45f ? -1f : 1f;
        float by = asks.ahead * way * rate * dt;
        climbed += Mathf.Abs(by);
        along += by / h.Length;
        if (along >= 1f && by > 0f)
        {
            upward = true;
            over = 1f;
        }
        else if (along <= 0f && by < 0f)
        {
            upward = false;
            over = 1f;
        }
        along = Mathf.Clamp01(along);
        var on = Vector3.Lerp(h.from, h.to, along) + h.outward * (h.rope ? FromRope : FromRock);
        var want = new Vector3(on.x, on.y - 0.95f, on.z);
        at = Toward(at, want, 2.4f * dt);
        high = Mathf.MoveTowards(high, 1.55f, dt * 1.5f);
    }

    void Swims(float dt, BodyAsks asks, float water)
    {
        if (!swims)
        {
            float eye = Eye;
            high = 0.6f;
            at.y = eye - high + EyeUnder;
            swims = true;
            vel.y *= 0.3f;
        }
        grounded = false;
        bool feels = asks.ahead > 0f && under && Mathf.Abs(pitch) < 0.6f;
        float goes = feels ? Feeling(asks) : pitch, cp = Mathf.Cos(goes), sp = Mathf.Sin(goes), sy = Mathf.Sin(yaw), cy = Mathf.Cos(yaw);
        bool dives = Eye < water - 0.15f || asks.ahead > 0f && pitch < -0.35f;
        var want = new Vector3(sy * (dives ? cp : 1f) * asks.ahead + cy * asks.side, dives ? sp * asks.ahead : 0f, cy * (dives ? cp : 1f) * asks.ahead - sy * asks.side) * (feels ? SwimPace * 1.3f : SwimPace);
        if (asks.jump) want.y += 0.8f;
        float lift = dives ? feels ? 0f : asks.ahead > 0f ? 0.12f : 0.55f : Mathf.Clamp((water + 0.1f - Eye) * 3f, -1f, 1f);
        want.y += lift;
        if (sinks)
        {
            want = Follows() * SwimPace * 1.25f;
        }
        vel = Toward(vel, want, 2.6f * dt);
        var next = at + vel * dt;
        if (!sinks && Eye + vel.y * dt > water + 0.12f) next.y = Mathf.Min(next.y, Mathf.Max(at.y, water + 0.12f - high + EyeUnder));
        float mid = high * 0.5f;
        for (int turn = 0; turn < 3; turn++)
        {
            float c = rock.Air(next.x, next.y + mid, next.z);
            if (c >= 0.27f) break;
            next += rock.Out(next.x, next.y + mid, next.z, 0.05f) * (0.27f - c);
        }
        gone += Vector3.Distance(at, next);
        at = next;
        fell = at.y;
        if (!sinks && Floor(at.x, at.y + 0.3f, at.z, 1.4f, out float floor) && water - floor < Afloat - 0.12f && rock.Air(at.x, floor + 1f, at.z) > 0.1f)
        {
            float eye = Eye;
            at.y = floor;
            high = Mathf.Clamp(eye - floor + EyeUnder, Least, Tall);
            swims = false;
            grounded = true;
        }
    }
}
