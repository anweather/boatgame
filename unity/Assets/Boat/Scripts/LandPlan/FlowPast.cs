using System;

// Home's waterfall over the last minutes (#1748): how full it runs is the mean of what the air asked of it (HomeFallShape.Flow) over the last Over seconds, taken at whole steps of the world's clock, so whoever has just come sees it as full as whoever has stood there all along.
public sealed class FlowPast
{
    public const float Step = 10f, Over = 240f;
    const int Steps = (int)(Over / Step);

    readonly float[] asked = new float[Steps + 1];
    long last = long.MinValue;

    static long StepOf(double now) => (long)Math.Floor(now / Step);

    public float At(double now, Func<double, float> ask)
    {
        long to = StepOf(now);
        if (to != last)
        {
            var had = (float[])asked.Clone();
            for (int k = 0; k <= Steps; k++)
            {
                long step = to - Steps + k, held = step - (last - Steps);
                asked[k] = last != long.MinValue && held >= 0 && held <= Steps ? had[held] : ask(Math.Max(0.0, step * (double)Step));
            }
            last = to;
        }
        double sum = 0.0;
        for (int k = 0; k < Steps; k++) sum += asked[k];
        double into = now / Step - to;
        return (float)((sum + (asked[Steps] - asked[0]) * into) / Steps);
    }
}
