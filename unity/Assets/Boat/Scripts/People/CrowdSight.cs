using UnityEngine;

// Who of a crowd is in this frame's picture, and whose shade falls where shade is drawn (#607), asked of what the camera takes in (SeenFrame) before anybody is drawn. Sure of a no: everybody has room round them, the picture is taken Wider than it is, for the eye may still turn before it is drawn, and nobody is left out for standing too high or too low, for they may be seen in water. With no frame everybody is in it.
public readonly struct CrowdSight
{
    public const float Tall = 40f, Wider = 24f, Widest = 140f;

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
        return picture.Pictures(lo - Vector3.up * Tall, hi + Vector3.up * Tall);
    }

    public CrowdSet? Shades(Vector3 at, float size)
    {
        if (!known) return CrowdSet.ShadeNear;
        var (lo, hi) = CrowdTogether.Box(at, size);
        for (int k = 0; k < SeenFrame.Squares; k++)
            if (sun.Shades(k, lo, hi)) return k < 2 ? CrowdSet.ShadeNear : CrowdSet.ShadeFar;
        return null;
    }
}
