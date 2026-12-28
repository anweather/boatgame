// Whether so thin a thing throws a shade that is seen (#1647): the sun's shadow is a picture whose dots grow with the distance (SeenFrame's squares), and what is thinner than two of them where it stands, or no longer than five, leaves nothing in it but a flicker; held a little either side of its line.
using UnityEngine;

public static class ThinShade
{
    public const int Texels = 2048;
    public const float Dots = 2f, LongestDots = 5f, Held = 0.12f;
    static readonly float[] dots = DotsOf();

    static float[] DotsOf()
    {
        var frame = new SeenFrame(Vector3.zero, Vector3.forward, Vector3.up, 60f, 16f / 9f, Vector3.up);
        var made = new float[SeenFrame.Squares];
        for (int k = 0; k < made.Length; k++) made[k] = 2f * frame.Square(k).radius / Texels;
        return made;
    }

    public static float DotAt(float away) => dots[SeenFrame.SquareAt(away)];

    public static bool Throws(float thick, float longest, float away, bool now)
    {
        float dot = DotAt(away) * (now ? 1f - Held : 1f + Held);
        return thick >= Dots * dot && longest >= LongestDots * dot;
    }

    public static float Longest(Vector3 size) => Mathf.Max(Mathf.Abs(size.x), Mathf.Max(Mathf.Abs(size.y), Mathf.Abs(size.z)));

    public static float Thick(Vector3 size)
    {
        float x = Mathf.Abs(size.x), y = Mathf.Abs(size.y), z = Mathf.Abs(size.z);
        return x + y + z - Mathf.Max(x, Mathf.Max(y, z)) - Mathf.Min(x, Mathf.Min(y, z));
    }
}
