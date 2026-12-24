using System.Collections.Generic;
using UnityEngine;

// One animal's day as places it stays and trails between them (K44): when it leaves each, how fast it goes, so where it is at any second of the day, how far it has gone along the trail it is on, and which way it faces. Seconds are from the day's beginning.
public sealed class DayRounds
{
    public const float TurnSeconds = 16f;

    public struct Leg
    {
        public Trail trail;
        public double leaves, arrives;
        public float[] beside;

        public readonly float Beside(float part)
        {
            float at = Mathf.Clamp01(part) * (beside.Length - 1);
            int k = Mathf.Min(beside.Length - 2, (int)at);
            return Mathf.Lerp(beside[k], beside[k + 1], at - k);
        }
    }

    public struct Moment
    {
        public Vector2 at, heading;
        public bool walking;
        public int stay;
        public float gone;
        public Trail trail;
        public double since, until;
    }

    public readonly List<Leg> legs = new();
    public readonly float speed, turnOver;

    public DayRounds(float speed, float turnOver)
    {
        this.speed = speed;
        this.turnOver = turnOver;
    }

    public void Go(Trail trail, double leaves)
    {
        if (legs.Count > 0) leaves = System.Math.Max(leaves, legs[legs.Count - 1].arrives);
        legs.Add(new Leg { trail = trail, leaves = leaves, arrives = leaves + trail.length / speed });
    }

    public Moment At(double second, Vector2 facing)
    {
        for (int k = 0; k < legs.Count; k++)
        {
            var leg = legs[k];
            if (second >= leg.arrives) continue;
            if (second >= leg.leaves)
            {
                float gone = (float)(second - leg.leaves) * speed;
                return new Moment { at = leg.trail.At(gone), heading = leg.trail.Heading(gone, turnOver), walking = true, stay = k, gone = gone, trail = leg.trail, since = second - leg.leaves, until = leg.arrives - second };
            }
            return Staying(k, second, facing);
        }
        return Staying(legs.Count, second, facing);
    }

    Moment Staying(int k, double second, Vector2 facing)
    {
        double since = k > 0 ? second - legs[k - 1].arrives : double.PositiveInfinity, until = k < legs.Count ? legs[k].leaves - second : double.PositiveInfinity;
        var trail = k > 0 ? legs[k - 1].trail : legs[k].trail;
        var at = k > 0 ? trail.At(trail.length) : trail.At(0f);
        var heading = facing;
        if (since < TurnSeconds) heading = Turned(trail.Heading(trail.length, turnOver), facing, (float)(since / TurnSeconds));
        if (until < TurnSeconds) heading = Turned(heading, legs[k].trail.Heading(0f, turnOver), 1f - (float)(until / TurnSeconds));
        return new Moment { at = at, heading = heading, stay = k, gone = k > 0 ? trail.length : 0f, trail = trail, since = since, until = until };
    }

    static Vector2 Turned(Vector2 from, Vector2 to, float t)
    {
        float a = Mathf.Atan2(from.y, from.x) * Mathf.Rad2Deg, b = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg;
        float c = (a + Mathf.DeltaAngle(a, b) * Mathf.SmoothStep(0f, 1f, t)) * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(c), Mathf.Sin(c));
    }
}
