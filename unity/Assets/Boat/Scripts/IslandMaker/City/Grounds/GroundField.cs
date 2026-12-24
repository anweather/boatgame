using System;
using UnityEngine;

// A number that costs much to work out at a point of a ground (how far the brook is, how far along the dell), worked out once on a square grid the first time it is asked, and read between the grid's points after that.
public sealed class GroundField
{
    readonly Func<Vector2, float> of;
    readonly float from, step;
    readonly int side;
    float[] made;

    public GroundField(float from, float step, int side, Func<Vector2, float> of)
    {
        this.from = from;
        this.step = step;
        this.side = side;
        this.of = of;
    }

    public float At(float x, float z)
    {
        var field = made ??= Made();
        float gx = Mathf.Clamp((x - from) / step, 0f, side - 1.001f), gz = Mathf.Clamp((z - from) / step, 0f, side - 1.001f);
        int i = (int)gx, j = (int)gz;
        float fx = gx - i, fz = gz - j;
        int k = j * side + i;
        return Mathf.Lerp(Mathf.Lerp(field[k], field[k + 1], fx), Mathf.Lerp(field[k + side], field[k + side + 1], fx), fz);
    }

    float[] Made()
    {
        var f = new float[side * side];
        LowWork.For(0, side, j =>
        {
            for (int i = 0; i < side; i++) f[j * side + i] = of(new Vector2(from + i * step, from + j * step));
        });
        return f;
    }
}
