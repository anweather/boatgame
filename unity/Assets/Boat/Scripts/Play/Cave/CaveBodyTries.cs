using System.Collections.Generic;
using UnityEngine;

// How a body in a cave finds its next step (CaveBody): tried ahead, lower, higher and to either side of what stops it, what it does when it is stuck, and the way back it remembers.
public sealed partial class CaveBody
{
    bool Eased(float x, float y, float z, float t, float most)
    {
        tryX = x;
        tryY = y;
        tryZ = z;
        float from = y + Lift(t) + Round, to = y + t - Round;
        Near(x, from, to, z);
        for (int turn = 0; turn < 10; turn++)
        {
            float worst = skin.Deep(tryX, from, to, tryZ, Round), ox = skin.outX, oz = skin.outZ, side = Mathf.Sqrt(ox * ox + oz * oz);
            if (worst <= Tight * 0.5f) return true;
            if (side < 0.2f) return false;
            float by = (worst + 0.0005f) / Mathf.Max(side, 0.45f);
            tryX += ox / side * by;
            tryZ += oz / side * by;
            if ((tryX - x) * (tryX - x) + (tryZ - z) * (tryZ - z) > most * most) return false;
        }
        return Fits(tryX, y, tryZ, t);
    }

    enum Said { Went, Walled, Low, Edge, High }

    Said Tries(float dx, float dz)
    {
        float step = Mathf.Sqrt(dx * dx + dz * dz), x = at.x + dx, z = at.z + dz, crown = at.y + tall - Round;
        if (Eased(x, at.y, z, tall, Part * 1.6f) && Forward(dx, dz, step) && Poses(tryX, crown, tryZ))
        {
            var said = Goes(dx, dz, step);
            if (said != Said.High && said != Said.Low) return said;
        }
        if (pushes > 0.15f && looked % 5 != 0 && (ways - way).sqrMagnitude < 1e-4f)
        {
            needs = needed;
            return stopped;
        }
        ways = way;
        needed = 0f;
        stopped = Lower(x, z, dx, dz, step, crown);
        needed = needs;
        return stopped;
    }

    Said stopped;
    Vector3 ways;
    float needed;

    Said Lower(float x, float z, float dx, float dz, float step, float crown)
    {
        var how = Said.Walled;
        float low = Lowest();
        for (float h = crown; h > low - 1e-4f; h -= 0.05f)
        {
            if (!Eased(x, h - Least + Round, z, Least, Part * 1.6f) || !Forward(dx, dz, step) || !Poses(tryX, h, tryZ)) continue;
            var said = Goes(dx, dz, step);
            if (said == Said.High || said == Said.Edge)
            {
                how = said;
                h = Mathf.Min(h, hereLow);
                continue;
            }
            return said;
        }
        return how;
    }

    bool Forward(float dx, float dz, float step) => (tryX - at.x) * dx + (tryZ - at.z) * dz > step * step * 0.12f;

    Said Goes(float dx, float dz, float step)
    {
        float y = at.y, to = hereY, t = hereTall;
        bool over = to < y - Knee;
        if (swims && to < water - Floats)
        {
            to = y;
            over = false;
            t = Mathf.Min(Upright, tall);
            if (!Fits(tryX, to, tryZ, t)) return Said.Walled;
        }
        else if (over)
        {
            if (stands && !Safe(tryX, y, tryZ, to, dx / step, dz / step)) return Said.Edge;
            to = y;
            t = tall;
            if (!Fits(tryX, to, tryZ, t)) return Said.Walled;
        }
        else if (!stands && !swims)
        {
            to = Mathf.Max(y, to);
            t = Mathf.Min(t, tall);
            if (!Fits(tryX, to, tryZ, t)) return Said.Walled;
        }
        if (to - y > climbs || stands && y - to > climbs) return Said.High;
        if (to + t < water + Air) return Said.Walled;
        if (t < tall - 0.02f)
        {
            needs = Mathf.Max(needs, t);
            return Said.Low;
        }
        float moved = Mathf.Sqrt((tryX - at.x) * (tryX - at.x) + (tryZ - at.z) * (tryZ - at.z));
        float gives = Mathf.Max(Least, Mathf.Min(tall, t - 0.001f));
        if (!Fits(tryX, to, tryZ, gives)) return Said.Walled;
        tall = gives;
        climbs = Mathf.Clamp(climbs + moved * Steep - Mathf.Abs(to - y), 0f, Knee);
        at = new Vector3(tryX, to, tryZ);
        Trails();
        return Said.Went;
    }

    readonly List<Vector4> trail = new();
    float backed;

    void Trails()
    {
        if (trail.Count > 0)
        {
            var last = trail[trail.Count - 1];
            if ((last.x - at.x) * (last.x - at.x) + (last.y - at.y) * (last.y - at.y) + (last.z - at.z) * (last.z - at.z) < 0.0016f) return;
        }
        for (int i = 0; i < trail.Count - 4; i++)
        {
            float dx = trail[i].x - at.x, dy = trail[i].y - at.y, dz = trail[i].z - at.z;
            if (dx * dx + dy * dy + dz * dz > 0.0016f || Mathf.Abs(trail[i].w - tall) > 0.08f) continue;
            trail.RemoveRange(i + 1, trail.Count - i - 1);
            return;
        }
        if (trail.Count > 1200) trail.RemoveRange(0, 400);
        trail.Add(new Vector4(at.x, at.y, at.z, tall));
    }

    bool Behind()
    {
        for (int i = trail.Count - 1; i >= 0; i--)
        {
            float dx = trail[i].x - at.x, dz = trail[i].z - at.z, d = Mathf.Sqrt(dx * dx + dz * dz);
            if (d < 0.16f || (trail.Count - i) * Part < retreat && i > 0 || dx * way.x + dz * way.z < d * 0.6f) continue;
            backTo = i;
            retreat = Mathf.Min(6f, retreat * 1.8f);
            easy = 0f;
            return true;
        }
        return false;
    }

    int backTo = -1;
    float retreat = 0.16f, easy;

    bool Backs(float far)
    {
        if (backTo < 0 || backTo >= trail.Count)
        {
            backTo = -1;
            if (!Behind()) return false;
        }
        backed += far;
        while (backed > 0f && trail.Count > backTo)
        {
            var last = trail[trail.Count - 1];
            float dx = last.x - at.x, dy = last.y - at.y, dz = last.z - at.z;
            if (dx * dx + dz * dz > 0.04f || Mathf.Abs(dy) > 0.6f)
            {
                trail.Clear();
                break;
            }
            backed -= Mathf.Sqrt(dx * dx + dz * dz);
            at = new Vector3(last.x, last.y, last.z);
            tall = last.w;
            trail.RemoveAt(trail.Count - 1);
        }
        climbs = Knee;
        if (tall < Bent) will = Mathf.Min(will, tall < Knees ? Least : Knees);
        if (trail.Count <= backTo) backTo = -1;
        return true;
    }

    float needs, ahead;

    bool Safe(float x, float y, float z, float under, float dx, float dz)
    {
        if (water > y - 0.9f && under < water - 0.5f) return true;
        if (under < y - GetsUp) return false;
        return Under5(x + dx * 0.25f, y + 0.2f, z + dz * 0.25f) > under - 0.3f;
    }
}
