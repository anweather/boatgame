using UnityEngine;

// Who of a crowd is in this frame's picture, and into which squares of the sun's shadow their shade is drawn, a bit a square (#607), asked of what the camera takes in (SeenFrame) before anybody is drawn. Sure of a no: everybody has room round them, the picture is taken Wider than it is, for the eye may still turn before it is drawn; no camera of the game looks from anywhere else, and what mirrors, mirrors what is in the picture. With no frame everybody is in it.
public readonly struct CrowdSight
{
    public const float Wider = 12f, Widest = 140f;

    public const int Everywhere = (1 << SeenFrame.Squares) - 1;

    readonly bool known;
    readonly SeenFrame picture, sun;

    public CrowdSight(Vector3 eye, Vector3 ahead, Vector3 up, float fov, float aspect, Vector3 toLight)
    {
        known = true;
        picture = new SeenFrame(eye, ahead, up, Mathf.Min(Widest, fov + Wider), aspect, toLight);
        sun = new SeenFrame(eye, ahead, up, fov, aspect, toLight);
    }

    public bool Pictures(Vector3 at, float size)
    {
        if (!known) return true;
        var (lo, hi) = CrowdTogether.Box(at, size);
        return picture.Pictures(lo, hi);
    }

    public int Shades(Vector3 at, float size)
    {
        if (!known) return Everywhere;
        var (lo, hi) = CrowdTogether.Box(at, size);
        return Shades(lo, hi);
    }

    public int Shades(Vector3 lo, Vector3 hi)
    {
        if (!known) return Everywhere;
        int squares = 0;
        for (int k = 0; k < SeenFrame.Squares; k++)
            if (sun.Shades(k, lo, hi)) squares |= 1 << k;
        return squares;
    }

    public static int Many(int squares)
    {
        int n = 0;
        for (; squares != 0; squares &= squares - 1) n++;
        return n;
    }
}
