using UnityEngine;

// The lamp somebody at home hangs in the window for whoever is late (brief 331): lit once it is dark while anybody of the crew is out on the water, left burning a while after the last of them has come in, and never lit by day.
public static class LampForTheLate
{
    public const float OutFrom = 250f, InAgain = 60f;

    public struct State
    {
        public bool lit;
        public float allIn;
    }

    public static State Step(State was, bool dark, float farthestOut, float dt)
    {
        var next = was;
        bool late = farthestOut > OutFrom;
        next.allIn = late ? 0f : Mathf.Min(was.allIn + dt, InAgain);
        next.lit = dark && (late || was.lit && next.allIn < InAgain);
        return next;
    }
}
