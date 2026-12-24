using System;
using UnityEngine;

// A quarter's ground kept at every metre of its square and asked between them: worked out once, the first time a height is asked, and never emptied, for the ground's shape has nothing in it that changes.
public sealed class MetreGrid
{
    readonly float span;
    readonly Lazy<float[]> heights;

    public MetreGrid(float span, Func<int, int, float> shaped)
    {
        this.span = span;
        heights = new Lazy<float[]>(() =>
        {
            int n = (int)span + 1;
            var h = new float[n * n];
            LowWork.For(0, n, j =>
            {
                for (int i = 0; i < n; i++) h[j * n + i] = shaped(i, j);
            });
            return h;
        });
    }

    public float At(float x, float z)
    {
        int n = (int)span + 1;
        x = Mathf.Clamp(x, 0f, span - 0.001f);
        z = Mathf.Clamp(z, 0f, span - 0.001f);
        int i = (int)x, j = (int)z;
        float u = x - i, v = z - j;
        var h = heights.Value;
        return Mathf.Lerp(Mathf.Lerp(h[j * n + i], h[j * n + i + 1], u), Mathf.Lerp(h[(j + 1) * n + i], h[(j + 1) * n + i + 1], u), v);
    }
}
