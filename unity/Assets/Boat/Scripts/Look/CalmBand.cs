using UnityEngine;

// The stretch of distances over which a square of plants stays drawn as it is (IslandPlantStand): once nothing of it fades, its levels are not worked out again until the eye has crossed one of its lines.
public readonly struct CalmBand
{
    readonly float from, to;

    CalmBand(float from, float to) => (this.from, this.to) = (from, to);

    public bool Holds(float away) => away >= from && away < to;

    public static bool Settled(float shown, float whole, float distant) => Ends(shown) && Ends(whole) && Ends(distant);

    static bool Ends(float share) => share is 0f or 1f;

    public static CalmBand Round(float away, float a, float b, float c, float d, float e = 0f, float f = 0f)
    {
        float from = 0f, to = float.PositiveInfinity;
        Line(a);
        Line(b);
        Line(c);
        Line(d);
        Line(e);
        Line(f);
        return new CalmBand(from, to);

        void Line(float line)
        {
            if (line <= away) from = Mathf.Max(from, line);
            else to = Mathf.Min(to, line);
        }
    }
}
