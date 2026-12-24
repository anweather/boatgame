// Somebody who knows the way: goes from passage to passage through a net with the body's own means, looking where they go, diving, taking hold and climbing where the way asks it; for the tests, that a body can go everywhere it should, and for the films.
using System.Collections.Generic;
using UnityEngine;

public sealed class PassageWalker
{
    public readonly List<Vector3> way = new();
    public readonly List<int> holdAt = new();
    public readonly PassageBody body;
    readonly PassageRock rock;
    public float yaw, pitch, stood, still;
    public int next;

    public PassageWalker(PassageRock rock, PassageBody body)
    {
        this.rock = rock;
        this.body = body;
    }

    public bool Done => next >= way.Count;

    public PassageWalker Through(string name, bool back)
    {
        var hold = rock.net.HoldNamed(name);
        if (hold != null)
        {
            if (hold.fromAbove) back = !back;
            To(back ? hold.over : hold.under);
            holdAt[holdAt.Count - 1] = back ? -1 : 1;
            To(back ? hold.under : hold.over);
            return this;
        }
        var passage = rock.net.Named(name);
        if (passage == null)
        {
            foreach (var hall in rock.net.halls) if (hall.name == name) To(hall.at + Vector3.up * 0.5f);
            return this;
        }
        var points = passage.points;
        for (int i = 0; i < points.Length; i++) To(points[back ? points.Length - 1 - i : i].at + Vector3.up * Mathf.Min(points[back ? points.Length - 1 - i : i].high * 0.4f, 0.8f));
        return this;
    }

    public PassageWalker To(Vector3 at)
    {
        way.Add(at);
        holdAt.Add(0);
        return this;
    }

    public PassageWalker To(float x, float y, float z) => To(new Vector3(x, y, z));

    public BodyAsks Asks(float dt)
    {
        var asks = new BodyAsks { yaw = yaw, pitch = pitch };
        if (Done) return asks;
        if (next > 0 && holdAt[next - 1] != 0) return Climbs(asks, holdAt[next - 1], dt);
        var mine = body.at + Vector3.up * (body.swims ? 0.3f : 0f);
        while (next + 1 < way.Count && holdAt[next] == 0 && Flat(way[next], mine) < (body.swims ? 0.8f : 0.6f) + 0.3f) next++;
        var to = way[next] - mine;
        if (Flat(way[next], mine) < 0.3f || holdAt[next] != 0 && Flat(way[next], mine) < 0.55f)
        {
            next++;
            return asks;
        }
        float flat = Mathf.Sqrt(to.x * to.x + to.z * to.z), want = Mathf.Atan2(to.x, to.z), off = Mathf.Repeat(want - yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
        yaw += Mathf.Clamp(off, -2.2f * dt, 2.2f * dt);
        float tilt = body.swims ? Mathf.Atan2(to.y, flat) : 0f;
        pitch += Mathf.Clamp(tilt - pitch, -1.2f * dt, 1.2f * dt);
        asks.yaw = yaw;
        asks.pitch = pitch;
        asks.ahead = Mathf.Abs(off) < 0.9f ? 1f : 0.15f;
        return asks;
    }

    BodyAsks Climbs(BodyAsks asks, int up, float dt)
    {
        asks.left = true;
        var hold = Nearest();
        float want = Mathf.Atan2(-hold.outward.x, -hold.outward.z), off = Mathf.Repeat(want - yaw + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
        yaw += Mathf.Clamp(off, -2f * dt, 2f * dt);
        pitch += Mathf.Clamp((up > 0 ? 0.5f : -0.75f) - pitch, -1.4f * dt, 1.4f * dt);
        asks.yaw = yaw;
        asks.pitch = pitch;
        asks.ahead = up > 0 ? pitch > -0.3f ? 1f : 0f : pitch < -0.5f ? 1f : 0f;
        var to = up > 0 ? hold.over : hold.under;
        if (body.holds == null && Mathf.Abs(body.at.y - to.y) < 0.8f)
        {
            asks.left = false;
            next++;
        }
        return asks;
    }

    CaveHold Nearest()
    {
        CaveHold best = null;
        float least = float.MaxValue;
        foreach (var h in rock.net.holds)
        {
            float d = Mathf.Min(Vector3.Distance(h.over, body.at), Vector3.Distance(h.under, body.at));
            if (d >= least && body.holds != h) continue;
            least = body.holds == h ? -1f : d;
            best = h;
        }
        return best;
    }

    static float Flat(Vector3 a, Vector3 b) => Mathf.Sqrt((a.x - b.x) * (a.x - b.x) + (a.z - b.z) * (a.z - b.z));
}
