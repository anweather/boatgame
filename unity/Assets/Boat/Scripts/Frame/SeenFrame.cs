// What one frame's camera takes in, as plain sums (#1647): whether a box stands in the picture, and into how many of the sun's shadow squares a thing that casts is drawn; by the pipeline's own settings (four squares to 50 m, PC_RPAsset), so that draws can be counted with no graphics card (tools/ashore-bench, DrawsTests) as they are in play (DrawsInPlay).
using UnityEngine;

public readonly struct SeenFrame
{
    public const float Near = 0.1f, ShadowTo = 50f;
    public const int Squares = 4;
    static readonly float[] Splits = { 0f, 0.08f, 0.24f, 0.5f, 1f };

    public readonly Vector3 eye, ahead, right, up, toLight;
    readonly float wide, high;
    readonly Vector3 sunRight, sunUp;
    readonly ShadeThrown shade;

    public SeenFrame(Vector3 eye, Vector3 ahead, Vector3 up, float fov, float aspect, Vector3 toLight)
    {
        this.eye = eye;
        this.ahead = ahead.normalized;
        this.toLight = toLight;
        right = Vector3.Cross(up, this.ahead).normalized;
        this.up = Vector3.Cross(this.ahead, right);
        high = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);
        wide = high * aspect;
        sunRight = Vector3.Cross(Mathf.Abs(toLight.y) > 0.99f ? Vector3.forward : Vector3.up, toLight).normalized;
        sunUp = Vector3.Cross(toLight, sunRight);
        shade = new ShadeThrown(eye, toLight);
    }

    public static int SquareAt(float away)
    {
        int k = 0;
        while (k < Squares - 1 && away > Splits[k + 1] * ShadowTo) k++;
        return k;
    }

    static bool Out(Vector3 lo, Vector3 hi, Vector3 way) => way.x * (way.x > 0f ? hi.x : lo.x) + way.y * (way.y > 0f ? hi.y : lo.y) + way.z * (way.z > 0f ? hi.z : lo.z) < 0f;

    public bool Pictures(Vector3 lo, Vector3 hi)
    {
        Vector3 a = lo - eye, b = hi - eye;
        return !(Out(a, b, ahead) || Out(a, b, ahead * wide + right) || Out(a, b, ahead * wide - right) || Out(a, b, ahead * high + up) || Out(a, b, ahead * high - up));
    }

    public (Vector3 middle, float radius) Square(int k)
    {
        float from = Mathf.Max(Near, Splits[k] * ShadowTo), to = Splits[k + 1] * ShadowTo, corner = wide * wide + high * high;
        float off = Mathf.Min(to, (from + to) * 0.5f * (1f + corner));
        return (eye + ahead * off, Mathf.Sqrt((to - off) * (to - off) + corner * to * to));
    }

    public bool Shades(int k, Vector3 lo, Vector3 hi) => shade.Falls(lo, hi) && Handed(k, lo, hi);

    public bool Handed(int k, Vector3 lo, Vector3 hi)
    {
        var (c, r) = Square(k);
        Vector3 m = (lo + hi) * 0.5f - c, e = (hi - lo) * 0.5f;
        float Reach(Vector3 n) => Mathf.Abs(n.x) * e.x + Mathf.Abs(n.y) * e.y + Mathf.Abs(n.z) * e.z;
        return Mathf.Abs(Vector3.Dot(m, sunRight)) < r + Reach(sunRight) && Mathf.Abs(Vector3.Dot(m, sunUp)) < r + Reach(sunUp) && Vector3.Dot(m, toLight) > -r - Reach(toLight);
    }

    public int Shades(Vector3 lo, Vector3 hi)
    {
        int n = 0;
        for (int k = 0; k < Squares; k++) if (Shades(k, lo, hi)) n++;
        return n;
    }
}
