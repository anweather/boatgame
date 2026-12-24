// A simple body in a cave, until a better one comes: it stands, stoops, goes on its knees or its belly as the roof asks, turns its shoulders where it is narrow, wades, swims and dives with one breath, and climbs where a hand takes hold, the torch between its teeth when both do. It asks PassageRock where the rock is, never sticks, and goes back the way it came.
using UnityEngine;

public struct BodyAsks
{
    public float ahead, side, yaw, pitch;
    public bool jump, left, right;
}

public sealed class PassageBody
{
    public const float Tall = 1.72f, Least = 0.42f, Round = 0.24f, Thin = 0.13f, StepUp = 0.45f, Walking = 1.55f, SwimPace = 1f, Breath = 32f, ArmLong = 0.95f, FromRock = 0.42f, FromRope = 0.62f, Afloat = 1.2f, EyeUnder = 0.12f, HurtFrom = 3.2f, LostFrom = 9f, PressedFor = 0.7f, Feels = 2.4f;

    readonly PassageRock rock;
    public Vector3 at, vel, lastAir, lastStood;
    Vector3 pressedAt;
    Vector3 slowFrom;
    WornPassage follows;
    int toward, onward;
    public float high = Tall, turned, breath = Breath, hurt, climbed, gone, pitch, yaw;
    public bool grounded, swims, under, torch, teeth, sinks;
    public int washed;
    public CaveHold holds;
    float along, fell, over, pressed, blocked, slowed, aside;
    readonly Vector3[] trail = new Vector3[24];
    int last;
    bool upward, spent;

    public PassageBody(PassageRock rock, Vector3 at)
    {
        this.rock = rock;
        this.at = lastAir = lastStood = at;
        fell = at.y;
        for (int i = 0; i < trail.Length; i++) trail[i] = at;
    }

    public float Eye => at.y + high - EyeUnder;

    public void Step(float dt, BodyAsks asks)
    {
        while (dt > 0f)
        {
            float part = Mathf.Min(dt, 1f / 60f);
            Part(part, asks);
            dt -= part;
        }
    }

    void Part(float dt, BodyAsks asks)
    {
        yaw = asks.yaw;
        pitch = asks.pitch;
        hurt = Mathf.Max(0f, hurt - dt / 14f);
        teeth = holds != null && torch && (asks.right || over > 0f && teeth);
        if (holds != null) Climbs(dt, asks);
        else if (!Takes(asks))
        {
            float water = rock.WaterAt(at.x, at.y + 0.1f, at.z);
            Presses(dt, asks, water);
            if (sinks || water > PassageRock.Dry && (swims ? water - at.y > 0.35f : water - at.y > Afloat)) Swims(dt, asks, water);
            else Walks(dt, asks, water);
        }
        if (fell - at.y > LostFrom && holds == null) Lost(lastStood);
        Breathes(dt);
    }

    void Presses(float dt, BodyAsks asks, float water)
    {
        bool wades = water > PassageRock.Dry && water - at.y > 0.35f;
        if (sinks && asks.ahead <= 0f) sinks = false;
        float went = Mathf.Sqrt((at.x - pressedAt.x) * (at.x - pressedAt.x) + (at.z - pressedAt.z) * (at.z - pressedAt.z));
        if (sinks || !wades && !under || asks.ahead < 0.5f || went > 0.3f)
        {
            pressed = 0f;
            pressedAt = at;
            return;
        }
        pressed += dt;
        if (pressed < PressedFor) return;
        pressed = 0f;
        sinks = WayBelow(asks.yaw);
    }

    bool WayBelow(float yaw)
    {
        float least = 4.5f;
        bool found = false;
        foreach (var passage in rock.net.passages)
        {
            var points = passage.points;
            var middle = points[points.Length / 2];
            if (rock.WaterAt(middle.at.x, middle.at.y + 0.3f, middle.at.z) < middle.at.y + middle.high) continue;
            for (int i = 0; i < points.Length; i++)
            {
                float far = Vector3.Distance(at, points[i].at + Vector3.up);
                var along = points[Mathf.Min(i + 1, points.Length - 1)].at - points[Mathf.Max(i - 1, 0)].at;
                float with = along.x * Mathf.Sin(yaw) + along.z * Mathf.Cos(yaw);
                if (far >= least || Mathf.Abs(with) < 0.2f * along.magnitude) continue;
                least = far;
                found = true;
                follows = passage;
                onward = with > 0f ? 1 : -1;
                toward = i;
            }
        }
        return found;
    }

    Vector3 Follows()
    {
        while (true)
        {
            var p = follows.points[toward];
            var to = p.at + Vector3.up * (p.high * 0.45f - high * 0.5f) - at;
            if (to.magnitude > 0.6f) return to / to.magnitude;
            toward += onward;
            if (toward >= 0 && toward < follows.points.Length) continue;
            sinks = false;
            return to;
        }
    }

    float Open(Vector3 from, float way, float tilt)
    {
        float cp = Mathf.Cos(tilt), on = 0f;
        var to = new Vector3(Mathf.Sin(way) * cp, Mathf.Sin(tilt), Mathf.Cos(way) * cp);
        while (on < Feels)
        {
            var p = from + to * on;
            float air = rock.Air(p.x, p.y, p.z) - 0.2f;
            if (air < 0.03f) return on;
            on += Mathf.Max(air * 0.8f, 0.05f);
        }
        return Feels;
    }

    float Feeling(BodyAsks asks)
    {
        var from = new Vector3(at.x, at.y + high * 0.5f, at.z);
        float best = pitch, most = -9f;
        for (int k = -5; k <= 5; k++)
        {
            float tilt = pitch + k * 0.22f;
            if (tilt < -1.3f || tilt > 1.3f) continue;
            float open = Open(from, asks.yaw, tilt) - Mathf.Abs(k) * 0.09f;
            if (open <= most) continue;
            most = open;
            best = tilt;
        }
        return best;
    }

    void Lost(Vector3 to)
    {
        at = to;
        fell = to.y;
        vel = Vector3.zero;
        breath = Breath;
        swims = sinks = false;
        washed++;
    }

    static Vector3 Toward(Vector3 from, Vector3 to, float most)
    {
        var way = to - from;
        float m = way.magnitude;
        return m <= most || m < 1e-6f ? to : from + way * (most / m);
    }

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
        foreach (var h in rock.net.holds)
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

    void Walks(float dt, BodyAsks asks, float water)
    {
        swims = false;
        float sy = Mathf.Sin(yaw), cy = Mathf.Cos(yaw), m = Mathf.Sqrt(asks.ahead * asks.ahead + asks.side * asks.side), low = Mathf.Clamp01((high - Least) / (Tall - Least));
        float speed = Walking * (0.27f + 0.73f * low * low) * Mathf.Lerp(1f, 0.32f, turned) * (1f - 0.5f * Mathf.Clamp01(hurt));
        if (water > PassageRock.Dry) speed *= 1f - 0.45f * Mathf.Clamp01((water - at.y) / 0.9f);
        if (m > 1f) speed /= m;
        var want = new Vector3((sy * asks.ahead + cy * asks.side) * speed, vel.y, (cy * asks.ahead - sy * asks.side) * speed);
        want = Slips(dt, want);
        vel = Toward(vel, want, (grounded ? 9f : 2.5f) * dt);
        vel.y = grounded ? 0f : vel.y - 9.8f * dt;
        if (asks.jump && grounded && high > 1.3f)
        {
            vel.y = 3.4f;
            grounded = false;
        }
        var from = at;
        if (!Goes(new Vector3(at.x + vel.x * dt, at.y + vel.y * dt, at.z + vel.z * dt), dt) && !Goes(new Vector3(at.x + vel.x * dt, at.y + vel.y * dt, at.z), dt) && !Goes(new Vector3(at.x, at.y + vel.y * dt, at.z + vel.z * dt), dt) && !Goes(new Vector3(at.x, at.y + vel.y * dt, at.z), dt)) vel = Vector3.zero;
        Frees(dt, new Vector3(sy * asks.ahead + cy * asks.side, 0f, cy * asks.ahead - sy * asks.side), speed);
        gone += Mathf.Sqrt((at.x - from.x) * (at.x - from.x) + (at.z - from.z) * (at.z - from.z));
    }

    Vector3 Slips(float dt, Vector3 want)
    {
        float fast = Mathf.Sqrt(want.x * want.x + want.z * want.z);
        aside = Mathf.MoveTowards(aside, 0f, dt * 0.9f);
        if (fast < 0.1f)
        {
            slowed = aside = 0f;
            slowFrom = at;
            return want;
        }
        slowed += dt;
        if ((at - slowFrom).magnitude > 0.22f)
        {
            slowed = 0f;
            slowFrom = at;
        }
        if (slowed > 0.35f)
        {
            float most = 0.03f;
            slowed = 0f;
            for (int k = -4; k <= 4; k++)
            {
                float turn = k * 0.33f, c = Mathf.Cos(turn), n = Mathf.Sin(turn), x = (want.x * c + want.z * n) / fast, z = (want.z * c - want.x * n) / fast, open = 0f;
                for (int on = 1; on <= 3; on++)
                {
                    float air = Mathf.Min(rock.Air(at.x + x * on * 0.28f, at.y + high * 0.42f, at.z + z * on * 0.28f), rock.Air(at.x + x * on * 0.28f, at.y + high * 0.85f, at.z + z * on * 0.28f));
                    if (air < 0.1f) break;
                    open += Mathf.Min(air, 0.35f);
                }
                open -= Mathf.Abs(k) * 0.02f;
                if (k == 0 || open <= most) continue;
                most = open;
                aside = turn;
            }
        }
        if (aside == 0f) return want;
        float ca = Mathf.Cos(aside), sa = Mathf.Sin(aside);
        return new Vector3(want.x * ca + want.z * sa, want.y, want.z * ca - want.x * sa);
    }

    void Frees(float dt, Vector3 want, float speed)
    {
        if (grounded && (at - trail[last]).magnitude > 0.25f)
        {
            last = (last + 1) % trail.Length;
            trail[last] = at;
            blocked = 0f;
            return;
        }
        float asked = want.magnitude;
        blocked = asked > 0.3f ? blocked + dt : 0f;
        if (blocked < 1.1f) return;
        float most = 0.25f;
        var back = at;
        foreach (var p in trail)
        {
            var to = p - at;
            float m = to.magnitude;
            if (m < 0.06f || m > 1.1f) continue;
            float along = Vector3.Dot(to, want) / (m * asked);
            if (along <= most) continue;
            most = along;
            back = p;
        }
        if (back == at) back = Loose(want / asked);
        at = Toward(at, back, Mathf.Max(speed * 0.6f, 0.5f) * dt);
    }

    Vector3 Loose(Vector3 want)
    {
        var best = at;
        float most = -9f;
        for (int k = 0; k < 16; k++)
            for (int ring = 1; ring <= 2; ring++)
                for (int down = -1; down <= 2; down++)
                {
                    float a = k * 0.3927f, x = Mathf.Sin(a), z = Mathf.Cos(a), good = x * want.x + z * want.z - ring * 0.4f - Mathf.Abs(down) * 0.1f;
                    if (good <= most) continue;
                    var p = at + new Vector3(x * ring * 0.35f, -down * 0.25f, z * ring * 0.35f);
                    if (rock.Air(p.x, p.y + 0.6f, p.z) < Round || rock.Air(p.x, p.y + 0.95f, p.z) < Round || rock.Air(p.x, p.y + 0.3f, p.z) < 0.05f) continue;
                    most = good;
                    best = p;
                }
        return best;
    }

    bool Goes(Vector3 to, float dt)
    {
        float up = Mathf.Min(StepUp, high * 0.5f), tight = Round, mid = Mathf.Max(high * 0.55f, 0.24f);
        bool stoops = false;
        for (int turn = 0; turn < 8; turn++)
        {
            float worst = Round;
            Vector3 push = Vector3.zero;
            for (int part = 0; part < 3; part++)
            {
                float h = part == 0 ? Mathf.Min(up + 0.22f, mid) : part == 1 ? mid : high - 0.2f;
                float asked = Mathf.Min(turn < 2 ? Round : turn < 5 ? 0.18f : 0.145f, high * 0.34f);
                float c = rock.Air(to.x, to.y + h, to.z);
                if (c >= asked) continue;
                var way = rock.Out(to.x, to.y + h, to.z, 0.04f);
                float flat = Mathf.Sqrt(way.x * way.x + way.z * way.z);
                if (flat < 0.75f)
                {
                    stoops |= part == 2 && way.y < 0f;
                    continue;
                }
                float by = asked - c;
                if (c < worst)
                {
                    worst = c;
                    push = new Vector3(way.x / flat, 0f, way.z / flat) * by;
                }
            }
            tight = worst;
            if (push == Vector3.zero) break;
            to += push * 0.6f;
        }
        if (tight < Thin) return false;
        float room = high * 0.5f, start = to.y + (grounded ? Mathf.Min(StepUp, room) : 0.12f);
        if (rock.Air(to.x, start, to.z) < 0.02f) return false;
        bool found = Floor(to.x, start, to.z, grounded ? Mathf.Min(StepUp, room) + 0.35f : 0.2f + Mathf.Max(0f, -vel.y * dt), out float floor);
        if (found && vel.y <= 0f)
        {
            if (!grounded && fell - floor > HurtFrom) hurt = Mathf.Min(2f, (fell - floor) / HurtFrom);
            to.y = floor;
        }
        float head = Head(to.x, to.y + 0.16f, to.z) + 0.16f;
        float fx = vel.x, fz = vel.z, fast = Mathf.Sqrt(fx * fx + fz * fz);
        if (fast > 0.05f && found)
        {
            float ahead = Head(to.x + fx / fast * 0.35f, to.y + 0.3f, to.z + fz / fast * 0.35f) + 0.3f;
            if (ahead > Least + 0.05f) head = Mathf.Min(head, ahead);
        }
        if (head < Least + 0.02f) return false;
        at = to;
        float asks = Mathf.Clamp(stoops ? Mathf.Min(head - 0.07f, high - 0.1f) : head - 0.07f, Least, Tall);
        high = asks < high ? Mathf.MoveTowards(high, asks, 2.6f * dt) : Mathf.MoveTowards(high, asks, 1.1f * dt);
        if (at.y + high > at.y + head) high = Mathf.Max(Least, head - 0.02f);
        turned = Mathf.MoveTowards(turned, Mathf.Clamp01((Round - tight) / 0.06f), 3f * dt);
        if (found && vel.y <= 0f)
        {
            grounded = true;
            fell = at.y;
            if (tight > Round - 0.02f) lastStood = at;
        }
        else
        {
            grounded = false;
            fell = Mathf.Max(fell, at.y);
        }
        return true;
    }

    bool Floor(float x, float y, float z, float down, out float floor)
    {
        float from = y, least = y - down;
        while (y > least)
        {
            float air = rock.Air(x, y, z);
            if (air < 0.012f)
            {
                floor = y;
                return y < from;
            }
            y -= Mathf.Max(air * 0.7f, 0.008f);
        }
        floor = least;
        return false;
    }

    float Head(float x, float y, float z)
    {
        float up = 0f;
        while (up < Tall + 0.2f)
        {
            float air = rock.Air(x, y + up, z);
            if (air < 0.012f) return up;
            up += Mathf.Max(air * 0.7f, 0.01f);
        }
        return up;
    }
}
