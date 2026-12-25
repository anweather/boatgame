using UnityEngine;

// The far haze (F02, F25, D20, unity/docs/sky-and-light.md "The far haze"): the colour of the air at the horizon on every bearing, the one answer to "what colour is the far distance" that the sky under the horizon, the far sea, the far islands, their rain and cap, near land and the fog wall all ask (Air.hlsl's FarHaze). It is the sky itself just over the line, drawn on a ring of bearings each frame by the sky's own sum (the cloud pass's Line pass, SkyOver.hlsl: the air, the deck and its haze, the far clouds and the rain, a fog's and a storm's murk toward the weather's grey, with no sun disc, moon or stars; each bearing's CloudLooks marches side by side, a row each) and read back here (DrawnSideBySide, their mean); until it is first drawn, and under the water, it is one colour (Fill). AirInPlay writes the ring to the shaders (_FarHaze) and its mean is the scene's fog colour.
public sealed class FarHaze
{
    public const int Ways = 256;
    public const float OverTheLine = 0.003f;
    public const int CloudLooks = 4, WideWays = 44;

    public readonly Vector4[] ring = new Vector4[Ways];

    public bool IsDrawn { get; private set; }

    public static Vector3 Way(int i)
    {
        float a = i * 2f * Mathf.PI / Ways;
        return new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
    }

    public static float WayOf(Vector3 direction)
    {
        float turn = Mathf.Atan2(direction.z, direction.x) / (2f * Mathf.PI);
        return (turn - Mathf.Floor(turn)) * Ways;
    }

    public Vector3 At(Vector3 direction)
    {
        float way = WayOf(direction);
        int below = (int)Mathf.Floor(way) % Ways;
        float t = way - Mathf.Floor(way);
        var c = Through(Ring(below - 1), Ring(below), Ring(below + 1), Ring(below + 2), t);
        return new Vector3(Mathf.Max(c.x, 0f), Mathf.Max(c.y, 0f), Mathf.Max(c.z, 0f));
    }

    Vector3 Ring(int way)
    {
        var c = ring[(way + Ways) % Ways];
        return new Vector3(c.x, c.y, c.z);
    }

    public static Vector3 Through(Vector3 before, Vector3 from, Vector3 to, Vector3 after, float t)
    {
        float t2 = t * t, t3 = t2 * t;
        return 0.5f * (2f * from + (to - before) * t + (2f * before - 5f * from + 4f * to - after) * t2 + (3f * from - before - 3f * to + after) * t3);
    }

    public Vector3 Mean
    {
        get
        {
            Vector3 sum = Vector3.zero;
            foreach (var c in ring) sum += new Vector3(c.x, c.y, c.z);
            return sum / Ways;
        }
    }

    public void Fill(Vector3 colour)
    {
        for (int i = 0; i < Ways; i++) ring[i] = new Vector4(colour.x, colour.y, colour.z, 1f);
        Widen();
    }

    void Widen()
    {
        float sum = 0f;
        for (int i = -WideWays; i <= WideWays; i++) sum += Light(i);
        for (int i = 0; i < Ways; i++)
        {
            ring[i].w = sum / (2 * WideWays + 1);
            sum += Light(i + WideWays + 1) - Light(i - WideWays);
        }
    }

    float Light(int way) => Air.LevelOf(Ring(way));

    readonly Vector4[] mean = new Vector4[Ways];

    public void DrawnSideBySide(System.Collections.Generic.IReadOnlyList<Vector4> looks)
    {
        if (looks.Count < Ways * CloudLooks) return;
        for (int i = 0; i < Ways; i++)
        {
            Vector3 sum = Vector3.zero;
            for (int k = 0; k < CloudLooks; k++) sum += new Vector3(looks[k * Ways + i].x, looks[k * Ways + i].y, looks[k * Ways + i].z);
            sum /= CloudLooks;
            mean[i] = new Vector4(sum.x, sum.y, sum.z, 1f);
        }
        Drawn(mean);
    }

    public void Drawn(System.Collections.Generic.IReadOnlyList<Vector4> line)
    {
        if (line.Count < Ways) return;
        for (int i = 0; i < Ways; i++)
        {
            var c = line[i];
            if (!(c.x >= 0f && c.y >= 0f && c.z >= 0f) || float.IsInfinity(c.x + c.y + c.z)) return;
        }
        for (int i = 0; i < Ways; i++) ring[i] = new Vector4(line[i].x, line[i].y, line[i].z, 1f);
        Widen();
        IsDrawn = true;
    }
}
