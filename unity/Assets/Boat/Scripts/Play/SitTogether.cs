using UnityEngine;

// When everybody in the crew sits, wherever each of them is, time hurries (#1667): the one place that decides the pace, on the host or alone, from what each machine says of its own sitter. With a boat of theirs under way the whole game hurries (Hurry), and whoever waits ashore counts as one who sits aboard; with none the world's time alone runs on (PassingTime), and the longer they sit the quicker, up to Deepest. Which of the two it is, is settled as the last of them sits and holds until one gets up. Land that comes within a kilometre ends a passage's hurry once, as a landfall; sitting down again goes on, slower, until it is close.
public sealed class SitTogether
{
    public const float Landfall = 1000f, LandLeft = 1500f, Deepest = 8f, DeepensAfter = 15f, DeepensOver = 15f, LiesStill = 0.3f, LandfallHalfWidth = 45f;
    public const int AheadRays = 4;

    public readonly Hurry hurry;
    public readonly PassingTime passing;

    public SitTogether() : this(new Hurry(), new PassingTime()) { }

    public SitTogether(Hurry hurry, PassingTime passing)
    {
        this.hurry = hurry;
        this.passing = passing;
    }

    public bool Everybody { get; private set; }
    public bool Passage { get; private set; }
    public float SatFor { get; private set; }
    public bool Runs => hurry.Hurrying || passing.Passing;
    public float Pace => hurry.Hurrying ? hurry.Times : passing.Pace;

    bool landTold;

    public static bool UnderWay(bool madeFast, bool aground, bool anchored, float speed) => !madeFast && !aground && !(anchored && speed < LiesStill);

    public static float LandAhead(System.Func<Vector2, float> height, Vector2 at, Vector2 heading)
    {
        float nearest = float.PositiveInfinity;
        if (heading.sqrMagnitude < 1e-6f) return nearest;
        heading.Normalize();
        for (int k = -AheadRays; k <= AheadRays; k++)
        {
            float a = k * LandfallHalfWidth / AheadRays * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
            var way = new Vector2(heading.x * c + heading.y * s, heading.y * c - heading.x * s);
            for (float d = 0f; d <= Mathf.Min(LandLeft, nearest); d += Hurry.NearStep)
                if (height(at + way * d) > Hurry.Shallow)
                {
                    nearest = Mathf.Min(nearest, d);
                    break;
                }
        }
        return nearest;
    }

    public static float SittingPace(float satFor) => Mathf.Lerp(PassingTime.Sitting, Deepest, (satFor - DeepensAfter) / DeepensOver);

    public void Seats(int players, int asking, int underway, float realSeconds)
    {
        bool all = players > 0 && asking >= players;
        if (all && !Everybody) Passage = underway > 0;
        if (!all) Passage = false;
        SatFor = all ? SatFor + Mathf.Max(0f, realSeconds) : 0f;
        Everybody = all;
    }

    public Hurry.Why MeetsLand(float landAhead)
    {
        if (!hurry.Hurrying)
        {
            if (!hurry.Held) landTold = landAhead <= Landfall;
            return Hurry.Why.None;
        }
        if (landAhead > LandLeft) landTold = false;
        if (landTold || landAhead > Landfall) return Hurry.Why.None;
        landTold = true;
        return Hurry.Why.Land;
    }

    public bool StepPassage(int players, int asking, Hurry.Why reason, PassingTime.Why ashore, float landAhead, float top, float realSeconds)
    {
        var land = MeetsLand(landAhead);
        if (!Hurry.StopsFor(reason)) reason = land != Hurry.Why.None ? land : ashore != PassingTime.Why.None ? Hurry.Why.Ashore : reason;
        return hurry.Step(players, players, Passage ? asking : 0, Passage ? reason : Hurry.Why.None, realSeconds, top);
    }

    public double StepAshore(int players, int asking, int inBed, int underway, PassingTime.Why reason, float realSeconds, float fastest, double world, double mark) =>
        passing.Step(players, Passage || hurry.Hurrying ? 0 : asking, inBed, underway, reason, realSeconds, fastest, world, mark, SittingPace(SatFor));
}
