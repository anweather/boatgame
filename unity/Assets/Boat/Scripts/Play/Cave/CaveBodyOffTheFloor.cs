using System.Collections.Generic;
using UnityEngine;

// A body in a cave off its floor (CaveBody): heaved up onto a ledge and taken from place to place, falling and landing, let go, drifting in water, hanging by the hands; and where its eyes come to be.
public sealed partial class CaveBody
{
    bool Hoists()
    {
        if (!stands && !swims) return false;
        for (float ahead = 0.2f; ahead < 0.75f; ahead += 0.09f)
        {
            float x = at.x + way.x * ahead, z = at.z + way.z * ahead, most = swims ? water + 0.7f : at.y + GetsUp;
            float floor = Under(x, z, most + 0.2f, most + 0.2f - at.y);
            if (floor < at.y + 0.1f || floor > most) continue;
            var over = new Vector3(x, floor, z);
            for (int k = 0; k < 4; k++)
            {
                float t = k == 0 ? tall : k == 1 ? Bent : k == 2 ? Knees : Least;
                if (t > tall) continue;
                if (Takes(over, t, n.hoistsIn)) return true;
            }
        }
        return false;
    }

    public float Under(float x, float z, float from, float far)
    {
        skin.Gather(x - 0.05f, from - far, z - 0.05f, x + 0.05f, from, z + 0.05f);
        float k = skin.Meets(x, from, z, 0f, -far, 0f);
        return k < 1f ? from - far * k : float.NegativeInfinity;
    }

    public bool Takes(Vector3 to, float t, float takes)
    {
        if (to.y >= at.y)
        {
            for (float raised = 0f; raised < 0.16f; raised += 0.05f)
                if (Goes(new Vector3(at.x, to.y + raised, at.z), new Vector3(to.x, to.y + raised, to.z), t, takes)) return true;
            return false;
        }
        return Goes(new Vector3(to.x, at.y, to.z), to, t, takes);
    }

    bool Goes(Vector3 corner, Vector3 to, float t, float takes)
    {
        if (!Fits(to.x, to.y, to.z, t) || !Fits(corner.x, corner.y, corner.z, t) || !Clears(at, at, t) || !Clears(at, corner, t) || !Clears(corner, to, t)) return false;
        goes.Clear();
        goes.Add(at);
        goes.Add(corner);
        goes.Add(to);
        trail.Clear();
        gone = 0f;
        goesIn = takes;
        goesTall = t;
        if (t < Bent) will = t < Knees ? Least : Knees;
        up = 0f;
        return true;
    }

    bool Clears(Vector3 a, Vector3 b, float t)
    {
        var d = b - a;
        int parts = Mathf.CeilToInt(d.magnitude / 0.05f);
        for (int i = 0; i <= parts; i++)
        {
            var p = parts == 0 ? a : a + d * ((float)i / parts);
            if (!Fits(p.x, p.y, p.z, t)) return false;
        }
        return true;
    }

    void Goes(float dt)
    {
        tall = goesTall;
        gone += dt / goesIn;
        float one = (goes[1] - goes[0]).magnitude, two = (goes[2] - goes[1]).magnitude, s = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(gone)) * (one + two);
        at = s < one ? goes[0] + (goes[1] - goes[0]) * (s / one) : goes[1] + (goes[2] - goes[1]) * Mathf.Clamp01((s - one) / Mathf.Max(two, 1e-4f));
        if (gone < 1f) return;
        at = goes[2];
        goes.Clear();
        stands = !held;
        swims = false;
        top = at.y;
        climbs = Knee;
        up = 0f;
    }

    void Falls(float dt, bool leaps)
    {
        float floor = Rests(at.x, at.y + Lift(tall) + Round, at.z), afloat = water - Floats;
        if (floor < afloat && at.y <= afloat + 0.03f)
        {
            if (!swims && up < -1f) fell = Mathf.Max(0f, (top - at.y) * 0.3f);
            swims = true;
            stands = false;
            up = 0f;
            top = at.y;
            float rise = (afloat - at.y) * Mathf.Min(1f, dt * 4f);
            if (Fits(at.x, at.y + rise, at.z, tall)) at.y += rise;
            return;
        }
        swims = false;
        if (leaps && stands && tall > Bent)
        {
            up = n.leap;
            stands = false;
            top = at.y;
        }
        if (stands && floor > at.y - 0.02f) return;
        if (stands) top = at.y;
        stands = false;
        up -= n.falls * dt;
        top = Mathf.Max(top, at.y);
        float left = up * dt;
        while (Mathf.Abs(left) > 1e-6f)
        {
            float part = Mathf.Clamp(left, -0.08f, 0.08f), y = at.y + part;
            left -= part;
            floor = Rests(at.x, at.y + Lift(tall) + Round, at.z);
            if (part < 0f && floor >= y)
            {
                if (Fits(at.x, floor, at.z, tall)) at.y = floor;
                Lands();
                return;
            }
            if (Fits(at.x, y, at.z, tall))
            {
                at.y = y;
                continue;
            }
            if (Eased(at.x, y, at.z, tall, 0.09f))
            {
                at = new Vector3(tryX, tryY, tryZ);
                continue;
            }
            if (part > 0f)
            {
                up = 0f;
                return;
            }
            Lands();
            return;
        }
    }

    void Lands()
    {
        fell = Mathf.Max(0f, top - at.y);
        if (fell > 0.5f) trail.Clear();
        stands = true;
        up = 0f;
        top = at.y;
        climbs = Knee;
    }

    public void LetsGo()
    {
        held = false;
        stands = false;
        up = 0f;
        top = at.y;
    }

    public bool Drifts(Vector3 to)
    {
        if (to.y < at.y) to.y = Mathf.Min(at.y, Mathf.Max(to.y, Floor(to.x, at.y, to.z, tall)));
        var d = to - at;
        int parts = Mathf.CeilToInt(d.magnitude / 0.05f);
        if (parts == 0) return true;
        d /= parts;
        for (int i = 0; i < parts; i++)
        {
            if (Eased(at.x + d.x, at.y + d.y, at.z + d.z, tall, 0.12f)) at = new Vector3(tryX, tryY, tryZ);
            else if (Eased(at.x + d.x, at.y, at.z + d.z, tall, 0.12f)) at = new Vector3(tryX, tryY, tryZ);
            else if (Fits(at.x, at.y + d.y, at.z, tall)) at.y += d.y;
            else return false;
        }
        top = at.y;
        stands = swims = false;
        return true;
    }

    public void Hangs(float dt)
    {
        went = fell = 0f;
        held = true;
        stands = false;
        float room = Room();
        if (room > tall + 0.04f) tall = Mathf.Min(room - 0.02f, tall + n.risesBy * dt);
        Widths();
        Looks(dt);
    }

    public bool FeetDown()
    {
        float floor = Floor(at.x, at.y, at.z, tall);
        return floor > at.y - 0.06f && floor < at.y + 0.1f;
    }

    public void StandsHere()
    {
        held = false;
        stands = true;
        up = 0f;
        top = at.y;
        climbs = Knee;
        float floor = Floor(at.x, at.y, at.z, tall);
        if (floor > at.y - 0.1f && Fits(at.x, floor, at.z, tall)) at.y = floor;
    }

    void Looks(float dt)
    {
        float sideways = Mathf.Clamp01((Shoulders - free) / (Shoulders - Sideways));
        turned = Mathf.MoveTowards(turned, tall < Knees ? sideways * 0.3f : sideways, dt * 3f);
        float to = at.y + EyeOver, share = 1f - Mathf.Exp(-dt * 13f);
        eyes += (to - eyes) * share;
        eyes = Mathf.Clamp(eyes, at.y + Lift(tall) + Round * 0.5f, at.y + tall - 0.08f);
    }
}
