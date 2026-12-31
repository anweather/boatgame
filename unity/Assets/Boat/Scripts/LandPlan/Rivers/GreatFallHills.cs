// The ground round a great fall as it was before the water cut it (688), without the teeth a steep slope has where it runs aslant over the island's own coarse grid: asked once on squares of its own, laid even over a few metres, and let go into the ground as it is farther off. Plain sums, the same on every machine.
using System;
using UnityEngine;

public sealed class GreatFallHills
{
    public const float Every = 1.5f, Whole = 62f, Ends = 78f;
    public const int Even = 3;
    const int Wide = (int)(2f * Ends / Every) + 2;

    readonly Func<Vector2, float> was;
    readonly Vector2 middle, from;
    readonly float[] high = new float[Wide * Wide];

    public GreatFallHills(Func<Vector2, float> was, Vector2 middle)
    {
        (this.was, this.middle, from) = (was, middle, middle - Vector2.one * Ends);
        LowWork.For(0, Wide, j =>
        {
            for (int i = 0; i < Wide; i++) high[j * Wide + i] = was(from + new Vector2(i, j) * Every);
        });
        for (int round = 0; round < 2; round++)
        {
            Evened(1, Wide);
            Evened(Wide, 1);
        }
    }

    void Evened(int step, int next)
    {
        var line = new float[Wide];
        for (int l = 0; l < Wide; l++)
        {
            for (int k = 0; k < Wide; k++)
            {
                float sum = 0f;
                for (int o = -Even; o <= Even; o++) sum += high[l * next + Mathf.Clamp(k + o, 0, Wide - 1) * step];
                line[k] = sum / (2 * Even + 1);
            }
            for (int k = 0; k < Wide; k++) high[l * next + k * step] = line[k];
        }
    }

    public float At(Vector2 p)
    {
        float keeps = RiverNoise.Ease(Whole, Ends - 4f, (p - middle).magnitude);
        if (keeps >= 1f) return was(p);
        var f = (p - from) / Every;
        int i = (int)f.x, j = (int)f.y, k = j * Wide + i;
        float even = Mathf.Lerp(Mathf.Lerp(high[k], high[k + 1], f.x - i), Mathf.Lerp(high[k + Wide], high[k + Wide + 1], f.x - i), f.y - j);
        return keeps <= 0f ? even : Mathf.Lerp(even, was(p), keeps);
    }
}
