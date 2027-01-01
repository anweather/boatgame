// Where a person can stand on a plank walk and what happens to one who steps off (brief 700): its floors as plain four-sided pieces, closed under the gaps so that no foot is caught between board and rock; the edge holds a walker who only strays and lets go of one who means it; whoever goes over falls clear of the rock into deep water, comes up, swims to the landing and climbs out. Two on the boards make room for each other, one by the rock and one at the edge.
using System.Collections.Generic;
using UnityEngine;

public enum PlankIs { Walks, Falls, Swims }

public struct PlankFloor
{
    public Vector2 a, b, c, d;
    public float from, to;
    public bool open, landing;
}

public sealed class PlankFeet
{
    public const float FromTheRock = 0.26f, OverTheEdge = 0.06f, Rung = 0.5f;

    public readonly List<PlankFloor> floors = new();
    public float shoreFrom, shoreEvery;
    public float[] shore = new float[0];

    public static PlankFloor Piece(Vector3 innerA, Vector3 innerB, Vector3 outerB, Vector3 outerA, bool open, bool landing = false) => new()
    {
        a = new Vector2(innerA.x, innerA.z), b = new Vector2(innerB.x, innerB.z), c = new Vector2(outerB.x, outerB.z), d = new Vector2(outerA.x, outerA.z), from = innerA.y, to = innerB.y, open = open, landing = landing,
    };

    public void Lay(PlankWalk walk)
    {
        for (float s = 0f; s < walk.length - 0.01f; s += Rung)
        {
            float e = Mathf.Min(s + Rung, walk.length);
            foreach (var f in walk.footholds)
            {
                if (s < f.from && e > f.from) e = f.from;
                if (s >= f.from && s < f.to) e = f.to;
            }
            float m = (s + e) * 0.5f, ya = walk.Tread(walk.Hewn(m) ? m : s + 0.01f), yb = walk.Tread(walk.Hewn(m) ? m : e - 0.01f);
            floors.Add(Piece(walk.line.Place(s, ya, walk.Inner(s) + FromTheRock), walk.line.Place(e, yb, walk.Inner(e) + FromTheRock), walk.line.Place(e, yb, walk.Outer(e) + OverTheEdge), walk.line.Place(s, ya, walk.Outer(s) + OverTheEdge), true));
            s = e - Rung;
        }
        Room(walk, walk.niche);
        Room(walk, walk.hollow);
    }

    void Room(PlankWalk walk, PlankRoom room)
    {
        float s0 = room.along - room.half + 0.2f, s1 = room.along + room.half - 0.2f, back = walk.rock.Face(room.along, room.up + 0.5f) - room.deep + 0.3f, y = walk.Tread(room.along);
        floors.Add(Piece(walk.line.Place(s0, y, back), walk.line.Place(s1, y, back), walk.line.Place(s1, y, walk.Inner(s1) + FromTheRock + 0.1f), walk.line.Place(s0, y, walk.Inner(s0) + FromTheRock + 0.1f), false));
    }

    static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);

    static bool Within(PlankFloor f, Vector2 p)
    {
        float turned = Side(f.a, f.b, f.c) >= 0f ? 1f : -1f, Slack = -0.004f;
        return Side(f.a, f.b, p) * turned >= Slack && Side(f.b, f.c, p) * turned >= Slack && Side(f.c, f.d, p) * turned >= Slack && Side(f.d, f.a, p) * turned >= Slack;
    }

    public static float Up(PlankFloor f, Vector2 p)
    {
        Vector2 way = f.b - f.a;
        return Mathf.Lerp(f.from, f.to, Mathf.Clamp01(Vector2.Dot(p - f.a, way) / Mathf.Max(way.sqrMagnitude, 1e-6f)));
    }

    public int Under(Vector2 p, float level, float reach = 0.62f)
    {
        int best = -1;
        float high = float.MinValue;
        for (int k = 0; k < floors.Count; k++)
        {
            var f = floors[k];
            if (Mathf.Min(f.from, f.to) > level + reach || Mathf.Max(f.from, f.to) < level - reach || !Within(f, p)) continue;
            float y = Up(f, p);
            if (y <= high || Mathf.Abs(y - level) > reach) continue;
            high = y;
            best = k;
        }
        return best;
    }

    public int LandingBy(Vector2 p, float within)
    {
        for (int k = 0; k < floors.Count; k++)
        {
            var f = floors[k];
            if (f.landing && ((f.a + f.b + f.c + f.d) * 0.25f - p).magnitude < within) return k;
        }
        return -1;
    }

    public float Shore(float along)
    {
        if (shore.Length < 2) return -1000f;
        float k = Mathf.Clamp((along - shoreFrom) / shoreEvery, 0f, shore.Length - 1.001f);
        int i = Mathf.FloorToInt(k);
        return Mathf.Lerp(shore[i], shore[i + 1], k - i);
    }
}

public sealed class PlankBody
{
    public const float Pace = 1.5f, Hurry = 2.4f, SwimPace = 1.35f, Dares = 0.45f, StepsOut = 1.5f, Falls = 9.81f, Fastest = 26f, Stride = 0.68f, Wide = 0.62f, Beside = 0.85f, Hauls = 2.6f;

    public PlankIs state;
    public Vector3 at, going;
    public float dares, stepped, fallen, turned, deepest;
    public bool lands, left, holds;
    public int on = -1, splashes, falls;

    public void Stand(PlankFeet feet, Vector3 place)
    {
        at = place;
        going = Vector3.zero;
        state = PlankIs.Walks;
        dares = 0f;
        on = feet.Under(new Vector2(place.x, place.z), place.y, 1.2f);
        if (on >= 0) at.y = PlankFeet.Up(feet.floors[on], new Vector2(place.x, place.z));
    }

    public void Step(float seconds, PlankFeet feet, PlankLine line, Vector2 wish, float share, float presses, PlankBody other)
    {
        lands = false;
        if (state == PlankIs.Walks) Walks(seconds, feet, line, wish, share, presses, other);
        else if (state == PlankIs.Falls) Drops(seconds);
        else Swims(seconds, feet, line, wish);
    }

    void Walks(float seconds, PlankFeet feet, PlankLine line, Vector2 wish, float share, float presses, PlankBody other)
    {
        var p = new Vector2(at.x, at.z);
        Vector2 out_ = line.Seaward(line.Near(at).x), move = wish * (share * seconds);
        if (on >= 0 && feet.floors[on].open) move += out_ * (presses * seconds);
        if (other != null && other.state == PlankIs.Walks) move += Aside(other, out_, seconds);
        float far = move.magnitude;
        if (far < 1e-6f)
        {
            dares = Mathf.Max(0f, dares - seconds);
            return;
        }
        var to = p + move;
        int next = feet.Under(to, at.y);
        if (next < 0)
        {
            var here = feet.floors[Mathf.Max(on, 0)];
            Vector2 side = (here.c - here.d).normalized;
            bool outward = Vector2.Dot(move, out_) > 0f;
            if (here.open && outward && wish.magnitude > 0.1f && Vector2.Dot(wish.normalized, out_) > 0.6f)
            {
                dares += seconds;
                if (dares > Dares)
                {
                    Off(out_, wish);
                    return;
                }
            }
            for (int k = 0; k < 3 && next < 0; k++)
            {
                Vector2 slid = k == 0 ? side * Vector2.Dot(move, side) : k == 1 ? side * Vector2.Dot(move, side) + out_ * (outward ? -0.02f : 0.02f) : out_ * (outward ? -0.02f : 0.02f);
                to = p + slid;
                next = feet.Under(to, at.y);
            }
            if (next < 0) return;
        }
        else dares = Mathf.Max(0f, dares - seconds);
        on = next;
        stepped += (to - p).magnitude;
        if (stepped > Stride)
        {
            stepped -= Stride;
            lands = true;
            left = !left;
        }
        float y = PlankFeet.Up(feet.floors[next], to);
        at = new Vector3(to.x, at.y + (y - at.y) * Mathf.Min(1f, seconds * 14f), to.y);
    }

    Vector2 Aside(PlankBody other, Vector2 out_, float seconds)
    {
        var away = new Vector2(at.x - other.at.x, at.z - other.at.z);
        if (away.magnitude > Beside || Mathf.Abs(at.y - other.at.y) > 1f) return Vector2.zero;
        float side = Vector2.Dot(away, out_), short_ = Wide - Mathf.Abs(side);
        return short_ <= 0f ? Vector2.zero : out_ * ((side >= 0f ? 1f : -1f) * Mathf.Min(short_ * 0.5f, 1.1f * seconds));
    }

    void Off(Vector2 out_, Vector2 wish)
    {
        state = PlankIs.Falls;
        going = new Vector3(out_.x * StepsOut + wish.x * 0.4f, 0.6f, out_.y * StepsOut + wish.y * 0.4f);
        dares = 0f;
        fallen = 0f;
        falls++;
    }

    void Drops(float seconds)
    {
        fallen += seconds;
        going.y = Mathf.Max(going.y - Falls * seconds, -Fastest);
        at += going * seconds;
        if (at.y > 0f) return;
        state = PlankIs.Swims;
        splashes++;
        deepest = 0f;
        going = new Vector3(going.x * 0.3f, going.y * 0.5f, going.z * 0.3f);
    }

    void Swims(float seconds, PlankFeet feet, PlankLine line, Vector2 wish)
    {
        float rises = (-0.12f - at.y) * 2.2f;
        going.y += (rises - going.y) * Mathf.Min(1f, seconds * 1.9f);
        var pull = wish.magnitude > 0.01f ? wish.normalized * SwimPace : Vector2.zero;
        going.x += (pull.x - going.x) * Mathf.Min(1f, seconds * 1.6f);
        going.z += (pull.y - going.z) * Mathf.Min(1f, seconds * 1.6f);
        at += going * seconds;
        deepest = Mathf.Min(deepest, at.y);
        var near = line.Near(at);
        float shore = feet.Shore(near.x) + 0.45f;
        if (near.y < shore)
        {
            var kept = line.Place(near.x, at.y, shore);
            at = kept;
        }
        int landing = at.y > -0.8f && wish.magnitude > 0.1f ? feet.LandingBy(new Vector2(at.x, at.z), Hauls) : -1;
        if (landing < 0) return;
        var f = feet.floors[landing];
        var m = (f.a + f.b + f.c + f.d) * 0.25f;
        at = new Vector3(m.x, f.from, m.y);
        on = landing;
        going = Vector3.zero;
        state = PlankIs.Walks;
    }
}
