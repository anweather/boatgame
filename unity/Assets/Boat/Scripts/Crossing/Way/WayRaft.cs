using UnityEngine;

// The raft on a passage: she goes at her fair-weather pace, a little quicker and slower as the wind does, the sea she floats on carries her, and her bow never stays where it was put: it creeps off, slowly, now to one side and now to the other, by the seed and the clock, half as fast with somebody's mind on the helm and twice as fast with nobody's. A friend at the helm holds the heading he was last shown, by the feel of the swell, and loses a little of it as the hours go, so that somebody still has to look up.
public static class WayRaft
{
    public struct Settings
    {
        public float turns, creeps, minded, left, friendTurns, friendOff, friendLoses;

        public static Settings Usual => new Settings { turns = 9f, creeps = 1f, minded = 0.5f, left = 2f, friendTurns = 2f, friendOff = 3f, friendLoses = 0.3f };
    }

    public struct State
    {
        public Vector2 at;
        public float heading, seconds, run, shown;
        public bool friend;
    }

    public struct Hands
    {
        public float helm;
        public bool busy;
    }

    const float Slow = 7400f, Middle = 1700f, Fast = 330f, SlowBy = 66f, MiddleBy = 24f, FastBy = 5f;

    static float Rate(WayPassage p, float seconds, float period, float by, int what)
    {
        float w = 2f * Mathf.PI / period;
        return by * w * Mathf.Cos(w * seconds + p.Draw(what) * 2f * Mathf.PI);
    }

    public static float Creep(WayPassage p, float seconds) => Rate(p, seconds, Slow, SlowBy, 40) + Rate(p, seconds, Middle, MiddleBy, 41) + Rate(p, seconds, Fast, FastBy, 42);

    public static float Speed(WayPassage p, float seconds) => BoatPace.Raft * p.Quick(seconds);

    static float Toward(float from, float to, float most) => from + Mathf.Clamp(Mathf.DeltaAngle(from, to), -most, most);

    public static State Begin(WayPassage p) => new State { at = p.start, heading = p.bearing, shown = p.bearing };

    public static State Step(State was, Hands hands, WayPassage p, Settings by, float dt)
    {
        var next = was;
        float creep = Creep(p, was.seconds) * by.creeps * dt, swell = WayPassage.Bearing(Swells.Far(p.seed, 9000.0 * p.number + was.seconds).toward), then = WayPassage.Bearing(Swells.Far(p.seed, 9000.0 * p.number + was.seconds + dt).toward);
        if (was.friend)
        {
            next.shown = was.shown + Mathf.DeltaAngle(swell, then) + creep * by.friendLoses;
            float wants = next.shown + by.friendOff * Mathf.Sin(was.seconds * 2f * Mathf.PI / 410f);
            next.heading = Toward(was.heading + creep * by.minded, wants, by.friendTurns * dt);
        }
        else next.heading = was.heading + creep * (hands.busy ? by.left : by.minded) + hands.helm * by.turns * dt;
        next.heading = Mathf.Repeat(next.heading, 360f);
        float speed = Speed(p, was.seconds);
        next.at = was.at + (WayPassage.Way(next.heading) * speed + p.currents.Stream(was.at)) * dt;
        next.run = was.run + speed * dt;
        next.seconds = was.seconds + dt;
        return next;
    }
}
