using System.Collections.Generic;
using UnityEngine;

// In by two leading marks (#1571, D61: the near isle's tern and red fish): the core's raft under its woven sail brought in from sea in a steady wind from any side, by a helm that knows nothing but the two bearings a crew can see: it holds the near mark under the far one, and where the near one stands to a side it turns that way until they meet, and turns the more the longer they will not (the raft slides downwind: the bow is held up of the line until the marks stay together). How far aside of the line it crosses the reef, and the shallowest water it sails over; and for a crew that steers for the far mark alone the same. The place is handed in: its own frame (x aside, y out to sea), its ground's height there, its marks and where the reef lies.
public static partial class QuickRun
{
    public sealed class Marks
    {
        public bool across, touched;
        public float off, least, time, apart;
        public string line;
    }

    public const float MarksTurn = 12f, MarksLean = 0.1f, MarksNear = 3f, MarksMost = 600f, MarksTurnMost = 65f, RaftDraws = 0.55f, RaftHalf = 1.8f;

    static float BearingOf(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

    public sealed class MarkedWay
    {
        public System.Func<Vector2, Vector2> toWorld, toWay;
        public System.Func<Vector2, float> ground;
        public Vector2 far, near;
        public float reefAt, inside;
    }

    public static Marks InByTheMarks(MarkedWay way, float aside, float out_, float windOff, float wind, bool byTheMarks)
    {
        Vector3 At(Vector2 local)
        {
            var p = way.toWorld(local);
            return new Vector3(p.x, 0f, p.y);
        }
        Vector3 tern = At(way.far), fish = At(way.near), from = At(new Vector2(aside, out_));
        SwellSaid(out var w);
        float inward = BearingOf(At(new Vector2(0f, 200f)), At(Vector2.zero));
        w.windToward = new Vector2(Mathf.Sin((inward + windOff) * Mathf.Deg2Rad), Mathf.Cos((inward + windOff) * Mathf.Deg2Rad));
        w.windStrength = wind;
        w.gusts = 0f;
        var sea = new OpenSea(new SeaWaves());
        var boat = Afloat(Craft.RaftWoven, sea, from, BearingOf(from, tern));
        boat.wind = w.Wind;
        boat.LayOnSea();
        var m = new Marks { least = float.MaxValue };
        var track = Vector3.zero;
        float was = out_, wasAside = aside, lean = 0f;
        for (float t = 0f; t < MarksMost; t += Dt)
        {
            var p = boat.body.position;
            float steer = BearingOf(p, tern), apart = Mathf.DeltaAngle(steer, BearingOf(p, fish));
            if (byTheMarks)
            {
                if (Mathf.Abs(apart) < MarksNear) lean = Mathf.Clamp(lean + MarksLean * apart * Dt, -MarksTurnMost, MarksTurnMost);
                steer += Mathf.Clamp(MarksTurn * apart + lean, -MarksTurnMost, MarksTurnMost);
            }
            Helm(boat, p + Quaternion.Euler(0f, steer, 0f) * Vector3.forward * 100f, ref track);
            boat.Tick(Dt);
            m.time = t;
            var l = way.toWay(new Vector2(boat.body.position.x, boat.body.position.z));
            for (int k = -1; k <= 1; k++) m.least = Mathf.Min(m.least, -way.ground(way.toWorld(new Vector2(l.x + k * RaftHalf, l.y))));
            if (l.y > way.reefAt)
            {
                (was, wasAside) = (l.y, l.x);
                if (l.y > out_ + 200f) break;
                continue;
            }
            m.off = Mathf.Lerp(wasAside, l.x, (was - way.reefAt) / Mathf.Max(1e-4f, was - l.y));
            m.apart = apart;
            m.across = true;
            if (l.y > way.inside) continue;
            break;
        }
        m.touched = m.least < RaftDraws;
        m.line = string.Format(Inv, "from {0:0} m out and {1:0} m to the {2}, the wind {3:0} degrees off dead astern at level {4:0.0}, {5}: {6}, the shallowest water {7:0.0} m{8}", out_, Mathf.Abs(aside), aside < 0f ? "left" : "right", windOff, wind, byTheMarks ? "the near mark kept under the far one" : "steered for the far mark alone",
            m.across ? string.Format(Inv, "over the reef's line {0:0.0} m from the gap's middle after {1:0} s", m.off, m.time) : "never in", m.least, m.touched ? ", TOUCHED" : "");
        return m;
    }
}
