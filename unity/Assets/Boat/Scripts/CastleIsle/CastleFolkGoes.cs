using System;

// How the castle island's people go about (#1823): whoever has a line walks it to its end, stands a little, turns and walks back; stops for a visitor in the way; and everybody turns the head to a visitor who comes near, then back to their work. No luck in it. `told` is a row of numbers a person: how many points their line has, the pace, where they stand and which way they face, and the points. Metres, radians from north toward east.
public sealed class CastleFolkGoes
{
    public const float Rests = 3.5f, Shy = 1.25f, Sees = 7f, Most = 1.1f;
    public readonly int many;
    public readonly float[] x, y, z, way, head, going;
    readonly float[] told, run, rest, sign;
    readonly int[] from;

    public CastleFolkGoes(float[] told, int many)
    {
        (this.told, this.many) = (told, many);
        x = new float[many];
        y = new float[many];
        z = new float[many];
        way = new float[many];
        head = new float[many];
        going = new float[many];
        run = new float[many];
        rest = new float[many];
        sign = new float[many];
        from = new int[many];
        for (int k = 0, at = 0; k < many; k++)
        {
            from[k] = at;
            (x[k], y[k], z[k], way[k]) = (told[at + 2], told[at + 3], told[at + 4], told[at + 5]);
            sign[k] = 1f;
            run[k] = Whole(k) * 0.61803f * (k % 7) / 7f;
            if (told[at] > 1f) Walk(k, false, 0f);
            at += 6 + 3 * (int)told[at];
        }
    }

    float Whole(int k)
    {
        float sum = 0f;
        for (int i = 1; i < (int)told[from[k]]; i++) sum += Long(k, i);
        return sum;
    }

    float Long(int k, int i)
    {
        int a = from[k] + 6 + 3 * i;
        float dx = told[a] - told[a - 3], dz = told[a + 2] - told[a - 1];
        return (float)Math.Sqrt(dx * dx + dz * dz);
    }

    static float Turn(float a, float b, float most)
    {
        float d = b - a;
        d -= 6.2831853f * (float)Math.Floor((d + 3.1415927f) / 6.2831853f);
        return a + Math.Max(-most, Math.Min(most, d));
    }

    public void Step(float eyeX, float eyeZ, float seconds)
    {
        for (int k = 0; k < many; k++)
        {
            float dx = eyeX - x[k], dz = eyeZ - z[k], far = (float)Math.Sqrt(dx * dx + dz * dz), toward = (float)Math.Atan2(dx, dz);
            if (told[from[k]] > 1f) Walk(k, far < Shy && Math.Abs(Turn(way[k], toward, 9f) - way[k]) < 1.2f, seconds);
            float wish = far < Sees && far > 0.3f ? Turn(way[k], toward, 9f) - way[k] : 0f;
            wish = Math.Abs(wish) > 1.9f ? 0f : Math.Max(-Most, Math.Min(Most, wish));
            head[k] += (wish - head[k]) * Math.Min(1f, seconds * 2.6f);
        }
    }

    void Walk(int k, bool stopped, float seconds)
    {
        rest[k] = Math.Max(0f, rest[k] - seconds);
        going[k] = stopped || rest[k] > 0f ? 0f : 1f;
        if (going[k] > 0f) run[k] += sign[k] * told[from[k] + 1] * seconds;
        float whole = Whole(k);
        if (run[k] < 0f || run[k] > whole)
        {
            run[k] = Math.Max(0f, Math.Min(whole, run[k]));
            sign[k] = -sign[k];
            rest[k] = Rests;
        }
        float left = run[k];
        int i = 1;
        while (i < (int)told[from[k]] - 1 && left > Long(k, i)) left -= Long(k, i++);
        int b = from[k] + 6 + 3 * i, a = b - 3;
        float t = Math.Min(1f, left / Math.Max(0.001f, Long(k, i)));
        x[k] = told[a] + (told[b] - told[a]) * t;
        y[k] = told[a + 1] + (told[b + 1] - told[a + 1]) * t;
        z[k] = told[a + 2] + (told[b + 2] - told[a + 2]) * t;
        way[k] = Turn(way[k], (float)Math.Atan2(sign[k] * (told[b] - told[a]), sign[k] * (told[b + 2] - told[a + 2])), seconds * 3.2f);
    }
}
