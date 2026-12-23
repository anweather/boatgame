using System;
using System.Collections.Generic;

// The weather glass of #1285: a needle 3 degrees to a hPa that follows the pressure averaged over the last minute, and when a crew that set its marker some minutes ago sees that it has fallen, or jumped; readings stand half a minute apart, and what a crew sees must hold for a minute.
public static class Glass
{
    public const int Step = 30, Held = 2, Apart = 10;
    public const float DegreesPerHpa = 3f;

    public readonly struct Rule
    {
        public readonly float fall;
        public readonly int look;

        public Rule(float fall, int look)
        {
            this.fall = fall;
            this.look = look;
        }

        public int Back => look * 60 / Step;

        public override string ToString() => $"{fall:0} hPa ({fall * DegreesPerHpa:0} degrees) in {look} minutes";
    }

    public static readonly Rule Set = new(2f, 5);

    public static readonly Rule[] Tried = { Set, new(1f, 5), new(3f, 5), new(2f, 3), new(2f, 10) };

    public static float Needle(IReadOnlyList<float> hpa, int k) => (hpa[k] + hpa[k - 1] + hpa[k - 2]) / 3f;

    static float Moved(IReadOnlyList<float> hpa, int k, Rule rule) => k - rule.Back >= 2 && k < hpa.Count ? Needle(hpa, k) - Needle(hpa, k - rule.Back) : 0f;

    public static bool Fallen(IReadOnlyList<float> hpa, int k, Rule rule) => Moved(hpa, k, rule) <= -rule.fall;

    public static bool Risen(IReadOnlyList<float> hpa, int k, Rule rule) => Moved(hpa, k, rule) >= rule.fall;

    public static bool Tells(IReadOnlyList<float> hpa, int k, Rule rule) => Holds(k, i => Fallen(hpa, i, rule));

    public static bool Jumped(IReadOnlyList<float> hpa, int k, Rule rule) => Holds(k, i => Risen(hpa, i, rule));

    public static List<(int from, int to)> Falls(IReadOnlyList<float> hpa, Rule rule) => Runs(hpa.Count, k => Fallen(hpa, k, rule));

    public static List<(int from, int to)> Rises(IReadOnlyList<float> hpa, Rule rule) => Runs(hpa.Count, k => Risen(hpa, k, rule));

    static bool Holds(int k, Func<int, bool> on)
    {
        for (int h = 0; h <= Held; h++)
            if (!on(k + h)) return false;
        return true;
    }

    static List<(int from, int to)> Runs(int count, Func<int, bool> on)
    {
        var runs = new List<(int from, int to)>();
        int from = -1, last = -1;
        for (int k = 0; k < count; k++)
        {
            if (on(k))
            {
                if (from < 0 && Holds(k, on)) from = k;
                last = k;
            }
            else if (from >= 0 && k - last > Apart)
            {
                runs.Add((from, last));
                from = -1;
            }
        }
        if (from >= 0) runs.Add((from, last));
        return runs;
    }
}
