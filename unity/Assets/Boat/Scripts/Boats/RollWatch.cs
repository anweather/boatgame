using UnityEngine;

// What a crew sees and feels of a boat labouring in a sea, as numbers a caller can ask (B338): her roll over the last minute (its rms and its largest), the same over the minute before it so a growing roll shows, the share of the last minute water came aboard over her side, and the water in her; BoatStep keeps one, fed each physics step.
public sealed class RollWatch
{
    public const float Minute = 60f, Each = 1f, ComingAboard = 0.01f;
    const int Seconds = (int)(Minute / Each);

    readonly float[] squares = new float[Seconds * 2], most = new float[Seconds * 2], aboard = new float[Seconds * 2];
    float clock, sumSquares, mostNow, aboardNow;
    int steps, at, filled;

    public float Water { get; private set; }
    public float Fill { get; private set; }

    public float RollRms => Rms(0);
    public float RollRmsBefore => Rms(Seconds);
    public float RollMost => Most(0);
    public float RollMostBefore => Most(Seconds);
    public float Growing => RollRmsBefore > 0.5f ? RollRms / RollRmsBefore : 1f;

    public float Shipping
    {
        get
        {
            int n = Mathf.Min(filled, Seconds);
            if (n == 0) return 0f;
            float sum = 0f;
            for (int k = 0; k < n; k++) sum += aboard[Back(k)];
            return sum / n;
        }
    }

    public void Step(IBody body, Bilge bilge, float dt)
    {
        float roll = Mathf.Atan2(body.TransformDirection(Vector3.right).y, body.Up.y) * Mathf.Rad2Deg;
        sumSquares += roll * roll;
        mostNow = Mathf.Max(mostNow, Mathf.Abs(roll));
        if (bilge.Inflow > ComingAboard) aboardNow += dt;
        steps++;
        Water = bilge.Water;
        Fill = bilge.Fill;
        clock += dt;
        if (clock < Each) return;
        squares[at] = sumSquares / steps;
        most[at] = mostNow;
        aboard[at] = aboardNow / clock;
        at = (at + 1) % squares.Length;
        filled = Mathf.Min(filled + 1, squares.Length);
        clock -= Each;
        sumSquares = mostNow = aboardNow = 0f;
        steps = 0;
    }

    int Back(int k) => (at - 1 - k + squares.Length * 2) % squares.Length;

    float Rms(int from)
    {
        int n = Mathf.Min(filled - from, Seconds);
        if (n <= 0) return 0f;
        float sum = 0f;
        for (int k = 0; k < n; k++) sum += squares[Back(from + k)];
        return Mathf.Sqrt(sum / n);
    }

    float Most(int from)
    {
        int n = Mathf.Min(filled - from, Seconds);
        float m = 0f;
        for (int k = 0; k < n; k++) m = Mathf.Max(m, most[Back(from + k)]);
        return m;
    }
}
