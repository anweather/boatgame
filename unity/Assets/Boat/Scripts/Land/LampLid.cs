using UnityEngine;

// The lid of a lamp with a lid (GLOSSARY: lidded lamp; brief 331) and the hand on it. The hand closed on the lid while one looks out turns it over for as long as it stays closed: that is a wink. Closed while one looks at the lamp itself it leaves the lid as it put it, open or shut. A squeeze shorter than Least still shows as one of Least, so no wink is lost between two pictures. How the flame fares: water drowns it, rain does not reach it behind its horn, and a fire or a burning torch lights it again.
public static class LampLid
{
    public const float Turns = 0.06f, Least = 0.1f, LooksAtIt = 32f;

    public struct State
    {
        public float open, since;
        public bool rests, held, up;

        public bool Shows => open > 0.5f;
    }

    public static State Begin(bool open) => new State { open = open ? 1f : 0f, rests = open, up = open, since = Least };

    public static State Step(State was, bool hand, bool looksAtIt, float dt)
    {
        var next = was;
        next.since = was.since + dt;
        if (hand && !was.held)
        {
            next.held = true;
            next.up = !was.rests;
            next.since = 0f;
            if (looksAtIt) next.rests = next.up;
        }
        else if (!hand && was.held && next.since >= Least)
        {
            next.held = false;
            next.up = next.rests;
        }
        next.open = Mathf.MoveTowards(was.open, next.up ? 1f : 0f, dt / Turns);
        return next;
    }

    public static bool LooksAt(Vector3 eye, Vector3 look, Vector3 lamp) => Vector3.Angle(look, lamp - eye) < LooksAtIt;

    public static float Burns(float flame, float lampHigh, float seaHigh, bool atAFire) => Torches.Drowned(lampHigh, seaHigh) ? 0f : atAFire ? 1f : flame;
}
