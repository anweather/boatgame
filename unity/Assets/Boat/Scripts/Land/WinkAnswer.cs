using UnityEngine;

// Somebody at a window with a lamp of their own, who answers three winks with three (brief 331) and anything else with nothing. A wink is a light that changes for less than LongFrom and changes back; three of them and then a while with none is what they wait for, whether the lamp out there winks its light or its dark. They take a moment to find the lid, and look again when they are done.
public static class WinkAnswer
{
    public const int Three = 3;
    public const float LongFrom = 1f, Settled = 1.6f, FindsTheLid = 0.7f, Up = 0.35f, Down = 0.4f;

    public struct State
    {
        public bool saw, usual, spoilt;
        public float since, answers;
        public int winks;
    }

    public static State Begin => new State { answers = -1f, since = Settled };

    public static State Step(State was, bool seesALight, float dt)
    {
        var next = was;
        next.since = was.since + dt;
        if (was.answers >= 0f)
        {
            next.answers = was.answers + dt;
            next.saw = next.usual = seesALight;
            next.since = 0f;
            if (next.answers >= FindsTheLid + Three * (Up + Down)) next.answers = -1f;
            return next;
        }
        if (seesALight != was.saw)
        {
            if (seesALight == was.usual)
            {
                if (was.since < LongFrom) next.winks = was.winks + 1;
                else next.spoilt = true;
            }
            next.saw = seesALight;
            next.since = 0f;
            return next;
        }
        if (next.since < Settled) return next;
        if (was.winks == Three && !was.spoilt && seesALight == was.usual) next.answers = 0f;
        next.usual = seesALight;
        next.winks = 0;
        next.spoilt = false;
        return next;
    }

    public static bool LidUp(State now)
    {
        float t = now.answers - FindsTheLid;
        return now.answers >= 0f && t >= 0f && Mathf.Repeat(t, Up + Down) < Up;
    }
}
