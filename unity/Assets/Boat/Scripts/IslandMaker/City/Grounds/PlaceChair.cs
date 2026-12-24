using UnityEngine;

// The chair a place hangs over a gap for people to cross in (the crown's ferry chair), as plain data and sums: it goes to and fro by the world's own clock, waiting at each end, so that every player sees it in one place with nothing told; the sag of its rope, and the half turn it makes over the middle, so that its open side meets whoever steps in or out at either end. Its side towards the air is barred until it hangs at the other end. The way it crosses is the page's (tools/walk-page/page/crown.js, chairAt).
public sealed class PlaceChair
{
    public const float Waits = 16f, Goes = 1.25f, Board = 1.6f, Pulley = 3.2f, Gallows = 3.75f, GallowsOut = 0.2f, TurnsFrom = 0.3f, TurnsTo = 0.7f;

    public readonly string piece;
    public readonly Vector3 from, to;
    public readonly float sag, wide, deep;
    readonly float cross, yaw;
    readonly Vector3 way;

    public PlaceChair(string piece, Vector3 from, Vector3 to, float sag, float wide, float deep)
    {
        this.piece = piece;
        this.from = from;
        this.to = to;
        this.sag = sag;
        this.wide = wide;
        this.deep = deep;
        way = new Vector3(to.x - from.x, 0f, to.z - from.z).normalized;
        yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
        cross = Between / Goes;
    }

    public float Between => new Vector2(to.x - from.x, to.z - from.z).magnitude - 2f * Board;

    public float Round => 2f * (cross + Waits);

    public readonly struct Hung
    {
        public readonly Vector3 at;
        public readonly float over, yaw;
        public readonly int end;

        public Hung(Vector3 at, float over, float yaw, int end)
        {
            this.at = at;
            this.over = over;
            this.yaw = yaw;
            this.end = end;
        }

        public bool Moves => end < 0;
        public Quaternion Turn => Quaternion.Euler(0f, yaw, 0f);
    }

    public Hung At(double seconds)
    {
        float s = (float)(((seconds % Round) + Round) % Round);
        bool back = s >= cross + Waits;
        float q = back ? s - cross - Waits : s, v = Mathf.Clamp01((q - Waits) / cross), eased = v * v * (3f - 2f * v) * 0.35f + v * 0.65f, u = back ? 1f - eased : eased;
        var at = from + way * (Board + Between * u) + Vector3.up * ((to.y - from.y) * u - 4f * sag * u * (1f - u));
        return new Hung(at, u, yaw + 180f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TurnsFrom, TurnsTo, u)), q > Waits ? -1 : back ? 1 : 0);
    }

    public bool Barred(Hung now) => now.Moves;

    public bool Holds(Hung now, Vector3 feet)
    {
        var p = Quaternion.Inverse(now.Turn) * (feet - now.at);
        return Mathf.Abs(p.x) < wide * 0.5f + 0.15f && Mathf.Abs(p.z) < deep * 0.5f + 0.15f && p.y > -0.4f && p.y < 1.6f;
    }

    public static Vector3 Borne(Hung was, Hung now, Vector3 feet) => now.at + now.Turn * (Quaternion.Inverse(was.Turn) * (feet - was.at)) - feet;

    public (Vector3 a, Vector3 b)[] Ropes(Hung now)
    {
        var pulley = now.at + Vector3.up * Pulley;
        return new[] { (from + way * GallowsOut + Vector3.up * Gallows, pulley), (to - way * GallowsOut + Vector3.up * Gallows, pulley) };
    }
}
